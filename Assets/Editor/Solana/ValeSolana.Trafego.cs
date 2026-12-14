using System;
using System.IO;
using UnityEngine;
using static UnityEngine.Mathf;

// A frente local aponta para +Z. Cada lote de tráfego usa o material Cores
// do distrito. Toda a modelagem termina na importação da planta.
public sealed partial class ValeSolana
{
    const string FleetPrefix="Tráfego ";
    const string Vehicles="DHWTU";
    static readonly int[] Enamel={
        0xf2e3c7, 0xce4553, 0x52bca9, 0x41638c, 0xefa739,
        0x983c59, 0x719dd1, 0xefe9de, 0x38797c, 0xf17d59, 0x60617b, 0xa993cb
    };
    static readonly Color Rubber=Hue(0x232037), Trim=Hue(0x34334a),
        Chrome=Hue(0xcad5db), Glass=Hue(0x36415e), Glint=Hue(0x6885a2),
        Ivory=Hue(0xffedcd), Amber=Hue(0xffac39), Tail=Hue(0xfc3841);

    // A mancha do contato acompanha a orientação do chassi no canal azul.
    void Contact(Vector3 p,Vector3 nose,float halfWidth,float halfLength)
    {
        Vector2 a=new Vector2(p.x,p.z);
        var d=new Vector2(nose.x,nose.z)*(halfLength-halfWidth);
        Paint(a-d,a+d,'U',halfWidth);
    }

