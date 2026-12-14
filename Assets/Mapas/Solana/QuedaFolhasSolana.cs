using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using static ExoBeasts.Solana.FontesFolhasSolana;

namespace ExoBeasts.Solana
{
    // Uma única emissão procedural por câmera. Cada folha é função do instante,
    // da árvore e do ciclo. Trocar a câmera não reinicia a queda.
    internal sealed class QuedaFolhasSolana : ScriptableRenderPass
    {
        const int Maximo=96; // Mesma capacidade dos vetores em QuedaFolhasSolana.shader.
        const int MaximoPiso=512;
        const float AlcancePiso=23f;
        const float Celula=18f, Alcance=36f;
        const float IntervaloCidade=9.5f, IntervaloMata=1.36f; // Segundos por árvore.
        static readonly int Origens=Shader.PropertyToID("_FolhasPosicao");
        static readonly int Formas=Shader.PropertyToID("_FolhasForma");
        static readonly int Piso=Shader.PropertyToID("_FolhasNoPiso");
        static QuedaFolhasSolana passo;
        static bool sujo;
        readonly Scene cena;
        readonly Dictionary<Vector2Int,List<Fonte>> grade=new();
        readonly Dictionary<Vector2Int,List<Vector4>> ruas=new();
        readonly Vector4[] piso=new Vector4[MaximoPiso];
        readonly Vector4[] posicao=new Vector4[Maximo], forma=new Vector4[Maximo];
        readonly Plane[] planos=new Plane[6];
        readonly MaterialPropertyBlock dados=new();
        readonly Material material;
        int total,totalPiso;

        struct Fonte
        {
            public MeshRenderer renderer;
            public Vector3 centro;
            public float altura,raio,intervalo;
            public int especie;
            public bool urbana,plantada;
            public uint semente;
        }

        internal static void Invalidar()
        {
            if (!Application.isPlaying) sujo=true;
        }
#if UNITY_EDITOR
        internal static UnityEditor.UndoPropertyModification[] AoEditar(UnityEditor.UndoPropertyModification[] itens)
        {
            if (passo!=null && !Application.isPlaying)
                foreach (var item in itens)
                    if (item.currentValue?.target is Transform t && t.gameObject.scene==passo.cena)
                    { sujo=true; break; }
            return itens;
        }
#endif
        internal static void Liberar()
        {
            if (passo!=null && passo.material) CoreUtils.Destroy(passo.material);
            passo=null;
        }

        static Vector2Int Chave(Vector3 p)=>new(FloorToInt(p.x/Celula),FloorToInt(p.z/Celula));

        QuedaFolhasSolana(Scene mapa)
        {
            cena=mapa;
            renderPassEvent=RenderPassEvent.BeforeRenderingTransparents;
            var shader=Resources.Load<Shader>("QuedaFolhasSolana");
            if (!shader || !shader.isSupported) return;
            material=CoreUtils.CreateEngineMaterial(shader);
            Copa[] fontes=null;
            Vector4[] pontos=null;
            foreach (var raiz in mapa.GetRootGameObjects())
                if (raiz.TryGetComponent<FontesFolhasSolana>(out var registro))
                { fontes=registro.copas;pontos=registro.ruas;break; }
#if UNITY_EDITOR
            fontes??=FontesFolhasSolana.LerNoEditor?.Invoke(mapa);
            pontos??=FontesFolhasSolana.LerRuas?.Invoke(mapa);
#endif
            if (fontes==null) return;
            foreach (var copa in fontes)
            {
                if (!copa.origem) continue;
                var t=copa.origem.transform;
                var p=t.TransformPoint(copa.centro);
                var escala=t.lossyScale;
                float h=(copa.centro.y-copa.piso)*Abs(escala.y);
                if (h<1f) continue;
                var chave=Chave(p);
                if (!grade.TryGetValue(chave,out var lista)) grade.Add(chave,lista=new List<Fonte>());
                uint semente=Semente(p);
                lista.Add(new Fonte{
                    renderer=copa.origem, centro=p, altura=h, especie=copa.especie, urbana=copa.urbana,
                    plantada=copa.origem.enabled && copa.origem.gameObject.activeInHierarchy,
                    raio=copa.raio*Min(Abs(escala.x),Abs(escala.z)),
                    semente=semente,
                    intervalo=(copa.urbana?IntervaloCidade:IntervaloMata)*Lerp(.85f,1.15f,Sorte(semente))
                });
            }
            if (pontos!=null)
                foreach (var ponto in pontos) Depositar(ponto,ponto.w);
        }

