using System;
using System.IO;
using UnityEditor;
using UnityEngine;
using static UnityEngine.Mathf;

internal sealed partial class PlantarSolana
{
    const string BlockMenu="Tools/ExoBeast/Solana/Urbanizar jardins";
    const string PlanterMenu="Tools/ExoBeast/Solana/Padronizar floreiras das calçadas";
    const string PavementMenu="Tools/ExoBeast/Solana/Recompor calçadas dos demais quarteirões";
    const string VistaMenu="Tools/ExoBeast/Solana/Canteiros do Vista Palms";
    const string ShopsMenu="Tools/ExoBeast/Solana/Calçadas do Photo Lab e Kings";
    static readonly Rect ShopsRow=Rect.MinMaxRect(151.45f,-92.75f,160.65f,74.65f);
    static readonly Rect SunsetCorner=Rect.MinMaxRect(142.31f,52.12f,148f,72.34f);
    static readonly Rect VistaFront=Rect.MinMaxRect(118.8f,-40.85f,126.22f,40.2f);

    // Lote original a pavimentar e área útil da floreira, em X/Z. A largura
    // acompanha a dos coqueiros, com recuo maior nos passeios largos.
    internal readonly struct SidewalkBed
    {
        internal readonly Rect lot,frame;
        internal readonly Vector2? tree;
        // A cena usa o pivô na chave da peça. Prolongar uma extremidade
        // preserva essa referência e os deslocamentos feitos no Editor.
        internal readonly Vector2 pivot;
        internal SidewalkBed(float x,float z,float u,float v,Rect? space=null,Vector2? tree=null,Vector2? pivot=null)
        {
            lot=Rect.MinMaxRect(x,z,u,v);
            var room=space??lot;
            bool alongX=room.width>room.height;
            var size=Vector2.Min(room.size-Vector2.one*.12f,
                alongX?new Vector2(6.3f,2):new Vector2(2,6.3f));
            frame=new Rect(room.center-size*.5f,size);
            this.tree=tree;
            this.pivot=pivot??frame.center;
        }

        internal bool NearTrunk(float x,float z)=>
            tree.HasValue && (tree.Value-new Vector2(x,z)).sqrMagnitude<.38f*.38f;
    }

    // A máscara de piso, a forração e a malha 09 usam as mesmas reservas.
    // As reservas dos troncos seguem ValeSolana.Fixtures e Coqueiros.solanapalmas.
    internal static readonly SidewalkBed[] SidewalkBeds={
        // Mirage, Octane e alameda do comércio
        new SidewalkBed(65.35f,-38.1f,69.2f,-36.63f,pivot:new Vector2(67.94f,-37.365f)),
        new SidewalkBed(62.14f,-38.07f,63.86f,-36.52f,tree:new Vector2(63,-37)),
        new SidewalkBed(63,-3.53f,65,-.47f,tree:new Vector2(64,-2)),
        new SidewalkBed(62.25f,-14.47f,68.86f,-12.52f,Rect.MinMaxRect(62.75f,-14.47f,68.86f,-12.52f),pivot:new Vector2(64.695f,-13.495f)),
        new SidewalkBed(62.24f,-9.47f,69.45f,-6.94f,tree:new Vector2(65.32f,-8.11f)),
        new SidewalkBed(65.72f,-4.26f,69.45f,2.37f),
        // A pista sul do Octane é área de manobra até a esquina.
        new SidewalkBed(104.81f,-13.84f,107.09f,-10.53f,pivot:new Vector2(105.885f,-11.38f)),
        // Star Arcade. Uma única ilha lateral deixa a ligação com o abrigo livre.
        new SidewalkBed(84.3f,36.86f,90.2f,39.76f,Rect.MinMaxRect(88.56f,36.86f,90.2f,39.76f)),
        // Entrada do Sunset Swim
        new SidewalkBed(46.64f,15.55f,51.95f,18.94f),
        new SidewalkBed(56.25f,15.55f,60.12f,18.94f),
        // Mariposa e passagem lateral
        new SidewalkBed(91.62f,56.79f,93.14f,63.27f),
        new SidewalkBed(91.62f,65.92f,93.14f,73.89f),
        // Garagem da casa 719 de X 95,17 a 102,08. Passagem do carro e varanda.
        new SidewalkBed(109.27f,52.61f,113.76f,54.62f,pivot:new Vector2(110.27f,53.615f)),
        new SidewalkBed(120.12f,53.29f,121.88f,56.71f,tree:new Vector2(121,55)),
        new SidewalkBed(117.44f,66.13f,119.34f,71.62f,tree:new Vector2(118.6f,69.7f)),
        // Sunset Court
        new SidewalkBed(126.65f,53.92f,131.6f,57.15f),
        new SidewalkBed(134,53.92f,140.2f,57.15f),
        new SidewalkBed(142.6f,53.92f,146.39f,57.15f),
        // Vista Palms, Pacific Villas e esquina do Kings
        // A última perna do NavMesh da Ponte passa em X 121,9 a 122,2.
        // Bolsões na faixa de serviço, com uma abertura no acesso ao diner.
        new SidewalkBed(118.94f,-25.65f,120.84f,-20.95f),
        new SidewalkBed(118.94f,-16.15f,120.84f,-12.35f),
        new SidewalkBed(120.25f,25.06f,122.25f,28.86f),
        new SidewalkBed(144.52f,37,149.32f,40)
    };

