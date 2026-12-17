using System;
using System.IO;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using Unity.Collections;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

// Desenho cenográfico em metros no referencial de Solana. A planta armazenada
// contém os pés já assentados no terreno, no prolongamento e na serra.
// Não consulta a cena ao importar e não consome UnityEngine.Random.
[ScriptedImporter(25,"solanavale")]
public sealed partial class ValeSolana : ScriptedImporter
{
    const string Folder="Assets/Mapas/Solana/";
    const string Layout=Folder+"Arredores.solanavale";
    const string Menu="Tools/ExoBeast/Solana/Aplicar arredores";
    const int Resolution=1024;
    const float Size=832;
    const float Units=Size/Resolution;
    const float Origin=Size*.5f-Units*.5f;
    static readonly Vector3 Up=Vector3.up, X=Vector3.right, Z=Vector3.forward;

    // R = eixo de asfalto, G = passeio, B = sombra de contato, A = lotes.
    Color32[] plan;
    void Paint(Vector2 a,Vector2 b,char kind,float radius=0)
    {
        Vector2 lo=Vector2.Min(a,b)-Vector2.one*(12+radius);
        Vector2 hi=Vector2.Max(a,b)+Vector2.one*(12+radius);
        int Cell(float v)=>Clamp(RoundToInt((v+Origin)/Units),0,Resolution-1);
        int l=Cell(lo.x),t=Cell(lo.y),r=Cell(hi.x),end=Cell(hi.y);
        var ab=b-a;
        float inv=1/Max(ab.sqrMagnitude,.001f);
        byte Ink(byte old,float v)=>(byte)Max(old,RoundToInt(255*Clamp01(v)));
        for(int j=t;j<=end;j++)
        for(int i=l;i<=r;i++)
        {
            var q=new Vector2(i*Units-Origin,j*Units-Origin)-a;
            ref var c=ref plan[i+j*Resolution];
            if(kind=='U')
            {
                float d=(q-ab*Clamp01(Vector2.Dot(ab,q)*inv)).magnitude;
                c.b=Ink(c.b,1-SmoothStep(0,1,InverseLerp(radius-.42f,radius+.46f,d)));
            }
            else if(kind=='R'||kind=='E')
            {
                float d=(q-ab*Clamp01(Vector2.Dot(ab,q)*inv)).magnitude;
                c.g=Ink(c.g,1-d/11);
                if(kind=='R')c.r=Ink(c.r,1-d/11);
            }
            else if(kind=='P')
            {
                float d=(q-ab*Clamp01(Vector2.Dot(ab,q)*inv)).magnitude;
                c.a=Ink(c.a,.85f+(radius-d)*.14f);
            }
            else if(kind=='L')
            {
                float d=Max(Max(q.x-ab.x,-q.x),Max(q.y-ab.y,-q.y));
                // Mesmo limiar de Alameda.hlsl e dos acessos P. A faixa de
                // 1,50 m fecha as frestas entre as fundações de lotes vizinhos.
                c.a=Ink(c.a,.85f+(1.5f-d)*.14f);
                c.b=Ink(c.b,.76f-d*.25f);
            }
            else c.b=Ink(c.b,.82f*(1-q.sqrMagnitude*inv));
        }
    }

    // Nas duas fileiras a leste o meio-fio e a fachada distam poucos metros.
    // Unir todo o passeio ao térreo, inclusive nas laterais da entrada.
    void Frontage(Vector2 lo,Vector2 hi)
    {
        if(Abs(lo.x-186)<1 || Abs(hi.x-227)<1)
        {
            float x=Abs(lo.x-186)<1 ? lo.x-1.2f : hi.x+.8f;
            Paint(new Vector2(x,lo.y),new Vector2(x,hi.y),'P',1.96f);
        }
        // As portas Beach e Cafe Luna dão para o pátio, antes do eixo da via.
        if(Abs(hi.y+120.7f)<1 && hi.x<86)
        {
            float z=hi.y+1.13f;
            Paint(new Vector2(lo.x,z),new Vector2(hi.x,z),'P',1.74f);
        }
    }

    void Entry(Vector2 door,Vector2 dir,float width)
    {
        var end=door;
        for(int j=0;j<17;j++)
        {
            end+=dir;
            int i=Clamp(RoundToInt((end.x+Origin)/Units),0,Resolution-1);
            int k=Clamp(RoundToInt((end.y+Origin)/Units),0,Resolution-1);
            if(plan[i+k*Resolution].g>.515f)
            {
                Paint(door,end,'P',width);
                return;
            }
        }
    }

