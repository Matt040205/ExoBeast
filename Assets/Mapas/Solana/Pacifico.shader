Shader "ExoBeast/Solana/Pacifico"
{
    Properties
    {
        _SunDirection ("Direcao solar", Vector) = (-0.93833,0.28872,0.19020,0)
        [Enum(Economico,0,Equilibrado,1,Alto,2)] _Detalhe ("Detalhe 3D", Float) = 1
        _SombraNuvens ("Sombra das nuvens", Range(0,1)) = .60
        _Deformacao ("Deformação das nuvens", Range(0,2)) = 1
        _Cobertura ("Ajuste da cobertura", Range(-1,1)) = 0
        _Velocidade ("Velocidade do vento", Range(0, 3)) = 1
        _Fase ("Tempo inicial (s)", Float) = 0
    }
    SubShader
    {
        Tags { "Queue"="Background" "RenderType"="Background" "PreviewType"="Skybox" }
        Cull Off ZWrite Off
        Pass
        {
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag
            #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/Core.hlsl"
            CBUFFER_START(UnityPerMaterial)
                float4 _SunDirection;
                float _Velocidade, _Fase, _Detalhe, _Cobertura, _SombraNuvens, _Deformacao;
            CBUFFER_END

            struct Sky { float4 clip : SV_POSITION; float3 ray : TEXCOORD0; };
            Sky Vert(float4 vertex : POSITION)
            {
                Sky o;
                o.clip = TransformObjectToHClip(vertex.xyz);
                o.ray = vertex.xyz;
                return o;
            }

            half4 Frag(Sky i) : SV_Target
            {
                float3 d = normalize(i.ray);
                float3 sol = normalize(_MainLightPosition.y > .001 ? _MainLightPosition.xyz : _SunDirection.xyz);
                float2 oeste = normalize(sol.xz + float2(0,.00001));
                float frente = dot(d.xz,oeste);
                float raio = max(.00001,length(d.xz));
                float elevacao = atan2(d.y,raio);
                float dist2 = max(0.,1.-dot(d,sol));
                half poente = smoothstep(-.8,.94,frente);

                // A névoa nas montanhas continua encontrando o mesmo horizonte.
                half3 baixo = lerp(half3(.770,.729,.902),half3(.974,.803,.822),poente);
                half3 meio = lerp(half3(.781,.672,.926),half3(1.025,.742,.829),poente);
                half3 ceu = lerp(baixo,meio,smoothstep(-.04,.345,elevacao));
                ceu = lerp(ceu,half3(.544,.516,.828),smoothstep(.28,.93,elevacao));
                ceu.b += .077h * smoothstep(.32,.61,elevacao)*(1-smoothstep(.61,.92,elevacao));
                ceu = lerp(ceu,half3(.342,.337,.677),smoothstep(.97,1.52,elevacao));
                half luz = exp2(-dist2*20);
                ceu = lerp(ceu,half3(1.036,.827,.685),luz*.94h);
                ceu += half3(.042,.073,.086)*exp2(-dist2*85);

                // O volume em coordenadas do mundo é composto sobre o fundo na URP.
                half disco = 1-smoothstep(.00086,.00099,dist2);
                ceu += half3(1.26,1.11,.985)*disco;

                ceu += half3(.095,.075,.034)*luz + half3(.114,.079,.059)*exp2(-dist2*232);
                ceu += half3(.118,.093,.062)*exp2(-abs(d.y-sol.y)*460)*exp2(-dist2*34);
                return half4(ceu,1);
            }
            ENDHLSL
        }
    }
}
