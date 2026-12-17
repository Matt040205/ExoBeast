Shader "Hidden/ExoBeast/Solana/RespingosRio"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" "RenderType"="Transparent" }
        Pass
        {
            Cull Off ZWrite Off ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGB
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"

            struct Vary { float4 clip:SV_POSITION; half4 color:COLOR; float2 uv:TEXCOORD0; };
            Vary Vert(float3 pos:POSITION, half4 color:COLOR, float2 uv:TEXCOORD0)
            {
                Vary o;
                o.clip=TransformObjectToHClip(pos);
                o.uv=uv*2.-1.;
                o.color=color;
                return o;
            }
            half4 Frag(Vary i):SV_Target
            {
                float2 p=i.uv*float2(1.26,1.);
                float d=dot(p,p);
                float brilho=1.-smoothstep(.05,.48,length(p-float2(-.24,.31)));
                float a=(1.-smoothstep(.55,1.,d))*(.59+.21*d+.3*brilho);
                return half4(lerp(i.color.rgb,1.,brilho),i.color.a*a);
            }
            ENDHLSL
        }
    }
}