    // Limpar também a forração salva das ilhas que deram lugar a acessos.
    static readonly Rect[] Reopened={
        Rect.MinMaxRect(91.8f,-38.63f,97.62f,-37.37f),
        Rect.MinMaxRect(95.61f,52.74f,98.46f,54.9f),
        Rect.MinMaxRect(100.86f,52.74f,103.38f,54.9f),
        Rect.MinMaxRect(94.15f,37.65f,97.61f,39.76f),
        Rect.MinMaxRect(120.25f,-30.45f,122.25f,-26.65f),
        Rect.MinMaxRect(120.25f,-24.75f,122.25f,-20.95f),
        Rect.MinMaxRect(120.25f,-16.15f,122.25f,-12.35f)
    };

    [MenuItem(PlanterMenu,true)]
    [MenuItem(PavementMenu,true)]
    [MenuItem(ShopsMenu,true)]
    [MenuItem(VistaMenu,true)]
    [MenuItem(BlockMenu,true)]
    static bool CanPlant()=>Available() && File.Exists(Layout);

    // A carta é lida tanto pelo plantio como pelos três materiais de piso.
    // Preserva o desgaste azul, a mata e as ilhas fora dos lotes desenhados.
    [MenuItem(BlockMenu)]
    static void UpdateBlocks()=>PaintBlocks(null);

    [MenuItem(PlanterMenu)]
    static void UpdatePlanters()
    {
        // Incluir a franja de meio texel da antiga mancha de gramado.
        bool Inside(Vector2 p)
        {
            foreach(var lot in Reopened)if(lot.Contains(p))return true;
            foreach(var bed in SidewalkBeds)
            {
                var r=bed.lot;
                if(p.x>=r.xMin-.21f && p.x<=r.xMax+.21f && p.y>=r.yMin-.21f && p.y<=r.yMax+.21f)
                    return true;
            }
            return false;
        }
        PaintBlocks(Inside,true);
    }

    [MenuItem(VistaMenu)]
    static void UpdateVista()=>PaintBlocks(VistaFront.Contains);

    [MenuItem(ShopsMenu)]
    static void UpdateShops()=>PaintBlocks(p=>ShopsRow.Contains(p) || SunsetCorner.Contains(p));

