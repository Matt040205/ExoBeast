using System;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using static UnityEngine.Mathf;
using static ExoBeasts.Solana.CatalogoVidros;

namespace ExoBeasts.Solana
{
    // Uma instância por mapa, consumida em sequência pelas câmeras base.
    // As vistas auxiliares são desativadas, sem tag e exclusivas deste mapa.
    public static class ReflexosSolana
    {
        public static bool Ativos = true;
        public static bool Diagnostico,MostrarFontes;
        public static int LimiteDeCapturas=2;
        public static int Capturas { get; private set; }
        public static int Receptores { get; private set; }
        public static int Desenhos { get; private set; }
        static Mapa mapa;
        internal static void Invalidar()
        {
            if(!Application.isPlaying && mapa!=null)mapa.sujo=true;
        }
#if UNITY_EDITOR
        internal static UnityEditor.UndoPropertyModification[] AoEditar(UnityEditor.UndoPropertyModification[] mudancas)
        {
            if(mapa!=null && !Application.isPlaying)
                foreach(var item in mudancas)
                    if(item.currentValue?.target is Transform t && t.gameObject.scene==mapa.cena)
                    { Invalidar();break; }
            return mudancas;
        }
#endif
        internal static void Liberar()
        {
            Shader.SetGlobalFloat("_SolanaForcaRio",0);
            Shader.SetGlobalTexture("_SolanaReflexoRio",null);
            mapa?.Dispose();
            mapa=null;
            Capturas=Receptores=Desenhos=0;
        }
        internal static void Preparar(Scene cena,Camera camera,ScriptableRenderer renderer)
        {
            Capturas=Receptores=Desenhos=0;
            Shader.SetGlobalFloat("_SolanaForcaRio",0);
            if(!Ativos){Liberar();return;}
            if(camera.orthographic || camera.transform.position.y>=158 || camera.cullingMask==0)return;
            if(mapa!=null&&(mapa.cena!=cena||mapa.sujo))Liberar();
            mapa??=new Mapa(cena);
            mapa.Atualizar(camera,renderer);
        }

        readonly struct Objeto
        {
            public readonly Renderer r;
            public readonly int sub;
            public readonly Material material;
            public readonly Vector4 cor;
            public readonly Texture atlas;
            public readonly bool cidade;
            public readonly Mesh fundo;
            public Objeto(Renderer renderer,Material mat,int indice,Mesh fundo)
            {
                r=renderer;material=mat;sub=indice;
                bool bairro=mat.shader.name=="ExoBeast/Solana/Bairro";
                float superficie=bairro?mat.GetFloat("_Surface"):-1;
                // Asfalto e passeio usam as cores de vértice da malha.
                bool via=superficie is 5 or 6;
                this.fundo=fundo;
                cidade=fundo||via;
                bool tinta=bairro&&(superficie<.5f||via);
                bool folhagem=mat.shader.name is "ExoBeast/Solana/Copas" or "ExoBeast/Solana/Troncos" or "ExoBeast/Solana/Vegetacao";
                bool folhas=folhagem&&mat.HasProperty("_Ramos");
                atlas=folhas?mat.GetTexture("_Ramos"):tinta||folhagem?null:bairro?mat.GetTexture("_MainTex"):mat.HasProperty("_BaseMap")&&mat.GetTexture("_BaseMap")?
                    mat.GetTexture("_BaseMap"):mat.HasProperty("_MainTex")?mat.GetTexture("_MainTex"):null;
                Color c=bairro?mat.GetColor("_Tint"):mat.HasProperty("_BaseColor")?mat.GetColor("_BaseColor"):
                    mat.HasProperty("_Color")?mat.GetColor("_Color"):Color.white;
                cor=new Vector4(c.r,c.g,c.b,cidade?-4:folhas&&atlas?-3:folhagem?-2:tinta?-1:atlas?1:0);
            }
        }
        struct Vista
        {
            public Vector4 plano;
            public Bounds limites;
            public float peso;
            public float distancia,presenca;
            public bool carro;
        }
        sealed class Mapa : IDisposable
        {
            public readonly Scene cena;
            public bool sujo;
            readonly List<(Renderer r,Peca p)> vidros=new();
            static Vector3 AbsNormal(Vector3 v)=>new(Abs(v.x),Abs(v.y),Abs(v.z));
            readonly List<Objeto> cidade=new();
            readonly List<Objeto> fixos=new(), moveis=new(), proximos=new();
            readonly List<Renderer> objetos=new(), dinamicos=new();
            readonly HashSet<Renderer> estaticos=new();
            readonly List<GameObject> raizes=new();
            readonly List<Material> slots=new();
            readonly List<Vista> vistas=new();
            readonly Plane[] frustum=new Plane[6],refletido=new Plane[6];
            readonly Peliculas pass=new();
            readonly CommandBuffer cmd=new(){name="Solana · Reflexos da rua"};
            readonly Material rua;
            readonly RenderTexture[] espelhos=new RenderTexture[3];
            // Distâncias em metros, compartilhadas com o shader de película.
            static readonly Vector4 alcanceVidro=new(68,92,36,50);
            static readonly Vector4 alcancePlano=new(58,80,27,40);
            readonly int mascara=~LayerMask.GetMask("UI","Trilhas","Water","SeeThrough","CrackMask","CrackInside","OutlineChar");
            RenderTexture atlas,ceu;
            Vector3 ultimoOlhar,luzAnterior;
            float tempoAnterior=float.NegativeInfinity;
            double proximaBusca;
            public Mapa(Scene cena)
            {
                this.cena=cena;
                var catalogo=Resources.Load<CatalogoVidros>("Vidros");
                var shader=Resources.Load<Shader>("PeliculasSolana");
                var captura=Resources.Load<Shader>("RuaRefletida");
                if(!catalogo||!shader||!shader.isSupported)return;
                pass.material=CoreUtils.CreateEngineMaterial(shader);
                if(captura && captura.isSupported)
                {
                    rua=CoreUtils.CreateEngineMaterial(captura);
                    rua.enableInstancing=SystemInfo.supportsInstancing;
                }
                var porMalha=new Dictionary<Mesh,Peca>();
                foreach(var p in catalogo.pecas)if(p.origem&&p.pelicula)porMalha[p.origem]=p;
                cena.GetRootGameObjects(raizes);
                var originais=new Dictionary<MeshRenderer,Mesh>();
                foreach(var raiz in raizes)
                    if(raiz.TryGetComponent(out VinculosVidrosSolana mapa))
                        for(int i=0;i<mapa.receptores.Length;i++)
                            if(mapa.receptores[i])originais[mapa.receptores[i]]=mapa.originais[i];
                foreach(var raiz in raizes)
                {
                    raiz.GetComponentsInChildren(true,objetos);
                    foreach(var r in objetos)
                    {
                        if(r is not MeshRenderer meshRenderer || !r.TryGetComponent(out MeshFilter mf)||!mf.sharedMesh)continue;
                        if(r.sharedMaterial&&r.sharedMaterial.shader.name=="ExoBeast/Solana/Rio")agua=r;
                        if(porMalha.TryGetValue(mf.sharedMesh,out var p) ||
                            (originais.TryGetValue(meshRenderer,out var original) && porMalha.TryGetValue(original,out p)) ||
                            VeiculoAgrupado(meshRenderer,mf.sharedMesh,catalogo.pecas,out p))
                            vidros.Add((r,p));
                        if(Estatico(r)){estaticos.Add(r);Adicionar(r,fixos,p.fundo);}
                    }
                }
            }

