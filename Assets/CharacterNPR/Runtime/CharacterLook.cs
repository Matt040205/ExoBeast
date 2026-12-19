using UnityEngine;

namespace ExoBeast.CharacterNPR
{
    [ExecuteAlways, DisallowMultipleComponent]
    public sealed class CharacterLook : MonoBehaviour
    {
        [System.Serializable]
        public sealed class Surface
        {
            public SkinnedMeshRenderer renderer;
            public Material[] lit, anime;
            [System.NonSerialized] public Material[] instances;
        }

        public Surface[] surfaces;
        public Transform head;
        public bool anime = true;
        [Min(0.05f)] public float height = 1.65f;
        [Range(0,1)] public float skill;
        [Tooltip("Usa a primeira curva do piloto para comparação.")]
        public bool previousOutline;
        public bool useFaceMap = true;
        public bool stars = true, hairLight = true, rim = true;
        public enum DebugView { Final, BaseColor, Regions, Outline, Face, Stars }
        public DebugView debug;
        static readonly int HeadF = Shader.PropertyToID("_HeadForward");
        static readonly int HeadR = Shader.PropertyToID("_HeadRight");
        static readonly int State = Shader.PropertyToID("_LookState");
        static readonly int Options = Shader.PropertyToID("_LookOptions");
        [System.NonSerialized] bool activeLook, ready;
        [System.NonSerialized] Vector4 lastState,lastOptions;
        [System.NonSerialized] Vector3 forward,right;
        [System.NonSerialized] float pulseStart = -10;

        void OnEnable()
        {
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.sceneSaving += BeforeSave;
            UnityEditor.SceneManagement.EditorSceneManager.sceneSaved += AfterSave;
#endif
            Refresh();
        }
#if UNITY_EDITOR
        // Non-persistent preview materials must never enter the serialized scene.
        void BeforeSave(UnityEngine.SceneManagement.Scene scene,string path)
        {
            if(gameObject.scene==scene)Release();
        }
        void AfterSave(UnityEngine.SceneManagement.Scene scene)
        {
            if(gameObject.scene==scene)Refresh();
        }
#endif
        void LateUpdate() => Refresh();
        public void Pulse() => pulseStart = Time.realtimeSinceStartup;
        public void StopPulse() => pulseStart = -10;
        public void Refresh()
        {
            if (surfaces == null || surfaces.Length == 0 || !isActiveAndEnabled) return;
            if (!ready || activeLook != anime)
            {
                foreach(var s in surfaces)
                {
                    if (s==null || !s.renderer || s.anime == null || s.lit == null || s.anime.Length!=s.lit.Length) continue;
                    if (s.instances == null)
                    {
                        s.instances = new Material[s.anime.Length];
                        for(int i=0;i<s.anime.Length;i++)
                        {
                            Material m=s.anime[i];
                            s.instances[i]=m && m.HasProperty(State)
                                ? new Material(m){name=m.name+" (NPR)", hideFlags=HideFlags.HideAndDontSave} : m;
                            var copy=s.instances[i];
                            if(copy && copy!=m && !copy.GetTexture("_Regions"))copy.SetFloat("_HasMap",0);
                        }
                    }
                    s.renderer.sharedMaterials = anime ? s.instances : s.lit;
                }
                activeLook=anime;
                ready=true;
                lastState = Vector4.negativeInfinity;
            }
            if (!anime) return;
            float age = Time.realtimeSinceStartup - pulseStart;
            float envelope = Mathf.Clamp01(Mathf.Min(age/.18f,(1.35f-age)/.65f));
            Vector4 state = new Vector4(height,Mathf.Max(skill,envelope),stars?1:0,(int)debug);
            Vector4 options = new Vector4(useFaceMap?1:0,hairLight?1:0,rim?1:0,previousOutline?1:0);
            Vector3 f = head ? head.forward : transform.forward;
            Vector3 r = head ? head.right : transform.right;
            if (state == lastState && options == lastOptions && f==forward && r==right) return;
            foreach (var s in surfaces)
            {
                if(s?.instances==null) continue;
                for(int i=0;i<s.instances.Length;i++)
                {
                    var m=s.instances[i];
                    if (!m || m==s.anime[i]) continue;
                    m.SetVector(HeadF,f); m.SetVector(HeadR,r);
                    m.SetVector(State,state); m.SetVector(Options,options);
                }
            }
            lastState=state;lastOptions=options;forward=f;right=r;
        }

        public void ReloadMaterials(){ Release(); Refresh(); }
        public void Release()
        {
            if (surfaces!=null) foreach (var s in surfaces)
            {
                if (s?.instances==null) continue;
                if(s.renderer) s.renderer.sharedMaterials=s.lit;
                for(int i=0;i<s.instances.Length;i++)
                {
                    Material m=s.instances[i];
                    if (!m || m==s.anime[i]) continue;
                    if (Application.isPlaying) Destroy(m); else DestroyImmediate(m);
                }
                s.instances=null;
            }
            ready=false;
        }
        void OnDisable()
        {
#if UNITY_EDITOR
            UnityEditor.SceneManagement.EditorSceneManager.sceneSaving -= BeforeSave;
            UnityEditor.SceneManagement.EditorSceneManager.sceneSaved -= AfterSave;
#endif
            Release();
        }
    }
}