    // Os retoques das duas frentes e a praça da orla têm plantio próprio.
    [MenuItem(PavementMenu)]
    static void UpdatePavement()=>PaintBlocks(p=>
        p.x>=40.85f && !VistaFront.Contains(p) && !ShopsRow.Contains(p) && !SunsetCorner.Contains(p)
        && !(p.x>=43 && p.x<68.1f && p.y>=63 && p.y<80)
        && !(p.x>126 && p.x<150 && p.y>=-74 && p.y<=40),true);

    static void PaintBlocks(Predicate<Vector2> area,bool groundOnly=false)
    {
        if(!CanPlant())return;
        const string path=Folder+"Quadras.png";
        var tex=new Texture2D(2,2,TextureFormat.RGB24,false,true);
        try
        {
            if(!tex.LoadImage(File.ReadAllBytes(path)))throw new InvalidDataException(path);
            int n=tex.width;
            if(n!=tex.height || n<512)throw new InvalidDataException(path);
            float unit=208f/n;
            var pixels=tex.GetPixels32();
            const int turf=1,concrete=0,mosaic=2;
            // Reconstruir só o canal dos gramados urbanos. A carta antiga tinha
            // faixas contínuas por baixo das lojas e até sobre a guia. Preservar
            // a vegetação da encosta, o desgaste e a paginação dos ladrilhos.
            int first=Max(0,CeilToInt((40.85f+40)/unit-.5f));
            for(int j=0;j<n;j++)
            for(int i=first;i<n;i++)
            {
                var world=new Vector2((i+.5f)*unit-40,(j+.5f)*unit-112);
                if(area==null || area(world))pixels[j*n+i].r=0;
            }

            // Atribuição absoluta na faixa da borda para que repintar seja idempotente.
            void Paint(int surface,float x,float z,float u,float v,float r,float width=0)
            {
                bool line=width>0;
                if(!line)r=Min(r,Min(u-x,v-z)*.5f);
                var start=new Vector2(x,z);
                var span=new Vector2(u-x,v-z);
                float inv=1/Max(span.sqrMagnitude,.0001f);
                float pad=width+.32f;
                int left=Max(0,FloorToInt((Min(x,u)-pad+40)/unit));
                int right=Min(n-1,CeilToInt((Max(x,u)+pad+40)/unit));
                int bottom=Max(0,FloorToInt((Min(z,v)-pad+112)/unit));
                int top=Min(n-1,CeilToInt((Max(z,v)+pad+112)/unit));
                for(int j=bottom;j<=top;j++)
                for(int i=left;i<=right;i++)
                {
                    var world=new Vector2((i+.5f)*unit-40,(j+.5f)*unit-112);
                    if(area!=null && !area(world))continue;
                    var p=world-start;
                    float d;
                    if(line)d=(p-span*Clamp01(Vector2.Dot(span,p)*inv)).magnitude-width;
                    else
                    {
                        float a=Max(-p.x,p.x-span.x)+r,b=Max(-p.y,p.y-span.y)+r;
                        d=new Vector2(Max(0,a),Max(0,b)).magnitude+Min(Max(a,b),0)-r;
                    }
                    ref var c=ref pixels[j*n+i];
                    if(line)
                    {
                        if(d>.32f)continue;
                        float blend=InverseLerp(.32f,-.32f,d);
                        byte remaining=(byte)RoundToInt((1-blend)*255);
                        c.r=(byte)Min(c.r,remaining);
                        c.g=(byte)Max(c.g,255-remaining);
                        continue;
                    }
                    if(d>(surface==turf ? .5f*unit : 0))continue;
                    byte ink=(byte)RoundToInt(255*Clamp01(.5f-d/unit));
                    c.r=surface==turf?ink:(byte)0;
                    c.g=surface==mosaic?ink:(byte)0;
                }
            }
            void Lawn(float x,float z,float u,float v,float r=.66f)=>Paint(turf,x,z,u,v,r);
            void Walk(float x,float z,float u,float v,float r=.22f)=>Paint(concrete,x,z,u,v,r);
            void Tile(float x,float z,float u,float v,float r=.38f)=>Paint(mosaic,x,z,u,v,r);
            void Path(float x,float z,float u,float v,float w)=>Paint(mosaic,x,z,u,v,0,w);

            // Riviera e Mirage. A faixa junto às vitrines continua até a esquina.
            Walk(94.7f,3,107.6f,20.54f);
            Walk(61,-36.45f,70,-14.84f);
            Walk(90.28f,-40.14f,107.66f,-28.11f);
            Walk(95.02f,51.07f,102.23f,56.92f);
            Tile(93.6f,3.3f,94.73f,20.53f);
            Tile(95.15f,20.46f,105.22f,21.38f);
            // As alamedas cortam o piso entre canteiros inteiros. O coqueiro
            // junto à vaga do Riviera já tem uma floreira elevada.
            Lawn(95.82f,-10.05f,105.7f,-5.5f,.84f);
            Lawn(95.82f,-2.5f,105.7f,2.15f,.84f);
            Path(94,-4,107,-4,1.29f);
            Path(61.6f,-5.61f,70.1f,-5.61f,1.15f);
            Walk(100.45f,-38.94f,107.66f,-36.08f);

            // Orla. Eixo do cais, alameda curva, esplanada e saída lateral do clube.
            Walk(43,63,68.5f,79);
            Lawn(45.67f,65.26f,67.79f,78.46f,1.9f);
            Path(43.25f,64.84f,46.1f,68.55f,1.32f);
            Path(46.1f,68.55f,49.65f,70.43f,1.32f);
            Path(49.65f,70.43f,54,70.91f,1.32f);
            Path(54,70.91f,54,70.91f,3.83f);
            Path(54,70.91f,60,69.86f,1.26f);
            Path(60,69.86f,65.53f,67.12f,1.26f);
            Path(65.53f,67.12f,66.65f,63.5f,1.26f);
            Path(54,72,54,78.45f,1.27f);
            Path(54,71,54,65.21f,1.21f);
            Tile(45.25f,70.93f,46.99f,73.86f);
            Tile(56.88f,70.83f,59.18f,73.97f);
            Tile(55.91f,66.81f,58.98f,69.05f);
            Tile(44.35f,28,45.33f,62.6f);

            // Pacific Park. Conectar as duas extremidades da arquibancada e
            // liberar as passagens junto ao alambrado e às vagas do lado sul.
            Walk(42.73f,-86.25f,80.56f,-78.82f,0);
            Tile(43.11f,-85.98f,79.12f,-79.07f,.72f);
            Lawn(46.04f,-81.96f,59.64f,-79.82f,.55f);
            Lawn(62.45f,-81.96f,77.1f,-79.82f,.55f);
            Lawn(42.57f,-104.85f,44.39f,-88.13f,.62f);
            Lawn(46.1f,-109.92f,59.64f,-107.39f,.61f);
            Lawn(62.45f,-109.92f,78.2f,-107.39f,.61f);
            Lawn(71.27f,-76.8f,77.69f,-65.48f,.96f);
            Lawn(71.27f,-62.22f,77.69f,-52.4f,.96f);
            Path(71,-63.85f,78,-63.85f,1.4f);
            Tile(74.81f,-63.11f,78.04f,-61.36f);
            Tile(73.06f,-67.94f,75.95f,-65.01f);

            // Praça cívica, sem recobrir o abrigo da linha, a plataforma ou a pista.
            Tile(95.18f,-74.83f,107.35f,-53.97f,1.21f);
            // Faixa de chegada à praça a partir do RespawnPoint/Cidade (X 97,14).
            Lawn(98.58f,-73.72f,102.58f,-68.03f,1.42f);
            Lawn(95.75f,-59.29f,101.71f,-54.71f,1.45f);
            // No cinema e na praça as quatro floreiras apoiam direto no
            // ladrilho. A passagem de trás da Prefeitura continua pelo jardim.
            Tile(119.43f,-73.87f,123.91f,-52.49f);
            Lawn(92.46f,-101.98f,111.97f,-100.52f,.6f);
            Lawn(114.9f,-101.98f,131.77f,-100.52f,.6f);
            foreach(float x in new[]{133.86f,141.05f})
            {
                float end=x<139?138.05f:148.83f;
                Lawn(x,-101.3f,end,-89,.92f);
                Lawn(x,-86,end,-75,.92f);
            }
            Path(133.34f,-87.5f,149,-87.5f,1.23f);
            Path(139.55f,-101.38f,139.55f,-75.47f,1.28f);

            // Casas. Jardins independentes evitam sobras em L ou U entre as
            // paredes e o passeio. A Villa Alameda abre direto para o piso.
            Lawn(69.4f,70.28f,78.37f,73.89f,.66f);
            Lawn(80.77f,70.28f,87.86f,73.89f,.66f);

            // Faixas dos fundos do Sunset Court.
            Lawn(120.18f,72.61f,131.6f,73.99f,.45f);
            Lawn(134,72.61f,146.39f,73.99f,.45f);

            // Calçada do Blue Bay ao Music. Separar a faixa verde dos fundos
            // em trechos com saídas para os vãos da fileira de lojas ao norte.
            Lawn(69.25f,76.24f,82.05f,78.44f,.56f);
            Lawn(84.58f,76.24f,93.24f,78.44f,.56f);
            Lawn(95.22f,76.84f,104.04f,78.44f,.49f);
            Lawn(106.55f,76.84f,114.53f,78.44f,.49f);
            Lawn(117.52f,76.24f,125.58f,78.44f,.56f);
            Lawn(128.31f,76.24f,146.39f,78.44f,.56f);

            // Vista Palms e Pacific Villas. A faixa de passagem encosta nas vitrines.
            // As floreiras dos coqueiros já têm borda e flores próprias.
            Walk(VistaFront.xMin,VistaFront.yMin,VistaFront.xMax,VistaFront.yMax,0);

            // Fundos das lojas. Aberturas transversais nos intervalos das fachadas.
            Lawn(145.26f,-73.49f,149.36f,-51.48f);
            Lawn(144.52f,-38.18f,149.32f,34.54f,1.1f);
            foreach(float z in new[]{-64,-17,1,23})Walk(144.36f,z-1.23f,149.39f,z+1.23f);
            Lawn(126.14f,35,141.7f,39.82f,1.12f);
            Walk(133.09f,34.5f,135.55f,40);

            // O antigo gramado longitudinal corta os térreos da fileira leste,
            // da lavanderia ao Photo Lab, inclusive as duas travessias.
            Walk(ShopsRow.xMin,ShopsRow.yMin,ShopsRow.xMax,ShopsRow.yMax,0);

            // Sunset Court. Acesso lateral pavimentado e um só canteiro recuado,
            // alinhado ao vizinho do outro lado da entrada da casa azul.
            Walk(SunsetCorner.xMin,SunsetCorner.yMin,SunsetCorner.xMax,SunsetCorner.yMax,0);

            // O recorte de grama não pode reaparecer ao repintar uma única rua.
            foreach(var lot in Reopened)Walk(lot.xMin,lot.yMin,lot.xMax,lot.yMax,0);
            foreach(var bed in SidewalkBeds)
                Walk(bed.lot.xMin,bed.lot.yMin,bed.lot.xMax,bed.lot.yMax,0);

            tex.SetPixels32(pixels);
            File.WriteAllBytes(path,tex.EncodeToPNG());
        }
        finally{UnityEngine.Object.DestroyImmediate(tex);}
        AssetDatabase.ImportAsset(path,ImportAssetOptions.ForceSynchronousImport);
        Replant(groundOnly?"Cidade/Gramado ":"Cidade/",garden=>garden.Gardens(!groundOnly),area);
    }
}
