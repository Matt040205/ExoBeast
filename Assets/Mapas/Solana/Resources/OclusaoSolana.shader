Shader "Hidden/ExoBeast/Solana/Contato"
{
    SubShader
    {
        Tags { "RenderPipeline"="UniversalPipeline" }
        ZWrite Off ZTest Always Cull Off

        HLSLINCLUDE
        #include "Packages/com.unity.render-pipelines.universal/ShaderLibrary/DeclareDepthTexture.hlsl"

        float4 Vert(uint id : SV_VertexID) : SV_POSITION
        {
            return GetFullScreenTriangleVertexPosition(id);
        }

        int2 Limitar(int2 pixel)
        {
            return clamp(pixel, 0, int2(_ScaledScreenParams.xy) - 1);
        }
        ENDHLSL

        Pass
        {
            Name "Oclusao"
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Frag

            // Coordenadas em metros no referencial da câmera.
            float3 Ponto(int2 pixel, float2 passo)
            {
                pixel = Limitar(pixel);
                float z = LinearEyeDepth(LoadSceneDepth(pixel), _ZBufferParams);
                return float3((pixel + .5 - .5 * _ScaledScreenParams.xy) * passo * z, z);
            }

            float2 Frag(float4 pos : SV_POSITION) : SV_Target
            {
                int2 pixel = int2(pos.xy);
                float2 passo = 2. / (abs(float2(UNITY_MATRIX_P._m00, UNITY_MATRIX_P._m11)) * _ScaledScreenParams.xy);
                float3 p = Ponto(pixel, passo);
                float peso = (1. - smoothstep(28., 54., p.z)) * (1. - smoothstep(42., 70., _WorldSpaceCameraPos.y));
                UNITY_BRANCH if (peso <= 0.) return float2(0, 55.);

                // Evitar reconstruir a normal através do contorno de um objeto.
                float3 esq = p - Ponto(pixel - int2(1,0), passo);
                float3 dir = Ponto(pixel + int2(1,0), passo) - p;
                float3 baixo = p - Ponto(pixel - int2(0,1), passo);
                float3 cima = Ponto(pixel + int2(0,1), passo) - p;
                float3 n = SafeNormalize(cross(abs(baixo.z) < abs(cima.z) ? baixo : cima,
                                               abs(esq.z) < abs(dir.z) ? esq : dir));

                // Uma espiral por pixel. Cada bloco 3x3 cobre nove rotações
                // diferentes, sem repetir o perfil da peça em dois anéis fixos.
                float raio = clamp(.16 / (p.z * passo.y), 2., 18.);
                uint2 celula = uint2(pixel) % 3u;
                float fase = (celula.x + 3u * celula.y) / 9.;
                float2 eixo;
                sincos(fase * TWO_PI, eixo.y, eixo.x);
                float soma = 0.;
                UNITY_UNROLL for (int i = 0; i < 12; ++i)
                {
                    float r = max(1., raio * (i + .5) / 12.);
                    int2 deslocamento = int2(round(eixo * r));
                    float3 d = Ponto(pixel + deslocamento, passo) - p;
                    float d2 = dot(d,d);
                    float angulo = saturate(dot(n,d) * rsqrt(max(d2, 1.e-8)) - .11);
                    // Só o entorno imediato contribui. A sombra solar fica no atlas.
                    float queda = saturate(1. - d2 / (.42 * .42));
                    soma += angulo * queda * queda;
                    eixo = float2(-.737369 * eixo.x - .675490 * eixo.y,
                                    .675490 * eixo.x - .737369 * eixo.y);
                }
                return float2(min(.20, soma * (.76 / 12.)) * peso, p.z);
            }
            ENDHLSL
        }

        Pass
        {
            Name "Contato"
            Blend DstColor Zero
            ColorMask RGB
            HLSLPROGRAM
            #pragma target 3.5
            #pragma vertex Vert
            #pragma fragment Compor
            TEXTURE2D_X(_BlitTexture);

            half4 Compor(float4 pos : SV_POSITION) : SV_Target
            {
                int2 pixel = int2(pos.xy);
                float2 centro = LOAD_TEXTURE2D_X(_BlitTexture, pixel).rg;
                UNITY_BRANCH if (centro.y >= 54.) return 1;

                // Não transferir o escurecimento do fundo para uma moldura fina.
                float tolerancia = .012 + centro.y * .002;
                float soma = centro.x;
                float pesos = 1.;
                UNITY_UNROLL for (int y = -1; y <= 1; ++y)
                UNITY_UNROLL for (int x = -1; x <= 1; ++x)
                {
                    if (x == 0 && y == 0) continue;
                    float2 vizinho = LOAD_TEXTURE2D_X(_BlitTexture, Limitar(pixel + int2(x,y))).rg;
                    float peso = saturate(1. - abs(vizinho.y - centro.y) / tolerancia);
                    soma += vizinho.x * peso;
                    pesos += peso;
                }
                return half4(1. - soma / pesos * half3(1.,.96,.81), 1.);
            }
            ENDHLSL
        }
    }
}