        static uint Semente(Vector3 p)=>unchecked((uint)RoundToInt(p.x*100)*73856093u ^ (uint)RoundToInt(p.z*100)*19349663u);

        static float Sorte(uint x)
        {
            unchecked
            {
                x^=x>>16; x*=0x7feb352du;
                x^=x>>15; x*=0x846ca68bu;
                x^=x>>16;
                return (x>>8)*(1f/16777216);
            }
        }
        static float Suave(float f)=>SmoothStep(0,1,Clamp01(f));

        // Uma distribuição estável por plantio. A taxa da própria árvore pesa
        // tanto na ocupação do chão quanto na seleção da espécie em cada ponto.
        void Depositar(Vector3 p,float faixa)
        {
            const float raio=21;
            var de=Chave(p-Vector3.one*raio);
            var ate=Chave(p+Vector3.one*raio);
            Vector3 pesos=default;
            for (int x=de.x;x<=ate.x;x++)
            for (int z=de.y;z<=ate.y;z++)
            {
                if (!grade.TryGetValue(new Vector2Int(x,z),out var lista)) continue;
                foreach (var f in lista)
                {
                    float dx=p.x-f.centro.x, dz=p.z-f.centro.z;
                    float r=Min(raio,15+1.55f*f.raio);
                    float t=1-(dx*dx+dz*dz)/(r*r);
                    if (t<=0 || !f.plantada) continue;
                    pesos[f.especie]+=t*t*IntervaloMata/f.intervalo;
                }
            }
            float soma=pesos.x+pesos.y+pesos.z;
            uint s=Semente(p);
            if (Sorte(s)>=Min(.69f,soma*.39f*faixa)) return;
            float escolha=Sorte(s+1)*soma;
            int especie=escolha<pesos.x?0:escolha<pesos.x+pesos.y?1:2;
            var chave=Chave(p);
            if (!ruas.TryGetValue(chave,out var folhas)) ruas.Add(chave,folhas=new List<Vector4>());
            folhas.Add(new Vector4(p.x,p.y,p.z,especie+Sorte(s+2)*.999f));
        }

        void Emitir(in Fonte f,Vector3 olho,float tempo,Vector4 vento,int mascara)
        {
            Vector3 centro=f.centro;
            float dist=(centro-olho).sqrMagnitude;
            if (dist>Alcance*Alcance || !f.renderer || !f.renderer.enabled || (mascara & (1<<f.renderer.gameObject.layer))==0 ||
                !f.renderer.gameObject.activeInHierarchy || f.renderer.forceRenderingOff) return;
            float intervalo=f.intervalo;
            float fase=tempo+intervalo*Sorte(f.semente+1);
            int ciclo=FloorToInt(fase/intervalo);
            float distancia=Sqrt(dist);
            // Retém a fase de cada emissão mesmo ao entrar e sair do alcance.
            for (int i=ciclo; total<Maximo; --i)
            {
                float idade=fase-i*intervalo;
                if (idade>(f.altura+.42f)/.84f+.2f+intervalo*.42f) break;
                uint s=unchecked(f.semente+(uint)i*2654435761u);
                idade-=Sorte(s+2)*intervalo*.42f;
                float fim=f.urbana?32f:Lerp(12,25,Sorte(s+3));
                if (idade<=0 || distancia>=fim) continue;
                float angulo=Sorte(s+4)*2*PI;
                float raio=f.raio*Lerp(.38f,1,Sorte(s+5));
                float altura=f.altura+(Sorte(s+6)-.5f)*Min(f.raio,.82f);
                float velocidade=Lerp(.84f,1.41f,Sorte(s+7));
                float queda=velocidade*(idade-.18f*(1-Exp(-5*idade)));
                float restante=altura-queda;
                if (restante<=0) continue;

                // Diferença da integral usada pelo céu. Uma virada não gira
                // retroativamente o caminho que a folha já percorreu.
                var inicio=CeuSolana.Movimento(tempo-idade);
                float dx=vento.x-inicio.x, dz=vento.y-inicio.y;
                float arrasto=Lerp(.105f,.161f,Sorte(s+8));
                var p=centro;
                p.x+=Cos(angulo)*raio+(.199f*dx-.98f*dz)*arrasto;
                p.z+=Sin(angulo)*raio+(.98f*dx+.199f*dz)*arrasto;
                p.y+=restante-f.altura;
                if (!GeometryUtility.TestPlanesAABB(planos,new Bounds(p,Vector3.one*1.4f))) continue;
                float opacidade=Suave(idade/.4f)*Suave(restante/(f.urbana ? .38f : .85f))
                    *Suave((fim-distancia)/5)*Suave(((p-olho).sqrMagnitude-2.56f)/6.4f);
                if (opacidade<.01f) continue;
                posicao[total]=new Vector4(p.x,p.y,p.z,opacidade);
                forma[total++]=new Vector4(idade,Sorte(s+9),Sorte(s+10),f.especie);
            }
        }

