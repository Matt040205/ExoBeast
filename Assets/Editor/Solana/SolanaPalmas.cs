using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using Unity.Collections;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;

// Uma malha por grupo original. Toda a modelagem e a pintura ocorrem na importação.
[ScriptedImporter(19, "solanapalmas")]
public sealed partial class SolanaPalmas : ScriptedImporter
{
    const string Folder = "Assets/Mapas/Solana/";
    const string Source = Folder + "Solana.fbx";
    const string Planting = Folder + "Coqueiros.solanapalmas";
    const string Street = "09 Palmeras", Promenade = "10 Paseo", Quay = "38 Cais";
    const string Menu = "Tools/ExoBeast/Solana/Aplicar coqueiros";
    PecasSolana pieces;
    JardinsSolana jardins;
    Color32[] turf;
    int resolution;
    bool OnLawn(Vector3 p)
    {
        int x=FloorToInt((p.x+40)*resolution/208),z=FloorToInt((p.z+112)*resolution/208);
        return x>=0 && x<resolution && z>=0 && z<resolution && turf[x+z*resolution].r>190;
    }
    readonly List<Vector3> pos = new List<Vector3>(), norm = new List<Vector3>();
    readonly List<Vector2> uv = new List<Vector2>();
    readonly List<Color32> colors = new List<Color32>();
    readonly List<int> trunks = new List<int>(), leaves = new List<int>(), beds = new List<int>();
    System.Random rng;
    float Range(float a,float b) => Lerp(a,b,(float)rng.NextDouble());
    static Vector3 Local(Vector3 v) => new Vector3(v.x,-v.z,v.y);
    static Vector3 Ray(float angle) => new Vector3(Cos(angle),0,Sin(angle));
    static readonly Vector3 Up = Vector3.up;
    static readonly Vector3 Wind = new Vector3(.86f,0,.51f);

