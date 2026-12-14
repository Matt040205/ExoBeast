Shader "ExoBeast/Solana/Trilhas"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent+70" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZTest LEqual ZWrite Off
            Blend SrcAlpha OneMinusSrcAlpha
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            struct Vary { float4 clip : SV_POSITION; half4 col : COLOR; };
            Vary Vert(float4 pos : POSITION, half4 color : COLOR)
            {
                Vary o;
                float3 p=TransformObjectToWorld(pos.xyz);
                // A malha inclui os desniveis entre o canal e a ponte.
                p.y+=.48;
                o.clip=TransformWorldToHClip(p);
                o.col=color;
                return o;
            }
            half4 Frag(Vary i) : SV_Target
            {
                // A camada Trilhas e comutada por TopDownCameraManager.
                // O limite evita revelar os guias ao passar pela camera do comandante.
                clip(_WorldSpaceCameraPos.y-65);
                return half4(i.col.rgb, i.col.a*.88);
            }
            ENDHLSL
        }
    }
}
