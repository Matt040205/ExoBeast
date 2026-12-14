using System.IO;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;
using Kind = SolanaVegetacao.Species;

internal sealed partial class PlantarSolana
{
    const string HillMenu="Tools/ExoBeast/Solana/Replantar colina oeste";
    const string Hill="Colina oeste/";
    const string SouthSlope=Hill+"Encosta sul", NorthSlope=Hill+"Encosta norte";
    const string Portal=Hill+"Sobre o túnel";

    [MenuItem(HillMenu,true)]
    static bool HillAvailable()=>Available() && File.Exists(Layout);

    [MenuItem(HillMenu)]
    internal static void UpdateHill()
    {
        if(HillAvailable())Replant(Hill,garden=>garden.Hillside());
    }

    static Vector3 HillPivot(string name)
    {
        if(name==SouthSlope)return new Vector3(-172,43,-58);
        if(name==NorthSlope)return new Vector3(-172,43,-9);
        if(name==Portal)return new Vector3(-169,41,33);
        throw new InvalidDataException(name);
    }

    void Hillside()
    {
        var roof=new Extension(city.Find("Distrito/08 Encosta").GetComponent<MeshFilter>());
        rng=new System.Random(872036);
        const float step=.78f;
        for(float u=-188;u<-154;u+=step)
        for(float v=-92;v<57;v+=step)
        {
            float x=u+Range(.03f,step-.03f),z=v+Range(.03f,step-.03f);
            float y=Y(x,z);
            float dx=(Y(x+.27f,z)-Y(x-.27f,z))/.54f;
            float dz=(Y(x,z+.27f)-Y(x,z-.27f))/.54f;
            bool onRoof=roof.Sample(x,z,out float top,out float tx,out float tz) && top>y;
            if(onRoof)
            {
                if(x> -157.95f || top<34)continue;
                y=top;dx=tx;dz=tz;
            }
            // O bosque existente já cobre os declives suaves abaixo da crista.
            else if(y<33 || (x>=-170 && y<=39 && dx*dx+dz*dz<=1.05f*1.05f))continue;
            if(dx*dx+dz*dz>1.38f*1.38f)continue;
            float patch=Noise(x,z,.125f)*.69f+Noise(x,z,.42f)*.31f;
            float edge=Min(x+188,Min(z+92,57-z));
            if(edge<4 && edge<Range(0,4))continue;
            var p=new Vector3(x,y,z);
            string sector=z>12 ? Portal : z< -36 ? SouthSlope : NorthSlope;
            float height=Lerp(.29f,.7f,InverseLerp(.27f,.74f,patch))*Range(.85f,1.15f);
            Add(sector,Kind.Capim,p,height,Range(1.17f,1.64f),dx,dz);
            float chance=Range(0,1);
            if(chance<.38f && patch>(onRoof?.45f:.52f))
            {
                float size=Range(.78f,1.52f);
                Add(sector,Kind.Arbusto,p,size,size*Range(1.3f,1.65f),dx,dz);
            }
            else if(chance>.88f)Add(sector,Kind.Samambaia,p,Range(.51f,.91f),Range(.7f,1.32f),dx,dz);
            else if(chance<.08f && Noise(x+52,z,.22f)>.55f)Add(sector,Kind.Flores,p,height+.17f,.56f,dx,dz);
        }

        // A borda do capeamento encontra um corte quase vertical no terreno.
        // Formar pequenos maciços sobre a malha e manter a testeira livre.
        for(int i=0;i<26;i++)
        {
            bool ridge=i<14;
            float x=ridge ? Range(-167.85f,-166.9f) : Range(-164.9f,-158.9f);
            float z=ridge ? 25+i*1.21f+Range(-.4f,.4f) : (i%2==0 ? 22.6f : 43.4f)+Range(-.6f,.6f);
            if(!roof.Sample(x,z,out float y,out float dx,out float dz) || y<Y(x,z) || y<32.6f)continue;
            float size=ridge ? Range(1.1f,2.12f) : Range(.86f,1.55f);
            Add(Portal,Kind.Arbusto,new Vector3(x,y,z),size,Range(1.85f,2.51f),dx,dz);
        }
    }
}
