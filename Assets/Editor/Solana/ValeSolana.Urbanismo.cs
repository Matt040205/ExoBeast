using System;
using System.IO;
using System.Linq;
using Unity.Collections;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEngine;
using static UnityEngine.Mathf;

// Tudo é cozido na importação da planta. A malha, o contato no terreno e
// os volumes físicos partem dos mesmos pés. Nenhum Update ou material por peça.
public sealed partial class ValeSolana
{
    PecasSolana pieces;
    const string Civic="Praças e jardins", Avenue="Passeio comercial";
    const string Signals="19 Downtown Details";
    const string Props="Mobiliário urbano";
    static readonly Color Bronze=Hue(0x313c51), Teal=Hue(0x227674), Yellow=Hue(0xffc169),
        Wood=Hue(0xd68655), PaintRed=Hue(0xee5536), Cream=Hue(0xffe7be);

    // Pés originais do FBX e correção em planta (X, Z, giro em graus).
    static readonly (Vector2 from,Vector2 to,float degrees)[] Crossings={
        (new Vector2(54.58f,-50.93f),new Vector2(61.77f,-38.64f),90),
        (new Vector2(65.09f,15.15f),new Vector2(65.09f,15.15f),0),
        (new Vector2(108,52.96f),new Vector2(105.83f,52.65f),90),
        (new Vector2(123.11f,-50.61f),new Vector2(119.81f,-50.93f),0)
    };

    static Vector3 Ground(Vector2 p)=>new Vector3(p.x,20,p.y);
    const string Banners="15 Alameda";
    static readonly Vector2 MirageBanner=new Vector2(61.55f,-13.53f);

