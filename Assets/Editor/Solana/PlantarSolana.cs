using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using Unity.Collections;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using Kind = SolanaVegetacao.Species;

// O arquivo de plantio contém a posição de cada touceira. Regenerar somente após
// editar o terreno, os canteiros ou a composição. O vento é inteiramente visual.
internal sealed partial class PlantarSolana
{
    const string ScenePath="Assets/Cenas/CenaMapaNOVO.unity";
    const string Folder="Assets/Mapas/Solana/";
    const string Layout=Folder+"MargensEBosque.solanaverde";
    const string MaterialPath=Folder+"Vegetacao.mat";
    const string Menu="Tools/ExoBeast/Solana/Replantar vegetação";
    readonly Terrain terrain=GameObject.Find("Mapa/Terrain").GetComponent<Terrain>();
    readonly Transform city=GameObject.Find("Solana").transform;
    readonly SortedDictionary<string,List<Seed>> sectors=new SortedDictionary<string,List<Seed>>(StringComparer.Ordinal);
    System.Random rng=new System.Random(90129);
    readonly HashSet<Vector2Int> occupied=new HashSet<Vector2Int>();
    readonly int[] totals=new int[6];

    struct Seed
    {
        public Vector3 p;
        public sbyte dx,dz;
        public Kind type;
        public byte h,w;
        public ushort variation;
    }

    float Range(float a,float b) => Lerp(a,b,(float)rng.NextDouble());
    float Y(float x,float z) => terrain.SampleHeight(new Vector3(x,0,z))+terrain.transform.position.y;
    static float Noise(float x,float z,float scale) => PerlinNoise(x*scale+73.1f,z*scale+125.2f);

    static float Road(float x,float z)
    {
        // Zona de geração original. Preserva a ordem de sorteio de todo o bosque.
        // A seleção final dos pontos usa os arcos da River Drive em PasseioLivre.
        float d=Min(Abs(z-33)+Max(0,x+50),Abs(z-9.4f)+Max(0,-49-x));
        d=Min(d,Abs(x+49.7f)+Max(0,Abs(z-21)-12));
        d=Min(d,Abs(x+59)+Max(0,z+50));
        d=Min(d,Abs(z+48)+Max(0,Abs(x+39.5f)-19));
        return Min(d,Abs(x+21)+Max(0,Abs(z+8)-40));
    }

    // Mantém as raízes fora do piso real, inclusive no trecho que passa sobre a encosta.
    // Mesmas tangentes e raio de Alameda.hlsl. Não muda a semente dos setores vizinhos.
    internal static bool PasseioLivre(Vector3 p,Kind kind,float width)
    {
        float x=p.x,z=p.z;
        if(x>1 || z>43 || p.y<18.35f)return true;
        float margin=kind==Kind.Arbusto ? Min(1.42f,width*.53f) : .25f;
        if(x>-16.83f-margin && z>-1.43f-margin && z<19.85f+margin)return false;
        if(p.y<19.1f)return true;
        if(x> -26.4f-margin && x< -14.8f+margin && z>9 && z<19.63f+margin)return false;
        if(x> -35.64f-margin && x< -26.7f+margin && z>2.43f-margin && z<6f)return false;
        if(Abs(x+37.67f)<3.46f+margin && Abs(z-15.76f)<3+margin)return false;
        if(Abs(x+27.64f)<3f+margin && Abs(z+38.97f)<3.62f+margin)return false;
        float Arc(float a,float b)
        {
            if(a>0||b>0)return Abs(Sqrt(Max(0,a)*Max(0,a)+Max(0,b)*Max(0,b))-4.88f);
            float k=Clamp01(1-Abs(a-b)*.4f);
            return 4.88f-Max(a,b)-.625f*k*k;
        }
        float na=Arc(x+54.47f,z-28.22f),nb=Arc(-44.71f-x,14.10f-z);
        float sc=Arc(x+25.13f,-43.46f-z),sd=Arc(-53.34f-x,z+53.22f);
        float north=z<14.1f ? nb : (z>28.22f ? na : Min(na,nb));
        float south=x< -53.34f ? sd : (x> -25.13f ? sc : Min(sc,sd));
        return Min(north,Max(south,z-5.89f))>=6.48f+margin;
    }

