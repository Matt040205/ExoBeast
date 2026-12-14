using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

// Oito recortes compartilhados. RGB guarda a pintura, A a cobertura.
// Os pixels transparentes ficam pretos para gerar mips pré-multiplicados.
internal sealed class FloresDeSolana
{
    internal enum Motivo { Jade, Forracao, Coral, Rosa, Margarida, Papoula, Fita, Agapanto }
    const int Size = 256, Width = 4 * Size;
    readonly Color32[] pixels = new Color32[Width * 2 * Size];
    readonly System.Random rng = new System.Random(9108);
    int offset;

    float Pick(float a, float b) => Lerp(a, b, (float)rng.NextDouble());
    static Vector2 Dir(float t) => new Vector2(Cos(t), Sin(t));
    static Color Ink(int rgb) => new Color32((byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb, 255);

    // Pincel em coordenadas locais do ramo. Uma metade da folha pega mais luz.
    enum Shape { Leaf, Stem, Petal, Bract }
    void Stroke(Vector2 a, Vector2 b, float radius, Color color, Shape shape = Shape.Leaf, float curl = 0)
    {
        float length = (b-a).magnitude;
        if (length < .001f) return;
        Vector2 along = (b-a)/length;
        float pad = radius + Abs(curl) + .01f;
        int x0 = Max(3, FloorToInt((Min(a.x,b.x)-pad)*Size));
        int x1 = Min(Size-4, CeilToInt((Max(a.x,b.x)+pad)*Size));
        int y0 = Max(3, FloorToInt((Min(a.y,b.y)-pad)*Size));
        int y1 = Min(Size-4, CeilToInt((Max(a.y,b.y)+pad)*Size));
        for (int y = y0; y <= y1; y++)
        for (int x = x0; x <= x1; x++)
        {
            float dx = (x+.5f)/Size-a.x, dy = (y+.5f)/Size-a.y;
            float t = (dx*along.x+dy*along.y)/length;
            if (t<0 || t>1) continue;
            float wave = 4*t*(1-t);
            float d = (dy*along.x-dx*along.y-wave*curl)/radius;
            float w = Sqrt(wave);
            switch (shape)
            {
                case Shape.Stem: w = 1-.36f*t; break;
                case Shape.Petal: w *= .56f+.72f*t; break;
                case Shape.Bract: w *= .45f+1.08f*t; w *= 1-.56f*Max(0,(t-.79f)/.21f); break;
                default: w *= 1-.56f*t*t; break;
            }
            if (Abs(d)>w) continue;
            float light = .73f+.34f*t + (d>0 ? .064f : -.045f);
            if (Abs(d)<.042f && t<.8f) light += .095f;
            Color shade = color*light;
            shade.a = 1;
            pixels[offset+y*Width+x] = shade;
        }
    }

    void Branch(Vector2 start, Vector2 end, float size, Color c, int pairs)
    {
        Vector2 axis = (end-start).normalized;
        float angle = Atan2(axis.y,axis.x);
        Stroke(start,end,.006f,c*.69f,Shape.Stem);
        for (int j=0; j<pairs*2; j++)
        {
            float t = (j+.3f)/(pairs*2);
            float sign = j%2==0 ? 1 : -1;
            Vector2 from = Vector2.Lerp(start,end,t);
            float length = size * Pick(.78f,1.09f) * (1-.25f*t);
            Stroke(from,from+Dir(angle+sign*Pick(.73f,1.48f))*length,
                length*.366f,c*(Pick(.69f,.97f)+.24f*t),Shape.Leaf,length*sign*.074f);
        }
        Stroke(end-axis*.033f,end+axis*(size*.65f),.24f*size,c*1.23f);
    }

    void Greens(bool small)
    {
        var root = new Vector2(.5f,.016f);
        Color shade = Ink(small ? 0x508f37 : 0x165652);
        Color tip = Ink(small ? 0xacca46 : 0x7ec148);
        int n = small ? 17 : 10;
        for (int j=0; j<n; j++)
        {
            float t = j/(n-1f), x = Pick(-.32f,.32f);
            var end = new Vector2(.5f+x,.28f+.54f*t-1.68f*x*x+Pick(-.04f,.04f));
            Branch(root+new Vector2(x*.34f,0),end,small ? .139f : .212f,
                Color.Lerp(shade,tip,t*t*Pick(.34f,1)),small ? 4 : 3);
        }
        // Folhas da frente ocultam as interseções dos ramos.
        for (int i=-1; i<=1; i++)
            Branch(root,new Vector2(.5f+.265f*i,.4f-.07f*Abs(i)),small ? .12f : .18f,
                   Color.Lerp(shade,tip,.32f),3);
    }

    void Blossom(Vector2 center, float r, int count, Color c, Shape form, float tilt)
    {
        float phase = Pick(0,6.28f);
        float width = count==3 ? .727f : count==5 ? .38f : count==6 ? .304f : .186f;
        for (int j=0; j<count; j++)
        {
            var dir = Dir(phase+j*2*PI/count+Pick(-.114f,.114f));
            dir.y *= tilt;
            Stroke(center,center+dir*(r*Pick(.88f,1.06f)),width*r,
                c*Pick(.93f,1.14f),form,r*Pick(-.055f,.055f));
        }
        Color core = Ink(count==3 ? 0xfff6cc : count==6 ? 0xf8edff : 0xffb627);
        for (int j=0; j<5; j++)
            Stroke(center,center+Dir(j*1.2566f)*r*.219f,r*.117f,core,Shape.Petal);
    }

    void Bougainvillea(bool rose)
    {
        var p = new Vector2(.5f,.5f);
        var c = Ink(rose ? 0xec427d : 0xff7567);
        Blossom(p,.443f,3,c,Shape.Bract,.98f);
        for (int i=0;i<3;i++)
            Blossom(p+Dir(i*2.094f)*.048f,.052f,5,Ink(0xfff2c5),Shape.Petal,1);
    }

    void Flowers(bool orange)
    {
        var root = new Vector2(.5f,.013f);
        for (int j=-1; j<=1; j++)
        {
            var p = new Vector2(.5f+.29f*j, .815f-Abs(j)*Pick(.107f,.326f));
            Branch(root,Vector2.Lerp(root,p,.52f),.12f,Ink(0x96ba39),3);
            Stroke(root,p,.009f,Ink(0x9cb749),Shape.Stem,-.024f*j);
            Blossom(p,orange ? .161f : .134f,orange ? 5 : 12,
                    Ink(orange ? 0xff9f23 : 0xfff8df),Shape.Petal,Pick(.64f,.98f));
        }
    }

    void Ribbon()
    {
        // A margem clara destaca as folhas curvadas dos agapantos.
        for (int y=3;y<Size-3;y++)
        {
            float t=y/(float)Size;
            float w=.475f * (1-.22f*t) * Sqrt(1-t*t);
            for (int x=3;x<Size-3;x++)
            {
                float d=(x/(float)Size-.5f)/w;
                if (Abs(d)>1) continue;
                Color c=Color.Lerp(Ink(0x0b5853),Ink(0x7fbe79),t);
                c*= (d>0 ? 1.06f : .83f) + (Abs(d)<.06f || d>.91f ? .17f : 0);
                c.a=1;
                pixels[offset+y*Width+x]=c;
            }
        }
    }

    internal Texture2D Paint(BuildTarget platform)
    {
        void Start(Motivo tile) => offset = ((int)tile%4 + (int)tile/4*Width)*Size;
        Start(Motivo.Jade); Greens(false);
        Start(Motivo.Forracao); Greens(true);
        Start(Motivo.Coral); Bougainvillea(false);
        Start(Motivo.Rosa); Bougainvillea(true);
        Start(Motivo.Margarida); Flowers(false);
        Start(Motivo.Papoula); Flowers(true);
        Start(Motivo.Fita); Ribbon();
        Start(Motivo.Agapanto); Blossom(new Vector2(.5f,.5f),.44f,6,Ink(0xd1aeff),Shape.Leaf,1);
        var atlas = new Texture2D(Width,2*Size,TextureFormat.RGBA32,true,true)
        {
            name = "Canteiros", wrapMode = TextureWrapMode.Clamp,
            filterMode = FilterMode.Trilinear, anisoLevel = 2
        };
        atlas.SetPixels32(pixels);
        atlas.Apply(true,false);
        if (platform==BuildTarget.StandaloneWindows64 || platform==BuildTarget.StandaloneLinux64 ||
            platform==BuildTarget.StandaloneOSX)
            EditorUtility.CompressTexture(atlas,TextureFormat.DXT5,TextureCompressionQuality.Normal);
        atlas.Apply(false,true);
        return atlas;
    }
}