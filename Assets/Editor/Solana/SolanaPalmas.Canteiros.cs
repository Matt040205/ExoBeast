using System.Collections.Generic;
using UnityEngine;
using static UnityEngine.Mathf;
using Motivo = FloresDeSolana.Motivo;

// Complemento do importador do grupo 09. As coordenadas são as da rua,
// antes da transformação para o referencial local do FBX em Point().
public sealed partial class SolanaPalmas
{
    readonly List<int> flowers = new List<int>();
    enum GardenStyle { California, Sunset, Brisa }

    void Seed(Vector3 p) => rng = new System.Random(
        RoundToInt(p.x*941) ^ RoundToInt(p.z*7919));

    // Os recortes se inclinam em leque. Os mais deitados fecham o topo
    // visto pela câmera aérea. O vento permanece preso ao pé da planta.
    void Spray(Vector3 root, float angle, float height, float reach, float width,
               Motivo motif, float light, float wind)
    {
        Vector3 dir = Ray(angle);
        Vector3 lateral = Vector3.Cross(Up,dir)*width*.5f;
        Vector3 end = root + Up*height + dir*reach;
        Vector3 tilt = Up*Range(-.085f,.085f)*width;
        Vector3 normal = (Up+dir*.68f).normalized;
        Color baseTint = new Color(.68f,.8f,.88f)*light;
        Color tip = new Color(1,.99f,.96f)*light;
        int start = pos.Count;
        Point(root-lateral,normal-lateral,baseTint,0,UV(motif,.006f,.006f));
        Point(root+lateral,normal+lateral,baseTint,0,UV(motif,.994f,.006f));
        if (motif==Motivo.Margarida || motif==Motivo.Papoula)
        {
            // As flores de A se voltam para cima a partir do fim do caule.
            Vector3 elbow = Vector3.Lerp(root,end,.416f)+dir*(.207f*height);
            Point(elbow-lateral,normal,tip,.41f*wind,UV(motif,.006f,.416f));
            Point(elbow+lateral,normal,tip,.41f*wind,UV(motif,.994f,.416f));
            Strip(start);
            start+=2;
        }
        Point(end-lateral+tilt,normal-lateral,tip,wind,UV(motif,.006f,.994f));
        Point(end+lateral-tilt,normal+lateral,tip,wind,UV(motif,.994f,.994f));
        Strip(start);
    }

    void Strip(int start)
    {
        flowers.Add(start); flowers.Add(start+2); flowers.Add(start+1);
        flowers.Add(start+1); flowers.Add(start+2); flowers.Add(start+3);
    }

    static Vector2 UV(Motivo motif,float x,float y) =>
        new Vector2(((int)motif%4+x)*.25f,((int)motif/4+y)*.5f);

    // Cálice côncavo. A orientação de cada flor acompanha sua posição
    // no cacho para que os miolos também apareçam vistos de cima.
    void Cup(Vector3 p, Vector3 normal, float radius, Motivo tile, Color tint, float motion)
    {
        Vector3 n=normal.normalized;
        Vector3 u=Vector3.Cross(n,Ray(Range(0,2*PI))).normalized;
        Vector3 v=Vector3.Cross(n,u);
        int start=pos.Count;
        Point(p,n,tint,motion,UV(tile,.5f,.5f));
        for (int k=0;k<4;k++)
        {
            bool right=k==1 || k==2, top=k>=2;
            var edge=(right ? u : -u)+(top ? v : -v);
            var tip=p+radius*(edge+n*Range(.46f,.96f));
            Point(tip,n+.33f*edge,tint*Range(.92f,1.15f),motion,
                  UV(tile,right ? .994f : .006f,top ? .994f : .006f));
            flowers.Add(start); flowers.Add(start+1+k); flowers.Add(start+1+(k+1)%4);
        }
    }

