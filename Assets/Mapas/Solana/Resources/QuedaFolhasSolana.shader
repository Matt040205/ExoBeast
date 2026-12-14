Shader "Hidden/ExoBeast/Solana/FolhasAoVento"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" "Queue"="Transparent" }
        Pass
        {
            Name "Folhas ao vento"
            Cull Off ZWrite Off ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGB
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Lighting.hlsl"
            #include "../Brisa.hlsl"
            #include "../LuzSolana.hlsl"
            #include "../FolhaSolana.hlsl"

            float4 _FolhasPosicao[96], _FolhasForma[96];
            struct Vary
            {
                float4 clip : SV_POSITION;
                float2 uv : TEXCOORD0;
                float3 world : TEXCOORD1;
                half3 normal : TEXCOORD2;
                nointerpolation half3 tipo : TEXCOORD3;
            };

            Vary Vert(uint id:SV_VertexID,uint folha:SV_InstanceID)
            {
                float4 origem=_FolhasPosicao[folha], dados=_FolhasForma[folha];
                float idade=dados.x, s=dados.y, v=dados.z;
                float freq=3.25+2.1*s;
                float fase=6.283185*v, onda=idade*freq+fase;
                float rajada=BrisaSolana(origem.xz);
                float solta=smoothstep(0.,.48,idade);
                float3 centro=origem.xyz;
                // Oscilação transversal amortecida e pequenas subidas no giro.
                float2 lado=float2(cos(fase),sin(fase));
                centro.xz+=lado*(.14+.15*s)*(cos(fase)-cos(onda))*solta;
                centro.xz+=EixoSolana()*rajada*(.056+.057*v);
                centro.y+=solta*(.061*sin(2*onda)+.055*sin(.53*onda));
                float guinada=6.283185*s+idade*(.62+1.1*v)*(s>.5?1:-1)+.49*sin(.7*onda);
                float inclinacao=.37+.88*sin(onda)+.19*sin(2.12*onda);
                float giro=.31+.92*cos(.72*onda)+.18*rajada;
                float sy,cy,st,ct,sr,cr;
                sincos(guinada,sy,cy); sincos(inclinacao,st,ct); sincos(giro,sr,cr);
                float3 eixo=float3(ct*cy,st,ct*sy);
                float3 faixa=float3(-sy*cr-cy*st*sr,ct*sr,cy*cr-sy*st*sr);
                float3 n=cross(eixo,faixa);
                // Seis trechos curvos. A silhueta é a do pincel de FolhasDoParque.
                uint canto=id%6;
                float x=(canto==1||canto==4||canto==5) ? .59 : -.59;
                float t=(float(id/6)+((canto==2||canto==3||canto==5)?1.:0.))/6.;
                float curva=.067+.10*s;
                float tamanho=(dados.w<.5? .218:dados.w<1.5? .196:.16)+v*.106;
                float dobra=curva*4*t*(1-t)+.04*x*sin(onda+t*3)*t;
                Vary o;
                o.world=centro+tamanho*((t-.46)*eixo+(x+.056*4*t*(1-t))*faixa+n*dobra);
                o.clip=TransformWorldToHClip(o.world);
                o.normal=normalize(n-eixo*(4*curva*(1-2*t)));
                o.uv=float2(t,x);
                o.tipo=half3(dados.w,v,origem.w);
                return o;
            }

            half4 Frag(Vary i):SV_Target
            {
                float2 uv=i.uv;
                float d=SilhuetaFolha(uv,i.tipo.x);
                half alfa=saturate(.5+d/max(.001,fwidth(d)))*i.tipo.z;
                half3 n=normalize(i.normal);
                Light sol=GetMainLight();
                half luz=abs(dot(n,sol.direction));
                half sombra=SombraDaCidade(i.world,n,1);
                clip(alfa-.005);
                half3 escuro=i.tipo.x<.5?half3(.20,.44,.20):half3(.11,.356,.24);
                half3 claro=i.tipo.x<.5?half3(.806,.855,.24):half3(.596,.773,.267);
                if(i.tipo.x>1.5) claro*=half3(.71,.90,1.16);
                half3 tinta=lerp(escuro,claro,saturate((.28+.63*luz+.13*i.tipo.y)*(.63+.37*sombra)));
                half veio=NervuraFolha(uv);
                tinta*=(.84+.23*uv.x+.13*step(0.,uv.y)+.23*veio)*(.9+.14*i.tipo.y);
                return half4(AltasLuzesSolana(tinta),alfa);
            }
            ENDHLSL
        }
        Pass
        {
            Name "Folhas no piso"
            Cull Off ZWrite Off ZTest LEqual
            Blend SrcAlpha OneMinusSrcAlpha
            ColorMask RGB
            HLSLPROGRAM
            #pragma target 4.5
            #pragma vertex VertPiso
            #pragma fragment FragPiso
            #include "../FolhasNoPiso.hlsl"
            ENDHLSL
        }
    }
}