    public override void OnImportAsset(AssetImportContext ctx)
    {
        jardins=new JardinsSolana();
        ctx.DependsOnArtifact(Source);
        ctx.DependsOnSourceAsset(Folder+"Quadras.png");
        var map=new Texture2D(2,2,TextureFormat.RGB24,false,true);
        try
        {
            if(!map.LoadImage(File.ReadAllBytes(Folder+"Quadras.png")))throw new InvalidDataException("Quadras.png");
            turf=map.GetPixels32();
            resolution=map.width;
        }
        finally {DestroyImmediate(map);}
        var atlas = FolhasDeCoqueiro.Criar(ctx.selectedBuildTarget);
        ctx.AddObjectToAsset("folhas",atlas);
        ctx.SetMainObject(atlas);
        ctx.AddObjectToAsset("canteiros",new FloresDeSolana().Paint(ctx.selectedBuildTarget));
        var planting = File.ReadAllLines(ctx.assetPath)
            .Where(s => !string.IsNullOrWhiteSpace(s) && !s.TrimStart().StartsWith("#"))
            .Select(s => s.Split((char[])null,StringSplitOptions.RemoveEmptyEntries)).ToArray();
        if (planting.Any(r => (r.Length!=9 && (r.Length!=11 || r[0]!="09")) || (r[0]!="09" && r[0]!="10") ||
                              r[1].Length != 1 || !"ABC".Contains(r[1])))
            throw new InvalidDataException("Linha de plantio inválida em " + ctx.assetPath);

        // As duas colunas opcionais ancoram a alvenaria original à nova raiz.
        var moves = planting.Where(r=>r.Length==11).Select(r=>{
            float N(int i) => float.Parse(r[i],CultureInfo.InvariantCulture);
            return (source:new Vector2(N(9),N(10)), target:new Vector2(N(2),N(4)));
        }).ToArray();

        foreach (string group in new[] { Street, Promenade, Quay })
        {
            pieces=new PecasSolana();
            pos.Clear(); norm.Clear(); uv.Clear(); colors.Clear();
            trunks.Clear(); leaves.Clear(); beds.Clear(); flowers.Clear();
            if (group != Promenade) CopyBeds(group,moves,planting);
            foreach (var r in planting.Where(r => group.StartsWith(r[0],StringComparison.Ordinal)))
            {
                float N(int i) => float.Parse(r[i],CultureInfo.InvariantCulture);
                if (!(N(5)>3 && N(8)>1)) throw new InvalidDataException(string.Join(" ",r));
                // Semente local. A edição de uma árvore não muda suas vizinhas.
                rng = new System.Random((int)Round(N(2)*1000) ^ (int)Round(N(4)*9187));
                int start=pos.Count;
                var foot=new Vector3(N(2),N(3),N(4));
                Palm(r[1][0],foot,N(5),new Vector3(N(6),0,N(7)),N(8));
                pieces.Range(start,pos.Count,group==Street?"Coqueiro":"Coqueiro do passeio",foot);
            }
            // As floreiras da avenida usam o mesmo atlas do comércio. A altura
            // da raiz é independente do pé, que fica enterrado 27 cm.
            if(group==Street)
            foreach(var row in planting.Where(r=>r[0]=="10"))
            {
                float x=float.Parse(row[2],CultureInfo.InvariantCulture);
                if(Abs(x-169.9f)<.01f)
                {
                    int start=pos.Count;
                    var center=new Vector3(x,20.12f,float.Parse(row[4],CultureInfo.InvariantCulture));
                    RaisedBed(center,2.08f,4.49f);
                    pieces.Range(start,pos.Count,"Flores da avenida",center);
                }
            }
            if ((group != Quay && trunks.Count == 0) || (group != Promenade && flowers.Count == 0)) throw new InvalidDataException("Grupo vazio " + group);
            var mesh = new Mesh {name = group};
            if (pos.Count >= 65535) mesh.indexFormat = IndexFormat.UInt32;
            mesh.SetVertices(pos); mesh.SetNormals(norm); mesh.SetUVs(0,uv); mesh.SetColors(colors);
            mesh.subMeshCount = group == Street ? 4 : 2;
            int sub = 0;
            if (group != Quay)
            {
                mesh.SetTriangles(trunks,sub++,false);
                mesh.SetTriangles(leaves,sub++,false);
            }
            if (group != Promenade)
            {
                mesh.SetTriangles(beds,sub++,false);
                mesh.SetTriangles(flowers,sub,false);
            }
            mesh.RecalculateBounds();
            var bounds = mesh.bounds;
            bounds.Expand(.68f);
            mesh.bounds = bounds;
            if(group==Quay)
            {
                int a=pieces.Add("Banco do cais",new Vector3(44.855f,20,34));
                int b=pieces.Add("Banco do cais",new Vector3(44.855f,20,51));
                int c=pieces.Add("Banco do cais",new Vector3(44.855f,20,64));
                pieces.Export(ctx,mesh,true,p=>p.x>44.17f && p.x<45.42f && p.z>30 && p.z<67
                    && p.y>20.009f && Abs(p.y-20.014f)>.0002f
                    ? p.z<42?a:p.z<58?b:c : 0);
            }
            else pieces.Export(ctx,mesh,true);
            mesh.UploadMeshData(true);
            ctx.AddObjectToAsset(group,mesh);
        }
        ctx.AddObjectToAsset("contornos",new TextAsset(JsonUtility.ToJson(jardins)){name="Jardins"});
    }

