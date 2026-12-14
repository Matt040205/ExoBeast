// Node 22+. Gera mapas de dados para Pacifico.shader sem dependências externas.
// Executar na raiz do projeto. O jogo apenas lê os mapas já importados.
import {writeFileSync} from 'node:fs';
import {deflateSync, crc32} from 'node:zlib';

const {PI, sin, cos, floor, round, min, max, sqrt} = Math;
const limitar = x => min(1, max(0, x));
const misturar = (a,b,t) => a + (b-a)*t;
function suave(a,b,x) {
    const k = limitar((x-a)/(b-a));
    return k*k*(3-2*k);
}

// RGBA de 8 bits, sem correção de gama.
function gravar(nome,w,h,dados) {
    function inteiro(x) { const a=Buffer.alloc(4); a.writeUInt32BE(x); return a; }
    function bloco(tipo,dados) {
        const corpo=Buffer.concat([Buffer.from(tipo),dados]);
        return Buffer.concat([inteiro(dados.length),corpo,inteiro(crc32(corpo))]);
    }
    const cab=Buffer.concat([inteiro(w),inteiro(h),Buffer.from([8,6,0,0,0])]);
    const linha=w*4, raw=Buffer.alloc((linha+1)*h);
    for(let y=0;y<h;y++) raw.set(dados.subarray(y*linha,(y+1)*linha),1+y*(linha+1));
    const png=Buffer.concat([Buffer.from([137,80,78,71,13,10,26,10]),bloco('IHDR',cab),
        bloco('IDAT',deflateSync(raw,{level:8})),bloco('IEND',Buffer.alloc(0))]);
    writeFileSync('Assets/Mapas/Solana/'+nome+'.png',png);
    console.log(nome,w,h,png.length);
}

let semente=781;
function sorte() {
    semente=(Math.imul(semente,1664525)+1013904223)>>>0;
    return semente/4294967296;
}
const tabela=Float32Array.from({length:65536},()=>sorte()-.5);
function ruido(x,y,periodo=256) {
    const i=floor(x),j=floor(y),a=i&(periodo-1),b=(i+1)&(periodo-1);
    const c=(j&(periodo-1))*256,d=((j+1)&(periodo-1))*256;
    const u=suave(0,1,x-i),v=suave(0,1,y-j);
    return misturar(misturar(tabela[c+a],tabela[c+b],u),misturar(tabela[d+a],tabela[d+b],u),v);
}
function ondular(x,y) {
    return 14*ruido(x*.032,y*.039)+6.3*ruido(x*.081,y*.118)+2.5*ruido(x*.241,y*.292)+1.1*ruido(x*.47,y*.53);
}