    readonly List<Vector3> points=new(), normals=new();
    readonly List<Color32> colors=new();
    readonly List<Vector2> uv=new();
    readonly List<int> stone=new(),leaves=new(),palms=new();
    // O sinal distingue a película de brilho do painel. UV0 e a emissão ficam intactas.
    readonly List<Vector2> glassTags=new();
    void TagPanel(int profile)
    {
        while(glassTags.Count<points.Count-4)glassTags.Add(default);
        for(int k=0;k<4;k++)glassTags.Add(new Vector2(profile,17));
    }
    System.Random rand;
    float Pick(float a,float b)=>Lerp(a,b,(float)rand.NextDouble());
    static Color Hue(int rgb)=>new Color32((byte)(rgb>>16),(byte)(rgb>>8),(byte)rgb,255);
    static Vector3 Axis(float a)=>new Vector3(Cos(a),0,Sin(a));
    void V(Vector3 p,Vector3 n,Color c,Vector2 tex=default,float motion=1)
    {
        points.Add(p);
        normals.Add(n.normalized);
        c.a=motion;
        colors.Add(c);
        uv.Add(tex);
    }
    static void Quad(List<int> ids,int i)
    {
        ids.Add(i);ids.Add(i+1);ids.Add(i+2);
        ids.Add(i+2);ids.Add(i+1);ids.Add(i+3);
    }
    void Panel(Vector3 p,Vector3 a,Vector3 b,Vector3 n,Color c)
    {
        Quad(stone,points.Count);
        V(p-a-b,n,c);V(p+a-b,n,c);V(p-a+b,n,c);V(p+a+b,n,c);
    }

    void Tree(char kind,Vector3 p,float h,float r)
    {
        bool small=kind=='S',palm=kind=='K',near=p.sqrMagnitude<49000;
        float size=r*(small?1.22f:1.55f);
        var root=new Vector2(p.x,p.z);
        Paint(root,root+Vector2.right*size,'T',size);
        var top=p+Up*h;
        float a=Pick(0,6.28f);
        var center=top-Up*(palm?0:small?.36f*h:r*.74f);
        if(!small)
        {
            float w=palm?.236f:r*.094f;
            var basePoint=p-Up*1.35f;
            var tip=center+Up*(palm?0:.5f);
            Color trunk=Hue(palm?0x895549:0x583943);
            int count=palm?6:4;
            for(int j=0;j<count;j++)
            {
                var dir=Axis(a+j*2*PI/count);
                var side=Axis(a+(j+1)*2*PI/count);
                Quad(stone,points.Count);
                V(basePoint+dir*w,dir,trunk*.69f);V(tip+dir*w*.58f,dir,trunk);
                V(basePoint+side*w,side,trunk*.69f);V(tip+side*w*.58f,side,trunk);
            }
        }
        if(palm)
        {
            for(int j=0;j<13;j++)
            {
                var dir=Axis(a+j*2.4f);
                var width=Vector3.Cross(dir,Up)*r*Pick(.192f,.263f);
                int tile=rand.Next(8);
                float rise=Lerp(-.71f,.69f,j/12f);
                float extent=r*Pick(.86f,1.06f)*(1-.55f*Max(0,rise));
                Color tint=Color.Lerp(Hue(0x4b7838),Hue(0xaac345),j/12f);
                for(int k=0;k<=4;k++)
                {
                    float t=k*.25f;
                    var spine=top+dir*(extent*t)+Up*(r*t*(rise+1.31f*(1-t)));
                    var n=Up+dir*(2.62f*t-1.31f-rise);
                    if(k>0)Quad(palms,points.Count-2);
                    for(int e=-1;e<=1;e+=2)
                    {
                        var tex=new Vector2((tile%4+.007f+t*.986f)*.25f,(tile/4+.5f+e*.493f)*.5f);
                        V(spine+width*(e*(.21f+.79f*Sin(PI*t))),n,tint*(.71f+.42f*t),tex,t*t);
                    }
                }
            }
            return;
        }
        int fans=small?5:near?13:8;
        Color baseColor=Hue(kind=='V'?0x82af31:small?0x34743c:0x32834b)*Pick(.79f,1.13f);
        for(int j=0;j<fans;j++)
        {
            float level=(j+.5f)/fans;
            float tilt=level*1.67f-.18f;
            var dir=Axis(a+j*2.4f);
            var normal=dir*Cos(tilt)+Up*Sin(tilt);
            var right=Vector3.Cross(dir,Up);
            var height=dir*(-Sin(tilt))+Up*Cos(tilt);
            var pivot=center+dir*(r*.46f*Cos(tilt))+Up*(Sin(tilt)*(small?h*.29f:r*.51f));
            float scale=r*Pick(.59f,.81f);
            var shade=baseColor*(.76f+level*.36f);
            int tile=kind=='J'?rand.Next(5,8):kind=='V'?rand.Next(2):rand.Next(2,5);
            int first=points.Count;
            void Corner(float u,float v,float lift)
            {
                var offset=right*(u*scale)+height*(v*scale*.92f);
                var delta=offset+normal*(lift*r);
                if(small)delta.y*=.59f*h/r;
                var tex=new Vector2((tile%4+.5f+u*.493f)*.25f,(tile/4+.5f+v*.493f)*.5f);
                V(pivot+delta,normal+offset/r,shade,tex,.38f+.15f*v);
            }
            Corner(-1,-1,0);Corner(1,-1,0);Corner(-1,1,0);Corner(1,1,0);
            if(near && !small && j%2==0)
            {
                Corner(0,0,.34f);
                foreach(var index in Dome)leaves.Add(first+index);
            }
            else Quad(leaves,first);
        }
    }
    static readonly int[] Dome={0,2,4,2,3,4,3,1,4,1,0,4};

