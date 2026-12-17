using System;
using System.Linq;
using System.IO;
using System.Collections.Generic;
using Unity.Collections;
using UnityEditor;
using UnityEditor.AssetImporters;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;

// Recompõe as cabeceiras e as entradas de veículos. As malhas de origem
// continuam editáveis. Não há geração de geometria durante a partida.
[ScriptedImporter(9,"solanavia")]
public sealed class TravessiaSolana : ScriptedImporter
{
    const string Folder="Assets/Mapas/Solana/", Road=Folder+"Vias.asset", City=Folder+"Solana.fbx";
    const string Bridge="02 Viaduto do Sol", Solid="COL Viaduto";
    const string PathMenu="Tools/ExoBeast/Solana/Aplicar travessia";
    const float West=-5.8546f, East=45.567f;
    const float Asphalt=20.06f;
    readonly List<Vector3> vs=new List<Vector3>(), ns=new List<Vector3>();
    readonly List<Vector2> uv=new List<Vector2>();
    readonly List<Color32> cs=new List<Color32>();
    readonly List<int> ids=new List<int>();
    bool local, collision;
    float radius;
    static Vector3 Fbx(Vector3 v)=>new Vector3(v.x,-v.z,v.y);
    static Vector3 World(Vector3 v)=>new Vector3(v.x,v.z,-v.y);
    static Color32 RGB(int v)=>new Color32((byte)(v>>16),(byte)(v>>8),(byte)v,255);
    static Vector3 P(float x,float z,float y=Asphalt)=>new Vector3(x,y,z);
    const int Tar=0x494961, Cream=0xf5debc, Lip=0xd9c7ae, Shade=0x9b8080;
    const int Honey=0xe5a14f, Brass=0xba7852;
    static readonly Vector2 Paver=new Vector2(1,1), Paint=new Vector2(2,0);

    // O traçado, o rebaixo e a pintura vêm de Vias. Deslocar ambos os
    // lados 50 cm junto à guia e manter as divisas dos lotes em seu lugar.
    // O recuo das vagas, o centro das vias e o tamanho dos edifícios não mudam.
    const float Extra=.50f;
    const string CityRoad="Leito urbano";
    static readonly string[] Sectors={
        Bridge,Solid,"Asfalto -1 0","Pista -1 0","Asfalto 0 0","Pista 0 0",
        "Asfalto -1 -1","Pista -1 -1","Asfalto -1 -2","Pista -1 -2",
        "Asfalto -1 -3","Pista -1 -3","Asfalto -2 0","Pista -2 0","Asfalto -3 0","Pista -3 0",
        "Vias","Passeio 1 -1","Asfalto 1 0","Passeio 1 0","Asfalto 1 1","Passeio 1 1",
        "Asfalto 1 -2","Passeio 1 -2","Asfalto 2 1","Passeio 2 1","Asfalto 2 -1",
        "Passeio 2 -1","Asfalto 2 0","Passeio 2 0"
    };

    static float Shift(float d)
    {
        float a=Abs(d);
        // Filetes centrais, faixa de rolamento, guia rígida e calçada.
        return Sign(d)*Extra*InverseLerp(.16f,3.10f,a)*(1-InverseLerp(3.57f,5.83f,a));
    }