    void Bracts(Vector3 root,float size,float yaw,int variant,bool low)
    {
        Motivo tile=variant%2==0 ? Motivo.Coral : Motivo.Rosa;
        for (int i=0; i<(low ? 1 : 2); i++)
        {
            float az=yaw+i*2.83f;
            var outwards=Ray(az);
            var center=root+size*(Up*Range(.71f,.861f)+outwards*Range(.38f,.51f));
            // Folhagem sob as flores, com as pontas voltadas para a borda.
            Spray(root+Up*(.43f*size),az,size*.47f,size*.83f,size*1.17f,Motivo.Jade,1,.129f);
            for (int j=0; j<4; j++)
            {
                var side=Ray(az+j*2.4f);
                var dir=side*Range(.52f,1.05f)+outwards*.6f+Up*(j==0 ? 1.66f : Range(.31f,1.1f));
                var p=center+size*(j==0 ? Up*.146f : side*.208f+Up*Range(-.089f,.043f));
                Cup(p,dir,size*Range(.151f,.203f),tile,new Color(1,Range(.89f,1),Range(.92f,1)),.137f);
            }
        }
    }

    // Fitas arqueadas em volta da haste. Cada folha tem uma inflexão
    // própria e partilha a nervura pintada no atlas com o talo.
    void Agapanthus(Vector3 root,float size,float yaw,bool low)
    {
        float height=size*Range(1.16f,1.44f);
        int steps=low ? 4 : 6;
        for (int i=0; i<(low ? 5 : 8); i++)
        {
            float a=yaw+i*2.4f;
            var dir=Ray(a);
            float reach=size*Range(.53f,.91f);
            float rise=size*Range(.59f,.99f)*(1-.385f*reach/size);
            float w=size*Range(.079f,.119f);
            float bend=size*Range(.29f,.393f);
            var lateral=Vector3.Cross(dir,Up);
            for (int k=0; k<=steps; k++)
            {
                float t=k/(float)steps;
                Vector3 p=root+dir*(reach*(.12f+.88f*t*t))+Up*(t*rise+4*t*(1-t)*bend);
                var n=(dir*(1-t)+Up*t).normalized;
                var spread=lateral*w*(1-.71f*t*t*t);
                int j=pos.Count;
                for (int s=-1;s<=1;s+=2)
                    Point(p+s*spread,n+lateral*(.42f*s),Color.white,t*.116f,
                          UV(Motivo.Fita,.5f+s*.49f,.017f+t*.966f));
                if (k==0) continue;
                Strip(j-2);
            }
        }
        Vector3 crown=root+Up*height+Ray(yaw)*(.15f*size);
        for (int i=0;i<2;i++)
        {
            var edge=Ray(yaw+i*PI*.5f)*(.020f*size);
            int k=pos.Count;
            for (int j=0;j<2;j++)
            for (int s=-1;s<=1;s+=2)
                Point((j==0 ? root : crown)+s*edge,Up,Color.white,j*.191f,
                      UV(Motivo.Fita,.5f+.0057f*s,.21f+j*.38f));
            Strip(k);
        }
        for (int j=0;j<(low ? 7 : 10);j++)
        {
            var n=(Ray(yaw+j*2.4f)+Up*(j*.224f-.25f)).normalized;
            var p=crown+n*size*.073f;
            var tint=Color.Lerp(new Color(.51f,.56f,1),Color.white,Range(.24f,1));
            Cup(p,n,size*Range(.131f,.181f),Motivo.Agapanto,tint,.191f);
        }
    }