    void Box(Vector3 at,float w,float h,float d,Color c)
    {
        var a=X*(w*.5f);var b=Z*(d*.5f);var rise=Up*(h*.5f);
        Panel(at+2*rise,b,a,Up,c*1.04f);
        Panel(at+rise-a,b,rise,-X,c);
        Panel(at+rise+a,-b,rise,X,c);
        Panel(at+rise-b,-a,rise,-Z,c);
        Panel(at+rise+b,a,rise,Z,c);
    }
    static readonly int[] Plaster={0xeee1c2,0xebac8f,0xf0c482,0xb2d4bc,0xe49077,0xe6d3b4};
    static readonly int[] Accents={0x277f81,0xc25345,0x395875,0xc97642,0x59968b};
    void Building(char kind,Vector3 p,float w,float d,int floors,int entry)
    {
        var corner=new Vector2(w,d)*.5f;
        var pt=new Vector2(p.x,p.z);
        Paint(pt-corner,pt+corner,'L');
        // Conectar o meio da fachada até o primeiro passeio. A largura do
        // acesso é independente da faixa que circunda o alicerce.
        var dir=Abs(entry)==1?Vector2.up*Sign(entry):Vector2.right*Sign(entry);
        var doorPoint=pt+dir*(Abs(entry)==1?corner.y:corner.x);
        Entry(doorPoint,dir,kind=='A'?1.17f:1.63f);
        bool house=kind=='A',office=kind=='C';
        float story=house?3.28f:3.6f;
        float h=story*floors+.46f;
        Color wall=Hue(Plaster[rand.Next(Plaster.Length)]);
        Color accent=Hue(Accents[rand.Next(Accents.Length)]);
        Color trim=Hue(0xffeacd),ink=Hue(0x443651);
        if(office)wall=Color.Lerp(wall,Hue(0x7a9aa6),.62f);
        // A soleira do térreo coincide com o patamar de entrada.
        Box(p-Up*.65f,w+.13f,1.11f,d+.13f,accent*.68f);
        Box(p+Up*.46f,w,h-.46f,d,wall);
        for(int s=0;s<4;s++)
        {
            var face=s==0?Z:s==1?-Z:s==2?X:-X;
            bool front=(s==0?1:s==1?-1:s==2?2:-2)==entry;
            var side=Vector3.Cross(Up,face);
            float length=s<2?w:d;
            Vector3 origin=p+face*(s<2?d:w)*.5f;
            // Componentes locais. Não consomem a sequência de cores do lote.
            void Beam(Vector3 center,float width,float height,float depth,Color paint)
            {
                Box(center-Up*(height*.5f),s<2?width:depth,height,s<2?depth:width,paint);
            }
            int count=RoundToInt(length/(house?3.7f:3.11f));
            if(front)count=Max(3,count|1);
            float step=length/count;
            for(int i=0;i<floors;i++)
            {
                var rail=origin+Up*(.46f+story*i);
                Panel(rail+face*.078f,side*(length*.5f),Up*.09f,face,i==0?ink:trim);
                for(int j=0;j<count;j++)
                {
                    bool door=front && j==count/2 && i==0;
                    bool shop=front && !house && i==0;
                    float ww=step*(shop?.436f:house?.245f:.312f);
                    float hh=door?1.22f:shop?1.16f:.84f;
                    var at=rail+side*((j+.5f)*step-length*.5f)+Up*(door?1.22f:shop?1.37f:1.65f);
                    Panel(at+face*.025f,side*(ww+.12f),Up*(hh+.12f),face,door?accent:trim);
                    var glass=Color.Lerp(ink,Hue(0x518498),Pick(.19f,.82f));
                    if(rand.Next(12)==0)glass=Hue(0xffbe73);
                    Panel(at+face*.05f,side*ww,Up*hh,face,glass);
                    TagPanel(shop?1:office?3:2);
                    if(front || house || p.sqrMagnitude<55000)
                    {
                        Panel(at+face*.07f,side*.043f,Up*hh,face,trim);
                        Panel(at+face*.082f+Up*(hh*.53f),side*ww,Up*.044f,face,trim);
                    }
                    if(!door && !shop && p.sqrMagnitude<56500)
                    {
                        // Persianas de madeira, reflexo no vidro e moldura inferior.
                        var sill=at-Up*(hh+.12f);
                        Beam(sill+face*.091f,2*ww+.36f,.126f,.196f,trim*.89f);
                        if(house && (i==0 || front))
                        {
                            for(int hand=-1;hand<=1;hand+=2)
                            {
                                var shutter=at+side*((ww+.26f)*hand)+face*.093f;
                                Panel(shutter,side*.142f,Up*(hh+.086f),face,accent*.88f);
                                for(int slat=-2;slat<=2;slat++)
                                    Panel(shutter+Up*(slat*.325f)+face*.023f,side*.14f,Up*.028f,face,accent*1.28f);
                            }
                        }
                        Panel(at+face*.059f-Up*.23f,(side+Up*.32f)*ww*.74f,Up*.043f,face,glass*1.31f);
                        TagPanel(office? -3:-2);
                    }
                    if(door)
                    {
                        for(int sign=-1;sign<=1;sign+=2)
                            Beam(at+face*.124f+side*(sign*.156f)-Up*.21f,.048f,.41f,.134f,Yellow);
                        for(int k=0;k<3;k++)
                        {
                            var start=origin+face*(.34f+k*.38f);
                            float len=ww*2+.81f;
                            float depth=k==0?.54f:.38f;
                            if(k==0)start-=face*.08f;
                            Box(start-Up*.25f,s<2?len:depth,.71f-.151f*k,s<2?depth:len,trim*.82f);
                        }
                    }
                    else if(front && house)
                    {
                        var bed=at-Up*(hh+.18f)+face*.283f;
                        Beam(bed-Up*.095f,2*ww+.28f,.25f,.46f,accent);
                        Beam(bed+Up*.027f,2*ww+.33f,.072f,.494f,trim);
                        Beam(bed+Up*.06f,2*ww+.22f,.026f,.387f,ink);
                        for(int sign=-1;sign<=1;sign+=2)
                            Beam(bed+side*(ww*.71f*sign)-Up*.239f,.076f,.078f,.581f,ink);
                        // Duas camadas de folhagem dobrada, com flores voltadas à rua.
                        // A distância de jogo dispensa transparência e vento nos peitoris.
                        int tufts=Max(4,RoundToInt(ww*7));
                        for(int t=0;t<tufts;t++)
                        {
                            float phase=2.4f*t+i+j;
                            var root=bed+Up*.061f+side*((t+.5f)*2*ww/tufts-ww);
                            for(int sign=-1;sign<=1;sign+=2)
                            {
                                var leaf=side*(sign*.18f)+Up*(.27f+.097f*Cos(phase*sign))+face*(.136f+.044f*sign);
                                var green=Hue(sign>0?0x57a446:0x23784e);
                                int id=points.Count;
                                V(root,face,green*.66f);
                                V(root+leaf*.51f-side*.115f,face-side*.44f,green);
                                V(root+leaf*.53f+side*.115f,face+side*.42f,green);
                                V(root+leaf,face+Up,green*1.28f);
                                stone.Add(id);stone.Add(id+2);stone.Add(id+1);
                                stone.Add(id+1);stone.Add(id+2);stone.Add(id+3);
                            }
                            if(t%2!=0)continue;
                            var flower=root+Up*(.267f+.055f*Sin(phase))+face*.179f;
                            var petal=Hue((t+j)%3==0?0xff9154:0xf44873);
                            Panel(flower,(side+Up)*.058f,(Up-side)*.058f,face,petal);
                            Panel(flower+face*.012f,side*.030f,Up*.03f,face,Yellow);
                        }
                    }
                }
                if(i>0 && !house && !office && (front||s<2))
                {
                    float span=length*.31f;
                    var slab=rail+face*.51f;
                    Beam(slab,2*span+.16f,.18f,1.026f,accent);
                    Panel(slab-Up*.09f,side*(span+.08f),face*.51f,-Up,trim);
                    var bar=slab+face*.459f;
                    Beam(bar+Up*1.03f,span*2+.09f,.086f,.095f,ink);
                    for(int k=-9;k<=9;k++)
                        Beam(bar+side*(k*span/9)+Up*.544f,.058f,.914f,.064f,ink);
                    for(int k=-1;k<=1;k+=2)
                    {
                        var end=rail+side*(span*k)+face*.471f;
                        Beam(end+Up*1.03f,.083f,.083f,.966f,ink);
                        Beam(end+Up*.544f,.059f,.914f,.063f,ink);
                    }
                }
                if(!front || i!=0)continue;
                if(house)
                {
                    for(int k=-1;k<=1;k+=2)
                    {
                        var post=origin+face*1.39f+side*(k*1.32f);
                        Box(post-Up*.18f,.196f,3.213f,.196f,trim);
                        Box(post-Up*.18f,.37f,.81f,.37f,accent);
                    }
                }
                float wl=house?1.52f:length*.484f;
                var awning=rail+Up*2.862f+face*.79f;
                int strips=house?1:21;
                for(int j=0;j<strips;j++)
                    Panel(awning+side*(wl*((2*j+1f)/strips-1)),side*(wl/strips),Up*.29f-face*.79f,Up+face*.367f,j%2==0?accent:trim);
                Beam(awning+face*.768f-Up*.384f,wl*2,.201f,.061f,accent);
                for(int edge=-1;edge<=1;edge+=2)
                    Panel(awning+side*(wl*edge)-Up*.079f,(face*.79f-Up*.29f)*(-edge),Up*.079f,side*edge,accent);
            }
        }
        var roof=p+Up*h;
        Box(roof,w+.43f,.21f,d+.43f,trim);
        roof+=Up*.21f;
        if(house)
        {
            // Quatro águas. As faixas de argila seguem a caída até o beiral.
            var tile=Color.Lerp(Hue(0xb24839),Hue(0xec8458),Pick(0,1));
            var ridge=roof+Up*2.56f;
            float half=w*.28f;
            for(int k=-1;k<=1;k+=2)
            {
                var end=roof+Z*((d*.5f+.45f)*k);
                var normal=Up+Z*(k*5.12f/(d+.9f));
                int n=RoundToInt(w*2);
                for(int j=0;j<n;j++)
                {
                    float u=k*(2f*j/n-1),v=k*(2f*(j+1)/n-1);
                    var tint=tile*Pick(.89f,1.1f);
                    Quad(stone,points.Count);
                    V(end+X*(u*(w*.5f+.45f)),normal,tint);
                    V(end+X*(v*(w*.5f+.45f)),normal,tint);
                    V(ridge+X*(u*half),normal,tint);
                    V(ridge+X*(v*half),normal,tint);
                }
                var edge=roof+X*((w*.5f+.45f)*k);
                var tip=ridge+X*(half*k);
                var axis=Up+X*(k*2.56f/(w*.5f+.45f-half));
                int id=points.Count;
                V(edge+Z*(k*(d*.5f+.45f)),axis,tile);
                V(edge-Z*(k*(d*.5f+.45f)),axis,tile);
                V(tip,axis,tile);
                stone.Add(id);stone.Add(id+1);stone.Add(id+2);
            }
            if(p.sqrMagnitude<65000)
            {
                var chimney=roof+X*(w*.265f)+Z*(d*.27f);
                Box(chimney,.91f,2.44f,1.14f,wall);
                Box(chimney+Up*2.44f,1.06f,.19f,1.29f,trim);
                Box(chimney+Up*2.63f,.72f,.25f,1.01f,ink);
            }
            Box(ridge-Up*.04f,w*.56f,.16f,.2f,tile*1.15f);
        }
        else
        {
            Panel(roof+Up*.03f,-X*(w*.5f-.21f),Z*(d*.5f-.21f),Up,ink*.94f);
            Box(roof+X*(w*.21f),w*.35f,Pick(1.35f,2.48f),d*.44f,wall*.9f);
            for(int k=0;k<3;k++)
            {
                var vent=roof-X*(w*.24f)+Z*(k-1)*1.87f;
                Box(vent,1.41f,.73f,1.42f,trim*.85f);
                Panel(vent+Up*.75f,-X*.43f,Z*.42f,Up,ink);
            }
        }
    }