    // O FBX compartilha o grupo 09 entre palmeiras, floreiras e plantas.
    // Separa ilhas por posição (as cores e normais duplicam os índices).
    // A alvenaria e a terra de uma mesma ilha se deslocam juntas.
    void CopyBeds(string group, (Vector2 source,Vector2 target)[] moves,string[][] planting)
    {
        bool quay = group == Quay;
        var source = AssetDatabase.LoadAssetAtPath<GameObject>(Source);
        var f = source.GetComponentsInChildren<MeshFilter>(true).Single(t => t.name==group);
        var m = f.sharedMesh;
        if (m.subMeshCount != 1 || m.GetIndexCount(0)!=(quay ? 2742 : 48423)*3)
            throw new InvalidDataException("Verifique o grupo de Solana no FBX: "+group+".");
        using var data = MeshUtility.AcquireReadOnlyMeshData(m);
        var mesh = data[0];
        int n = mesh.vertexCount;
        using var verts = new NativeArray<Vector3>(n,Allocator.TempJob);
        using var ns = new NativeArray<Vector3>(n,Allocator.TempJob);
        using var tex = new NativeArray<Vector2>(n,Allocator.TempJob);
        using var cs = new NativeArray<Color32>(n,Allocator.TempJob);
        using var buffer = new NativeArray<int>((int)m.GetIndexCount(0),Allocator.TempJob);
        var indices = buffer; // compactação in-place, sem duplicar o buffer
        mesh.GetVertices(verts); mesh.GetNormals(ns); mesh.GetColors(cs); mesh.GetIndices(indices,0);
        if (m.HasVertexAttribute(VertexAttribute.TexCoord0)) mesh.GetUVs(0,tex);

        var islands = new Dictionary<Vector3,int>();
        var parent = new int[indices.Length/3];
        int Find(int i)
        {
            while (parent[i]!=i) i = parent[i] = parent[parent[i]];
            return i;
        }
        int total = 0;
        for (int i=0; i<indices.Length; i+=3)
        {
            // Em Z local as folhas antigas dos canteiros terminam em 21,092.
            // O menor triângulo de tronco nesta faixa tem altura de 0,94.
            float a=verts[indices[i]].z, b=verts[indices[i+1]].z, c=verts[indices[i+2]].z;
            float high=Max(a,Max(b,c));
            if (!quay && (high>=21.2f || high-Min(a,Min(b,c))>=.9f)) continue;
            int current = total/3;
            parent[current]=current;
            for (int j=i; j<i+3; j++)
            {
                int k=indices[j];
                indices[total++]=k;
                if (islands.TryGetValue(verts[k],out int other)) parent[Find(other)]=current;
                else islands.Add(verts[k],current);
            }
        }

        var counts = new int[total/3];
        for (int i=0; i<counts.Length; i++) counts[Find(i)]++;
        var map = new int[n];
        var frames = new Dictionary<int,Bounds>();
        var offsets = new Dictionary<int,Vector3>();
        if (!quay)
        {
            for (int i=0; i<total; i+=3)
            {
                int id=Find(i/3);
                if (counts[id]!=238) continue;
                for (int j=i; j<i+3; j++)
                {
                    var p=verts[indices[j]];
                    if (!frames.TryGetValue(id,out var bounds)) bounds=new Bounds(p,Vector3.zero);
                    bounds.Encapsulate(p);
                    frames[id]=bounds;
                }
            }
            foreach (var move in moves)
            {
                var frame=frames.Single(kv=>Vector2.Distance(
                    new Vector2(kv.Value.center.x,-kv.Value.center.y),move.source)<.1f);
                var delta=move.target-move.source;
                offsets.Add(frame.Key,new Vector3(delta.x,-delta.y,0));
            }
        }
        // Molde da floreira da esquina do Vista Palms em coordenadas do FBX.
        int model=quay ? -1 : frames.Single(kv=>Vector2.Distance(
            new Vector2(kv.Value.center.x,-kv.Value.center.y),new Vector2(121.25f,37.45f))<.1f).Key;
        var ids=new Dictionary<int,int>();
        foreach(var frame in frames)
        {
            offsets.TryGetValue(frame.Key,out var delta);
            var p=PecasSolana.World(frame.Value.center+delta);
            ids.Add(frame.Key,pieces.Add("Floreira",new Vector3(p.x,frame.Value.min.z,p.z)));
        }
        var pattern=new List<int>(238*3);
        var ground = new List<Vector3>();
        for (int i=0; i<total; i+=3)
        {
            int id=Find(i/3);
            int faces=counts[id];
            // Cada tufo no gramado tem seis folhas dobradas na mesma raiz.
            if ((!quay && faces==12 || quay && faces==14) && id==i/3)
            {
                Vector3 root=verts[indices[i]];
                for (int j=i+1; j<i+3; j++)
                    if (verts[indices[j]].z<root.z) root=verts[indices[j]];
                // No cais só o vértice inferior do arbusto verde marca o vaso.
                if (!quay || root.z<20.6f) ground.Add(new Vector3(root.x,root.z,-root.y));
            }
            if (quay ? faces==14 : faces!=238 && faces!=2) continue;
            for (int j=i; j<i+3; j++)
            {
                int k=indices[j];
                if (map[k]==0)
                {
                    offsets.TryGetValue(id,out var offset);
                    pos.Add(verts[k]+offset); norm.Add(ns[k]); uv.Add(tex[k]); colors.Add(cs[k]);
                    map[k]=pos.Count;
                    if(ids.TryGetValue(id,out int owner))pieces.Mark(pos.Count-1,owner);
                }
                beds.Add(map[k]-1);
                if (id==model) pattern.Add(map[k]-1);
            }
        }
        if (quay)
        {
            if (beds.Count!=(2742-12*14)*3 || ground.Count!=6)
                throw new InvalidDataException("Revise as seis jardineiras junto aos bancos do cais.");
            foreach (var p in ground) Bench(p);
            return;
        }
        if (total!=29727*3 || beds.Count!=(20*238+49*2)*3 || frames.Count!=20 || ground.Count!=330)
            throw new InvalidDataException("Revise as ilhas das floreiras, pétalas e tufos do grupo 09 de Solana.");

        foreach (var entry in frames)
        {
            offsets.TryGetValue(entry.Key,out var offset);
            var frame=entry.Value;
            var p=frame.center+offset;
            int start=pos.Count;
            RaisedBed(new Vector3(p.x,frame.max.z-.059f,-p.y),frame.size.x,frame.size.y);
            var pivot=new Vector3(p.x,frame.min.z,-p.y);
            var size=new Vector2(frame.size.x,frame.size.y);
            jardins.Adicionar("Floreira",pivot,new Rect(new Vector2(p.x,-p.y)-size*.5f,size));
            pieces.Range(start,pos.Count,"Flores",pivot);
        }
        var template=frames[model];
        if (offsets.TryGetValue(model,out var shift)) template.center+=shift;
        SidewalkPlanters(template,pattern);
        LawnBorders(template,pattern,planting);
        // Os tufos antigos do FBX ficam no miolo. Na borda entra a fileira
        // de primaveras, inclusive junto às vagas ao sul do Pacific Park.
        foreach (var p in ground)
            if(p.x<40 || p.z< -111 || p.z>91 || p.x>164 || LawnCenter(p))
            {
                int start=pos.Count;
                Garden(p);
                var jardim=jardins.Buscar("Jardim",p);
                if(jardim!=null)
                    for(int i=start;i<pos.Count;i++)pieces.Mark(i,florais[jardim.pivo]);
            }
    }

