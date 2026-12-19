using UnityEngine;
using UnityEditor;

namespace ExoBeast.CharacterNPR.Editor
{
    [CustomEditor(typeof(LookStudio))]
    public sealed class StudioInspector : UnityEditor.Editor
    {
        static readonly string[] Views={"Corpo","Rosto","Costas","Perfil","Jogo","Traje","¾"};
        static readonly string[] Lights={"Estúdio","Lateral","Contraluz","Sombra","Quente","Azul local"};
        static readonly string[] Diagnostics={"Final","Cor base","Regiões","Traço","Face","Estrelas"};
        double until,nextPreview;

        [MenuItem("Tools/Character NPR/Selecionar estúdio")]
        static void SelectStudio()
        {
            var s=AyamePilot.Studio;
            if(s) { Selection.activeGameObject=s.gameObject; EditorGUIUtility.PingObject(s); }
            else Debug.Log("Abra "+AyamePilot.PathScene);
        }

        void OnEnable(){EditorApplication.update+=Animate;Undo.undoRedoPerformed+=Reapply;}
        void OnDisable(){EditorApplication.update-=Animate;Undo.undoRedoPerformed-=Reapply;}
        void Reapply(){if(target)((LookStudio)target).Apply();}
        void Animate()
        {
            if (!target || Application.isPlaying) return;
            var studio=(LookStudio)target;
            var m=studio.model;
            // In Edit Mode the shader clock otherwise only advances when the user moves the camera.
            double now=EditorApplication.timeSinceStartup;
            bool animateStars=m && m.anime && m.stars && m.isActiveAndEnabled && now>=nextPreview;
            if (studio.rotate || now<until || animateStars)
            {
                nextPreview=now+1.0/30;
                EditorApplication.QueuePlayerLoopUpdate();
                Repaint();
            }
        }

        static void Label(string name)
        {
            GUILayout.Space(7);
            EditorGUILayout.LabelField(name,EditorStyles.boldLabel);
        }
        void OnSceneGUI()
        {
            var s=(LookStudio)target;
            if(!s.model || !s.model.head || s.model.debug!=CharacterLook.DebugView.Face)return;
            var head=s.model.head;
            var color=Handles.color;
            Handles.color=Color.cyan;Handles.DrawLine(head.position,head.position+head.forward*.52f,3);
            Handles.color=Color.red;Handles.DrawLine(head.position,head.position+head.right*.32f,3);
            Handles.color=color;
        }
        public override void OnInspectorGUI()
        {
            var s=(LookStudio)target;
            var m=s.model;
            if (!m || !s.view || !s.outline) {DrawDefaultInspector();return;}
            EditorGUILayout.HelpBox("Use a aba Game para ver a câmera e comparar com a referência Lit.",MessageType.Info);
            EditorGUI.BeginChangeCheck();
            var anime=GUILayout.Toolbar(m.anime?1:0,new[]{"Referência Lit","Anime"})==1;
            Label("Câmera");
            var shot=(LookStudio.Shot)GUILayout.SelectionGrid((int)s.shot,Views,4);
            float angle=EditorGUILayout.Slider("Giro",s.angle,-180,180);
            float zoom=EditorGUILayout.Slider("Zoom",s.zoom,.5f,2);
            var rotate=GUILayout.Toggle(s.rotate,"Giro automático","Button");
            Label("Iluminação");
            var rig=(LookStudio.Rig)GUILayout.SelectionGrid((int)s.lighting,Lights,3);
            float light=EditorGUILayout.Slider("Direção",s.lightAngle,-180,180);
            bool dark=EditorGUILayout.Toggle("Fundo escuro",s.darkBackground);
            bool block=EditorGUILayout.Toggle("Oclusão",s.obstacle);
            Label("Materiais");
            EditorGUI.BeginDisabledGroup(!anime);
            bool ink=EditorGUILayout.Toggle("Contorno",s.outline.drawOutline);
            bool previous=GUILayout.Toolbar(m.previousOutline?0:1,new[]{"Traço inicial","Traço refinado"})==0;
            bool face=EditorGUILayout.Toggle("Mapa facial",m.useFaceMap);
            bool hair=EditorGUILayout.Toggle("Reflexo do cabelo",m.hairLight);
            bool rim=EditorGUILayout.Toggle("Luz de recorte",m.rim);
            bool stars=EditorGUILayout.Toggle("Estrelas",m.stars);
            float skill=EditorGUILayout.Slider("Habilidade",m.skill,0,1);
            if(GUILayout.Button("Simular pulso")) {m.Pulse();until=EditorApplication.timeSinceStartup+1.55;}
            Label("Diagnóstico");
            var debug=(CharacterLook.DebugView)GUILayout.SelectionGrid((int)m.debug,Diagnostics,3);
            if(debug==CharacterLook.DebugView.Face && s.key && m.head)
            {
                float side=Vector3.Dot(m.head.right,-s.key.transform.forward);
                EditorGUILayout.LabelField("Luz na cabeça",Mathf.Abs(side)<.12f?"Transição":side>0?"Direita • R":"Esquerda • G");
                EditorGUILayout.LabelField("Scene", "Frente em ciano e direita em vermelho");
            }
            EditorGUI.EndDisabledGroup();
            if(EditorGUI.EndChangeCheck())
            {
                Undo.RecordObjects(new Object[]{s,m,s.outline},"Estúdio da personagem");
                s.shot=shot;s.lighting=rig;s.angle=angle;s.zoom=zoom;s.darkBackground=dark;
                s.lightAngle=light;s.rotate=rotate;s.obstacle=block;
                m.anime=anime;m.previousOutline=previous;m.useFaceMap=face;m.hairLight=hair;m.rim=rim;m.skill=skill;
                m.debug=debug;m.stars=stars;s.outline.drawOutline=ink;
                s.Apply();
                SceneView.RepaintAll();
            }
            if(GUILayout.Button("Recarregar materiais editados"))m.ReloadMaterials();
            if(GUILayout.Button("Restaurar vista de frente"))
            {
                Undo.RecordObjects(new Object[]{s,m,s.outline},"Restaurar câmera");
                s.shot=LookStudio.Shot.Corpo;s.lighting=LookStudio.Rig.Estudio;
                s.darkBackground=s.obstacle=s.rotate=false;s.angle=s.lightAngle=m.skill=0;
                m.debug=CharacterLook.DebugView.Final;s.zoom=1;m.StopPulse();s.Apply();
            }
        }
    }
}
