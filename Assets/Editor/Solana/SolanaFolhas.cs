using System;
using UnityEngine;
using static UnityEngine.Mathf;

// Atlas linear de recortes. R = luz na folha, G = flores, B = miolo, A = cobertura.
// Os oito desenhos compartilham UV e material. O atlas só é produzido na importação.
internal sealed class SolanaFolhas
{
    const int S = 512, W = S * 4;
    readonly Color32[] pixels = new Color32[W * S * 2];
    readonly System.Random rng = new System.Random(45916);
    int tile;

    float Pick(float a, float b) => Mathf.Lerp(a,b,(float)rng.NextDouble());
    static Vector2 At(float t) => new Vector2(Cos(t), Sin(t));

    // Lâmina em coordenadas locais. O eixo central é uma parábola.
    void Leaf(Vector2 start, Vector2 end, float radius, float bend, float tone,
              bool blade = false, byte flower = 0, byte heart = 0)
    {
        var axis = end - start;
        float len = axis.magnitude;
        if (len < .0001f) return;
        var dir = axis / len;
        var across = new Vector2(dir.y,-dir.x);
        int pad = CeilToInt((radius + Abs(bend)) * S) + 1;
        int x0 = Max(4, FloorToInt(Min(start.x,end.x)*S)-pad);
        int x1 = Min(S-5, CeilToInt(Max(start.x,end.x)*S)+pad);
        int y0 = Max(4, FloorToInt(Min(start.y,end.y)*S)-pad);
        int y1 = Min(S-5, CeilToInt(Max(start.y,end.y)*S)+pad);
        int offset = (tile % 4) * S + (tile / 4) * S * W;
        for (int y=y0; y<=y1; y++)
        for (int x=x0; x<=x1; x++)
        {
            Vector2 v = new Vector2((x+.5f)/S,(y+.5f)/S) - start;
            float t = Vector2.Dot(v,dir)/len;
            if (t < 0 || t > 1) continue;
            float a = 4*t*(1-t);
            float w = radius * (blade ? (1-t)*(.9f+.68f*t) : Sqrt(a)*(.8f+.23f*t));
            float dx = Vector2.Dot(v,across) - bend*a;
            if (Abs(dx)>w) continue;
            float l = tone + (dx<0 ? -.038f : .03f) + t*.13f;
            pixels[offset + y*W + x] = new Color32((byte)(Clamp01(l)*255),flower,heart,255);
        }
    }

    void Grass(bool high)
    {
        // Cada família nasce de um ponto diferente. As laterais não terminam
        // numa base reta quando a câmera vê os tufos por cima.
        for (int group=0;group<5;group++)
        {
            float cx=.18f+.154f*group+Pick(-.028f,.028f);
            float y=Pick(-.06f,.09f);
            float size=Pick(.78f,1.04f)*(1-.6f*Abs(cx-.5f));
            for(int j=0;j<(high?7:10);j++)
            {
                float dir=Pick(-1,1);
                float x=cx+dir*.066f;
                float tip=Clamp(cx+dir*Pick(.11f,.21f)+(cx-.5f)*.15f,.022f,.978f);
                float h=Min(.973f,size*Pick(.46f,.98f)*(1-.21f*Abs(dir)));
                Leaf(new Vector2(x,y+Pick(-.08f,.08f)),new Vector2(tip,h),
                    high?Pick(.008f,.019f):Pick(.014f,.029f),
                    (x-tip)*Pick(.11f,.34f),Pick(.34f,.79f),true);
            }
        }
    }

    void Groundcover()
    {
        // Arcos desenhados em camadas, com os centros desencontrados.
        for(int tier=0;tier<3;tier++)
        for(int i=0;i<11;i++)
        {
            float a=i*2.4f+tier;
            var center=Vector2.one*.5f+At(a)*Pick(.07f,.29f);
            float scale=1-.19f*tier;
            for(int j=0;j<12;j++)
            {
                float direction=a+Pick(-2.11f,2.11f);
                var d=At(direction)*Pick(.128f,.26f)*scale;
                var dest=center+d;
                if((dest-Vector2.one*.5f).magnitude>.48f)continue;
                Leaf(center,dest,Pick(.014f,.030f)*scale,Pick(-.036f,.036f),
                     Pick(.16f,.50f)+tier*.136f);
            }
        }
    }

    void Branches(bool round)
    {
        for (int i=0; i<14; i++)
        {
            float x=Pick(.12f,.88f);
            float h=Pick(.57f,.91f)-1.24f*Pow(x-.5f,2);
            var foot=new Vector2(.5f+(x-.5f)*.65f,0);
            var end=new Vector2(x,h);
            Leaf(foot,end,.009f,0,.18f,true);
            for (int j=1;j<=10;j++)
            {
                float t=j*.094f;
                float angle=1.57f+((j%2)*2-1)*Pick(.44f,1.51f);
                var start=Vector2.Lerp(foot,end,t);
                var d=At(angle)*Pick(.093f,.168f)*(1-.18f*t);
                Leaf(start,start+d,d.magnitude*(round?.39f:.29f),Pick(-.014f,.014f),
                    Pick(.19f,.56f)+.28f*start.y);
            }
            Leaf(end,end+new Vector2(Pick(-.055f,.055f),.077f),.023f,0,.74f);
        }
    }

    void Fern()
    {
        for (int i=-3; i<=3; i++)
        {
            float a=i*.30f;
            Vector2 Point(float t) => new Vector2(.5f+Sin(a)*.54f*t, t*(.87f-.39f*Abs(a))+.43f*t*(1-t));
            for (int j=0;j<23;j++)
            {
                float t=j/23f;
                var p=Point(t);
                var tangent=(Point(t+.044f)-p).normalized;
                Leaf(p,p+tangent*.071f,.004f,0,.47f,true);
                if (j<4) continue;
                float w=.115f*Sin(t*PI)*Pick(.83f,1.04f);
                var fan=tangent*.62f+new Vector2(-tangent.y,tangent.x)*(j%2==0?1:-1);
                Leaf(p,p+fan*w,w*.143f,.008f,.49f+.22f*t);
            }
        }
    }

    void Blossoms()
    {
        for (int i=0;i<12;i++)
        {
            var c=new Vector2(Pick(.11f,.89f),Pick(.31f,.9f));
            float r=Pick(.029f,.069f);
            Leaf(new Vector2(.5f,0),c,.007f,.021f,.32f,true);
            byte petal=(byte)(i%3==0?135:255);
            for (int j=0;j<5;j++) Leaf(c,c+At(j*1.25664f+i)*r,r*.37f,0,.86f,false,petal);
            Leaf(c-Vector2.up*r*.23f,c+Vector2.up*r*.23f,r*.23f,0,1,false,255,255);
        }
    }

    internal Texture2D Bake()
    {
        for(tile=0;tile<8;tile++)
        {
            switch(tile)
            {
                case 0: case 1: Grass(false); break;
                case 2: Groundcover(); break;
                case 3: Grass(true); break;
                case 4: case 5: Branches(tile==4); break;
                case 6: Fern(); break;
                case 7: Blossoms(); break;
            }
        }
        var tex=new Texture2D(W,2*S,TextureFormat.RGBA32,true,true)
        {
            name="Folhas de Solana", wrapMode=TextureWrapMode.Clamp,
            filterMode=FilterMode.Trilinear, anisoLevel=4
        };
        tex.SetPixels32(pixels);
        tex.Apply(true,true);
        return tex;
    }
}