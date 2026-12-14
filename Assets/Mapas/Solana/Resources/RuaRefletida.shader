Shader "Hidden/ExoBeast/Solana/RuaRefletida"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
        #include "../LuzSolana.hlsl"
        float4 _VidroSol;
        float3 _OlhoRua;
        float4 _RuaTinta;
        // Calcular o trecho depois do ponto de reflexão, em metros.
        // O limite independe do aspecto da tela e da posição da janela no quadro.
        float4 Caminho(float3 p,float4 plano)
        {
            float atePlano=dot(plano,float4(_OlhoRua,1));
            return float4(p-_OlhoRua+2*atePlano*plano.xyz,atePlano);
        }
        half3 Atmosfera(half3 cor,float3 raio)
        {
            float distancia=max(.001,length(raio));
            float frente=saturate(dot(raio,_VidroSol.xyz)/distancia);
            float oeste=exp2((frente-1)*8.5);
            half3 ar=lerp(half3(.75,.63,.79),half3(1.115,.632,.444),saturate(.49*frente+.85*oeste));
            float nevoa=1-exp2(-max(0,distancia-12)*(.0043+.0048*oeste));
            return lerp(cor,ar,nevoa);
        }
        half4 RuaDistante(half3 cor,float4 caminho,float corte)
        {
            if(_RuaTinta.a< -3.5)return half4(Atmosfera(cor,caminho.xyz),1);
            float trecho=length(caminho.xyz)*max(0,corte)/max(.001,corte+caminho.w);
            half peso=1-smoothstep(37,48,trecho);
            // Um fragmento apagado não pode gravar profundidade sobre a fachada ao fundo.
            clip(peso-.001h);
            return half4(cor*peso,peso);
        }
        TEXTURE2D(_RuaAtlas); SAMPLER(sampler_RuaAtlas);
        struct Entrada { float3 p:POSITION; float3 n:NORMAL; float4 c:COLOR; float2 uv:TEXCOORD0; };
        struct Saida {
            float4 clip:SV_POSITION;
            float3 p:TEXCOORD0;
            float3 n:TEXCOORD1;
            float2 uv:TEXCOORD2;
            half4 c:COLOR;
        };

        Saida Mundo(Entrada v)
        {
            Saida o;
            o.p=TransformObjectToWorld(v.p);
            o.n=TransformObjectToWorldNormal(v.n);
            o.clip=TransformWorldToHClip(o.p);
            o.uv=v.uv;
            o.c=_RuaTinta.a<0?v.c:half4(_RuaTinta.rgb,1);
            if(_RuaTinta.a< -1.5 && _RuaTinta.a> -3.5)o.c.a=1;
            return o;
        }

        half3 Pintura(Saida i)
        {
            half3 base=i.c.rgb;
            if(_RuaTinta.a>0)base*=SAMPLE_TEXTURE2D(_RuaAtlas,sampler_RuaAtlas,i.uv).rgb;
            if(_RuaTinta.a< -2.5 && _RuaTinta.a> -3.5)
            {
                half4 folha=SAMPLE_TEXTURE2D(_RuaAtlas,sampler_RuaAtlas,i.uv);
                clip(folha.a-.41h);
                base*=saturate(folha.rgb/max(.1h,folha.a));
            }
            half sol=saturate(dot(i.n,_VidroSol.xyz));
            half3 luz=lerp(half3(.58,.55,.80),half3(1.14,.97,.77),smoothstep(0,.3,sol));
            return lerp(base*luz+.048,base*1.18,1-i.c.a);
        }
        ENDHLSL
        Pass
        {
            // Câmara refletida de cada recorte com teste de profundidade.
            // O recorte no mundo impede atravessar a parede atrás do vidro.
            Name "Rua"
            ZWrite On ZTest LEqual
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex VertRua
            #pragma fragment FragRua
            float4x4 _VistaRua;
            float4 _CorteRua;
            Saida VertRua(Entrada v)
            {
                Saida o=Mundo(v);
                o.clip=mul(_VistaRua,float4(o.p,1));
                return o;
            }
            half4 FragRua(Saida i):SV_Target
            {
                clip(dot(_CorteRua,float4(i.p,1)));
                return RuaDistante(Pintura(i),Caminho(i.p,_CorteRua),dot(_CorteRua,float4(i.p,1)));
            }
            ENDHLSL
        }
        Pass
        {
            // Segunda fachada no primeiro reflexo. Nunca lê a própria captura.
            Name "Contrafachada"
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGB
            ZWrite Off Offset -1,-1
            HLSLPROGRAM
            #pragma vertex Mundo
            #pragma fragment Janela
            TEXTURE2D(_Panorama); SAMPLER(sampler_Panorama);
            float _PanoramaAtivo;
            half4 Janela(Saida i):SV_Target
            {
                float3 v=normalize(_WorldSpaceCameraPos-i.p);
                float3 n=normalize(i.n);
                float3 d=reflect(-v,n);
                float fresnel=pow(1-saturate(abs(dot(n,v))),3);
                half3 horizonte=lerp(half3(.14,.13,.24),half3(.7,.48,.59),smoothstep(-.13,.21,d.y));
                if(_PanoramaAtivo>.5 && d.y>0)
                {
                    float2 uv=float2(.5+atan2(d.z,d.x)*.15915494,asin(saturate(d.y))*.63661977);
                    half4 nuvem=SAMPLE_TEXTURE2D_LOD(_Panorama,sampler_Panorama,uv,0);
                    horizonte=lerp(horizonte,horizonte*(1-nuvem.a)+nuvem.rgb,.65);
                }
                horizonte+=half3(.51,.27,.12)*pow(saturate(dot(d,_VidroSol.xyz)),22);
                return half4(horizonte,.24+.36*fresnel);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Rua em lote"
            ZWrite On ZTest LEqual
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex LoteVert
            #pragma fragment LoteFrag
            #pragma multi_compile_instancing
            #pragma instancing_options procedural:PrepararLote
            void PrepararLote(){}
            float4x4 _ModeloRua, _ProjecoesRua[96];
            float4 _CortesRua[96], _RegioesRua[96], _IndicesRua[24];
            struct LoteSaida
            {
                float4 pos:SV_POSITION;
                float3 n:TEXCOORD0;
                float2 uv:TEXCOORD1;
                half4 c:COLOR;
                float4 caminho:TEXCOORD2;
                float distancia:TEXCOORD3;
                float4 limites:SV_ClipDistance0;
                float corte:SV_ClipDistance1;
            };
            LoteSaida LoteVert(Entrada v,uint id:SV_InstanceID)
            {
                LoteSaida o;
                int k=(int)_IndicesRua[id/4][id%4];
                float4 p=mul(_ModeloRua,float4(v.p,1));
                float4 q=mul(_ProjecoesRua[k],p);
                float4 r=_RegioesRua[k];
                o.limites=float4(q.w+q.xy,q.w-q.xy);
                o.distancia=o.corte=dot(_CortesRua[k],p);
                o.caminho=Caminho(p.xyz,_CortesRua[k]);
                o.pos=float4(q.xy*r.xy+q.w*r.zw,q.zw);
                o.n=normalize(mul((float3x3)_ModeloRua,v.n));
                o.uv=v.uv;
                o.c=_RuaTinta.a<0?v.c:half4(_RuaTinta.rgb,1);
                if(_RuaTinta.a< -1.5 && _RuaTinta.a> -3.5)o.c.a=1;
                return o;
            }
            half4 LoteFrag(LoteSaida i):SV_Target
            {
                Saida s=(Saida)0;
                s.n=i.n;s.uv=i.uv;s.c=i.c;
                return RuaDistante(Pintura(s),i.caminho,i.distancia);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Cidade distante"
            ZWrite On ZTest LEqual
            HLSLPROGRAM
            #pragma vertex FundoVert
            #pragma fragment FundoFrag
            Saida FundoVert(Entrada v)
            {
                Saida o=Mundo(v);
                o.c=v.c;
                return o;
            }
            half4 FundoFrag(Saida i):SV_Target
            {
                half sol=saturate(dot(normalize(i.n),_VidroSol.xyz));
                half3 cor=i.c.rgb*lerp(half3(.58,.55,.80),half3(1.14,.97,.77),smoothstep(0,.3,sol));
                cor=lerp(cor+.048,i.c.rgb*1.18,1-i.c.a);
                return half4(Atmosfera(cor,i.p-_WorldSpaceCameraPos),1);
            }
            ENDHLSL
        }
    }
}