    void Point(Vector3 p,Vector3 normal,Color tint,float motion,Vector2 tex)
    {
        pos.Add(Local(p)); norm.Add(Local(normal.normalized));
        tint.a = motion;
        colors.Add(tint); uv.Add(tex);
    }

    void Palm(char style,Vector3 foot,float height,Vector3 lean,float spread)
    {
        bool lush = style=='B', coast = style=='C';
        float yaw = Range(0,2*PI);
        float girth = Range(.267f,.32f) * (lush ? 1.14f : 1);
        Color wood = new Color(.487f,.306f,.257f) * Range(.94f,1.095f);
        Vector3 crown = foot + Up*height + lean;
        // Estipe contínuo, com anéis discretos de cor. A curva cresce acima
        // das calçadas para manter a passagem livre na base.
        const int sides = 10;
        var bend = Ray(yaw) * (coast ? .47f : .21f);
        Vector3 Axis(float t)
        {
            // As inclinações fortes para sul partem mais cedo e passam
            // à frente do balcão baixo da Casa Mariposa.
            float slope=lean.z < -3 ? 1-Pow(Max(0,1-t),2.59f) :
                        coast ? t*(1.32f-.32f*t) : t*t*(2-t);
            return foot + Up*(t*height) + lean*slope + bend*Sin(t*PI);
        }
        int prev = -1;
        void Ring(float t,float radius,float shade)
        {
            Vector3 centre=Axis(t);
            var tangent=(Axis(t+.002f)-Axis(t-.002f)).normalized;
            var u=Vector3.ProjectOnPlane(Vector3.right,tangent).normalized;
            var v=Vector3.Cross(tangent,u);
            int first=pos.Count;
            for(int j=0;j<sides;j++)
            {
                float a=yaw+2*PI*j/sides;
                var n=u*Cos(a)+v*Sin(a);
                float grain=.035f*Sin(a*2+6*t);
                Point(centre + n*(radius*girth) + tangent*(.027f*Sin(a*2+14*t)), n,
                      wood*(shade+grain),0,Vector2.zero);
                if(prev<0)continue;
                int k=(j+1)%sides;
                trunks.Add(prev+j);trunks.Add(prev+k);trunks.Add(first+j);
                trunks.Add(first+j);trunks.Add(prev+k);trunks.Add(first+k);
            }
            prev=first;
        }
        Ring(-.036f,1.72f,.68f);
        Ring(.038f,1.39f,.85f);
        Ring(.119f,1.12f,.98f);
        for(int i=0;i<6;i++)
        {
            float t=.181f + .138f*i + Range(-.021f,.021f);
            float r=1.13f-t*.44f;
            Ring(t-.006f,r,.981f);
            Ring(t,r+.019f,.818f);
            Ring(t+.006f,r,1.067f);
        }
        Ring(.95f,.786f,.775f);
        Ring(.982f,1.238f,.681f);
        Ring(1.002f,1.122f,.755f);
        Ring(1.016f,.024f,.83f);
        // Bainhas curvas entre o estipe e a base das folhas. A nervura
        // iluminada alterna de lado como nas folhas jovens do centro.
        for(int i=0;i<10;i++)
        {
            float a=yaw+i*PI*.2f;
            var d=Ray(a);
            var lateral=Ray(a+PI*.5f);
            var width=girth*.39f*lateral;
            var basePoint=crown+d*girth*.83f-Up*(height*.041f);
            var p=crown+d*girth*1.21f-Up*.074f;
            var tip=crown+d*girth*Range(1.3f,1.92f)+Up*Range(.15f,.49f);
            Color sheath=Color.Lerp(wood,new Color(.384f,.412f,.12f),Range(.12f,.86f));
            int start=pos.Count;
            Point(basePoint,d,wood*.78f,0,Vector2.zero);
            Point(p-width,d-lateral*.5f,sheath*.76f,0,Vector2.zero);
            Point(p+width,d+lateral*.5f,sheath*.92f,0,Vector2.zero);
            Point(p+d*(girth*.31f),d,sheath*1.21f,0,Vector2.zero);
            Point(tip,d+Up*.49f,sheath,0,Vector2.zero);
            void Tri(int x,int y,int z)
            {
                trunks.Add(start+x);trunks.Add(start+y);trunks.Add(start+z);
            }
            Tri(0,1,3);Tri(0,3,2);Tri(1,4,3);Tri(3,4,2);
        }

        // Coroa em três alturas, com espirais desencontradas. O vento do
        // vale inclina as folhas junto ao rio também na pose de repouso.
        int bottom = lush ? 9 : 5, middle = lush ? 10 : coast ? 7 : 6, top = lush ? 7 : 4;
        float hue=Range(.9f,1.085f);
        for(int level=0;level<3;level++)
        {
            int count=level==0?bottom:level==1?middle:top;
            for(int j=0;j<count;j++)
            {
                float angle=yaw+level*2.4f+j*(2*PI/count)+Range(-.18f,.18f);
                var dir=Ray(angle);
                float length=level==0 ? Range(.755f,.928f) : level==1 ? Range(.85f,1.015f) : Range(.37f,.683f);
                float rise=level==0 ? Range(-.56f,-.316f) : level==1 ? Range(-.17f,.123f) : Range(.34f,.673f);
                float arch=level==0 ? Range(.213f,.282f) : level==1 ? Range(.221f,.32f) : Range(.125f,.20f);
                if(lush)
                {
                    if(level==0)rise-=.105f;
                    if(level==1){rise-=.113f;arch+=.072f;}
                    if(level==2){rise-=.104f;length+=.084f;}
                }
                if(!lush && !coast)rise+=.061f;
                var sweep = coast ? Wind*Range(.268f,.435f) : Wind*Range(.013f,.076f);
                Color baseTint=level==0 ? new Color(.096f,.359f,.221f)
                             : level==1 ? new Color(.226f,.518f,.186f) : new Color(.423f,.616f,.18f);
                if(lush)baseTint*=new Color(.81f,.938f,1.053f);
                float width=level==2 ? .149f : lush ? .245f : .197f;
                Frond(crown+Up*((level-1)*.173f),dir,spread,length,rise,arch,width,sweep,
                      baseTint*hue*Range(.89f,1.13f),level);
            }
        }
    }