    void Clump(Vector3 root, GardenStyle style, float size, bool bloom, int variant, bool low=false)
    {
        float yaw = Range(0,2*PI);
        float light = Range(.88f,1.08f);
        bool lush = style==GardenStyle.Sunset;
        bool cool = style==GardenStyle.Brisa;
        int amount = low ? (lush ? 5 : 4) : (lush ? 8 : 6);
        for (int i=0; i<amount; i++)
        {
            float a = yaw+i*2.4f;
            bool skirt = i<(low ? 1 : 3);
            float h = skirt ? Range(.4f,.67f) : Range(.88f,1.12f);
            float reach = size * (skirt ? .81f : Range(.29f,.64f));
            // Leve elevação das pontas para não cortar a quina da floreira.
            Vector3 from = root+Up*(skirt && !low ? .061f : 0);
            Spray(from,a,h*size*(lush ? 1.14f : .64f),reach,(low ? 1.43f : 1.33f)*size,
                  lush ? Motivo.Jade : Motivo.Forracao,light*(skirt ? .85f : 1),.125f);
        }
        if (!bloom) return;
        if (cool) Agapanthus(root,size,yaw,low);
        else if (lush) Bracts(root,size,yaw,variant,low);
        else
        {
            var flower = variant%3==0 ? Motivo.Papoula : Motivo.Margarida;
            for (int i=0; i<2; i++)
                Spray(root,yaw+1.78f*i,size*Range(.84f,1.028f),size*Range(.27f,.58f),
                      size*.87f,flower,1.1f,.185f);
        }
    }

    // A nas travessias e no canteiro curto da Mariposa. C nos acessos
    // ao rio. B ao longo do comércio, inclusive na frente do Sunset Swim.
    static GardenStyle StreetStyle(Vector3 p)
    {
        if (p.x<0 || (p.x<45 && p.z>20)) return GardenStyle.Brisa;
        if (p.x<45 || (p.x>79 && p.x<91) || (p.x<108 && p.z>54)) return GardenStyle.California;
        return GardenStyle.Sunset;
    }

    // Os vértices do molde pertencem aos quatro cantos. Transladar cada
    // canto prolonga só as partes retas e mantém o raio, o bisel e a terra.
    void SidewalkPlanters(Bounds model,List<int> pattern)
    {
        var copies=new Dictionary<int,int>();
        foreach(var bed in PlantarSolana.SidewalkBeds)
        {
            int start=pos.Count;
            var rect=bed.frame;
            var center=new Vector3(rect.center.x,model.max.z-.059f,rect.center.y);
            float dx=(rect.width-model.size.x)*.5f;
            float dy=(rect.height-model.size.y)*.5f;
            copies.Clear();
            foreach(int k in pattern)
            {
                if(!copies.TryGetValue(k,out int vertex))
                {
                    var p=pos[k];
                    float x=p.x-model.center.x,y=p.y-model.center.y;
                    vertex=pos.Count;
                    copies.Add(k,vertex);
                    pos.Add(new Vector3(center.x+x+Sign(x)*dx,-center.z+y+Sign(y)*dy,p.z));
                    norm.Add(norm[k]); colors.Add(colors[k]); uv.Add(uv[k]);
                }
                beds.Add(vertex);
            }
            var pivot=new Vector3(bed.pivot.x,model.min.z,bed.pivot.y);
            jardins.Adicionar("Canteiro",pivot,rect);
            pieces.Range(start,pos.Count,"Canteiro",pivot);
            start=pos.Count;
            RaisedBed(center,rect.width,rect.height,bed);
            pieces.Range(start,pos.Count,"Flores",pivot);
        }
    }