    // Amostra os pontos baixos dos modelos sem ativar Read/Write nos FBX.
    void Obstacles()
    {
        foreach(var f in city.GetComponentsInChildren<MeshFilter>())
        {
            string name=f.name;
            bool guide=name.StartsWith("Guia ");
            string piece=f.sharedMesh?f.sharedMesh.name:"";
            bool tree=piece.StartsWith("Peça · Árvore do parque ") || name.StartsWith("16 Parque") || name.StartsWith("09 Palmeras") ||
                (f.sharedMesh && f.sharedMesh.name.StartsWith("Peça · Coqueiro · ",StringComparison.Ordinal));
            if(!guide&&!tree&&!piece.StartsWith("Peça · Resíduo · ")&&!piece.StartsWith("Peça · Lixo ")&&
               !piece.StartsWith("Peça · Pedras ")&&!name.StartsWith("Pedras ")&&!name.StartsWith("Lixo ")&&
               !name.StartsWith("45 Residuos")&&!name.StartsWith("44 Arroyo")) continue;
            using var data=MeshUtility.AcquireReadOnlyMeshData(f.sharedMesh);
            using var vertices=new NativeArray<Vector3>(data[0].vertexCount,Allocator.Temp);
            data[0].GetVertices(vertices);
            var matrix=f.transform.localToWorldMatrix;
            foreach(Vector3 v in vertices)
            {
                Vector3 p=matrix.MultiplyPoint3x4(v);
                if (p.x>40 || p.y>Y(p.x,p.z)+(guide?1.8f:1.1f)) continue;
                int r=guide?4:tree?1:name.StartsWith("44 Arroyo")?2:0;
                var key=Cell(p.x,p.z);
                for(int i=-r;i<=r;i++)
                for(int j=-r;j<=r;j++)
                    occupied.Add(key+new Vector2Int(i,j));
            }
        }
    }

    static Vector2Int Cell(float x,float z) => new Vector2Int(RoundToInt(x*5),RoundToInt(z*5));
    bool Blocked(float x,float z,float radius)
    {
        var c=Cell(x,z);
        if(occupied.Contains(c))return true;
        if(radius<.22f)return false;
        int n=CeilToInt(radius*5);
        for(int i=-n;i<=n;i++)
        for(int j=-n;j<=n;j++)
            if(occupied.Contains(c+new Vector2Int(i,j)))return true;
        return false;
    }

    void Add(string sector,Kind type,Vector3 p, float h,float w, float dx=0,float dz=0)
    {
        // Sorteia mesmo nos pontos excluídos para preservar os demais quarteirões.
        ushort variation=(ushort)rng.Next(65536);
        if(!InArea(p))return;
        if ((sector.StartsWith("Bosque/",StringComparison.Ordinal) || sector.StartsWith("Margens/",StringComparison.Ordinal)) &&
            !PasseioLivre(p,type,w)) return;
        if (sector.StartsWith("Cidade/Gramado ",StringComparison.Ordinal) && !QuayGrass(ref p,terrain)) return;
        if(!sectors.TryGetValue(sector,out var group))sectors.Add(sector,group=new List<Seed>());
        group.Add(new Seed{p=p,type=type,h=(byte)Clamp(RoundToInt(h*100),1,255),
            w=(byte)Clamp(RoundToInt(w*100),1,255),dx=(sbyte)Clamp(RoundToInt(dx*100),-125,125),
            dz=(sbyte)Clamp(RoundToInt(dz*100),-125,125),variation=variation});
        totals[(int)type]++;
    }