            // No Player o batching estático troca o MeshFilter por uma malha
            // mundial combinada. Identificar só submalhas inequívocas de carros,
            // pela topologia e caixa da origem transformada, sem nomes da cena.
            static bool VeiculoAgrupado(MeshRenderer r,Mesh lote,Peca[] pecas,out Peca encontrada)
            {
                encontrada=default;
                int indice=r.subMeshStartIndex;
                if(!r.isPartOfStaticBatch || indice<0 || indice>=lote.subMeshCount)return false;
                var indices=lote.GetIndexCount(indice);
                var m=r.transform.localToWorldMatrix;
                var caixa=r.bounds;
                foreach(var p in pecas)
                {
                    if(!p.veiculo || !p.pelicula || !p.origem || p.origem.subMeshCount!=1 ||
                       p.origem.GetIndexCount(0)!=indices)continue;
                    var b=p.origem.bounds;
                    if((m.MultiplyPoint3x4(b.center)-caixa.center).sqrMagnitude>.01f)continue;
                    var t=b.size;
                    Vector3 dimensoes=new(
                        Abs(m.m00)*t.x+Abs(m.m01)*t.y+Abs(m.m02)*t.z,
                        Abs(m.m10)*t.x+Abs(m.m11)*t.y+Abs(m.m12)*t.z,
                        Abs(m.m20)*t.x+Abs(m.m21)*t.y+Abs(m.m22)*t.z);
                    if((dimensoes-caixa.size).sqrMagnitude>.04f)continue;
                    if(encontrada.pelicula)return false;
                    encontrada=p;
                }
                return encontrada.pelicula;
            }

            static bool Estatico(Renderer r)
            {
                var mat=r.sharedMaterial;
                return mat && mat.shader.name.StartsWith("ExoBeast/Solana/",StringComparison.Ordinal);
            }
            void Adicionar(Renderer r,List<Objeto> lista,Mesh fundo=null)
            {
                if((mascara&(1<<r.gameObject.layer))==0||r.shadowCastingMode==ShadowCastingMode.ShadowsOnly)return;
                r.GetSharedMaterials(slots);
                for(int i=0;i<slots.Count;i++)
                {
                    var mat=slots[i];
                    if(!mat||mat.renderQueue>2500||r==agua)continue;
                    var obj=new Objeto(r,mat,i,fundo);
                    lista.Add(obj);
                    if(obj.cidade && lista==fixos)cidade.Add(obj);
                }
            }
            void BuscarAtores()
            {
                moveis.Clear();
                dinamicos.Clear();
                cena.GetRootGameObjects(raizes);
                foreach(var raiz in raizes)
                {
                    raiz.GetComponentsInChildren(true,objetos);
                    foreach(var r in objetos)
                    {
                        if(estaticos.Contains(r))continue;
                        if(r is MeshRenderer or SkinnedMeshRenderer)Adicionar(r,moveis);
                        if(r is MeshRenderer or SkinnedMeshRenderer or ParticleSystemRenderer or TrailRenderer or LineRenderer or UnityEngine.VFX.VFXRenderer)
                            dinamicos.Add(r);
                    }
                }
            }
            bool AcaoNaAgua(Vector3 olho,int mask)
            {
                foreach(var r in dinamicos)
                {
                    if(!Visivel(r,mask))continue;
                    var b=r.bounds;
                    if(b.max.y>agua.bounds.center.y && b.SqrDistance(olho)<40*40)return true;
                }
                return false;
            }
            static RenderTexture RT(string nome,int w,int h,int depth=0)
            {
                var t=new RenderTexture(w,h,depth,depth>0&&SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.ARGBHalf)?RenderTextureFormat.ARGBHalf:RenderTextureFormat.ARGB32,RenderTextureReadWrite.Linear)
                {
                    name="Solana · "+nome,hideFlags=HideFlags.HideAndDontSave,
                    wrapMode=TextureWrapMode.Clamp,filterMode=FilterMode.Bilinear
                };

                t.Create();
                return t;
            }

            static void Descartar(RenderTexture t)
            {
                if(!t)return;
                t.Release();CoreUtils.Destroy(t);
            }
            public void Dispose()
            {
                cmd.Release();estatica.Release();
                foreach(var c in auxiliares)if(c){c.targetTexture=null;CoreUtils.Destroy(c.gameObject);}
                Descartar(atlas);Descartar(ceu);
                foreach(var rt in espelhos)Descartar(rt);
                if(rua)CoreUtils.Destroy(rua);
                if(pass.material)CoreUtils.Destroy(pass.material);
            }

            // A Scene View e a câmera de jogo não disputam o histórico uma da outra.
            // Só os planos e o peso persistem. Cor e profundidade são sempre atuais.
            sealed class Historico
            {
                public readonly Vista[] planos=new Vista[2];
                public int total;
                public Camera camera;
                public Vector3 olho,frente;
                public double instante;
            }
            readonly Historico jogo=new(), editor=new();

            // A captura precisa começar depois de toda a espessura aceita
            // pela película. Caso contrário, um painel saliente reflete a si
            // próprio quando divide a vista com um arco ou vão recuado.
            const float EspessuraFachada=.06f;
            const float CorteFachada=EspessuraFachada+.002f;

            static bool MesmoPlano(Vector4 a,Vector4 b)=>
                Abs(a.w-b.w)<EspessuraFachada-.001f&&Vector3.Dot(a,b)>.99995f;