    static Vector3 Section(Vector3 p)
    {
        float x=p.x,z=p.z;
        if(x>150 || z>60 || z< -104 && x>0)return p;
        Vector3 Bend(float cx,float cz,float r)
        {
            var delta=new Vector3(x-cx,0,z-cz);
            return p+delta.normalized*(Shift(delta.magnitude-r)*InverseLerp(0,1.18f,delta.magnitude));
        }
        // Nas curvas, deslocar radialmente em torno do centro do arco.
        if(x<0 && z< -40)
        {
            if(x>=-25.13f && z<=-43.46f)return Bend(-25.13f,-43.46f,4.88f);
            if(x<=-53.34f && z>=-53.22f)return Bend(-53.34f,-53.22f,4.88f);
            if(x<=-53.34f)p.x+=Shift(x+58.22f);
            else if(x>=-25.13f)p.x+=Shift(x+20.25f);
            else p.z+=Shift(z+48.34f);
            return p;
        }
        if(x< -40)
        {
            if(x>=-54.47f && z>=28.22f)return Bend(-54.47f,28.22f,4.88f);
            if(x<=-44.71f && z<=14.10f)return Bend(-44.71f,14.10f,4.88f);
            if(x<=-54.47f)p.z+=Shift(z-33.1f);
            else if(x>=-44.71f)p.z+=Shift(z-9.22f);
            else p.x+=Shift(x+49.59f);
            return p;
        }
        if(x<45.567f)
        {
            if(z<9.22f)p.x+=Shift(x+20.25f);
            p.z+=Shift(z-9.22f);
            return p;
        }
        if(x<=60.83f && z<=-39.89f)return Bend(60.83f,-39.89f,4.88f);
        if(x>=66.324f && x<80 && z<=14.116f && z>0)return Bend(66.324f,14.116f,4.906f);
        if(x<=76.136f && z>=41.584f)return Bend(76.136f,41.584f,4.906f);
        if(x<66.324f && z<=9.21f)p.x+=Shift(x-55.95f);
        if(x<80 && z>=14.116f && z<=41.584f)p.x+=Shift(x-71.23f);
        if(z<=-44.77f)p.x+=Shift(x-85.28f)*(1-InverseLerp(88,101,-z));
        if(z<=46.49f)p.x+=Shift(x-113.49f);
        if(x<=66.324f)p.z+=Shift(z-9.21f);
        // Transição progressiva nas extensões cenográficas além das barreiras.
        if(x>=60.83f)p.z+=Shift(z+44.77f)*(1-InverseLerp(130,150,x));
        if(x>=76.136f)p.z+=Shift(z-46.49f)*(1-InverseLerp(130,150,x));
        return p;
    }

    // No FBX de origem as barras de retenção estão na pista de saída.
    // Transladar sem espelhar as faces. Cada barra ocupa 2,81 m e tem
    // recuo de 10,5 cm em relação ao eixo, antes de ampliar a seção.
    static readonly Vector2[] Junctions={
        new(55.95f,9.21f), new(85.28f,-44.77f), new(113.49f,-44.77f), new(113.49f,46.49f)
    };
    static Vector3 StopLine(Vector3 p)
    {
        foreach(var j in Junctions)
        {
            float x=p.x-j.x,z=p.z-j.y;
            if(Abs(Abs(z)-7.31f)<.12f && Abs(x)<3)p.x-=Sign(z)*3.02f;
            if(Abs(Abs(x)-7.31f)<.12f && Abs(z)<3)p.z+=Sign(x)*3.02f;
        }
        return p;
    }

    // O setor urbano antigo usava uma sequência de FBXs com colisão duplicada
    // nas curvas. A própria superfície asfaltada define agora a área Path.
    void CollectAsphalt(List<Vector3> pavement,List<int> indices)
    {
        for(int j=0;j<ids.Count;j+=3)
        {
            int a=ids[j],b=ids[j+1],c=ids[j+2];
            var center=(vs[a]+vs[b]+vs[c])/3;
            if(center.x>135 || center.z>60 || center.z< -93)continue;
            if(uv[a].x!=0 || uv[b].x!=0 || uv[c].x!=0)continue;
            if(Abs(vs[a].y-Asphalt)>.001f || Abs(vs[b].y-Asphalt)>.001f || Abs(vs[c].y-Asphalt)>.001f)continue;
            for(int k=0;k<3;k++)
            {
                indices.Add(pavement.Count);
                pavement.Add(vs[ids[j+k]]+Vector3.up*.02f);
            }
        }
    }