    void Valley()
    {
        Obstacles();
        var pads=GameObject.Find("Mapa").GetComponentsInChildren<Transform>()
            .Where(t=>t.name.StartsWith("LocalTorre")).Select(t=>t.position).ToArray();
        if(pads.Length!=8)throw new InvalidOperationException("Verifique as plataformas da cena.");
        var shrubs=new List<Vector2>();
        for(int iz=-4;iz<=3;iz++)
        for(int ix=-5;ix<=0;ix++)
        {
            // Aumenta o espaçamento na periferia sem criar um GameObject por tufo.
            const float size=36;
            float pitch=(ix<-3||iz<-3||iz>2) ? .94f : .475f;
            shrubs.Clear();
            string tile=ix+" "+iz;
            for(float a=0; a<size-.04f; a+=pitch)
            for(float b=0; b<size-.04f; b+=pitch)
            {
                float x=size*ix+a+Range(.04f,pitch-.04f),z=size*iz+b+Range(.04f,pitch-.04f);
                if(z>130||x< -170||x>34)continue;
                float y=Y(x,z);
                bool coast=y<19.72f && x> -42;
                bool east=x>16 && coast;
                bool aqua=east&&z< -15.7f && z> -33;
                if(y<10.85f || y>39 || (east && y>12.45f))continue;
                if(!coast && x> -10 && z> -42 && z<47)continue;
                if(x>10 && y>=19.72f)continue;
                if(x> -4 && Abs(z-9.4f)<10)continue;
                if(east && z> -16 && z<19)continue;
                if(aqua)continue; // cobertura entre resíduos em escala menor
                if(x> -112 && x< -54 && z> -61 && z< -35 && Abs(x+59)<8.25f)continue;
                float road=Road(x,z);
                if(road<6.99f && z<40.3f && y>18.6f)continue;
                if(Abs(x+49.7f)<10 && Abs(z-30)<10 && road<9)continue;
                if(Abs(z+48)<9 && x> -69 && x< -11 && road<9)continue;
                if((Abs(x+21)<8 && z>24&&z<39)||(x> -23&&x<10&&Abs(z-(32+.36f*(x+21)))<3.2f))continue;
                bool pad=false;
                foreach(var v in pads) if(Abs(x-v.x)<3.4f && Abs(z-v.z)<3.4f) {pad=true;break;}
                if(pad||Blocked(x,z,0))continue;
                float dx=(Y(x+.27f,z)-Y(x-.27f,z))/.54f;
                float dz=(Y(x,z+.27f)-Y(x,z-.27f))/.54f;
                float incline=Sqrt(dx*dx+dz*dz);
                if(incline>(coast ? 1.65f : 1.05f))continue;
                Vector3 pos=new Vector3(x,y,z);
                string section=coast?"Margens/":"Bosque/";
                string name=section+tile;
                float broad=Noise(x,z,.116f);
                float mass=Noise(x,z,.34f)*.46f+broad*.54f;
                bool low=(road<8.15f && y>18.7f) || y<11.32f;
                float height=low?Range(.23f,.35f):Lerp(.34f,.73f,SmoothStep(0,1,InverseLerp(.32f,.75f,mass)))*Range(.8f,1.16f);
                float width=pitch*Range(1.63f,2.26f);
                if(east||y<11.5f)width*=.81f;
                Add(name,low?Kind.Relva:Kind.Capim,pos,height,width,dx,dz);
                if(y<12.2f && mass>.45f && Range(0,1)<.44f)
                    Add(name,Kind.Junco,pos,Range(.36f,.95f),Range(.35f,.71f),dx,dz);
                float dice=Range(0,1);
                if(!low && (mass>.553f || coast&&mass>.485f) && dice<.41f &&
                    !Blocked(x,z,.39f) && !shrubs.Exists(k=>(k-new Vector2(x,z)).sqrMagnitude<.66f))
                {
                    float h=Range(.77f,1.58f)*(east ? .55f : 1);
                    Add(name,Kind.Arbusto,pos,h,h*Range(1.27f,1.84f),dx,dz);
                    shrubs.Add(new Vector2(x,z));
                }
                else if(dice<.075f && !low)Add(name,Kind.Samambaia,pos,Range(.48f,.81f),Range(.66f,1.18f),dx,dz);
                else if(dice>.89f && Noise(x+38,z,.32f)>.58f)
                    Add(name,Kind.Flores,pos,height+.13f,.49f,dx,dz);
            }
        }
    }