            // Se um terceiro vidro ganhar prioridade, devolver a vaga pelo atlas
            // da rua. O novo plano só entra depois de apagar o que ainda é visível.
            int Selecionar(Camera camera,Historico h)
            {
                int total=Min(vistas.Count,Clamp(LimiteDeCapturas,0,2));
                Vector3 olho=camera.transform.position,frente=camera.transform.forward;
                double agora=Time.realtimeSinceStartupAsDouble;
                bool corte=h.camera!=camera || (h.olho-olho).sqrMagnitude>10*10 ||
                           Vector3.Dot(h.frente,frente)<.55f;
                float passo=Min(.05f,(float)(agora-h.instante))/.32f;
                h.instante=agora;h.olho=olho;h.frente=frente;h.camera=camera;
                if(corte)h.total=0;
                for(int i=0;i<vistas.Count;i++)
                {
                    var v=vistas[i];
                    for(int k=0;k<h.total;k++)
                    {
                        if(!MesmoPlano(v.plano,h.planos[k].plano))continue;
                        v.peso*=1.22f;
                        v.presenca=h.planos[k].presenca;
                        break;
                    }
                    vistas[i]=v;
                }
                vistas.Sort(static (a,b)=>b.peso.CompareTo(a.peso));
                int ocupados=0;
                // Conservar os planos vencedores antes de reservar vagas em saída.
                for(int i=0;i<total;i++)
                {
                    var v=vistas[i];
                    if(v.presenca<=0)continue;
                    v.presenca=Min(1,v.presenca+passo);
                    h.planos[ocupados++]=v;
                }
                for(int i=total;i<vistas.Count&&ocupados<total;i++)
                {
                    var v=vistas[i];
                    if(v.presenca<=passo)continue;
                    v.presenca-=passo;
                    h.planos[ocupados++]=v;
                }
                for(int i=0;i<total&&ocupados<total;i++)
                {
                    var v=vistas[i];
                    if(v.presenca>0)continue;
                    v.presenca=corte?1:Max(.001f,passo);
                    h.planos[ocupados++]=v;
                }
                h.total=ocupados;
#if UNITY_EDITOR
                if(!Application.isPlaying && camera.cameraType==CameraType.SceneView)
                    for(int k=0;k<ocupados;k++)
                        if(h.planos[k].presenca<1){UnityEditor.SceneView.RepaintAll();break;}
#endif
                return ocupados;
            }

            // Pirâmides de oclusão das paredes, no referencial do observador.
            // Só descartamos um painel se todos os cantos ficam atrás da mesma parede.
            struct Parede
            {
                public int eixo;
                public float sinal,dist,u0,u1,v0,v1;
                public bool Cobre(Vector3 delta,Vector3 raio)
                {
                    float z=delta[eixo]*sinal;
                    float perto=z-raio[eixo],longe=z+raio[eixo];
                    if(perto<=dist+.06f)return false;
                    int u=2-eixo;
                    return delta[u]-raio[u]>u0*(u0>0?longe:perto) &&
                           delta[u]+raio[u]<u1*(u1<0?longe:perto) &&
                           delta.y-raio.y>v0*(v0>0?longe:perto) &&
                           delta.y+raio.y<v1*(v1<0?longe:perto);
                }
            }
            readonly List<Parede> paredes=new();
            void PrepararParedes(Vector3 olho,int mask)
            {
                paredes.Clear();
                foreach(var (r,p) in vidros)
                {
                    if(p.veiculo || p.paredes==null || !Visivel(r,mask))continue;
                    var caixa=r.bounds;
                    if(caixa.SqrDistance(olho)>92*92 || !GeometryUtility.TestPlanesAABB(frustum,caixa))continue;
                    var m=r.transform.localToWorldMatrix;
                    foreach(var local in p.paredes)
                    {
                        var d=m.MultiplyPoint3x4(local.center)-olho;
                        var s=local.extents;
                        Vector3 e=new(
                            Abs(m.m00)*s.x+Abs(m.m01)*s.y+Abs(m.m02)*s.z,
                            Abs(m.m10)*s.x+Abs(m.m11)*s.y+Abs(m.m12)*s.z,
                            Abs(m.m20)*s.x+Abs(m.m21)*s.y+Abs(m.m22)*s.z);
                        int k=e.x<.001f?0:e.z<.001f?2:-1;
                        if(k<0 || Abs(d[k])<.12f)continue;
                        int u=2-k;
                        float dist=Abs(d[k]);
                        paredes.Add(new Parede{eixo=k,dist=dist,sinal=Sign(d[k]),
                            u0=(d[u]-e[u]+.06f)/dist,u1=(d[u]+e[u]-.06f)/dist,
                            v0=(d.y-e.y+.06f)/dist,v1=(d.y+e.y-.06f)/dist});
                    }
                }
            }

            void Priorizar(Plano face,Matrix4x4 m,Vector3 olho,bool carro,bool duplaFace,in Matrix4x4 vp)
            {
                var b=face.limites;
                Vector3 centro=m.MultiplyPoint3x4(b.center);
                Vector3 u=m.MultiplyVector(Vector3.right*b.extents.x);
                Vector3 v=m.MultiplyVector(Vector3.up*b.extents.y);
                Vector3 w=m.MultiplyVector(Vector3.forward*b.extents.z);
                Vector3 Mod(Vector3 x)=>new(Abs(x.x),Abs(x.y),Abs(x.z));
                Bounds caixa=new(centro,2*(Mod(u)+Mod(v)+Mod(w)));
                float d2=caixa.SqrDistance(olho);
                float limite=carro?alcanceVidro.w:alcanceVidro.y;
                if(d2>=limite*limite||!GeometryUtility.TestPlanesAABB(frustum,caixa))return;
                foreach(var parede in paredes)
                    if(parede.Cobre(centro-olho,caixa.extents))return;
                var normal=m.inverse.transpose.MultiplyVector(face.normal).normalized;
                Vector3 superficie=m.MultiplyPoint3x4(face.ponto);
                float distancia=Vector3.Dot(olho-superficie,normal);
                if(!duplaFace && distancia<0)return;
                if(Abs(distancia)<.0001f)return;
                if(distancia<0)normal=-normal;
                Vector4 plano=new(normal.x,normal.y,normal.z,-Vector3.Dot(normal,superficie));
                float area=4*(u.magnitude*v.magnitude+v.magnitude*w.magnitude+w.magnitude*u.magnitude);
                float metros=Sqrt(d2);
                float peso=Min(area,24)*Min(1,Abs(distancia)/Max(1,metros))/(1+d2);
                // Ponderar a parte do painel que entrou no quadro. Um carro
                // tangente a uma borda não deve tomar a rua inteira de uma vez.
                for(int k=0;k<4;k++)
                {
                    var lateral=frustum[k];
                    float raio=Vector3.Dot(Mod(lateral.normal),caixa.extents);
                    peso*=Clamp01(.5f+.5f*lateral.GetDistanceToPoint(centro)/Max(.01f,raio));
                }
                // Usar o centro do trecho visível. Uma fachada larga pode
                // ocupar metade do quadro com o centro da malha fora da tela.
                Vector2 meio;
                if(Projetar(vp,caixa,out var inicio,out var fim))meio=(inicio+fim)*.5f;
                else
                {
                    var q=vp*new Vector4(centro.x,centro.y,centro.z,1);
                    meio=new Vector2(q.x,q.y)/Max(.01f,q.w);
                }
                float foco=Clamp01((1-Max(Abs(meio.x),Abs(meio.y)))/.68f);
                peso*=Lerp(.07f,1,foco*foco);
                peso*=Lerp(1,.005f,SmoothStep(0,1,InverseLerp(carro?alcancePlano.z:alcancePlano.x,
                    carro?alcancePlano.w:alcancePlano.y,metros)));
                if(carro)peso*=2;
                if(peso<=0)return;
                for(int i=0;i<vistas.Count;i++)
                {
                    var atual=vistas[i];
                    if(!MesmoPlano(atual.plano,plano))continue;
                    atual.peso+=peso;
                    atual.limites.Encapsulate(caixa);
                    atual.distancia=Min(atual.distancia,metros);
                    vistas[i]=atual;return;
                }
                vistas.Add(new Vista{plano=plano,limites=caixa,peso=peso,distancia=metros,carro=carro});
            }

