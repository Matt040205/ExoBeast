using UnityEngine;
using UnityEditor;
using static UnityEngine.Mathf;

// O mesmo layout 4 x 2 de Copas.shader. R é a luminosidade pré-multiplicada
// pelo recorte e G/B ficam livres das máscaras de flores dos jacarandás.
internal static class FolhasDeCoqueiro
{
    const int W = 512, H = 128;

    internal static Texture2D Criar(BuildTarget platform)
    {
        var pixels = new Color32[8*W*H];
        var rng = new System.Random(1978);
        float Range(float a, float b) => Lerp(a, b, (float)rng.NextDouble());

        for (int tile = 0; tile < 8; tile++)
        {
            int offset = (tile % 4 + tile / 4 * H * 4) * W;
            void Paint(int x, int y, float light)
            {
                pixels[offset + y * 4 * W + x] = new Color32((byte)(Clamp01(light)*255), 0, 0, 255);
            }

            // Cada folíolo nasce na nervura central. As duas metades têm
            // recortes independentes e seguem a curvatura da malha da folha.
            for (int side = -1; side <= 1; side += 2)
            {
                int count = 19 + tile % 5;
                float step = .819f / count;
                for (int j = 0; j < count; j++)
                {
                    float start = .079f + (j + Range(-.12f,.12f)) * step;
                    float bend = Range(.057f,.079f) + .033f * start;
                    float extent = Range(.79f,1) * (.67f + .32f * Sin(PI * start));
                    if (j % 6 == tile % 4) extent *= .83f;
                    float width = step * Range(.591f,.727f);
                    float tone = Range(.368f,.611f);
                    float curl = Range(-.025f,.018f);
                    for (int k = 0; k < (H/2 - 3)*extent; k++)
                    {
                        float t = k / ((H/2 - 3)*extent);
                        float centre = start + bend*t + curl*4*t*(1-t);
                        float r = width * Sqrt(1-t*t) * (1 - .58f*t*t);
                        int y = side > 0 ? H/2+k : H/2-1-k;
                        for (int x = CeilToInt((centre-r)*W); x <= Min(W-5,(int)((centre+r)*W)); x++)
                        {
                            float u = (x/(float)W-centre) / Max(.0001f,r);
                            Paint(x,y,tone + (u < 0 ? .04f : -.038f) + .17f*t - .026f*Abs(u));
                        }
                    }
                }
            }

            // Pecíolo e ponta. A margem transparente evita vazamento entre tiles.
            for (int x = 3; x < W-9; x++)
            {
                float t = x/(float)W;
                int r = RoundToInt(3.1f - 2.7f*t + 17.5f*Max(0,1-Abs(t-.879f)/.119f));
                for (int y = 0; y < r; y++)
                {
                    Paint(x,H/2+y,y<2 ? .837f : .572f);
                    Paint(x,H/2-1-y,y<2 ? .644f : .484f);
                }
            }
        }
        var map = new Texture2D(4*W, 2*H, TextureFormat.RGBA32, true, true)
        {
            name = "Folhas de coqueiro", filterMode = FilterMode.Trilinear,
            wrapMode = TextureWrapMode.Clamp, anisoLevel = 4
        };
        map.SetPixels32(pixels);
        map.Apply(true, false);
        // BC3 mantém o canal alfa. Outras plataformas mantêm o RGBA original.
        if (platform == BuildTarget.StandaloneWindows64 || platform == BuildTarget.StandaloneOSX ||
            platform == BuildTarget.StandaloneLinux64)
            EditorUtility.CompressTexture(map, TextureFormat.DXT5, TextureCompressionQuality.Normal);
        map.Apply(false, true);
        return map;
    }
}
