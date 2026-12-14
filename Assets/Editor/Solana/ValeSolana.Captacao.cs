using UnityEditor.AssetImporters;
using UnityEngine;
using static UnityEngine.Mathf;

// Duas estações na face dos reservatórios voltada ao rio. A captação inteira
// compartilha uma malha estática e a tinta de vértices da arquitetura.
public sealed partial class ValeSolana
{
    const string IntakeName="Captação Aqua 06";
    internal const float Tank01=-55.15f, Tank03=-71.65f;
    static readonly Color Petrol=Hue(0x25505b), Iron=Hue(0x353749), Brass=Hue(0xe8a451);
    const int Sides=20;

    // Perfil circular varrido no plano XY. A mesma seção passa pelos arcos e
    // retas. As normais radiais mantêm a luz contínua na curva dos cotovelos.
    void Ring(Vector3 center,Vector3 axis,float radius,Color paint,bool first=false)
    {
        var top=Vector3.Cross(Z,axis);
        int start=points.Count;
        for(int i=0;i<Sides;i++)
        {
            float a=i*2*PI/Sides;
            Vector3 n=top*Cos(a)+Z*Sin(a);
            var finish=Color.Lerp(paint,Ivory,.13f*Pow(Max(0,n.y),12));
            V(center+n*radius,n,finish*(.76f+.24f*n.y));
            if(first)continue;
            int j=start+i,k=start+(i+1)%Sides;
            stone.Add(j-Sides);stone.Add(k-Sides);stone.Add(j);
            stone.Add(j);stone.Add(k-Sides);stone.Add(k);
        }
    }

    void Coupling(Vector3 p,Vector3 axis,float r,float span,Color paint,float lip)
    {
        var d=axis*span*.5f;
        Ring(p-d-axis*lip*.32f,axis,r*.98f,Iron,true);
        Ring(p-d,axis,r+lip,paint);
        Ring(p+d,axis,r+lip,paint);
        Ring(p+d+axis*lip*.32f,axis,r*.98f,Iron);
    }

    void Pedestal(Vector3 p,Vector3 size,Color paint)
    {
        var a=X*(size.x*.5f);var b=Up*(size.y*.5f);var d=Z*(size.z*.5f);
        Panel(p+b,d,a,Up,paint);
        Panel(p-b,a,d,-Up,paint);
        for(int s=-1;s<=1;s+=2)
        {
            Panel(p+s*a,b,d*s,X*s,paint*.82f);
            Panel(p+s*d,a*s,b,Z*s,paint*.91f);
        }
    }

    void Conduit(float z,bool large,float inlet,float socket)
    {
        float r=large?.64f:.38f;
        Color enamel=large?Hue(0x479d9c):Hue(0xf5bd64);
        const float deck=23.51f;
        var pipe=new[]{
            new Vector3(inlet,9.28f,z),new Vector3(inlet,12.36f,z),
            new Vector3(22.6f,12.62f,z),new Vector3(34.91f,19.83f,z),
            new Vector3(34.91f,deck,z),new Vector3(socket+.71f,deck,z)
        };
        Ring(pipe[0],Up,r,Petrol,true);
        for(int i=1;i<pipe.Length-1;i++)
        {
            var a=(pipe[i]-pipe[i-1]).normalized;
            var b=(pipe[i+1]-pipe[i]).normalized;
            float bend=i==2?1.66f:1.34f;
            for(int j=0;j<=7;j++)
            {
                float t=j/7f,u=1-t;
                Ring(pipe[i]+bend*(t*t*b-u*u*a),(u*a+t*b).normalized,r,enamel);
            }
        }
        Ring(pipe[5],X,r,enamel);

        // Colar imerso, luvas de união, faixas de identificação e bocal no tanque.
        Coupling(pipe[0]+Up*1.58f,Up,r,.54f,Petrol,.18f);
        Coupling(pipe[0]+Up*1.79f,Up,r+.18f,.095f,Brass,.042f);
        var run=pipe[3]-pipe[2];
        var dir=run.normalized;
        void Sleeve(Vector3 p,Vector3 axis)
        {
            Coupling(p,axis,r,.49f,Iron,.09f);
            Coupling(p,axis,r+.09f,.24f,large?Brass:Petrol,.058f);
            Coupling(p,axis,r+.148f,.047f,Iron,.011f);
        }
        Sleeve((pipe[1]+pipe[2])*.5f,(pipe[2]-pipe[1]).normalized);
        foreach(float t in new[]{.191f,.535f,.86f})
        {
            var p=pipe[2]+run*t;
            Sleeve(p,dir);
            Coupling(p+dir*.48f,dir,r,.109f,Ivory,.013f);
            if(large)Coupling(p+dir*.698f,dir,r,.054f,Ivory,.013f);
        }
        Sleeve((pipe[3]+pipe[4])*.5f,Up);
        Sleeve(new Vector3(37.51f,deck,z),X);
        Coupling(new Vector3(socket-.22f,deck,z),X,r,.53f,Iron,.22f);
        Coupling(new Vector3(socket-.47f,deck,z),X,r,.092f,Brass,.248f);
        for(int i=0;i<8;i++)
        {
            float a=i*PI*.25f;
            var p=new Vector3(socket-.54f,deck,z)+(Up*Cos(a)+Z*Sin(a))*(r+.13f);
            Pedestal(p,Vector3.one*.104f,Iron);
        }
    }

    void Intake(AssetImportContext ctx)
    {
        points.Clear();normals.Clear();colors.Clear();uv.Clear();stone.Clear();
        foreach(float z in new[]{Tank01,Tank03})
        {
            bool north=z==Tank01;
            float socket=north?39.93f:40.44f;
            float offset=north?.88f:-.88f;
            Conduit(z+offset,true,north?17.7f:17.1f,socket);
            Conduit(z-offset,false,north?18.52f:17.97f,socket);
            // Cada par divide três travessas sobre bases de concreto.
            foreach(float t in new[]{.191f,.535f,.86f})
            {
                float x=Lerp(22.6f,34.91f,t),y=Lerp(12.62f,19.83f,t);
                var p=new Vector3(x,y,z);
                Pedestal(p-Up*1.68f,new Vector3(1.16f,1.66f,3.85f),Hue(0xad9690));
                Pedestal(p-Up*.887f,new Vector3(1.27f,.21f,4.08f),Iron);
                Pedestal(p-Up*.768f,new Vector3(.73f,.21f,3.74f),Petrol);
                Pedestal(p-Up*.59f-Z*offset,new Vector3(.58f,.31f,1.17f),Iron);
                for(int i=-1;i<=1;i+=2)
                    Pedestal(p-Up*.887f+Z*i*1.917f,new Vector3(1.29f,.226f,.121f),Brass);
            }
        }
        var mesh=new Mesh{name=IntakeName};
        mesh.SetVertices(points);mesh.SetNormals(normals);mesh.SetColors(colors);
        mesh.SetTriangles(stone,0);
        mesh.UploadMeshData(true);
        ctx.AddObjectToAsset(IntakeName,mesh);
    }
}
