using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using Unity.Collections;
using UnityEngine;
using static UnityEngine.Mathf;
using Kind = SolanaVegetacao.Species;

internal sealed partial class PlantarSolana
{
    const string ShoreMenu="Tools/ExoBeast/Solana/Replantar orla";
    const string Shore="Ribeira/";

    [MenuItem(ShoreMenu,true)]
    static bool ShoreAvailable()=>Available() && File.Exists(Layout);

    // Recompõe só a orla. Os outros setores podem conter retoques manuais.
    [MenuItem(ShoreMenu)]
    static void UpdateShore()
    {
        if(!ShoreAvailable())return;
        Replant(Shore,garden=>{garden.Obstacles();garden.Ribeira();});
    }

    Predicate<Vector2> replantArea;
    bool InArea(Vector3 p)=>replantArea==null || replantArea(new Vector2(p.x,p.z));

    static void Replant(string prefix,Action<PlantarSolana> plant,Predicate<Vector2> area=null)
    {
        Physics.SyncTransforms();
        var garden=new PlantarSolana{replantArea=area};
        using(var reader=new BinaryReader(File.OpenRead(Layout)))
        {
            if(reader.ReadInt32()!=SolanaVegetacao.Version)throw new InvalidDataException(Layout);
            while(reader.BaseStream.Position<reader.BaseStream.Length)
            {
                string name=reader.ReadString();
                int count=reader.ReadInt32();
                bool keep=!name.StartsWith(prefix,StringComparison.Ordinal);
                bool retainSector=keep || area!=null;
                var seeds=new List<Seed>(retainSector?count:0);
                for(int i=0;i<count;i++)
                {
                    var seed=new Seed{
                        p=new Vector3(reader.ReadSingle(),reader.ReadSingle(),reader.ReadSingle()),
                        dx=reader.ReadSByte(),dz=reader.ReadSByte(),type=(Kind)reader.ReadByte(),
                        h=reader.ReadByte(),w=reader.ReadByte(),variation=reader.ReadUInt16()
                    };
                    if(!keep && garden.InArea(seed.p))continue;
                    seeds.Add(seed);
                    garden.totals[(int)seed.type]++;
                }
                if(retainSector)garden.sectors.Add(name,seeds);
            }
        }
        plant(garden);
        garden.Publish(prefix);
    }

    void Ribeira()
    {
        rng=new System.Random(691071);
        // A faixa urbana vai até as muretas do cais e termina antes da rampa.
        Reach("Clube",16,40.83f,21.65f,88,.63f,true);
        Reach("Aqua",16,36.62f,-88,-16.59f,.63f,true);
        // Adensar até as duas extremidades do Terrain, deixando os passeios
        // da cidade e a via do bosque fora da área de plantio.
        Reach("Sul",16,38.9f,-144,-88,.81f);
        Reach("Norte",16,38.9f,88,130,.81f);
        Reach("Várzea sul",-49,39,-199.72f,-144,1.19f);
        for(int i=0;i<3;i++)
        {
            float start=130+56*i;
            Reach("Várzea norte "+(i+1),-49,39,start,i==2?299.3f:start+56,1.19f);
        }
        var soil=new Extension();
        Reach("Remanso sul",-29,42,-289,-200.2f,1.38f,outer:soil);
        Reach("Remanso norte",-15,54,299.8f,391,1.38f,outer:soil);
        Verge(soil);
    }