    // Duas asas partilham a nervura central. A dobra lateral e a torção
    // dão volume em contraluz, mesmo vista de baixo ou da câmera de construção.
    void Frond(Vector3 start, Vector3 dir,float size,float length,float rise,float arch,
               float width,Vector3 sweep,Color tint,int level)
    {
        const int steps = 9;
        int tile = rng.Next(8);
        var axis=dir*length+sweep;
        // Gira a folha toda a favor da brisa. A ponta nunca dobra para trás.
        var across = Vector3.Cross(axis.normalized,Up);
        float curl = Range(-.118f,.118f), twist = Range(-.37f,.37f);
        float motion = Range(.737f,.952f);
        Vector3 Spine(float t) => start + size * (
              axis*(t+.084f*Sin(PI*t)) + Up*(rise*t + 4*arch*t*(1-t))
            + across*curl*Sin(PI*t));
        for (int j=0;j<=steps;j++)
        {
            float t=j/(float)steps;
            var p=Spine(t);
            var tangent=(Spine(t+.002f)-Spine(t-.002f)).normalized;
            var side=Vector3.ProjectOnPlane(across,tangent).normalized;
            var n=Vector3.Cross(side,tangent).normalized;
            float roll=twist*t;
            var edge=side*Cos(roll)+n*Sin(roll);
            var face=n*Cos(roll)-side*Sin(roll);
            float w=size*width*(.028f+.972f*Pow(Max(0,Sin(t*PI)),.845f));
            float v=.746f+.451f*t;
            int first=pos.Count;
            for(int k=-1;k<=1;k++)
            {
                var tip= k==0 ? Vector3.zero : w*(edge*k-face*.568f + tangent*.114f);
                var normal=face+edge*(k*.52f)+Up*(level==0 ? -.16f : .268f);
                var tex=new Vector2((tile%4 + .007f+.986f*t)*.25f,(tile/4+.5f+k*.493f)*.5f);
                var color = tint*(v+(k==0 ? .056f : 0));
                color += new Color(.123f,.054f,.003f) * (t*t*(level==0 ? .53f : 1));
                Point(p+tip,normal,color,motion*t*t,tex);
            }
            if(j==0)continue;
            for(int i=first;i<first+2;i++)
            {
                leaves.Add(i-3);leaves.Add(i-2);leaves.Add(i);
                leaves.Add(i);leaves.Add(i-2);leaves.Add(i+1);
            }
        }
    }