    public override void OnImportAsset(AssetImportContext ctx)
    {
        ctx.DependsOnArtifact(Road);
        ctx.DependsOnArtifact(City);
        radius=float.Parse(File.ReadAllText(ctx.assetPath).Trim(),System.Globalization.CultureInfo.InvariantCulture);
        if(!(radius>=1f && radius<=1.55f)) throw new InvalidDataException("Raio da esquina fora dos limites do passeio.");
        var source=new TextAsset(File.ReadAllText(ctx.assetPath)){name="RiverDrive"};
        ctx.AddObjectToAsset("perfil",source);
        ctx.SetMainObject(source);
        var roads=AssetDatabase.LoadAllAssetsAtPath(Road).OfType<Mesh>().ToDictionary(m=>m.name);
        var city=AssetDatabase.LoadAssetAtPath<GameObject>(City).GetComponentsInChildren<MeshFilter>(true);
        var pavement=new List<Vector3>();
        var indices=new List<int>();
        foreach(var name in Sectors)
        {
            local=name==Bridge || name==Solid;
            collision=IsCollider(name);
            var src=local ? city.Single(f=>f.name==name).sharedMesh : roads[name];
            vs.Clear(); ns.Clear(); ids.Clear(); cs.Clear(); uv.Clear();
            Copy(src,name);
            if(local) Wings();
            if(name==Solid || name=="Asfalto 0 0") Walks();
            if(!local && !AccessOnly(name))
            {
                if(name=="Asfalto 1 0") CityLip();
                else Junction(name.Contains("-"));
            }
            for(int i=0;i<vs.Count;i++)
            {
                var p=local ? World(vs[i]) : vs[i];
                // Preservar o vão, pilares e guarda-corpos do viaduto.
                if(local && (p.y<19.80f || p.y>20.20f))continue;
                if(!local && !collision && cs[i].Equals(RGB(0xeddfcc)) && Abs(p.y-20.078f)<.001f)
                    p=StopLine(p);
                vs[i]=local ? Fbx(Section(p)) : Section(p);
            }
            if(!local && !collision && (name=="Vias" || name.StartsWith("Asfalto 1 ") || name.StartsWith("Asfalto 2 ")))
                CollectAsphalt(pavement,indices);
            var mesh=new Mesh{name=name};
            if(vs.Count>=65535) mesh.indexFormat=IndexFormat.UInt32;
            mesh.SetVertices(vs);
            if(!collision){mesh.SetNormals(ns);mesh.SetColors(cs);mesh.SetUVs(0,uv);}
            mesh.SetTriangles(ids,0,true);
            if(!collision)mesh.UploadMeshData(true);
            ctx.AddObjectToAsset(name,mesh);
        }
        if(indices.Count==0)throw new InvalidDataException(CityRoad);
        var path=new Mesh{name=CityRoad};
        path.SetVertices(pavement);
        path.SetTriangles(indices,0);
        ctx.AddObjectToAsset(CityRoad,path);
    }

    static bool IsCollider(string name)=>name==Solid || name.StartsWith("Pista") || name.StartsWith("Passeio");
    static bool AccessOnly(string name)=>name!=Bridge && name!=Solid && name!="Asfalto -1 0" && name!="Pista -1 0" &&
        name!="Asfalto 0 0" && name!="Pista 0 0" && name!="Asfalto 1 0";

    // Comprima somente o desnível acima do asfalto. Conservar as saias,
    // as juntas e a ordem das superfícies e usar o mesmo perfil no PhysX.
    static float Ramp(Vector3 p)
    {
        float edge=10;
        if(p.x>107.4f && p.x<110.24f)
            edge=Min(Abs(p.z-15)-2.5f,Abs(p.z+37.12f)-1.61f);
        else if(p.x>59.19f && p.x<61.97f)edge=Abs(p.z+22.42f)-2.5f;
        else if(p.z>49.76f && p.z<52.54f)edge=Abs(p.x-124.7f)-1.76f;
        return SmoothStep(1,0,InverseLerp(-.18f,1.36f,edge));
    }

    int V(Vector3 p,Vector3 n,Color32 c,Vector2 type)
    {
        vs.Add(local?Fbx(p):p);
        if(!collision){ns.Add(local?Fbx(n):n);cs.Add(c);uv.Add(type);}
        return vs.Count-1;
    }