    void RaisedBed(Vector3 center,float width,float depth,PlantarSolana.SidewalkBed? sidewalk=null)
    {
        Seed(center);
        bool palm=!sidewalk.HasValue;
        var style = palm ? StreetStyle(center) : GardenStyle.Sunset;
        var axis = width>depth ? Vector3.right : Vector3.forward;
        var across = Vector3.Cross(Up,axis);
        float length = Max(width,depth), span = Min(width,depth);
        bool narrow=!palm && span<1.58f;
        float half = length*.5f-.41f;
        int rows = Max(2,RoundToInt(half*2/.51f)+1);
        int variant = rng.Next(6);
        for (int i=0; i<rows; i++)
        {
            float x = Lerp(-half,half,i/(rows-1f));
            bool end = i==0 || i==rows-1;
            for (int j=-1; j<=1; j++)
            {
                // Duas fileiras nos lotes estreitos. Sem palmeira, o miolo
                // também floresce, exceto no pé das árvores já plantadas.
                if (narrow && j==0) continue;
                float z = j*(span*.5f-(narrow ? .34f : .38f));
                if (palm && x*x+z*z < .235f)
                {
                    if (j==0) continue;
                    z = j*(span*.5f-.25f);
                }
                var p = center + axis*(x+Range(-.051f,.051f)) + across*(z+Range(-.043f,.043f));
                if (!palm && sidewalk.Value.NearTrunk(p.x,p.z)) continue;
                bool edge = palm && j!=0 && Abs(x)<.47f;
                bool accent = !edge && (end ? j==0 || (style!=GardenStyle.Brisa && j==(i==0 ? 1 : -1)) : (i+j)%2==0);
                if (narrow) accent=j==(i%2==0 ? 1 : -1);
                float scale = j==0 ? Range(.558f,.669f) : Range(.47f,.53f);
                // Junto ao tronco e nos cantos predomina a forração.
                if (edge || (end && !accent)) scale *= .925f;
                Clump(p-Up*.026f,edge && style!=GardenStyle.Sunset ? GardenStyle.California : style,scale,accent,variant+i+(!narrow && j==1 ? 1 : 0));
            }
        }
    }

    // Vasos que ladeiam os bancos do cais. A tampa está a 15 cm
    // da ponta inferior da antiga moita, embutida no vaso.
    void Bench(Vector3 foot)
    {
        Seed(foot);
        var center=foot+Up*.127f;
        // Terra ligeiramente acima do tampo, deixando o aro verde à mostra.
        int start=pos.Count;
        for (int j=-1; j<=1; j+=2)
        for (int i=-1; i<=1; i+=2)
        {
            pos.Add(Local(center+new Vector3(i*.351f,.029f,j*.368f)));
            norm.Add(Local(Up)); colors.Add(new Color32(94,61,68,255)); uv.Add(Vector2.zero);
        }
        beds.Add(start); beds.Add(start+2); beds.Add(start+1);
        beds.Add(start+1); beds.Add(start+2); beds.Add(start+3);
        bool violet=foot.z<34 || (foot.z>36 && foot.z<51) || (foot.z>54 && foot.z<64);
        Clump(center,violet ? GardenStyle.Brisa : GardenStyle.Sunset,.543f,true,rng.Next(6));
        for (int i=0; i<4; i++)
            Clump(center+Ray(PI*(.25f+i*.5f))*.246f,GardenStyle.California,.339f,i==1 && violet,1);
    }

    // Projeção da laje do grupo 38 com 31 cm de folga junto à grade.
    internal static bool OnQuay(Vector3 p) =>
        p.x>=40.85f && p.x<=45.79f && p.z>=28.2f && p.z<=79.62f;

    // Reaproveita as raízes originais fora do piso novo, inclusive nas rampas.
    // Clareiras e canteiros planos têm ilhas de cor, em vez de fileiras.
    void Garden(Vector3 foot)
    {
        if (OnQuay(foot)) return;
        Seed(foot);
        var p = foot+Up*.071f;
        bool west = p.x<48;
        bool club = p.x>48 && p.x<59 && p.z>13 && p.z<21;
        bool avenue = p.x>96 && p.z>-80 && p.z<47;
        bool plaza = p.z>50 || (p.x<74 && p.z>-32 && p.z<4);
        GardenStyle style = west || (club && p.z>17.6f) || (plaza && Range(0,1)<.59f)
            ? GardenStyle.Brisa
            : avenue && Range(0,1)<.72f ? GardenStyle.Sunset : GardenStyle.California;
        float size = Range(.434f,.591f);
        if (style==GardenStyle.California) size*=1.068f;
        Clump(p,style,size,Range(0,1)<(west ? .38f : club ? .96f : .66f),rng.Next(6),true);
    }
}