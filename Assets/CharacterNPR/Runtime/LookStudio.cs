using UnityEngine;
namespace ExoBeast.CharacterNPR
{
    [ExecuteAlways,DisallowMultipleComponent]
    public sealed class LookStudio : MonoBehaviour
    {
        public CharacterLook model;
        public OutlineCamera outline;
        public Camera view;
        public Light key,fill,edge,blue;
        public GameObject blocker;
        public enum Shot { Corpo, Rosto, Costas, Perfil, Jogo, Traje, TresQuartos }
        public enum Rig { Estudio, Lateral, Contraluz, Sombra, Quente, Azul }
        public Shot shot;
        public Rig lighting;
        public bool darkBackground, rotate;
        [Range(-180,180)] public float angle;
        [Range(.5f,2)] public float zoom=1;
        [Range(-180,180)] public float lightAngle;
        public bool obstacle;
        float lastTime;

        void OnEnable(){ lastTime=Time.realtimeSinceStartup; Apply(); }
        void OnDisable(){if(outline)outline.muted=false;}
        void OnValidate()
        {
#if UNITY_EDITOR
            UnityEditor.EditorApplication.delayCall -= ApplyIfEnabled;
            UnityEditor.EditorApplication.delayCall += ApplyIfEnabled;
#endif
        }
        void ApplyIfEnabled(){ if(this && isActiveAndEnabled) Apply(); }
        void Update()
        {
            if(!rotate) return;
            float now=Time.realtimeSinceStartup;
            angle=Mathf.Repeat(angle+Mathf.Min(now-lastTime,.05f)*36+180,360)-180;
            lastTime=now;
            Apply();
        }

        public void Apply()
        {
            if(!view || !model || !key || !edge || !fill) return;
            if(outline)outline.muted=!model.anime;
            model.Refresh();
            bool game=shot==Shot.Jogo;
            bool face=shot==Shot.Rosto;
            bool dress=shot==Shot.Traje;
            float yaw=shot switch { Shot.Costas=>180,Shot.Perfil=>90, Shot.TresQuartos=>32,Shot.Jogo=>180,_=>0 };
            view.orthographic=!game;
            view.orthographicSize=(face?.45f:dress?.63f:.98f)/zoom;
            view.fieldOfView=60;
            view.backgroundColor=darkBackground?new Color(.12f,.11f,.18f):new Color(.76f,.775f,.82f);
            view.transform.rotation=Quaternion.Euler(game?12:2,180+yaw+angle,0);
            Vector3 aim=game?new Vector3(0,1.5f,0):new Vector3(.04f,face?1.215f:dress?.47f:.825f,-.12f);
            view.transform.position=aim-view.transform.forward*(game?4.6f/zoom:4f);

            if(blue)blue.enabled=lighting==Rig.Azul;
            bool shadow=lighting==Rig.Sombra;
            float direction=lighting switch {Rig.Lateral=>267,Rig.Contraluz=>15,Rig.Quente=>155,_=>210};
            key.transform.rotation=Quaternion.Euler(32,direction+lightAngle,0);
            key.color=lighting==Rig.Quente?new Color(1,.72f,.48f):Color.white;
            key.intensity=shadow?.86f:.47f;
            key.shadows=shadow?LightShadows.Hard:LightShadows.None;
            fill.color=shadow?new Color(.29f,.5f,1):new Color(.93f,.96f,1);
            fill.intensity=shadow?.35f:.17f;
            edge.intensity=shadow?.16f:.37f;
            if(blocker)
            {
                blocker.SetActive(obstacle||shadow);
                blocker.GetComponent<Renderer>().shadowCastingMode=obstacle?
                    UnityEngine.Rendering.ShadowCastingMode.On:UnityEngine.Rendering.ShadowCastingMode.ShadowsOnly;
                blocker.transform.localScale=obstacle?new Vector3(.33f,2,.22f):new Vector3(2.2f,2.2f,.22f);
                blocker.transform.position=new Vector3(0,.84f,0)-(obstacle?view.transform.forward:key.transform.forward)*1.4f;
                blocker.transform.rotation=obstacle?view.transform.rotation:key.transform.rotation;
            }
        }
    }
}