    void Copy(Mesh src,string name)
    {
        using var data=MeshUtility.AcquireReadOnlyMeshData(src);
        var m=data[0];
        using var v=new NativeArray<Vector3>(m.vertexCount,Allocator.Temp);
        using var n=new NativeArray<Vector3>(m.vertexCount,Allocator.Temp);
        using var c=new NativeArray<Color32>(m.vertexCount,Allocator.Temp);
        using var u=new NativeArray<Vector2>(m.vertexCount,Allocator.Temp);
        using var t=new NativeArray<int>((int)src.GetIndexCount(0),Allocator.Temp);
        m.GetVertices(v);m.GetIndices(t,0);
        if(!collision){m.GetNormals(n);m.GetColors(c);if(src.HasVertexAttribute(VertexAttribute.TexCoord0))m.GetUVs(0,u);}
        int[] remap=new int[v.Length];
        int removed=0;
        Vector3 At(int i)=>local?World(v[i]):v[i];
        for(int j=0;j<t.Length;j+=3)
        {
            Vector3 a=At(t[j]), b=At(t[j+1]), d=At(t[j+2]);
            Vector3 lo=Vector3.Min(a,Vector3.Min(b,d)),hi=Vector3.Max(a,Vector3.Max(b,d));
            bool cut;
            if(name=="Asfalto 2 -1")
            {
                // A via termina na travessia da Prefeitura. Remova as duas
                // linhas tracejadas que atravessavam o pátio de manobras.
                cut=lo.x>113.34f && hi.x<113.64f && hi.z< -55 && lo.z> -77 &&
                    lo.y>20.07f && hi.y<20.075f;
            }
            else if(AccessOnly(name))cut=false;
            else if(name==Bridge)
            {
                // Retira os ladrilhos sobrepostos, perfis compridos e antigas setas.
                var color=c[t[j]];
                bool tile=hi.y-lo.y<.0002f && (Abs(lo.y-19.908f)<.0002f||Abs(lo.y-20.048f)<.0002f);
                bool arrow=color.r==237 && color.g==121 && color.b==99;
                bool band=(color.r==106 || color.r==239) && lo.y>19.9085f && hi.y<20.060f && hi.x-lo.x>50;
                cut=tile||arrow||band;
            }
            else if(name==Solid)
                cut=hi.x-lo.x>50 && lo.y>19.89f && hi.y<20.05f && hi.y-lo.y<.001f && (hi.z<5.9f || lo.z>12.54f);
            else if(name=="Asfalto 1 0")
            {
                // A antiga tampa de 21 cm do setor fechava a avenida de lado a lado.
                cut=lo.x<45.78f && hi.x<47.14f && lo.z>5.87f && hi.z<12.55f && hi.y>20.16f;
            }
            else
            {
                bool paint=!collision && hi.y>20.064f && hi.y<20.08f;
                bool curb=hi.y>20.13f;
                bool throat=lo.x>=-23.581f && hi.x<=-16.919f && lo.z>=5.889f && hi.z<=6.101f;
                bool west=lo.x>=-28.864f && hi.x<=-23.579f;
                bool east=lo.x>=-16.921f && hi.x<=-11.238f;
                bool lateral=lo.x>=-23.581f && hi.x<=-16.919f && lo.z>.601f && hi.z<=5.891f;
                cut=throat || (curb && (lateral || (west||east) && lo.z>5.88f && hi.z<6.11f ||
                                     west && lo.z>12.33f && hi.z<12.56f));
                if(paint)cut=(lo.x>-28.864f && hi.x<-23.57f && lo.z>6 && hi.z<12.33f) ||
                    (lo.x>=-23.59f && hi.x<=-16.91f && lo.z>.601f && hi.z<5.9f) ||
                    (east && lo.z>6f && hi.z<6.5f);
            }
            if(cut){removed++;continue;}
            for(int k=0;k<3;k++)
            {
                int i=t[j+k];
                if(remap[i]==0)
                {
                    var p=At(i);
                    if(name=="Asfalto 1 0" && Abs(p.x-45.777f)<.001f && p.z>6 && p.z<12.35f)
                        p.x=East;
                    if(name=="Asfalto 0 0" || name=="Pista 0 0")
                    {
                        // A malha urbana termina em X=45,567 e seu eixo é Z=9,21.
                        if(Abs(p.x-45.57f)<.001f){p.x=East;p.z-=.01f;}
                        if(p.z<5.9f && p.y<19.98f && p.x>-11.25f)p.y=19.89f;
                    }
                    if((AccessOnly(name)||name=="Asfalto 1 0") && p.y>Asphalt)
                        p.y=Lerp(p.y,Asphalt,.87f*Ramp(p));
                    // Na entrada da Prefeitura, o recuo das vagas substitui a guia
                    // leste. O patamar oeste encontra a faixa de pedestres.
                    // Mesmos limites na geometria visível e no passeio físico.
                    if(name=="Asfalto 2 -1" || name=="Passeio 2 -1")
                    {
                        if(p.x>116.60f && p.x<119.56f && p.z> -75.9f && p.z< -53.9f)
                            p.y=Min(p.y,Asphalt);
                    }
                    else if(name=="Vias" || name=="Passeio 1 -1")
                    {
                        if(p.x>107.43f && p.x<110.38f && p.z> -76 && p.z< -71.35f)
                            p.y=Min(p.y,Asphalt+.006f);
                    }
                    remap[i]=V(p,local?World(n[i]):n[i],c[i],u[i])+1;
                }
                ids.Add(remap[i]-1);
            }
        }
        if((removed==0 && !AccessOnly(name)) || (name==Solid && removed!=4) || (name==Bridge && removed<1680))
            throw new InvalidDataException("Rever topologia de "+name+" no original. Removidos "+removed);
    }

