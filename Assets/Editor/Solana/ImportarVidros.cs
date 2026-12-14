using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using ExoBeasts.Solana;
using Unity.Collections;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using static ExoBeasts.Solana.CatalogoVidros;

[ScriptedImporter(12,"solanavidros")]
public sealed class ImportarVidros : ScriptedImporter
{
    const string Bairro="Assets/Mapas/Solana/";
    const string Carros="Assets/Mapas/Ponte/Modelos/mapa modelos/";
    const string Mapas="Assets/Mapas/Ponte/Texturas/Mapa textura/MapaNOVO/";
    static readonly string[] Fontes={Bairro+"Solana.fbx",Bairro+"Arredores.solanavale",
        Bairro+"Conjuntos.solanagrupos",Carros+"Carro01.fbx",Carros+"Carro02.fbx",Carros+"Carro03.fbx"};
    static readonly string[] Mascaras={"CarroComum03.png","CarroEsportivo04.png","Caminhonete04.png"};
    static string[] GatherDependenciesFromSourceFile(string path)=>Fontes;

    readonly List<Peca> pecas=new();
    readonly List<string> inventario=new();
    readonly List<Correcao> revisao=new();
    sealed class Correcao
    {
        internal string malha;
        internal Vector3 centro;
        internal float largura,altura;
        internal int perfil, encontrados;
    }
    static float[] Valores(string s)=>s.Split(' ').Select(x=>float.Parse(x,CultureInfo.InvariantCulture)).ToArray();

    public override void OnImportAsset(AssetImportContext ctx)
    {
        pecas.Clear();inventario.Clear();revisao.Clear();
        inventario.Add("fonte|malha|perfil|paineis|faixas|triangulos|observacao");
        foreach(string linha in File.ReadLines(ctx.assetPath))
        {
            if(string.IsNullOrWhiteSpace(linha)||linha.StartsWith("#"))continue;
            var dados=linha.Split('|');
            var p=Valores(dados[1]);var s=Valores(dados[2]);
            int perfil=int.Parse(dados[3]);
            if(perfil<1||perfil>5)throw new InvalidDataException(linha);
            revisao.Add(new Correcao{malha=dados[0],centro=new Vector3(p[0],p[1],p[2]),largura=s[0],altura=s[1],perfil=perfil});
        }
        foreach(var png in Mascaras)ctx.DependsOnSourceAsset(Mapas+png);
        for(int i=0;i<Fontes.Length;i++)
        {
            string path=Fontes[i];
            Color32[] mascara=null;
            if(i>=3)
            {
                var atlas=new Texture2D(2,2,TextureFormat.RGBA32,false);
                try
                {
                    if(!ImageConversion.LoadImage(atlas,File.ReadAllBytes(Mapas+Mascaras[i-3]))||
                        atlas.width!=1024||atlas.height!=1024)throw new InvalidDataException(path);
                    mascara=atlas.GetPixels32();
                }
                finally { DestroyImmediate(atlas); }
            }
            foreach(var m in AssetDatabase.LoadAllAssetsAtPath(path).OfType<Mesh>())
            {
                if(m.name.StartsWith("COL ")||m.name.StartsWith("Guia "))continue;
                if(i==1 && !m.HasVertexAttribute(VertexAttribute.TexCoord2) &&
                    !m.name.Contains("Ônibus")&&!m.name.Contains("Transit"))continue;
                if(i==2 && !m.HasVertexAttribute(VertexAttribute.TexCoord2) && !m.name.Contains("Torre do centro") && !Octane(m.name))continue;
                Analisar(ctx,m,i,mascara);
            }
        }
        foreach(var r in revisao)
            if(r.encontrados!=1)inventario.Add($"revisar|{r.malha}|{r.perfil}|0|0|0|{r.encontrados} correspondências em {r.centro}");
        var catalogo=ScriptableObject.CreateInstance<CatalogoVidros>();
        catalogo.pecas=pecas.ToArray();
        ctx.AddObjectToAsset("Vidros",catalogo);
        ctx.SetMainObject(catalogo);
        ctx.AddObjectToAsset("Inventário",new TextAsset(string.Join("\n",inventario)){name="Inventário"});
    }