    void Vehicle(char kind,Vector3 at,float yaw,int paint)
    {
        bool bus=kind=='U', taxi=kind=='T', hatch=kind=='H', wagon=kind=='W';
        float w=bus?1.19f:wagon?.927f:hatch?.85f:.895f;
        float l=bus?5.765f:wagon?2.145f:hatch?1.94f:2.12f;
        if(!bus && (uint)paint>=Enamel.Length)throw new InvalidDataException("Cor de veículo inválida");
        var body=bus?paint switch {
            6=>Hue(0x27919a), 8=>Hue(0xca5049), 12=>Hue(0x396dab),
            _=>throw new InvalidDataException("Linha da Pacific desconhecida")
        }:Hue(Enamel[paint]);
        var right=Quaternion.Euler(0,yaw,0)*X;
        var nose=Vector3.Cross(right,Up);
        Contact(at,nose,w,l);

        Vector3 P(float x,float y,float z)=>new Vector3(x,y,z);
        Vector3 Rotate(Vector3 v)=>right*v.x+Up*v.y+nose*v.z;
        // Quatro cantos em ordem ao redor da face. Gerar também o sentido
        // correto para os passes de profundidade e sombra da URP.
        void Face(Vector3 a,Vector3 b,Vector3 c,Vector3 d,Vector3 outward,Color color,float alpha=1)
        {
            var n=Vector3.Cross(b-a,d-a);
            if(Vector3.Dot(n,outward)<0){n=-n;(b,d)=(d,b);}
            n=Rotate(n);
            Quad(stone,points.Count);
            V(at+Rotate(a),n,color,default,alpha);V(at+Rotate(b),n,color,default,alpha);
            V(at+Rotate(d),n,color,default,alpha);V(at+Rotate(c),n,color,default,alpha);
            if(color==Glass)TagPanel(4);
        }
        void Plate(Vector3 p,Vector3 a,Vector3 b,Vector3 normal,Color c,float alpha=1)
            =>Face(p-a-b,p+a-b,p+a+b,p-a+b,normal,c,alpha);
        void Front(int s,float x,float y,float z,float width,float height,Color c,float alpha=1)
            =>Plate(P(x,y,s*z),X*(width*.5f),Up*(height*.5f),Z*s,c,alpha);
        void Side(int s,float x,float y,float z,float width,float height,Color c,float alpha=1)
            =>Plate(P(x*s,y,z),Z*(width*.5f),Up*(height*.5f),X*s,c,alpha);
        void Block(Vector3 p,float width,float height,float depth,Color c)
        {
            var a=X*(width*.5f);var b=Up*(height*.5f);var d=Z*(depth*.5f);
            Plate(p+b,a,d,Up,c);
            for(int s=-1;s<=1;s+=2){
                Plate(p+s*a,d,b,s*X,c);Plate(p+s*d,a,b,s*Z,c);
            }
        }

        // Seções horizontais com chanfro nas quatro quinas.
        var ring=new Vector3[8];
        void Belt(float y,float width,float rear,float front,float bevel,Color color,bool start=false)
        {
            var last=ring[7];
            for(int i=0;i<8;i++){
                int x=i==0||i>=5?-1:1;
                int z=i<=2||i==7?1:-1;
                float corner=(i==0||i==1||i==4||i==5)?bevel:0;
                var current=P(x*(width-corner),y,(z>0?front:rear)-z*(bevel-corner));
                var old=ring[i];
                var prev=i==0?P(-width,y,front-bevel):ring[i-1];
                ring[i]=current;
                if(!start){
                    var n=P((prev.x+current.x)*.5f,0,(prev.z+current.z-rear-front)*.5f);
                    Face(last,old,current,prev,n,color);
                }
                last=old;
            }
        }
        void Roof(Color col)
        {
            Face(ring[0],ring[1],ring[4],ring[5],Up,col);
            Face(ring[1],ring[2],ring[3],ring[4],Up,col);
            Face(ring[5],ring[6],ring[7],ring[0],Up,col);
        }
        void Axle(float z,float r)
        {
            int sides=bus?16:12;
            for(int s=-1;s<=1;s+=2){
                Vector3 center=P(s*(w+.025f),r,z);
                var outward=X*s;
                var normal=Rotate(outward);
                // Compartilhar os vértices das calotas e dos pneus.
                int first=points.Count;
                V(at+Rotate(center+outward*.012f),normal,Trim);
                for(int i=0;i<sides;i++){
                    float a=s*i*2*PI/sides;
                    var unit=P(0,Cos(a),Sin(a));
                    var spoke=unit*r;
                    var end=center+spoke;
                    V(at+Rotate(end-outward*.19f),Rotate(unit),Rubber);
                    V(at+Rotate(end),Rotate(unit+outward),Rubber);
                    V(at+Rotate(center+spoke*.63f),normal,Rubber);
                    V(at+Rotate(center+spoke*.61f+outward*.006f),normal,Chrome);
                    V(at+Rotate(center+spoke*(i%2==0?.31f:.46f)+outward*.009f),normal,Glint);
                }
                for(int i=0;i<sides;i++){
                    int a=first+1+i*5,b=first+1+(i+1)%sides*5;
                    for(int j=0;j<4;j++){
                        stone.Add(a+j);stone.Add(b+j);stone.Add(a+j+1);
                        stone.Add(a+j+1);stone.Add(b+j);stone.Add(b+j+1);
                    }
                    stone.Add(a+4);stone.Add(b+4);stone.Add(first);
                }
            }
        }

        // Letras de cinco linhas. Cada sequência de pixels acesos é uma face.
        void Sign(int s,string text,float y,float size,float depth,Color ink)
        {
            float x=(text.Length*4-2)*.5f;
            foreach(char ch in text){
                int bits=ch switch{
                    '0'=>0b111_101_101_101_111, '6'=>0b111_100_111_101_111,
                    '8'=>0b111_101_111_101_111, '1'=>0b010_110_010_010_111,
                    '2'=>0b111_001_111_100_111, 'S'=>0b111_100_111_001_111,
                    'O'=>0b010_101_101_101_010, 'L'=>0b100_100_100_100_111,
                    'A'=>0b010_101_111_101_101, 'N'=>0b101_111_111_111_101,
                    'P'=>0b111_101_111_100_100, 'Y'=>0b101_101_010_010_010,
                    'V'=>0b101_101_101_101_010, 'I'=>0b111_010_010_010_111,
                    'T'=>0b111_010_010_010_010, 'X'=>0b101_101_010_101_101,
                    _=>0
                };
                for(int row=0;row<5;row++){
                    int data=(bits>>(12-3*row))&7;
                    if(data==0)continue;
                    float pos=y+(2-row)*size;
                    if(data==5){
                        Front(s,s*x*size,pos,depth,size,size,ink,.35f);
                        Front(s,s*(x-2)*size,pos,depth,size,size,ink,.35f);
                    }else{
                        float center=data==4?0:data==1?2:data==6?.5f:1;
                        int width=data==7?3:data==6?2:1;
                        Front(s,s*(x-center)*size,pos,depth,width*size,size,ink,.35f);
                    }
                }
                x-=4;
            }
        }

        if(!bus)
        {
            float h=hatch?1.51f:wagon?1.61f:1.415f;
            float sill=wagon?.91f:.842f;
            float rear=wagon?-1.97f:hatch?-1.78f:-1.51f;
            float back=wagon?-1.83f:hatch?-1.49f:-.974f;
            float front=hatch?1.10f:1.01f,top=hatch?.53f:.406f;
            float glass=w-.058f,crown=w-.183f;
            Belt(.185f,w-.08f,-l+.11f,l-.11f,.15f,Trim,true);
            Belt(.31f,w,-l,l,.135f,Trim);
            Belt(.428f,w,-l,l,.135f,body*.8f);
            Belt(.476f,w,-l,l,.135f,Trim);
            Belt(sill-.12f,w,-l,l,.135f,body);
            Belt(sill-.033f,w-.026f,-l+.068f,l-.14f,.127f,body);
            Belt(sill,glass,rear,front,.067f,body);
            Belt(h-.058f,crown,back,top,.067f,Glass);
            Belt(h,crown-.07f,back+.055f,top-.055f,.052f,body);
            Roof(body);
            for(int s=-1;s<=1;s+=2){
                Axle(s*(hatch?1.227f:1.34f),wagon?.343f:.312f);
                Front(s,0,.595f,l+.007f,w*2-.28f,.20f,s>0?Trim:body*.69f);
                Front(s,0,.383f,l+.012f,.41f,.12f,Ivory);
                Front(s,0,.402f,l+.016f,.28f,.026f,Trim);
                for(int k=-1;k<=1;k+=2){
                    Front(s,k*(w-.35f),.595f,l+.012f,.375f,.145f,s>0?Ivory:Tail,s>0?.75f:.82f);
                    Front(s,k*(w-.189f),.599f,l+.018f,.069f,.13f,Amber,.79f);
                }
                Side(s,w+.005f,sill-.175f,.61f,.185f,.031f,Chrome);
                Side(s,w+.005f,sill-.175f,-.485f,.185f,.031f,Chrome);
                Side(s,w+.005f,.5f,0,1.92f,.03f,Chrome);
                // Montantes acompanham a inclinação real das janelas.
                void Pillar(float z0,float z1,float width,Color tint)
                {
                    var p=P(s*(glass+.006f),sill,z0);
                    var q=P(s*(crown+.006f),h-.058f,z1);
                    Plate((p+q)*.5f,Z*(width*.5f),(q-p)*.5f,s*X,tint);
                }
                Pillar(front-.114f,top-.114f,.09f,body);
                Pillar(rear+.141f,back+.141f,.145f,body);
                Pillar(-.235f,-.235f,.083f,Trim);
                if(wagon)Pillar(-1.16f,-1.075f,.066f,body);
                Pillar(.09f,.31f,.083f,Glint); TagPanel(-4);
                Block(P(s*(w+.015f),sill+.058f,front-.24f),.213f,.117f,.145f,body);
                Side(s,w+.124f,sill+.07f,front-.24f,.124f,.036f,Chrome);
                // Reflexo estilizado no para-brisa e no vidro traseiro.
                var p=P(0,sill,s>0?front:rear);
                var q=P(0,h-.058f,s>0?top:back);
                Plate((p+q)*.5f+P(.289f,.005f,.005f*s),X*.045f,(q-p)*.46f+X*.136f,Z*s,Glint); TagPanel(-4);
                if(wagon)Block(P(s*(crown-.135f),h+.047f,-.705f),.06f,.098f,1.85f,Trim);
            }
            Front(1,0,.598f,l+.015f,.54f,.035f,Chrome);
            Front(-1,0,.62f,l+.014f,.16f,.052f,Chrome);
            if(taxi){
                Block(P(0,h+.021f,-.28f),.69f,.045f,.31f,Trim);
                Block(P(0,h+.132f,-.28f),.58f,.18f,.235f,Ivory);
                Sign(1,"TAXI",h+.132f,.029f,-.158f,Rubber);
                Sign(-1,"TAXI",h+.132f,.029f,.402f,Rubber);
                for(int s=-1;s<=1;s+=2)
                for(int i=-4;i<=4;i++)
                    Side(s,w+.008f,.583f+(i&1)*.061f,i*.084f,.084f,.062f,Trim);
            }
            else if(!wagon && (paint&1)==0)
                Plate(P(0,h+.006f,-.21f),X*.442f,Z*.306f,Up,Glass);
            return;
        }

        // Pacific Line. Portas para a calçada direita e caixas de ventilação
        // visíveis na construção. Os detalhes são pintados na malha do setor.
        Belt(.175f,w-.055f,-l+.04f,l-.04f,.087f,Trim,true);
        Belt(.42f,w,-l,l,.09f,Trim);
        Belt(1.27f,w,-l,l,.09f,body);
        Belt(1.375f,w,-l,l,.09f,paint==8?Hue(0x65cbd1):Hue(0xff7351));
        Belt(1.428f,w,-l,l,.09f,Amber);
        Belt(1.536f,w,-l,l,.09f,body);
        Belt(2.728f,w,-l,l,.09f,Rubber);
        Belt(2.82f,w,-l,l,.09f,body);
        Belt(2.884f,w,-l,l,.09f,Hue(0xef5160));
        Belt(3.033f,w,-l,l,.09f,Ivory);
        Belt(3.117f,w-.095f,-l+.09f,l-.09f,.08f,Ivory);
        Roof(Ivory);
        Axle(-3.22f,.44f);Axle(3.35f,.44f);

        Front(1,0,1.652f,l+.004f,2.146f,1.224f,Rubber);
        Sign(1,paint==6?"06 SOLANA":paint==8?"08 PLAYA":"12 VISTA",2.5f,.055f,l+.022f,Amber);
        Sign(-1,paint.ToString("00"),2.13f,.151f,l+.022f,Amber);
        for(int s=-1;s<=1;s+=2){
            Front(s,0,.289f,l+.008f,.474f,.149f,Amber);
            Front(s,0,.72f,l+.009f,1.275f,.438f,Trim);
            for(int i=-1;i<=1;i++)Front(s,0,.72f+.117f*i,l+.015f,1.19f,.032f,Glint);
            Front(s,0,.439f,l+.009f,2.18f,.042f,Chrome);
            for(int k=-1;k<=1;k+=2){
                Front(s,k*.859f,.73f,l+.012f,.32f,.22f,s>0?Ivory:Tail,.59f);
                Front(s,k*1.055f,.75f,l+.013f,.067f,.218f,Amber,.65f);
                Front(s,k*.973f,2.969f,l+.012f,.127f,.075f,s>0?Amber:Tail,.66f);
            }
            // Para-brisa bipartido, palhetas e espelhos.
            Front(1,s*.546f,1.66f,l+.008f,1.048f,1.168f,Glass);
            Front(1,s*.546f,2.16f,l+.013f,1.04f,.074f,Glint); TagPanel(-4);
            Plate(P(s*.57f,1.67f,l+.015f),X*.046f,Up*.54f+X*.276f,Z,Glint); TagPanel(-4);
            Plate(P(s*.58f,1.253f,l+.02f),Up*.024f,X*.346f+Up*.18f*s,Z,Trim);
            Block(P(s*1.249f,2.391f,l-.313f),.27f,.06f,.096f,Trim);
            Block(P(s*1.342f,2.206f,l-.313f),.159f,.355f,.177f,Rubber);
            Side(s,w+.006f,.538f,-4.729f,1.39f,.52f,Trim);
            for(int i=0;i<4;i++)Side(s,w+.012f,.36f+i*.118f,-4.729f,1.28f,.034f,Glint);
            for(int j=0;j<8;j++){
                float z=-4.87f+j*1.39f;
                if(s>0 && (j==3||j==7)){
                    Side(s,w+.01f,1.47f,z,1.26f,2.377f,Trim);
                    for(int k=-1;k<=1;k+=2){
                        Side(s,w+.02f,1.488f,z+.305f*k,.539f,2.197f,Glass);
                        Side(s,w+.025f,1.349f,z+.305f*k,.54f,.124f,Amber);
                    }
                    Side(s,w+.022f,.31f,z,1.21f,.073f,Chrome);
                    continue;
                }
                Side(s,w+.008f,2.13f,z,1.30f,1.035f,Glass);
                Side(s,w+.014f,2.511f,z,1.297f,.063f,Glint); TagPanel(-4);
                Plate(P(s*(w+.017f),2.022f,z+.13f),Z*.041f,Up*.393f+Z*.21f,s*X,Glint); TagPanel(-4);
                if(j%3==0)Side(s,w+.012f,2.955f,z,.149f,.074f,Amber,.68f);
            }
            // Emblema do sol no mar.
            Side(s,w+.017f,.867f,1.409f,1.456f,.061f,Ivory);
            for(int j=0;j<3;j++)Side(s,w+.018f,.97f+j*.073f,1.409f,.65f-.13f*j,.056f,Amber);
            Block(P(0,3.157f,s*3.702f),1.16f,.083f,.877f,Chrome);
        }
        Block(P(0,3.212f,0),1.814f,.216f,3.55f,Chrome);
        Plate(P(0,3.332f,0),X*.733f,Z*1.538f,Up,Trim);
        for(int j=-6;j<=6;j++)Plate(P(0,3.341f,j*.226f),X*.714f,Z*.046f,Up,Glint);
    }
}
