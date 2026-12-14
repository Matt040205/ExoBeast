using UnityEngine;
using static UnityEngine.Mathf;

// Peças do próprio distrito. A malha e a colisão compartilham os eixos
// da mesa, dos dois assentos e dos suportes. As peças são irmãs sob um conjunto.
public sealed partial class ValeSolana
{
    // Vão livre acima da personagem e do braço da câmera na aproximação ao Soda.
    const float ParasolRim = 3.60f;
    const float ParasolTip = ParasolRim + .44f;

    void Terrace(Vector3 p,Vector3 axis,bool shade,char service)
    {
        var across=Vector3.Cross(Up,axis);
        bool coffee=service=='C'||service=='D';
        var enamel=coffee?Teal:Hue(0xd64a42);
        void Plank(Vector3 at,float w,float h,float d,Color c)
        {
            if(axis.x==0)Box(at,w,h,d,c);
            else Box(at,d,h,w,c);
        }
        int first=points.Count;
        Ring(p,Up,.31f,.26f,.07f,Bronze,true);
        Ring(p+Up*.06f,Up,.074f,.065f,.73f,Teal);
        Ring(p+Up*.775f,Up,.558f,.56f,.074f,enamel,true,12);
        Ring(p+Up*.849f,Up,.523f,.517f,.014f,Cream,true,12);
        pieces.Range(first,points.Count,"Mesa",p);
        foreach(int s in new[]{-1,1})
        {
            first=points.Count;
            var q=p+axis*(s*.94f);
            var back=q+axis*(s*.239f);
            for(int j=-1;j<=1;j+=2)
            {
                var leg=across*(j*.224f);
                Plank(back+leg,.055f,.973f,.06f,Teal);
                Plank(q+leg-axis*(s*.205f),.055f,.46f,.064f,Teal);
            }
            Plank(q+Up*.435f,.556f,.069f,.527f,Wood);
            Plank(back+Up*.746f,.539f,.195f,.07f,enamel);
            Plank(back+Up*.91f,.54f,.047f,.084f,Yellow);
            pieces.Range(first,points.Count,"Cadeira",q);
            // Copo com tampa e canudo. Nem todos os lugares estão ocupados.
            if(!shade && s==1)continue;
            first=points.Count;
            var cup=p+Up*.863f+(axis*.314f+across*.111f)*s;
            Ring(cup,Up,.057f,.077f,.186f,enamel,false,8);
            Ring(cup+Up*.178f,Up,.082f,.075f,.023f,Cream,true,8);
            if(!coffee)Ring(cup+Up*.2f,Up,.014f,.014f,.103f,Yellow,true,5);
            pieces.Range(first,points.Count,"Copo",cup);
        }
        first=points.Count;
        // As duas fachadas estreitas já têm marquise. Comida no tampo
        // distingue os destinos e mantém a visão entre a vitrine e a rua.
        var top=p+Up*.863f;
        if(service=='P')
        {
            Ring(top,Up,.261f,.277f,.024f,Teal,true,12);
            Ring(top+Up*.024f,Up,.247f,.242f,.049f,Wood,true,12);
            Ring(top+Up*.073f,Up,.207f,.207f,.007f,Yellow,true,12);
            for(int i=0;i<6;i++)
                Ring(top+Up*.08f+.137f*Axis(i*PI/3),Up,.039f,.039f,.009f,PaintRed,true,6);
        }
        if(service=='D')
        {
            Plank(top,.29f,.056f,.144f,Wood);
            foreach(int side in new[]{-1,1})
            {
                var jar=top+Up*.056f+across*(side*.072f);
                var tint=side==1?PaintRed:Yellow;
                Ring(jar,Up,.059f,.054f,.188f,tint,true,8);
                Ring(jar+Up*.188f,Up,.043f,.012f,.078f,Cream,true,8);
            }
        }
        if(service=='P'||service=='D')pieces.Range(first,points.Count,service=='P'?"Pizza":"Condimentos",top);
        if(!shade)return;
        first=points.Count;
        Ring(p+Up*.86f,Up,.037f,.034f,ParasolTip-.84f,Wood,true,8);
        // A cor das gomas acompanha o toldo da loja.
        var tip=p+Up*ParasolTip;
        for(int i=0;i<12;i++)
        {
            var a=Axis(i*PI/6);var b=Axis((i+1)*PI/6);
            var n=(a+b).normalized;
            var rim=p+Up*ParasolRim;
            var c=i%2==0?enamel:Cream;
            var u=rim+a*1.51f;var v=rim+b*1.51f;
            int k=points.Count;
            var normal=(Up+n*.30f).normalized;
            V(tip,normal,c);V(v,normal,c);V(u,normal,c);
            stone.Add(k);stone.Add(k+1);stone.Add(k+2);
            stone.Add(k);stone.Add(k+2);stone.Add(k+1);
            Panel((u+v)*.5f-Up*.091f,(v-u)*.5f,-Up*.092f,n,c*.96f);
        }
        Ring(tip,Up,.072f,.038f,.088f,Yellow,true,8);
        pieces.Range(first,points.Count,"Guarda-sol",p+Up*.86f);
    }