    [MenuItem(Menu,true)]
    static bool Available() => !EditorApplication.isPlayingOrWillChangePlaymode &&
        SceneManager.GetActiveScene().path=="Assets/Cenas/CenaMapaNOVO.unity";

    [MenuItem(Menu)]
    static void Apply()
    {
        if(!Available())return;
        var root=GameObject.Find("Solana").transform;
        bool editable=PecasSolana.Editable(root);
        var targets = (editable?new[]{Street,Quay}:new[]{Street,Promenade,Quay}).Select(n =>
            root.Find("Distrito/"+n)?.GetComponent<MeshFilter>()).ToArray();
        var meshes=AssetDatabase.LoadAllAssetsAtPath(Planting).OfType<Mesh>().ToDictionary(m=>m.name);
        var atlas=AssetDatabase.LoadAssetAtPath<Texture2D>(Planting);
        var blossoms=AssetDatabase.LoadAllAssetsAtPath(Planting).OfType<Texture2D>()
            .SingleOrDefault(t=>t.name=="Canteiros");
        var ground=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"Sombras.png");
        var wood=AssetDatabase.LoadAssetAtPath<Material>(Folder+"Troncos.mat");
        var garden=AssetDatabase.LoadAssetAtPath<Material>(Folder+"Cores.mat");
        var shader=AssetDatabase.LoadAssetAtPath<Shader>(Folder+"Copas.shader");
        if(!atlas || !blossoms || !ground || !wood || !garden || !shader || ShaderUtil.ShaderHasError(shader) ||
           targets.Any(t=>!t || !meshes.ContainsKey(t.name) || !t.GetComponent<MeshRenderer>()))
            throw new InvalidDataException("Verifique a importação dos coqueiros e os materiais de Solana.");
        string path=Folder+"Coqueiros.mat";
        var foliage=AssetDatabase.LoadAssetAtPath<Material>(path);
        if(!foliage)
        {
            foliage=new Material(shader);
            foliage.SetFloat("_Vento",.88f);
            foliage.SetFloat("_Sol",.87f);
            AssetDatabase.CreateAsset(foliage,path);
        }
        foliage.SetTexture("_Ramos",atlas);
        EditorUtility.SetDirty(foliage);
        AssetDatabase.SaveAssetIfDirty(foliage);
        string flowerPath=Folder+"Canteiros.mat";
        var flowers=AssetDatabase.LoadAssetAtPath<Material>(flowerPath);
        if(!flowers)
        {
            flowers=new Material(shader);
            flowers.SetFloat("_Vento",.76f);
            AssetDatabase.CreateAsset(flowers,flowerPath);
        }
        flowers.SetFloat("_Jardim",1);
        flowers.EnableKeyword("_CANTEIROS");
        flowers.SetTexture("_Ramos",blossoms);
        flowers.SetTexture("_GroundMask",ground);
        EditorUtility.SetDirty(flowers);
        AssetDatabase.SaveAssetIfDirty(flowers);
        foreach (var f in targets)
        {
            var renderer=f.GetComponent<MeshRenderer>();
            Undo.RecordObjects(new UnityEngine.Object[]{f,renderer},"Aplicar coqueiros");
            var slots=f.name==Street ? new[]{wood,foliage,garden,flowers} :
                      f.name==Quay ? new[]{garden,flowers} : new[]{wood,foliage};
            var mesh=editable?meshes.Values.Single(m=>m.name.StartsWith(PecasSolana.BaseName(f.name)+" · ",StringComparison.Ordinal)):meshes[f.name];
            f.sharedMesh=mesh;
            renderer.sharedMaterials=editable?PecasSolana.Materials(mesh,slots):slots;
            PrefabUtility.RecordPrefabInstancePropertyModifications(f);
            PrefabUtility.RecordPrefabInstancePropertyModifications(renderer);
        }
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
        Debug.Log("Solana | Coqueiros e canteiros atualizados.");
    }
}