    // A calçada acompanha o eixo R dos arredores, inclusive na volta final.
    // Usar só os segmentos da estrada da floresta e prolongar até o bosque.
    void Verge(Extension soil)
    {
        var roads=new List<(Vector2 a,Vector2 ab)>();
        foreach(string line in File.ReadLines(Folder+"Arredores.solanavale"))
        {
            if(!line.StartsWith("R ",StringComparison.Ordinal))continue;
            var parts=line.Split(new[]{' ','\t'},StringSplitOptions.RemoveEmptyEntries);
            float N(int i)=>float.Parse(parts[i],System.Globalization.CultureInfo.InvariantCulture);
            var a=new Vector2(N(1),N(2));
            var b=new Vector2(N(3),N(4));
            if(a.x>=0 || b.x>=0)continue;
            roads.Add((a,b-a));
        }
        if(roads.Count==0)return;
        Vector2 start=roads[0].a;
        roads.Add((start,new Vector2(0,-144-start.y)));

        rng=new System.Random(361827);
        const float pitch=1.12f;
        for(float u=-79;u<-21;u+=pitch)
        for(float v=-300;v<-144;v+=pitch)
        {
            float x=u+pitch*Range(.06f,.94f),z=v+pitch*Range(.06f,.94f);
            bool outer=z< -200.2f;
            // Respeitar o plantio anterior da várzea e das duas margens.
            if(z>=-144 || x>=(outer?-29:-49))continue;
            var position=new Vector2(x,z);
            float distance=20;
            foreach(var (a,ab) in roads)
            {
                var ap=position-a;
                float t=Clamp01(Vector2.Dot(ap,ab)/Max(.001f,ab.sqrMagnitude));
                distance=Min(distance,(ap-ab*t).magnitude);
            }
            if(distance<7 || distance>13+7*Noise(x,z,.075f))continue;
            float y,dx,dz;
            if(outer)
            {
                if(!soil.Sample(x,z,out y,out dx,out dz))continue;
            }
            else
            {
                y=Y(x,z);
                dx=(Y(x+.26f,z)-Y(x-.26f,z))/.52f;
                dz=(Y(x,z+.26f)-Y(x,z-.26f))/.52f;
            }
            if(y<10.85f || dx*dx+dz*dz>1.48f || Blocked(x,z,.2f))continue;
            string sector=outer?Shore+"Remanso sul":Shore+"Várzea sul";
            var p=new Vector3(x,y,z);
            float mass=Noise(x,z,.15f);
            bool shortGrass=distance<8.15f;
            Add(sector,shortGrass?Kind.Relva:Kind.Capim,p,
                shortGrass?Range(.26f,.41f):.32f+.61f*mass,Min((distance-6.22f)*1.5f,2.45f),dx,dz);
            if(shortGrass)continue;
            float roll=Range(0,1);
            if(mass>.51f && roll<.43f)
                Add(sector,Kind.Arbusto,p,Range(.91f,1.83f),Range(1.86f,2.55f),dx,dz);
            else if(roll>.78f)
                Add(sector,Kind.Samambaia,p,Range(.46f,.95f),Range(1.1f,1.7f),dx,dz);
        }
    }

    // O trecho cenográfico fica fora do Terrain. Indexar só suas faces úteis
    // por metro de margem evita criar colisores nas grandes faces do horizonte.
    sealed class Extension
    {
        readonly Dictionary<int,List<(Vector3 a,Vector3 b,Vector3 c)>> strips=new();

        public Extension(float east=54,float south=-300,float north=391)
        {
            var area=Rect.MinMaxRect(-79,south,east,north);
            Index(GameObject.Find("Mapa/ruas/Vias/Horizonte").GetComponent<MeshFilter>(),area);
            Index(GameObject.Find("Solana/Distrito/08 Serra").GetComponent<MeshFilter>(),area);
        }

        // O capeamento do túnel é uma malha sem colisor, com faces nos dois sentidos.
        public Extension(MeshFilter surface)
        {
            var b=surface.GetComponent<Renderer>().bounds;
            Index(surface,Rect.MinMaxRect(b.min.x,b.min.z,b.max.x,b.max.z),.01f);
        }

        // As marcações do passeio também são piso, inclusive sem MeshCollider.
        public Extension(IEnumerable<MeshFilter> paving)
        {
            var area=Rect.MinMaxRect(40,-353,406,398);
            foreach(var f in paving)Index(f,area,2.5f);
        }