    // O modelo 11 contém também resíduos, flores e pedras. Reconstrói só a
    // parte estática e mantém a transformação e o material do objeto original.
    const string Bank="11 Margem";
    void BankWithoutCrowns(AssetImportContext ctx)
    {
        const string source=Folder+"Solana.fbx";
        ctx.DependsOnArtifact(source);
        var m=AssetDatabase.LoadAssetAtPath<GameObject>(source).GetComponentsInChildren<MeshFilter>(true)
            .Single(f=>f.name==Bank).sharedMesh;
        if(m.subMeshCount!=1 || m.GetIndexCount(0)!=74358*3)
            throw new InvalidDataException("A margem de Solana mudou. Confira as ilhas antes de aplicar.");
        using var read=MeshUtility.AcquireReadOnlyMeshData(m);
        using var pos=new NativeArray<Vector3>(m.vertexCount,Allocator.TempJob);
        using var norm=new NativeArray<Vector3>(m.vertexCount,Allocator.TempJob);
        using var col=new NativeArray<Color32>(m.vertexCount,Allocator.TempJob);
        using var buffer=new NativeArray<int>((int)m.GetIndexCount(0),Allocator.TempJob);
        read[0].GetVertices(pos);
        read[0].GetNormals(norm);
        read[0].GetColors(col);
        read[0].GetIndices(buffer,0);
        var ids=buffer;
        var v=pos;
        int count=ids.Length/3;
        var parent=new int[count];
        var shared=new Dictionary<Vector3,int>();
        int Find(int i)
        {
            while(parent[i]!=i)i=parent[i]=parent[parent[i]];
            return i;
        }
        for(int i=0;i<count;i++)
        {
            parent[i]=i;
            for(int j=3*i;j<3*i+3;j++)
            {
                var p=v[ids[j]];
                if(shared.TryGetValue(p,out int face))parent[Find(face)]=Find(i);
                else shared.Add(p,i);
            }
        }
        var sizes=new int[count];
        var bounds=new Bounds[count];
        for(int i=0;i<count;i++)
        {
            int island=Find(i);
            if(sizes[island]++==0)bounds[island]=new Bounds(v[ids[3*i]],Vector3.zero);
            for(int j=3*i;j<3*i+3;j++)bounds[island].Encapsulate(v[ids[j]]);
        }
        points.Clear();normals.Clear();colors.Clear();stone.Clear();
        var index=new int[m.vertexCount];
        int trunks=0,crowns=0,footings=0,rocks=0;
        for(int i=0;i<count;i++)
        {
            int island=Find(i),n=sizes[island];
            // Z local é altitude. Os troncos têm cinco faces laterais duplas
            // e tampas. As copas nas duas franjas são as ilhas altas de 22/34.
            Vector3 center=bounds[island].center;
            // O FBX guarda os pedestais do antigo letreiro e sua fileira de
            // pedras na margem. Recortar ilhas inteiras, sem cortar a encosta.
            if(n==12 && Abs(center.x+167)<.01f && center.y>2 && center.y<70 && center.z>37)
            {if(i==island)footings++;continue;}
            if((n==22 || n==30) && center.x> -166 && center.x< -160 &&
                center.y>0 && center.y<73 && center.z>34)
            {if(i==island)rocks++;continue;}
            if(n==20 && bounds[island].size.z>4){if(i==island)trunks++;continue;}
            if((n==22||n==34) && center.z>23.4f && center.x< -26 && Abs(center.y)>100)
            {if(i==island)crowns++;continue;}
            for(int j=3*i;j<3*i+3;j++)
            {
                int k=ids[j];
                if(index[k]==0)
                {
                    points.Add(v[k]);normals.Add(norm[k]);colors.Add(col[k]);
                    index[k]=points.Count;
                }
                stone.Add(index[k]-1);
            }
        }
        if(footings!=12 || rocks!=72)throw new InvalidDataException($"Bases e pedras da colina {footings} + {rocks}");
        if(trunks!=108||crowns!=216)throw new InvalidDataException($"Ilhas da margem {trunks} + {crowns}");
        var bank=new Mesh{name=Bank,indexFormat=IndexFormat.UInt32};
        bank.SetVertices(points);bank.SetNormals(normals);bank.SetColors(colors);
        bank.SetTriangles(stone,0);
        bank.UploadMeshData(true);
        ctx.AddObjectToAsset(Bank,bank);
    }

