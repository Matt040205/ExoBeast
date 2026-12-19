using System;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using Object = UnityEngine.Object;

namespace ExoBeast.CharacterNPR.Editor
{
    public static class AyamePilot
    {
        public const string Root = "Assets/Personagens/Ayame/Estudio06p/";
        public const string Dir = Root + "NPR/";
        public const string PathScene = Dir + "Cenas/Ayame_06p_NPR.unity";
        const string Source = Root+"Ayame_06p_Shaders.unity";
        const string Menu = "Tools/Character NPR/";
        public const string Captures="Captures/Ayame/NPR-20261219/";
        public static LookStudio Studio => Object.FindFirstObjectByType<LookStudio>();
        static void Require(bool ok, string why){ if(!ok)throw new InvalidOperationException(why); }

        [MenuItem(Menu+"Criar piloto")]
        public static void Build()
        {
            var scene=SceneManager.GetActiveScene();
            Require(!EditorApplication.isPlayingOrWillChangePlaymode && SceneManager.sceneCount==1 &&
                !scene.isDirty && scene.path==Source && !File.Exists(PathScene) && PrefabStageUtility.GetCurrentPrefabStage()==null,"Abra a referência salva, sem um piloto existente.");
            Require(AssetDatabase.CopyAsset(Source,PathScene),"Falha ao copiar a cena");
            scene=EditorSceneManager.OpenScene(PathScene);
            var model=GameObject.Find("Ayame_06p");
            var studio=new GameObject("Estúdio NPR").AddComponent<LookStudio>();
            var look=studio.gameObject.AddComponent<CharacterLook>();
            studio.model=look;
            look.head=model.GetComponentsInChildren<Transform>().Single(t=>t.name=="Head");
            look.surfaces=model.GetComponentsInChildren<SkinnedMeshRenderer>().Select(r=>new CharacterLook.Surface{
                renderer=r,lit=r.sharedMaterials,anime=r.sharedMaterials
            }).ToArray();
            studio.view=Camera.main;
            studio.outline=studio.view.gameObject.AddComponent<OutlineCamera>();
            studio.key=GameObject.Find("Principal").GetComponent<Light>();
            studio.edge=GameObject.Find("Recorte").GetComponent<Light>();
            studio.fill=GameObject.Find("Preenchimento").GetComponent<Light>();
            studio.blocker=GameObject.CreatePrimitive(PrimitiveType.Cube);
            Object.DestroyImmediate(studio.blocker.GetComponent<Collider>());
            studio.blocker.name="Teste de oclusão";
            studio.blocker.transform.SetParent(studio.transform);
            Configure(studio);
        }

        [MenuItem(Menu+"Atualizar piloto")]
        static void UpdatePilot()
        {
            var scene=SceneManager.GetActiveScene();
            Require(scene.path==PathScene && !scene.isDirty && !EditorApplication.isPlayingOrWillChangePlaymode,"Verifique se há alterações não salvas");
            Configure(Studio);
        }

