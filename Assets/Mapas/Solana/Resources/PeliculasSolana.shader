Shader "Hidden/ExoBeast/Solana/Peliculas"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Pass
        {
            Cull Off ZTest LEqual ZWrite Off Offset 0,-2
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGB
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../LuzSolana.hlsl"
            TEXTURE2D(_VidroCeu); SAMPLER(sampler_VidroCeu);
            TEXTURE2D(_FachadaA); TEXTURE2D(_FachadaB);
            TEXTURE2D(_VidroRua);
            float4 _VidroSol;
            float4x4 _TelaRua;
            float4 _PlanosRua[96], _RetangulosRua[96];
            float _TotalRua, _EspessuraPlano;
            float2 _PassoRua;
            float4x4 _MatrizA, _MatrizB;
            float4 _PlanoA, _PlanoB, _AlcanceVidro, _AlcancePlano;
            float _Diagnostico, _TemNuvens, _Capturas, _MisturaA, _MisturaB;
            struct In { float3 p:POSITION; float3 n:NORMAL; half4 cor:COLOR; float2 tipo:TEXCOORD0; };
            struct Out { float4 clip:SV_POSITION; float3 p:TEXCOORD0; float3 n:TEXCOORD1; half4 cor:COLOR; float2 tipo:TEXCOORD2; nointerpolation float4 tile:TEXCOORD3; };
            Out Vert(In v)
            {
                Out o;
                o.p=TransformObjectToWorld(v.p);
                o.clip=TransformWorldToHClip(o.p);
                o.n=TransformObjectToWorldNormal(v.n);
                o.cor=v.cor;o.tipo=v.tipo;
                // Escolher o recorte uma vez por vértice. Uma faixa pode
                // estar alguns milímetros à frente do seu próprio painel.
                o.tile=0;
                float3 normal=normalize(o.n);
                if(dot(_WorldSpaceCameraPos-o.p,normal)<0)normal=-normal;
                float menor=_EspessuraPlano;
                [loop] for(int k=0;k<(int)_TotalRua;k++)
                {
                    float4 plano=_PlanosRua[k];
                    float distancia=abs(dot(plano,float4(o.p,1)));
                    if(dot(normal,plano.xyz)>.9998 && distancia<menor)
                    {
                        o.tile=_RetangulosRua[k];
                        menor=distancia;
                        if(distancia<.0005)break;
                    }
                }
                return o;
            }

            half3 Horizonte(float3 d,half direto)
            {
                float frente=dot(normalize(_VidroSol.xz),d.xz);
                float oeste=smoothstep(-.8,.94,frente);
                float elevacao=asin(clamp(d.y,-1,1));
                half3 baixo=lerp(half3(.985,.747,.706),half3(1.06,.84,.613),oeste);
                half3 meio=lerp(half3(.56,.59,.851),half3(1.013,.638,.726),oeste);
                half3 ceu=lerp(baixo,meio,smoothstep(-.04,.345,elevacao));
                ceu=lerp(ceu,half3(.27,.397,.742),smoothstep(.28,.93,elevacao));
                ceu=lerp(half3(.285,.252,.409),ceu,smoothstep(-.25,.02,d.y));
                float ds=max(0.,1-dot(d,_VidroSol.xyz));
                ceu=lerp(ceu,half3(1.07,.79,.52),exp2(-ds*20)*.88);
                ceu+=half3(1.35,.98,.64)*direto*(1-smoothstep(.0008,.0015,ds)+.27*exp2(-ds*163));
                if(_TemNuvens>.5 && d.y>0)
                {
                    float2 uv=float2(.5+atan2(d.z,d.x)*.15915494,elevacao*.63661977);
                    half4 nuvens=SAMPLE_TEXTURE2D_LOD(_VidroCeu,sampler_VidroCeu,uv,0);
                    ceu=ceu*(1-nuvens.a)+nuvens.rgb;
                }
                return ceu;
            }

            half3 Rua(float3 p,float4 tile,half3 ceu)
            {
                if(tile.x<=0)return ceu;
                float4 q=mul(_TelaRua,float4(p,1));
                float2 uv=q.xy/max(.0001,q.w)*tile.xy+tile.zw;
                // Reconstruir dentro da margem do recorte sem misturar outras vitrines.
                float2 x=_PassoRua, y=float2(x.x,-x.y);
                half4 rua=.25h*(SAMPLE_TEXTURE2D_LOD(_VidroRua,sampler_LinearClamp,uv+x,0)
                               +SAMPLE_TEXTURE2D_LOD(_VidroRua,sampler_LinearClamp,uv-x,0)
                               +SAMPLE_TEXTURE2D_LOD(_VidroRua,sampler_LinearClamp,uv+y,0)
                               +SAMPLE_TEXTURE2D_LOD(_VidroRua,sampler_LinearClamp,uv-y,0));
                return rua.rgb+ceu*(1-rua.a);
            }

            float2 UV(float4 q)
            {
                float2 uv=q.xy/q.w*.5+.5;
                #if UNITY_UV_STARTS_AT_TOP
                uv.y=1-uv.y;
                #endif
                return uv;
            }
            bool Coincide(float4 plano,float3 p,float3 n)
            {
                return dot(n,plano.xyz)>.9998 && abs(dot(plano,float4(p,1)))<_EspessuraPlano;
            }
            half Borda(float2 uv)
            {
                float2 d=min(uv,1-uv);
                return smoothstep(0,.003,min(d.x,d.y));
            }
            half4 Frag(Out i):SV_Target
            {
                float3 p=i.p;
                float3 vista=_WorldSpaceCameraPos-p;
                float dist=max(.001,length(vista));
                vista/=dist;
                float3 n=normalize(i.n);
                n*=dot(vista,n)<0?-1:1;
                float3 d=reflect(-vista,n);
                int classe=(int)round(i.tipo.x);
                bool carro=classe==4;
                float2 vidro=carro?_AlcanceVidro.zw:_AlcanceVidro.xy;
                float2 plano=carro?_AlcancePlano.zw:_AlcancePlano.xy;
                float visivel=(1-smoothstep(vidro.x,vidro.y,dist))*(1-VistaDeConstrucao());
                // Um perfil visto exatamente de lado pode cobrir um único
                // subpixel alternado, antes de virar para a outra face.
                visivel*=smoothstep(.002,.006,abs(dot(vista,n)));
                if(visivel<.001)discard;
                if(_Diagnostico>.5 && _Diagnostico<1.5)
                {
                    half3 cor=classe==1?half3(0,1,.86):classe==2?half3(1,.42,.04):
                        classe==3?half3(.46,.24,1):half3(.24,1,.18);
                    return half4(i.tipo.y>.5?half3(1,.05,.53):cor,1);
                }
                half fresnel=pow(1-saturate(dot(vista,n)),3);
                half direto=TransmissaoSolana(p)*SombraDaCidade(p,n,1);
                half3 ceu=Horizonte(d,direto);
                float4 ponto=float4(p,1);
                half4 face=0;
                half mistura=0;
                if(_Capturas>.5 && Coincide(_PlanoA,p,n))
                {
                    float2 uv=UV(mul(_MatrizA,ponto));
                    face=SAMPLE_TEXTURE2D_LOD(_FachadaA,sampler_LinearClamp,uv,0);
                    mistura=_MisturaA*Borda(uv);
                }
                else if(_Capturas>1.5 && Coincide(_PlanoB,p,n))
                {
                    float2 uv=UV(mul(_MatrizB,ponto));
                    face=SAMPLE_TEXTURE2D_LOD(_FachadaB,sampler_LinearClamp,uv,0);
                    mistura=_MisturaB*Borda(uv);
                }
                mistura*=1-smoothstep(plano.x,plano.y,dist);
                if(_Diagnostico>1.5)
                {
                    if(mistura>=.999)return half4(0,1,1,1);
                    return i.tile.x>0?half4(0,1,0,1):half4(1,0,1,1);
                }
                half3 ambiente=face.rgb+ceu*(1-saturate(face.a));
                UNITY_BRANCH if(mistura<.999)
                    ambiente=lerp(Rua(p,i.tile,ceu),ambiente,mistura);
                half3 base=i.cor.rgb*lerp(half3(.75,.69,.89),half3(1.03,.95,.88),
                    direto*saturate(5*dot(n,_VidroSol.xyz)))+half3(.026,.027,.052);
                half intensidade=classe==1?.52:classe==2?.32:classe==3?.62:.49;
                half3 cor=classe==1?half3(1,.95,1):classe==2?half3(.94,.93,1):
                    classe==3?half3(.86,.94,1.03):half3(.79,.82,.99);
                half3 reflexo=ambiente*cor;
                reflexo=lerp(reflexo,ceu*cor,.075+.115*smoothstep(32,85,dist));
                half3 final=lerp(base,reflexo,intensidade+.24*fresnel);
                final=lerp(final,i.cor.rgb*1.2,1-i.cor.a);
                final+=half3(.15,.079,.035)*fresnel*direto;
                return half4(AltasLuzesSolana(final),visivel);
            }
            ENDHLSL
        }
    }
}