    // A faixa de terra entre a rampa e o rio recebe plantas menores e mais próximas.
    void Aqua()
    {
        const string sector="Margens/Aqua";
        for(float a=16;a<34;a+=.215f)
        for(float b=-33;b< -15.84f;b+=.215f)
        {
            float x=a+Range(-.09f,.09f),z=b+Range(-.09f,.09f);
            float y=Y(x,z);
            float patch=Noise(x,z,.42f);
            if(y<10.82f || y>13.35f+patch*2.3f || Blocked(x,z,0))continue;
            var p=new Vector3(x,y,z);
            float dx=(Y(x+.17f,z)-Y(x-.17f,z))/.34f;
            float dz=(Y(x,z+.17f)-Y(x,z-.17f))/.34f;
            if(dx*dx+dz*dz>2.55f)continue;
            float h=Range(.19f,.45f)*(.52f+patch);
            Add(sector,Kind.Capim,p,h,Range(.4f,.61f),dx,dz);
            float t=Range(0,1);
            if(t<.094f && y>11.22f)
                Add(sector,Kind.Arbusto,p,Range(.29f,.71f),Range(.55f,.92f),dx,dz);
            else if(t>.835f)
                Add(sector,Kind.Samambaia,p,h+.17f,.58f,dx,dz);
            else if(t<.24f)Add(sector,Kind.Junco,p,Range(.4f,.84f),.55f,dx,dz);
        }
    }

    // O passeio dos bancos é uma laje do grupo 38 sobre o terreno.
    // A máscara de gramado atravessa a laje e continua na encosta.
    internal static bool QuayGrass(ref Vector3 p,Terrain ground)
    {
        if (SolanaPalmas.OnQuay(p)) return false;
        if (p.x<41.16f && p.z>=28.51f && p.z<=79.31f)
            p.y=ground.SampleHeight(p)+ground.transform.position.y-.015f;
        return true;
    }