        static void Configure(LookStudio s)
        {
            if(!s.blue)
            {
                s.blue=new GameObject("Azul local").AddComponent<Light>();
                s.blue.transform.SetParent(s.transform);
                s.blue.transform.position=new Vector3(-.45f,1,.55f);
                s.blue.color=new Color(.09f,.37f,1);
                s.blue.type=LightType.Point;
                s.blue.range=2;s.blue.intensity=2;
            }
            var look=s.model;
            look.Release();
            AyameMaps.Bake(look);
            foreach(var surface in look.surfaces)
                surface.anime=surface.lit.Select(MaterialFor).ToArray();
            s.Apply();
            look.Release();
            EditorSceneManager.MarkSceneDirty(s.gameObject.scene);
            Require(EditorSceneManager.SaveScene(s.gameObject.scene),"Falha ao salvar");
            look.Refresh();
            Selection.activeGameObject=s.gameObject;
            var sv=SceneView.lastActiveSceneView;
            if(sv)sv.LookAt(new Vector3(.04f,.825f,-.12f),s.view.transform.rotation,1.08f,true,true);
        }
        static Material MaterialFor(Material source)
        {
            string part=source.name.Split('_').Last();
            bool glass=part=="Boca"||part=="Saia"||part=="Fitas";
            var shader=Shader.Find(glass?"CharacterNPR/Transparent":"CharacterNPR/Surface");
            Require(shader && shader.isSupported && !ShaderUtil.ShaderHasError(shader),"Shader inválido: "+part);
            string path=Dir+"Materiais/"+part+".mat";
            var m=AssetDatabase.LoadAssetAtPath<Material>(path);
            if(!m)
            {
                m=new Material(shader){name=part};
                AssetDatabase.CreateAsset(m,path);
            }
            m.shader=shader;
            m.shaderKeywords=Array.Empty<string>();
            m.SetTexture("_BaseMap",source.GetTexture("_BaseMap"));
            m.SetFloat("_Cull",source.GetFloat("_Cull"));
            m.renderQueue=source.renderQueue;
            var hair=part=="Cabelo"||part=="Nuca";
            var face=part=="Rosto";
            bool atlas=part=="Traje"||part=="Saia"||part=="Fitas";
            int kind=part switch {"Traje"=>0,"Rosto"=>1,"Cabelo"=>2,"Nuca"=>2,"Iris"=>3,"Saia"=>4,"Fitas"=>5,"Boca"=>6,_=>throw new ArgumentException(part)};
            m.SetFloat("_Kind",kind);
            m.SetFloat("_Width",hair?1.58f:face?.96f:kind==0?1.44f:0);
            m.SetFloat("_DistantWeight",face?.24f:.87f);
            m.SetColor("_Ink",hair?new Color(.26f,.18f,.40f,.96f):face?new Color(.78f,.44f,.41f,.83f):new Color(.47f,.205f,.46f,.92f));
            m.SetColor("_Shade",face?new Color(1,.854f,.84f):hair?new Color(.764f,.712f,.88f):
                kind==3?new Color(.99f,.9f,.9f):new Color(.773f,.675f,.836f));
            m.SetFloat("_Feather",face?.18f:hair?.16f:.14f);
            m.SetFloat("_Influence",face||kind==3||kind==6?.18f:hair?.52f:.62f);
            m.SetFloat("_Rim",hair?.094f:kind==0?.075f:glass?.024f:.012f);
            m.SetFloat("_Shine",hair?.125f:.248f);
            if(face||kind==0)
            {
                var mask=AssetDatabase.LoadAssetAtPath<Texture2D>(Dir+"Mascaras/"+(face?"RostoLR":"Regioes")+".png");
                Require(mask,"Máscara ausente");
                m.SetTexture("_Regions",mask);
                m.SetFloat("_HasMap",1);
            }
            if(atlas)
            {
                m.SetTexture("_Stars",AssetDatabase.LoadAssetAtPath<Texture2D>(Dir+"Mascaras/Estrelas.png"));
                m.SetFloat("_Rest",kind==0?.44f:kind==4?.72f:1.05f);
                m.SetFloat("_Burst",kind==0?.85f:kind==4?1.23f:1.6f);
            }
            EditorUtility.SetDirty(m);
            AssetDatabase.SaveAssetIfDirty(m);
            return m;
        }
        public static void Capture(Camera cam,string path,int w=900,int h=900)
        {
            Directory.CreateDirectory(Path.GetDirectoryName(path));
            var old=RenderTexture.active;
            var prev=cam.targetTexture;
            var rt=RenderTexture.GetTemporary(w,h,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Default,4);
            var tex=new Texture2D(w,h,TextureFormat.RGB24,false);
            try
            {
                cam.targetTexture=rt;
                cam.Render();
                RenderTexture.active=rt;
                tex.ReadPixels(new Rect(0,0,w,h),0,0);
                tex.Apply();
                File.WriteAllBytes(path,tex.EncodeToPNG());
            }
            finally
            {
                cam.targetTexture=prev;
                RenderTexture.active=old;
                RenderTexture.ReleaseTemporary(rt);
                Object.DestroyImmediate(tex);
            }
        }