        public float PavementDistance(float x,float z)
        {
            const float limit=2.5f;
            if(!strips.TryGetValue(FloorToInt(z),out var list))return limit;
            float best=limit*limit;
            var p=new Vector2(x,z);
            static float Cross(Vector2 a,Vector2 b)=>a.x*b.y-a.y*b.x;
            static float Side(Vector2 a,Vector2 b)
            {
                var d=b-a;
                return (a-d*Clamp01(Vector2.Dot(a,d)/Max(1e-10f,d.sqrMagnitude))).sqrMagnitude;
            }
            foreach(var (v,ab,ac) in list)
            {
                float bx=v.x+ab.x,cx=v.x+ac.x;
                if(x<Min(v.x,Min(bx,cx))-limit || x>Max(v.x,Max(bx,cx))+limit)continue;
                var a=new Vector2(v.x,v.z)-p;
                var b=new Vector2(bx,v.z+ab.z)-p;
                var c=new Vector2(cx,v.z+ac.z)-p;
                float u=Cross(a,b),w=Cross(b,c),t=Cross(c,a);
                if(Min(u,Min(w,t))>=0 || Max(u,Max(w,t))<=0)return 0;
                best=Min(best,Min(Side(a,b),Min(Side(b,c),Side(c,a))));
            }
            return Sqrt(best);
        }

        void Index(MeshFilter filter,Rect area,float margin=0)
        {
            var mesh=filter.sharedMesh;
            using var data=MeshUtility.AcquireReadOnlyMeshData(mesh);
            using var points=new NativeArray<Vector3>(mesh.vertexCount,Allocator.Temp);
            using var ids=new NativeArray<int>((int)mesh.GetIndexCount(0),Allocator.Temp);
            data[0].GetVertices(points);
            data[0].GetIndices(ids,0);
            var world=filter.transform.localToWorldMatrix;
            Vector3 Vertex(int i)=>world.MultiplyPoint3x4(points[ids[i]]);
            for(int i=0;i<ids.Length;i+=3)
            {
                Vector3 a=Vertex(i),b=Vertex(i+1),c=Vertex(i+2);
                var lo=Vector3.Min(a,Vector3.Min(b,c));
                var hi=Vector3.Max(a,Vector3.Max(b,c));
                if(lo.x>area.xMax || hi.x<area.xMin || hi.y<10.8f || lo.z>area.yMax || hi.z<area.yMin)continue;
                float up=Vector3.Cross(b-a,c-a).y;
                if(margin==0 ? up<=0 : Abs(up)<1e-6f)continue;
                for(int z=FloorToInt(lo.z-margin);z<=FloorToInt(hi.z+margin);z++)
                {
                    if(!strips.TryGetValue(z,out var list))strips.Add(z,list=new());
                    list.Add((a,b-a,c-a));
                }
            }
        }

        public bool Sample(float x,float z,out float y,out float dx,out float dz)
        {
            y=dx=dz=0;
            if(!strips.TryGetValue(FloorToInt(z),out var list))return false;
            foreach(var (a,b,c) in list)
            {
                Vector3 n=Vector3.Cross(b,c);
                float u=((z-a.z)*c.x-(x-a.x)*c.z)/n.y;
                float v=(b.z*(x-a.x)-b.x*(z-a.z))/n.y;
                if(u<0 || v<0 || u+v>1)continue;
                float height=a.y+u*b.y+v*c.y;
                if(height<=y)continue;
                y=height;
                dx=-n.x/n.y;
                dz=-n.z/n.y;
            }
            return y>0;
        }
    }

