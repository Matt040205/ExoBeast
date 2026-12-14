using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

// Apenas pontos e atributos de plantio vão para o repositório.
// As malhas ficam na Library e entram prontas na build, sem scripts em Update.
[ScriptedImporter(9, "solanaverde")]
public sealed class SolanaVegetacao : ScriptedImporter
{
    internal const int Version = 1;
    internal enum Species : byte { Relva, Capim, Junco, Arbusto, Samambaia, Flores }

    readonly List<Vector3> vertices = new List<Vector3>();
    readonly List<Vector2> uv = new List<Vector2>();
    readonly List<Color32> colors = new List<Color32>();
    readonly List<int> indices = new List<int>();
    uint state;

    // Exigir os contornos mesmo na primeira importação, antes de abrir a cena.
    static string[] GatherDependenciesFromSourceFile(string assetPath)=>new[]{JardinsSolana.Planta};

    public override void OnImportAsset(AssetImportContext ctx)
    {
        using var input = new BinaryReader(File.OpenRead(ctx.assetPath));
        if (input.ReadInt32()!=Version) throw new InvalidDataException("Formato de plantio incompatível.");
        var atlas = new SolanaFolhas().Bake();
        ctx.AddObjectToAsset("folhas",atlas);
        ctx.SetMainObject(atlas);
        var jardins=JardinsSolana.Ler();
        var porArea=new Dictionary<JardinsSolana.Area,List<(Vector3 p,float dx,float dz,float h,float w,Species tipo,uint variacao)>>();
        while (input.BaseStream.Position<input.BaseStream.Length)
        {
            string sector=input.ReadString();
            Vector3 pivot=PlantarSolana.MeadowPivot(sector);
            bool raised=sector.StartsWith("Cidade/Canteiros ",StringComparison.Ordinal);
            bool grass=sector.StartsWith("Cidade/Gramado ",StringComparison.Ordinal);
            int count=input.ReadInt32();
            for(int j=0;j<count;j++)
            {
                var p = new Vector3(input.ReadSingle(),input.ReadSingle(),input.ReadSingle());
                float sx=input.ReadSByte()*.01f, sz=input.ReadSByte()*.01f;
                var kind=(Species)input.ReadByte();
                float height=input.ReadByte()*.01f;
                float width=input.ReadByte()*.01f;
                state=input.ReadUInt16()+1u;
                if(raised || grass)
                {
                    // O lote de gramado também contém os canteiros de passeio.
                    // A posição original identifica o recipiente antes das edições da cena.
                    var area=jardins.Buscar(raised?"Floreira":"Canteiro",p);
                    if(area==null && grass)
                    {
                        area=jardins.Buscar("Jardim",p);
                        // As covas dos coqueiros recortam o polígono do gramado.
                        // Tufos nas covas ainda pertencem ao jardim que as envolve.
                        if(area==null)
                            foreach(var lote in jardins.areas)
                                if(lote.tipo=="Jardim" && lote.limites.Contains(new Vector2(p.x,p.z)))
                                {
                                    area=lote;
                                    break;
                                }
                    }
                    if(area!=null)
                    {
                        if(!porArea.TryGetValue(area,out var seeds))porArea.Add(area,seeds=new());
                        seeds.Add((p,sx,sz,height,width,kind,state));
                        continue;
                    }
                    if(raised)throw new InvalidDataException("Forração sem floreira em "+p);
                }
                Plant(p,sx,sz,kind,height,width,pivot!=Vector3.zero);
            }
            Export(ctx,sector,pivot);
        }

        foreach(var entry in porArea)
        {
            foreach(var seed in entry.Value)
            {
                state=seed.variacao;
                Plant(seed.p,seed.dx,seed.dz,seed.tipo,seed.h,seed.w);
            }
            Export(ctx,JardinsSolana.Local+entry.Key.Chave,entry.Key.pivo);
        }
    }