        [MenuItem(Menu+"Verificar")]
        static void Verify()
        {
            var s=Studio;
            Require(!EditorApplication.isPlayingOrWillChangePlaymode && s && s.model && s.view && s.outline && s.gameObject.scene.path==PathScene && !s.rotate,"Abra o estúdio e pause a rotação");
            string dir=Captures+DateTime.Now.ToString("yyyyMMdd-HHmmss")+"/";
            Directory.CreateDirectory(dir);
            string report=dir+"verificacao.txt";
            var look=s.model;var outline=s.outline;
            var state=(s.shot,s.lighting,s.darkBackground,s.angle,s.zoom,s.lightAngle,s.obstacle);
            bool oldLook=look.anime,oldInk=outline.drawOutline;
            
            var oldDebug=look.debug;
            bool oldFace=look.useFaceMap;
            var toggles=(look.hairLight,look.stars,look.rim,s.key.enabled,s.fill.enabled,s.edge.enabled);
            float oldSkill=look.skill;
            File.WriteAllText(report,$"Head {look.head.position} F {look.head.forward} R {look.head.right} U {look.head.up}\n");
            void Shot(string name,Camera c=null,int w=900,int h=900)
            {
                s.Apply();
                int a=outline.submissions,b=outline.executions;
                Capture(c?c:s.view,dir+name+".png",w,h);
                File.AppendAllText(report,$"{name} submit={outline.submissions-a} execute={outline.executions-b}\n");
            }
            try
            {
                look.hairLight=look.stars=look.rim=s.key.enabled=s.fill.enabled=s.edge.enabled=true;
                s.angle=0;s.lightAngle=0;s.zoom=1;s.darkBackground=false;s.obstacle=false;
                s.lighting=LookStudio.Rig.Estudio;s.shot=LookStudio.Shot.Corpo;
                look.StopPulse();look.skill=0;look.debug=CharacterLook.DebugView.Final;look.useFaceMap=true;
                look.anime=false;outline.drawOutline=false;Shot("Lit");
                look.anime=true;Shot("SemLinha");
                outline.drawOutline=true;Shot("Frente");
                var other=new GameObject("Camera controle"){hideFlags=HideFlags.HideAndDontSave};
                try
                {
                    var c=other.AddComponent<Camera>(); c.CopyFrom(s.view); c.enabled=false;
                    c.transform.SetPositionAndRotation(s.view.transform.position,s.view.transform.rotation);
                    Shot("Controle",c);
                }
                finally{Object.DestroyImmediate(other);}
                foreach(var shot in new[]{LookStudio.Shot.Rosto,LookStudio.Shot.Costas,LookStudio.Shot.Perfil,LookStudio.Shot.TresQuartos,LookStudio.Shot.Traje})
                {
                    s.shot=shot;
                    look.anime=false;Shot("Lit"+shot);
                    look.anime=true;
                    if(shot==LookStudio.Shot.Traje)Shot(shot.ToString());
                }
                s.shot=LookStudio.Shot.Rosto;Shot("Rosto");
                s.shot=LookStudio.Shot.Costas;Shot("Costas");
                s.shot=LookStudio.Shot.Jogo;Shot("Jogo",null,1280,720);
                s.shot=LookStudio.Shot.Corpo;s.obstacle=true;Shot("Oclusao");
                s.obstacle=false;s.shot=LookStudio.Shot.TresQuartos;Shot("TresQuartos");
                s.shot=LookStudio.Shot.Perfil;Shot("Perfil");
                s.shot=LookStudio.Shot.Rosto;s.lighting=LookStudio.Rig.Lateral;Shot("Lateral");
                look.useFaceMap=false;Shot("Normal");look.useFaceMap=true;
                s.lightAngle=-174;Shot("LateralOposta");
                s.lightAngle=0;s.lighting=LookStudio.Rig.Estudio;
                for(int j=0;j<25;j++)
                {
                    s.lightAngle=-180+15*j;
                    Shot("Luz"+j.ToString("00"),null,600,600);
                }
                s.lightAngle=0;s.angle=-90;Shot("OutroPerfil");
                s.shot=LookStudio.Shot.Corpo;Shot("PerfilEsquerdo");
                look.anime=false;Shot("LitPerfilEsquerdo");
                look.anime=true;s.angle=0;s.shot=LookStudio.Shot.Rosto;
                s.lighting=LookStudio.Rig.Contraluz;Shot("Contra");
                s.shot=LookStudio.Shot.Corpo;s.lighting=LookStudio.Rig.Sombra;Shot("Sombra");
                s.lighting=LookStudio.Rig.Quente;Shot("Quente");
                s.lighting=LookStudio.Rig.Azul;Shot("Azul");
                s.lighting=LookStudio.Rig.Estudio;s.fill.enabled=false;Shot("SemPreenchimento");
                s.fill.enabled=true;s.edge.enabled=false;Shot("SemLuzTraseira");s.edge.enabled=true;
                look.rim=false;Shot("SemRecorte");
                look.rim=true;s.darkBackground=true;Shot("Escuro");
                look.rim=false;Shot("EscuroSemRecorte");look.rim=true;
                look.hairLight=false;Shot("SemReflexo");look.hairLight=true;
                look.stars=false;Shot("SemEstrelas");look.stars=true;
                s.lighting=LookStudio.Rig.Estudio;s.shot=LookStudio.Shot.Traje;
                s.zoom=.82f;s.darkBackground=true;look.skill=0;Shot("Repouso");
                look.skill=1;Shot("Pico");s.angle=180;Shot("Laco");
                s.angle=0;look.debug=CharacterLook.DebugView.Stars;Shot("Estrelas");
                look.debug=CharacterLook.DebugView.Regions;Shot("Regioes");
                s.shot=LookStudio.Shot.Rosto;look.debug=CharacterLook.DebugView.Face;Shot("Campo");
                look.debug=CharacterLook.DebugView.Final;
                s.shot=LookStudio.Shot.Corpo;s.zoom=1;s.darkBackground=false;look.skill=0;
                Shot("FullHD",null,1920,1080);
                Shot("QHD",null,2560,1440);
                for(int i=0;i<48;i++)
                {
                    s.angle=i*7.5f;s.zoom=1-.64f*Mathf.Sin(Mathf.PI*i/47f);
                    look.skill=Mathf.Clamp01(1.6f-Mathf.Abs(i-24)/6f);
                    Shot("Giro"+i.ToString("00"),null,540,540);
                }
            }
            finally
            {
                (look.hairLight,look.stars,look.rim,s.key.enabled,s.fill.enabled,s.edge.enabled)=toggles;
                (s.shot,s.lighting,s.darkBackground,s.angle,s.zoom,s.lightAngle,s.obstacle)=state;
                look.debug=oldDebug;look.useFaceMap=oldFace;look.anime=oldLook;look.skill=oldSkill;outline.drawOutline=oldInk;s.Apply();
                SceneView.RepaintAll();
            }
        }
    }
}
