// Solana • embutidos de pedra, em metros sobre XZ. Uma mesma paginação
// atravessa as emendas entre Terrain, passeios e peças das entradas.
#ifndef SOLANA_MOSAICOS
#define SOLANA_MOSAICOS

static const half3 mzCal   = half3(.986,.883,.698);
static const half3 mzMel   = half3(.925,.628,.305);
static const half3 mzArgila= half3(.786,.493,.413);
static const half3 mzVerde = half3(.243,.538,.531);
static const half3 mzMar   = half3(.147,.346,.389);

// Distância negativa dentro. O chanfro é medido ao longo da lateral.
float MzPainel(float2 p, float2 raio, float chanfro)
{
    float2 d=abs(p)-raio;
    return max(max(d.x,d.y),(d.x+d.y+chanfro)*.707107);
}

float MzUnir(float a,float b,float r)
{
    float t=saturate(1.-abs(a-b)/r);
    return min(a,b)-.25*r*t*t;
}

float MzTrecho(float2 p,float2 a,float2 b)
{
    float2 v=b-a, q=p-a;
    return length(q-v*saturate(dot(q,v)/dot(v,v)));
}

float MzDentro(float d,float aa) { return saturate(.5-.5*d/aa); }
float MzFio(float d,float raio,float aa)
{
    return MzDentro(abs(d)-raio,aa)*saturate(raio/aa);
}

// Estrela de oito pontas dobrada em um único setor. Filetes, pontas
// e miolo têm larguras próprias e perdem contraste antes de cintilar.
half3 MzEstrela(half3 c,float2 p,float aa)
{
    float r=length(p);
    float2 a=abs(p);
    float2 q=float2(max(a.x,a.y),min(a.x,a.y));
    float2 b=float2(q.x+q.y,q.x-q.y)*.707107;
    float ponta=min(q.x*.405+q.y*.914,b.x*.405+b.y*.914);
    c=lerp(c,lerp(mzMel,mzCal,MzDentro(q.y-b.y,aa)),MzDentro(ponta-.293,aa));
    c=lerp(c,mzArgila,MzDentro(r-.243,aa));
    c=lerp(c,mzCal,MzDentro(r-.143,aa));
    return c;
}

// Os símbolos usam a mesma moldura. Cada desenho recebe coordenadas
// normalizadas pelo raio do medalhão, com Y voltado para a fachada.
static const int mzArcade=1, mzClube=2, mzSoda=3, mzFitas=4;
static const int mzAurora=5, mzJardim=6, mzParque=7, mzAgua=8;
static const half3 mzCoral=half3(.91,.353,.302);

half3 MzConcha(half3 c,float2 p,float aa)
{
    // Cinco gomos partem da dobradiça e terminam em arcos escalonados.
    float2 q=float2(abs(p.x),p.y+.454);
    float2 a=float2(.924*q.x-.383*q.y,.383*q.x+.924*q.y);
    float2 b=float2(q.x-q.y,q.x+q.y)*.707107;
    float g0=max(q.x-.156*q.y,length(float2(q.x,max(0.,q.y-.887)))-.157);
    float g1=max(abs(a.x)-.166*a.y,length(float2(a.x,max(0.,a.y-.814)))-.15);
    float g2=max(abs(b.x)-.181*b.y,length(float2(b.x,max(0.,b.y-.68)))-.14);
    c=lerp(c,mzCal,MzDentro(min(g0,g2),aa));
    c=lerp(c,mzMel,MzDentro(g1,aa));
    c=lerp(c,mzMar,MzDentro(length(q)-.16,aa));
    c=lerp(c,mzMel,MzDentro(length(q)-.119,aa));
    return lerp(c,mzCal,MzDentro(length(q)-.071,aa));
}

