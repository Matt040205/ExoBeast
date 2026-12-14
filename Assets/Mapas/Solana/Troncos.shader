Shader "ExoBeast/Solana/Troncos"
{
    Properties
    {
        [HideInInspector] _BaseMap ("Depth", 2D) = "white" {}
        [HideInInspector] _BaseColor ("Depth", Color) = (1,1,1,1)
        [HideInInspector] _Cull ("Cull", Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" }
        Pass
        {
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "LuzSolana.hlsl"
            struct Input { float3 position:POSITION; half3 n:NORMAL; half4 tint:COLOR; };
            struct Vary { float4 pos:SV_POSITION; float3 world:TEXCOORD0; half3 n:TEXCOORD1; half3 tint:COLOR; };
            Vary Vert(Input v)
            {
                Vary o;
                o.world=TransformObjectToWorld(v.position);
                o.pos=TransformWorldToHClip(o.world);
                o.n=TransformObjectToWorldNormal(v.n);
                o.tint=v.tint.rgb;
                return o;
            }
            half4 Frag(Vary i) : SV_Target
            {
                if(_SolanaForcaRio<0)return 0;
                half3 n=normalize(i.n);
                Light sun=GetMainLight();
                float3 view=GetCameraPositionWS()-i.world;
                float dist=max(.01,length(view));
                view/=dist;
                float aerial=VistaDeConstrucao();
                // Duas faixas pintadas e um filete de luz. Casca sem mapa de relevo.
                half ndl=dot(n,sun.direction);
                half edge=1-saturate(abs(dot(n,view)));
                half shade=SombraSolana(i.world,n,.74h);
                half light=(.22h*smoothstep(-.54h,.5h,ndl)+.78h*smoothstep(.16h,.34h,ndl))*shade;
                // Pequenas áreas de cor plana atravessam a forma sem desenhar sulcos.
                float3 p=i.world*float3(3.5,1.6,3.5);
                half patchValue=sin(p.x+sin(p.y+p.z))*cos(p.z+.75*p.x+sin(p.y*1.18));
                half paintValue=.91+.086*smoothstep(-.52,-.34,patchValue)+.104*smoothstep(.24,.38,patchValue);
                half3 base=i.tint*paintValue*(.89h+.12h*smoothstep(-.5h,.14h,n.y));
                half3 ambient=base*half3(.63,.73,.83)+half3(.035,.039,.078);
                half3 warm=base*half3(1.2,1.02,.82)+half3(.062,.037,.012);
                half3 paint=lerp(ambient,warm,light);
                paint+=half3(.09,.056,.025)*smoothstep(.58,.96,ndl);
                paint+=half3(.22,.15,.072)*edge*edge*light;
                float facing=saturate(dot(-view,sun.direction));
                half3 air=lerp(half3(.809,.653,.763),half3(1.115,.632,.444),facing*facing);
                half fog=1-exp2(-max(0.,dist-12)*(.0054+.0058*smoothstep(.78,.998,facing)));
                return half4(lerp(paint,air,fog*(1-aerial)),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
