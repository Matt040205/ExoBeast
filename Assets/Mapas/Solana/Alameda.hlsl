// Eixos da River Drive e da via sul em metros, no mesmo referencial de Vias.
// Cada curva tem duas tangentes limitadas e um arco de raio 4,88 m.
float CurvaDoParque(float2 q)
{
    float2 v=max(q,0.);
    float k=saturate(1.-abs(q.x-q.y)*.4);
    return dot(v,v)>0. ? abs(length(v)-4.88) : 4.88-max(q.x,q.y)-.625*k*k;
}

float CantoRedondo(float2 d, float r)
{
    d+=r;
    return length(max(0.,d))+min(0.,max(d.x,d.y))-r;
}

float Linha(float d,float h,float aa)
{
    return saturate(.5+(h-abs(d))/aa);
}

// Distância assinada ao limite do passeio. Os recuos abrigam a parada,
// as plataformas e a chegada do caminho de manutenção, sem pintar a encosta.
float Parque(float2 p, out float via)
{
    float2 a=p-float2(-54.47,28.22);
    float2 b=float2(-44.71,14.10)-p;
    float na=CurvaDoParque(a), nb=CurvaDoParque(b);
    float norte=p.y<14.10 ? nb : (p.y>28.22 ? na : min(na,nb));
    float2 c=(p-float2(-25.13,-43.46))*float2(1.,-1.);
    float2 d=(p-float2(-53.34,-53.22))*float2(-1.,1.);
    float sc=CurvaDoParque(c), sd=CurvaDoParque(d);
    float sul=p.x < -53.34 ? sd : (p.x > -25.13 ? sc : min(sc,sd));
    sul=max(sul,p.y-5.89);
    norte=max(norte,p.x+5.85);
    via=min(norte,sul);
    float margem=via-6.48;
    float parada=CantoRedondo(abs(p-float2(-31.18,4.3))-float2(4.51,1.88),1.26);
    float plataforma=CantoRedondo(abs(p-float2(-37.67,15.76))-float2(3.53,3.05),1.47);
    float sulPlaca=CantoRedondo(abs(p-float2(-27.64,-38.97))-float2(3.01,3.63),1.09);
    float entrada=CantoRedondo(abs(p-float2(-10.34,9.21))-float2(6.41,10.64),2.36);
    // Pátio da esquina e acesso de serviço, que afunila até a trilha.
    float patio=CantoRedondo(abs(p-float2(-20.64,14.9))-float2(5.43,4.42),2.1);
    float trilha=CantoRedondo(abs(p-float2(-21.06,21.3))-float2(2.48,5.26),1.35);
    float lado=min(min(parada,plataforma),min(sulPlaca,entrada));
    float anexo=min(lado,patio)-.53*pow(saturate(1.-abs(lado-patio)*.47),2.);
    float limite=min(anexo,trilha)-.43*pow(saturate(1.-abs(anexo-trilha)*.58),2.);
    // Arredonda também os encontros côncavos entre duas faixas.
    float k=saturate(1.-abs(margem-limite)*.54);
    margem=min(margem,limite)-.46*k*k;
    return max(margem,max(-170.-p.x,-201.32-p.y));
}

half3 AcabamentoParque(float2 p,half3 piso,float d,float via,float aa)
{
    // Borda de terracota e filete claro acompanham a curva inteira.
    float fora=Linha(d+.16,.155,aa);
    float junta=Linha(d+.334,.036,aa);
    float guia=Linha(via-4.28,.079,aa);
    float acesso=smoothstep(15.4,21.8,p.y)*(1.-smoothstep(2.9,4.7,abs(p.x+21.06)));
    piso*=lerp(half3(1.,1.,1.),half3(.965,.872,.747),acesso);
    fora*=1.-acesso;
    junta*=1.-acesso;
    piso=lerp(piso,piso*half3(.79,.62,.563),fora);
    piso=lerp(piso,half3(.949,.822,.635),junta);
    piso=lerp(piso,piso*half3(.82,.651,.589),guia);
    return piso;
}