    void Export(AssetImportContext ctx,string sector,Vector3 pivot)
    {
        if(vertices.Count==0)return;
        // Cor, densidade e vento usam a posição de origem. Só a geometria é local.
        if(pivot!=Vector3.zero)
            for(int i=0;i<vertices.Count;i++)vertices[i]-=pivot;
        var mesh = new Mesh { name=sector };
        if (vertices.Count>=65535) mesh.indexFormat=IndexFormat.UInt32;
        mesh.SetVertices(vertices);
        mesh.SetUVs(0,uv);
        mesh.SetColors(colors);
        mesh.SetTriangles(indices,0);
        var bounds=mesh.bounds;
        bounds.Expand(.44f); // movimento máximo das pontas
        mesh.bounds=bounds;
        mesh.UploadMeshData(true);
        ctx.AddObjectToAsset(sector,mesh);
        vertices.Clear(); uv.Clear(); colors.Clear(); indices.Clear();
    }

    // Um gerador por touceira, sem alocar objetos temporários.
    float Pick(float a,float b)
    {
        state=unchecked(state*1664525u+1013904223u);
        return Lerp(a,b,(state>>8)*(1f/16777216f));
    }

    static readonly int[] Fan={0,2,4,2,3,4,3,1,4,1,0,4};

    void Plant(Vector3 p,float sx,float sz,Species kind,float height,float width,bool meadow=false)
    {
        bool bush=kind==Species.Arbusto, fern=kind==Species.Samambaia;
        bool flowers=kind==Species.Flores, reed=kind==Species.Junco;
        float noise=Mathf.PerlinNoise(52+p.x*.176f,208+p.z*.176f);
        float tint=Clamp01(noise*1.32f+Pick(-.32f,-.06f));
        Color baseColor=bush ? Color.Lerp(new Color(.055f,.29f,.216f),new Color(.32f,.58f,.153f),tint)
            : reed ? Color.Lerp(new Color(.22f,.36f,.115f),new Color(.69f,.6f,.17f),tint)
            : Color.Lerp(new Color(.14f,.345f,.182f),new Color(.444f,.625f,.192f),tint);
        float angle=Pick(0,PI*2);
        // Na periferia e nos gramados baixos bastam a base e um leque.
        // As margens e a faixa junto às estradas mantêm três direções.
        bool grass=kind==Species.Capim || kind==Species.Relva;
        bool crossed=grass && (p.x < -78 || p.z < -93 || p.z > 55 || p.x > 38 ||
            (p.x < -35 && p.z > -36 && p.z < 17));
        if(crossed) width*=1.09f;
        int total=bush?8:fern?4:(flowers||crossed)?2:3;
        // Entre os prédios o leque fica mais ereto que a roseta de base.
        // O capim alto ganha uma segunda direção para a vista da calçada.
        if(meadow && kind==Species.Capim && p.x<250 && Abs(p.z)<182)total=3;
        float step=bush?2.4f:total==2?PI*.5f:PI*2/total;
        // A faixa rasteira da trilha fecha em manchas, sem pontos isolados
        // demais junto à terra. Mantém o eixo sem folhagem.
        if(grass && p.z>19.7f && p.z<38.85f && p.x> -29.4f && p.x< -13f)
            width=Max(width,.62f+height*.52f);
        for(int i=0;i<total;i++)
        {
            // Inclinação em leque mantém a silhueta e a cobertura vistas de cima.
            float theta=angle+i*step+(grass?Pick(-.37f,.37f):0);
            var outwards=new Vector3(Cos(theta),0,Sin(theta));
            var side=new Vector3(-outwards.z,0,outwards.x);
            float fraction=bush?(i+.5f)/total:0;
            float w=width*(bush?Pick(.47f,.68f):Pick(.84f,1.05f));
            if(meadow && grass && i>0)w=Min(w*.68f,height*2.45f);
            float h=height*(bush?Sqrt(1-.79f*fraction):Pick(.77f,1.1f));
            float spread=w*(bush?.23f:fern?.41f:reed?.26f:crossed?Pick(.25f,.38f):Pick(.17f,.33f));
            // A coroa curva atravessa o centro do arbusto. O capim abre
            // em leques, cada um com uma borda externa irregular.
            bool cap=bush && i<3;
            if (cap) spread=w*.83f;
            if (grass) spread=w*Lerp(.25f,.42f,(spread/w-.17f)/.21f);
            if(meadow && grass && i>0)spread*=.54f;
            float distance=cap?-spread*.41f:bush?width*fraction*.27f:-.08f*spread;
            var root=p+outwards*distance;
            if(cap)root.y+=h*.61f;
            // No atlas as pontas do capim ocupam pouco mais de meia célula.
            // Elevá-las sobre a cobertura sem deslocar a raiz para fora do solo.
            if(grass) h*=meadow && i>0 ? 1.36f : .92f;
            root.y+=sx*outwards.x*distance+sz*outwards.z*distance-(grass?.027f:.043f);
            var half=side*(w*.5f);
            half.y=(sx*half.x+sz*half.z)*(cap?.35f:bush?.75f:1);
            var tip=root+Vector3.up*(cap?h*.27f:h)+outwards*spread;
            tip.y+=spread*(outwards.x*sx+outwards.z*sz)*(cap?.35f:1);
            float sway=Clamp(h*(bush?.41f:1.4f),.08f,1);
            int tile=bush?4+(int)Pick(0,2):fern?6:flowers?7:reed?3:(int)Pick(0,2);
            Color color=baseColor*Pick(.87f,1.14f);
            if (bush) color*=1.06f-fraction*.27f;
            if(meadow && grass && i>0)color*=1.16f;
            Vector2 start=new Vector2((tile%4)*.25f,(tile/4)*.5f);
            // UV.x + 1 identifica leques suplementares, sem outro canal
            // de vértices. A primeira camada conserva a cobertura à distância.
            bool detail=(grass && i>0)||(bush && i>=5);
            if(detail)start.x+=1;
            int a=vertices.Count;
            void Add(Vector3 at,float u,float v)
            {
                vertices.Add(at);
                uv.Add(start+new Vector2(.002f+.246f*u,.004f+.492f*v));
                var col=color*(.68f+.43f*v);
                col.a=sway*v;
                colors.Add(col);
            }

            if (grass && i==0)
            {
                // Cobertura em roseta. A saia segue a tangente do terreno e
                // transita para lâminas altas sem expor a base reta dos planos.
                start=new Vector2(.5f,0);
                var across=outwards*w*.51f;
                across.y=sx*across.x+sz*across.z;
                var hub=p+Vector3.up*(h*.062f);
                sway*=.23f;
                color*=.96f;
                Add(hub-half-across,0,0); Add(hub+half-across,1,0);
                Add(hub-half+across,0,1); Add(hub+half+across,1,1);
                Add(hub+Vector3.up*(h*(meadow?.141f:.42f)),.5f,.5f);
                foreach(int j in Fan)indices.Add(a+j);
                continue;
            }
            // As pontas se abrem em torno de uma raiz compacta. O vértice
            // central dobra a superfície sem duplicar a malha inteira.
            var baseHalf=half*(grass?.77f:bush?.61f:.86f);
            var endHalf=half*(grass?1.05f:1);
            var arch=Vector3.up*(cap?.24f:bush?.15f:.18f)*h;
            Add(root-baseHalf,0,0); Add(root+baseHalf,1,0);
            Add(tip-endHalf-arch*.21f,0,1); Add(tip+endHalf+arch*.21f,1,1);
            if ((bush && i<5) || (fern && i<2))
            {
                Add((root+tip)*.5f+arch,.5f,.5f);
                foreach(int j in Fan)indices.Add(a+j);
            }
            else
            {
                indices.Add(a); indices.Add(a+2); indices.Add(a+1);
                indices.Add(a+1); indices.Add(a+2); indices.Add(a+3);
            }
        }
    }
}