    sealed class Face
    {
        internal Bounds bb;
        internal int eixo,tag;
        internal float largura,altura;
        internal Color32 cor;
        internal readonly List<int> tris=new(2);
        internal bool processada;
    }

    // O mapa atual tem duas famílias de caixilhos. Buscar na mesma coluna,
    // casar as dimensões físicas e conferir a distância entre os planos.
    static bool Faixa(Face a,Face b)
    {
        if(a==b||b.tag==5||b.altura>a.altura*.82f)return false;
        var d=a.bb.center-b.bb.center;
        float z=Abs(d[a.eixo]);
        if(Abs(d[2-a.eixo])>.003f||Abs(d.y)+b.altura*.5f>a.altura*.51f)return false;
        return (Abs(z-.009f)<.0008f && Abs(b.largura-a.largura*.98f)<.003f) ||
            (Abs(z-.007f)<.0008f && Abs(b.largura-a.largura)<.003f && RGB(b.cor)==0x8db6c6);
    }

    static int RGB(Color32 c)=>(c.r<<16)|(c.g<<8)|c.b;
    static bool Octane(string nome)=>nome.StartsWith("Peça · Loja e cobertura · ",StringComparison.Ordinal);
    static int Perfil(string nome,Face a)
    {
        if(nome.StartsWith("2") && string.CompareOrdinal(nome.Substring(0,2),"23")<=0)return 2;
        if(nome.StartsWith("41 ")||nome.StartsWith("01 ")||nome.StartsWith("36 "))return 3;
        return a.bb.center.y<24.5f?1:nome.StartsWith("40 ")?3:2;
    }

    // Só pares de triângulos complementares de um retângulo opaco grande.
    // A caixa do prédio inteiro fecharia marquises, recuos e passagens.
    static Bounds[] Paredes(NativeArray<Vector3> pontos,NativeArray<int> indices)
    {
        var metades=new Dictionary<Bounds,int>();
        var paredes=new List<Bounds>();
        for(int i=0;i<indices.Length;i+=3)
        {
            var a=pontos[indices[i]];var b=pontos[indices[i+1]];var c=pontos[indices[i+2]];
            var caixa=new Bounds(a,Vector3.zero);caixa.Encapsulate(b);caixa.Encapsulate(c);
            var s=caixa.size;
            if(s.sqrMagnitude<60)continue;
            int eixo=s.x<.0001f?0:s.y<.0001f?1:s.z<.0001f?2:-1;
            if(eixo<0)continue;
            int u=(eixo+1)%3,v=(eixo+2)%3;
            if(s[u]<3 || s[v]<3 || s[u]*s[v]<38)continue;
            var min=caixa.min;var max=caixa.max;
            int Vertice(Vector3 p)
            {
                if((p[u]!=min[u] && p[u]!=max[u]) || (p[v]!=min[v] && p[v]!=max[v]))return 0;
                return 1<<((p[u]==min[u]?0:1)+(p[v]==min[v]?0:2));
            }
            int x=Vertice(a),y=Vertice(b),z=Vertice(c);
            if(x*y*z==0 || x==y || y==z || z==x)continue;
            int falta=15^(x|y|z);
            if(metades.TryGetValue(caixa,out var mascara) && (mascara&(8/falta))!=0)
            {
                paredes.Add(caixa);metades.Remove(caixa);
            }
            else metades[caixa]=mascara|falta;
        }
        return paredes.ToArray();
    }
    // Silhueta da própria malha para os quarteirões além da faixa de detalhe.
    // Conservar as faces de maior área e ignorar ornamentos submétricos.
    static Mesh Fundo(AssetImportContext ctx,string chave,Mesh origem,NativeArray<Vector3> p,
        NativeArray<Color32> c,NativeArray<int> ix)
    {
        if(ix.Length<3000)return origem;
        var vertices=new List<Vector3>();
        var cores=new List<Color32>();
        var normais=new List<Vector3>();
        for(int i=0;i<ix.Length;i+=3)
        {
            int a=ix[i],b=ix[i+1],d=ix[i+2];
            var normal=Vector3.Cross(p[b]-p[a],p[d]-p[a]);
            if(normal.sqrMagnitude<.16f)continue; // Área abaixo de 0,2 m².
            normal.Normalize();
            for(int k=0;k<3;k++)
            {
                int j=ix[i+k];
                vertices.Add(p[j]);cores.Add(c[j]);normais.Add(normal);
            }
        }
        if(vertices.Count==0||vertices.Count>ix.Length*.8f)return origem;
        var mesh=new Mesh{name="Fundo · "+origem.name};
        if(vertices.Count>=65535)mesh.indexFormat=IndexFormat.UInt32;
        mesh.SetVertices(vertices);mesh.SetColors(cores);mesh.SetNormals(normais);
        mesh.SetTriangles(Enumerable.Range(0,vertices.Count).ToArray(),0);
        mesh.UploadMeshData(true);
        ctx.AddObjectToAsset("fundo-"+chave,mesh);
        return mesh;
    }