half3 MzRefresco(half3 c,float2 p,float aa)
{
    float canudo=MzTrecho(p,float2(.035,.23),float2(.156,.495));
    canudo=min(canudo,MzTrecho(p,float2(.156,.495),float2(.328,.548)));
    float bolha=min(length(p-float2(-.246,.399))-.079,length(p-float2(-.089,.549))-.05);
    c=lerp(c,mzMel,max(MzFio(canudo,.039,aa),MzDentro(bolha,aa)));
    float copo=max(abs(p.x)-.276-.113*p.y,abs(p.y+.13)-.434);
    c=lerp(c,mzCal,MzDentro(copo,aa));
    c=lerp(c,mzCoral,MzDentro(copo+.056,aa));
    float faixa=max(abs(p.y-.35*p.x+.167)-.071,copo+.05);
    c=lerp(c,mzMel,MzDentro(faixa,aa));
    return lerp(c,mzCal,MzDentro(MzPainel(p-float2(0,.262),float2(.384,.062),.032),aa));
}

half3 MzCassete(half3 c,float2 p,float aa)
{
    float2 q=float2(abs(p.x),p.y);
    float caixa=MzPainel(q,float2(.582,.383),.077);
    c=lerp(c,mzCal,MzDentro(caixa,aa));
    c=lerp(c,mzArgila,MzDentro(caixa+.058,aa));
    float fita=length(float2(max(q.x-.29,0.),q.y-.057));
    c=lerp(c,mzMar,MzDentro(fita-.186,aa));
    float rolo=length(q-float2(.29,.057));
    c=lerp(c,mzCal,MzFio(rolo-.092,.044,aa));
    float faixa=max(abs(q.y+.308)-.079,q.x+.414*q.y-.225);
    return lerp(c,mzMel,MzDentro(faixa,aa));
}

half3 MzRolo(half3 c,float2 p,float aa)
{
    float r=length(p);
    float2 q=float2(abs(p.x),p.y);
    float furo=min(length(q-float2(0,.368)),min(length(q-float2(.35,.114)),length(q-float2(.216,-.298))));
    c=lerp(c,mzMel,MzDentro(r-.62,aa));
    c=lerp(c,mzCal,MzDentro(r-.538,aa));
    c=lerp(c,mzMar,MzDentro(min(furo-.131,r-.105),aa));
    return lerp(c,mzMel,MzDentro(r-.055,aa));
}

half3 MzFolhas(half3 c,float2 p,float aa)
{
    // Quatro folhas nas diagonais dos jardins, com nervura de latão.
    float2 a=abs(p);
    float2 q=float2(a.x+a.y,a.x-a.y)*.707107;
    float folha=length(float2(q.x-.388,abs(q.y)+.117))-.328;
    c=lerp(c,mzVerde,MzDentro(folha,aa));
    c=lerp(c,mzCal,MzFio(folha,.024,aa));
    c=lerp(c,mzMel,MzFio(max(abs(q.y),q.x-.515),.025,aa));
    c=lerp(c,mzMar,MzDentro(length(p)-.184,aa));
    return lerp(c,mzMel,MzDentro(length(p)-.125,aa));
}

half3 MzBola(half3 c,float2 p,float aa)
{
    float r=length(p);
    float2 q=abs(float2(.936*p.x+.352*p.y,.936*p.y-.352*p.x));
    float costura=min(min(q.x,q.y),abs(length(q-float2(.994,0.))-.661));
    half3 gomos=lerp(mzCoral,mzMel,MzDentro(.06-p.y,aa)*.58);
    gomos=lerp(gomos,mzMar,MzFio(costura,.032,aa));
    c=lerp(c,mzCal,MzDentro(r-.665,aa));
    return lerp(c,gomos,MzDentro(r-.612,aa));
}

half3 MzGota(half3 c,float2 p,float aa)
{
    float2 q=float2(abs(p.x),p.y-.021);
    float gota=q.y>.212 ? .812*q.x+.584*q.y-.365 : length(q)-.365;
    c=lerp(c,mzCal,MzDentro(gota,aa));
    c=lerp(c,mzVerde,MzDentro(gota+.063,aa));
    c=lerp(c,mzCal,MzFio(MzTrecho(p,float2(-.15,-.124),float2(-.195,-.032)),.036,aa));
    float onda=length(float2(p.x,(p.y+.32)*2.07))-.534;
    return lerp(c,mzMel,MzFio(max(abs(onda),p.y+.281),.054,aa));
}