            static bool Visivel(Renderer r,int mask)=>r && r.enabled&&!r.forceRenderingOff&&
                r.gameObject.activeInHierarchy && (mask&(1<<r.gameObject.layer))!=0;
            public void Atualizar(Camera camera,ScriptableRenderer renderer)
            {
                var mat=pass.material;
                if(!mat)return;
                int mask=camera.cullingMask&mascara;
                var olho=camera.transform.position;
                var vp=camera.projectionMatrix*camera.worldToCameraMatrix;
                GeometryUtility.CalculateFrustumPlanes(vp,frustum);
                PrepararParedes(olho,mask);
                pass.itens.Clear();
                vistas.Clear();
                foreach(var (r,p) in vidros)
                {
                    if(!Visivel(r,mask))continue;
                    var b=r.bounds;
                    float limite=p.veiculo?alcanceVidro.w:alcanceVidro.y;
                    if(b.SqrDistance(olho)>limite*limite||!GeometryUtility.TestPlanesAABB(frustum,b))continue;
                    var m=r.transform.localToWorldMatrix;
                    pass.itens.Add((m,p.pelicula));
                    foreach(var face in p.planos)Priorizar(face,m,olho,p.veiculo,p.duplaFace,vp);
                }
                Receptores=pass.itens.Count;
                bool rio=agua && Visivel(agua,camera.cullingMask) && olho.y>agua.bounds.max.y &&
                    agua.bounds.SqrDistance(olho)<28*28 && GeometryUtility.TestPlanesAABB(frustum,agua.bounds);
                if(Receptores==0&&!rio)return;
                mat.SetFloat("_EspessuraPlano",EspessuraFachada);
                mat.SetVector("_AlcanceVidro",alcanceVidro);
                mat.SetVector("_AlcancePlano",alcancePlano);
                mat.SetFloat("_Diagnostico",Diagnostico?1:MostrarFontes?2:0);
                mat.SetInt("_TotalRua",0);
                mat.SetFloat("_TemNuvens",0);
                mat.SetFloat("_Capturas",0);
                var sol=RenderSettings.sun;
                Vector3 luz=sol?-sol.transform.forward:new Vector3(-.93833f,.28872f,.1902f);
                mat.SetVector("_VidroSol",luz);
                if(!Diagnostico)
                {
                    cmd.Clear();
                    cmd.SetGlobalVector("_VidroSol",luz);
                    if(Receptores>0)Horizonte(mat,olho,luz);
                    if(rua)
                    {
                        if(Time.realtimeSinceStartupAsDouble>=proximaBusca)
                        {
                            BuscarAtores();
                            proximaBusca=Time.realtimeSinceStartupAsDouble+.24;
                        }
                        rio=rio && AcaoNaAgua(olho,mask);
                        proximos.Clear();
                        foreach(var obj in moveis)
                            if(Visivel(obj.r,mask)&&obj.r.bounds.SqrDistance(olho)<65*65)proximos.Add(obj);
                        var historico=camera.cameraType==CameraType.SceneView?editor:jogo;
                        Capturas=Selecionar(camera,historico);
                        Rua(camera,mat,mask,historico,vp);
                        if(cmd.sizeInBytes>0)Graphics.ExecuteCommandBuffer(cmd);
                        for(int i=0;i<Capturas;i++)Espelho(i,camera,mat,mask,historico.planos[i]);
                        if(rio)Espelho(2,camera,mat,mask,new Vista{plano=new Vector4(0,1,0,-agua.bounds.center.y)});
                        if(rio)Shader.SetGlobalFloat(ForcaRio,1);
                        mat.SetFloat("_Capturas",Capturas);
                    }
                }
                if(Receptores>0)renderer.EnqueuePass(pass);
            }

            void Horizonte(Material mat,Vector3 olho,Vector3 luz)
            {
                var nuvens=CeuSolana.MaterialDoCeu;
                var vento=Shader.GetGlobalVector("_SolanaBrisa");
                if(!nuvens || vento.w==0)return;
                if(!ceu||!ceu.IsCreated()||Abs(tempoAnterior-vento.z)>.1f||
                    (ultimoOlhar-olho).sqrMagnitude>4 || (luzAnterior-luz).sqrMagnitude>.0001f)
                {
                    if(!ceu)
                    {
                        ceu=RT("Panorama de nuvens",256,64);
                        ceu.wrapModeU=TextureWrapMode.Repeat;
                    }
                    cmd.SetGlobalVector("_VidroOrigem",olho);
                    cmd.SetRenderTarget(ceu);
                    cmd.DrawProcedural(Matrix4x4.identity,nuvens,4,MeshTopology.Triangles,3);
                    tempoAnterior=vento.z;ultimoOlhar=olho;luzAnterior=luz;
                }
                mat.SetTexture("_VidroCeu",ceu);
                mat.SetFloat("_TemNuvens",1);
            }

            static readonly int Tinta=Shader.PropertyToID("_RuaTinta");
            static readonly int TexturaRua=Shader.PropertyToID("_RuaAtlas");
            Vector4 ultimaCor;
            Texture ultimoAtlas;
            void Desenhar(CommandBuffer destino,in Objeto obj,int indice)
            {
                if(ultimaCor!=obj.cor)destino.SetGlobalVector(Tinta,ultimaCor=obj.cor);
                if(!ReferenceEquals(obj.atlas,null) && !ReferenceEquals(obj.atlas,ultimoAtlas))
                    destino.SetGlobalTexture(TexturaRua,ultimoAtlas=obj.atlas);
                destino.DrawRenderer(obj.r,rua,obj.sub,indice);
                Desenhos++;
            }
            // Cada plano usa só o retângulo que ocupa na tela. Todas as vistas
            // de apoio partilham cor e profundidade, sem novas câmeras URP.
            const int MaxJanelas=96, Largura=3072, Altura=2048;
            struct Janela
            {
                public Vector4 plano;
                public Vector2 min,max;
                public int largura,altura,x,y;
                public bool coberta,carro;
                public Bounds limites;
            }
            readonly List<Janela> janelas=new(MaxJanelas);
            readonly Vector4[] planosRua=new Vector4[MaxJanelas],uvRua=new Vector4[MaxJanelas];

            int texels,semEspaco;

            static Matrix4x4 Refletir(Vector4 p)
            {
                var reflexao=Matrix4x4.identity;
                for(int i=0;i<3;i++)
                    for(int k=0;k<4;k++)reflexao[i,k]-=2*p[i]*p[k];
                return reflexao;
            }