// Motivo solar em latão e esmalte, em escala de mundo. O mesmo contorno
// atravessa a laje e as duas cabeceiras sem depender da escala do modelo.
half3 Alameda(float2 p,half3 piso,float aa)
{
    float lateral=abs(p.y-9.215);
    float t=lateral-3.83;
    float fim=max(-9.4-p.x,p.x-47.97);
    float peso=1.-smoothstep(-.1,.01,fim);
    float vial=1.-smoothstep(6.45,6.69,t);
    float2 q=float2(min(abs(p.x-1.83),abs(p.x-34.7)),abs(t-2.82));
    float r=length(q);
    float2 f=abs(q);
    float quadrado=max(f.x,f.y);
    float diagonal=(f.x+f.y)*.70710678;
    float sol=min(quadrado,diagonal);
    half3 azul=half3(.245,.485,.51), ouro=half3(.98,.732,.347);
    float fita=Linha(t-.538,.279,aa);
    float borda=max(Linha(t-.195,.043,aa),Linha(t-.88,.043,aa));
    float filete=Linha(t-6.28,.067,aa);
    float losango=abs(frac((p.x-1.83)/1.316+.5)-.5)+abs(t-.538)*1.68;
    float miolo=Linha(losango-.305,.07,aa*1.8);
    float fecho=Linha(fim+.14,.075,aa);
    float soleira=min(abs(p.x+5.8546),abs(p.x-45.567));
    float metal=Linha(soleira-.174,.034,aa);
    float junta=Linha(soleira,.061,aa);
    float contorno=max(borda,max(filete,junta));
    half3 c=lerp(piso,piso*half3(1.022,.983,.914),.78);
    c=lerp(c,azul*(.74+.23*c.r),fita);
    c=lerp(c,half3(.55,.342,.302),contorno);
    c=lerp(c,ouro,max(metal,max(miolo,fecho)*fita));
    float disco=Linha(r,.972,aa);
    c=lerp(c,azul*.8,disco);
    float estrela=Linha(sol,.639,aa);
    float raio=Linha(min(min(f.x,f.y),abs(f.x-f.y)*.7071),.036,aa);
    float anel=max(Linha(r-.906,.028,aa),Linha(r-.754,.026,aa));
    c=lerp(c,ouro,max(anel,max(estrela,raio*disco)));
    c=lerp(c,half3(.89,.398,.24),Linha(r,.418,aa));
    c=lerp(c,half3(1.,.85,.563),Linha(r-.365,.044,aa));
    c*=1.+(piso.r-.81)*.29;
    return lerp(piso,c,peso*vial*smoothstep(-.1,0.,t));
}


// A saída de manutenção herda o módulo do passeio. As juntas acumulam
// terra primeiro. As peças centrais resistem mais do que as laterais.
float Desgaste(float2 p,float aa)
{
    float lateral=abs(p.x+21.07);
    float2 q=p/1.316;
    float2 dist=abs(frac(q)-.5);
    float junta=smoothstep(.38,.5,max(dist.x,dist.y));
    float desgaste=Hash(floor(q)+9.3)-.5;
    float escala=1.-smoothstep(.08,.59,aa);
    float fim=21.27-.52*lateral+2.45*desgaste*escala-.95*junta*escala;
    float grumo=Noise(p*3.17)-.5;
    float areia=smoothstep(fim-1.52,fim+1.22,p.y+.79*grumo);
    return areia*(1.-smoothstep(2.23,3.65,lateral));
}

half3 CaminhoDeTerra(float2 p,half3 base,float aa,float wash,float perda)
{
    float2 a=p-float2(-21.07,28.4);
    float arco=abs(length(a-float2(3.9,0.))-3.9);
    float2 eixo=float2(.9398,.3417);
    float2 v=p-float2(-18.50,32.07);
    float d=a.y<0.?abs(a.x):(dot(v,eixo)<0.?arco:abs(dot(v,float2(-eixo.y,eixo.x))));
    float2 g=Agregado(p*.78).rg;
    float fibra=Noise(p*2.4);
    float areia=1.-smoothstep(1.51,2.74,d+(.5-wash)*.72+(.5-fibra)*.44);
    areia*=max(perda,smoothstep(21.,24.,p.y))*(1.-smoothstep(-6.,1.2,p.x));
    half3 terra=lerp(half3(.48,.325,.217),half3(.882,.701,.495),wash*.76+fibra*.24);
    terra+=.16*(g.x-.5)+.19*(g.y-.5);
    terra-=.065*Linha(d-.96+.055*(wash-.5),.14,.33+aa);
    // Cascalho irregular com um lado iluminado, filtrado na vista tática.
    float2 cell=p*5.;
    float s=Hash(floor(cell));
    float2 q=frac(cell)-.5+(float2(s,frac(s*19.))-.5)*.43;
    float r=length(q*float2(.86,1.17));
    float pedra=smoothstep(.51,.85,s)*(1.-smoothstep(.095,.21+aa,r));
    terra+=pedra*(.245-.33*smoothstep(-.055,.055,q.x+q.y))*(1.-smoothstep(.018,.096,aa));
    return lerp(base,terra,areia);
}