        void Atualizar(Camera camera, float tempo)
        {
            total=0;
            totalPiso=0;
            var olho=camera.transform.position;
            var de=Chave(olho-Vector3.one*Alcance);
            var ate=Chave(olho+Vector3.one*Alcance);
            var vento=CeuSolana.Movimento(tempo);
            int mascara=camera.cullingMask;
            GeometryUtility.CalculateFrustumPlanes(camera,planos);
            for (int x=de.x;x<=ate.x;x++)
            for (int z=de.y;z<=ate.y;z++)
            {
                var chave=new Vector2Int(x,z);
                if (ruas.TryGetValue(chave,out var folhas))
                    foreach (var p in folhas)
                    {
                        if (totalPiso==MaximoPiso) break;
                        if (((Vector3)p-olho).sqrMagnitude<AlcancePiso*AlcancePiso &&
                            GeometryUtility.TestPlanesAABB(planos,new Bounds(p,Vector3.one*.38f)))
                            piso[totalPiso++]=p;
                    }
                if (!grade.TryGetValue(chave,out var lista)) continue;
                foreach (var f in lista)
                    Emitir(f,olho,tempo,vento,mascara);
            }
        }

        internal static void Preparar(Scene mapa,Camera camera,ScriptableRenderer renderer)
        {
            if (camera.orthographic || camera.transform.position.y>=70 || camera.cullingMask==0) return;
            var brisa=Shader.GetGlobalVector("_SolanaBrisa");
            if (brisa.w<=0) return;
            if (sujo || (passo!=null && passo.cena!=mapa)) { Liberar();sujo=false; }
            passo??=new QuedaFolhasSolana(mapa);
            if (!passo.material) return;
            passo.Atualizar(camera,brisa.z);
            if (passo.total==0 && passo.totalPiso==0) return;
            if (passo.totalPiso>0) passo.dados.SetVectorArray(Piso,passo.piso);
            if (passo.total>0)
            {
                passo.dados.SetVectorArray(Origens,passo.posicao);
                passo.dados.SetVectorArray(Formas,passo.forma);
            }
            renderer.EnqueuePass(passo);
        }

        sealed class Dados { public QuedaFolhasSolana efeito; }
        public override void RecordRenderGraph(RenderGraph graph,ContextContainer frame)
        {
            var recursos=frame.Get<UniversalResourceData>();
            using var builder=graph.AddRasterRenderPass<Dados>("Solana · Folhas ao vento",out var pass);
            pass.efeito=this;
            builder.SetRenderAttachment(recursos.activeColorTexture,0,AccessFlags.Write);
            builder.SetRenderAttachmentDepth(recursos.activeDepthTexture,AccessFlags.Read);
            builder.SetRenderFunc(static (Dados d,RasterGraphContext ctx)=>{
                var v=d.efeito;
                if (v.totalPiso>0)
                    ctx.cmd.DrawProcedural(Matrix4x4.identity,v.material,1,MeshTopology.Triangles,78,v.totalPiso,v.dados);
                if (v.total>0)
                    ctx.cmd.DrawProcedural(Matrix4x4.identity,v.material,0,MeshTopology.Triangles,36,v.total,v.dados);
            });
        }
    }
}