half3 MzMedalhao(half3 fundo,float2 q,float raio,float aa,int motivo)
{
    float2 p=q/raio;
    float r=length(p);
    float w=aa/raio;
    half3 c=lerp(mzVerde,mzMar,MzDentro(r-.79,w));
    c=lerp(c,mzCal,MzFio(r-.885,.044,w));
    c=lerp(c,mzMel,MzFio(r-.766,.026,w));
    UNITY_BRANCH if(motivo==mzArcade)c=MzEstrela(c,p,w);
    else if(motivo==mzClube)c=MzConcha(c,p,w);
    else if(motivo==mzSoda)c=MzRefresco(c,float2(-p.y,p.x),w);
    else if(motivo==mzFitas)c=MzCassete(c,float2(p.y,-p.x),w);
    else if(motivo==mzAurora)c=MzRolo(c,p,w);
    else if(motivo==mzJardim)c=MzFolhas(c,p,w);
    else if(motivo==mzParque)c=MzBola(c,p,w);
    else if(motivo==mzAgua)c=MzGota(c,float2(p.y,-p.x),w);
    return lerp(fundo,c,MzDentro(r-1.,w));
}

// Uma fiada encobre a base da anterior. Usar o arco mais alto entre
// vizinhos evita linhas verticais nas emendas das ondas.
half3 MzOndas(float2 q,float aa)
{
    float2 escala=float2(1.34,.475);
    // O pé do arco coincide com o topo da fiada anterior.
    float meia=escala.x*.5;
    float raio=(meia*meia+escala.y*escala.y)/(2.*escala.y);
    float y=floor((q.y-(raio-escala.y))/escala.y);
    float x=(frac(q.x/escala.x-.5*y+.5)-.5)*escala.x;
    float h=q.y-y*escala.y;
    float r=length(float2(x,h));
    float s=length(float2(meia-abs(x),h-escala.y));
    float cobertura=step(r,raio);
    float curva=lerp(s,r,cobertura);
    // Prosseguir com a borda do arco vizinho quando o índice da fiada muda.
    float outro=length(float2(meia-abs(x),h+escala.y));
    float borda=min(abs(r-raio),abs(outro-raio));
    float ondas=min(abs(curva-.54),abs(curva-.383));
    half3 c=lerp(half3(.374,.63,.617),half3(.62,.774,.687),MzDentro(curva-.535,aa));
    c=lerp(c,mzVerde,MzDentro(curva-.38,aa));
    c=lerp(c,mzMar,MzFio(borda,.062,aa));
    c=lerp(c,mzCal,MzFio(borda,.027,aa));
    return lerp(c,mzCal,MzFio(ondas,.017,aa)*saturate((borda-.03)/.04));
}

// A bilheteria recebe duas carreiras de perfurações de película de cinema.
half3 MzCinema(half3 c,float2 q,float aa)
{
    float2 t=abs(q);
    float banda=abs(t.y-.708);
    float janela=max(abs(frac(q.x/.362+.5)-.5)*.362-.099,banda-.056);
    c=lerp(c,mzMar,MzDentro(banda-.135,aa));
    c=lerp(c,mzCal,MzDentro(janela,aa)*saturate(.08/aa));
    float asa=abs(t.y-.223);
    float corte=max(asa,t.x+.58*t.y-5.92);
    c=lerp(c,mzMel,MzFio(corte,.07,aa));
    return lerp(c,mzCal,MzFio(t.y,.035,aa));
}