    public override void OnImportAsset(AssetImportContext ctx)
    {
        BankWithoutCrowns(ctx);
        Intake(ctx);
        SignalsAtRoad(ctx);
        MirageEntrance(ctx);
        PecasSolana.District(ctx,AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"Solana.fbx"));
        ctx.DependsOnSourceAsset(Folder+"Coqueiros.solanapalmas");
        plan=new Color32[Resolution*Resolution];
        var rows=new SortedDictionary<string,List<string[]>>(StringComparer.Ordinal);
        var lots=new List<Rect>();
        var fronts=new List<(Vector2 point,Vector2 dir)>();
        foreach(string line in File.ReadLines(ctx.assetPath))
        {
            if(string.IsNullOrWhiteSpace(line)||line.StartsWith("#"))continue;
            string[] r=line.Split(new[]{' ','\t'},StringSplitOptions.RemoveEmptyEntries);
            float N(int i)=>float.Parse(r[i],CultureInfo.InvariantCulture);
            char k=r[0][0];
            bool plot="REL".Contains(k);
            bool traffic=Vehicles.Contains(k);
            if(r[0].Length!=1 || (!traffic && !"RELFVJSKABC".Contains(k)) ||
                r.Length!=(traffic?6:plot?5:"ABC".Contains(k)?9:7))
                throw new InvalidDataException(line);
            if(plot)
            {
                var lo=new Vector2(N(1),N(2));
                var hi=new Vector2(N(3),N(4));
                Paint(lo,hi,k);
                if(k=='L')
                {
                    Frontage(lo,hi);
                    lots.Add(Rect.MinMaxRect(lo.x-7,lo.y-7,hi.x+7,hi.y+7));
                    var mid=(lo+hi)*.5f;
                    if(Abs(lo.x-186)<1)fronts.Add((new Vector2(lo.x,mid.y),Vector2.left));
                    if(Abs(hi.x-227)<1)fronts.Add((new Vector2(hi.x,mid.y),Vector2.right));
                    if(Abs(hi.y+120.7f)<1)fronts.Add((new Vector2(mid.x,hi.y),Vector2.up));
                    if(Abs(hi.y-96)<1 && mid.x<150)fronts.Add((new Vector2(mid.x,hi.y),Vector2.up));
                }
                continue;
            }
            if(r.Length==9)
            {
                float x=N(1),z=N(3),w=N(4)*.5f+8,d=N(5)*.5f+8;
                lots.Add(Rect.MinMaxRect(x-w,z-d,x+w,z+d));
            }
            string prefix=traffic?FleetPrefix:"Vale ";
            string key=$"{prefix}{FloorToInt(N(1)/108)} {FloorToInt(N(3)/108)}";
            if(!rows.TryGetValue(key,out var batch))rows.Add(key,batch=new List<string[]>());
            batch.Add(r);
        }
        // Escritórios, térreos das lojas e torres de fundo são modelos existentes.
        // Acessos desenhados após as ruas, sem editar os modelos.
        foreach(var item in fronts)Entry(item.point,item.dir,1.62f);
        rows.Add(Civic,new List<string[]>());
        rows.Add(Avenue,new List<string[]>());
        foreach(var batch in rows)
        {
            pieces=new PecasSolana();
            points.Clear();normals.Clear();colors.Clear();uv.Clear();glassTags.Clear();
            stone.Clear();leaves.Clear();palms.Clear();
            foreach(var r in batch.Value)
            {
                float N(int i)=>float.Parse(r[i],CultureInfo.InvariantCulture);
                char k=r[0][0];
                var basePoint=new Vector3(N(1),N(2),N(3));
                if(Vehicles.Contains(k))
                {
                    int first=points.Count;
                    Vehicle(k,basePoint,N(4),int.Parse(r[5],CultureInfo.InvariantCulture));
                    string car=k switch {'U'=>"Ônibus linha "+r[5],'D'=>"Sedã",'T'=>"Táxi",'W'=>"Perua",_=>"Compacto"};
                    pieces.Range(first,points.Count,car,basePoint);
                    continue;
                }
                rand=new System.Random((int)N(r.Length-1));
                int start=points.Count;
                string label;
                if(r.Length==9)
                {
                    Building(k,basePoint,N(4),N(5),(int)N(6),(int)N(7));
                    label=k=='A'?"Casa":k=='C'?"Escritório":"Prédio";
                }
                else
                {
                    Tree(k,basePoint,N(4),N(5));
                    // A mata contínua da serra fica em lotes de renderização.
                    // Isole o plantio urbano, os coqueiros e os jardins dos prédios externos.
                    var pt=new Vector2(basePoint.x,basePoint.z);
                    if(k!='K' && !new Rect(-180,-155,416,285).Contains(pt) && !lots.Exists(area=>area.Contains(pt)))
                        continue;
                    label=k=='K'?"Coqueiro":k=='S'?"Arbusto":"Árvore";
                }
                pieces.Range(start,points.Count,label+" do vale "+batch.Key.Substring(5),basePoint);
            }
            if(batch.Key==Civic || batch.Key==Avenue)Streets(batch.Key==Avenue);
            var mesh=new Mesh{name=batch.Key};
            if(points.Count>=65535)mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(points);mesh.SetNormals(normals);mesh.SetColors(colors);mesh.SetUVs(0,uv);
            if(glassTags.Count!=0)
            {
                while(glassTags.Count<points.Count)glassTags.Add(default);
                mesh.SetUVs(2,glassTags);
            }
            mesh.subMeshCount=batch.Key.StartsWith(FleetPrefix,StringComparison.Ordinal)?1:palms.Count>0?3:2;
            mesh.SetTriangles(stone,0);
            if(mesh.subMeshCount>1)mesh.SetTriangles(leaves,1);
            if(palms.Count>0)mesh.SetTriangles(palms,2);
            var bounds=mesh.bounds;
            bounds.Expand(.49f);
            mesh.bounds=bounds;
            pieces.Export(ctx,mesh);
            mesh.UploadMeshData(true);
            ctx.AddObjectToAsset(mesh.name,mesh);
        }
        var mask=new Texture2D(Resolution,Resolution,TextureFormat.RGBA32,true,true)
            {name="Planta do vale",wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Trilinear};
        mask.SetPixels32(plan);
        plan=null;
        mask.Apply(true,true);
        ctx.AddObjectToAsset("Planta",mask);
        ctx.SetMainObject(mask);
    }

    [MenuItem(Menu,true)]
    static bool Available()=>!EditorApplication.isPlayingOrWillChangePlaymode &&
        SceneManager.GetActiveScene().path=="Assets/Cenas/CenaMapaNOVO.unity";

    [MenuItem(Menu)]
    static void Apply()
    {
        if(!Available())return;
        var solana=GameObject.Find("Solana").transform;
        var mask=AssetDatabase.LoadAssetAtPath<Texture2D>(Layout);
        bool editable=PecasSolana.Editable(solana);
        var meshes=AssetDatabase.LoadAllAssetsAtPath(Layout).OfType<Mesh>()
            .Where(m=>!PecasSolana.IsPart(m)).ToDictionary(m=>m.name);
        Material Mat(string n)=>AssetDatabase.LoadAssetAtPath<Material>(Folder+n+".mat");
        var ground=Mat("Calcada");
        var hills=Mat("Serra");
        var roads=Mat("ViasUrbanas");
        var bank=solana.Find("Distrito/"+Bank).GetComponent<MeshFilter>();
        var materials=new[]{Mat("Cores"),Mat("Copas"),Mat("Coqueiros")};
        if(!mask || !hills || !roads || !bank || !meshes.ContainsKey(Bank) || !ground || !ground.HasProperty("_Vale") || meshes.Count==0 || materials.Any(m=>!m))
            throw new InvalidDataException("Verifique a planta, o piso e os materiais do vale.");
        Undo.RecordObject(bank,"Margem do vale");
        bank.sharedMesh=meshes[Bank];
        meshes.Remove(Bank);
        // Na cena editável os próprios objetos já carregam seus volumes.
        if(!editable)StreetColliders(solana,meshes[Signals],meshes[Banners]);
        meshes.Remove(Banners);
        meshes.Remove(Signals);
        PrefabUtility.RecordPrefabInstancePropertyModifications(bank);
        Undo.RecordObject(roads,"Contato dos veículos");
        roads.SetTexture("_Vale",mask);
        EditorUtility.SetDirty(roads);
        AssetDatabase.SaveAssetIfDirty(roads);
        Undo.RecordObject(hills,"Encosta do vale");
        hills.SetTexture("_Vale",mask);
        EditorUtility.SetDirty(hills);
        AssetDatabase.SaveAssetIfDirty(hills);
        Undo.RecordObject(ground,"Planta do vale");
        ground.SetTexture("_Vale",mask);
        EditorUtility.SetDirty(ground);
        AssetDatabase.SaveAssetIfDirty(ground);
        Transform Child(Transform parent,string id)
        {
            var found=parent.Find(id);
            if(found)return found;
            var go=new GameObject(id);
            go.transform.SetParent(parent,false);
            Undo.RegisterCreatedObjectUndo(go,"Criar setor cenográfico");
            return go.transform;
        }
        var group=Child(solana,"Arredores");
        foreach(var pair in meshes)
        {
            if(editable && (pair.Key==Civic || pair.Key==Avenue ||
                            pair.Key.StartsWith(FleetPrefix,StringComparison.Ordinal) ||
                            pair.Key.StartsWith("Vale ",StringComparison.Ordinal) && group.Find("Lotes urbanos")))continue;
            var parent=group;
            if(editable && pair.Key.StartsWith("Vale ",StringComparison.Ordinal))
            {
                // Uma pasta por coluna da malha de setores do vale.
                parent=Child(group,"Setor X "+pair.Key.Split(' ')[1]);
                var original=group.Find(pair.Key);
                if(original && !parent.Find(pair.Key))
                    Undo.SetTransformParent(original,parent,"Agrupar setores do vale");
            }
            var go=Child(parent,pair.Key).gameObject;
            if(!go.TryGetComponent<MeshFilter>(out var f))f=Undo.AddComponent<MeshFilter>(go);
            if(!go.TryGetComponent<MeshRenderer>(out var mr))mr=Undo.AddComponent<MeshRenderer>(go);
            Undo.RecordObjects(new UnityEngine.Object[]{f,mr},"Atualizar setor cenográfico");
            f.sharedMesh=pair.Value;
            mr.sharedMaterials=materials.Take(pair.Value.subMeshCount).ToArray();
            mr.shadowCastingMode=pair.Key==Civic || pair.Key==Avenue || pair.Key==IntakeName || pair.Key.StartsWith(FleetPrefix,StringComparison.Ordinal)
                ?ShadowCastingMode.On:ShadowCastingMode.Off;
            mr.lightProbeUsage=LightProbeUsage.Off;
            mr.reflectionProbeUsage=ReflectionProbeUsage.Off;
            mr.motionVectorGenerationMode=MotionVectorGenerationMode.ForceNoMotion;
        }
        foreach(var f in group.GetComponentsInChildren<MeshFilter>())
            if((f.name.StartsWith("Vale ",StringComparison.Ordinal)||f.name.StartsWith(FleetPrefix,StringComparison.Ordinal))
                && !meshes.ContainsKey(f.name)
                && (f.transform.parent==group ||
                    (f.transform.parent.parent==group && f.transform.parent.name.StartsWith("Setor X ",StringComparison.Ordinal)))
                && f.transform.childCount==0 && f.GetComponents<Component>().Length==3)
                Undo.DestroyObjectImmediate(f.gameObject);
        EditorSceneManager.MarkSceneDirty(group.gameObject.scene);
    }
}