            // Um contorno de dois texels em cada lado isola o filtro bilinear.
            bool Distribuir(float escala)
            {
                int x=0,y=0,linha=0;
                texels=0;
                for(int i=0;i<janelas.Count;i++)
                {
                    var j=janelas[i];
                    int w=4+2*CeilToInt(j.largura*escala*.5f);
                    int h=4+2*CeilToInt(j.altura*escala*.5f);
                    if(x+w>Largura){x=0;y+=linha;linha=0;}
                    if(y+h>Altura)return false;
                    j.x=x;j.y=y;
                    janelas[i]=j;
                    x+=w;linha=Max(linha,h);
                    texels+=w*h;
                }
                return true;
            }

            readonly Vector4[] cortes=new Vector4[6];
            static bool Dentro(in Bounds b,Vector4[] planos)
            {
                var c=b.center;var e=b.extents;
                for(int k=0;k<6;k++)
                {
                    ref var p=ref planos[k];
                    if(p.x*c.x+p.y*c.y+p.z*c.z+p.w+Abs(p.x)*e.x+Abs(p.y)*e.y+Abs(p.z)*e.z<0)return false;
                }
                return true;
            }

            // Os blocos de geometria fixa são divididos uma vez no eixo mais longo.
            // Percorrer a árvore por recorte evita testar a cidade inteira por vidro.
            struct Item
            {
                public Objeto obj;
                public Lote lote;
                public Bounds caixa;
                public uint visita;
                public bool visivel,distante,alternar;
            }
            struct No
            {
                public Bounds caixa;
                public int inicio,fim,proximo;
                public bool cidade;
            }
            sealed class Ordenar : IComparer<Item>
            {
                public int eixo;
                public int Compare(Item a,Item b)=>a.caixa.center[eixo].CompareTo(b.caixa.center[eixo]);
            }
            readonly Ordenar ordenar=new();
            readonly List<No> arvore=new();
            Item[] itens;
            uint visita;
            void Dividir(int inicio,int fim)
            {
                int atual=arvore.Count;
                arvore.Add(default);
                var caixa=itens[inicio].caixa;
                for(int i=inicio+1;i<fim;i++)caixa.Encapsulate(itens[i].caixa);
                int folhas=fim;
                if(fim-inicio>5)
                {
                    var s=caixa.size;
                    ordenar.eixo=s.x>s.z?0:2;
                    if(s.y>s[ordenar.eixo])ordenar.eixo=1;
                    Array.Sort(itens,inicio,fim-inicio,ordenar);
                    int meio=(inicio+fim)/2;
                    Dividir(inicio,meio);Dividir(meio,fim);
                    folhas=inicio;
                }
                bool cidade=false;
                for(int j=inicio;j<fim&&!cidade;j++)cidade=itens[j].obj.cidade;
                arvore[atual]=new No{caixa=caixa,inicio=inicio,fim=folhas,proximo=arvore.Count,cidade=cidade};
            }

            void ConstruirArvore()
            {
                itens=new Item[fixos.Count+cidade.Count];int n=0;
                foreach(var obj in fixos)
                {
                    if(!obj.r)continue;
                    var caixa=obj.r.bounds;var tam=caixa.size;
                    if(tam.y>25 && (tam.x>180 || tam.z>240))continue;
                    if(tam.sqrMagnitude<.05f)continue;
                    Lote lote=default;
                    if(rua.enableInstancing && obj.r.TryGetComponent(out MeshFilter filtro) && filtro.sharedMesh)
                    {
                        var mesh=filtro.sharedMesh;
                        int sub=(obj.r.isPartOfStaticBatch?((MeshRenderer)obj.r).subMeshStartIndex:0)+obj.sub;
                        if(sub<mesh.subMeshCount)
                            lote=new Lote{mesh=mesh,sub=sub,modelo=obj.r.localToWorldMatrix};
                    }
                    bool alternar=lote.mesh&&obj.fundo;
                    itens[n++]=new Item{obj=obj,caixa=caixa,lote=lote,alternar=alternar};
                    if(alternar)
                    {
                        var fundo=new Lote{mesh=obj.fundo,modelo=obj.r.transform.localToWorldMatrix};
                        itens[n++]=new Item{obj=obj,caixa=caixa,lote=fundo,alternar=true,distante=true};
                    }
                }
                if(n>0)Dividir(0,n);
            }
            const int PorVetor=4;
            readonly Matrix4x4[] projecoes=new Matrix4x4[MaxJanelas];
            readonly Vector4[] cortesRua=new Vector4[MaxJanelas],regioes=new Vector4[MaxJanelas];
            readonly MaterialPropertyBlock blocoRua=new();
            readonly Vector4[] indicesRua=new Vector4[MaxJanelas/PorVetor];
            readonly List<int> fila=new();
            struct Lote
            {
                public Mesh mesh;
                public int sub;
                public int primeiro,total;
                public Matrix4x4 modelo;
            }
            readonly List<(int janela,int anterior)> listaRua=new();
            void Agendar(int k,int indice)
            {
                ref var item=ref itens[k];
                ref var lote=ref item.lote;
                if(lote.total==0)fila.Add(k);
                listaRua.Add((indice,lote.primeiro));
                lote.primeiro=listaRua.Count-1;lote.total++;
            }

