using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using UnityEditor;
using UnityEngine;
using UnityEngine.Rendering;
using static UnityEngine.Mathf;
using Kind = SolanaVegetacao.Species;

internal sealed partial class PlantarSolana
{
    const string MeadowMenu="Tools/ExoBeast/Solana/Replantar gramados dos arredores";
    const string Meadow="Gramados/";

    [MenuItem(MeadowMenu,true)]
    static bool MeadowAvailable()=>Available() && File.Exists(Layout);

    [MenuItem(MeadowMenu)]
    internal static void UpdateMeadows()
    {
        if(MeadowAvailable())Replant(Meadow,garden=>garden.Meadows());
    }

    // Divisões nas avenidas e na passagem das torres para o bosque.
    // O pivô de cada trecho independe da quantidade de plantas sorteadas.
    static IEnumerable<(string name,Rect area)> MeadowBlocks()
    {
        float[] x={43,118,178,234,275,325,403};
        float[] z={-350,-224,-149,-108,-45,46,102,151,181,225,282,395};
        string[] rows={"Orla","Residencial","Comércio","Torres internas","Torres externas","Encosta"};
        for(int i=0;i<x.Length-1;i++)
        for(int j=0;j<z.Length-1;j++)
        {
            if(x[i+1]<=178 && z[j]>=-108 && z[j+1]<=102)continue;
            yield return (Meadow+rows[i]+" "+(j+1).ToString("00"),Rect.MinMaxRect(x[i],z[j],x[i+1],z[j+1]));
        }
    }

    internal static Vector3 MeadowPivot(string name)
    {
        if(name.StartsWith(Hill,StringComparison.Ordinal))return HillPivot(name);
        if(!name.StartsWith(Meadow,StringComparison.Ordinal))return Vector3.zero;
        foreach(var block in MeadowBlocks())
            if(block.name==name)return new Vector3(block.area.center.x,20,block.area.center.y);
        throw new InvalidDataException(name);
    }

    void Meadows()
    {
        // Ler uma única vez o nível 0 linear da mesma planta usada por Arredores().
        // O asset é imutável na GPU. Nenhuma cópia adicional segue para a partida.
        var plan=AssetDatabase.LoadAssetAtPath<Texture2D>(Folder+"Arredores.solanavale");
        if(!plan)throw new InvalidDataException("Planta do vale ausente.");
        var read=AsyncGPUReadback.Request(plan,0,TextureFormat.RGBA32);
        read.WaitForCompletion();
        if(read.hasError)throw new InvalidOperationException("Falha ao ler a planta do vale.");
        Color32[] map=read.GetData<Color32>().ToArray();
        int size=plan.width;
        float Clearance(float x,float z)
        {
            float u=(x/832f+.5f)*size-.5f, v=(z/832f+.5f)*size-.5f;
            int i=FloorToInt(u),j=FloorToInt(v),k=i+j*size;
            if(i<0 || i>=size-1 || j<0 || j>=size-1)return 0;
            var a=Color.Lerp(map[k],map[k+1],u-i);
            var b=Color.Lerp(map[k+size],map[k+size+1],u-i);
            var c=Color.Lerp(a,b,v-j);
            // G inclui eixos de ruas e passeios. A inclui lotes e acesso às portas.
            return Min((1-c.g)*11-5.92f,(.85f-c.a)*7);
        }

        // A planta não contém as extensões físicas das esquinas e dos térreos.
        var roads=GameObject.Find("Mapa/ruas/Vias").GetComponentsInChildren<MeshFilter>()
            .Where(f=>f.name!="Horizonte");
        var walks=AssetDatabase.LoadAssetAtPath<Material>(Folder+"Passeios.mat");
        var markings=city.GetComponentsInChildren<MeshFilter>()
            .Where(f=>f.TryGetComponent<MeshRenderer>(out var r) && r.sharedMaterial==walks);
        var paving=new Extension(roads.Concat(markings)
            .Where(f=>f.sharedMesh && f.TryGetComponent<MeshRenderer>(out var r) && r.enabled));
        var outer=new Extension(403,-350,395);
        var origin=terrain.transform.position;
        var extent=origin+terrain.terrainData.size;
        foreach(var (name,area) in MeadowBlocks())
        {
            rng=new System.Random(78217+RoundToInt(area.x*257+area.y));
            bool edge=area.x>=325 || area.y>=282 || area.yMax<=-224;
            bool towers=area.x>=234 || area.y>=181 || area.yMax<=-149;
            float pitch=edge?2.12f:towers?1.38f:.92f;
            for(float u=area.x;u<area.xMax;u+=pitch)
            for(float v=area.y;v<area.yMax;v+=pitch)
            {
                float x=u+pitch*Range(.08f,.92f),z=v+pitch*Range(.08f,.92f);
                if(x>=area.xMax || z>=area.yMax || x*x+z*z>415*415)continue;
                // Transição para a área pavimentada e pátio atrás de Beach.
                if((x<181 && z<104 && z>-116) || (x<86 && z<0 && z>-119.6f))continue;
                if(z>extent.z && x<54)continue; // remanso já plantado
                float room=Clearance(x,z);
                if(room<.58f)continue;
                room=Min(room,paving.PavementDistance(x,z));
                if(room<.58f)continue;
                float y,dx,dz;
                if(x>origin.x && x<extent.x && z>origin.z && z<extent.z)
                {
                    y=Y(x,z);
                    dx=(Y(x+.26f,z)-Y(x-.26f,z))/.52f;
                    dz=(Y(x,z+.26f)-Y(x,z-.26f))/.52f;
                }
                else if(!outer.Sample(x,z,out y,out dx,out dz))continue;
                if(y<16.9f || y>55 || dx*dx+dz*dz>.72f)continue;
                float mass=Noise(x+.28f*z,z,.115f)*.65f+Noise(x,z,.38f)*.35f;
                float vigor=SmoothStep(0,1,InverseLerp(.32f,.67f,mass));
                if((edge && mass<.4f) || Range(0,1)>(edge?.36f:.76f)+vigor*.44f)continue;
                var p=new Vector3(x,y,z);
                // Grama baixa junto às fachadas. Reservar a diagonal das rosetas.
                float width=Min(room*1.06f,Min(2.55f,pitch*Range(1.36f,2.01f)));
                float height=(.225f+.32f*vigor)*Range(.83f,1.15f)*Min(1.7f,pitch);
                Add(name,height<.37f?Kind.Relva:Kind.Capim,p,height,width,dx,dz);
                float choice=Range(0,1);
                if(room>1.32f && vigor>.54f && choice<(edge?.29f:.216f))
                {
                    float h=Range(.62f,1.17f)*Min(pitch,1.5f);
                    Add(name,Kind.Arbusto,p,h,Min(room*1.07f,h*Range(1.57f,2.16f)),dx,dz);
                }
                else if(room>.87f && vigor>.36f && choice>.85f)
                    Add(name,Kind.Samambaia,p,height+.24f,Min(room,Range(.88f,1.54f)),dx,dz);
                else if(room>.74f && choice>.57f && Noise(x+27,z,.274f)>.55f)
                    Add(name,Kind.Flores,p,height+Range(.12f,.29f),Min(room,Range(.73f,1.21f)),dx,dz);
            }
        }
    }
}
