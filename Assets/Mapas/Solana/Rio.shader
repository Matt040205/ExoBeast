Shader "ExoBeast/Solana/Rio"
{
    Properties
    {
        [NoScaleOffset] _DepthMap ("Profundidade do canal", 2D) = "white" {}
        [NoScaleOffset] _Banks ("Margens e distância à terra", 2D) = "black" {}
        _Reflection ("Reflexo da paisagem", Range(0,1.5)) = 1
        _SunTrail ("Caminho do sol", Range(0,2)) = 1
        _Lace ("Espuma nas margens", Range(0,2)) = 1
        [HideInInspector] _DepthRect ("Área do leito", Vector) = (-40,-201,96,512)
        [HideInInspector] _DepthRange ("Fundo máximo", Float) = 4.5
        _Current ("Correnteza", Range(0,2)) = .93
        _Chop ("Ondulação", Range(.1,2)) = 1
        _Sediment ("Sedimentos", Range(0,1)) = .77
        _Streaks ("Fios de espuma na corrente", Range(0,2)) = 1
        _Oil ("Película de óleo", Range(0,2)) = 1
        _Debris ("Resíduos flutuantes", Range(0,1)) = .86
    }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "Queue"="Geometry+15" "RenderType"="Opaque"}
        Pass
        {
            Name "Rio"
            // Ver terreno e rampa já desenhados na fila Geometry. Conservar o teste
            // e a escrita de profundidade mesmo na borda ligeiramente translúcida.
            Blend SrcAlpha OneMinusSrcAlpha, One OneMinusSrcAlpha
            ZWrite On
            Tags {"LightMode"="UniversalForwardOnly"}
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "LuzSolana.hlsl"
            #include "Brisa.hlsl"

            TEXTURE2D(_SolanaReflexoRio);
            float4x4 _SolanaMatrizRio;
            TEXTURE2D(_DepthMap); SAMPLER(sampler_DepthMap);
            TEXTURE2D(_Banks); SAMPLER(sampler_Banks);
            CBUFFER_START(UnityPerMaterial)
                float4 _DepthRect;
                float _DepthRange;
                float _Current, _Chop, _Sediment;
                float _Reflection, _SunTrail, _Lace;
                float _Streaks, _Oil, _Debris;
            CBUFFER_END

            struct Vary {float4 clip:SV_POSITION; float3 pos:TEXCOORD0;};
            Vary Vert(float3 pos:POSITION)
            {
                Vary o;
                o.pos=TransformObjectToWorld(pos);
                o.clip=TransformWorldToHClip(o.pos);
                return o;
            }
            float hash21(float2 p)
            {
                float3 u=frac(p.xyx*float3(.1031,.1030,.0973));
                u+=dot(u,u.yzx+33.33);
                return frac((u.x+u.y)*u.z);
            }
            // Interpolação cúbica e as duas derivadas da mesma onda.
            float3 ripple(float2 p)
            {
                float2 i=floor(p), f=frac(p), w=f*f*(3.-2.*f);
                float a=hash21(i), b=hash21(i+float2(1,0)), c=hash21(i+float2(0,1)), d=hash21(i+1.);
                float k=d-c-b+a;
                return float3(a+(b-a)*w.x+(c-a)*w.y+k*w.x*w.y, 6.*f*(1.-f)*(float2(b-a,c-a)+k*w.yx));
            }
            float band(float x,float start,float end,float width)
            {
                return smoothstep(start-width,start,x)*(1.-smoothstep(end,end+width,x));
            }
            // Reflexo dos dois arcos nas coordenadas do viaduto, sem outra câmera.
            float span(float3 pos,float3 ray,float z)
            {
                float t=(z-pos.z)/((ray.z<0.?-1.:1.)*max(.025,abs(ray.z)));
                float2 p=pos.xy+ray.xy*t;
                float u=(p.x-18.27)/11.78;
                float arch=17.35-5.19*u*u;
                float pier=band(abs(p.x-18.27),11.81,14.07,.19)*step(p.y,19.);
                float rib=band(p.y,arch,arch+.95,.21)*step(abs(u),1.);
                float deck=band(p.y,18.87,20.77,.18);
                return saturate(pier+rib+deck)*band(p.x,-5.86,45.55,.2)*step(0.,t)*step(10.6,p.y);
            }

            // O alfa do perfil guarda a raiz da distância horizontal à terra.
            float shore(float2 uv)
            {
                float a=SAMPLE_TEXTURE2D_LOD(_Banks,sampler_Banks,uv.yx,0).a;
                return a*a*24.;
            }

            // Avançar a distância livre até a outra margem. A silhueta do
            // bosque se desloca com a paralaxe, inclusive fora da tela.
            float3 landscape(float2 uv,float edge,float3 ray,float3 sky,float footprint)
            {
                float2 stepUV=ray.xz/_DepthRect.zw;
                float d=edge;
                UNITY_UNROLL for(int j=0;j<3;j++)
                    d+=shore(uv+stepUV*d);
                float2 hit=uv+stepUV*d;
                float miss=shore(hit);
                float h=max(.12,(d+2.35)*ray.y);
                float2 st=float2(hit.y,clamp(h/48.,.008,.492));
                float lod=clamp(log2(max(1.,footprint*8.))+d*.037,.45,2.8);
                float3 west=SAMPLE_TEXTURE2D_LOD(_Banks,sampler_Banks,st,lod).rgb;
                float3 east=SAMPLE_TEXTURE2D_LOD(_Banks,sampler_Banks,st+float2(0,.5),lod).rgb;
                float3 bank=lerp(west,east,smoothstep(-.26,.26,ray.x));
                float mask=smoothstep(.06,.31,max(bank.r,max(bank.g,bank.b)));
                mask*=(1.-smoothstep(12.,23.,h))*(1.-smoothstep(.15,6.8,miss));
                // Atenuar a projeção lateral ao enxergar a curva no fim do canal.
                float along=1.-smoothstep(.06,.59,abs(ray.x));
                mask*=1.-along*smoothstep(7.,31.,d)*.91;
                mask*=smoothstep(0.,.018,min(hit.y,1.-hit.y))*(1.-smoothstep(.72,.98,ray.y));
                return lerp(sky,bank*float3(.808,.76,.88)+float3(.116,.114,.157),mask*.88);
            }

            float _SolanaTotalOndas;
            float4 _SolanaPassosRio[4], _SolanaEntradasRio[4];
            float4 _SolanaPernasRio[4], _SolanaPulsosRio[4], _SolanaContatoRio[4];

            // Compensar a perda de contraste no meio de cada mistura. Sem isso a
            // espuma e as pequenas ondas desapareceriam duas vezes por ciclo.
            float3 mixWave(float3 a,float3 b,float weight,float gain)
            {
                float3 r=lerp(a,b,weight);
                return float3(saturate(.5+(r.x-.5)*gain),r.yz*gain);
            }

            // xy inclina o reflexo, z representa espuma e w sedimento revolvido.
            float4 disturbances(float2 p,float2 flow,float t,float aa,float3 V,out float contato)
            {
                float4 wave=0.;
                contato=0.;
                UNITY_LOOP for (int k=0;k<(int)_SolanaTotalOndas;k++)
                {
                    float4 entry=_SolanaEntradasRio[k];
                    float age=entry.z;
                    float2 estado=_SolanaContatoRio[k].xy;
                    float impacto=estado.y;
                    float2 d=p-entry.xy-flow*(age*.44);
                    float r=length(d);
                    float front=r-.105-(.86+.54*impacto)*age;
                    float pulse=(1.-smoothstep(.35,1.,age))*exp2(-96.*front*front)*impacto;
                    wave.xy+=d/max(.01,r)*(.094*pulse*sin(37.*front));
                    wave.z+=pulse*(.36+.34*cos(39.*front));
                    float splash=smoothstep(.56,.83,ripple(d*16.+age*2.).x);
                    wave.z+=impacto*splash*(1.-smoothstep(.1,.48,age))*
                            (1.-smoothstep(.04,.26,abs(front-.13)));
                    wave.w+=saturate(1.-r)*saturate(1.-age);

                    float4 actor=_SolanaPassosRio[k];
                    float speed=length(actor.zw);
                    float2 forwardDir=actor.zw/max(.1,speed);
                    float2 offset=p-actor.xy;
                    float behind=-dot(offset,forwardDir);
                    // Seguir o trecho do raio de visão entre a superfície e as botas.
                    // Assim a transparência fica restrita ao contato mesmo em ângulo baixo.
                    UNITY_BRANCH if (dot(offset,offset)<5. && estado.x>0.)
                    {
                        float4 feet=_SolanaPernasRio[k];
                        float2 path=V.xz*min(.36,estado.x)/max(.21,V.y);
                        float inv=rcp(max(.001,dot(path,path)));
                        float2 a=p-feet.xy, b=p-feet.zw;
                        float2 da=a-path*saturate(dot(a,path)*inv);
                        float2 db=b-path*saturate(dot(b,path)*inv);
                        float faixa=sqrt(min(dot(da,da),dot(db,db)));
                        float tornozelo=sqrt(min(dot(a,a),dot(b,b)));
                        float umido=smoothstep(.015,.12,estado.x);
                        contato=max(contato,umido*(1.-smoothstep(.075,.28,faixa)));
                        float ruido=ripple(p*10.+float2(.42,-.92)*t).x;
                        float borda=abs(tornozelo-.105-.043*ruido);
                        float orla=1.-smoothstep(.004,.039+aa,borda);
                        wave.z+=orla*(.17+.62*ruido)*umido;
                        wave.xy+=float2(sin(36.*p.y-5.*t),cos(31.*p.x+4.*t))*orla*.047;
                        float4 stepData=_SolanaPulsosRio[k];
                        float2 rad=p-stepData.xy;
                        float len=length(rad);
                        float ring=len-.08-stepData.z*.46;
                        float footwave=exp2(-490.*ring*ring)*(1.-stepData.z)*stepData.w;
                        wave.z+=footwave*(.25+.6*ruido);
                        wave.xy+=rad/max(.03,len)*footwave*.087;
                    }
                    float2 rightDir=float2(-forwardDir.y,forwardDir.x);
                    float side=dot(offset,rightDir);
                    float tail=smoothstep(.12,7.8,speed)*smoothstep(-.24,.12,behind)*
                               (1.-smoothstep(.12,.7+.27*speed,behind));
                    float v=abs(side)-.14-.32*behind;
                    float wake=tail*(1.-smoothstep(.02,.099+aa,abs(v)));
                    wave.xy+=rightDir*sign(side)*(.071*wake);
                    wave.z+=wake*(.65+.29*sin(17.*behind-11.*t));
                    wave.w+=tail*(1.-smoothstep(.04,.34,v));
                }
                return wave;
            }

            // Detalhes planos que flutuam sem criar objetos, colisores ou simulação.
            // Cada célula tem seu próprio ciclo. As peças somem antes da borda.
            float3 flotsam(float3 col,float2 p,float edge,float shade,
                           float t,float footprint,float dist)
            {
                float2 tile=floor(p/3.6);
                float choice=hash21(tile+17.3);
                float seed=hash21(tile-3.7);
                if (choice>.64) return col;
                float age=frac(t*(.254+.074*seed)+seed);
                float2 center=3.6*(tile+.5);
                float2 centerUV=(center-_DepthRect.xy)/_DepthRect.zw;
                float3 bottom=SAMPLE_TEXTURE2D_LOD(_DepthMap,sampler_DepthMap,centerUV,0).rgb;
                float rate=lerp(.28,1.,smoothstep(.1,2.7,shore(centerUV)));
                float2 drift=(bottom.gb*2.-1.)*rate;
                float2 q=p-center-drift*(age-.5)*2.62;
                q-=float2(.37*(seed-.5),.28*(choice-.38));
                float alpha=smoothstep(.02,.18,age)*(1.-smoothstep(.82,.98,age))*
                    smoothstep(.045,.21,edge)*(1.-smoothstep(18.,38.,dist));
                float angle=seed*6.28+.39*sin(t*1.31+choice*10.);
                float2 d=float2(cos(angle),sin(angle));
                float2 uv=float2(dot(q,d),dot(q,float2(-d.y,d.x)));
                float sdf;
                float3 tint;
                if(choice<.38)
                {
                    // Folhas secas.
                    sdf=(length(uv*float2(.49,1.))-.037)+abs(uv.x)*.072;
                    tint=lerp(float3(.261,.223,.078),float3(.69,.473,.184),seed);
                }
                else if(choice<.54)
                {
                    // Papéis dobrados.
                    sdf=max(abs(uv.x+.24*uv.y)-.064,abs(uv.y)-.042);
                    tint=lerp(float3(.41,.334,.236),float3(.75,.676,.508),step(.008,uv.y));
                }
                else
                {
                    // Garrafa escura com gargalo e rótulo.
                    sdf=min(max(abs(uv.x)-.098,abs(uv.y)-.033),
                            max(abs(uv.x-.11)-.032,abs(uv.y)-.016));
                    tint=abs(uv.x)<.037?float3(.68,.511,.372):float3(.061,.194,.184);
                    tint+=.23*(1.-smoothstep(.001,.009,abs(uv.y-.019)));
                }
                float w=clamp(.37*footprint,.004,.036);
                float mask=1.-smoothstep(-w,w,sdf);
                return lerp(col,tint*(.73+.27*shade),saturate(alpha*mask*_Debris));
            }

            half4 Frag(Vary i):SV_Target
            {
                float3 pos=i.pos;
                float3 eye=GetCameraPositionWS()-pos;
                float dist=max(length(eye),.01);
                float3 V=IsPerspectiveProjection()?eye/dist:-GetViewForwardDir();
                float2 p=pos.xz;
                float t=lerp(_Time.y,_SolanaBrisa.z,_SolanaBrisa.w)*_Current;
                float2 depthUV=(p-_DepthRect.xy)/_DepthRect.zw;
                float3 bed=SAMPLE_TEXTURE2D(_DepthMap,sampler_DepthMap,depthUV).rgb;
                float depth=lerp(bed.r*_DepthRange,1.5,smoothstep(248.,254.,abs(p.y-50.)));
                float2 current=bed.gb*2.-1.;
                float dentro=smoothstep(0.,.014,min(depthUV.y,1.-depthUV.y));
                float edge=lerp(24.,shore(depthUV),dentro);
                float footprint=length(fwidth(p));
                float detail=1.-smoothstep(.034,.26,footprint);
                float nearBank=1.-smoothstep(.18,2.45,edge);
                float2 tangent=float2(-current.y,current.x);

                // O alfa de Ribeira inclui a rampa, os pilares e as pedras.
                // Desviar o escoamento ao chegar a um obstáculo. Onde a água
                // volta a se abrir, enfraquecer a vazão e formar uma esteira.
                float2 channel=current;
                float lee=0.;
                UNITY_BRANCH if(edge<2.45 && dentro>.001)
                {
                    float2 du=.48/_DepthRect.zw;
                    float2 grad=float2(shore(depthUV+float2(du.x,0))-shore(depthUV-float2(du.x,0)),
                                       shore(depthUV+float2(0,du.y))-shore(depthUV-float2(0,du.y)));
                    float2 outwards=grad*rsqrt(max(.09,dot(grad,grad)));
                    float impact=dot(outwards,current);
                    lee=smoothstep(.06,.93,impact)*nearBank;
                    channel-=outwards*impact*(.8*nearBank);
                    channel+=tangent*(lee*.32*sin(dot(p,float2(3.9,4.6))-t*3.1));
                }
                // A vazão se mantém perceptível no canal raso do viaduto.
                float rate=lerp(.18,1.,smoothstep(.06,2.9,edge))*
                           lerp(.74,1.18,smoothstep(.03,1.6,depth))*(1.-.52*lee);
                float2 flow=channel*rate;
                // Pequena recirculação na face protegida das pedras.
                flow-=current*(lee*lee*.225);
                // Cruzar duas amostras defasadas sem acumular distorção nas curvas.
                // A fase varia lentamente no espaço, evitando pulsações em bloco.
                float cycle=t*.31+.24*ripple(p*.16).x;
                float phase=frac(cycle);
                float2 age=(frac(phase+float2(0.,.5))-.5)/.31;
                // Cada frente nasce com uma amostra diferente. O salto ocorre
                // quando seu peso é zero e não se repete a cada meia fase.
                float2 a=p-flow*age.x+frac(floor(cycle)*float2(.3491,.7313))*19.;
                float2 b=p-flow*age.y+frac(floor(cycle+.5)*float2(.3491,.7313)+.5)*19.;
                float weight=smoothstep(0.,1.,abs(2.*phase-1.));
                float gain=rsqrt(1.-1.89*weight*(1.-weight));
                float3 broad=mixWave(ripple(a*float2(.52,.71)),ripple(b*float2(.52,.71)),weight,gain);
                float3 shortWave=mixWave(ripple(a*float2(1.49,3.65)+broad.x*.34),
                                      ripple(b*float2(1.49,3.65)+broad.x*.34),weight,gain);

                // Cristas transversais curtas e quebradas por uma segunda frente oblíqua.
                float2 wa=float2(a.x*4.14+a.y*1.84,a.y*6.73-a.x*1.87);
                float2 wb=float2(b.x*4.14+b.y*1.84,b.y*6.73-b.x*1.87);
                float3 micro=mixWave(ripple(wa+shortWave.x*.65),ripple(wb+shortWave.x*.65),weight,gain);
                float3 crest=mixWave(ripple(float2(wa.x*1.5-wa.y*.31,wa.y*1.43+wa.x*1.27)+micro.x*.57),
                                  ripple(float2(wb.x*1.5-wb.y*.31,wb.y*1.43+wb.x*1.27)+micro.x*.57),weight,gain);
                float small=1.-smoothstep(.024,.123,footprint);
                float2 chop=micro.yz*float2(.031,.034)*detail+crest.yz*float2(.024,.022)*small;
                float2 slope=broad.yz*.018+shortWave.yz*.026+chop*(1.+.58*lee);
                float4 action=0.;
                float contato=0.;
                UNITY_BRANCH if(_SolanaTotalOndas>.5 && dist<44.)
                {
                    action=disturbances(p,flow*_Current,t,min(.12,footprint),V,contato);
                    contato*=1.-smoothstep(18.,31.,dist);
                    action*=smoothstep(.005,.09,depth)*(1.-smoothstep(29.,44.,dist));
                    slope+=action.xy;
                }
                float3 N=normalize(float3(-slope.x*_Chop,1,-slope.y*_Chop));
                float3 R=reflect(-V,N);
                Light sun=GetMainLight();
                float3 L=sun.direction;
                float bridge=band(p.y,-1.38,19.82,1.5);
                float shade=SombraSolana(pos,float3(0,1,0),1.-bridge*.76);
                float facing=saturate(dot(-V,L));
                float2 axis=normalize(L.xz+float2(0,.00001));
                float front=dot(R.xz,axis);
                float3 sky=lerp(float3(.821,.748,.866),float3(.632,.606,.874),smoothstep(.04,.72,R.y));
                sky=lerp(sky,float3(1.03,.791,.717),smoothstep(.28,.92,front));
                sky+=float3(.329,.211,.166)*pow(saturate(dot(L,R)),8.);
                // Os detalhes pequenos espalham a luz. As formas grandes do
                // viaduto e das margens ainda se leem entre as ondulações.
                float3 flatRay=float3(-V.x,V.y,-V.z);
                float3 env=sky;
                UNITY_BRANCH if (V.y<.98 && dentro>0.)
                {
                    float3 reflected=landscape(depthUV,edge,lerp(flatRay,R,.68),sky,footprint);
                    env=lerp(sky,reflected,dentro*(1.-smoothstep(.79,.98,V.y)));
                }
                float3 archRay=lerp(flatRay,R,.57);
                float shadow=max(span(pos,archRay,-.807),span(pos,archRay,19.233));
                shadow*=1.-smoothstep(34.,79.,abs(p.y-9.2));
                env=lerp(env,float3(.258,.24,.291),max(shadow*.66,bridge*.55));

                // A água permanece turva. Faixas finas de lodo acompanham o fluxo
                // sobre uma cor de fundo estável, independente dos reflexos.
                float2 streakScale=float2(2.7,.64);
                float drift=lerp(ripple(a*streakScale+broad.x*.64).x,
                                 ripple(b*streakScale+broad.x*.64).x,weight);
                drift=saturate(.5+(drift-.5)*gain);
                float silt=lerp(ripple(a*float2(.68,.20)+drift*.28).x,
                                ripple(b*float2(.68,.20)+drift*.28).x,weight);
                // A descarga do Arroyo sai da rampa e abre um leque para jusante.
                float downstream=-9.17-p.y;
                float plumeDistance=max(0.,downstream);
                float plumeX=22.45-.34*plumeDistance-.39*max(0.,plumeDistance-8.);
                float spread=(p.x-plumeX+(silt-.5)*1.7)/(.83+.19*plumeDistance);
                float inlet=exp2(-spread*spread-.125*plumeDistance)*smoothstep(-1.2,.35,downstream);
                float load=saturate(_Sediment+.26*(silt-.5)+inlet*.56);
                float3 deep=lerp(float3(.165,.30,.322),float3(.348,.285,.209),load);
                deep=lerp(deep,float3(.196,.213,.173),smoothstep(1.1,3.4,depth)*.88);
                float3 shallows=lerp(float3(.33,.412,.305),float3(.496,.386,.253),load);
                float3 water=lerp(shallows,deep,smoothstep(.015,1.12,depth));
                float cover=nearBank*(1.-smoothstep(.18,1.35,depth))*(1.-inlet);
                water=lerp(water,float3(.30,.343,.194),cover*.5);
                water=lerp(water,float3(.567,.352,.166),saturate(inlet*(.46+.7*drift)));
                water+=float3(.074,.061,.042)*(drift-.5)*(.38+inlet+.38*nearBank);
                water=lerp(water,float3(.57,.385,.224),saturate(action.w)*(.26+.27*drift));
                water*=lerp(float3(.69,.672,.808),float3(1.07,1.02,.977),shade);

                float view=saturate(dot(V,N));
                float fresnel=.163+.667*pow(1.-view,1.72);
                UNITY_BRANCH if(_SolanaForcaRio>0 && dist<48.)
                {
                    float4 q=mul(_SolanaMatrizRio,float4(pos,1));
                    float2 uv=q.xy/max(.001,q.w)*.5+.5;
                    #if UNITY_UV_STARTS_AT_TOP
                    uv.y=1-uv.y;
                    #endif
                    uv+=slope*.095*_Chop;
                    float2 borda=min(uv,1.-uv);
                    float peso=step(.001,q.w)*smoothstep(.0,.045,min(borda.x,borda.y))*(1.-smoothstep(25.,48.,dist));
                    half4 acao=SAMPLE_TEXTURE2D_LOD(_SolanaReflexoRio,sampler_LinearClamp,uv,0);
                    env=lerp(env,acao.rgb+env*(1-saturate(acao.a)),peso);
                }
                float3 col=lerp(water,env,saturate(fresnel*_Reflection));

                // Separar a faixa comprida do poente do núcleo que acompanha o disco.
                float side=dot(R.xz,float2(-axis.y,axis.x));
                float dy=R.y-L.y;
                float path=smoothstep(.32,.82,front)*(1.-smoothstep(.65,.96,V.y))*saturate(8.*sun.color.r);
                path*=smoothstep(.0,.09,L.y)*(1.-max(bridge,shadow));
                float veil=exp2(-side*side*13.-dy*dy*3.);
                float ribbon=exp2(-side*side*63.-dy*dy*5.);
                float core=exp2(-side*side*256.-dy*dy*74.);
                float facets=crest.x*.47+micro.x*.33+shortWave.x*.2;
                float flash=smoothstep(.51,.67,facets+.15*micro.y);
                flash=lerp(.24,flash,detail);
                float direct=shade*(.61*core+ribbon*(.095+1.58*flash));
                float glow=(.144*veil+ribbon*(.052+.49*flash))*TransmissaoSolana(pos);
                col+=_SunTrail*path*(float3(1.,.77,.405)*direct+float3(1.,.53,.209)*glow);
                float glint=smoothstep(.762,.87,facets)*smoothstep(.51,.81,broad.x)*detail;
                col+=float3(.65,.54,.384)*glint*(.32+.68*shade);

                // Faíscas curtas fora do eixo do sol, sem brilho contínuo na sombra.
                float spark=smoothstep(.672,.804,micro.x*.63+shortWave.x*.37)*
                            smoothstep(.51,.85,crest.x)*small;
                col+=float3(.59,.552,.45)*spark*(.22+.78*shade);

                // Película de óleo descontínua em água lenta, sobretudo perto da descarga.
                float oil=smoothstep(.61,.83,silt*.64+drift*.36)*(.37*nearBank+.86*inlet);
                float3 film=lerp(float3(.245,.359,.36),float3(.40,.296,.35),
                                 .5+.5*sin(14.*silt+5.*view+3.*drift));
                col=lerp(col,film,saturate(_Oil*oil)*.42*detail);

                // Espuma marfim quebrada na margem e fios que se soltam na correnteza.
                float wet=edge-.078;
                float aa=clamp(.6*fwidth(edge)+.009,.009,.077);
                float lace=shortWave.x*.28+micro.x*.29+crest.x*.16+drift*.27;
                float lip=1.-smoothstep(.008-aa,.033+aa,wet-.054*(micro.x-.5)-.096*(shortWave.x-.5));
                float foam=lip*(.078+.84*smoothstep(.34,.666,lace));
                float waveLine=abs(wet-.138-.092*drift-.036*micro.x);
                foam+=smoothstep(.47,.64,lace)*(1.-smoothstep(.006,.019+aa,waveLine));
                foam+=smoothstep(.595,.74,lace)*saturate(.38*nearBank+.85*lee+.73*inlet)*(.34+.66*smoothstep(.43,.63,crest.x));
                float thread=lerp(ripple(a*float2(11.4,2.89)+broad.x*.84+shortWave.x*.78).x,
                                  ripple(b*float2(11.4,2.89)+broad.x*.84+shortWave.x*.78).x,weight);
                thread=saturate(.5+(thread-.5)*gain);
                float flecks=smoothstep(.42,.71,crest.x*.63+micro.x*.37);
                float filament=smoothstep(.693,.857,thread)*smoothstep(.41,.72,drift)*(.13+.87*flecks);
                foam+=filament*(.41+.41*nearBank+.38*inlet)*_Streaks;
                // Dissolver a linha rígida na rampa, entre pedras e na terra molhada.
                float margem=(1.-smoothstep(.014,.265,depth+.028*(micro.x-.5)))*dentro*detail;
                foam+=margem*smoothstep(.36,.74,lace+.14*drift)*.52;
                foam+=action.z*(.44+1.13*micro.x);
                float3 ivory=lerp(float3(.612,.57,.52),float3(.978,.888,.732),shade);
                col=lerp(col,ivory,saturate(foam*_Lace)*(.072+.928*detail));

                UNITY_BRANCH if (_Debris>0. && dist<38. && edge>.04)
                    col=flotsam(col,p,edge,shade,t,footprint,dist);

                float aerial=smoothstep(77.,158.,_WorldSpaceCameraPos.y);
                float haze=(1.-exp2(-max(0.,dist-21.)*.0059))*(1.-aerial);
                col=lerp(col,ArSolana(dist,facing),haze);
                float clearEdge=(1.-smoothstep(.02,.42,depth))*saturate(view*1.55)*
                                (1.-saturate(foam+inlet*.6))*(1.-aerial)*dentro;
                float clareza=max(.38*clearEdge,.76*margem*(1.-saturate(foam)));
                float brilho=saturate(foam*.66);
                float janela=contato*(.50+.12*shortWave.x)*(1.-brilho);
                col=lerp(col,lerp(water,float3(.23,.46,.48),.46),contato*.32*(1.-brilho));
                return half4(col*(1.-.1*aerial),1.-max(clareza,janela));
            }
            ENDHLSL
        }
    }
}
