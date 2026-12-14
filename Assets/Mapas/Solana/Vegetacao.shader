Shader "ExoBeast/Solana/Vegetacao"
{
    Properties
    {
        [NoScaleOffset] _Folhas ("Silhuetas", 2D) = "white" {}
        [NoScaleOffset] _GroundMask ("Sombras do bairro", 2D) = "black" {}
        _Vento ("Força da brisa", Range(0,1)) = .72
        _Luz ("Luz nas folhas", Range(.5,1.5)) = 1
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="TransparentCutout" "Queue"="AlphaTest" }
        Cull Off
        ZWrite On
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "LuzSolana.hlsl"
        #include "Brisa.hlsl"
        CBUFFER_START(UnityPerMaterial)
            float _Vento, _Luz;
        CBUFFER_END
        TEXTURE2D(_Folhas); SAMPLER(sampler_Folhas);
        TEXTURE2D(_GroundMask); SAMPLER(sampler_GroundMask);
        struct Plant { float4 vertex:POSITION; float2 uv:TEXCOORD0; half4 tint:COLOR; };
        struct Leaf { float4 pos:SV_POSITION; float3 p:TEXCOORD0; float2 uv:TEXCOORD1; half4 tint:COLOR; half extra:TEXCOORD2; };
        Leaf Vert(Plant input)
        {
            Leaf o;
            o.p=TransformObjectToWorld(input.vertex.xyz);
            float bend=BrisaSolana(o.p.xz)*input.tint.a*_Vento;
            o.p.xz+=InclinacaoSolana(float2(.122,.068))*bend;
            o.p.y-=.014*bend*bend;
            o.pos=TransformWorldToHClip(o.p);
            // Mantém os leques principais. As folhas secundárias somem
            // aos poucos conforme diminui a projeção na tela.
            float detail=step(1.,input.uv.x);
            o.uv=input.uv-float2(detail,0);
            float px=.5*_ScaledScreenParams.y*abs(UNITY_MATRIX_P._m11)/max(.1,o.pos.w);
            o.tint=half4(input.tint.rgb*(1+.052*bend),input.tint.a);
            o.extra=detail*(1-smoothstep(2.5,10.,px));
            return o;
        }
        half4 Blade(Leaf i)
        {
            // Limita a amostra a cada recorte mesmo em ângulos rasantes.
            float2 block=float2(4,2);
            float2 cell=floor(i.uv*block);
            float2 dx=ddx(i.uv),dy=ddy(i.uv);
            float2 pad=min(.092,(abs(dx)+abs(dy))*block*.6);
            float2 uv=(cell+clamp(frac(i.uv*block),pad,1-pad))/block;
            half4 f=SAMPLE_TEXTURE2D_GRAD(_Folhas,sampler_Folhas,uv,dx,dy);
            float footprint=max(length(dx*block),length(dy*block));
            // Um plano quase de perfil não pode virar uma faixa opaca no
            // último mip. Cor e profundidade usam o mesmo recorte.
            float2 a=dx*block,b=dy*block;
            float aspect=2*abs(a.x*b.y-a.y*b.x)/max(1e-12,dot(a,a)+dot(b,b));
            float edgeOn=1.-smoothstep(.028,.153,aspect);
            float grouped=smoothstep(.042,.48,footprint);
            float threshold=lerp(.485,.315,grouped);
            clip(f.a-threshold-max(.76*edgeOn,.51*smoothstep(.60,1.5,footprint))-i.extra*(.77+.18*(1.-frac(i.uv.y*2.))));
            f.r=lerp(f.r,.52*f.a,grouped*.66);
            return f;
        }
        half4 Frag(Leaf i) : SV_Target
        {
            half4 f=Blade(i);
            if(_SolanaForcaRio<0)return 0;
            half3 pattern=saturate(f.rgb/max(.1h,f.a));
            half3 leaf=i.tint.rgb*(.62+.69*pattern.x);
            half3 petal=lerp(half3(.61,.45,.98),half3(1,.97,.84),smoothstep(.56,.93,pattern.y));
            leaf=lerp(leaf,lerp(petal,half3(1,.61,.12),pattern.z),saturate(pattern.y*1.85));
            Light sun=GetMainLight();
            half baked=SAMPLE_TEXTURE2D_LOD(_GroundMask,sampler_GroundMask,i.p.xz/400+.5,1).g;
            half shade=SombraSolana(i.p,float3(0,1,0),1-baked*.85*saturate(1-abs(i.p.y-20)*.31));
            // Segue a paleta da vista de construção em Bairro. Agrupa a luz
            // entre folhas pequenas sem descartar tufos na subida da câmera.
            half aerial=VistaDeConstrucao();
            half3 plan=0;
            UNITY_BRANCH if(aerial>0)
            {
                half3 canopy=lerp(leaf,half3(.29,.49,.194),.24);
                plan=lerp(canopy*half3(.64,.73,.87)+half3(.052,.075,.113),
                          canopy*half3(1.04,1.,.86)+half3(.057,.052,.025),shade)*_Luz;
                plan=lerp(plan,dot(plan,half3(.23,.67,.1))*.85+.055,.18);
                if(aerial>=1) return half4(plan,1);
            }
            float3 delta=_WorldSpaceCameraPos-i.p;
            float dist=max(length(delta),.001);
            float facing=saturate(dot(-delta/dist,sun.direction));
            half edge=smoothstep(.45,.99,pattern.x)*i.tint.a;
            half3 cold=leaf*half3(.61,.78,.93)+half3(.017,.046,.082);
            half3 warm=leaf*half3(1.21,1.03,.79)+half3(.06,.058,.013)+half3(.157,.122,.032)*edge*(.42+facing);
            half3 rgb=lerp(cold,warm,shade)*_Luz;
            half3 air=lerp(half3(.809,.653,.763),half3(1.115,.632,.444),facing*facing);
            half fog=1-exp2(-max(0.,dist-12)*(.0054+.0058*smoothstep(.78,.998,facing)));
            return half4(lerp(lerp(rgb,air,fog),plan,aerial),1);
        }
        float Depth(Leaf i) : SV_Target { Blade(i); return i.pos.z; }
        half4 Normals(Leaf i) : SV_Target { Blade(i); return half4(0,1,0,0); }
        ENDHLSL
        Pass
        {
            Name "Folhagem"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            ENDHLSL
        }
        Pass
        {
            Name "DepthOnly"
            Tags { "LightMode"="DepthOnly" }
            ColorMask R
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Depth
            ENDHLSL
        }
        Pass
        {
            Name "DepthNormals"
            Tags { "LightMode"="DepthNormalsOnly" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Normals
            ENDHLSL
        }
    }
}
