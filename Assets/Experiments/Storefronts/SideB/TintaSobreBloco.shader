Shader "ExoBeast/Experiments/Storefronts/Tinta sobre bloco"
{
    Properties
    {
        _MainTex("Tintas e altura do reboco (A)",2D)="white"{}
        _Relief("Altura do rejunte em metros",Range(0,.01))=.0055
        [HideInInspector] _BaseMap("Depth",2D)="white"{}
        [HideInInspector] _BaseColor("Depth",Color)=(1,1,1,1)
        [HideInInspector] _Cull("Cull",Float)=2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" }
        Pass
        {
            Name "Bloco"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma vertex vert
            #pragma fragment frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "Assets/Mapas/Solana/LuzSolana.hlsl"
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            CBUFFER_START(UnityPerMaterial)
                float _Relief;
            CBUFFER_END
            struct Input {float3 p:POSITION;float3 n:NORMAL;float2 uv:TEXCOORD0;};
            struct Vary {float4 clip:SV_POSITION;float3 p:TEXCOORD0;float3 n:TEXCOORD1;float2 uv:TEXCOORD2;};
            Vary vert(Input v)
            {
                Vary o;
                o.p=TransformObjectToWorld(v.p);
                o.n=TransformObjectToWorldNormal(v.n);
                o.clip=TransformWorldToHClip(o.p);
                o.uv=v.uv;
                return o;
            }
            half4 frag(Vary i):SV_Target
            {
                half4 pigment=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
                float3 N=normalize(i.n);
                // Perturbação em espaço de mundo. Altura e cor compartilham rigorosamente as juntas.
                float3 s=cross(ddy(i.p),N), t=cross(N,ddx(i.p));
                float det=dot(ddx(i.p),s);
                float3 slope=ddx(pigment.a)*s+ddy(pigment.a)*t;
                float3 n=normalize(N-_Relief*sign(det)*slope/max(1e-8,abs(det)));
                Light sun=GetMainLight();
                float3 v=GetCameraPositionWS()-i.p;
                float dist=length(v); v/=max(.001,dist);
                float nl=dot(n,sun.direction);
                half lit=smoothstep(.025,.145,dot(N,sun.direction))*SombraSolana(i.p,N,1.);
                half3 base=pigment.rgb;
                half3 cold=base*half3(.528,.503,.697)+half3(.095,.066,.106);
                half3 warm=base*half3(1.13,.971,.807)*(.89+.19*saturate(nl))+half3(.052,.035,.013);
                half3 c=lerp(cold,warm,lit);
                half smoothness=saturate(.50*pigment.a+.06);
                half spec=pow(saturate(dot(reflect(-v,n),sun.direction)),lerp(6.,25.,smoothness));
                c=AltasLuzesSolana(c*(1.+.46*(nl-dot(N,sun.direction)))+lit*smoothness*spec*.073);
                half haze=1.-exp2(-max(0.,dist-12.)*.0043);
                c=lerp(c,half3(.81,.653,.762),haze);
                return half4(lerp(c,base,VistaDeConstrucao()),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
