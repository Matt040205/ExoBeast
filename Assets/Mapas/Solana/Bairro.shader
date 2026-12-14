Shader "ExoBeast/Solana/Bairro"
{
    Properties
    {
        _MainTex ("Textura", 2D) = "white" {}
        [NoScaleOffset] _GroundMask ("Sombra do piso", 2D) = "black" {}
        [NoScaleOffset] _Vale ("Arredores", 2D) = "black" {}
        [NoScaleOffset] _Agregado ("Concreto e asfalto", 2D) = "gray" {}
        [NoScaleOffset] _Campina ("Folhagem e barranco", 2D) = "gray" {}
        [NoScaleOffset] _Quadras ("Uso do solo", 2D) = "black" {}
        _Tint ("Cor", Color) = (1,1,1,1)
        [ToggleUI] _Patina ("Concreto do canal", Float) = 0
        [Enum(SuperficieSolana)] _Surface ("Superficie", Float) = 0
        [HideInInspector] _BaseMap ("Depth", 2D) = "white" {}
        [HideInInspector] _BaseColor ("Depth",Color) = (1,1,1,1)
        [HideInInspector] _Cull ("Cull",Float) = 2
    }
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry" "TerrainCompatible"="True" }
        Pass
        {
            Name "Solana"
            Tags { "LightMode"="UniversalForwardOnly" }
            Cull Off
            HLSLPROGRAM
            #pragma vertex Vert
            #pragma fragment Frag
            #pragma multi_compile _ _MAIN_LIGHT_SHADOWS _MAIN_LIGHT_SHADOWS_CASCADE _MAIN_LIGHT_SHADOWS_SCREEN
            #pragma multi_compile_fragment _ _SHADOWS_SOFT
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "LuzSolana.hlsl"
            CBUFFER_START(UnityPerMaterial)
            half4 _Tint;
            float _Surface, _Patina;
            CBUFFER_END
            TEXTURE2D(_MainTex); SAMPLER(sampler_MainTex);
            TEXTURE2D(_GroundMask); SAMPLER(sampler_GroundMask);
            struct Input {float4 pos:POSITION; float3 norm:NORMAL; float2 uv:TEXCOORD0; half4 color:COLOR;};
            struct Vary {float4 clip:SV_POSITION; float3 p:TEXCOORD0; half3 n:TEXCOORD1; float2 uv:TEXCOORD2; half4 col:COLOR;};
            Vary Vert(Input v)
            {
                Vary o;
                o.p=TransformObjectToWorld(v.pos.xyz);
                o.clip=TransformWorldToHClip(o.p);
                o.n=TransformObjectToWorldNormal(v.norm);
                o.uv=v.uv;
                o.col=v.color;
                return o;
            }
            float Hash(float2 p)
            {
                float3 a=frac(p.xyx*.1031);
                a+=dot(a,a.yzx+33.33);
                return frac((a.x+a.y)*a.z);
            }
            float Noise(float2 p)
            {
                float2 a=floor(p),u=frac(p);
                u=u*u*(3-2*u);
                return lerp(lerp(Hash(a),Hash(a+float2(1,0)),u.x),
                            lerp(Hash(a+float2(0,1)),Hash(a+1),u.x),u.y);
            }
            float Joint(float2 uv)
            {
                float2 a=abs(frac(uv+.5)-.5);
                float2 aa=max(fwidth(uv),.001);
                return max(0,1-min(a.x/(aa.x+.003),a.y/(aa.y+.003)))*saturate(.017/max(aa.x,aa.y));
            }
            #include "Pisos.hlsl"
            #include "Alameda.hlsl"
            half3 Pavement(float3 p, half3 n)
            {
                float2 uv=p.xz;
                float grain=Noise(uv*.53)*.32+Noise(uv*.119)*.68;
                half3 stone=Passeio(uv,half3(.805,.735,.68));
                half3 park=lerp(half3(.39,.625,.495),half3(.765,.79,.44),smoothstep(.27,.75,grain));
                park+=.038*step(.57,Noise(uv*1.9));
                float aa=clamp(max(fwidth(p.x),fwidth(p.z)),.012,.73);
                float cidade=smoothstep(29.,38.,p.x);
                float city=cidade*saturate(1.-abs(p.y-20.)*.77);
                float perda=0.;
                UNITY_BRANCH if(p.x<0. && p.y>18.5 && p.z<43.)
                {
                    float via;
                    float margem=Parque(uv,via);
                    float trilha=smoothstep(19.6,26.4,p.z)*(1.-smoothstep(3.,5.,abs(p.x+21.06)));
                    float fim=lerp(aa,.58,trilha);
                    float junto=1.-smoothstep(-fim*.5,fim*.5,margem);
                    float altura=1.-smoothstep(.24,1.30,abs(p.y-20.));
                    if(p.z>16. && abs(p.x+21.07)<4.)perda=Desgaste(uv,aa);
                    city=max(city,junto*altura*(1.-perda));
                    stone=AcabamentoParque(uv,stone,margem,via,aa);
                }
                half3 c=lerp(park,stone,city);
                float channel=smoothstep(.0,1.,19.9-p.y)*smoothstep(-14,-5,p.x)*(1-smoothstep(39,47,p.x));
                // Marcas de cheia, concreto das margens e limo junto ao nível de água.
                float2 wall=float2(p.z*.219,(p.y+p.x*.104)*.46);
                float stain=Noise(float2(p.z*.44,p.y*.074))*.58+Noise(p.xz*.24)*.42;
                half3 dry=lerp(half3(.394,.333,.32),half3(.712,.612,.523),smoothstep(11.,19.4,p.y));
                dry+=.066*(Hash(floor(wall))-.5)+.113*(stain-.48)-.095*Joint(wall);
                float tide=p.y+stain*.53;
                half3 wet=lerp(half3(.132,.126,.09),half3(.256,.203,.146),stain);
                half3 bank=lerp(wet,dry,smoothstep(11.34,12.73,tide));
                bank+=half3(.129,.097,.058)*(1.-smoothstep(.016,.075,abs(p.y-13.52)));
                // Terraço aluvial na margem da mata. O cais urbano permanece em concreto.
                float quay=smoothstep(12.,23.,p.x+grain*1.9)*(1.-smoothstep(81.,118.,abs(p.z)));
                float mouth=1.-smoothstep(16.,31.,abs(p.z-7.));
                float concrete=channel*max(quay,mouth);
                float wash=Noise(p.xz*.32+float2(p.y*.75,-p.y*.27));
                float steep=1.-smoothstep(.66,.91,n.y+grain*.18-.08);
                float planted=(1.-smoothstep(14.,17.,p.x))*smoothstep(10.9,11.9,p.y)*(1.-smoothstep(19.,21.,p.y));
                steep*=1.-.82*planted*smoothstep(.42,.68,n.y);
                float shelf=Noise(float2(p.x*.19+p.z*.16,p.y*1.08+grain));
                half3 rock=lerp(half3(.347,.292,.323),half3(.705,.544,.411),shelf*.7+wash*.3);
                half3 grass=RelvaDoVale(uv,grain,aa);
                half3 slope=lerp(grass,rock,saturate(steep+.32*smoothstep(31.,52.,p.y)));
                half3 gravel=lerp(half3(.571,.389,.238),half3(.89,.732,.473),wash*.67+grain*.33);
                float shore=p.y+1.26*(grain-.5)+.42*(wash-.5);
                half3 sand=lerp(gravel*half3(.51,.52,.64),gravel,smoothstep(10.74,11.39,shore));
                slope=lerp(sand,slope,smoothstep(10.96,12.43,shore));
                float valley=1.-smoothstep(34.,44.,p.x);
                c=lerp(c,slope,valley*(1.-city));
                // A saída do Esgoto deixa o passeio e faz uma curva de saibro
                // até o canal. A trilha fica no terreno, sem cobrir a vegetação.
                UNITY_BRANCH if(p.z>16. && p.z<45. && p.x<2. && p.x>-27.)
                    c=CaminhoDeTerra(uv,c,aa,wash,perda);
                // Pequenas bolsas de solo entre as pedras do cais, ao sul da rampa.
                float aqua=smoothstep(16.,20.,p.x)*(1.-smoothstep(31.,35.,p.x));
                aqua*=smoothstep(15.65,17.,-p.z)*(1.-smoothstep(29.,33.,-p.z));
                aqua*=smoothstep(10.87,11.44,shore)*(1.-smoothstep(13.85,15.28,shore));
                bank=lerp(bank,grass*half3(.71,.78,.81),aqua*smoothstep(.2,.72,wash));
                // O talude da cidade recebe ilhas plantadas junto ao arco leste.
                UNITY_BRANCH if(p.x>26. && p.x<38. && p.z>20. && p.z<42.)
                {
                    float2 a=p.xz-float2(30.31,23.32),b=p.xz-float2(33.2,28.84);
                    float2 d=p.xz-float2(34.67,36.96);
                    a.x-=a.y*.39;b.x-=b.y*.324;d.x+=d.y*.173;
                    float borda=min(length(a/float2(2.04,2.34)),length(b/float2(1.93,4.14)));
                    borda=min(borda,length(d/float2(1.46,3.58)));
                    float ilha=1.-smoothstep(.64,1.22,borda+.24*(.5-wash));
                    bank=lerp(bank,grass*half3(.68,.77,.73),ilha);
                }
                c=lerp(c,bank,concrete);
                float ground=1.-city*(1.-concrete);
                half3 earth=Solo(p,n,c,max(steep,concrete),1.-smoothstep(11.78,13.5,shore),valley);
                c=lerp(c,earth+.061*(grain-.5),ground);
                // A cobertura das margens sobe até a mureta, com clareiras de terra
                // nas pedras e sem atingir a rampa de serviço nem a ponte.
                UNITY_BRANCH if(p.x>16. && p.x<42. && abs(p.z)<119. && (p.z>21. || p.z< -16.))
                {
                    float limite=max(smoothstep(21.,22.7,p.z),smoothstep(16.,17.8,-p.z));
                    limite*=smoothstep(16.,20.,p.x)*(1.-smoothstep(40.5,42.,p.x));
                    limite*=1.-smoothstep(97.,119.,abs(p.z));
                    float cobertura=limite*smoothstep(11.31,12.68,shore)*(1.-smoothstep(19.1,19.97,p.y));
                    half3 terra=lerp(half3(.372,.259,.167),grass*half3(.74,.81,.83),smoothstep(.13,.47,grain+.21*(wash-.5)));
                    c=lerp(c,terra+.09*(shelf-.5),cobertura);
                }
                UNITY_BRANCH if(p.x< -139. || p.z< -93. || p.z>86. || p.x>152.)
                    c=Arredores(uv,c,stone,grass,grain,aa);
                return c;
            }
            half4 Frag(Vary i) : SV_Target
            {
                if(_SolanaForcaRio<0)return 0;
                float3 p=i.p;
                float3 n=normalize(i.n);
                float3 delta=GetCameraPositionWS()-p;
                float dist=max(length(delta),.0001);
                float3 view=delta/dist;
                Light sun=GetMainLight();
                float ndl=dot(n,sun.direction);
                // R é a oclusão no piso, G é a projeção estática distante.
                float contact=0;
                half distantShadow=1;
                if ((_Surface>1.5 && _Surface<3.5) || (_Surface>4.5 && _Surface<6.5))
                {
                    float2 uv=p.xz/400.+.5;
                    float pavement=saturate(1-abs(p.y-20.)*.33)*step(max(abs(p.x),abs(p.z)),199.);
                    float longe=smoothstep(12.,66.,dist);
                    half2 mask=SAMPLE_TEXTURE2D_LOD(_GroundMask,sampler_GroundMask,uv,lerp(.12,1.26,longe)).rg;
                    // A oclusão de tela faz o contato próximo. A máscara só reforça as bases.
                    contact=mask.r*pavement*smoothstep(.55,.92,n.y)*lerp(.48,.60,longe);
                    distantShadow=1.-mask.g*pavement*.83;
                }
                float lit=smoothstep(.025,.145,ndl)*SombraSolana(p,n,distantShadow);
                float glow=0;
                half3 albedo=_Tint.rgb;
                if (_Surface<.5)
                {
                    albedo*=i.col.rgb;
                    glow=saturate((1-i.col.a)*1.4);
                    // Somente as peças do canal recebem marcas de umidade e desgaste.
                    if (_Patina>.5)
                    {
                        float2 q = p.xz + p.y*float2(.25,.32);
                        float scale = 1.-smoothstep(.04,.4,length(fwidth(q)));
                        float grit = (Noise(q*5.5)-.52)*.057 + (Hash(floor(q*33.))-.5)*.039;
                        float streak = Noise(p.xz*float2(.53,2.36)+p.y*.2);
                        float patina = Noise(q*.72)*.57 + streak*.43;
                        float wet = 1.-smoothstep(11.05,12.06,p.y+.61*(patina-.5));
                        albedo *= lerp(half3(1,1,1),half3(.53,.621,.625),wet);
                        albedo += (grit*scale + (patina-.5)*.097)*(1.-glow);
                    }
                }
                else if(_Surface<2.5)
                {
                    half3 tex=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv).rgb;
                    if(_Surface>1.5)
                    {
                        albedo=lerp(half3(.305,.32,.413),half3(.873,.785,.627),smoothstep(.34,.77,tex.r));
                        albedo+=.024*Noise(p.xz*3.5)+.05*(Noise(p.xz*28)-.5)*saturate(1-dist/43);
                    }
                    else albedo*=lerp(dot(tex,half3(.25,.55,.2)).xxx,tex,.79)*.87+half3(.08,.088,.136);
                }
                else if(_Surface<3.5) albedo=Pavement(p,n);
                else if(_Surface>7.5)
                {
                    half4 enamel=SAMPLE_TEXTURE2D(_MainTex,sampler_MainTex,i.uv);
                    albedo*=enamel.rgb;
                    glow=enamel.a;
                }
                else if(_Surface>6.5)
                {
                    // Arestas das cristas recebem luz rasante sem projetar sombras sobre o vale.
                    float elevation=smoothstep(17.,163.,p.y);
                    float here=smoothstep(170.,734.,dist);
                    float west=saturate(dot(-view,sun.direction));
                    half3 stone=i.col.rgb;
                    half3 hill=lerp(stone*half3(.75,.68,.91),stone*half3(1.33,1.028,.83),smoothstep(-.53,.9,ndl));
                    half3 mist=lerp(half3(.781,.707,.896),half3(1.19,.704,.468),west*west);
                    float haze=saturate(.15+here*.66-elevation*.13+.21*(1-smoothstep(22.,67.,p.y)));
                    hill=lerp(hill,mist,haze);
                    hill+=half3(.57,.385,.18)*exp2((west-1.)*16.);
                    // A base da serra também recebe a planta do vale. O tom
                    // atmosférico da crista entra só além dos últimos bosques.
                    float raio=length(p.xz);
                    float baseVale=(1.-smoothstep(416.,535.,raio))*(1.-smoothstep(54.,109.,p.y));
                    UNITY_BRANCH if(baseVale>.001)
                    {
                        float grao=.55*Noise(p.xz*.085)+.45*Noise(p.xz*.29);
                        float footprint=clamp(max(fwidth(p.x),fwidth(p.z)),.012,.73);
                        half3 relva=RelvaDoVale(p.xz,grao,footprint);
                        half3 vale=Arredores(p.xz,relva,half3(.799,.714,.63),relva,grao,footprint);
                        half aerial=VistaDeConstrucao();
                        half3 campo=vale*(.71+.49*saturate(ndl))+.042;
                        half filtro=(1.-aerial)*(.41+.36*here);
                        hill=lerp(hill,lerp(campo,mist,filtro),baseVale);
                    }
                    return half4(hill,1);
                }
                else if(_Surface>5.5)
                {
                    albedo=i.col.rgb;
                    // Piso das ilhas de vegetação, identificado por LawnFloor.
                    if(abs(i.uv.x-31.)<.25) albedo=GramaDoJardim(p.xz);
                    else if(i.uv.x<.5) albedo=Asfalto(p.xz,albedo);
                    else if(i.uv.x<1.5)
                    {
                        albedo=Passeio(p.xz,albedo);
                        if(i.uv.y>.5) albedo=Alameda(p.xz,albedo,clamp(max(fwidth(p.x),fwidth(p.z)),.012,.61));
                    }
                    // Nos acessos externos, a planta continua a sombra dos pneus
                    // e marca travessias elevadas onde uma via cruza o passeio.
                    float aa=clamp(max(fwidth(p.x),fwidth(p.z)),.012,.7);
                    UNITY_BRANCH if(p.z>94. || p.z< -101. || p.x>168.)
                    {
                        half4 vale=SAMPLE_TEXTURE2D_LOD(_Vale,sampler_Vale,p.xz/832.+.5,0);
                        if(i.uv.x<.5) albedo*=1.-.39*vale.b;
                        else if(i.uv.x<1.5 && vale.r>.61)
                        {
                            float via=(1.-vale.r)*11.;
                            // A máscara tem pixels de 81 cm. As faixas de 36 cm
                            // seguem os eixos em metros apenas nos trechos retos.
                            float delta=p.z>140. ? p.z-(p.x>160.?153.:147.52) :
                                p.x-(p.x>210.?234.1:(p.x>158.?178.11:118.));
                            float bars=Linha(frac(delta/.72)-.5,.25,aa*1.5)*Linha(delta,2.89,aa+.08);
                            if(p.z>140. && (p.x<80. || (p.x>160. && p.x<200.)))bars=0.;
                            half3 raised=lerp(half3(.30,.29,.36),half3(.91,.814,.699),bars);
                            albedo=lerp(albedo,raised,Linha(via,3.29,aa+.13));
                        }
                    }
                }
                else if(_Surface>4.5)
                {
                    // A malha do estacionamento antigo traz as divisórias pintadas por vértice.
                    bool antigo=p.x>46.4 && p.x<81.8 && p.z> -116.36 && p.z< -107.40;
                    albedo=Passeio(p.xz,antigo ? half3(.805,.735,.68) : i.col.rgb);
                }
                // Junção da via com o pátio do Solana Park no mesmo espaço de mundo.
                UNITY_BRANCH if(p.z< -106.5 && p.z> -119. && p.x>42.7 && p.x<89. &&
                    ((_Surface>2.5 && _Surface<3.5) || (_Surface>4.5 && _Surface<5.5) ||
                     (_Surface>5.5 && _Surface<6.5 && i.uv.x>.5 && i.uv.x<2.5)))
                    albedo=PatioDoParque(p.xz,albedo,clamp(max(fwidth(p.x),fwidth(p.z))*.62,.006,.46));
                float aerial=VistaDeConstrucao();
                // O fator so depende da camera. A vista alta dispensa os calculos de contraluz.
                half3 plan=0;
                UNITY_BRANCH if(aerial>0.)
                {
                    plan=lerp(albedo*half3(.628,.652,.839)+half3(.07,.075,.142),albedo*half3(1.021,.971,.932)+.047,lit);
                    plan=lerp(plan,albedo,glow)*(1.-contact*.285);
                    plan=lerp(plan,dot(plan,half3(.23,.67,.1)).xxx*.85+.055,.26);
                    if(aerial>=1.) return half4(plan,1);
                }
                float facing=saturate(dot(-view,sun.direction));
                float horizon=exp2((facing-1.)*8.5)*(1.-aerial);
                float edge=1.-saturate(abs(dot(view,n)));
                float up=saturate(.55+.45*n.y);
                half3 bounce=half3(.059,.029,.015)*saturate(1.-abs(n.y))*saturate(1-abs(p.y-20.)*.119);
                half3 cold=albedo*lerp(half3(.44,.36,.54),half3(.60,.62,.825),up)+half3(.045,.044,.095)+bounce;
                half3 warm=albedo*half3(1.15,.965,.782)*(.89+.19*saturate(ndl))+half3(.054,.036,.012);
                half3 c=lerp(cold,warm,lit);
                float spec=saturate(dot(reflect(-view,n),sun.direction));
                float back=smoothstep(.78,.998,facing);
                float fresnel=edge*edge*edge;
                c+=half3(1.,.717,.346)*(lit*(fresnel*.14+pow(spec,22)*.095));
                c+=half3(.34,.19,.058)*fresnel*back*saturate(ndl+.73);
                c=lerp(AltasLuzesSolana(c),albedo*1.26,glow);
                c*=1-contact*half3(.51,.46,.36);
                // Profundidade atmosferica, sem lavar a vista de construcao.
                float range=max(0.,dist-12.);
                float haze=1-exp2(-range*(.0043+.0048*horizon));
                half3 east=lerp(half3(.809,.653,.763),half3(.562,.602,.823),smoothstep(24.,97.,p.y));
                half3 air=lerp(east,half3(1.115,.632,.444),saturate(.49*facing+.85*horizon));
                c=lerp(c,air,haze*(1.-aerial));
                float scatter=(1.-exp2(-dist*.035))*(.13*horizon+.30*exp2((facing-1.)*55.)+.26*exp2((facing-1.)*261.));
                c+=half3(1.,.694,.27)*scatter*(1.-aerial);
                return half4(lerp(c,plan,aerial),1);
            }
            ENDHLSL
        }
        UsePass "Universal Render Pipeline/Lit/ShadowCaster"
        UsePass "Universal Render Pipeline/Lit/DepthOnly"
        UsePass "Universal Render Pipeline/Lit/DepthNormals"
    }
}
