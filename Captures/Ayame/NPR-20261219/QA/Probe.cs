using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using Unity.Profiling;
using System.Collections;
using System.IO;
using System.Linq;
using System.Globalization;
using System.Collections.Generic;
using ExoBeast.CharacterNPR;
using System;
using Object=UnityEngine.Object;
public class Probe: MonoBehaviour
{
    LookStudio s;
    CharacterLook look;
    string dir;
    readonly WaitForEndOfFrame end=new WaitForEndOfFrame();
    readonly List<CharacterLook> actors=new List<CharacterLook>();
    int errors;
    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Init()
    {
        GameObject root=new GameObject("Probe");
        DontDestroyOnLoad(root);
        root.AddComponent<Probe>();
    }
    void Log(string value) { Debug.Log("NPR | "+value); File.AppendAllText(dir+"checks.txt",value+"\n"); }
    void Test(bool condition,string label) {Log((condition?"PASS ":"FAIL ")+label); if(!condition)errors++;}
    double start;
    void Update(){ if (Time.realtimeSinceStartup-start>320)Application.Quit(9); }
    int Clones() => Resources.FindObjectsOfTypeAll<Material>().Count(m=>m.name.EndsWith(" (NPR)"));
    RenderTexture target;
    UnityEngine.Profiling.CustomSampler measure;
    UnityEngine.Profiling.Recorder rec;
    void LateUpdate()
    {
        if (!s || !target || !s.view) return;
        s.view.enabled=true;
        try
        {
            measure.Begin();
            s.view.Render();
            measure.End();
        }
        finally { s.view.enabled=false; }
    }
    void Select(){
        s=FindFirstObjectByType<LookStudio>();look=s.model;actors.Clear();actors.Add(look);
        if(!target)
        {
            target=new RenderTexture(1920,1080,24,RenderTextureFormat.ARGB32){antiAliasing=8};
            target.Create();
            measure=UnityEngine.Profiling.CustomSampler.Create("QA.Camera.Render",true);
            rec=measure.GetRecorder();rec.enabled=true;
        }
        s.view.enabled=false;
        s.view.targetTexture=target;
        s.Apply();
    }
    void Snap(string name)
    {
        var prev=RenderTexture.active;
        RenderTexture.active=target;
        var tex=new Texture2D(target.width,target.height,TextureFormat.RGB24,false);
        tex.ReadPixels(new Rect(0,0,target.width,target.height),0,0);tex.Apply();
        RenderTexture.active=prev;
        File.WriteAllBytes(dir+name+".png",tex.EncodeToPNG());
        Destroy(tex);
    }
    CharacterLook Clone(float dx)
    {
        var root=look.head.root;
        var other=Instantiate(root.gameObject);
        other.transform.position+=new Vector3(dx,0,0);
        var c=other.AddComponent<CharacterLook>();
        c.head=other.GetComponentsInChildren<Transform>().Single(t=>t.name==look.head.name);
        c.height=look.height;
        c.surfaces=look.surfaces.Select(a=>new CharacterLook.Surface{
          renderer=other.GetComponentsInChildren<SkinnedMeshRenderer>().Single(r=>r.name==a.renderer.name),
          lit=a.lit,anime=a.anime
        }).ToArray();
        actors.Add(c);
        c.Refresh();
        return c;
    }
    float PulseLevel(CharacterLook c) => c.surfaces[0].instances[0].GetVector("_LookState").y;
    static float Smooth(float time,float start,float end) => Mathf.SmoothStep(0,1,Mathf.InverseLerp(start,end,time));
    IEnumerator Film()
    {
        dir=Path.GetFullPath(Application.dataPath+"/../../Film")+"/";
        Directory.CreateDirectory(dir);
        File.WriteAllText(dir+"checks.txt","");
        Application.runInBackground=true; QualitySettings.vSyncCount=0;
        Select();
        yield return end;yield return end;
        Time.captureDeltaTime=1f/30;
        s.shot=LookStudio.Shot.Corpo; s.darkBackground=false;
        for(int k=0;k<300;k++)
        {
            float t=k/30f;
            float back=Smooth(t,.6f,4.0f);
            float finish=Smooth(t,6.0f,9.45f);
            float detail=Smooth(t,3.5f,4.5f)-Smooth(t,5.52f,6.52f);
            s.angle=(back+finish)*180;
            s.zoom=1+.83f*detail;
            s.lightAngle=18*Mathf.Sin(t*2*Mathf.PI/10);
            look.skill=Smooth(t,4.37f,4.67f)-Smooth(t,5.35f,6.28f);
            s.Apply();
            s.view.transform.position+=new Vector3(-.028f,0,0)+new Vector3(-.02f,-.32f,0)*detail;
            yield return end;
            Snap("View"+k.ToString("000"));
        }
        Time.captureDeltaTime=0;
        s.shot=LookStudio.Shot.Corpo;s.angle=s.lightAngle=0;s.zoom=1;
        look.skill=0;s.Apply();
        yield return end;
        foreach(var a in look.surfaces)
        {
            Log(a.renderer.name+" slots "+a.renderer.sharedMaterials.Length+" bones "+a.renderer.bones.Length+" missing "+a.renderer.bones.Count(t=>!t));
            Test(a.renderer.sharedMesh.HasVertexAttribute(VertexAttribute.TexCoord0),"UV0");
            Log("UV1="+a.renderer.sharedMesh.HasVertexAttribute(VertexAttribute.TexCoord1)+" tangents="+a.renderer.sharedMesh.HasVertexAttribute(VertexAttribute.Tangent));
            Test(a.renderer.sharedMaterials.Length==a.renderer.sharedMesh.subMeshCount,"submeshes");
            foreach(var material in a.instances)
            {
                material.SetTexture("_Stars",null);
                material.SetTexture("_Regions",null);
                material.SetFloat("_HasMap",0);
            }
        }
        yield return end;Snap("SemMapas");
        look.ReloadMaterials();
        yield return end;
        s.lighting=LookStudio.Rig.Sombra;
        s.shot=LookStudio.Shot.Costas;
        s.Apply();yield return end;Snap("SombraRepouso");look.skill=1;yield return end;Snap("SombraPico");
        look.skill=0;yield return end;Snap("SombraRecuperacao");
        s.lighting=LookStudio.Rig.Estudio;s.shot=LookStudio.Shot.Corpo;s.obstacle=true;s.Apply();
        for(int j=0;j<21;j++)
        {
            s.blocker.transform.position+=new Vector3(j==0?-.86f:.086f,0,0);
            yield return end;Snap("Obstaculo"+j.ToString("00"));
        }
        s.view.targetTexture=null;target.Release();Destroy(target);target=null;rec.enabled=false;
        Log("DONE errors="+errors);Application.Quit(errors==0?0:2);
    }
    IEnumerator Start()
    {
        start=Time.realtimeSinceStartup;
        CultureInfo.CurrentCulture=CultureInfo.InvariantCulture;
        if(Environment.GetCommandLineArgs().Contains("-film")){ yield return Film(); yield break; }
        dir=Path.GetFullPath(Application.dataPath+"/../../Results")+"/";
        Directory.CreateDirectory(dir);
        File.WriteAllText(dir+"checks.txt","");
        Application.runInBackground=true;
        QualitySettings.vSyncCount=0;
        Application.targetFrameRate=-1;
        Select();
        for(int i=0;i<45;i++)yield return end;
        var rp=GraphicsSettings.currentRenderPipeline as UniversalRenderPipelineAsset;
        Log($"{SystemInfo.processorType} | {SystemInfo.graphicsDeviceName} | {SystemInfo.graphicsDeviceType} | {Application.unityVersion} dev={Debug.isDebugBuild}");
        Log($"{Screen.width}x{Screen.height}, {QualitySettings.names[QualitySettings.GetQualityLevel()]}, {rp.name}, {rp.scriptableRenderer.GetType().Name}, MSAA config={rp.msaaSampleCount}, scale={rp.renderScale}, {QualitySettings.activeColorSpace}, vsync={QualitySettings.vSyncCount}, cap={Application.targetFrameRate}");
        Log($"Target {target.width}x{target.height} MSAA={target.antiAliasing}, enabled={s.outline.isActiveAndEnabled}, submit={s.outline.submissions}, execute={s.outline.executions}");
        Snap("Anime");
        int count=Clones();
        Test(count==look.surfaces.Sum(a=>a.anime.Length),"material instances "+count);
        Test(look.surfaces.All(a=>a.instances.All(m=>m && m.shader.isSupported && m.shader.name.StartsWith("CharacterNPR/"))),"shaders");
        int ink=s.outline.executions;
        yield return end;
        Test(s.outline.executions==ink+1,"one pass");
        s.outline.drawOutline=false;
        yield return end;
        Test(s.outline.executions==ink+1,"disabled pass");
        Snap("SemLinha");
        s.outline.drawOutline=true;
        for(int j=0;j<6;j++)
        {
            look.enabled=s.outline.enabled=false;
            yield return end;
            look.enabled=s.outline.enabled=true;
            yield return end;
        }
        ink=s.outline.executions;
        yield return end;
        Test(Clones()==count && s.outline.executions==ink+1,"6 cycles + one pass, clones="+Clones());
        for(int j=0;j<2;j++)
        {
            yield return SceneManager.LoadSceneAsync(0);
            Select();yield return end;yield return end;
            ink=s.outline.executions;yield return end;
            Test(Clones()==count && s.outline.executions==ink+1,"reload "+(j+1)+" clones="+Clones());
        }
        s.shot=LookStudio.Shot.Rosto;s.Apply();
        var startRotation=look.head.localRotation;
        for(int yaw=-30;yaw<=30;yaw+=10)
        {
            look.head.localRotation=startRotation*Quaternion.Euler(0,yaw,0);
            yield return end;yield return end;
            Snap("Head"+(30+yaw));
        }
        look.head.localRotation=startRotation;
        s.shot=LookStudio.Shot.Costas; s.Apply(); yield return end;Snap("Costas");
        look.Pulse();
        yield return new WaitForSecondsRealtime(.32f);yield return end;
        Test(PulseLevel(look)>.98f,"peak");
        Snap("Habilidade");
        look.StopPulse();yield return end;
        Test(PulseLevel(look)==0,"interruption");
        look.Pulse();yield return new WaitForSecondsRealtime(1.5f);yield return end;
        Test(PulseLevel(look)==0 && Clones()==count,"recovery");
        s.lighting=LookStudio.Rig.Sombra;s.shot=LookStudio.Shot.Corpo;s.Apply();yield return end;Snap("Sombra");
        s.lighting=LookStudio.Rig.Estudio;s.Apply();
        var blue=new GameObject("Azul").AddComponent<Light>();
        blue.type=LightType.Point;blue.range=2;blue.transform.position=new Vector3(-.45f,1,.55f);
        blue.color=new Color(.09f,.37f,1);blue.intensity=2;
        yield return end; Snap("Azul");Destroy(blue.gameObject);
        yield return end;
        File.WriteAllText(dir+"samples.csv","actors,mode,series,frame,frame_ms,cpu_render_ms,gpu_ms,draws,setpass,triangles,used_bytes,gc_bytes,marker_ms,marker_gpu_ms\n");
        yield return Benchmark();
        var second=Clone(1.46f);
        second.transform.rotation=Quaternion.Euler(0,145,0)*second.transform.rotation;
        s.view.orthographicSize=1.2f;s.view.transform.position+=new Vector3(.68f,0,0);
        look.skill=1;yield return end;
        Test(PulseLevel(look)==1 && PulseLevel(second)==0 && Clones()==2*count,"two actors + independent pulse");
        Snap("Duas");look.skill=0;
        Clone(2.92f);Clone(-1.46f);Clone(-2.92f);
        s.zoom=.445f;s.Apply();yield return end;Snap("Cinco");
        yield return Benchmark();
        Test(Clones()==5*count,"five actors clones="+Clones());
        s.view.targetTexture=null;target.Release();Destroy(target);target=null;rec.enabled=false;Log("DONE errors="+errors);Application.Quit(errors==0?0:2);
    }
    struct Sample
    {
        public double frame,cpu,gpu,marker,mgpu;
        public long draws,setpass,tris,mem,gc;
    }
    IEnumerator Benchmark()
    {
        var timings=new FrameTiming[1];
        var samples=new Sample[300];
        using var draws=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Draw Calls Count");
        using var sp=ProfilerRecorder.StartNew(ProfilerCategory.Render,"SetPass Calls Count");
        using var tris=ProfilerRecorder.StartNew(ProfilerCategory.Render,"Triangles Count");
        using var mem=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"Total Used Memory");
        using var gc=ProfilerRecorder.StartNew(ProfilerCategory.Memory,"GC Allocated In Frame");
        Log($"n={actors.Count} draws={draws.Valid} setpass={sp.Valid} triangles={tris.Valid} mem={mem.Valid} gc={gc.Valid}");
        foreach(string mode in new[]{"Lit","SemLinha","SemFace","SemReflexo","SemRecorte","SemEstrelas","Pico","Anime"})
        {
            s.outline.drawOutline=mode!="Lit" && mode!="SemLinha";
            foreach(var a in actors)
            {
                a.anime=mode!="Lit";a.skill=mode=="Pico"?1:0;
                a.useFaceMap=mode!="SemFace";a.rim=mode!="SemRecorte";
                a.hairLight=mode!="SemReflexo";a.stars=mode!="SemEstrelas";a.Refresh();
            }
            for(int j=0;j<60;j++)yield return end;
            Snap(actors.Count+"_"+mode);
            for(int series=1;series<=3;series++)
            {
                for(int j=0;j<30;j++)yield return end;
                for(int i=0;i<samples.Length;i++)
                {
                    FrameTimingManager.CaptureFrameTimings();yield return end;
                    bool timed=FrameTimingManager.GetLatestTimings(1,timings)>0;
                    samples[i]=new Sample{
                        marker=rec.elapsedNanoseconds/1e6,mgpu=rec.gpuElapsedNanoseconds/1e6,
                        frame=Time.unscaledDeltaTime*1000,
                        cpu=timed?timings[0].cpuRenderThreadFrameTime:0,
                        gpu=timed?timings[0].gpuFrameTime:0,
                        draws=draws.Valid?draws.LastValue:-1,setpass=sp.Valid?sp.LastValue:-1,
                        tris=tris.Valid?tris.LastValue:-1,mem=mem.Valid?mem.LastValue:-1,gc=gc.Valid?gc.LastValue:-1};
                }
                using(var writer=new StreamWriter(dir+"samples.csv",true))
                {
                    for(int i=0;i<samples.Length;i++)
                    {
                        var x=samples[i];
                        writer.WriteLine($"{actors.Count},{mode},{series},{i},{x.frame:F5},{x.cpu:F5},{x.gpu:F5},{x.draws},{x.setpass},{x.tris},{x.mem},{x.gc},{x.marker:F5},{x.mgpu:F5}");
                    }
                }
            }
            Log("OK "+actors.Count+" "+mode);
        }
    }
}
