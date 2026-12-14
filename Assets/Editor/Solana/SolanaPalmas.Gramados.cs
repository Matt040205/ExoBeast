using System.Collections.Generic;
using System.Globalization;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

// Bordas dos gramados urbanos. A carta Quadras já contém todos os recortes
// das passagens, inclusive a alameda curva e os bancos na praça do cais.
public sealed partial class SolanaPalmas
{
    readonly Dictionary<Vector3,int> florais=new Dictionary<Vector3,int>();

    bool LawnCenter(Vector3 p)
    {
        var x=Vector3.right*.52f;
        var z=Vector3.forward*.52f;
        return OnLawn(p) && OnLawn(p-x) && OnLawn(p+x) && OnLawn(p-z) && OnLawn(p+z);
    }

    // Ler uma seção reta da peça do Vista Palms. Cada par guarda o avanço
    // horizontal, a altura e a cor de uma face. Descartar o tampo de terra
    // e descer a parede interna até o nível da grama.
    readonly struct Band
    {
        public readonly Vector2 a,b;
        public readonly Color32 tint;
        public Band(Vector2 a,Vector2 b,Color32 tint)
        {
            this.a=a; this.b=b; this.tint=tint;
        }
    }

    List<Band> RimProfile(Bounds model,List<int> pattern)
    {
        var profile=new List<Band>(7);
        float soil=model.max.z-.059f;
        Vector2 Section(Vector3 p)=>new Vector2(p.x-model.max.x+.075f,
            Abs(p.z-soil)<.001f ? model.min.z : p.z);
        for(int i=0;i<pattern.Count;i+=3)
        {
            // Um dos dois triângulos de cada face tem a aresta inteira
            // na extremidade +Y local do lado direito do molde.
            for(int j=0;j<3;j++)
            {
                int k=pattern[i+j];
                var a=pos[k];
                var b=pos[pattern[i+(j+1)%3]];
                var c=pos[pattern[i+(j+2)%3]];
                if(a.x<model.center.x || b.x<model.center.x || c.x<model.center.x ||
                   a.y<=model.center.y || Abs(a.y-b.y)>.001f || c.y>=model.center.y)continue;
                if(Abs(a.z-soil)<.001f && Abs(b.z-soil)<.001f)continue;
                profile.Add(new Band(Section(a),Section(b),colors[k]));
            }
        }
        if(profile.Count!=7)throw new InvalidDataException("Revise o perfil da floreira do Vista Palms.");
        return profile;
    }