    void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,int color,Vector2 type)
    {
        Vector3 n=Vector3.Cross(b-a,c-a);
        if(n.y<0){(b,d)=(d,b);n=Vector3.Cross(b-a,c-a);}
        n.Normalize();
        Color32 tint=RGB(color);
        int i=V(a,n,tint,type);V(b,n,tint,type);V(c,n,tint,type);V(d,n,tint,type);
        ids.Add(i);ids.Add(i+1);ids.Add(i+2);ids.Add(i);ids.Add(i+2);ids.Add(i+3);
    }
    void Flat(float x0,float x1,float z0,float z1,float y,int color,Vector2 type)=>
        Face(P(x0,z0,y),P(x0,z1,y),P(x1,z1,y),P(x1,z0,y),color,type);

    void CityLip()
    {
        foreach(int s in new[]{-1,1})
        {
            float z=9.21f+s*3.12f;
            Face(P(East,z,20.168f),P(East,z+s*.21f,20.168f),
                P(47.064f,z+s*.21f,20.168f),P(47.129f,z,20.168f),Lip,Paint);
        }
    }

    // As quinas da ligação em T usam o mesmo raio para asfalto, guia e colisão.
    // As bocas das faixas recebem meio-fio rebaixado e piso de alerta.
    void Curb(Vector3 a,Vector3 b,Vector3 u,Vector3 v,float h=20.156f,float k=20.156f)
    {
        Vector3 topA=a+Vector3.up*(h-Asphalt), topB=b+Vector3.up*(k-Asphalt);
        Vector3 rimA=topA+u*.21f,rimB=topB+v*.21f;
        if(h>Asphalt || k>Asphalt)Face(a,b,topB,topA,Shade,Paint);
        Face(topA,topB,rimB,rimA,Lip,Paint);
        Face(rimA,rimB,b+v*.21f-Vector3.up*.09f,a+u*.21f-Vector3.up*.09f,Shade,Paint);
    }
    void Ramp(Vector3 a,Vector3 b,Vector3 n,float first,float last)
    {
        Vector3 dir=(b-a).normalized;
        Vector3 p=a+dir*first,q=a+dir*last;
        var f=p-dir*.38f;var g=q+dir*.38f;
        Curb(a,f,n,n);Curb(f,p,n,n,20.156f,20.069f);
        Curb(p,q,n,n,20.069f,20.069f);
        Curb(q,g,n,n,20.069f,20.156f);Curb(g,b,n,n);
        // Chanfro do passeio, do topo da guia ao nível do terreno.
        Face(p+n*.21f+Vector3.up*.009f,q+n*.21f+Vector3.up*.009f,
             q+n*.94f-Vector3.up*.057f,p+n*.94f-Vector3.up*.057f,Honey,Paint);
        if(collision)return;
        for(int j=1;j<8;j++)
        {
            Vector3 x=Vector3.Lerp(p,q,j/8f)+Vector3.up*.012f;
            var y=x+n*.94f-Vector3.up*.066f;
            Face(x+n*.21f,y,y+dir*.019f,x+dir*.019f+n*.21f,Brass,Paint);
        }
    }

    void Corner(float sign)
    {
        float x=-20.25f+sign*3.12f,z=6.1f;
        var o=P(x+sign*radius,z-radius);
        var apex=P(x,z);
        Vector3 Rad(float a)=>new Vector3(-sign*Sin(a),0,Cos(a));
        for(int j=0;j<12;j++)
        {
            Vector3 u=Rad(j*PI/24),v=Rad((j+1)*PI/24);
            Vector3 a=o+u*radius,b=o+v*radius;
            Curb(a,b,-u,-v);
            int k=V(apex,Vector3.up,RGB(Tar),Vector2.zero);
            V(a,Vector3.up,RGB(Tar),Vector2.zero);V(b,Vector3.up,RGB(Tar),Vector2.zero);
            ids.Add(k);ids.Add(sign>0?k+1:k+2);ids.Add(sign>0?k+2:k+1);
        }
        Ramp(P(x,.6025f),P(x,z-radius),Vector3.right*sign,1.61f,3.39f);
    }
    void Junction(bool west)
    {
        if(!west)
        {
            Curb(P(-17.13f+radius,6.1f),P(-16.92f+62.49f/11,6.1f),Vector3.back,Vector3.back);
            if(!collision)Flat(-15.32f,-16.92f+62.49f/11,6.332f,6.408f,20.069f,Cream,Paint);
            return;
        }
        Flat(-23.37f,-17.13f,5.89f,6.10f,Asphalt,Tar,Vector2.zero);
        Corner(-1);Corner(1);
        Ramp(P(-28.8625f,6.1f),P(-23.37f-radius,6.1f),Vector3.back,1.08f,2.82f);
        Ramp(P(-28.8625f,12.34f),P(-23.58f,12.34f),Vector3.forward,1.08f,2.82f);
        if(collision)return;
        for(int j=0;j<8;j++)
        {
            float offset=-2.86f+j*.755f;
            Flat(-27.78f,-26.04f,9.22f+offset,9.645f+offset,20.077f,Cream,Paint);
            Flat(-20.25f+offset,-19.825f+offset,2.21f,3.99f,20.077f,Cream,Paint);
        }
        Flat(-28.52f,-28.34f,6.45f,9.12f,20.077f,Cream,Paint);
        Flat(-20.12f,-17.5f,1.54f,1.72f,20.077f,Cream,Paint);
    }

    // A plataforma sul exige a cota original no meio do vão. As rampas de
    // acesso e a colisão usam os mesmos vértices nos dois lados do canal.
    void Walks()
    {
        float[] xs={-9.32f,-7.46f,West,0,17.5f,25.3f,37.2f,39.25f,42.1f,East,48.12f};
        foreach(bool north in new[]{false,true})
        {
            float Inner(float x)=>(north?12.55f:5.89f)-.01f*InverseLerp(45.57f-62.49f/11,East,x);
            float outside=north?19.85f:-1.43f;
            float[] y=north ? new[]{20.016f,20.04f,20.048f,20.048f,20.048f,20.048f,20.048f,20.048f,20.048f,20.048f,20.016f}
                            : new[]{20.016f,20.011f,19.95f,19.908f,19.908f,19.908f,19.908f,19.925f,20.031f,20.046f,20.016f};
            // O collider original da laje fica 8 mm abaixo do acabamento, livre
            // dos dois encaixes de torre. Conservar essa altura só no vão central.
            if(collision)for(int k=3;k<=6;k++)y[k]-=.008f;
            // Concordância com os vértices do rebaixo junto ao Sunset Swim Club.
            float[] offsets={3.38f,4.017f,4.30f,5.65f};
            float[] levels={20.0537f,20.1284f,20.1175f,20.0745f};
            float Z(int k)=>north?18.42f-offsets[k]:offsets[k];
            for(int k=0;k<3;k++)
                Face(P(48.12f,Z(k),20.016f),P(48.12f,Z(k+1),20.016f),
                     P(49.06f,Z(k+1),levels[k+1]),P(49.06f,Z(k),levels[k]),0xd2beae,Paver);
            if(!collision)
                foreach(int k in new[]{0,3})
                    Face(P(48.12f,Z(k),20.016f),P(49.06f,Z(k),levels[k]),P(49.06f,Z(k),19.95f),
                         P(48.12f,Z(k),19.95f),Lip,Paint);
            for(int j=0;j<xs.Length-1;j++)
            {
                float a=xs[j],b=xs[j+1];
                float z0=j==0 ? (north?19.61f:-1.19f) : outside;
                float z1=j==xs.Length-2 ? (north?20.35f:-1.93f) : outside;
                Face(P(a,Inner(a),y[j]),P(a,z0,y[j]),P(b,z1,y[j+1]),P(b,Inner(b),y[j+1]),0xd2beae,Paver);
                if(collision)continue;
                float bottom=a<West || b>East ? 19.04f : (north?20.04f:19.90f);
                Face(P(a,z0,y[j]),P(b,z1,y[j+1]),P(b,z1,bottom),P(a,z0,bottom),Lip,Paint);
                Face(P(a,Inner(a),y[j]),P(b,Inner(b),y[j+1]),P(b,Inner(b),bottom),P(a,Inner(a),bottom),Shade,Paint);
            }
            if(!collision)
            {
                foreach(int j in new[]{0,xs.Length-1})
                {
                    float z=j==0 ? (north?19.61f:-1.19f) : (north?20.35f:-1.93f);
                    Face(P(xs[j],Inner(xs[j]),y[j]),P(xs[j],z,y[j]),P(xs[j],z,19.64f),P(xs[j],Inner(xs[j]),19.64f),Lip,Paint);
                }
            }
        }
    }

    // Muros de ala. O parapeito se abre para as margens e se dissolve em
    // bancos baixos. Os três frisos retomam os materiais dos pilares.
    void Wings()
    {
        foreach(int side in new[]{-1,1})
        foreach(int bank in new[]{-1,1})
        {
            float end=bank<0?West:East;
            float outer=side<0?-1.275f:19.695f;
            Vector3 Rim(float t,float offset,float y)
            {
                float angle=t*.94f;
                float r=2.68f-offset;
                return P(end+bank*r*Sin(angle),outer+side*(2.68f-r*Cos(angle)),y);
            }
            for(int i=0;i<10;i++)
            {
                float t=i*.1f,u=(i+1)*.1f;
                float H(float a)=>21.03f-.51f*SmoothStep(0,1,a);
                void Ribbon(float thick,float down,float up,int shade,bool top,bool foot=false)
                {
                    Vector3 A(float a,float w)=>Rim(a,w,foot?18.67f:H(a)+down);
                    Vector3 B(float a,float w)=>Rim(a,w,H(a)+up);
                    foreach(float w in new[]{-thick,thick})
                    {
                        var p=A(t,w);var q=A(u,w);var r=B(u,w);var s=B(t,w);
                        if(bank*side*w>0)Face(p,q,r,s,shade,Paint);
                        else Face(q,p,s,r,shade,Paint);
                    }
                    if(top)Face(B(t,-thick),B(u,-thick),B(u,thick),B(t,thick),shade,Paint);
                    if(i==9)Face(A(1,-thick),A(1,thick),B(1,thick),B(1,-thick),shade,Paint);
                }
                if(collision)Ribbon(.197f,0,0,Lip,true,true);
                else
                {
                    Ribbon(.168f,0,-.213f,0xd5ac8c,false,true);
                    Ribbon(.18f,-.213f,-.148f,0x803f40,false);
                    Ribbon(.192f,-.148f,-.108f,0xf1b059,false);
                    Ribbon(.197f,-.108f,0,0x285963,true);
                }
            }
        }
    }

    [MenuItem(PathMenu,true)]
    static bool Available()=>!EditorApplication.isPlayingOrWillChangePlaymode &&
        SceneManager.GetActiveScene().path=="Assets/Cenas/CenaMapaNOVO.unity";
    [MenuItem(PathMenu)]
    static void Apply()
    {
        if(!Available())return;
        var meshes=AssetDatabase.LoadAllAssetsAtPath(Folder+"RiverDrive.solanavia").OfType<Mesh>().ToDictionary(m=>m.name);
        var changes=new List<Action>();
        void Swap(Component target,Mesh m,Action assign)
        {
            if(!target||!m)throw new InvalidDataException("Verifique as malhas da travessia.");
            changes.Add(()=>{
                Undo.RecordObject(target,"Integrar viaduto");
                assign();
                if(PrefabUtility.IsPartOfPrefabInstance(target))
                    PrefabUtility.RecordPrefabInstancePropertyModifications(target);
            });
        }
        foreach(var pair in meshes)
        {
            string name=pair.Key;
            if(name==CityRoad)continue;
            var m=pair.Value;
            bool solid=IsCollider(name);
            var go=GameObject.Find(name==Bridge || name==Solid ? "Solana/Distrito/"+name :
                                   "Mapa/ruas/Vias/"+(name=="Passeio 1 -1"?"Vias":name.Replace("Pista","Asfalto").Replace("Passeio","Asfalto")));
            if(!go)throw new InvalidDataException(name);
            if(!solid || name==Solid)
            {
                var f=go.GetComponent<MeshFilter>();
                Swap(f,m,()=>f.sharedMesh=m);
            }
            if(solid)
            {
                var col=go.GetComponent<MeshCollider>();
                // Força o PhysX a reconstruir também se o importador mudou os
                // vértices sem trocar a identidade do subasset.
                Swap(col,m,()=>{col.sharedMesh=null;col.sharedMesh=m;});
            }
        }
        if(meshes.Count!=Sectors.Length+1 || changes.Count!=Sectors.Length+1 || !meshes.ContainsKey(CityRoad))
            throw new InvalidDataException("Importação incompleta.");
        foreach(var change in changes)change();
        var streets=GameObject.Find("Mapa/ruas").transform;
        var surface=streets.Find("Vias/"+CityRoad);
        if(!surface)
        {
            surface=new GameObject(CityRoad).transform;
            Undo.RegisterCreatedObjectUndo(surface.gameObject,"Leito urbano");
            surface.SetParent(streets.Find("Vias"),false);
            surface.tag="Path";
            Undo.AddComponent<MeshCollider>(surface.gameObject);
        }
        var path=surface.GetComponent<MeshCollider>();
        Undo.RecordObject(path,"Aplicar leito urbano");
        path.sharedMesh=null;
        path.sharedMesh=meshes[CityRoad];
        // Conservar as peças de autoria. Retirar só a colisão substituída,
        // mantendo o trecho de acesso ao viaduto no limite oeste.
        foreach(Transform part in streets)
        {
            if(!part.name.StartsWith("Pista"))continue;
            foreach(var old in part.GetComponents<MeshCollider>())
            {
                if(!old.enabled || !old.sharedMesh)continue;
                var p=old.bounds.center;
                if(p.x<45 || p.x>129 || p.z< -90 || p.z>53)continue;
                Undo.RecordObject(old,"Substituir pista antiga");
                old.enabled=false;
                if(PrefabUtility.IsPartOfPrefabInstance(old))PrefabUtility.RecordPrefabInstancePropertyModifications(old);
            }
        }
        Physics.SyncTransforms();
        EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
    }
}