            // O índice de instância escolhe uma projeção no mesmo atlas.
            // Há uma chamada por submalha estática, mesmo junto de várias vitrines.
            void EnviarLotes()
            {
                if(fila.Count==0)return;
                estatica.SetViewport(new Rect(0,0,Largura,Altura));
                estatica.SetGlobalMatrixArray("_ProjecoesRua",projecoes);
                estatica.SetGlobalVectorArray("_RegioesRua",regioes);
                estatica.SetGlobalVectorArray("_CortesRua",cortesRua);
                foreach(var k in fila)
                {
                    ref var item=ref itens[k];
                    ref var lote=ref item.lote;
                    int pos=lote.primeiro;
                    for(int j=0;j<lote.total;j++)
                    {
                        var par=listaRua[pos];
                        indicesRua[j/PorVetor][j%PorVetor]=par.janela;
                        pos=par.anterior;
                    }
                    blocoRua.SetVectorArray("_IndicesRua",indicesRua);
                    blocoRua.SetMatrix("_ModeloRua",lote.modelo);
                    blocoRua.SetVector(Tinta,item.obj.cor);
                    if(!ReferenceEquals(item.obj.atlas,null))blocoRua.SetTexture(TexturaRua,item.obj.atlas);
                    estatica.DrawMeshInstancedProcedural(lote.mesh,lote.sub,rua,2,lote.total,blocoRua);
                    Desenhos++;
                    lote.total=0;
                }
                fila.Clear();listaRua.Clear();
            }
            // Repetir só os comandos estáticos quando a projeção é idêntica.
            // As duas passagens continuam rasterizando a cada quadro, inclusive em pausa.
            readonly CommandBuffer estatica=new(){name="Solana · Rua fixa"};
            readonly List<int> consultados=new();
            readonly List<Janela> anteriores=new();
            Matrix4x4 ultimaVista;
            int ultimaMascara,desenhosFixos;
            bool MesmaVista(in Matrix4x4 vp,int mask)
            {
                if(mask!=ultimaMascara || !vp.Equals(ultimaVista) || janelas.Count!=anteriores.Count)return false;
                for(int k=0;k<janelas.Count;k++)
                {
                    var a=anteriores[k];var b=janelas[k];
                    if(!a.limites.Equals(b.limites) || !a.plano.Equals(b.plano) || a.coberta!=b.coberta || a.carro!=b.carro || a.largura!=b.largura ||
                        a.altura!=b.altura || !a.min.Equals(b.min) || !a.max.Equals(b.max))return false;
                }
                foreach(int k in consultados)
                    if(itens[k].visivel!=Visivel(itens[k].obj.r,mask))return false;
                return true;
            }
            void DesenharRua(int mask,int indice,in Bounds vizinhanca)
            {
                for(int k=0;k<arvore.Count;)
                {
                    var no=arvore[k++];
                    if((!no.cidade&&!vizinhanca.Intersects(no.caixa))||!Dentro(no.caixa,cortes)){k=no.proximo;continue;}
                    for(int j=no.inicio;j<no.fim;j++)
                    {
                        ref var item=ref itens[j];
                        bool perto=vizinhanca.Intersects(item.caixa);
                        if(!perto&&!item.obj.cidade)continue;
                        // Um único nível por plano, sem sobrepor a malha de fundo.
                        if(item.alternar && perto==item.distante)continue;
                        if(!Dentro(item.caixa,cortes))continue;
                        if(item.visita!=visita)
                        {
                            consultados.Add(j);item.visita=visita;
                            item.visivel=Visivel(item.obj.r,mask);
                        }
                        if(!item.visivel)continue;
                        if(!ReferenceEquals(item.lote.mesh,null))Agendar(j,indice);
                        else Desenhar(estatica,item.obj,0);
                    }
                }
            }
            // Manter a fase do filtro no centro da câmera enquanto o retângulo se move.
            // A borda livre absorve o arredondamento sem misturar painéis vizinhos.
            static float Ancorar(ref float a,ref float b,float pixels,int tela)
            {
                float passo=(pixels-2)/(b-a);
                if(passo>tela*.5f && passo<tela*.62f)passo=tela*.5f;
                a=Floor(a*passo)/passo;
                b=a+pixels/passo;
                return passo;
            }
            void Rua(Camera camera,Material mat,int mask,Historico historico,in Matrix4x4 vp)
            {
                janelas.Clear();semEspaco=0;
                var olho=camera.transform.position;
                int largura=camera.scaledPixelWidth,altura=camera.scaledPixelHeight;
                foreach(var v in vistas)
                {
                    bool coberta=false;
                    for(int k=0;k<Capturas;k++)
                    {
                        var escolhida=historico.planos[k];
                        if(escolhida.presenca<.999f || !MesmoPlano(v.plano,escolhida.plano))continue;
                        float limite=v.carro?alcancePlano.z:alcancePlano.x;
                        coberta=(v.limites.center-olho).magnitude+v.limites.extents.magnitude<limite;
                    }
                    // Reservar o espaço também na promoção evita redimensionar os demais painéis.
                    if(janelas.Count>=MaxJanelas){semEspaco++;continue;}
                    var b=v.limites;
                    b.Expand(.18f);
                    if(!Projetar(vp,b,out var a,out var z)){a=-Vector2.one;z=Vector2.one;}
                    var d=(z-a)*.5f;
                    if(d.x<=.0001f || d.y<=.0001f)continue;
                    float densidade=Lerp(1.16f,.48f,SmoothStep(0,1,InverseLerp(24,85,v.distancia)));
                    janelas.Add(new Janela{coberta=coberta,carro=v.carro,limites=b,plano=v.plano,min=a,max=z,
                        largura=Clamp(CeilToInt(largura*d.x*densidade),32,1344),
                        altura=Clamp(CeilToInt(altura*d.y*densidade),24,864)});
                }
                if(janelas.Count==0)return;
                janelas.Sort(static (a,b)=>b.altura.CompareTo(a.altura));
                float escala=1;
                if(!Distribuir(escala))
                {
                    float min=.05f,max=1;
                    for(int k=0;k<7;k++)
                    {
                        float medir=(min+max)*.5f;
                        if(Distribuir(medir))min=medir;else max=medir;
                    }
                    escala=min;Distribuir(escala);
                }
                if(!atlas)
                {
                    atlas=new RenderTexture(Largura,Altura,24,RenderTextureFormat.ARGB32,RenderTextureReadWrite.Linear)
                    {
                        name="Solana · Atlas da rua",hideFlags=HideFlags.HideAndDontSave,
                        filterMode=FilterMode.Bilinear,wrapMode=TextureWrapMode.Clamp
                    };
                    atlas.Create();
                }
                if(itens==null)ConstruirArvore();
                bool refazer=!MesmaVista(vp,mask);
                if(refazer)
                {
                    visita++;consultados.Clear();
                    anteriores.Clear();anteriores.AddRange(janelas);
                    ultimaVista=vp;ultimaMascara=mask;
                    estatica.Clear();estatica.SetRenderTarget(atlas);
                }
                int moveisDesenhados=0;
                ultimaCor=Vector4.zero;ultimoAtlas=null;
                cmd.SetGlobalVector("_OlhoRua",olho);
                cmd.SetRenderTarget(atlas);
                cmd.ClearRenderTarget(true,true,Color.clear);
                var lente=camera.projectionMatrix;
                var olhos=camera.worldToCameraMatrix;
                var gpu=GL.GetGPUProjectionMatrix(lente,false)*olhos;
                int total=0;
                for(int i=0;i<janelas.Count;i++)
                {
                    var j=janelas[i];
                    if(j.coberta)continue;
                    var p=j.plano;
                    float w=2*CeilToInt(j.largura*escala*.5f),h=2*CeilToInt(j.altura*escala*.5f);
                    float sx=Ancorar(ref j.min.x,ref j.max.x,w,largura);
                    float sy=Ancorar(ref j.min.y,ref j.max.y,h,altura);
                    var rect=new Rect(j.x+2,j.y+2,w,h);
                    var rec=Matrix4x4.identity;
                    rec.m00=2*sx/w;rec.m11=2*sy/h;
                    rec.m03=-1-rec.m00*j.min.x;rec.m13=-1-rec.m11*j.min.y;
                    var reflexao=Refletir(p);
                    var recorte=rec*lente;
                    // Delimitar em torno da vitrine até em visadas rasantes.
                    // A distância axial da câmera sozinha abrange quarteirões nas laterais.
                    var vizinhanca=j.limites;
                    // Só adereços, vegetação e atores usam o raio curto.
                    // As vias e os edifícios usam o frustum completo do jogador.
                    vizinhanca.Expand(2*48+1);
                    GeometryUtility.CalculateFrustumPlanes(recorte*olhos*reflexao,refletido);
                    Vector3 n=p;
                    p.w-=j.carro?.02f:CorteFachada;
                    refletido[4]=new Plane(n,p.w);

                    for(int k=0;k<6;k++)
                    {
                        var plano=refletido[k];
                        cortes[k]=plano.normal;cortes[k].w=plano.distance;
                    }
                    projecoes[i]=rec*gpu*reflexao;
                    cortesRua[i]=p;
                    regioes[i]=new Vector4(w/Largura,h/Altura,(2*rect.x+w)/Largura-1,
                        SystemInfo.graphicsUVStartsAtTop?1-(2*rect.y+h)/Altura:(2*rect.y+h)/Altura-1);
                    bool iniciou=false;
                    foreach(var obj in proximos)
                    {
                        var caixa=obj.r.bounds;
                        if(!vizinhanca.Intersects(caixa)||!Dentro(caixa,cortes))continue;
                        if(!iniciou)
                        {
                            cmd.SetGlobalVector("_CorteRua",p);
                            cmd.SetGlobalMatrix("_VistaRua",projecoes[i]);
                            cmd.SetViewport(rect);
                            iniciou=true;
                        }
                        Desenhar(cmd,obj,0);
                        moveisDesenhados++;
                    }
                    if(refazer)
                    {
                        var cor=ultimaCor;var textura=ultimoAtlas;
                        ultimaCor=Vector4.zero;ultimoAtlas=null;
                        estatica.SetGlobalVector("_CorteRua",p);
                        estatica.SetGlobalMatrix("_VistaRua",projecoes[i]);
                        estatica.SetViewport(rect);
                        DesenharRua(mask,i,vizinhanca);
                        ultimaCor=cor;ultimoAtlas=textura;
                    }
                    planosRua[total]=j.plano;
                    float y=rect.y-sy*j.min.y;
                    if(SystemInfo.graphicsUVStartsAtTop){y=rect.y+sy*j.max.y;sy=-sy;}
                    uvRua[total++]=new Vector4(sx/Largura,sy/Altura,(rect.x-sx*j.min.x)/Largura,y/Altura);
                }
                mat.SetInt("_TotalRua",total);
                if(refazer)
                {
                    EnviarLotes();
                    desenhosFixos=Desenhos-moveisDesenhados;
                }
                else Desenhos+=desenhosFixos;
                Graphics.ExecuteCommandBuffer(cmd);
                cmd.Clear();
                Graphics.ExecuteCommandBuffer(estatica);
                mat.SetTexture("_VidroRua",atlas);
                mat.SetVector("_PassoRua",new Vector4(.54f/Largura,.54f/Altura,0,0));
                mat.SetMatrix("_TelaRua",vp);
                mat.SetVectorArray("_PlanosRua",planosRua);
                mat.SetVectorArray("_RetangulosRua",uvRua);
            }

