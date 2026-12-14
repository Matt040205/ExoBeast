Shader "ExoBeast/Solana/Fonte Blue Bay"
{
    Properties
    {
        _Agua ("Água rasa", Color) = (.124,.743,.782,1)
        _Fundo ("Fundo", Color) = (.035,.357,.527,1)
        _Espuma ("Espuma", Color) = (.884,1,1,1)
        _Fluxo ("Velocidade da água", Range(0,2)) = 1
    }
    SubShader
    {
        Tags {"RenderPipeline"="UniversalPipeline" "RenderType"="Opaque" "Queue"="Geometry+10"}
        Pass
        {
            Name "Fonte"
            Tags {"LightMode"="UniversalForwardOnly"}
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
                half4 _Agua, _Fundo, _Espuma;
                float _Fluxo;
            CBUFFER_END
            // uv.z identifica a superfície, o filete contínuo ou a gota.
            struct Input {float3 p:POSITION; float3 n:NORMAL; float4 uv:TEXCOORD0; float4 flow:TEXCOORD1;};
            struct Vary {float4 clip:SV_POSITION; float3 p:TEXCOORD0; half3 n:TEXCOORD1; float4 uv:TEXCOORD2; float4 flow:TEXCOORD3;};
            Vary Vert(Input v)
            {
                Vary o;
                float t=_Time.y*_Fluxo;
                if(v.uv.z>1.5)
                {
                    // A duração e o alcance são próprios de cada respingo.
                    float k=frac(t/v.flow.w+v.uv.x);
                    v.p.xz+=v.flow.xy*k;
                    v.p.y+=4.*v.flow.z*k*(1.-k);
                }
                else if(v.uv.z>.5)
                {
                    float crest=sin((v.uv.x-t)*31.+v.uv.w*25.);
                    v.p+=v.n*(v.flow.x*.17*crest);
                }
                o.p=TransformObjectToWorld(v.p);
                o.clip=TransformWorldToHClip(o.p);
                o.n=TransformObjectToWorldNormal(v.n);
                o.uv=v.uv;
                o.flow=v.flow;
                return o;
            }
            half3 Pool(float2 p, float radius, float3 hit, float t, float3 view)
            {
                // Dobra um setor em torno do jato mais próximo para medir as ondas.
                float r=length(p);
                float sector=6.2831853/hit.y;
                float a=atan2(p.y,p.x+.000015)-hit.z;
                float theta=a-sector*round(a/sector);
                float d=length(float2(r*cos(theta)-hit.x,r*sin(theta)));
                float scale=min(1.,radius*.93);
                float2 q=p*7.8;
                q+=.65*sin(q.yx*1.22+float2(1.3,-1.7)*t);
                float3 lines=sin(float3(q.x+t*.78,q.y-t*1.03,q.x+q.y+t*.55));
                float field=(lines.x+lines.y+lines.z)*.35;
                float caustic=1.-smoothstep(.014,.119,abs(field-.145));
                float rim=radius-r;
                float depth=smoothstep(.0,.275*radius,rim)*smoothstep(.14*radius,.39*radius,r);
                half3 water=lerp(_Fundo.rgb,_Agua.rgb,saturate(.31+.68*depth+field*.38));
                water+=caustic*half3(.089,.142,.109)*(.68+.32*lines.z);
                float wave=sin(43.*d/max(.48,scale)-t*12.6+field*2.1);
                float foam=1.-smoothstep(.048,.158,d/scale+field*.043);
                foam+=.71*smoothstep(.81,1.,wave)*(1.-smoothstep(.067,.415,d/scale));
                foam+=.65*(1.-smoothstep(.008,.039,rim+field*.014));
                float sky=pow(1.-saturate(view.y),3.);
                water=lerp(water,half3(.53,.875,.985),sky*.7);
                water+=smoothstep(.89,.99,lines.x*lines.z)*half3(.37,.33,.17);
                return lerp(water,_Espuma.rgb,saturate(foam));
            }
            half4 Frag(Vary i):SV_Target
            {
                float t=_Time.y*_Fluxo;
                float3 view=SafeNormalize(GetCameraPositionWS()-i.p);
                float edge=1.-saturate(abs(dot(normalize(i.n),view)));
                half3 c;
                UNITY_BRANCH if(i.uv.z<.5)
                {
                    c=Pool(i.uv.xy,i.uv.w,i.flow.xyz,t,view);
                    half luz=SombraSolana(i.p,float3(0,1,0),1.h);
                    c*=lerp(half3(.72,.79,.94),half3(1.06,1.02,.96),luz);
                }
                else
                {
                    // A coordenada ao longo do jato representa o tempo de voo.
                    float trail=i.uv.x-t+i.uv.w;
                    float along=sin(28.*trail+sin(i.uv.y*12.566+trail*11.));
                    float light=saturate(.29+.35*along+.75*edge+max(0.,i.n.y)*.24);
                    c=lerp(half3(.255,.78,.91),_Espuma.rgb,light);
                    c+=.24*smoothstep(.8,.99,along);
                    if(i.uv.z>1.5)c=lerp(half3(.52,.873,.97),_Espuma.rgb,.62+edge*.42);
                }
                return half4(c,1);
            }
            ENDHLSL
        }
    }
}