    void Analisar(AssetImportContext ctx,Mesh m,int fonte,Color32[] mascara)
    {
        using var raw=MeshUtility.AcquireReadOnlyMeshData(m);
        var data=raw[0];
        int n=data.vertexCount;
        if(n==0||data.subMeshCount==0)return;
        using var p=new NativeArray<Vector3>(n,Allocator.TempJob);
        using var c=new NativeArray<Color32>(n,Allocator.TempJob);
        using var uv=new NativeArray<Vector2>(n,Allocator.TempJob);
        using var ix=new NativeArray<int>(data.GetSubMesh(0).indexCount,Allocator.TempJob);
        data.GetVertices(p);data.GetIndices(ix,0);
        if(data.HasVertexAttribute(VertexAttribute.Color))data.GetColors(c);
        bool marcada=data.HasVertexAttribute(VertexAttribute.TexCoord2);
        if(mascara!=null)data.GetUVs(0,uv);
        else if(marcada)data.GetUVs(2,uv);
        var pos=new List<Vector3>();var norm=new List<Vector3>();
        var tint=new List<Color32>();var tags=new List<Vector2>();
        var planos=new List<Plano>();
        var colunas=new Dictionary<(int,int),List<Face>>();
        // O centro da faixa pode arredondar para o centímetro ao lado
        // mesmo quando coincide com o do painel dentro de poucos microns.
        IEnumerable<Face> Vizinhas(Face painel)
        {
            int eixo=painel.eixo;
            float centro=painel.bb.center[2-eixo];
            int coluna=RoundToInt(centro*100);
            for(int k=coluna-1;k<=coluna+1;k++)
                if(colunas.TryGetValue((eixo,k),out var grupo))
                    foreach(var face in grupo)
                        if(Abs(face.bb.center[2-eixo]-centro)<.003f)yield return face;
        }
        bool torre=fonte==2 && m.name.Contains("Torre do centro");
        var iluminadas=torre?new List<int>():null;
        var fitas=torre?new List<Bounds>():null;
        var totais=new int[5,3];
        var ajustes=revisao.Where(x=>x.malha==m.name).ToArray();
        // Junto à moldura alguns vidros UV terminam em triângulos muito
        // estreitos. Guardar as arestas confirmadas antes de aceitar as sobras.
        var bordas=mascara!=null?new Dictionary<(int,int),Vector3>():null;
        var sobras=mascara!=null?new List<int>():null;
        (int,int) Aresta(int a,int b)=>a<b?(a,b):(b,a);
        bool carro=true;
        Vector3 Mundo(int i)=>fonte==0?PecasSolana.World(p[i]):p[i];
        bool VidroUV(Vector2 u)
        {
            int x=Clamp((int)(u.x*1024),0,1023),y=Clamp((int)(u.y*1024),0,1023);
            return RGB(mascara[y*1024+x])==0x2e1c30;
        }
        void Adicionar(int t,int tag,Color32 cor,bool exterior=false)
        {
            int perfil=Abs(tag);
            int a=ix[t],b=ix[t+1],d=ix[t+2];
            // Alguns FBX mantêm a escala 100 no Transform. Normalizar só
            // depois de verificar a área para não perder vidros estreitos.
            Vector3 normal=Vector3.Cross(p[b]-p[a],p[d]-p[a]);
            float comprimento=normal.magnitude;
            if(comprimento<1e-10f)return;
            normal/=comprimento;
            // Os leques das janelas têm enrolamento inverso no FBX.
            if(exterior && Vector3.Dot(normal,p[a]-m.bounds.center)<0)normal=-normal;
            totais[perfil,2]++;
            for(int j=0;j<3;j++)
            {
                pos.Add(p[ix[t+j]]);norm.Add(normal);
                tint.Add(cor);tags.Add(new Vector2(perfil,tag<0?1:0));
            }
            if(tag<0)return;
            if(perfil!=4)carro=false;
            // Agrupar por plano local. A orientação final segue o Transform da peça.
            var bb=new Bounds(p[a],Vector3.zero);
            bb.Encapsulate(p[b]);bb.Encapsulate(p[d]);
            for(int j=0;j<planos.Count;j++)
            {
                var plano=planos[j];
                // Nos três carros UV, 3,5 cm locais chegavam a unir os dois
                // lados da cabine por causa da escala de importação.
                float tolerancia=mascara==null?.035f:m.bounds.size.magnitude*.001f;
                if(Vector3.Dot(plano.normal,normal)<.99998f ||
                   Abs(Vector3.Dot(plano.normal,plano.ponto-p[a]))>tolerancia)continue;
                plano.limites.Encapsulate(bb);
                planos[j]=plano;return;
            }
            planos.Add(new Plano{limites=bb,normal=normal,ponto=p[a]});
        }
        int Marca(int i)=>marcada&&Abs(uv[i].y-17)<.01f?RoundToInt(uv[i].x):0;
        bool Comum(int t,int a,int b,int d)
        {
            int iguais=0;
            for(int j=0;j<3;j++)
            {
                int v=ix[t+j];
                if(v==a||v==b||v==d)iguais++;
            }
            return iguais>=2;
        }
        for(int t=0;t<ix.Length;t+=3)
        {
            int a=ix[t],b=ix[t+1],d=ix[t+2];
            if(mascara!=null)
            {
                Vector2 centro=(uv[a]+uv[b]+uv[d])/3;
                // No cupê o vidro traseiro lateral é uma tira estreita do atlas.
                // Os aros das rodas compartilham a tinta, mas em ilhas minúsculas.
                float area=Vector3.Cross(p[b]-p[a],p[d]-p[a]).magnitude;
                if(!VidroUV(centro))continue;
                bool lateral=fonte==4 && centro.y>.92f &&
                    ((centro.x>.23f&&centro.x<.28f)||(centro.x>.59f&&centro.x<.66f));
                if(lateral || (area>=m.bounds.size.sqrMagnitude*.00088f &&
                   VidroUV(Vector2.Lerp(centro,uv[a],.62f))&&
                   VidroUV(Vector2.Lerp(centro,uv[b],.62f))&&VidroUV(Vector2.Lerp(centro,uv[d],.62f))))
                {
                    Adicionar(t,4,new Color32(47,48,79,255));
                    if(area>1e-10f)
                    {
                        var normal=Vector3.Cross(p[b]-p[a],p[d]-p[a])/area;
                        bordas[Aresta(a,b)]=bordas[Aresta(b,d)]=bordas[Aresta(d,a)]=normal;
                    }
                }
                else sobras.Add(t);
                continue;
            }
            int tag=Marca(a);
            if(tag!=Marca(b)||tag!=Marca(d)||tag>4||tag< -4)continue;
            if(tag!=0)
            {
                Adicionar(t,tag,tag<0?new Color32(52,72,99,255):c[a]);
                totais[Abs(tag),tag<0?1:0]++;
                continue;
            }
            if(fonte==1 && !m.name.Contains("Ônibus") && !m.name.Contains("Transit"))continue;
            var bb=new Bounds(Mundo(a),Vector3.zero);
            bb.Encapsulate(Mundo(b));bb.Encapsulate(Mundo(d));
            Vector3 s=bb.size;
            int eixo=s.x<s.z?0:2;
            float largura=s[2-eixo];
            int rgb=RGB(c[a]);
            if(fonte==0 && m.name=="27 Sunset Swim")
            {
                // Abóbada envidraçada. Os perfis estreitos da estrutura ficam opacos.
                bool teto=Abs(s.z-33.6f)<.01f && s.x>.12f && s.y>.08f;
                bool ponta=rgb==0x428998 && s.z<.001f && s.x>1;
                if(teto||ponta){Adicionar(t,3,c[a],true);totais[3,0]++;continue;}
            }
            if(s[eixo]>.001f)continue;
            if(fonte==0 && m.name=="21 Casa Mariposa" && rgb==0x302e50 &&
                Abs(s.y-.417f)<.004f && Abs(largura-1.14f)<.004f)
            {
                // Cinco visores sobre o portão seccional.
                Adicionar(t,2,c[a]);totais[2,0]++;continue;
            }
            if(fonte==0 && rgb==0x243654 && m.name.Length>2 && m.name[0]=='2' &&
               m.name[1]>='0' && m.name[1]<='3' && s.y>.10f && s.y<1.4f && largura<1.4f)
            {
                // Reconhecer o setor de 11,25 graus em qualquer ordem de vértices.
                float x=(p[a]-p[b]).magnitude,y=(p[b]-p[d]).magnitude,z=(p[d]-p[a]).magnitude;
                float raio=Max(x,Max(y,z)),corda=Min(x,Min(y,z));
                bool arco=raio>.4f && raio<1.4f && Abs(corda-raio*.196034f)<.002f &&
                          Abs(x+y+z-corda-2*raio)<.004f;
                bool porta=largura>.64f && largura<.83f && s.y>.96f && s.y<1.08f && bb.center.y<24;
                if(arco||porta){Adicionar(t,2,c[a],true);totais[2,0]++;continue;}
            }
            if(fonte==0 && m.name.StartsWith("41 ") && m.name.EndsWith(" Offices"))
            {
                // Fitas de vidro, salas iluminadas e a faixa de brilho sobre elas.
                bool fita=Abs(s.y-2.51f)<.005f && largura>14 && largura<16;
                bool sala=rgb==0xe6a573 && Abs(s.y-2.31f)<.005f && Abs(largura-2.35f)<.005f;
                bool brilho=rgb==0x9fa6ba && Abs(s.y-.199f)<.004f && Abs(largura-2.61f)<.005f;
                if(fita||sala||brilho)
                {
                    var tinta=c[a];
                    if(sala)tinta.a=152;
                    if(brilho)tinta=new Color32(78,92,123,255);
                    Adicionar(t,brilho?-3:3,tinta);totais[3,brilho?1:0]++;continue;
                }
            }
            if(fonte==1 && m.name.Contains("Ônibus 06"))
            {
                bool lateral=rgb==0x304961 && Abs(s.y-.888f)<.01f && Abs(largura-1.007f)<.01f;
                bool frente=rgb==0x395270 && Abs(s.y-1.04f)<.01f && Abs(largura-1.079f)<.01f &&
                    Vector3.Dot(Vector3.Cross(p[b]-p[a],p[d]-p[a]),p[a]-m.bounds.center)>0;
                bool faixa=rgb==0x406484 && Abs(s.y-.72f)<.012f && largura>.4f;
                if(lateral||frente||faixa)
                {
                    Adicionar(t,faixa?-4:4,faixa?new Color32(45,68,96,255):c[a]);
                    totais[4,faixa?1:0]++;continue;
                }
            }
            if(s.y<.12f||largura<.22f)continue;
            if(torre && largura>4 && Abs(s.y-1.75f)<.01f)
            {
                fitas.Add(bb);
                Adicionar(t,3,c[a]);totais[3,0]++;continue;
            }
            if(torre && rgb==0xffc456 && Abs(s.y-.75f)<.002f)
            {
                iluminadas.Add(t);
                continue;
            }
            if(fonte==1 && RGB(c[a])==0x25405c && s.y>.42f)
            {
                Adicionar(t,4,c[a]);totais[4,0]++;continue;
            }
            if((fonte!=0 && !Octane(m.name)) || s.y>10 || largura>12)continue;
            var key=(eixo,RoundToInt(bb.center[2-eixo]*100));
            if(!colunas.TryGetValue(key,out var lista))colunas[key]=lista=new List<Face>();
            Face face=null;
            foreach(var f in lista)
                if(f.tris.Count==1&&Comum(f.tris[0],a,b,d))
                    {
                        face=f;face.bb.Encapsulate(bb);face.altura=face.bb.size.y;break;
                    }
            if(face==null)
            {
                face=new Face{bb=bb,eixo=eixo,largura=largura,altura=s.y,cor=c[a]};
                lista.Add(face);
            }
            face.tris.Add(t);
        }
        // Exigir a mesma tinta UV, dois índices em comum e continuidade
        // do plano. Rodas e acessórios também usam o tom de vidro.
        if(sobras!=null)
        {
            foreach(int t in sobras)
            {
                int a=ix[t],b=ix[t+1],d=ix[t+2];
                if(!bordas.TryGetValue(Aresta(a,b),out var normal) &&
                   !bordas.TryGetValue(Aresta(b,d),out normal) &&
                   !bordas.TryGetValue(Aresta(d,a),out normal))continue;
                var face=Vector3.Cross(p[b]-p[a],p[d]-p[a]);
                if(Vector3.Dot(face,normal)>.99998f*face.magnitude)
                    Adicionar(t,4,new Color32(47,48,79,255));
            }
        }
        // As salas acesas são caixas que atravessam a torre. Só as faces
        // externas sobre a fita de vidro recebem a película comercial.
        if(torre)
        {
            foreach(int t in iluminadas)
            {
                int a=ix[t],b=ix[t+1],d=ix[t+2];
                var bb=new Bounds(p[a],Vector3.zero);
                bb.Encapsulate(p[b]);bb.Encapsulate(p[d]);
                var normal=Vector3.Cross(p[b]-p[a],p[d]-p[a]).normalized;
                int lateral=Abs(normal.x)>.99f?2:0;
                if(!fitas.Any(f=>Abs(f.center.y-bb.center.y)<.002f &&
                    Abs(Vector3.Dot(normal,bb.center-f.center)-.03f)<.002f &&
                    Abs(Vector3.Dot(normal,f.size))<.002f &&
                    bb.min[lateral]>=f.min[lateral] && bb.max[lateral]<=f.max[lateral]))continue;
                var tinta=c[a];tinta.a=152;
                Adicionar(t,3,tinta);totais[3,0]++;
            }
        }
        var duvidas=0;
        foreach(var lista in colunas.Values)
        {
            foreach(var a in lista)
            foreach(var r in ajustes)
                if((a.bb.center-r.centro).sqrMagnitude<.0001f &&
                   Abs(a.largura-r.largura)<.007f && Abs(a.altura-r.altura)<.007f)
                {
                    r.encontrados++;
                    a.tag=a.tag==0?r.perfil:5;
                }
        }
        foreach(var lista in colunas.Values)
        foreach(var a in lista.OrderByDescending(x=>x.altura))
        {
            if(a.processada||a.tag==5||a.altura<.4f)continue;
            var faixas=Vizinhas(a).Where(x=>!x.processada&&x.tag==0&&Faixa(a,x)).ToArray();
            if(ajustes.Any(r=>r.encontrados>1&&(r.centro-a.bb.center).sqrMagnitude<.0001f))continue;
            if(a.tag==0 && faixas.Length==0)
            {
                // Vitrines sem brilho fixo, encaixadas no rebaixo do caixilho.
                // Cinco lojas têm caixilhos laterais de 25 cm. Validar ainda a altura e o recuo.
                bool rebaixo=a.altura>1 && a.largura>.65f && Vizinhas(a).Any(x=>RGB(x.cor)==0x25324e&&
                    (Abs(x.largura-a.largura-.28f)<.003f ||
                     (m.name.StartsWith("40 ") && a.eixo==0 && Abs(x.largura-a.largura-.25f)<.003f)) &&
                    Abs(x.altura-a.altura-.31f)<.003f&&
                    Abs(Abs(x.bb.center[a.eixo]-a.bb.center[a.eixo])-.016f)<.001f&&
                    Abs(x.bb.center.y-a.bb.center.y)<.003f);
                bool bilheteria=m.name=="24 Cinema Aurora" && RGB(a.cor)==0x243654 &&
                    Abs(a.largura-.842f)<.002f&&Abs(a.altura-1.296f)<.003f;
                if(!rebaixo&&!bilheteria)continue;
            }
            if(a.tris.Count!=2 || faixas.Any(f=>f.tris.Count!=2) || faixas.Length>2)
            {duvidas++;continue;}
            int perfil=a.tag!=0?a.tag:Perfil(m.name,a);
            totais[perfil,0]+=2;
            foreach(int t in a.tris)Adicionar(t,perfil,a.cor);
            foreach(var f in faixas)
            {
                f.processada=true;
                totais[perfil,1]+=2;
                foreach(int t in f.tris)Adicionar(t,-perfil,a.cor);
            }
        }
        if(duvidas>0)inventario.Add($"revisar|{m.name}|0|0|0|0|{duvidas} faces ambíguas");
        if(pos.Count==0)return;
        var mesh=new Mesh{name="Vidro · "+m.name};
        if(pos.Count>=65535)mesh.indexFormat=IndexFormat.UInt32;
        mesh.SetVertices(pos);mesh.SetNormals(norm);mesh.SetColors(tint);mesh.SetUVs(0,tags);
        mesh.SetTriangles(Enumerable.Range(0,pos.Count).ToArray(),0);
        mesh.UploadMeshData(true);
        AssetDatabase.TryGetGUIDAndLocalFileIdentifier(m,out string guid,out long id);
        ctx.AddObjectToAsset(guid+"-"+id,mesh);
        pecas.Add(new Peca{origem=m,pelicula=mesh,planos=planos.ToArray(),
            fundo=carro?null:Fundo(ctx,guid+"-"+id,m,p,c,ix),
            paredes=carro?Array.Empty<Bounds>():Paredes(p,ix),veiculo=carro,duplaFace=carro||m.name=="27 Sunset Swim"});
        for(int i=1;i<=4;i++)if(totais[i,2]>0)
            inventario.Add($"{fonte}|{m.name}|{i}|{totais[i,0]/2}|{totais[i,1]/2}|{totais[i,2]}|{(mascara==null?"":"máscara UV")}");
    }
}
