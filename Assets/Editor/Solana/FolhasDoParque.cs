using UnityEngine;
using static UnityEngine.Mathf;

// Atlas linear de ramos. R controla o valor da folha, G e B isolam as
// flores e suas gargantas claras. A silhueta é a mesma em todos os passes.
internal sealed class FolhasDoParque
{
    const int Size = 512;
    readonly Color32[] pixels = new Color32[8 * Size * Size];
    readonly System.Random rng = new System.Random(23042);
    int tile;

    float Range(float a, float b) => Lerp(a, b, (float)rng.NextDouble());
    static Vector2 Direction(float a) => new Vector2(Cos(a), Sin(a));

    void Leaf(Vector2 from, Vector2 to, float width, float value, float curl = 0, bool bloom = false)
    {
        var axis = to - from;
        float length = axis.magnitude;
        if (length < .002f) return;
        var along = axis / length;
        int pad = CeilToInt((width + Abs(curl)) * Size + 1);
        int xmin = Max(4, (int)(Min(from.x, to.x) * Size) - pad);
        int xmax = Min(Size - 5, (int)(Max(from.x, to.x) * Size) + pad);
        int ymin = Max(4, (int)(Min(from.y, to.y) * Size) - pad);
        int ymax = Min(Size - 5, (int)(Max(from.y, to.y) * Size) + pad);
        int offset = (tile % 4 + tile / 4 * Size * 4) * Size;
        for (int y = ymin; y <= ymax; y++)
        for (int x = xmin; x <= xmax; x++)
        {
            float u = (x + .5f) / Size - from.x, v = (y + .5f) / Size - from.y;
            float t = (u * along.x + v * along.y) / length;
            if (t <= 0 || t >= 1) continue;
            float wave = 4 * t * (1 - t);
            float d = v * along.x - u * along.y - wave * curl;
            float contour = bloom ? (.28f + .75f * t) * (1 - .17f * SmoothStep(0, 1, InverseLerp(.9f, 1, t)))
                                  : Sqrt(wave) * (1 - t * .43f);
            if (Abs(d) > width * contour) continue;
            float tone = value + (d < 0 ? -.054f : .038f) + .15f * t;
            pixels[offset + y * Size * 4 + x] = new Color32((byte)(Clamp01(tone) * 255),
                bloom ? (byte)255 : (byte)0, (byte)(bloom && t > .8f ? 180 : 0), 255);
        }
    }

    void Spray(Vector2 root, float angle, float length, int count, float tone)
    {
        Vector2 tip = root + Direction(angle) * length;
        Leaf(root, tip, .008f, tone * .53f);
        for (int j = 0; j < count; j++)
        {
            float t = (j + .6f) / count;
            var start = Vector2.Lerp(root, tip, t);
            float a = angle + (j % 2 == 0 ? 1 : -1) * Range(.42f, 1.35f);
            float size = Range(.055f, .103f) * (1 - .21f * t);
            float value = tone + Range(-.16f, .13f) + t * .18f;
            if (tile < 2)
            {
                // Três pontas largas para o plátano.
                for (int l = -1; l <= 1; l++)
                    Leaf(start, start + Direction(a + l * .61f) * size * (l == 0 ? 1 : .69f),
                         .251f * size, value - .04f * Abs(l), size * l * .074f);
            }
            else
            {
                bool fine = tile >= 5;
                Leaf(start, start + Direction(a) * size, (fine ? .191f : .301f) * size, value, Range(-.014f, .014f));
            }
        }
        Leaf(tip - Direction(angle) * .02f, tip + Direction(angle) * .071f, .024f, tone + .13f);
    }

    void Paint()
    {
        var center = new Vector2(.5f, .47f);
        float phase = Range(0, 6);
        for (int i = 0; i < 31; i++)
        {
            float a = phase + i * 2.4f;
            float length = Range(.213f, .361f) + .042f * Sin(5 * a);
            var direction = Direction(a);
            var from = center + new Vector2(Range(-.032f, .032f), Range(-.017f, .037f));
            float tone = Range(.21f, .51f) + .066f * direction.y;
            Spray(from, a, length, tile >= 5 ? 15 : 11, tone);
            if (i % 3 != 0) Spray(from + direction * .165f, a + .61f, length * .592f, 7, tone + .05f);
        }
        // Luz salpicada sobre as folhas internas, sem preencher a borda do recorte.
        for (int i = 0; i < 11; i++)
        {
            float a = Range(0, PI * 2);
            Spray(center + Direction(a) * Range(.02f, .15f), a + Range(-1.1f, 1.1f),
                  Range(.088f, .184f), 7, Range(.32f, .59f));
        }
        if (tile < 6) return;
        for (int i = 0; i < 18; i++)
        {
            var basePoint = center + Direction(i * 2.4f) * Range(.095f, .312f);
            for (int j = 0; j < 11; j++)
            {
                var start = basePoint + Direction(j * 2.4f) * Range(.02f, .068f);
                var end = start + Direction(Range(-2.6f, -.55f)) * Range(.034f, .071f);
                Leaf(start, end, Range(.012f, .019f), Range(.25f, .78f), .007f, true);
            }
        }
    }

    internal Texture2D Bake()
    {
        for (tile = 0; tile < 8; tile++) Paint();
        var map = new Texture2D(Size * 4, Size * 2, TextureFormat.RGBA32, true, true)
        {
            name = "Folhas e jacarandás", filterMode = FilterMode.Trilinear,
            wrapMode = TextureWrapMode.Clamp, anisoLevel = 2
        };
        map.SetPixels32(pixels);
        map.Apply(true, true);
        return map;
    }
}