    void LawnBorders(Bounds model,List<int> pattern,string[][] planting)
    {
        florais.Clear();
        var profile=RimProfile(model,pattern);
        float step=208f/resolution;
        var origin=new Vector2(-40,-112)+Vector2.one*(.5f*step);
        var mask=new byte[turf.Length];
        // A mancha a oeste do cais pertence ao talude, abaixo da laje.
        int start=CeilToInt((41.1f-origin.x)/step);
        for(int y=1;y<resolution-1;y++)
        for(int x=start;x<resolution-1;x++)
        {
            int i=y*resolution+x;
            mask[i]=turf[i].r;
        }

        // Recortar apenas a cópia de trabalho. Um tronco no interior do
        // gramado não cria outra borda. Um banco na divisa gera um recuo.
        void Reserve(Rect r)
        {
            var lo=(r.min-origin)/step;
            var hi=(r.max-origin)/step;
            for(int y=Max(0,FloorToInt(lo.y)-2);y<=Min(resolution-1,CeilToInt(hi.y)+2);y++)
            for(int x=Max(0,FloorToInt(lo.x)-2);x<=Min(resolution-1,CeilToInt(hi.x)+2);x++)
            {
                var p=origin+new Vector2(x,y)*step;
                float d=(p-Vector2.Min(r.max,Vector2.Max(p,r.min))).magnitude;
                int i=y*resolution+x;
                mask[i]=(byte)Min(mask[i],RoundToInt(255*Clamp01(.5f+(d-.18f)/step)));
            }
        }
        foreach(var r in ValeSolana.GardenObstacles()) Reserve(r);
        foreach(var row in planting)
        {
            var p=new Vector2(float.Parse(row[2],CultureInfo.InvariantCulture),
                              float.Parse(row[4],CultureInfo.InvariantCulture));
            Reserve(new Rect(p-Vector2.one*.48f,Vector2.one*.96f));
        }

        // Marching squares. A chave de cada aresta é o texel inicial e um
        // bit de direção. Seguir com o verde à esquerda separa as diagonais.
        var next=new Dictionary<int,int>();
        var order=new List<int>();
        var corner=new int[4];
        var edge=new int[4];
        for(int y=0;y<resolution-1;y++)
        for(int x=start-1;x<resolution-1;x++)
        {
            int k=y*resolution+x;
            int a=mask[k]>>7,b=mask[k+1]>>7,c=mask[k+1+resolution]>>7,d=mask[k+resolution]>>7;
            if(a+b+c+d==0 || a+b+c+d==4)continue;
            corner[0]=a;corner[1]=b;corner[2]=c;corner[3]=d;
            edge[0]=2*k;edge[1]=2*k+3;edge[2]=2*(k+resolution);edge[3]=2*k+1;
            for(int j=0;j<4;j++)
            {
                if(corner[j]==0 || corner[(j+1)%4]!=0)continue;
                int prev=(j+3)%4;
                while(corner[prev]!=0)prev=(prev+3)%4;
                next.Add(edge[j],edge[prev]);
                order.Add(edge[j]);
            }
        }

        var loop=new List<Vector2>();
        foreach(int first in order)
        {
            if(!next.ContainsKey(first))continue;
            loop.Clear();
            int key=first;
            do
            {
                int k=key/2;
                bool vertical=(key&1)!=0;
                float w=InverseLerp(mask[k],mask[k+(vertical?resolution:1)],127.5f);
                var grid=new Vector2(k%resolution,k/resolution)+(vertical?Vector2.up:Vector2.right)*w;
                loop.Add(origin+grid*step);
                int following=next[key];
                next.Remove(key);
                key=following;
            }
            while(key!=first);
            if(loop.Count<8)continue;
            SmoothLawn(loop);
            float twiceArea=0;
            for(int i=0;i<loop.Count;i++)
            {
                var p=loop[i];var q=loop[(i+1)%loop.Count];
                twiceArea+=p.x*q.y-q.x*p.y;
            }
            if(twiceArea<4)continue; // furos internos e pequenas sobras junto ao mobiliário
            var lo=loop[0];var hi=lo;
            foreach(var point in loop){lo=Vector2.Min(lo,point);hi=Vector2.Max(hi,point);}
            var box=Rect.MinMaxRect(lo.x,lo.y,hi.x,hi.y);
            var pivot=new Vector3(Round(box.center.x*1000)/1000,20,Round(box.center.y*1000)/1000);
            jardins.Adicionar("Jardim",pivot,box,loop.ToArray());
            int begin=pos.Count;
            LawnRim(loop,profile);
            pieces.Range(begin,pos.Count,"Jardim",pivot);
            begin=pos.Count;
            LawnFloor(loop);
            pieces.Range(begin,pos.Count,"Tapete",pivot);
            int owner=pieces.Add("Flores",pivot);
            florais.Add(pivot,owner);
            begin=pos.Count;
            FlowerRing(loop,mask,origin,step);
            for(int i=begin;i<pos.Count;i++)pieces.Mark(i,owner);
        }
    }

    // Cada trecho entre duas alturas consecutivas é um conjunto de trapézios.
    // Assim o piso acompanha contornos côncavos sem preencher as passagens.
    void LawnFloor(List<Vector2> loop)
    {
        var levels=new SortedSet<float>();
        foreach(var p in loop)levels.Add(p.y);
        var spans=new List<Vector2>();
        float z0=levels.Min;
        foreach(float z1 in levels)
        {
            if(z1==z0)continue;
            spans.Clear();
            Vector2 a=loop[loop.Count-1];
            foreach(var b in loop)
            {
                if(Min(a.y,b.y)<=z0 && Max(a.y,b.y)>=z1)
                {
                    float X(float z)=>Lerp(a.x,b.x,InverseLerp(a.y,b.y,z));
                    spans.Add(new Vector2(X(z0),X(z1)));
                }
                a=b;
            }
            if((spans.Count&1)!=0)throw new InvalidDataException("Contorno de jardim aberto.");
            spans.Sort((a,b)=>(a.x+a.y).CompareTo(b.x+b.y));
            for(int i=0;i<spans.Count;i+=2)
            {
                int k=pos.Count;
                void V(float x,float z)
                {
                    pos.Add(Local(new Vector3(x,20.035f,z)));
                    norm.Add(Local(Up));colors.Add(Color.white);uv.Add(new Vector2(31,0));
                }
                var left=spans[i];var right=spans[i+1];
                V(left.x,z0);V(left.y,z1);V(right.y,z1);V(right.x,z0);
                if(right.y>left.y){beds.Add(k);beds.Add(k+1);beds.Add(k+2);}
                if(right.x>left.x){beds.Add(k);beds.Add(k+2);beds.Add(k+3);}
            }
            z0=z1;
        }
    }