// As marcações dos dois lados da quadra espelham a linha de lance livre.
half3 MzQuadra(half3 c,float2 q,float aa)
{
    float2 t=abs(q);
    float chave=length(float2(t.x-13.15,t.y));
    float linha=min(abs(chave-1.28),abs(t.y-1.28));
    c=lerp(c,mzVerde,MzDentro(chave-1.28,aa));
    c=lerp(c,mzCal,MzFio(linha,.062,aa));
    c=lerp(c,mzMar,MzFio(abs(t.y-.9),.056,aa));
    float grupo=clamp(floor((t.x-4.75)/4.2+.5),0.,2.);
    float traco=max(abs(t.x-4.75-grupo*4.2)-1.19,t.y-.38);
    float listras=abs(frac((t.x-.5*q.y)/.41)-.5)*.41;
    float tinta=MzDentro(traco,aa)*MzFio(listras,.119,aa);
    return lerp(c,mzMel,tinta);
}

// Um losango a cada módulo. As asas do Arcade repetem os degraus do letreiro.
half3 MzFaixa(half3 c,float2 q,float passo,float aa,bool arcade)
{
    float2 v=abs(q);
    float eixo=v.y;
    float2 f=float2(abs(frac(q.x/passo+.5)-.5)*passo,v.y);
    float gema=(f.x+f.y)*.707107;
    float esc=passo*.16;
    float linha=abs(eixo-esc*.60);
    if(arcade)
    {
        float nivel=clamp(floor(eixo/.29+.5),0.,3.);
        linha=abs(eixo-.29*nivel);
        linha=max(linha,(v.x+1.05*nivel-9.65)*.42);
    }
    c=lerp(c,mzMar,MzFio(linha,.068,aa));
    c=lerp(c,mzMel,MzFio(linha,.031,aa));
    c=lerp(c,mzMar,MzDentro(gema-esc,aa));
    c=lerp(c,mzCal,MzDentro(gema-esc*.83,aa));
    half3 miolo=arcade && v.x>4.3 && v.x<7.2 ? half3(.82,.309,.343) : mzVerde;
    c=lerp(c,miolo,MzDentro(gema-esc*.62,aa));
    return lerp(c,mzMel,MzDentro(gema-esc*.29,aa));
}

// As duas bacias têm raio de 2,06 m. Na orla, dezesseis arcos
// acompanham a água. Na praça cívica os apliques lembram o pórtico.
half3 MzFonte(half3 c,float2 p,float aa,bool orla)
{
    float r=length(p);
    float2 a=abs(p);
    float2 v=float2(max(a.x,a.y),min(a.x,a.y));
    float t=min(v.y,(v.x-v.y)*.707107);
    t=min(t,abs(.382683*v.x-.92388*v.y));
    half3 aro=lerp(mzVerde,mzMar,MzDentro(r-3.39,aa));
    if(orla)
    {
        float onda=length(float2(t,r-2.489));
        aro=lerp(aro,mzVerde,MzDentro(onda-.723,aa));
        aro=lerp(aro,mzCal,MzFio(onda-.723,.047,aa));
        aro=lerp(aro,mzMel,MzFio(onda-.534,.042,aa));
    }
    else
    {
        float placa=MzPainel(float2(t,r-2.899),float2(.303,.35),.117);
        aro=lerp(aro,mzMel,MzDentro(placa,aa));
        aro=lerp(aro,mzArgila,MzDentro(placa+.065,aa));
        aro=lerp(aro,mzCal,MzDentro((t+abs(r-2.9))*.707107-.119,aa));
    }
    aro=lerp(aro,mzVerde,MzDentro(r-2.48,aa));
    aro=lerp(aro,mzCal,MzFio(r-2.45,.047,aa));
    aro=lerp(aro,mzMel,MzFio(r-2.18,.056,aa));
    aro=lerp(aro,mzCal,MzFio(r-3.36,.048,aa));
    return lerp(c,aro,MzDentro(r-3.49,aa));
}