    void Gardens(bool includeRaisedBeds=true)
    {
        // Forração curta no nível da terra das floreiras, no mesmo setor
        // dos gramados que elas substituem. Não muda o sorteio das outras áreas.
        rng=new System.Random(830719);
        foreach(var bed in SidewalkBeds)
        {
            var r=bed.frame;
            int nx=Max(2,RoundToInt((r.width-.76f)/.39f)+1);
            int nz=Max(2,RoundToInt((r.height-.76f)/.39f)+1);
            for(int i=0;i<nx;i++)
            for(int j=0;j<nz;j++)
            {
                float x=Lerp(r.xMin+.38f,r.xMax-.38f,i/(nx-1f))+Range(-.03f,.03f);
                float z=Lerp(r.yMin+.38f,r.yMax-.38f,j/(nz-1f))+Range(-.03f,.03f);
                if(bed.NearTrunk(x,z))continue;
                Add("Cidade/Gramado "+FloorToInt(x/48)+" "+FloorToInt(z/48),
                    Kind.Relva,new Vector3(x,20.18f,z),Range(.16f,.23f),.37f);
            }
        }
        rng=new System.Random(834071);
        // Quadras guarda as manchas de gramado no canal vermelho.
        var map=new Texture2D(2,2,TextureFormat.RGB24,false,true);
        try
        {
            if(!map.LoadImage(File.ReadAllBytes(Folder+"Quadras.png")))throw new InvalidDataException("Quadras.png");
            var pixels=map.GetPixels32();
            bool Green(float x,float z)
            {
                int a=FloorToInt((x+40)*map.width/208f),b=FloorToInt((z+112)*map.height/208f);
                return a>=0 && b>=0 && a<map.width && b<map.height && pixels[b*map.width+a].r>190;
            }
            for(float j=-111;j<93;j+=.43f)
            for(float i=39;i<164;i+=.43f)
            {
                float x=i+Range(-.14f,.14f),z=j+Range(-.14f,.14f);
                if(!Green(x,z)||!Green(x-.32f,z)||!Green(x+.32f,z)||!Green(x,z-.32f)||!Green(x,z+.32f))continue;
                var pos=new Vector3(x,20.025f,z);
                if(Physics.CheckSphere(pos+Vector3.up*.37f,.27f,~0,QueryTriggerInteraction.Ignore))continue;
                string tile="Cidade/Gramado "+FloorToInt(x/48)+" "+FloorToInt(z/48);
                Add(tile,Kind.Relva,pos,Range(.15f,.25f),.64f);
                float spray=Noise(x+.22f*z,z,.34f);
                if(spray>.51f && Range(0,1)<.34f)
                    Add(tile,Kind.Flores,pos,Range(.27f,.43f),.52f);
                if(spray>.57f && Range(0,1)<.16f && Green(x-.82f,z) && Green(x+.82f,z)
                    && Green(x,z-.82f) && Green(x,z+.82f))
                    Add(tile,Kind.Arbusto,pos,Range(.45f,.8f),1.05f);
            }
        }
        finally{UnityEngine.Object.DestroyImmediate(map);}

        if(!includeRaisedBeds)return;
        int gardens=0;
        // Trabalhe no molde, antes de qualquer rotação, escala ou duplicação da instância.
        foreach(var bed in JardinsSolana.Ler().areas)
        {
            if(bed.tipo!="Floreira")continue;
            var r=bed.limites;
            for(float a=r.xMin+.36f;a<r.xMax-.33f;a+=.25f)
            for(float b=r.yMin+.36f;b<r.yMax-.33f;b+=.25f)
            {
                var p=new Vector3(a+Range(-.035f,.035f),bed.pivo.y+.625f,b+Range(-.035f,.035f));
                if((new Vector2(p.x,p.z)-r.center).sqrMagnitude<.2f)continue;
                Add("Cidade/Canteiros "+FloorToInt(p.z/40),Kind.Relva,p,Range(.16f,.25f),.37f);
            }
            gardens++;
        }
        Debug.Log("Canteiros de Solana: "+gardens);
    }

    // Bolsões na encosta junto ao primeiro arco e na curva externa do muro.
    // Um sorteio independente evita alterar o bosque ao editar a distribuição.
    internal static void Cabeceiras(Terrain t,Action<string,Kind,Vector3,float,float,float,float> plant)
    {
        var random=new System.Random(8721);
        float Rand(float a,float b)=>Lerp(a,b,(float)random.NextDouble());
        float Ground(float x,float z)=>t.SampleHeight(new Vector3(x,0,z))+t.transform.position.y;
        var bushes=new List<Vector2>();
        void Pocket(float cx,float cz,float rx,float rz,float slope)
        {
            for(float u=-1;u<1;u+=.54f/rx)
            for(float v=-1;v<1;v+=.54f/rz)
            {
                float x=cx+rx*u+slope*v+Rand(-.16f,.16f),z=cz+rz*v+Rand(-.16f,.16f);
                if(u*u+v*v>Rand(.72f,1.1f) || x>35.92f || x<0 && (x< -9.55f || z> -2.73f))continue;
                string sector=x<0?"Bosque/-1 -1":(z<36?"Margens/0 0":"Margens/0 1");
                float h=Ground(x,z);
                float dx=(Ground(x+.2f,z)-Ground(x-.2f,z))/.4f;
                float dz=(Ground(x,z+.2f)-Ground(x,z-.2f))/.4f;
                Vector3 pos=new Vector3(x,h,z);
                float roll=Rand(0,1);
                float size=Rand(.25f,.51f);
                plant(sector,Kind.Capim,pos,size,.97f,dx,dz);
                Vector2 center=new Vector2(x,z);
                if(roll<.25f && !bushes.Exists(b=>(b-center).sqrMagnitude<1.56f))
                {
                    plant(sector,Kind.Arbusto,pos,Rand(.67f,1.05f),1.47f,dx,dz);
                    bushes.Add(center);
                }
                else if(roll>.8f)plant(sector,Kind.Flores,pos,size+.16f,.54f,dx,dz);
            }
        }
        Pocket(-8.02f,-6.14f,1.58f,3.82f,0);
        Pocket(-7.78f,-13.22f,1.41f,3.11f,.32f);
        Pocket(30.31f,23.32f,2.04f,2.34f,.92f);
        Pocket(33.2f,28.84f,1.93f,4.14f,1.34f);
        Pocket(34.67f,36.96f,1.46f,3.58f,-.62f);
    }