            static bool Projetar(Matrix4x4 vp,Bounds limites,out Vector2 a,out Vector2 b)
            {
                Vector3 min=limites.min,max=limites.max;
                a=Vector2.one;b=-Vector2.one;
                for(int k=0;k<8;k++)
                {
                    var q=vp*new Vector4((k&1)==0?min.x:max.x,(k&2)==0?min.y:max.y,
                        (k&4)==0?min.z:max.z,1);
                    if(q.w<=.05f)return false;
                    Vector2 xy=new(q.x/q.w,q.y/q.w);
                    a=Vector2.Min(a,xy);b=Vector2.Max(b,xy);
                }
                a=Vector2.Max(a,-Vector2.one);b=Vector2.Min(b,Vector2.one);
                return true;
            }

            // Recortar o frustum aos painéis coplanares. Isso reduz o custo
            // dos atores na esquina e dá mais texels a cada janela visível.
            static Matrix4x4 Recorte(Matrix4x4 vp,Bounds limites)
            {
                limites.Expand(.24f);
                if(!Projetar(vp,limites,out var a,out var b))return Matrix4x4.identity;
                var d=b-a;
                if(d.x<.001f||d.y<.001f)return Matrix4x4.identity;
                var m=Matrix4x4.identity;
                m.m00=2/d.x;m.m11=2/d.y;
                m.m03=-(a.x+b.x)/d.x;m.m13=-(a.y+b.y)/d.y;
                return m;
            }

            readonly Camera[] auxiliares=new Camera[3];
            readonly UniversalRenderPipeline.SingleCameraRequest[] pedidos={new(),new(),new()};
            readonly Peliculas secundaria=new(){indice=1};
            readonly float[] distancias=new float[32];
            Renderer agua;
            static readonly int ReflexoRio=Shader.PropertyToID("_SolanaReflexoRio");
            static readonly int MatrizRio=Shader.PropertyToID("_SolanaMatrizRio");
            static readonly int ForcaRio=Shader.PropertyToID("_SolanaForcaRio");

            // O tamanho do alvo é apenas capacidade. O recorte ocupa a quantidade
            // de texels pedida por cada eixo, incluindo em vitrines largas e baixas.
            // As dimensões pares preservam os centros das amostras na troca do alvo.
            RenderTexture Textura(int indice,Camera camera,Matrix4x4 recorte,float distancia,ref Matrix4x4 proj)
            {
                if(indice==2)return espelhos[2]??=RT("Espelho Rio",576,324,24);
                float reducao=SmoothStep(0,1,InverseLerp(36,82,distancia));
                float densidade=Lerp(1.55f,.72f,reducao);
                int maximo=camera.scaledPixelWidth>2200?2560:1920;
                int w=Clamp(2*CeilToInt(camera.scaledPixelWidth*densidade/(2*recorte.m00)),64,maximo);
                int h=Clamp(2*CeilToInt(camera.scaledPixelHeight*densidade/(2*recorte.m11)),48,1024);
                // Uma reserva por vista. Ao afastar ou alternar Scene/Game,
                // mudar só o recorte evita recriar buffers no meio do movimento.
                var t=espelhos[indice];
                if(!t || t.width<maximo)
                {
                    if(auxiliares[indice])auxiliares[indice].targetTexture=null;
                    Descartar(t);
                    espelhos[indice]=t=RT(indice==0?"Espelho A":"Espelho B",maximo,1024,24);
                }
                proj.SetRow(0,proj.GetRow(0)*((float)w/t.width));
                proj.SetRow(1,proj.GetRow(1)*((float)h/t.height));
                return t;
            }