// A porta da Video 99 recebe o sinal de reprodução. O avanço duplo
// marca o vão entre as colunas. As laterais retomam o friso de losangos.
half3 MzVideo(half3 c,float2 q,float aa,bool fachada)
{
    float passo=fachada?1.06:1.11;
    c=MzFaixa(c,q,passo,aa,false);
    float2 h=float2(.429,.232);
    float d=MzPainel(q,h,.106);
    half3 placa=lerp(mzMel,mzMar,MzDentro(d+.038,aa));
    float u=fachada?q.x:(q.x<0.?q.x+.138:q.x-.138);
    float seta=max(-u-.111,(u+1.5*abs(q.y)-.139)*.55);
    placa=lerp(placa,fachada?mzCal:mzMel,MzDentro(seta,aa));
    return lerp(c,placa,MzDentro(d,aa));
}

// Caminhos da orla. Os centros coincidem com os eixos entre as jardineiras
// de PlantarSolana.Quadras.cs. As duas curvas abrem num anel contínuo.
float MzOrla(float2 p)
{
    float trilha=min(MzTrecho(p,float2(43.25,64.84),float2(46.1,68.55)),
                     MzTrecho(p,float2(46.1,68.55),float2(49.65,70.43)));
    trilha=min(trilha,MzTrecho(p,float2(49.65,70.43),float2(54.,70.91)))-1.13;
    float leste=min(MzTrecho(p,float2(54.,70.91),float2(60.,69.86)),
                    MzTrecho(p,float2(60.,69.86),float2(65.53,67.12)));
    leste=min(leste,MzTrecho(p,float2(65.53,67.12),float2(66.65,63.5)))-1.07;
    float eixo=MzPainel(p-float2(54.,71.82),float2(1.05,7.26),.48);
    float bancos=min(MzPainel(p-float2(58.,72.37),float2(.99,1.47),.24),
                     MzPainel(p-float2(57.43,67.94),float2(1.4,1.),.26));
    float d=MzUnir(min(trilha,leste),eixo,.48);
    // O recuo de leitura junto à fonte não deixa uma fenda entre os filetes.
    bancos=min(bancos,MzPainel(p-float2(57.39,69.28),float2(1.21,.92),.42));
    d=MzUnir(d,bancos,.36);
    // Bases das luminárias nos dois acessos curvos.
    d=MzUnir(d,length(p-float2(54.,70.91))-3.72,.45);
    float postes=min(length(p-float2(48.38,71.5)),length(p-float2(63.04,69.38)));
    return MzUnir(d,postes-.537,.35);
}

float MzCivica(float2 p)
{
    // Recuos dos jardins, parada da linha 06 e calçada diante da Prefeitura.
    float d=MzPainel(p-float2(101.435,-64.39),float2(5.695,10.15),1.12);
    d=max(d,-MzPainel(p-float2(100.58,-70.875),float2(2.23,3.04),.94));
    d=max(d,-MzPainel(p-float2(98.73,-57.),float2(3.43,2.47),.87));
    // O pórtico existente tem um sol no eixo X 113,43. A moldura recua
    // diante dos dois vasos e contorna a ilha do estacionamento do Aurora.
    float2 q=p-float2(113.43,-74.95);
    float hall=MzPainel(q,float2(12.8,2.74),.77);
    float vasos=length(float2(abs(q.x)-5.94,q.y+2.24))-.991;
    hall=max(hall,-vasos);
    hall=max(hall,-MzPainel(p-float2(121.57,-72.895),float2(2.24,1.143),.39));
    return MzUnir(d,hall,.5);
}