    // A trilha compartilha o raio e as tangentes de CaminhoDeTerra, em Alameda.hlsl.
    internal static void Trilha(Terrain t,Action<string,Kind,Vector3,float,float,float,float> plant)
    {
        var random=new System.Random(6719);
        float Rand(float a,float b)=>Lerp(a,b,(float)random.NextDouble());
        float Ground(float x,float z)=>t.SampleHeight(new Vector3(x,0,z))+t.transform.position.y;
        var bushes=new List<Vector2>();
        for(float u=-29.1f;u< -13.2f;u+=.49f)
        for(float v=19.79f;v<38.71f;v+=.49f)
        {
            float x=u+Rand(-.17f,.17f),z=v+Rand(-.17f,.17f);
            if(z<23 && (x< -27.8f || x> -15.4f) || z<33 && x> -13.9f)continue;
            var offset=new Vector2(x+18.50f,z-32.07f);
            var axis=new Vector2(.9398f,.3417f);
            float d=z<28.4f?Abs(x+21.07f):Vector2.Dot(offset,axis)<0?
                Abs(new Vector2(x+17.17f,z-28.4f).magnitude-3.9f):Abs(offset.y*axis.x-offset.x*axis.y);
            if(d<Rand(2.18f,2.57f))continue;
            var p=new Vector3(x,Ground(x,z),z);
            float dx=(Ground(x+.2f,z)-Ground(x-.2f,z))/.4f;
            float dz=(Ground(x,z+.2f)-Ground(x,z-.2f))/.4f;
            if(p.y<11.58f || Max(Abs(dx),Abs(dz))>1.2f || !PasseioLivre(p,Kind.Capim,.78f))continue;
            string key=z<36?"Bosque/-1 0":"Bosque/-1 1";
            float roll=Rand(0,1),fade=SmoothStep(.4f,1f,InverseLerp(2.2f,4.3f,d));
            plant(key,Kind.Capim,p,Rand(.29f,.53f)*fade,Rand(.73f,1.04f)*fade,dx,dz);
            if(d<3 || z<20.75f)continue;
            var center=new Vector2(x,z);
            if(roll<.075f && d>3.5f && z>22 && !bushes.Exists(b=>(b-center).sqrMagnitude<3.4f))
            {
                plant(key,Kind.Arbusto,p,Rand(.6f,1.11f),1.55f,dx,dz);
                bushes.Add(center);
            }
            else if(roll>.77f)plant(key,roll>.96f?Kind.Flores:Kind.Samambaia,p,Rand(.31f,.57f),.71f,dx,dz);
        }
    }

