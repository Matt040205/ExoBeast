#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
#include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
#include "LuzSolana.hlsl"
#include "Brisa.hlsl"
#include "FolhaSolana.hlsl"

// XYZ é o apoio real no piso. A parte inteira de W é a espécie e a fração é a semente.
float4 _FolhasNoPiso[512];
struct FolhaPiso
{
    float4 clip:SV_POSITION;
    float3 world:TEXCOORD0;
    float2 uv:TEXCOORD1;
    half3 normal:TEXCOORD2;
    nointerpolation half4 dados:TEXCOORD3;
};

FolhaPiso VertPiso(uint id:SV_VertexID,uint instancia:SV_InstanceID)
{
    float4 apoio=_FolhasNoPiso[instancia];
    float especie=floor(apoio.w);
    float4 v=frac(frac(apoio.w)*float4(1.,31.21,107.53,241.3));
    float s,c;
    sincos(6.283185*v.x,s,c);
    float2 eixo=float2(c,s),lado=float2(-s,c);
    float tamanho=(especie<.5? .177:especie<1.5? .152:.137)+.104*v.y;
    float dist=distance(apoio.xyz,GetCameraPositionWS());
    float alfa=1.-smoothstep(12.+4.*v.z,23.,dist);
    uint canto=id%6;
    bool direita=canto==1||canto==4||canto==5;
    bool topo=canto==2||canto==3||canto==5;
    // Uma sombra de contato e duas metades dobradas ao longo da nervura.
    bool contato=id<6;
    uint parte=contato?0:id/6-1;
    float x=contato?(direita? .66:-.66):((parte%2)+(direita?1.:0.)-1.)*.59;
    float t=contato?(topo?1.16:-.25):((parte/2)+(topo?1.:0.))/6.;
    if(t==0.) t=-.117;
    float curva=(v.z-.5)*.53;
    float aba=.17+.24*v.w;
    float ponta=.066+.143*v.z+max(0.,BrisaSolana(apoio.xz))*.054*v.w;
    float u=t-(.28+.18*v.y);
    float altura=ponta*u*u+abs(x)*aba*(.49+.51*t);
    float2 xy=(t-.5)*eixo+(x+curva*t*(1.-t))*lado;
    float2 declive=eixo*(2.*ponta*u+abs(x)*aba*.51)+lado*((parte%2)?1.:-1.)*aba*(.49+.51*t);
    FolhaPiso o;
    o.world=apoio.xyz;
    o.world.xz+=tamanho*xy;
    o.world.y+=contato? .0007:.0013+tamanho*altura;
    o.normal=normalize(float3(-declive.x,1.,-declive.y));
    o.clip=TransformWorldToHClip(o.world);
    o.uv=float2(t,x);
    o.dados=half4(especie,v.w,alfa,contato?1.:0.);
    return o;
}

half4 FragPiso(FolhaPiso i):SV_Target
{
    float haste=min(.012-abs(i.uv.y),min(i.uv.x+.104,.05-i.uv.x));
    float d=max(haste,SilhuetaFolha(i.uv,i.dados.x));
    float aa=max(.006,fwidth(d));
    half alfa=i.dados.z;
    if(i.dados.w>.5)
        return half4(.043,.036,.072,alfa*.45*smoothstep(-.096-aa,.054,d));
    alfa*=saturate(.5+d/aa);
    clip(alfa-.004);
    Light sol=GetMainLight();
    half3 n=normalize(i.normal);
    half sombra=SombraDaCidade(i.world,n,1.);
    // Mesmas famílias de verde, diferença entre faces e patamares de luz de Copas.
    half3 verde=i.dados.x<.5?half3(.39,.53,.149):half3(.15,.394,.225);
    if(i.dados.x>1.5) verde*=half3(.85,1.,1.11);
    half idade=i.dados.y;
    half3 tinta=lerp(verde,half3(.668,.534,.151),.66*smoothstep(.64,1.,idade));
    half valor=lerp(-.054,.038,step(0.,i.uv.y))+.15*i.uv.x+.18*(idade-.5);
    float linha=abs(frac((i.uv.x-.81*abs(i.uv.y))*5.2)-.5);
    half detalhe=(1.-smoothstep(.012,.08,aa))*smoothstep(.01,.075,d);
    valor+=.091*NervuraFolha(i.uv)+.047*detalhe*(1.-smoothstep(.01,.063,linha));
    valor+=.13*(1.-smoothstep(.002,.014+aa*.4,abs(i.uv.y)))*(1.-smoothstep(.37,.94,i.uv.x));
    half luz=dot(n,sol.direction)*.54+(n.y*.5+.5)*.58+valor*.39-(1.-sombra)*.31;
    tinta*=.98+.64*valor;
    half3 baixo=tinta*half3(.47,.64,.92)+half3(.018,.058,.11);
    half3 meio=tinta*half3(.94,1.,.86)+half3(.018,.046,.027);
    half3 alto=tinta*half3(1.32,1.1,.72)+half3(.211,.13,.055);
    half3 cor=lerp(baixo,meio,smoothstep(.13,.72,luz));
    cor=lerp(cor,alto,smoothstep(.63,.77,luz)*(i.dados.x<.5? .89:.67));
    cor=lerp(cor,cor*half3(1.05,.74,.52),1.-smoothstep(-.01,.017,i.uv.x));
    return half4(AltasLuzesSolana(cor),alfa);
}
