using System;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Xml.Linq;
using UnityEditor;
using UnityEngine;
using Object=UnityEngine.Object;

namespace ExoBeast.CharacterNPR.Editor
{
    // Only for the 06p source atlas. Keep original Krita/PNG files read-only.
    static class AyameMaps
    {
        const int N=2048;
        const string Source="docs/personagens/ayame-06p/Fontes/Krita/Ayame_06p_Acessorios.kra";
        const string Dir=AyamePilot.Dir+"Mascaras/";
        static string Line(Stream stream)
        {
            var s = new StringBuilder();
            int c;
            while ((c=stream.ReadByte())>=0 && c!=10)
            {
                if(s.Length>256)throw new InvalidDataException("Cabeçalho de bloco inválido");
                s.Append((char)c);
            }
            return s.ToString().Trim();
        }

        // Krita v2 RGBA8 tiles contain LZF-compressed planar channel data.
        static void Decode(byte[] input,byte[] output)
        {
            int p=1,q=0;
            while(p<input.Length)
            {
                int c=input[p++];
                if(c<32)
                {
                    Buffer.BlockCopy(input,p,output,q,c+1);
                    q+=c+1;p+=c+1;
                }
                else
                {
                    int n=c>>5;
                    if(n==7)n+=input[p++];
                    int src=q-1-((c&31)<<8)-input[p++];
                    for(int j=0;j<n+2;j++)output[q++]=output[src++];
                }
            }
            if(q!=output.Length)throw new InvalidDataException("Bloco de pintura incompleto");
        }

        static byte[] RegionIds()
        {
            var ids=new byte[N*N];
            var tile=new byte[64*64*4];
            using var zip=ZipFile.OpenRead(Source);
            using var xml=zip.GetEntry("maindoc.xml").Open();
            var layers=XDocument.Load(xml).Descendants().Where(x=>x.Name.LocalName=="layer").ToArray();
            for(int id=1;id<=23;id++)
            {
                var layer=layers.Single(l=>((string)l.Attribute("name")).StartsWith(id.ToString("00")+" "));
                using var data=zip.Entries.Single(e=>e.FullName.EndsWith("/"+(string)layer.Attribute("filename"))).Open();
                if(Line(data)!="VERSION 2"||Line(data)!="TILEWIDTH 64"||Line(data)!="TILEHEIGHT 64"||Line(data)!="PIXELSIZE 4")
                    throw new InvalidDataException("Esperado arquivo Krita 06p RGBA8");
                int count=int.Parse(Line(data).Split(' ')[1]);
                using var br=new BinaryReader(data);
                for(int i=0;i<count;i++)
                {
                    var fields=Line(data).Split(',');
                    int x=int.Parse(fields[0])+(int)layer.Attribute("x");
                    int y=int.Parse(fields[1])+(int)layer.Attribute("y");
                    var bytes=br.ReadBytes(int.Parse(fields[3]));
                    if(x<0 || y<0 || x>N-64 || y>N-64)continue;
                    bool planar=bytes[0]==1;
                    if(planar)Decode(bytes,tile);
                    else if(bytes.Length!=tile.Length+1)throw new InvalidDataException("Bloco desconhecido");
                    for(int j=0;j<4096;j++)
                    {
                        if((planar?tile[12288+j]:bytes[4*j+4])>127)
                            ids[(N-1-y-j/64)*N+x+j%64]=(byte)id;
                    }
                }
            }
            return ids;
        }

        public static void Bake(CharacterLook look)
        {
            var ids=RegionIds();
            var regions=new Color32[N*N];
            int[] counts=new int[24];
            for(int i=0;i<ids.Length;i++)
            {
                int id=ids[i];counts[id]++;
                bool gold=id==8||id==12||id==16||id==17||id==19||id==23;
                int type=id==1?1:gold?3:(id==21||id==22)?2:0;
                regions[i]=new Color32((byte)(type*85),(byte)(id==1?120:210),
                    (byte)(gold?245:type==2?94:12),(byte)(id==1?135:gold?198:244));
            }
            foreach(int id in new[]{1,9,10,14,15,17,19})
                if(counts[id]<100)throw new InvalidDataException("Área ausente "+id);
            Save("Regioes",regions,N);
            BakeStars(ids);
            BakeFace(look);
        }

        [MenuItem("Tools/Character NPR/Regenerar apenas estrelas")]
        public static void RegenerateStars()
        {
            if(EditorApplication.isPlayingOrWillChangePlaymode) return;
            BakeStars(RegionIds());
        }