    // O modelo agrupa esta flâmula com as do bosque. Extrair sempre
    // do FBX, nunca da cópia já deslocada na cena.
    static void MirageEntrance(AssetImportContext ctx)
    {
        var model=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"Solana.fbx");
        var source=model.GetComponentsInChildren<MeshFilter>(true).Single(f=>f.name==Banners).sharedMesh;
        using var data=MeshUtility.AcquireReadOnlyMeshData(source);
        using var positions=new NativeArray<Vector3>(source.vertexCount,Allocator.TempJob);
        using var normals=new NativeArray<Vector3>(source.vertexCount,Allocator.TempJob);
        using var colors=new NativeArray<Color32>(source.vertexCount,Allocator.TempJob);
        using var ids=new NativeArray<int>((int)source.GetIndexCount(0),Allocator.TempJob);
        data[0].GetVertices(positions);data[0].GetNormals(normals);
        data[0].GetColors(colors);data[0].GetIndices(ids,0);
        var verts=positions;
        int moved=0;
        for(int i=0;i<verts.Length;i++)
        {
            var v=verts[i];
            if(v.x<40)continue;
            if(Abs(v.x-62)>3 || Abs(v.y-25)>3)
                throw new InvalidDataException("Confira a flâmula do Mirage no FBX.");
            verts[i]=v+new Vector3(MirageBanner.x-62,-MirageBanner.y-25,0);
            moved++;
        }
        if(moved==0 || source.subMeshCount!=1)throw new InvalidDataException(Banners);
        var mesh=new Mesh{name=Banners};
        mesh.SetVertices(verts);mesh.SetNormals(normals);mesh.SetColors(colors);
        mesh.SetIndices(ids,MeshTopology.Triangles,0);
        var flags=new PecasSolana();
        int city=flags.Add("Flâmula",Ground(MirageBanner));
        int west=flags.Add("Flâmula",new Vector3(-82,20,39));
        int south=flags.Add("Flâmula",new Vector3(-53,20,-79));
        flags.Export(ctx,mesh,true,p=>p.x>40?city:Abs(p.x+82)<2?west:Abs(p.z+79)<2?south:0);
        mesh.UploadMeshData(true);
        ctx.AddObjectToAsset(Banners,mesh);
    }

    static void SignalsAtRoad(AssetImportContext ctx)
    {
        var model=AssetDatabase.LoadAssetAtPath<GameObject>(Folder+"Solana.fbx");
        var source=model.GetComponentsInChildren<MeshFilter>(true).Single(f=>f.name==Signals).sharedMesh;
        if(source.vertexCount!=7244 || source.subMeshCount!=1 || source.GetIndexCount(0)!=4504*3)
            throw new InvalidDataException("Confira a malha original dos semáforos.");
        using var data=MeshUtility.AcquireReadOnlyMeshData(source);
        using var positions=new NativeArray<Vector3>(source.vertexCount,Allocator.TempJob);
        using var directions=new NativeArray<Vector3>(source.vertexCount,Allocator.TempJob);
        using var c=new NativeArray<Color32>(source.vertexCount,Allocator.TempJob);
        using var ids=new NativeArray<int>((int)source.GetIndexCount(0),Allocator.TempJob);
        var v=positions;
        var n=directions;
        data[0].GetVertices(v);data[0].GetNormals(n);data[0].GetColors(c);data[0].GetIndices(ids,0);
        int[] count=new int[Crossings.Length];
        var reverseFace=new bool[v.Length];
        var lights=new PecasSolana();
        var idsByLight=Crossings.Select(s=>lights.Add("Semáforo",Ground(s.to))).ToArray();
        for(int i=0;i<v.Length;i++)
        {
            var p=new Vector2(v[i].x,-v[i].y);
            for(int j=0;j<Crossings.Length;j++)
            {
                var row=Crossings[j];
                var q=p-row.from;
                // O pé tem Ø 50 cm. A parte suspensa inclui placa, letras e as duas caixas.
                if(q.sqrMagnitude>.28f*.28f && (v[i].z<24 || Abs(q.x)>6.61f || Abs(q.y)>.59f))continue;
                lights.Mark(i,idsByLight[j]);
                count[j]++;
                if(row.degrees!=0)
                {
                    q=new Vector2(q.y,-q.x);
                    n[i]=new Vector3(-n[i].y,n[i].x,n[i].z);
                }
                // Duas aproximações, uma caixa para cada faixa. Nos dois postes
                // em uso, a extremidade do braço e o tirante acompanham as
                // caixas; o pé e a placa conservam o pivô original da peça.
                if((j==2 || j==3) && v[i].z>24)
                {
                    bool civic=j==3;
                    float alcance=-(civic?q.x:q.y);
                    if(alcance>3.38f)
                    {
                        bool perto=alcance<5.05f;
                        float eixo=civic?113.49f:46.49f;
                        float lateral=(civic?row.to.x:row.to.y)-eixo+(perto?-1.81f:1.81f);
                        float deslocamento=(perto?3.90f:6.20f)-lateral;
                        float frente=civic?-q.y:q.x;
                        // A lente e a viseira do verso eram um segundo verde
                        // voltado à contramão. Conservar a carcaça e o suporte.
                        bool lente=c[i].r==0x51 || c[i].r==0xaa || c[i].r==0xb1;
                        bool viseira=c[i].r==0x30 && Abs(frente)>.30f;
                        reverseFace[i]=(lente || viseira) && (perto?frente<0:frente>0);
                        if(civic)q.x+=deslocamento;
                        else q.y+=deslocamento;
                    }
                }
                p=row.to+q;
                v[i]=new Vector3(p.x,-p.y,v[i].z);
                break;
            }
        }
        if(!count.SequenceEqual(new[]{1600,1674,1680,1642}))
            throw new InvalidDataException("Ilhas dos semáforos: "+string.Join(",",count));
        var mesh=new Mesh{name=Signals};
        var faces=new System.Collections.Generic.List<int>(ids.Length);
        for(int i=0;i<ids.Length;i+=3)
        {
            if(reverseFace[ids[i]] || reverseFace[ids[i+1]] || reverseFace[ids[i+2]])continue;
            faces.Add(ids[i]);faces.Add(ids[i+1]);faces.Add(ids[i+2]);
        }
        mesh.SetVertices(v);mesh.SetNormals(n);mesh.SetColors(c);mesh.SetIndices(faces,MeshTopology.Triangles,0);
        // As grelhas da avenida compartilham o lote dos semáforos no FBX.
        foreach(float x in new[]{109.53f,117.56f})
        foreach(float z in new[]{-67,-58,-51,-39,-26,-12,5,18,32})
        {
            int item=lights.Add("Grelha",new Vector3(x,20.028f,z));
            for(int i=0;i<v.Length;i++)
                if(v[i].z<20.1f && Abs(v[i].x-x)<.34f && Abs(-v[i].y-z)<.68f)
                    lights.Mark(i,item);
        }
        lights.Export(ctx,mesh,true);
        mesh.UploadMeshData(true);
        ctx.AddObjectToAsset(Signals,mesh);
    }

    // Uma superfície de revolução com perfil de diâmetro variável.
    void Ring(Vector3 p,Vector3 axis,float r,float top,float h,Color tint,bool cap=false,int steps=10)
    {
        var u=Abs(axis.y)>.5f?X:Up;
        var v=Vector3.Cross(axis,u);
        Vector3 Radial(int i)=>u*Cos(2*PI*i/steps)+v*Sin(2*PI*i/steps);
        for(int i=0;i<steps;i++)
        {
            var a=Radial(i);var b=Radial(i+1);
            var n=axis*((r-top)/h);
            var end=p+axis*h;
            Quad(stone,points.Count);
            V(p+a*r,a+n,tint*.89f);V(p+b*r,b+n,tint*.89f);
            V(end+a*top,a+n,tint);V(end+b*top,b+n,tint);
            if(!cap)continue;
            stone.Add(points.Count);stone.Add(points.Count+1);stone.Add(points.Count+2);
            V(end,axis,tint);V(end+a*top,axis,tint);V(end+b*top,axis,tint);
        }
    }

    void Hydrant(Vector3 p)
    {
        Ring(p,Up,.262f,.24f,.11f,Bronze,true);
        Ring(p+Up*.09f,Up,.179f,.16f,.63f,PaintRed);
        Ring(p+Up*.17f,Up,.202f,.193f,.055f,Yellow,true);
        foreach(var dir in new[]{X,-X,Z})
        {
            var q=p+Up*.51f+dir*.128f;
            Ring(q,dir,.102f,.102f,.114f,PaintRed);
            Ring(q+dir*.107f,dir,.116f,.098f,.055f,Cream,true);
            Ring(q+dir*.16f,dir,.045f,.045f,.041f,Bronze,true,6);
        }
        Ring(p+Up*.68f,Up,.203f,.204f,.065f,Yellow,true);
        Ring(p+Up*.745f,Up,.186f,.153f,.083f,PaintRed);
        Ring(p+Up*.828f,Up,.153f,.076f,.083f,PaintRed,true);
        Ring(p+Up*.91f,Up,.056f,.056f,.066f,Bronze,true,6);
    }

    void Lantern(Vector3 p)
    {
        Ring(p,Up,.19f,.135f,.36f,Teal,true);
        Ring(p+Up*.34f,Up,.095f,.072f,2.71f,Bronze);
        Ring(p+Up*2.91f,Up,.095f,.247f,.175f,Teal,true,8);
        Ring(p+Up*3.08f,Up,.228f,.232f,.54f,Cream,true,8);
        for(int i=0;i<4;i++)Box(p+Up*3.08f+Axis(i*PI/2)*.23f,.04f,.55f,.04f,Bronze);
        Ring(p+Up*3.61f,Up,.293f,.248f,.066f,Yellow,true,8);
        Ring(p+Up*3.675f,Up,.245f,.053f,.161f,Teal,true,8);
    }

    void Basket(Vector3 p)
    {
        Ring(p,Up,.34f,.36f,.85f,Teal,true,12);
        for(int i=0;i<12;i++)Box(p+Axis(i*PI/6)*.342f+Up*.13f,.035f,.61f,.035f,Bronze);
        Ring(p+Up*.83f,Up,.39f,.34f,.094f,Yellow,true,12);
        Ring(p+Up*.92f,Up,.246f,.24f,.01f,Bronze,true,12);
    }

    void Seat(Vector3 p,Vector3 face)
    {
        var side=Vector3.Cross(Up,face);
        void Slat(Vector3 at,float w,float h,float d,Color c)
        {
            if(face.x==0)Box(at,w,h,d,c);
            else Box(at,d,h,w,c);
        }
        for(int j=-1;j<=1;j++)
        {
            Slat(p+Up*.423f+face*(j*.184f),2.27f,.08f,.169f,j==0?Wood:Wood*1.09f);
            Slat(p+Up*(.74f+j*.153f)-face*(.264f+j*.027f),2.27f,.135f,.063f,j==1?Wood*1.11f:Wood);
        }
        foreach(int sign in new[]{-1,1})
        {
            var q=p+side*(.87f*sign);
            Slat(q,.14f,.39f,.32f,Teal);
            Slat(q+Up*.36f,.114f,.065f,.571f,Bronze);
            Slat(q-face*.332f+Up*.39f,.09f,.54f,.091f,Bronze);
            Slat(q+face*.179f+Up*.467f,.075f,.18f,.075f,Teal);
            Slat(q-face*.035f+Up*.644f,.094f,.064f,.52f,Teal);
        }
    }

    // A posição do canteiro segue a própria linha do arquivo de palmeiras.
    static float[] PalmRows()=>File.ReadLines(Folder+"Coqueiros.solanapalmas")
        .Where(line=>line.StartsWith("10 A 169.900 ",StringComparison.Ordinal))
        .Select(line=>float.Parse(line.Split(' ')[4],System.Globalization.CultureInfo.InvariantCulture)).ToArray();

    void PalmBed(Vector3 p)
    {
        Box(p,2.12f,.108f,4.53f,Hue(0x68413c));
        foreach(int sign in new[]{-1,1})
        {
            Box(p+Z*(2.285f*sign),2.24f,.17f,.108f,Cream);
            Box(p+X*(1.07f*sign),.11f,.17f,4.48f,Cream);
        }
    }
    // Cada setor usa dois submateriais existentes (alvenaria e copas).
    enum Item { Tree, Seat, Bin, Hydrant, Light, Palm, Drain, Table, Parasol, MenuBoard, Bicycle }
    readonly struct Fixture
    {
        public readonly Item kind;
        public readonly Vector3 p,face;
        public readonly float height,radius;
        public readonly char style;
        public Fixture(Item k,float x,float z,Vector3 facing=default,float h=0,float r=0,char leaf='F')
        {
            kind=k;p=new Vector3(x,20.018f,z);face=facing;height=h;radius=r;style=leaf;
        }
        public Vector3 Size=>kind switch
        {
            Item.Palm=>new Vector3(.55f,6,.55f),
            Item.Tree=>new Vector3(.44f,4.6f,.44f),
            Item.Light=>new Vector3(.28f,3.12f,.28f),
            Item.Bin=>new Vector3(.65f,.91f,.65f),
            Item.Hydrant=>new Vector3(.48f,.95f,.48f),
            Item.Seat=>face.x==0?new Vector3(2.26f,.96f,.64f):new Vector3(.64f,.96f,2.26f),
            Item.Bicycle=>face.x==0?new Vector3(.61f,1.14f,1.86f):new Vector3(1.86f,1.14f,.61f),
            Item.MenuBoard=>face.x==0?new Vector3(.96f,1.31f,.78f):new Vector3(.78f,1.31f,.96f),
            Item.Table or Item.Parasol=>new Vector3(1.1f,.86f,1.1f),
            _=>Vector3.zero
        };
    }

    static System.Collections.Generic.IEnumerable<Fixture> Fixtures(bool east)
    {
        Fixture Shade(float x,float z,float h,float r,char style='F')=>new Fixture(Item.Tree,x,z,default,h,r,style);
        // O eixo da mesa une os encostos. Deixar a aproximação pelo outro eixo.
        Fixture Table(float x,float z,Vector3 axis,bool umbrella=false,char service='S')=>
            new Fixture(umbrella?Item.Parasol:Item.Table,x,z,axis,leaf:service);
        if(east)
        {
            // Balcões sob os toldos do Cafe Luna e do Coffee. A faixa dianteira
            // do café sul é curta, por isso as cadeiras acompanham a fachada.
            yield return Table(71.85f,-120.01f,X,service:'C');
            yield return Table(80.42f,-120.01f,X,service:'C');
            yield return Table(89.35f,79.29f,X,service:'C');
            yield return new Fixture(Item.MenuBoard,98.07f,79.42f,-Z);
            // A avenida tem dois lados. Alternar vitrines e lugares de espera.
            yield return new Fixture(Item.Bicycle,169.96f,19.3f,Z);
            yield return new Fixture(Item.Bicycle,169.96f,-6.7f,Z);
            yield return new Fixture(Item.MenuBoard,167.62f,-30.7f,X);
            yield return new Fixture(Item.Bicycle,185.07f,68,Z);
            yield return new Fixture(Item.Bin,184.97f,-21);
            yield return new Fixture(Item.Seat,184.96f,-80,-X);
            yield return new Fixture(Item.Seat,184.96f,18,-X);
            yield return new Fixture(Item.Bicycle,227.98f,-57,Z);
            yield return new Fixture(Item.Bin,228.17f,26);
            yield return new Fixture(Item.Bicycle,133.04f,-83,Z);
            foreach(float z in PalmRows())yield return new Fixture(Item.Palm,169.9f,z);
            foreach(float z in new[]{-91,-64,-30,4,32,65,87})
                yield return new Fixture(Item.Drain,174.62f,z);
            foreach(float z in new[]{-77,-29,31,71.8f})yield return new Fixture(Item.Hydrant,170.73f,z);
            foreach(float z in new[]{-87,-5,86})yield return new Fixture(Item.Bin,170.41f,z);
            foreach(float z in new[]{-74,-19,29,74})yield return new Fixture(Item.Seat,169.94f,z,-X);
            foreach(float z in new[]{-70,-55,-26,-9,12,30})yield return Shade(147.04f,z,7.46f,2.27f);
            yield return Shade(144.6f,-94,8.8f,3.4f,'J');
            yield return Shade(136.89f,-79.74f,8.37f,3.13f);
            yield return Shade(128,37,7.56f,2.1f);
            yield return Shade(139.15f,37,7.26f,2.2f,'V');
            yield return Shade(118.6f,69.7f,7.2f,1.85f);
            yield return Shade(130,77.45f,7.6f,2.1f);
            yield return Shade(96,77.39f,8.3f,2.21f,'J');
            yield return Shade(76,71.85f,7.86f,2.38f);
            yield return new Fixture(Item.Bicycle,76.25f,54.9f,X);
            yield return new Fixture(Item.Hydrant,118.61f,53.49f);
            yield return new Fixture(Item.Hydrant,136.3f,-51.98f);
            yield return new Fixture(Item.Drain,132,49.91f,X);
            yield return new Fixture(Item.Drain,104,49.91f,X);
            yield break;
        }
        // Praça do cais. A primeira linha de bancos olha para o rio.
        yield return Shade(48.15f,75.7f,8.53f,2.84f,'J');
        yield return Shade(60.6f,75.84f,8.9f,3.33f);
        yield return Shade(60.25f,66.77f,7.17f,2.16f,'V');
        yield return Shade(49.88f,66.98f,7.49f,2.21f);
        yield return new Fixture(Item.Seat,46.33f,72.36f,-X);
        yield return new Fixture(Item.Seat,58.48f,72.41f,-X);
        yield return new Fixture(Item.Seat,57.41f,67.45f,Z);
        yield return new Fixture(Item.Light,48.38f,71.59f);
        yield return new Fixture(Item.Light,56.06f,73.96f);
        yield return new Fixture(Item.Light,63.17f,70.36f);
        yield return new Fixture(Item.Bin,44.68f,69.62f);
        yield return new Fixture(Item.Bin,63.86f,65.79f);
        // A praça do cinema deixa livres o eixo da Prefeitura e a bilheteria.
        yield return Shade(100.65f,-71.1f,7.92f,2.53f,'J');
        yield return Shade(97.86f,-56.76f,7.46f,2.33f);
        yield return new Fixture(Item.Seat,99.67f,-67.44f,Z);
        yield return new Fixture(Item.Seat,99.67f,-59.98f,-Z);
        yield return new Fixture(Item.Light,95.54f,-67.48f);
        yield return new Fixture(Item.Light,95.54f,-59.95f);
        yield return new Fixture(Item.Light,120.55f,-57.85f);
        yield return new Fixture(Item.Seat,120.55f,-62.02f,X);
        yield return new Fixture(Item.Bin,101.61f,-67.49f);
        yield return new Fixture(Item.Hydrant,105.73f,-72.8f);
        // A fila do cinema, a parada da praça e a bilheteria têm frentes separadas.
        yield return new Fixture(Item.MenuBoard,126.13f,-64.96f,-X);
        yield return new Fixture(Item.Bicycle,104.91f,-65.18f,Z);
        yield return new Fixture(Item.Bin,96.34f,-54.03f);
        // Entrada do clube, arquibancada e jardim do cais.
        yield return new Fixture(Item.Bicycle,58.26f,21.07f,X);
        yield return new Fixture(Item.Bicycle,74.32f,-82.71f,X);
        yield return new Fixture(Item.Bin,49.32f,-82.54f);
        yield return new Fixture(Item.Bin,76.29f,-82.62f);
        yield return new Fixture(Item.Seat,76.36f,-62.09f,-Z);
        // Soda 99 mantém a porta central e o corredor entre as lojas.
        yield return Table(71.59f,-1.39f,Z,true);
        yield return Table(81.72f,-7.96f,Z);
        yield return Table(81.72f,-3.77f,Z);
        yield return new Fixture(Item.MenuBoard,73.66f,-6.92f,-X);
        // Entre os dois apoios da fachada, longe da plataforma de defesa.
        yield return new Fixture(Item.Bicycle,99.16f,32.33f,X);
        yield return new Fixture(Item.Bin,81.97f,39.31f);
        yield return new Fixture(Item.Seat,101.13f,38.34f,Z);
        // Palms Records, Pizza Club e Stardust.
        yield return Table(124.09f,14.31f,Z,service:'P');
        yield return Table(124.09f,18.06f,Z);
        yield return new Fixture(Item.MenuBoard,127.16f,12.22f,-X);
        yield return new Fixture(Item.Bicycle,124.11f,26.65f,Z);
        yield return Table(124.26f,-31.35f,Z,service:'C');
        yield return Table(124.26f,-27.60f,Z,service:'D');
        yield return new Fixture(Item.MenuBoard,127.18f,-29.49f,-X);
        // Pequenos recuos comerciais sem invadir a frente da Tapes nem do Arcade.
        yield return Shade(99.25f,-8.14f,7.28f,2.19f);
        yield return Shade(100.06f,-.34f,7.62f,2.33f,'V');
        yield return new Fixture(Item.Seat,101.44f,-5.02f,Z);
        yield return new Fixture(Item.Bin,106.52f,-1.34f);
        yield return new Fixture(Item.Hydrant,106.77f,4.64f);
        yield return new Fixture(Item.Drain,110.06f,6.64f);
        yield return new Fixture(Item.Drain,110.06f,-24.6f);
        yield return new Fixture(Item.Drain,59.34f,-31.62f);
        yield return new Fixture(Item.Hydrant,61.43f,-8.45f);
        yield return new Fixture(Item.Bin,68.93f,-11.42f);
        yield return Shade(65.32f,-8.11f,6.7f,2.13f);
        yield return Shade(75.38f,-73.81f,8,2.32f);
        yield return Shade(75.48f,-56.68f,8.92f,2.42f,'V');
        yield return new Fixture(Item.Light,77.9f,-65.27f);
    }

    // A borda dos gramados usa as mesmas reservas do mobiliário e das
    // árvores, inclusive nos lotes cenográficos sem colisão.
    internal static System.Collections.Generic.IEnumerable<Rect> GardenObstacles()
    {
        foreach(var part in Fixtures(false).Concat(Fixtures(true)))
        {
            if(part.kind==Item.Drain || part.kind==Item.Palm)continue;
            var size=new Vector2(part.Size.x,part.Size.z);
            if(part.kind==Item.Tree)size=Vector2.one*(part.radius*.2f);
            yield return new Rect(new Vector2(part.p.x,part.p.z)-size*.5f,size);
        }
    }

    void Streets(bool east)
    {
        rand=new System.Random(east?35714:8466);
        foreach(var part in Fixtures(east))
        {
            Vector3 p=part.p;
            int first=points.Count;
            switch(part.kind)
            {
                case Item.Table:
                case Item.Parasol:Terrace(p,part.face,part.kind==Item.Parasol,part.style);continue;
                case Item.MenuBoard:Specials(p,part.face);break;
                case Item.Bicycle:Cycle(p,part.face);break;
                case Item.Tree:Tree(part.style,p,part.height,part.radius);break;
                case Item.Palm:PalmBed(p);break;
                case Item.Seat:Seat(p,part.face);break;
                case Item.Bin:Basket(p);break;
                case Item.Hydrant:Hydrant(p);break;
                case Item.Light:Lantern(p);break;
                case Item.Drain:
                    var a=part.face==X?X:Z;
                    var b=Vector3.Cross(Up,a);
                    p.y=20.096f;
                    Panel(p,a*.53f,b*.182f,Up,Bronze);
                    for(int i=-5;i<=5;i++)Panel(p+Up*.006f+a*(i*.091f),a*.018f,b*.16f,Up,Hue(0x937b6e));
                    break;
            }
            string label=part.kind switch
            {
                Item.MenuBoard=>"Cavalete",Item.Bicycle=>"Bicicleta",Item.Tree=>"Árvore",
                Item.Palm=>"Borda de canteiro",Item.Seat=>"Banco",Item.Bin=>"Lixeira",
                Item.Hydrant=>"Hidrante",Item.Light=>"Luminária",Item.Drain=>"Grelha",
                _=>throw new InvalidDataException(part.kind.ToString())
            };
            pieces.Range(first,points.Count,label,p);
        }
    }

    static void StreetColliders(Transform solana,Mesh mesh,Mesh banners)
    {
        var flag=solana.Find("Distrito/"+Banners).GetComponent<MeshFilter>();
        Undo.RecordObject(flag,"Recuar flâmula do Mirage");
        flag.sharedMesh=banners;
        PrefabUtility.RecordPrefabInstancePropertyModifications(flag);
        var mast=solana.Find("Colisao do bairro").GetComponentsInChildren<Collider>()
            .Single(c=>c.name=="Flamula" && c.bounds.center.x>40);
        Undo.RecordObject(mast.transform,"Alinhar flâmula");
        var shift=Ground(MirageBanner)-mast.bounds.center;
        mast.transform.position+=new Vector3(shift.x,0,shift.z);
        var f=solana.Find("Distrito/"+Signals).GetComponent<MeshFilter>();
        Undo.RecordObject(f,"Orientar semáforos");
        f.sharedMesh=mesh;
        PrefabUtility.RecordPrefabInstancePropertyModifications(f);
        var posts=solana.Find("Colisao do bairro").GetComponentsInChildren<Collider>()
            .Where(c=>c.name=="Semaforo").ToArray();
        foreach(var s in Crossings)
        {
            var c=posts.Single(t=>{
                var p=new Vector2(t.bounds.center.x,t.bounds.center.z);
                return (p-s.from).magnitude<.08f || (p-s.to).magnitude<.08f
                    || (s.from.x==108 && (p-new Vector2(108,52.25f)).magnitude<.08f);
            });
            var delta=Ground(s.to)-c.bounds.center;
            Undo.RecordObject(c.transform,"Alinhar coluna à sinalização");
            c.transform.position+=new Vector3(delta.x,0,delta.z);
        }
        var root=solana.Find(Props);
        if(!root)
        {
            root=new GameObject(Props).transform;
            root.SetParent(solana,false);
            Undo.RegisterCreatedObjectUndo(root.gameObject,"Volumes da praça");
        }
        var previous=root.GetComponents<BoxCollider>();
        int i=0;
        void Volume(Vector3 p,Vector3 size)
        {
            var c=i<previous.Length?previous[i]:Undo.AddComponent<BoxCollider>(root.gameObject);
            i++;
            Undo.RecordObject(c,"Ajustar mobiliário");
            c.center=root.InverseTransformPoint(p+Up*(size.y*.5f));
            c.size=size;
        }
        foreach(var part in Fixtures(false).Concat(Fixtures(true)))
        {
            // Os arredores além das barreiras são apenas cenográficos.
            if(part.p.x>129 && part.kind!=Item.Palm)continue;
            if(part.Size!=Vector3.zero)Volume(part.p,part.Size);
            if(part.kind==Item.Table || part.kind==Item.Parasol)
            {
                foreach(int side in new[]{-1,1})
                    Volume(part.p+part.face*(side*.94f),new Vector3(.55f,.97f,.54f));
                if(part.kind==Item.Parasol)
                {
                    Volume(part.p+Up*.86f,new Vector3(.08f,ParasolTip-.86f,.08f));
                    // A câmera também precisa enxergar a cobertura acima das cadeiras.
                    Volume(part.p+Up*(ParasolRim-.12f),new Vector3(2.62f,.56f,2.62f));
                }
            }
            if(part.kind==Item.Palm)Volume(part.p,new Vector3(2.24f,.16f,4.59f));
        }
        // 18 Pacific Transit. O letreiro transversal ocultava a personagem na
        // aproximação das máquinas. Os pilares por si só não cobrem o vão.
        Volume(new Vector3(92.05f,23.022f,-66.965f),new Vector3(4.22f,.86f,.65f));
        Volume(new Vector3(92.05f,23.79f,-59.84f),new Vector3(4.39f,.89f,15.43f));
        Volume(new Vector3(94.22f,24f,-59.84f),new Vector3(.61f,1.14f,11.76f));
        for(;i<previous.Length;i++)Undo.DestroyObjectImmediate(previous[i]);
        Physics.SyncTransforms();
    }
}