// Durante uma reimportação a Unity pode conservar a referência do MeshCollider
// e descartar sua forma no PhysX. A troca de domínio também ocorre antes
// da reconstrução dos objetos da cena. Conferir após estabilizar a importação.
internal sealed class TravessiaImportada : AssetPostprocessor
{
    const string Asset="Assets/Mapas/Solana/RiverDrive.solanavia";
    const string Road="Assets/Mapas/Solana/Vias.asset";
    static double checkAfter;
    [InitializeOnLoadMethod]
    static void Schedule()
    {
        if(AssetDatabase.IsAssetImportWorkerProcess())return;
        // A notificação pode preceder a invalidação no PhysX, inclusive
        // quando Arredores reimporta os reservatórios em sequência.
        checkAfter=EditorApplication.timeSinceStartup+.35;
        EditorApplication.update-=Restore;
        EditorApplication.update+=Restore;
    }
    static void OnPostprocessAllAssets(string[] imported,string[] deleted,string[] moved,string[] previous,bool didDomainReload)
    {
        if(!didDomainReload && !imported.Contains(Asset) && !imported.Contains(Road) &&
           !imported.Contains("Assets/Mapas/Solana/Arredores.solanavale") &&
           !imported.Contains("Assets/Mapas/Solana/Conjuntos.solanagrupos"))return;
        Schedule();
    }
    static void Restore()
    {
        if(EditorApplication.isCompiling || EditorApplication.isUpdating ||
           EditorApplication.timeSinceStartup<checkAfter)return;
        EditorApplication.update-=Restore;
        if(EditorApplication.isPlayingOrWillChangePlaymode ||
           SceneManager.GetActiveScene().path!="Assets/Cenas/CenaMapaNOVO.unity")return;
        // O rebaixo do Solana Park pertence às vias de origem. O PhysX
        // pode invalidar também os outros setores do mesmo arquivo.
        Physics.SyncTransforms();
        RestoreAt("Mapa/ruas/Vias");
        RestoreAt("Solana/Distrito");
        Physics.SyncTransforms();
    }
    static void RestoreAt(string path)
    {
        var root=GameObject.Find(path);
        if(!root || root.scene!=SceneManager.GetActiveScene())return;
        foreach(var col in root.GetComponentsInChildren<MeshCollider>())
        {
            if(!col.enabled || col.bounds.size.sqrMagnitude>0)continue;
            var mesh=col.sharedMesh;
            if(!mesh)continue;
            var source=AssetDatabase.GetAssetPath(mesh);
            if(source!=Asset && source!=Road &&
               !mesh.name.StartsWith("Peça · Colisão do reservatório · ",StringComparison.Ordinal))continue;
            col.sharedMesh=null;
            col.sharedMesh=mesh;
        }
    }
}
