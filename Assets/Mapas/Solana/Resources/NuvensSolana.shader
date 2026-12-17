Shader "Hidden/ExoBeast/Solana/Nuvens"
{
    Properties
    {
        [NoScaleOffset] _Relevo ("Distancia 3D", 3D) = "" {}
        [NoScaleOffset] _Turbulencia ("Ruido 3D", 3D) = "" {}
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off
        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

        CBUFFER_START(UnityPerMaterial)
            float4 _SolanaRaioSolar;
            float _Deformacao;
            float4 _SolanaTrajeto; // deslocamento horizontal, segundos, cobertura
            float4 _SolanaCamadas; // escala, qualidade, opacidade da vista, construção
        CBUFFER_END

        float4 Vert(uint id : SV_VertexID) : SV_POSITION
        {
            return GetFullScreenTriangleVertexPosition(id);
        }

        // A orientação é fixa no mundo. Mudar o sol não move as formações.
        float3 Local(float3 v)
        {
            return float3(dot(v.xz,float2(.19867,.98007)),v.y,dot(v.xz,float2(-.98007,.19867)));
        }

        float3 Raio(float2 uv)
        {
            return normalize(ComputeWorldSpacePosition(uv,.5,UNITY_MATRIX_I_VP)-_WorldSpaceCameraPos);
        }

        float Limite(float2 uv, float3 dir)
        {
            float z = SampleSceneDepth(uv);
            #if UNITY_REVERSED_Z
            if(z < .000001) return 8000;
            #else
            if(z > .999999) return 8000;
            #endif
            return LinearEyeDepth(z, _ZBufferParams) / max(.0001,dot(-UNITY_MATRIX_V[2].xyz,dir));
        }

        float4 _SolanaVaporU, _SolanaVaporV;
        TEXTURE3D(_Relevo); SAMPLER(sampler_Relevo);
        TEXTURE3D(_Turbulencia); SAMPLER(sampler_Turbulencia);

        float4 Ruido(float3 p)
        {
            // Interpolação cúbica das coordenadas suaviza os limites das células.
            float3 a = frac(p);
            p += a*a*(3-2*a)-a;
            return SAMPLE_TEXTURE3D_LOD(_Turbulencia,sampler_Turbulencia,(p+.5)/64,0)-.5;
        }
        float Relevo(float3 p)
        {
            float3 uv = p*float3(1./4096,1./1024,1./4096)+float3(.5,0,.5);
            return (SAMPLE_TEXTURE3D_LOD(_Relevo,sampler_Relevo,uv,0).r-.5)*224;
        }

        // Ruído advectado no referencial da massa. Espessura e umidade
        // variam localmente mesmo quando o vento fica quase parado.
        float Campo(float3 p, float t, float detalhe, float baixa)
        {
            // A massa se curva em escalas distintas. Ondulações locais seguem
            // a forma principal sem alterar o transporte comum do vento.
            float fase = t*_Deformacao;
            float4 tempo = Ruido(p/154 + float3(1.72,fase*.048,fase*.029));
            float4 relevo = Ruido(p/43 + float3(-fase*.059,2.7,fase*.041));
            float3 q = p + tempo.xyz*69 + relevo.xyz*26;
            q.xz += float2(sin(p.y*.009+fase*.105),cos(p.x*.007-fase*.088))
                  * (12+17*saturate(p.y/400.))*_Deformacao;
            float d = Relevo(q) + tempo.w*62 + relevo.w*26;
            d += Ruido(p/18 + float3(3,fase*.068,-fase*.052)).w*16*detalhe;
            d = min(d,p.y*.88-21+relevo.x*21);
            return d - lerp(12,70,baixa) + _SolanaTrajeto.w*46;
        }

        half3 Paleta(half t)
        {
            // Luz difusa quente até na base. A faixa fria fica restrita ao miolo.
            half3 c = lerp(half3(.564,.518,.754),half3(.812,.680,.848),saturate(t*2.95));
            c = lerp(c,half3(.981,.755,.822),smoothstep(.29,.49,t));
            c = lerp(c,half3(1.028,.812,.752),smoothstep(.49,.61,t));
            c = lerp(c,half3(1.048,.92,.853),smoothstep(.64,.79,t));
            return lerp(c,half3(1.087,1.015,.918),smoothstep(.82,.98,t));
        }

        half4 Camada(float3 o,float3 d,float3 sol,float distancia,float baixa,bool projetar)
        {
            float t = _SolanaTrajeto.z;
            float qualidade = _SolanaCamadas.y;
            // Dois intervalos de altitude. A camada baixa também precisa
            // aceitar raios descendentes e câmeras que começam dentro dela.
            float escala = lerp(1.,.116,baixa);
            float baseY = lerp(188.,103.,baixa);
            float y = (o.y-baseY)/escala;
            float inv = rcp(abs(d.y)<.0001 ? (d.y < 0 ? -.0001 : .0001) : d.y);
            float a = -y*inv, b = (953-y)*inv;
            float inicio = max(0,min(a,b));
            float fim = min(distancia/escala,max(a,b));
            // Limites no mundo, inclusive durante uma mudança de câmera.
            float3 relativo = (o-float3(0,20,0))/escala;
            float alcance = lerp(2670.,1930.,baixa);
            float meio = -dot(relativo,d);
            float disco = meio*meio+alcance*alcance-dot(relativo,relativo);
            if(disco<=0) return 0;
            float raio = sqrt(disco);
            inicio = max(inicio,meio-raio);
            fim = min(fim,meio+raio);
            if(fim <= inicio) return 0;

            float2 trajeto = _SolanaTrajeto.xy*lerp(1.,3.55,baixa);
            float3 origem = float3(o.x/escala,y,o.z/escala);
            origem.xz -= trajeto;
            origem.xz += baixa*float2(-230,428);
            float tempo = t*lerp(1.02,1.34,baixa);
            float3 l = normalize(sol+float3(0,.28,0));
            float pertoSol = saturate(dot(d,sol));
            float passoBase = projetar ? 16 : (qualidade<.5 ? 22 : (qualidade<1.5 ? 12 : 9));
            float trans = 1;
            float x = inicio;
            float energia = 0, altura = 0, dist = 0;
            [loop] for (int k=0;k<128 && x<fim && trans>.012;k++)
            {
                float3 p = origem + d*x;
                float grosseiro = Relevo(p) - 30*baixa;
                // O mapa de distância permite avançar em trechos de ar limpo.
                if(grosseiro < -77 - 22*saturate(_SolanaTrajeto.w))
                {
                    x += passoBase*clamp(floor((-grosseiro-39)/passoBase),1.,5.);
                    continue;
                }
                float radial = length(relativo+d*x);
                float detalhe = 1.-smoothstep(850.,2380.,radial);
                float passo = min(fim-x,passoBase*lerp(1.45,1.,detalhe));
                float sd = Campo(p,tempo,detalhe,baixa);
                if(sd > -6)
                {
                    float vapor = smoothstep(-6.,13.,sd);
                    float op = 1-exp2(-vapor*passo*.094);
                    float peso = op*trans;
                    dist += peso*radial;
                    trans *= 1-op;
                    if(projetar) { x += passo; continue; }
                    float local = Campo(p+l*32,tempo,detalhe,baixa);
                    float vizinha = Relevo(p+l*92)-lerp(12,70,baixa);
                    float longa = Relevo(p+sol*194)-lerp(12,70,baixa);
                    float face = saturate(.43+(sd-local)*.021);
                    float luz = saturate(.56-local*.016);
                    float sombra = .13*smoothstep(-25,44,vizinha)+.085*smoothstep(-40,60,longa);
                    float h = saturate(p.y/560.);
                    float tom = .215+.27*face+.40*luz+.23*h-sombra;
                    energia += peso*saturate(tom);
                    altura += peso*h;
                }
                x += passo;
            }
            float alpha = 1.-trans;
            if(alpha<.002) return 0;
            float media = dist/alpha;
            float visivel = (1-smoothstep(lerp(1840.,1280.,baixa),alcance,media))*lerp(1.,.89,baixa);
            if(projetar) return half4(0,0,0,alpha*visivel);
            float h = altura/alpha;
            float brilho = energia/alpha;
            float calor = pow(pertoSol,8);
            float contra = pow(pertoSol,48);
            float borda = pow(saturate(trans),.48);
            // Reflexo quente do horizonte na base das nuvens mais distantes.
            float reflexo = .044*smoothstep(500.,1530.,media)*(1-h);
            float luz=brilho+.24*borda+reflexo;
            float degraus = luz*5.4;
            luz = lerp(luz,(floor(degraus)+smoothstep(.38,.62,frac(degraus)))/5.4,.76);
            half3 cor = Paleta(luz);
            cor += half3(.045,.022,.002)*calor;
            cor += half3(.278,.177,.133)*contra*(.33+borda);
            cor = lerp(cor,half3(.893,.772,.873),(.043+.66*smoothstep(750,2560,media))*(1-.55*h));
            alpha *= visivel;
            return half4(cor*alpha,alpha);
        }

        ENDHLSL

        Pass
        {
            Name "Vapor"
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Volume
            half4 Volume(float4 pos:SV_POSITION) : SV_Target
            {
                float2 uv = pos.xy / ceil(_ScaledScreenParams.xy/_SolanaCamadas.x);
                float3 mundo = Raio(uv);
                float limite = Limite(uv,mundo);
                if (_SolanaCamadas.x > 1)
                {
                    // Conservar leques e fios finos que dividem o mesmo pixel
                    // de meia resolução com uma abertura para o céu.
                    float2 h = (.5*(_SolanaCamadas.x-1))/_ScaledScreenParams.xy;
                    limite = max(limite, max(Limite(uv-h,mundo),Limite(uv+h,mundo)));
                    limite = max(limite,
                        max(Limite(uv+float2(h.x,-h.y),mundo),Limite(uv+float2(-h.x,h.y),mundo)));
                }
                float3 d = Local(mundo);
                if (_WorldSpaceCameraPos.y<103 && (d.y<=0 || _WorldSpaceCameraPos.y+limite*d.y<103)) return 0;
                float3 o = Local(_WorldSpaceCameraPos-float3(50,0,-12));
                float3 sol = Local(normalize(_MainLightPosition.y>.001 ? _MainLightPosition.xyz : float3(-.93833,.28872,.1902)));
                half4 perto = Camada(o,d,sol,limite,1,false);
                half4 longe = perto.a>.993 ? 0 : Camada(o,d,sol,limite,0,false);
                return d.y>=0 ? perto+longe*(1-perto.a) : longe+perto*(1-longe.a);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Composicao"
            Blend One OneMinusSrcAlpha
            ColorMask RGB
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Compor
            TEXTURE2D_X(_BlitTexture);
            half4 Compor(float4 pos:SV_POSITION) : SV_Target
            {
                float2 uv = pos.xy/_ScaledScreenParams.xy;
                float3 dir = Raio(uv);
                float limite = Limite(uv,dir);
                if (_WorldSpaceCameraPos.y<103 && _WorldSpaceCameraPos.y+limite*dir.y<103) return 0;
                half4 vapor = SAMPLE_TEXTURE2D_X_LOD(_BlitTexture,sampler_LinearClamp,uv,0);
                // A transição afeta a visibilidade local, nunca a simulação.
                float altura = smoothstep(69,112,_WorldSpaceCameraPos.y);
                float centro = 1-smoothstep(.09,.60,length(uv-.5));
                float construir = max(_SolanaCamadas.w,smoothstep(.08,.59,-dir.y));
                float protecao = altura*construir*lerp(.22,.89,centro);
                return vapor*((1-protecao)*_SolanaCamadas.z);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Eclipse"
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Eclipse
            half Eclipse(float4 pos:SV_POSITION) : SV_Target
            {
                float2 uv = pos.xy*_SolanaRaioSolar.w*float2(1,2)-.5;
                float3 u = _SolanaVaporU.xyz, v = _SolanaVaporV.xyz;
                float3 p = uv.x*u/dot(u,u)+uv.y*v/dot(v,v);
                float3 sol = _SolanaRaioSolar.xyz;
                // A origem de cada raio fica na altura da rua. O produto
                // escalar de cada eixo com a direção solar é zero.
                p -= sol*(p.y/sol.y);
                float3 o = Local(p+float3(0,20,0));
                float3 d = Local(sol);
                half baixa = Camada(o,d,d,8000,1,true).a;
                half alta = Camada(o,d,d,8000,0,true).a;
                return baixa + alta*(1-baixa);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Penumbra"
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Penumbra
            TEXTURE2D(_VaporBruto);

            // Filtro gaussiano em espaço solar. Cada leitura bilinear combina
            // quatro texels. A cidade inteira compartilha o resultado.
            half Penumbra(float4 pos:SV_POSITION) : SV_Target
            {
                float2 texel = _SolanaRaioSolar.w*float2(1,2);
                const float offsets[5] = {-3.33,-1.41,0,1.41,3.33};
                const float pesos[5] = {.094,.304,.204,.304,.094};
                half total = 0;
                UNITY_UNROLL for(int i=0;i<5;i++)
                UNITY_UNROLL for(int j=0;j<5;j++)
                {
                    float2 uv = (pos.xy+float2(offsets[i],offsets[j]))*texel;
                    total += pesos[i]*pesos[j]*SAMPLE_TEXTURE2D_LOD(_VaporBruto,sampler_LinearClamp,uv,0).r;
                }
                return total;
            }
            ENDHLSL
        }
        // Uma única vista hemisférica para todas as fachadas. Compartilha
        // densidade, trajetória e paleta com a passagem principal.
        Pass
        {
            Name "CeuNosVidros"
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Panorama
            float4 _VidroOrigem, _VidroSol;
            half4 Panorama(float4 pos:SV_POSITION):SV_Target
            {
                float2 q=pos.xy/float2(256,64);
                float a=(q.x-.5)*6.2831853;
                float ang=q.y*1.5707963;
                float3 d=Local(float3(cos(a)*cos(ang),sin(ang),sin(a)*cos(ang)));
                float3 o=Local(_VidroOrigem.xyz-float3(50,0,-12));
                float3 sol=Local(_VidroSol.xyz);
                half4 perto=Camada(o,d,sol,8000,1,false);
                half4 longe=perto.a>.993?0:Camada(o,d,sol,8000,0,false);
                return perto+longe*(1-perto.a);
            }
            ENDHLSL
        }
    }
}