    // Cavalete de duas faces. Pequeno sol sobre o cardápio, na paleta da praça.
    void Specials(Vector3 p,Vector3 face)
    {
        var side=Vector3.Cross(Up,face);
        foreach(int s in new[]{-1,1})
        {
            var rise=Up-face*(.34f*s);
            var front=(face*s+Up*.34f).normalized;
            var mid=p+Up*.72f+face*(s*.19f);
            Panel(mid,side*(s*.48f),rise*.536f,front,Wood);
            Panel(mid+front*.01f,side*(s*.422f),rise*.47f,front,Bronze);
            foreach(int j in new[]{-1,1})
                Panel(mid+front*.021f+side*(j*.441f)-rise*.09f,side*(s*.039f),rise*.63f,front,Wood);
            var icon=mid+rise*.211f+front*.018f;
            Ring(icon,front,.152f,.152f,.017f,Yellow,true);
            for(int j=0;j<4;j++)
                Panel(mid+front*.024f-rise*(.047f+j*.091f),side*(s*(j%2==0?.31f:.21f)),rise*.017f,
                      front,j==3?PaintRed:Cream);
        }
        Box(p+Up*1.239f,face.z==0?.11f:1,.079f,face.z==0?1:.11f,Teal);
    }

    // Bicicleta no suporte em U. Rodas vazadas, quadro, selim e guidão.
    void Cycle(Vector3 p,Vector3 along)
    {
        var across=Vector3.Cross(Up,along);
        void Tube(Vector3 a,Vector3 b,float r,Color c)
        {
            var d=(b-a).normalized;
            var u=Abs(d.y)>.98f?along:Vector3.Cross(d,Up).normalized;
            var v=Vector3.Cross(d,u);
            int k=points.Count;
            for(int i=0;i<6;i++)
            {
                var n=u*Cos(i*PI/3)+v*Sin(i*PI/3);
                V(a+n*r,n,c);V(b+n*r,n,c);
                int j=k+2*i,h=k+(2*i+2)%12;
                stone.Add(j);stone.Add(h);stone.Add(j+1);
                stone.Add(h);stone.Add(h+1);stone.Add(j+1);
            }
        }
        Vector3 At(float x,float y)=>p+along*x+Up*y;
        var color=along.x==0?PaintRed:Yellow;
        var rear=At(-.571f,.37f);var front=At(.571f,.37f);
        var crank=At(-.105f,.318f);var post=At(-.24f,.863f);var fork=At(.36f,.82f);
        foreach(var hub in new[]{rear,front})
        {
            for(int i=0;i<16;i++)
            {
                Vector3 R(int j)=>along*Cos(j*PI/8)+Up*Sin(j*PI/8);
                Tube(hub+.34f*R(i),hub+.34f*R(i+1),.036f,Bronze);
                if(i%4==0)Tube(hub,hub+.324f*R(i),.009f,Cream);
            }
        }
        Tube(rear,crank,.029f,color);Tube(rear,post,.024f,color);
        Tube(crank,post,.031f,color);Tube(post,fork,.035f,color);
        Tube(crank,fork,.035f,color);Tube(front,fork,.031f,color);
        Tube(post,At(-.269f,1.03f),.024f,Bronze);
        Box(At(-.254f,1),along.x==0?.171f:.31f,.086f,along.x==0?.31f:.171f,Bronze);
        var bar=At(.30f,1.126f);
        Tube(fork,bar,.028f,Bronze);Tube(bar-across*.305f,bar+across*.305f,.028f,Bronze);
        var a=At(-.47f,0)-across*.221f;var b=a+along*.625f;
        var lift=Up*.71f;
        Tube(a,a+lift,.044f,Teal);Tube(b,b+lift,.044f,Teal);
        Tube(a+lift,b+lift,.044f,Teal);
    }
}
