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
    IEnumerator Start()
    {
        start=Time.realtimeSinceStartup;
        dir=Path.GetFullPath(Application.dataPath+"/../../Detail")+"/";
        Directory.CreateDirectory(dir);
        File.WriteAllText(dir+"checks.txt","");
        Application.runInBackground=true;
        QualitySettings.vSyncCount=0;
        Select();
        Time.captureDeltaTime=1f/30;
        for(int i=0;i<8;i++)yield return end;
        Log($"{Screen.width}x{Screen.height} RT={target.width}x{target.height} MSAA={target.antiAliasing}");
        int before=s.outline.executions;
        Test(look.anime && !look.previousOutline,"default refined");
        look.stars=false;
        foreach(var pose in new[]{LookStudio.Shot.Rosto,LookStudio.Shot.Corpo,LookStudio.Shot.Costas,LookStudio.Shot.TresQuartos,LookStudio.Shot.Jogo})
        {
            s.shot=pose;
            foreach(int mode in new[]{0,1,2})
            {
                s.outline.drawOutline=mode!=0;
                look.previousOutline=mode==1;
                s.Apply();int passes=s.outline.executions;
                yield return end;
                Test(s.outline.executions-passes==(mode==0?0:1),pose+" "+mode);
                Snap(pose.ToString()+mode);
            }
        }
        s.obstacle=true;s.Apply();yield return end;Snap("Oclusao");
        s.obstacle=false;s.angle=180;s.Apply();yield return end;Snap("JogoFrente");
        s.angle=0;s.shot=LookStudio.Shot.Traje;s.darkBackground=true;s.zoom=1.02f;
        s.Apply();yield return end;Snap("SemBrilho");
        look.stars=true;
        for(int i=0;i<240;i++)
        {
            float t=i/30f;
            s.angle=180*Mathf.SmoothStep(0,1,Mathf.InverseLerp(3.1f,4.9f,t));
            float phase=t<4?t:t-4.4f;
            look.skill=Mathf.SmoothStep(0,1,Mathf.InverseLerp(1.45f,1.75f,phase))-
                Mathf.SmoothStep(0,1,Mathf.InverseLerp(2.28f,3.02f,phase));
            s.Apply();yield return end;Snap("Brilho"+i.ToString("000"));
        }
        look.skill=0;look.stars=false;s.Apply();yield return end;Snap("SemBrilhoCostas");
        look.stars=true;s.angle=0;s.shot=LookStudio.Shot.Corpo;s.zoom=1;s.darkBackground=false;
        s.Apply();yield return end;Snap("Frente");
        s.shot=LookStudio.Shot.Costas;s.Apply();yield return end;Snap("Verso");
        s.shot=LookStudio.Shot.Jogo;s.Apply();yield return end;Snap("Distancia");
        look.skill=1;s.Apply();yield return end;Snap("DistanciaPico");
        look.skill=0;
        s.lighting=LookStudio.Rig.Sombra;s.shot=LookStudio.Shot.Traje;s.Apply();yield return end;Snap("Sombra");
        Test(Clones()==9,"local materials="+Clones());
        Test(look.surfaces.All(a=>a.instances.All(m=>m.shader.isSupported)),"shader support");
        s.view.targetTexture=null;target.Release();Destroy(target);target=null;rec.enabled=false;
        Log("DONE errors="+errors);Application.Quit(errors==0?0:2);
    }
}