            void Espelho(int indice,Camera camera,Material mat,int mask,Vista vista)
            {
                bool rio=indice==2;
                var p=vista.plano;
                var reflexao=Refletir(p);
                var view=camera.worldToCameraMatrix*reflexao;
                // Trocar a orientação horizontal no espaço da vista e na amostragem.
                // Assim a face frontal e os billboards mantêm a orientação esperada.
                view.SetRow(0,-view.GetRow(0));
                var lente=camera.projectionMatrix;
                lente.m02=-lente.m02;
                var recorte=rio?Matrix4x4.identity:Recorte(lente*view,vista.limites);
                // Manter a borda de filtragem fora do enquadramento, inclusive
                // quando a vitrine ocupa a largura inteira de uma tela 32:9.
                if(!rio)
                {
                    recorte.SetRow(0,recorte.GetRow(0)*.98f);
                    recorte.SetRow(1,recorte.GetRow(1)*.98f);
                }
                var proj=recorte*lente;
                var culling=proj;
                if(!auxiliares[indice])
                {
                    var go=new GameObject("Solana · Vista refletida"){hideFlags=HideFlags.HideAndDontSave};
                    var c=go.AddComponent<Camera>();
                    c.enabled=false;c.useOcclusionCulling=false;c.allowMSAA=false;
                    c.cameraType=CameraType.Game;
                    auxiliares[indice]=c;
                }
                var visor=auxiliares[indice];
                var olho=reflexao.MultiplyPoint3x4(camera.transform.position);
                visor.transform.SetPositionAndRotation(olho,Quaternion.LookRotation(
                    reflexao.MultiplyVector(camera.transform.forward),reflexao.MultiplyVector(camera.transform.up)));
                visor.cullingMask=mask;
                visor.nearClipPlane=.04f;
                visor.fieldOfView=camera.fieldOfView;
                visor.worldToCameraMatrix=view;
                visor.projectionMatrix=proj;
                // Plano oblíquo no espaço da vista. Rejeitar geometria atrás
                // do vidro sem alterar o recorte no plano XY.
                var corte=p;
                corte.w-=rio ? .085f : vista.carro ? .026f : CorteFachada;
                var obliqua=visor.CalculateObliqueMatrix(view.inverse.transpose*corte);
                var alvo=Textura(indice,camera,recorte,vista.distancia,ref obliqua);
                visor.targetTexture=alvo;
                // A projeção oblíqua desloca o plano distante. Limitar o culling
                // independentemente dela evita trazer a floresta inteira para cada janela.
                float fundo=Lerp(88,56,SmoothStep(0,1,InverseLerp(36,80,vista.distancia)));
                var alcance=rio?40:Min(camera.farClipPlane,Abs(Vector3.Dot(p,olho)+p.w)+fundo);
                culling.SetRow(2,Matrix4x4.Perspective(camera.fieldOfView,camera.aspect,.04f,alcance).GetRow(2));
                visor.cullingMatrix=culling*view;
                visor.projectionMatrix=obliqua;
                visor.farClipPlane=alcance;
                Array.Fill(distancias,alcance);
                visor.layerCullDistances=distancias;
                var dados=visor.GetUniversalAdditionalCameraData();
                dados.renderShadows=false;
                dados.requiresColorOption=CameraOverrideOption.Off;
                dados.requiresDepthOption=CameraOverrideOption.Off;
                visor.clearFlags=CameraClearFlags.SolidColor;
                visor.backgroundColor=Color.clear;
                if(!rio)
                {
                    GeometryUtility.CalculateFrustumPlanes(visor.cullingMatrix,refletido);
                    // Usar só dados já prontos. A segunda fachada não abre outra vista.
                    secundaria.material=rua;
                    rua.SetFloat("_PanoramaAtivo",mat.GetFloat("_TemNuvens"));
                    if(ceu)rua.SetTexture("_Panorama",ceu);
                    secundaria.itens.Clear();
                    foreach(var (r,peca) in vidros)
                    {
                        if(!Visivel(r,mask))continue;
                        Bounds b=r.bounds;
                        if(b.SqrDistance(olho)>44*44||!GeometryUtility.TestPlanesAABB(refletido,b))continue;
                        secundaria.itens.Add((r.transform.localToWorldMatrix,peca.pelicula));
                    }
                    // As vias e fachadas além do corte de detalhe continuam até
                    // o fundo da câmera original. Reusar a profundidade da captura.
                    secundaria.fundo.Clear();
                    var fim=refletido[5];
                    var raio=AbsNormal(fim.normal);
                    GeometryUtility.CalculateFrustumPlanes(proj*view,refletido);
                    foreach(var obj in cidade)
                    {
                        if(!Visivel(obj.r,mask))continue;
                        var b=obj.r.bounds;
                        if(fim.GetDistanceToPoint(b.center)>=-Vector3.Dot(raio,b.extents))continue;
                        if(GeometryUtility.TestPlanesAABB(refletido,b))secundaria.fundo.Add(obj);
                    }
                    if(secundaria.itens.Count>0||secundaria.fundo.Count>0)dados.scriptableRenderer.EnqueuePass(secundaria);
                }
                UnityEngine.VFX.VFXManager.PrepareCamera(visor);
                pedidos[indice].destination=alvo;
                // Na água a rua grava só profundidade. O perfil de margem continua
                // sob os atores, rastros e partículas. Nunca ler a RT em escrita.
                if(rio)Shader.SetGlobalFloat(ForcaRio,-1);
                try { RenderPipeline.SubmitRenderRequest(visor,pedidos[indice]); }
                finally { if(rio)Shader.SetGlobalFloat(ForcaRio,0); }
                var vp=GL.GetGPUProjectionMatrix(obliqua,true)*view;
                if(rio)
                {
                    Shader.SetGlobalTexture(ReflexoRio,alvo);
                    Shader.SetGlobalMatrix(MatrizRio,vp);
                    return;
                }
                mat.SetVector(indice==0?"_PlanoA":"_PlanoB",p);
                mat.SetMatrix(indice==0?"_MatrizA":"_MatrizB",vp);
                float mistura=SmoothStep(0,1,vista.presenca);
                mat.SetFloat(indice==0?"_MisturaA":"_MisturaB",mistura);
                mat.SetTexture(indice==0?"_FachadaA":"_FachadaB",alvo);
            }
        }

        sealed class Peliculas : ScriptableRenderPass
        {
            internal readonly List<Objeto> fundo=new();
            internal int indice;
            internal Material material;
            internal readonly List<(Matrix4x4,Mesh)> itens=new();
            internal Peliculas(){renderPassEvent=RenderPassEvent.AfterRenderingOpaques;}
            sealed class Dados { public Peliculas origem; }
            public override void RecordRenderGraph(RenderGraph graph,ContextContainer frame)
            {
                var recursos=frame.Get<UniversalResourceData>();
                using var pass=graph.AddRasterRenderPass<Dados>("Solana · Vidros",out var dados);
                dados.origem=this;
                pass.SetRenderAttachment(recursos.activeColorTexture,0,AccessFlags.Write);
                pass.SetRenderAttachmentDepth(recursos.activeDepthTexture,fundo.Count>0?AccessFlags.ReadWrite:AccessFlags.Read);
                pass.SetRenderFunc(static (Dados d,RasterGraphContext ctx)=>{
                    foreach(var obj in d.origem.fundo)
                    {
                        if(obj.fundo)ctx.cmd.DrawMesh(obj.fundo,obj.r.transform.localToWorldMatrix,d.origem.material,0,3);
                        else ctx.cmd.DrawRenderer(obj.r,d.origem.material,obj.sub,3);
                    }
                    foreach(var (m,mesh) in d.origem.itens)
                        ctx.cmd.DrawMesh(mesh,m,d.origem.material,0,d.origem.indice);
                });
            }
        }
    }
}