// Distâncias em metros, geradas com os mesmos limites usados para os lotes.
// O asfalto continua no terreno distante sem planos coplanares nem colisores.
TEXTURE2D(_Vale); SAMPLER(sampler_Vale);
half3 Arredores(float2 p,half3 c,half3 piso,half3 relva,float grao,float aa)
{
    float4 mask=SAMPLE_TEXTURE2D_LOD(_Vale,sampler_Vale,p/832.+.5,clamp(log2(aa*1.25),0.,2.));
    float norte=smoothstep(94.5,104.,p.y);
    float sul=smoothstep(106.,116.,-p.y);
    float area=max(max(norte,sul),smoothstep(166.,181.,p.x))*smoothstep(35.5,43.,p.x);
    float transicao=1.-smoothstep(393.,415.,max(abs(p.x),abs(p.y)));
    float via=(1.-mask.r)*11.;
    float passeio=(1.-mask.g)*11.;
    float distancia=min(passeio-5.92,(.85-mask.a)*7.);
    float quarteirao=1.-smoothstep(-.035-aa*.65,.035+aa*.65,distancia);
    half3 campo=relva*half3(.87,.95,1.09)+half3(.026,.03,.05);
    campo=lerp(campo,relva,smoothstep(364.,418.,length(p)));
    // Pequenas alamedas e pátios compartilhados nos fundos das lojas.
    half3 jardins=lerp(campo,piso,quarteirao);
    jardins=lerp(jardins,piso*half3(.85,.69,.62),Linha(distancia+.24,.18,.24+aa));
    // Passeio entre a quadra e as lojas. O pátio é aplicado depois da planta.
    UNITY_BRANCH if(p.x>42. && p.x<88. && p.y> -120. && p.y< -109.)
    {
        float baia=PatioDist(p,float4(42.375,-119.57,86.24,-109.33),1.81);
        // Arremate do gramado junto à saída, entre a rua e as mesas do café.
        float canto=PatioDist(p,float4(86.24,-116.48,89.52,-113.71),.91);
        baia=min(baia,max(PatioDist(p,float4(84.25,-116.64,87.63,-113.65),.19),-canto));
        area*=smoothstep(-.10,.15,baia);
    }
    c=lerp(c,jardins,area);
    if(p.x<0 && p.y< -199.)c=lerp(c,jardins,smoothstep(199.,201.,-p.y)*step(passeio,6.65));
    half3 betume=half3(.258,.249,.326)+.094*(grao-.5);
    betume=lerp(betume,half3(.883,.767,.65),Linha(via-3.03,.07,.11+aa));
    // Centro em coordenadas de mundo. O campo de distância sozinho é
    // grosseiro demais para resolver a pintura de 15 cm nas vistas próximas.
    float dz=min(min(abs(p.y-147.52),abs(p.y-153.)),min(abs(p.y-181.),abs(p.y+149.)));
    dz=min(dz,min(abs(p.y-225.),min(abs(p.y-253.),abs(p.y-282.))));
    float dx=min(min(abs(p.x-234.1),abs(p.x-118.)),min(abs(p.x-178.11),abs(p.x+58.22)));
    dx=min(dx,min(abs(p.x-47.),min(abs(p.x-325.),min(abs(p.x-64.),abs(p.x-143.)))));
    float eixo=Linha(min(dx,dz),.075,max(.09,aa))*saturate(.19/aa);
    float faixa=smoothstep(.42,.5,frac((dx<dz?p.y:p.x)*.183))*(1.-smoothstep(.42,.77,via));
    betume=lerp(betume,half3(.914,.648,.235),eixo*faixa*.89*smoothstep(3.35,4.12,max(dx,dz)));
    // Passagens elevadas junto às junções da rua dos sobrados e do retorno sul.
    // As barras terminam dentro das guias, inclusive na vista de construção.
    float cx=min(abs(p.x-118.),abs(p.x-178.11));
    float cz=min(abs(p.y-181.),min(abs(p.y-147.52),abs(p.y+149.)));
    float cruz=max(cx,cz);
    float zebra=Linha(cruz-5.14,1.05,aa+.035)*Linha(min(cx,cz),2.81,aa+.024);
    float intervalo=abs(frac(min(cx,cz)/.72+.5)-.5);
    zebra*=lerp(1.-smoothstep(.18,.27,intervalo),.44,smoothstep(.04,.27,aa));
    betume=lerp(betume,half3(.945,.862,.693),zebra);
    c=lerp(c,betume,transicao*Linha(via,3.29,aa+.13));
    return c*(1.-.39*mask.b*transicao);
}