    void Reach(string name,float xMin,float xMax,float zMin,float zMax,float pitch,
        bool cityBank=false,Extension outer=null)
    {
        var shrubs=new HashSet<Vector2Int>();
        string sector=Shore+name;
        for(float u=xMin;u<xMax;u+=pitch)
        for(float v=zMin;v<zMax;v+=pitch)
        {
            float x=u+pitch*Range(.056f,.944f),z=v+pitch*Range(.056f,.944f);
            if(x>=xMax || z>=zMax)continue;
            float y,dx,dz;
            bool head=outer!=null && Abs(z-50)>321 && Abs(x-15)<17;
            if(outer!=null)
            {
                // Selecionar a face mais alta antes de avaliar o declive.
                if(!outer.Sample(x,z,out y,out dx,out dz) || y>23+4*Noise(x,z,.082f))continue;
                float fringe=Max(Abs(z-50)-329,Abs(x-12)-24);
                if(fringe>0 && Range(0,1)<SmoothStep(0,.98f,fringe/20))continue;
            }
            else
            {
                if(cityBank && z>79.38f && x>38.4f)continue;
                y=Y(x,z);
                dx=(Y(x+.26f,z)-Y(x-.26f,z))/.52f;
                dz=(Y(x,z+.26f)-Y(x,z-.26f))/.52f;
            }
            if(y<10.85f || Blocked(x,z,0))continue;
            // O plantio original já cobre as pedras e a saída do Esgoto.
            if(z>=-144 && z<130)
            {
                if(y<12.43f || (z> -33 && z<0 && y<13.35f+Noise(x,z,.42f)*2.3f))continue;
                if(x<20 && z>20 && z<43)continue;
            }
            if(!cityBank && y>19.65f && x<0 && Range(0,1)<.53f)continue;
            if(cityBank && z>21 && x>37.8f && z<24)continue;
            if(dx*dx+dz*dz>1.48f)continue;
            var p=new Vector3(x,y,z);
            float mass=Noise(x-63,z,.117f)*.68f+Noise(x,z,.315f)*.32f;
            float vigor=SmoothStep(.28f,1f,InverseLerp(.25f,.72f,mass));
            float intake=Min(Abs(z-ValeSolana.Tank01),Abs(z-ValeSolana.Tank03));
            bool underPipe=intake<2.24f && x>16;
            bool low=y<11.28f || underPipe || (cityBank && (x>xMax-.41f || z<0 && z> -17.87f || z>0 && z<22.5f));
            float h=low?Range(.21f,.37f):(.21f+.51f*vigor)*Range(.79f,1.23f);
            float w=Min(2.55f,pitch*Range(1.79f,2.38f));
            Add(sector,low?Kind.Relva:Kind.Capim,p,h,w,dx,dz);

            float roll=Range(0,1);
            if(y<12.21f && !underPipe && (head || mass>.38f && roll<.65f))
                Add(sector,Kind.Junco,p,Range(.55f,1.21f),Range(.7f,1.34f),dx,dz);
            if(head && y<12.76f && roll>.41f)
                Add(sector,Kind.Arbusto,p,Range(1.19f,1.83f),Range(1.72f,2.55f),dx,dz);
            if(low || head && y<12.76f)continue;
            // Leques de arbustos em manchas, com forração entre as touceiras.
            var cell=new Vector2Int(FloorToInt(x/1.32f),FloorToInt(z/1.32f));
            bool room=!cityBank || (z>23.1f || z< -18.1f) && x<xMax-1.14f && intake>2.96f;
            if(cityBank && Noise(x+.43f*z,z,.331f)>.59f && roll>.21f && !underPipe)
                Add(sector,Kind.Flores,p,h+Range(.2f,.44f),Range(.72f,1.29f),dx,dz);
            else if(room && y>11.74f && mass>(cityBank?.446f:.485f) && roll<.53f && !Blocked(x,z,.39f) && shrubs.Add(cell))
            {
                float size=Range(1.03f,1.92f)*(.57f+.57f*vigor);
                Add(sector,Kind.Arbusto,p,size,Min(2.55f,size*Range(1.43f,1.87f)),dx,dz);
            }
            else if(roll>.78f && Noise(x-39,z,.237f)>.53f)
                Add(sector,Kind.Flores,p,h+.19f,Range(.65f,1.06f),dx,dz);
            else if(roll<.147f && mass>.32f)
                Add(sector,Kind.Samambaia,p,Range(.55f,.94f),Range(.95f,1.61f),dx,dz);
        }
    }
}