    void Publish(string prefix=null)
    {
        var shader=AssetDatabase.LoadAssetAtPath<Shader>(Folder+"Vegetacao.shader");
        if(!shader||ShaderUtil.ShaderHasError(shader))throw new InvalidOperationException("Revise o shader da vegetação.");
        using(var w=new BinaryWriter(File.Create(Layout)))
        {
            w.Write(SolanaVegetacao.Version);
            foreach(var entry in sectors)
            {
                w.Write(entry.Key);w.Write(entry.Value.Count);
                foreach(var s in entry.Value)
                {
                    w.Write(s.p.x);w.Write(s.p.y);w.Write(s.p.z);
                    w.Write(s.dx);w.Write(s.dz);w.Write((byte)s.type);
                    w.Write(s.h);w.Write(s.w);w.Write(s.variation);
                }
            }
        }
        AssetDatabase.ImportAsset(Layout, ImportAssetOptions.ForceSynchronousImport);
        var todas=AssetDatabase.LoadAllAssetsAtPath(Layout).OfType<Mesh>().ToArray();
        // Cada canteiro já referencia sua malha local. Publicar aqui só os setores externos.
        var meshes=todas.Where(m=>!m.name.StartsWith(JardinsSolana.Local,StringComparison.Ordinal)).OrderBy(m=>m.name,StringComparer.Ordinal).ToArray();
        var leaves=AssetDatabase.LoadAssetAtPath<Texture2D>(Layout);
        if(!leaves || meshes.Length==0 || meshes.Any(m=>!sectors.ContainsKey(m.name)))throw new InvalidDataException(Layout);
        // Retocar um trecho não exige recriar vínculos já presentes na cena.
        if(replantArea!=null && meshes.All(m=>city.Find("Vegetação/"+m.name)?.GetComponent<MeshFilter>()?.sharedMesh==m))
            return;
        var mat=AssetDatabase.LoadAssetAtPath<Material>(MaterialPath);
        if(!mat)
        {
            mat=new Material(shader);
            AssetDatabase.CreateAsset(mat,MaterialPath);
        }
        mat.SetTexture("_Folhas",leaves);
        mat.SetTexture("_GroundMask",AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"Sombras.png"));
        EditorUtility.SetDirty(mat);
        AssetDatabase.SaveAssetIfDirty(mat);
        var root=city.Find("Vegetação");
        if(!root)root=Child(city,"Vegetação");
        foreach(var mesh in meshes)
        {
            if(prefix!=null && !mesh.name.StartsWith(prefix,StringComparison.Ordinal))continue;
            var pair=mesh.name.Split('/');
            var area=root.Find(pair[0]);
            if(!area)area=Child(root,pair[0]);
            var sector=area.Find(pair[1]);
            if(!sector)
            {
                sector=Child(area,pair[1]);
                sector.position=MeadowPivot(mesh.name);
            }
            var filter=sector.GetComponent<MeshFilter>();
            if(!filter)filter=sector.gameObject.AddComponent<MeshFilter>();
            filter.sharedMesh=mesh;
            var r=sector.GetComponent<MeshRenderer>();
            if(!r)r=sector.gameObject.AddComponent<MeshRenderer>();
            r.sharedMaterial=mat;
            r.shadowCastingMode=ShadowCastingMode.Off;
            r.lightProbeUsage=LightProbeUsage.Off;
            r.reflectionProbeUsage=ReflectionProbeUsage.Off;
            r.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
        }
        foreach(var f in root.GetComponentsInChildren<MeshFilter>(true))
        {
            if(f.sharedMesh || f.transform.parent.parent!=root)continue;
            string key=f.transform.parent.name+"/"+f.name;
            if((prefix==null || key.StartsWith(prefix,StringComparison.Ordinal)) && !sectors.ContainsKey(key))
                UnityEngine.Object.DestroyImmediate(f.gameObject);
        }
        EditorSceneManager.MarkSceneDirty(city.gameObject.scene);
        Debug.Log("Plantio de Solana | "+meshes.Length+" setores e "+(todas.Length-meshes.Length)+" forrações locais | "+string.Join(", ",totals)+
                  " | "+todas.Sum(m=>(long)m.GetIndexCount(0)/3)+" triângulos");
    }

    static Transform Child(Transform parent,string name)
    {
        var t=new GameObject(name).transform;
        t.SetParent(parent,true);
        return t;
    }

    [MenuItem(Menu,true)]
    static bool Available()=>!EditorApplication.isPlayingOrWillChangePlaymode &&
        SceneManager.GetActiveScene().path==ScenePath;

    [MenuItem(Menu)]
    internal static void Generate()
    {
        if(!Available())return;
        Physics.SyncTransforms();
        var garden=new PlantarSolana();
        garden.Valley();
        garden.Aqua();
        garden.Gardens();
        Cabeceiras(garden.terrain,garden.Add);
        Trilha(garden.terrain,garden.Add);
        garden.Ribeira();
        garden.Meadows();
        garden.Hillside();
        garden.Publish();
    }
}
