Shader "CharacterNPR/Surface"
{
 Properties
 {
   [MainTexture] _BaseMap("Pintura",2D)="white"{}
   [MainColor] _BaseColor("Base",Color)=(1,1,1,1)
   [Enum(Tecido,0,Rosto,1,Cabelo,2,Iris,3,Saia,4,Fitas,5,Boca,6)] _Kind("Superfície",Float)=0
   [NoScaleOffset] _Regions("Regiões ou campo facial",2D)="white"{}
   [NoScaleOffset] _Stars("Estrelas",2D)="black"{}
   [ToggleUI] _HasMap("Usar dados por região",Float)=0
   [Header(Luz)]
   _Shade("Sombra",Color)=(.72,.68,.82,1)
   _Threshold("Limiar",Range(-1,1))=.12
   _Feather("Transição",Range(.01,.65))=.15
   _Influence("Cor do ambiente",Range(0,1))=.55
   _Shine("Reflexos",Range(0,1))=.36
   _Rim("Recorte",Range(0,.35))=.12
   [Header(Traco)]
   _Ink("Tinta",Color)=(.25,.15,.38,.94)
   _Width("Espessura a 1080p",Range(0,5))=1.65
   _DistantWeight("Presença à distância",Range(0,1))=.8
   [Header(Celestial)]
   _Glow("Luz das estrelas",Color)=(1,.84,.96,1)
   _Rest("Repouso",Range(0,2))=0
   _Burst("Habilidade",Range(0,3))=0
   [HideInInspector] _LookState("Estado",Vector)=(1.65,0,1,0)
   [HideInInspector] _LookOptions("Opções",Vector)=(1,1,1,0)
   [HideInInspector] _HeadForward("Frente",Vector)=(0,0,1,0)
   [HideInInspector] _HeadRight("Direita",Vector)=(1,0,0,0)
   [Enum(UnityEngine.Rendering.CullMode)] _Cull("Descarte de faces",Float)=0
 }
 SubShader
 {
  Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry"}
  HLSLINCLUDE
  #include "Inputs.hlsl"
  ENDHLSL
  Pass
  {
   Name "Paint"
   Tags {"LightMode"="UniversalForwardOnly"}
   Cull [_Cull]
   ZWrite On
   HLSLPROGRAM
   #pragma target 3.5
   #pragma vertex SurfaceVert
   #pragma fragment SurfaceFrag
   #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
   #pragma multi_compile _ _ADDITIONAL_LIGHTS
   #pragma multi_compile _ _CLUSTER_LIGHT_LOOP
   #pragma multi_compile_fog
   
   #include "Surface.hlsl"
   ENDHLSL
  }
  Pass
  {
   Name "Ink"
   Tags {"LightMode"="CharacterNPROutline"}
   Cull Front ZWrite Off ZTest LEqual
   Blend SrcAlpha OneMinusSrcAlpha
   HLSLPROGRAM
   #pragma vertex LineVert
   #pragma fragment LineFrag
   #include "Outline.hlsl"
   ENDHLSL
  }
  Pass
  {
   Name "Depth"
   Tags {"LightMode"="DepthOnly"}
   Cull [_Cull] ZWrite On ColorMask 0
   HLSLPROGRAM
   #pragma vertex DepthVert
   #pragma fragment DepthFrag
   float4 DepthVert(float4 pos:POSITION):SV_POSITION {return TransformObjectToHClip(pos.xyz);}
   half4 DepthFrag():SV_Target {return 0;}
   ENDHLSL
  }
  Pass
  {
   Name "DepthNormals"
   Tags {"LightMode"="DepthNormalsOnly"}
   Cull [_Cull] ZWrite On
   HLSLPROGRAM
   #pragma target 3.5
   #pragma vertex DepthNormalsVertex
   #pragma fragment DepthNormalsFragment
   #include_with_pragmas "Packages/com.unity.render-pipelines.universal/ShaderLibrary/RenderingLayers.hlsl"
   #include "Packages/com.unity.render-pipelines.universal/Shaders/DepthNormalsPass.hlsl"
   ENDHLSL
  }
  Pass
  {
   Name "Shadow"
   Tags {"LightMode"="ShadowCaster"}
   Cull [_Cull] ZWrite On ColorMask 0
   HLSLPROGRAM
   #pragma vertex ShadowVert
   #pragma fragment ShadowFrag
   #pragma multi_compile_vertex _ _CASTING_PUNCTUAL_LIGHT_SHADOW
   #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Shadows.hlsl"
   float3 _LightDirection;
   float3 _LightPosition;
   float4 ShadowVert(float4 vertex:POSITION,float3 normal:NORMAL):SV_POSITION
   {
      float3 pos=TransformObjectToWorld(vertex.xyz);
      float3 n=TransformObjectToWorldNormal(normal);
      #if _CASTING_PUNCTUAL_LIGHT_SHADOW
      float3 l=normalize(_LightPosition-pos);
      #else
      float3 l=_LightDirection;
      #endif
      return ApplyShadowClamping(TransformWorldToHClip(ApplyShadowBias(pos,n,l)));
   }
   half4 ShadowFrag():SV_TARGET { return 0; }
   ENDHLSL
  }
 }
}
