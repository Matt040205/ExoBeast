Shader "ExoBeast/Solana/Copas"
{
    Properties
    {
        [NoScaleOffset] _Ramos ("Ramos e flores", 2D) = "white" {}
        [Toggle(_CANTEIROS)] _Jardim ("Pintura de canteiros", Float) = 0
        [NoScaleOffset] _GroundMask ("Sombras do bairro", 2D) = "black" {}
        _Vento ("Força da brisa", Range(0,1)) = .72
        _Sol ("Luz nas pontas", Range(.4,1.6)) = 1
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
            float _Vento, _Sol, _Jardim;
        CBUFFER_END
        TEXTURE2D(_Ramos); SAMPLER(sampler_Ramos);
        TEXTURE2D(_GroundMask); SAMPLER(sampler_GroundMask);
        float3 _LightDirection;
        float4 _SolanaProjection;
        struct Input { float3 position:POSITION; half3 normal:NORMAL; float2 uv:TEXCOORD0; half4 tint:COLOR; };
        struct Vary { float4 pos:SV_POSITION; float3 world:TEXCOORD0; float2 uv:TEXCOORD1; half3 n:TEXCOORD2; half3 tint:COLOR; };
        Vary Vert(Input v)
        {
            Vary o;
            o.world=TransformObjectToWorld(v.position);
            float w=BrisaSolana(o.world.xz)*v.tint.a*_Vento;
            o.world.xz+=InclinacaoSolana(float2(.194,.097))*w;
            o.world.y-=.057*w*w;
            o.pos=TransformWorldToHClip(o.world);
            o.uv=v.uv;
            o.n=TransformObjectToWorldNormal(v.normal);
            o.tint=v.tint.rgb*(1+.042*w);
            return o;
        }
        Vary ShadowVert(Input v)
        {
            Vary o=Vert(v);
            float3 n=o.n*sign(dot(o.n,_LightDirection));
            o.pos=TransformWorldToHClip(ApplyShadowBias(o.world,n,_LightDirection));
            #if UNITY_REVERSED_Z
                o.pos.z=min(o.pos.z,o.pos.w*UNITY_NEAR_CLIP_VALUE);
            #else
                o.pos.z=max(o.pos.z,o.pos.w*UNITY_NEAR_CLIP_VALUE);
            #endif
            return o;
        }
        half3 Leaves(float2 uv)
        {
            float2 grid=float2(4,2), dx=ddx(uv), dy=ddy(uv);
            float2 pad=min(.105,.52*(abs(dx)+abs(dy))*grid);
            float2 tile=uv*grid;
            float2 coord=(floor(tile)+clamp(frac(tile),pad,1-pad))/grid;
            half4 f=SAMPLE_TEXTURE2D_GRAD(_Ramos,sampler_Ramos,coord,dx,dy);
            float footprint=max(length(grid*dx),length(grid*dy));
            // Planos quase de perfil não devem formar linhas sólidas no último mip.
            float2 a=dx*grid, b=dy*grid;
            float aspect=2*abs(a.x*b.y-a.y*b.x)/max(1e-12,dot(a,a)+dot(b,b));
            float profile=1-smoothstep(.043,.195,aspect);
            clip(f.a-lerp(.49,.305,smoothstep(.015,.12,footprint))
                 -max(.53*smoothstep(.26,.88,footprint),.84*profile));
            half3 color=saturate(f.rgb/max(.1h,f.a));
            #if !defined(_CANTEIROS)
            color.r=lerp(color.r,.52h,.62*smoothstep(.032,.31,footprint));
            #endif
            return color;
        }
        half4 Frag(Vary i) : SV_Target
        {
            half3 pattern=Leaves(i.uv);
            if(_SolanaForcaRio<0)return 0;
            Light sun=GetMainLight();
            float3 delta=GetCameraPositionWS()-i.world;
            float dist=max(.01,length(delta));
            float facing=saturate(dot(-delta/dist,sun.direction));
            half aerial=VistaDeConstrucao();
            half3 n=normalize(i.n);
            half up=n.y*.5+.5;
            #if defined(_CANTEIROS)
            // O atlas dos jardins já contém as cores das pétalas e folhas.
            // As sombras do chão mantêm a continuidade sob marquises e palmas.
            half cover=SAMPLE_TEXTURE2D_LOD(_GroundMask,sampler_GroundMask,i.world.xz/400+.5,1).g;
            half shadeGround=SombraSolana(i.world,n,1.h-cover*.85h);
            half light=saturate(.63h+.39h*dot(n,sun.direction)-(1.h-shadeGround)*.64h);
            half3 tint=pattern*i.tint;
            half3 shade=tint*half3(.68,.81,.98)+half3(.019,.035,.067);
            half3 lit=tint*half3(1.23,1.09,.83)+half3(.059,.036,.009);
            half3 rgb=lerp(shade,lit,light);
            rgb+=half3(.19,.119,.038)*_Sol*smoothstep(.57,.95,light)*smoothstep(.38,.9,pattern.g);
            half3 overhead=lerp(rgb,pattern,.16);
            #else
            half value=pattern.r-.51h;
            half incidence=dot(n,sun.direction);
            half sombra=SombraSolana(i.world,n,1.h);
            half d=incidence*.54+up*.58+value*.39-(1.h-sombra)*.31;
            half sunlit=smoothstep(.63,.77,d);
            half edge=smoothstep(.84,1.13,d)*(.35+.65*facing);
            half oak=1-smoothstep(.201,.34,i.tint.r);
            half3 tint=i.tint*(.98+.64*value);
            half3 low=tint*half3(.47,.64,.92)+half3(.018,.058,.11);
            half3 mid=tint*half3(.94,1.,.86)+half3(.018,.046,.027);
            half3 high=tint*half3(1.32,1.1,.72)+half3(.211,.13,.055);
            half3 rgb=lerp(low,mid,smoothstep(.13,.72,d));
            rgb=lerp(rgb,high,sunlit*(.89-.22*oak));
            rgb+=half3(.147,.096,.03)*facing*facing*smoothstep(.35,.75,d);
            rgb+=half3(.236,.163,.054)*edge*_Sol;
            half3 violet=lerp(half3(.28,.18,.508),half3(.766,.583,.97),
                                saturate(.26+up*.36+sunlit*.34+value*.68));
            violet+=half3(.271,.221,.105)*(pattern.b+.48*edge);
            rgb=lerp(rgb,violet,saturate(pattern.g*1.3));
            half3 overhead=lerp(rgb,i.tint+half3(.023,.045,.03),.28*(1-pattern.g));
            overhead=lerp(overhead,overhead*half3(.76,.85,1.05)+half3(.01,.012,.048),oak*(1-pattern.g));
            #endif
            half3 air=lerp(half3(.809,.653,.763),half3(1.115,.632,.444),facing*facing);
            half fog=1-exp2(-max(0.,dist-12)*(.0054+.0058*smoothstep(.78,.998,facing)));
            return half4(lerp(lerp(AltasLuzesSolana(rgb),air,fog),overhead,aerial),1);
        }
        float Depth(Vary i) : SV_Target { Leaves(i.uv); return i.pos.z; }
        half4 Normals(Vary i) : SV_Target { Leaves(i.uv); return half4(normalize(i.n),0); }

        // Máscara estática distante em Sombras.png. Sem deslocamento de vento.
        Vary Poente(Input v)
        {
            Vary o=(Vary)0;
            o.pos=ProjetarSol(TransformObjectToWorld(v.position));
            o.uv=v.uv;
            return o;
        }
        Vary Project(Input v)
        {
            Vary o=(Vary)0;
            float3 world=TransformObjectToWorld(v.position);
            float2 xy=(world.xz+_SolanaProjection.xy*(world.y-20.))/200.;
            #if UNITY_UV_STARTS_AT_TOP
                xy.y*=-1;
            #endif
            o.pos=float4(xy,.5,1);
            o.uv=v.uv;
            o.world=world;
            return o;
        }
        half4 Mask(Vary i) : SV_Target
        {
            clip(i.world.y-20.35);
            half tone=Leaves(i.uv).r;
            return half4(0,_SolanaProjection.w*(.48+.21*tone),0,1);
        }
        ENDHLSL
        Pass
        {
            Name "Folhas"
            Tags { "LightMode"="UniversalForwardOnly" }
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma shader_feature_local_fragment _CANTEIROS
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
        Pass
        {
            Name "ShadowCaster"
            Tags { "LightMode"="ShadowCaster" }
            ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma vertex ShadowVert
            #pragma fragment Depth
            ENDHLSL
        }
        Pass
        {
            Name "ProfundidadePoente"
            Tags { "LightMode"="SolanaDepth" }
            ZTest LEqual ColorMask 0
            HLSLPROGRAM
            #pragma vertex Poente
            #pragma fragment Depth
            ENDHLSL
        }
        Pass
        {
            Name "ProjetarCopas"
            Tags { "LightMode"="SolanaMask" }
            ZTest Always ZWrite Off
            Blend One One
            BlendOp Max
            HLSLPROGRAM
            #pragma vertex Project
            #pragma fragment Mask
            ENDHLSL
        }
    }
}