// Coordenadas do estudo de arte. O sol fica em (843,512) e o horizonte em y=735.
// O contorno continua através do meridiano oposto ao sol.
const volta=5400;
function cumulos(nome,w,h,topo,altura,escala,grupos) {
    const fx=w/volta,fy=h/altura, px=new Uint8ClampedArray(w*h*4);
    const z=new Float32Array(w*h).fill(-1000);
    const idx=(x,y)=>y*w+(x&(w-1));
    function elipsoide(cx,cy,r,d,ax,ay) {
        const a=r*ax*fx,b=r*ay*fy;
        cx=(cx-843+volta/2)*fx;
        cy=(cy-topo)*fy;
        for(let y=max(0,floor(cy-b));y<min(h,cy+b+1);y++){
            const k=1-(y-cy)**2/(b*b);
            for(let x=floor(cx-a);x<cx+a+1;x++){
                const f=k-(x-cx)**2/(a*a);
                if(f<0)continue;
                const p=idx(x,y);
                z[p]=max(z[p],d+r*sqrt(f));
            }
        }
    }
    for(const [cx,cy,r,ax=1,ay=1,d=0] of grupos){
        elipsoide(cx,cy,r,d,ax,ay);
        for(let j=0;j<15;j++){
            const ang=j*2.39996+sorte()*.55,q=r*(.1+.34*sorte()),m=.76+sorte()*.17;
            const a=cx+r*ax*cos(ang)*m,b=cy+r*ay*sin(ang)*m,t=d+r*(sorte()*.68-.21);
            elipsoide(a,b,q,t,ax*.93,ay);
            if(q>6)for(let n=0;n<6;n++){
                const v=sorte()*PI*2;
                elipsoide(a+cos(v)*q*.83*ax,b+sin(v)*q*.88*ay,q*(.15+sorte()*.31),t+sorte()*q*.48,ax,ay);
            }
        }
    }
    // Duas soluções de luz rasante por texel. O shader interpola de acordo com o
    // lado do sol. A sombra própria de cada gomo vem do relevo dos vizinhos.
    function iluminar(dir,x,y,t,a,b,m,detalhe,base) {
        const face=(a*dir*.78-b*.62-.21)*m;
        let oclusao=0,borda=0;
        for(let k=2;k<126;k=k*1.62+1){
            const l=k*escala,xx=round(x+dir*l*.84*fx),yy=round(y-l*.54*fy);
            const q=yy<0?-1000:z[idx(xx,yy)];
            if(q<-900){borda=1-suave(1,18,k);break}
            oclusao=max(oclusao,suave(.025,.47,(q-t)/l+.14));
        }
        const sol=face+detalhe-oclusao*.56;
        const tom=base+.33*face+.56*suave(-.77,-.67,sol)+.49*suave(-.42,-.34,sol)
            +1.42*suave(-.08,.005,sol)+.94*suave(.24,.3,sol)+.42*suave(.5,.61,sol);
        return misturar(tom,6,borda*.86)/6;
    }
    for(let j=0;j<h;j++)for(let i=0;i<w;i++){
        const u=(i-w/2)/fx/escala+60,v=j/fy/escala;
        const emenda=1-suave(0,96,i),ciclo=volta/escala;
        let dx=ondular(u,v),dy=ondular(u+99,v+78);
        if(emenda>0){
            dx=misturar(dx,ondular(u+ciclo,v),emenda);
            dy=misturar(dy,ondular(u+ciclo+99,v+78),emenda);
        }
        const x=round(i+fx*escala*dx),y=round(j+fy*escala*dy);
        if(y<1||y>=h-1)continue;
        const p=idx(x,y),t=z[p];
        if(t<-900)continue;
        const a=(z[idx(x-1,y)]-z[idx(x+1,y)])*.5*fx,b=(z[p-w]-z[p+w])*.5*fy,m=1/sqrt(a*a+b*b+1);
        let detalhe=ruido(u*.056,v*.071)*.1+ruido(u*.16,v*.2)*.06;
        let variacao=.39*ruido(u*.017,v*.021)+.19*ruido(u*.062,v*.084);
        if(emenda>0){
            const outro=u+ciclo;
            detalhe=misturar(detalhe,ruido(outro*.056,v*.071)*.1+ruido(outro*.16,v*.2)*.06,emenda);
            variacao=misturar(variacao,.39*ruido(outro*.017,v*.021)+.19*ruido(outro*.062,v*.084),emenda);
        }
        const nivel=(j/fy+topo)/(nome==='Cumulos'?669:735);
        const base=.34+limitar((1-nivel)*1.14)*1.54+.54*suave(.77,.99,nivel)+variacao;
        const q=(j*w+i)*4;
        px[q]=255*iluminar(-1,x,y,t,a,b,m,detalhe,base);
        px[q+1]=255*iluminar(1,x,y,t,a,b,m,detalhe,base);
        px[q+2]=255*limitar(.5+.45*m*b);
        px[q+3]=255;
    }
    gravar(nome,w,h,px);
}
// Grandes formações do poente, vãos livres em torno do disco e massas mais
// espaçadas no lado frio. Cada entrada indica centro, raio, proporções e relevo.
cumulos('Cumulos',8192,1024,-60,810,1.12,[
    [-102,210,162,1.21,.84],[98,265,129,1.12,1.2,12],[213,323,105,.92,1.05,24],
    [329,375,93,1.1,1.03,12],[411,423,64,1.41,.85,70],[519,461,59,1.25,.84,13],
    [631,490,36,1.55,.64],[424,505,42,4.99,.81,53],[203,465,99,1.64,1,75],
    [82,409,86,1.22,1.2,121],[-51,390,146,1.25,1.14,120],[-240,395,162,1.06,.84,62],
    [-123,548,68,3.9,.66,119],[206,557,44,3.6,.63,73],
    [1500,405,154,1.13,1.09],[1379,351,107,1.03,1.02],[1309,454,90,1.1,1.14,20],
    [1226,489,96,.94,1.08],[1161,532,63,1,.95,50],[1067,554,53,1.12,.9],
    [1306,586,78,3.3,.8,65],[1570,580,107,1.7,.96,60],[1568,460,91,1,1,128],
    [1028,588,36,2,.47,20],[1722,515,74,1.25,.9],[1811,547,53,1.6,.83],
    [1506,618,40,7,.61],[1972,306,35,2.4,.68],[2021,311,18,4,.45],
    [2148,510,46,2,.66],[2298,473,96,1.21,.94],[2458,366,144,1.1,1.08],
    [2604,408,95,1.23,1.2],[2376,517,83,1.42,.94,92],[2518,528,103,1.52,.8,81],
    [2702,529,76,1.71,.75],[2475,600,46,6.67,.58],[2770,574,37,3,.57,65],
    [2973,212,46,1.5,.77],[2901,233,29,2.13,.75],[2992,244,20,6,.49],
    [3140,453,36,2,.81],[3300,401,109,1.22,1.23],[3441,368,140,1,1.08],
    [3442,489,124,1.45,.79,120],[3266,497,53,2,.91,90],[3512,547,66,3.62,.85],
    [-1736,453,99,1.68,1.18],[-1563,501,71,1.53,.81],[-1614,561,50,4.56,.56,34],
    [-1194,311,48,2.4,.96],[-1282,342,28,2.7,.69],[-1150,340,26,3.19,.63],
    [-1126,541,81,1.64,.81],[-960,478,92,1,.92],[-811,350,145,1,1.32],
    [-935,517,70,1.74,.91,80],[-772,493,103,1.16,.91,74],[-620,488,65,1.57,1],
    [-808,550,56,5.1,.62,54],[-479,516,37,2.28,.58]
]);