        static void BakeStars(byte[] ids)
        {
            // Use the original alpha to follow the curved hem, including raised side pleats.
            var body=new Texture2D(2,2,TextureFormat.RGBA32,false,true);
            Color32[] color;
            try
            {
                var path=AyamePilot.Root+"Texturas/Ayame_06p_Corpo.png";
                if(!ImageConversion.LoadImage(body,File.ReadAllBytes(path)) || body.width!=N || body.height!=N)
                    throw new InvalidDataException("Atlas do corpo da 06p incompatível");
                color=body.GetPixels32();
            }
            finally {Object.DestroyImmediate(body);}
            var stars=new Color32[N*N];
            var random=new System.Random(1606);
            int[] dots=new int[24];
            // Keep pinpoints separated even when their UV footprint shrinks.
            var occupied=new bool[N*N];
            for(int i=0;i<36500;i++)
            {
                int x=random.Next(6,N-6),y=random.Next(6,N-6);
                int center=y*N+x;
                int id=ids[center];
                if(id!=9 && id!=14 && id!=15)continue;
                if(id==9 && (color[center].a>=244 || color[center].a<85))continue;
                if(id==14 && random.NextDouble()<.62)continue;
                if(occupied[center])continue;
                dots[id]++;
                bool glint=random.NextDouble()<.045;
                float radius=glint?1.22f:.60f+.48f*(float)random.NextDouble();
                float phase=(float)random.NextDouble();
                float rate=(random.Next(4)+.5f)*.25f;
                for(int dy=-5;dy<=5;dy++)for(int dx=-5;dx<=5;dx++)
                {
                    int j=(y+dy)*N+x+dx;
                    if(dx*dx+dy*dy<=16)occupied[j]=true;
                    if(ids[j]!=id || (id==9 && (color[j].a>=244 || color[j].a<85)))continue;
                    float d2=(dx*dx+dy*dy)/(radius*radius);
                    float energy=Mathf.Exp(-d2);
                    if(glint && (dx==0 || dy==0))
                        energy=Mathf.Max(energy,.51f*Mathf.Exp(-.18f*d2));
                    byte r=(byte)Mathf.RoundToInt(energy*255);
                    if(r<=stars[j].r)continue;
                    // Premultiply both per-point parameters to keep their values stable across mip levels.
                    stars[j]=new Color32(r,(byte)Mathf.RoundToInt(r*phase),
                        (byte)(id==9?65:id==14?135:235),(byte)Mathf.RoundToInt(r*rate));
                }
            }
            if(dots[9]==0 || dots[14]==0 || dots[15]==0)
                throw new InvalidDataException("Confira as regiões 09, 14 e 15 e a transparência da saia");
            Debug.Log($"NPR 06p | pontos UV saia={dots[9]}, laço={dots[14]}, fitas={dots[15]}");
            Save("Estrelas",stars,N);
        }

        // Bake a left/right threshold field into the actual facial UVs instead of mirroring U.
        static void BakeFace(CharacterLook look)
        {
            const int size=512;
            var s=look.surfaces.Single(r=>r.lit.Any(m=>m.name.EndsWith("_Rosto")));
            var mesh=new Mesh();
            s.renderer.BakeMesh(mesh);
            var tris=mesh.GetTriangles(Array.FindIndex(s.lit,m=>m.name.EndsWith("_Rosto")));
            var vertex=mesh.vertices;var uv=mesh.uv;
            Object.DestroyImmediate(mesh);
            var field=new Color32[size*size];
            for(int i=0;i<tris.Length;i+=3)
            {
                int a=tris[i],b=tris[i+1],c=tris[i+2];
                var u=uv[a]*size;var v=uv[b]*size;var w=uv[c]*size;
                var min=Vector2.Min(u,Vector2.Min(v,w)); var max=Vector2.Max(u,Vector2.Max(v,w));
                float Cross(Vector2 x,Vector2 y)=>x.x*y.y-x.y*y.x;
                float det=Cross(v-u,w-u);
                if(Mathf.Abs(det)<.00001f)continue;
                for(int y=Mathf.Max(0,(int)min.y);y<Mathf.Min(size,max.y);y++)
                for(int x=Mathf.Max(0,(int)min.x);x<Mathf.Min(size,max.x);x++)
                {
                    Vector2 offset=new Vector2(x+.5f,y+.5f)-u;
                    float β=Cross(offset,w-u)/det, γ=Cross(v-u,offset)/det;
                    if(β<0||γ<0||β+γ>1) continue;
                    var pos=vertex[a]*(1-β-γ)+vertex[b]*β+vertex[c]*γ;
                    var p=Quaternion.Inverse(look.head.rotation)*(s.renderer.transform.position+
                        s.renderer.transform.rotation*pos-look.head.position)/look.height;
                    float side=Mathf.Clamp(p.x/.146f,-1,1);
                    float chin=Mathf.Clamp01((.048f-p.y)*16);
                    float nose=Mathf.Exp(-side*side*90-(p.y-.048f)*(p.y-.048f)*3200);
                    float cheek=Mathf.Exp(-(p.y-.060f)*(p.y-.060f)*200);
                    float fringe=Mathf.SmoothStep(0,1,Mathf.InverseLerp(.11f,.17f,p.y));
                    float center=.60f-.11f*chin+.045f*cheek+.07f*nose;
                    float shift=side*(.39f-.055f*cheek);
                    field[y*size+x]=new Color(center+shift,center-shift,fringe,1);
                }
            }
            // Dilate UV island borders for bilinear sampling.
            for(int k=0;k<6;k++)
            {
                var tmp=(Color32[])field.Clone();
                for(int i=size+1;i<field.Length-size-1;i++)
                {
                    if(field[i].a!=0)continue;
                    tmp[i]=field[i-1].a!=0?field[i-1]:field[i+1].a!=0?field[i+1]:field[i-size].a!=0?field[i-size]:field[i+size];
                }
                field=tmp;
            }
            Save("RostoLR",field,size);
        }
        static void Save(string name,Color32[] data,int size)
        {
            var tex=new Texture2D(size,size,TextureFormat.RGBA32,false,true);
            tex.SetPixels32(data);tex.Apply();
            string path=Dir+name+".png";
            File.WriteAllBytes(path,tex.EncodeToPNG());
            Object.DestroyImmediate(tex);
            AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
            var ti=(TextureImporter)AssetImporter.GetAtPath(path);
            ti.textureCompression=TextureImporterCompression.Uncompressed;
            ti.sRGBTexture=false;ti.alphaIsTransparency=false;ti.mipmapEnabled=name!="RostoLR";
            ti.wrapMode=TextureWrapMode.Clamp; ti.filterMode=FilterMode.Trilinear;
            ti.SaveAndReimport();
        }
    }
}