    // Amaciar os cantos de um texel e reduzir as retas antes de extrudar.
    static void SmoothLawn(List<Vector2> loop)
    {
        int n=loop.Count;
        var copy=new Vector2[n];
        for(int pass=0;pass<2;pass++)
        {
            loop.CopyTo(copy);
            for(int i=0;i<n;i++)
                loop[i]=(copy[(i+n-1)%n]+2*copy[i]+copy[(i+1)%n])*.25f;
        }
        for(int i=n-1;i>=0 && loop.Count>4;i--)
        {
            var p=loop[(i+loop.Count-1)%loop.Count];
            var ab=loop[(i+1)%loop.Count]-p;
            var ap=loop[i]-p;
            float t=Clamp01(Vector2.Dot(ap,ab)/Max(.000001f,ab.sqrMagnitude));
            if((ap-ab*t).sqrMagnitude<.012f*.012f)loop.RemoveAt(i);
        }
    }

    void LawnRim(List<Vector2> loop,List<Band> profile)
    {
        int n=loop.Count;
        var outward=new Vector2[n];
        for(int i=0;i<n;i++)
        {
            var incoming=(loop[i]-loop[(i+n-1)%n]).normalized;
            var outgoing=(loop[(i+1)%n]-loop[i]).normalized;
            var t=(incoming+outgoing).normalized;
            outward[i]=new Vector2(t.y,-t.x)/Max(.76f,Vector2.Dot(t,incoming));
        }
        foreach(var band in profile)
        {
            var face=band.b-band.a;
            int start=pos.Count;
            for(int i=0;i<n;i++)
            {
                var dir=outward[i];
                var normal=new Vector3(dir.x*face.y,-face.x,dir.y*face.y).normalized;
                for(int side=0;side<2;side++)
                {
                    var section=side==0?band.a:band.b;
                    var p=loop[i]+dir*section.x;
                    pos.Add(Local(new Vector3(p.x,section.y,p.y)));
                    norm.Add(Local(normal)); colors.Add(band.tint); uv.Add(Vector2.zero);
                }
                int a=start+2*i,b=start+2*((i+1)%n);
                beds.Add(a);beds.Add(a+1);beds.Add(b);
                beds.Add(a+1);beds.Add(b+1);beds.Add(b);
            }
        }
    }

    // Distribuir por comprimento, não por vértice. Uma única fileira
    // acompanhando a face interna deixa a grama aparente nas faixas estreitas.
    void FlowerRing(List<Vector2> loop,byte[] mask,Vector2 origin,float step)
    {
        float length=0;
        var lo=loop[0];var hi=lo;
        for(int i=0;i<loop.Count;i++)
        {
            lo=Vector2.Min(lo,loop[i]);hi=Vector2.Max(hi,loop[i]);
            length+=Vector2.Distance(loop[i],loop[(i+1)%loop.Count]);
        }
        Seed(new Vector3(lo.x,0,lo.y));
        float amount=InverseLerp(1.38f,2.85f,Min(hi.x-lo.x,hi.y-lo.y));
        float size=Lerp(.318f,.496f,amount);
        float spacing=length/Max(1,RoundToInt(length/(size*1.07f)));
        float distance=spacing*.5f;
        int variant=rng.Next(6);
        var roots=new List<Vector2>();
        for(int i=0;i<loop.Count;i++)
        {
            var segment=loop[(i+1)%loop.Count]-loop[i];
            float span=segment.magnitude;
            if(span<.0001f)continue;
            var along=segment/span;
            var inward=new Vector2(-along.y,along.x);
            for(;distance<span;distance+=spacing)
            {
                var p=loop[i]+along*distance+inward*(size*Range(.79f,.89f));
                var texel=(p-origin)/step;
                int x=RoundToInt(texel.x),y=RoundToInt(texel.y);
                if(x<0 || y<0 || x>=resolution || y>=resolution || mask[y*resolution+x]<190)continue;
                // Nos cotovelos e nas pontas da praça duas frentes se aproximam.
                bool close=false;
                foreach(var root in roots)
                    if((root-p).sqrMagnitude<size*size*.49f){close=true;break;}
                if(close)continue;
                roots.Add(p);
                var foot=new Vector3(p.x,20.025f,p.y);
                Clump(foot,GardenStyle.Sunset,size*Range(.93f,1.06f),
                      roots.Count%3!=0,variant+roots.Count/3,true);
            }
            distance-=span;
        }
    }
}