const baixas=[
    [502,506,24,3,.56],[569,503,30,1.7,.75],[632,507,18,2.1,.6],[546,517,14,8,.5],
    [422,520,9,4,.36],[683,514,8,3,.49],[-198,403,101,1.67,.8],[-61,408,78,1.09,.8],
    [2,426,55,1.36,.71],[136,447,34,1.54,.68],[40,464,32,5.32,.54],[203,464,26,2.92,.36],
    [1358,460,33,1.51,.8],[1245,482,25,2.7,.55],[1400,483,32,3.7,.67]
];
for(let x=1620;x<5000;x+=395+352*sorte()){
    const y=366+200*sorte(),r=23+44*sorte();
    baixas.push([x,y,r,1.52,.83],[x+r*1.39,y+.42*r,r*.69,1.82,.74],
        [x-r*1.34,y+.52*r,r*.61,1.33,.67],[x,y+r*.78,r*.52,5.75,.59]);
}
cumulos('NuvensBaixas',4096,512,210,540,.66,baixas);

// Vento sem costura em RG. B guarda cirros longos, A guarda filetes de contraluz.
const n=1024, vento=new Uint8ClampedArray(n*n*4);
for(let y=0;y<n;y++)for(let x=0;x<n;x++){
    for(let k=0;k<2;k++){
        let v=.5;
        for(let p=8;p<=128;p*=2)v+=ruido(x*p/n+k*3,y*p/n+k*5,p)*6/p;
        vento[(y*n+x)*4+k]=v*255;
    }
}
for(let i=0;i<112;i++){
    const canal=i<69?2:3,cx=sorte()*n,cy=sorte()*n;
    const w=15+sorte()**2*165,h=2+sorte()*10,inclinacao=(sorte()-.5)*.32;
    for(let j=0;j<19;j++){
        const m=j?sorte()-.5:0,a=j?sorte()*.19+.03:.55;
        const off=j?(sorte()-.5)*1.17:0,b=j?.07+sorte()*.31:.34;
        const alpha=70+165*sorte();
        for(let x=floor(cx+(m-a)*w);x<=cx+(m+a)*w;x++){
            const u=(x-cx)/w;
            const y0=cy+(u*inclinacao*w)+(off+u*u*.84)*h;
            const r=b*h*(1-((u-m)/a)**2);
            for(let y=floor(y0-r);y<=y0+r+1;y++){
                const q=(((y&1023)*n)+(x&1023))*4+canal;
                vento[q]=max(vento[q],alpha*limitar(r+.6-Math.abs(y-y0)));
            }
        }
    }
}
gravar('Cirros',n,n,vento);