// Os limites em metros substituem as ilhas verdes de Quadras.png.
// Usar a máscara como corte truncaria o friso do clube e as junções da
// orla. Os retângulos de descarte incluem uma margem para o filtro.
void MosaicoSolana(float2 p,float pixel,inout half4 resultado)
{
    float aa=clamp(.61*pixel,.002,.31);
    float d=100.,largura=.258,passo=0.,raio=0.;
    float2 q=p;
    int motivo=0;
    bool fonte=false,video=false,fachada=false;
    half3 pedra=mzArgila;
    UNITY_BRANCH if(p.y>59.)
    {
        if(p.x<41.5 || p.x>68.2 || p.y<62. || p.y>79.6)return;
        q=p-float2(54.,70.91);
        if(p.x<47.2 && p.y>70.82)
        {
            // Rebaixo do banco junto ao tablado.
            q=p-float2(46.33,72.36);
            d=MzPainel(q,float2(.59,1.31),.22);
            largura=.15;
        }
        else
        {
            d=MzOrla(p);
            largura=.191;
            fonte=true;
            pedra=half3(.873,.681,.524);
        }
    }
    else if(p.y>26.)
    {
        // Star Arcade. O tablado do clube, a oeste, já é um piso acabado.
        q=p-float2(93.,33.72);
        if(any(abs(q)>float2(11.2,2.7)))return;
        d=MzPainel(q,float2(10.76,2.07),.84);
        d=min(d,MzPainel(q,float2(4.12,2.195),.42));
        d=max(d,-MzPainel(p-float2(95.32,36.77),float2(2.04,1.02),.32));
        d=max(d,-MzPainel(p-float2(101.1,36.8),float2(1.59,1.03),.32));
        motivo=mzArcade;
        passo=2.87; raio=1.57;
        pedra=half3(.782,.457,.408);
    }
    else if(p.y>1.)
    {
        if(p.x<77.)
        {
            // Swim Club. Soleira em leque no eixo das portas.
            q=p-float2(54.92,20.9);
            if(any(abs(q)>float2(6.2,2.2)))return;
            d=MzPainel(q,float2(5.82,1.39),.63);
            d=min(d,MzPainel(q,float2(1.99,1.735),.66));
            motivo=mzClube; raio=1.115;
        }
        else
        {
            // Video 99: dois frisos estreitos, fora dos batentes das vagas.
            video=true; fachada=p.x<94.95;
            q=fachada ? (p-float2(94.18,12.24)).yx : p-float2(99.14,20.96);
            float2 faixa=fachada ? q : q-float2(1.11,0.);
            d=MzPainel(faixa,float2(fachada ? 7.955 : 4.85,.398),.197);
            largura=.121;
        }
    }
    else if(p.y> -20.)
    {
        if(p.x<81.)
        {
            // Soda 99. A faixa inteira segue o eixo da porta, ao lado das três mesas.
            q=p-float2(66.39,-4.31);
            d=MzPainel(q-float2(2.23,0.),float2(6.47,1.02),.61);
            passo=1.54; raio=.77; motivo=mzSoda;
        }
        else
        {
            // Na altura do banco o vão útil vai de Z -4,73 até -2,58.
            float eixo=lerp(-4.41,-3.66,smoothstep(92.89,95.95,p.x));
            q=float2(p.x-100.76,p.y-eixo);
            d=MzPainel(q+float2(.96,0.),float2(7.65,.946),.57);
            passo=1.86; raio=.73; motivo=mzFitas;
            pedra=half3(.866,.629,.471);
        }
        largura=.192;
    }
    else if(p.x>131.9)
    {
        // Passagem em cruz nos fundos da Prefeitura.
        q=p-float2(139.55,-87.5);
        if(abs(q.y)>15. || p.x>150.2)return;
        d=MzUnir(MzPainel(q-float2(1.405,0),float2(7.815,1.06),.62),
                 MzPainel(q+float2(0,.05),float2(1.1,12.77),.62),.91);
        raio=1.29; motivo=mzJardim;
        pedra=half3(.854,.622,.507);
    }
    else if(p.x>90.)
    {
        if(p.y> -53.7 || p.y< -78.1 || p.x<94.8 || p.x>127.1)return;
        if(abs(p.x-125.22)<1.62 && abs(p.y+61.849)<7.86)
        {
            // Galeria do Aurora entre fachada e estacionamento.
            motivo=mzAurora;
            q=(p-float2(125.22,-61.849)).yx;
            d=MzPainel(q,float2(7.42,1.102),.53);
            d=min(d,MzPainel(q,float2(1.53,1.217),.29));
            largura=.195; raio=.845;
            pedra=half3(.773,.376,.35);
        }
        else
        {
            q=p-float2(99.53,-63.72);
            d=MzCivica(p);
            fonte=true;
            pedra=half3(.892,.697,.554);
        }
    }
    else if(p.y< -75.)
    {
        // Solana Park. O friso retorna pelas cabeceiras dos dois canteiros.
        q=p-float2(62.15,-83.82);
        if(p.y< -86.1 || p.y> -78.9 || p.x<44.4 || p.x>79.9)return;
        // A bola segue o centro do piso, 1,11 m a leste do vão dos jardins.
        d=MzPainel(q-float2(0.,1.345),float2(17.31,3.115),.83);
        d=max(d,-MzPainel(p-float2(79.17,-84.58),float2(.55,.61),.27));
        d=max(d,-MzPainel(p-float2(52.84,-80.89),float2(7.04,1.31),.55));
        d=max(d,-MzPainel(p-float2(69.78,-80.89),float2(7.56,1.31),.55));
        float suporte=abs(q.x)-12.41;
        d=max(d,.42-length(float2(suporte,p.y+85.46)));
        largura=.194; motivo=mzParque; raio=1.22;
    }
    else
    {
        // Passagem entre reservatórios, com duas alcovas para os bancos.
        q=p-float2(74.48,-63.85);
        if(any(abs(q)>float2(4.8,4.3)))return;
        d=MzPainel(q,float2(4.41,1.15),.71);
        d=MzUnir(d,MzPainel(p-float2(74.569,-66.35),float2(1.34,1.52),.26),.32);
        d=MzUnir(d,MzPainel(p-float2(76.36,-62.47),float2(1.44,1.01),.28),.32);
        largura=.161; raio=.87; motivo=mzAgua;
    }
    UNITY_BRANCH if(d>aa)return;
    float cobertura=MzDentro(d,aa);
    // Afastamento progressivo: a cor média e a silhueta ficam, os frisos
    // desaparecem antes de ficarem menores que um pixel.
    half3 longe=lerp(pedra,mzVerde,.12);
    resultado=half4(longe,cobertura);
    UNITY_BRANCH if(pixel>.29)return;

    float2 losango=float2(q.x-q.y,q.x+q.y)*.707107;
    float2 placa=abs(frac(losango/.603+.5)-.5)*.603;
    float junta=min(placa.x,placa.y);
    float ponto=placa.x+placa.y;
    half3 c=lerp(pedra,mzCal,.18*step(0.,(frac(losango.x/1.206)-.5)*(frac(losango.y/1.206)-.5)));
    c-=.137*MzFio(junta,.007,aa);
    c=lerp(c,mzCal,MzDentro(ponto-.08,aa)*saturate(.06/aa));
    UNITY_BRANCH if(motivo==mzClube)c=MzOndas(q,aa);
    else if(motivo==mzAurora)c=MzCinema(c,q,aa);
    else if(motivo==mzParque)c=MzQuadra(c,q,aa);
    else if(video)c=MzVideo(c,q,aa,fachada);
    UNITY_BRANCH if(passo>0.)c=MzFaixa(c,q,passo,aa,motivo==mzArcade);
    UNITY_BRANCH if(raio>0. && dot(q,q)<(raio+aa)*(raio+aa))c=MzMedalhao(c,q,raio,aa,motivo);
    UNITY_BRANCH if(fonte && dot(q,q)<14.)c=MzFonte(c,q,aa,p.y>59.);

    float borda=-d/largura;
    float w=aa/largura;
    half3 friso=lerp(mzMar,mzVerde,MzDentro(.23-borda,w));
    friso=lerp(friso,mzCal,MzFio(borda-.33,.105,w));
    friso=lerp(friso,mzMel,MzFio(borda-.737,.093,w));
    c=lerp(c,friso,MzDentro(borda-1.,w));
    c=lerp(longe,c,1.-smoothstep(.072,.29,pixel));
    resultado.rgb=c;
}
#endif
