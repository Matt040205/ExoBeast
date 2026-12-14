Shader "Hidden/ExoBeast/ProjecaoSolana"
{
    SubShader
    {
        Pass
        {
            Cull Off ZTest Always ZWrite Off
            Blend One One
            BlendOp Max
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            float4 _SolanaProjection;
            struct Vary { float4 clip : SV_POSITION; float h : TEXCOORD0; };
            Vary Vert(float4 v : POSITION)
            {
                Vary o;
                float3 world=TransformObjectToWorld(v.xyz);
                o.h=world.y - 20.0;
                // Na base, uma projeção curta inclui as faces verticais dos apoios.
                // A máscara de sombra direta conserva a inclinação completa.
                float2 recuo = _SolanaProjection.xy * o.h;
                if (_SolanaProjection.z > 0)
                    recuo = _SolanaProjection.xy * ((o.h - .13) / max(3., length(_SolanaProjection.xy)));
                float2 uv=(world.xz + recuo) / 200.0;
                #if UNITY_UV_STARTS_AT_TOP
                    uv.y*=-1;
                #endif
                o.clip=float4(uv,.5,1);
                return o;
            }
            float4 Frag(Vary i) : SV_Target
            {
                if (_SolanaProjection.z > 0)
                {
                    // Descartar o próprio tabuleiro da ponte, calçadas e pisos planos.
                    clip(fwidth(i.h) - .04);
                    clip(i.h - .018);
                    return float4(1. - smoothstep(.14,.32,i.h),0,0,1);
                }
                clip(i.h-.35);
                return float4(0,_SolanaProjection.w,0,1);
            }
            ENDHLSL
        }
    }
}
