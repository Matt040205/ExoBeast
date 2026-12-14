using System;
using ExoBeasts.Managers;
using Unity.Netcode;
using UnityEngine;
using UnityEngine.Experimental.Rendering;
using UnityEngine.Rendering;
using UnityEngine.Rendering.RenderGraphModule;
using UnityEngine.Rendering.Universal;

namespace ExoBeasts.Solana
{
    // Um campo compartilhado pelo mapa. A câmera só escolhe como amostrá-lo.
    internal static class CeuSolana
    {
        static readonly int Vento = Shader.PropertyToID("_SolanaBrisa");
        static readonly int Trajeto = Shader.PropertyToID("_SolanaTrajeto");
        static readonly int Camadas = Shader.PropertyToID("_SolanaCamadas");
        static readonly int Fase = Shader.PropertyToID("_Fase");
        static readonly int Velocidade = Shader.PropertyToID("_Velocidade");
        static readonly int Detalhe = Shader.PropertyToID("_Detalhe");
        static readonly int Cobertura = Shader.PropertyToID("_Cobertura");
        static readonly int Deformacao = Shader.PropertyToID("_Deformacao");
        static readonly int Intensidade = Shader.PropertyToID("_SombraNuvens");
        static readonly int Vapor = Shader.PropertyToID("_SolanaVapor");
        static readonly int Forca = Shader.PropertyToID("_SolanaForcaVapor");
        static readonly int EixoU = Shader.PropertyToID("_SolanaVaporU");
        static readonly int EixoV = Shader.PropertyToID("_SolanaVaporV");
        static readonly int RaioSolar = Shader.PropertyToID("_SolanaRaioSolar");
        static Projecao projecao;
        static NuvensPass nuvens;
        internal static Material MaterialDoCeu => nuvens?.material;
        static double inicioSolo, amostraLocal, amostraServidor;
        static bool emRede;

        // Não somar deltaTime por quadro. O mesmo instante do servidor precisa
        // produzir o mesmo deslocamento mesmo com taxas de quadros diferentes.
        static double Relogio()
        {
#if UNITY_EDITOR
            if (!Application.isPlaying) return UnityEditor.EditorApplication.timeSinceStartup;
#endif
            var rede = NetworkManager.Singleton;
            if (rede && rede.IsListening && (GameModeManager.CurrentMode == GameMode.Multiplayer ||
                !rede.IsServer || rede.ConnectedClientsIds.Count > 1))
            {
                double servidor = rede.ServerTime.Time;
                double agora = Time.unscaledTimeAsDouble;
                double delta = agora - amostraLocal;
                double previsto = amostraServidor + delta;
                double erro = servidor - previsto;
                // Uma nova sessão parte do instante real. Diluir pequenas
                // correções sem recomeçar o trajeto nem acumular deriva.
                amostraServidor = !emRede || Math.Abs(erro) > .25 || delta < 0
                    ? servidor : previsto + erro*(1-Math.Exp(-delta*9));
                emRede = true;
                amostraLocal = agora;
                return amostraServidor;
            }
            emRede = false;
            return Time.timeAsDouble - inicioSolo;
        }

        // Integral de um vento com períodos distintos. A derivada orienta
        // as folhas e a integral transporta o vapor sem saltos nas viradas.
        internal static Vector4 Movimento(double t)
        {
            double a = t*.017, b = t*.046, c = t*.031, d = t*.072;
            return new Vector4((float)(104*Math.Sin(a) + 29*Math.Sin(b)),
                (float)(60*Math.Sin(c) + 15*(1-Math.Cos(d))),
                (float)(1.768*Math.Cos(a) + 1.334*Math.Cos(b)),
                (float)(1.86*Math.Cos(c) + 1.08*Math.Sin(d)));
        }

        internal static void Liberar()
        {
            Shader.SetGlobalVector(Vento,Vector4.zero);
            Shader.SetGlobalFloat(Forca,0);
            Shader.SetGlobalTexture(Vapor,null);
            projecao?.Dispose();
            projecao = null;
            if (nuvens != null) CoreUtils.Destroy(nuvens.material);
            nuvens = null;
            emRede = false;
        }

        internal static ScriptableRenderPass Preparar(Camera camera)
        {
            var ceu = RenderSettings.skybox;
            if (!ceu || !ceu.HasProperty(Cobertura) || !ceu.HasProperty(Detalhe))
            {
                Shader.SetGlobalVector(Vento,Vector4.zero);
                Shader.SetGlobalFloat(Forca,0);
                return null;
            }
            if (nuvens == null || !nuvens.material)
            {
                var shader = Resources.Load<Shader>("NuvensSolana");
                if (!shader || !shader.isSupported) return null;
                nuvens = new NuvensPass(CoreUtils.CreateEngineMaterial(shader));
                inicioSolo = Time.timeAsDouble;
            }
            double tempo = Relogio()*ceu.GetFloat(Velocidade) + ceu.GetFloat(Fase);
            var m = Movimento(tempo);
            Vector2 direcao = new Vector2(.199f*m.z-.98f*m.w,.98f*m.z+.199f*m.w);
            Shader.SetGlobalVector(Vento,new Vector4(direcao.x,direcao.y,(float)tempo,1));
            var mat = nuvens.material;
            var trajeto = new Vector4(m.x,m.y,(float)tempo,ceu.GetFloat(Cobertura));
            float forma = ceu.GetFloat(Deformacao);
            mat.SetVector(Trajeto,trajeto);
            mat.SetFloat(Deformacao,forma);
            // Mesmo durante a construção o sol continua iluminando a cidade.
            var sol = RenderSettings.sun;
            float forca = ceu.GetFloat(Intensidade);
            if (forca > 0 && sol && sol.isActiveAndEnabled && sol.type == LightType.Directional &&
                sol.transform.forward.y < -.01f && sol.intensity > 0 &&
                SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.R8))
            {
                projecao ??= new Projecao();
                projecao.Atualizar(mat,-sol.transform.forward,trajeto,forma,forca);
            }
            else Shader.SetGlobalFloat(Forca,0);
            if (camera.orthographic || camera.clearFlags != CameraClearFlags.Skybox) return null;
            // A câmera aérea estabilizada olha para o chão. Nenhuma simulação
            // depende desta saída e as outras câmeras continuam vendo o céu.
            var olhar = camera.transform.forward.y;
            var peso = 1 - Mathf.SmoothStep(0,1,Mathf.InverseLerp(146,194,camera.transform.position.y))
                * Mathf.SmoothStep(0,1,Mathf.InverseLerp(.55f,.96f,-olhar));
            if (peso < .001f) return null;
            int nivel = Mathf.Clamp(Mathf.RoundToInt(ceu.GetFloat(Detalhe)),0,2);
            // Manter o contorno em visores pequenos e limitar o custo em 4K.
            int pixels = camera.scaledPixelWidth * camera.scaledPixelHeight;
            nuvens.divisor = nivel == 2 || (nivel == 1 && pixels <= 640*480) ? 1 :
                nivel == 0 && pixels > 2560*1440 ? 3 : 2;
            nuvens.material.SetVector(Camadas, new Vector4(nuvens.divisor,nivel,peso,
                Mathf.SmoothStep(0, 1, Mathf.InverseLerp(.22f, .72f, -olhar))));
            return nuvens;
        }

        // Uma projeção ortogonal por instante, compartilhada por todas as câmeras.
        // Os dois alvos R8 ocupam 36 KiB e não dependem da resolução da tela.
        sealed class Projecao : IDisposable
        {
            const int Largura = 192, Altura = 96;
            readonly RenderTexture bruto = Alvo("Solana · Vapor visto do sol");
            readonly RenderTexture mapa = Alvo("Solana · Penumbra das nuvens");
            readonly CommandBuffer cmd = new CommandBuffer { name = "Solana · Projetar nuvens" };
            Vector3 luzAnterior;
            Vector4 trajetoAnterior;
            float formaAnterior;

            static RenderTexture Alvo(string nome) =>
                new RenderTexture(Largura,Altura,0,RenderTextureFormat.R8,RenderTextureReadWrite.Linear)
                {
                    name = nome, hideFlags = HideFlags.HideAndDontSave,
                    filterMode = FilterMode.Bilinear, wrapMode = TextureWrapMode.Clamp,
                    useMipMap = false, autoGenerateMips = false
                };

            public void Atualizar(Material mat, Vector3 luz, Vector4 trajeto, float forma, float forca)
            {
                if (!mapa.IsCreated() || !bruto.IsCreated() || !luz.Equals(luzAnterior) ||
                    !trajeto.Equals(trajetoAnterior) || forma != formaAnterior)
                {
                    if ((!bruto.IsCreated() && !bruto.Create()) || (!mapa.IsCreated() && !mapa.Create()))
                    {
                        Shader.SetGlobalFloat(Forca,0);
                        return;
                    }
                    Vector3 eixo = Vector3.Cross(luz,Vector3.up);
                    Vector3 u = eixo.sqrMagnitude > .0001f ? eixo.normalized : Vector3.right;
                    Vector3 v = Vector3.Cross(u,luz).normalized;
                    Vector3 centro = new Vector3(50,20,-12);
                    Vector4 Linha(Vector3 n, float metros) =>
                        new Vector4(n.x,n.y,n.z,metros*.5f-Vector3.Dot(n,centro))/metros;
                    Shader.SetGlobalVector(EixoU,Linha(u,768));
                    Shader.SetGlobalVector(EixoV,Linha(v,Mathf.Max(384,768*luz.y)));
                    mat.SetVector(RaioSolar,new Vector4(luz.x,luz.y,luz.z,1f/Largura));
                    mat.SetTexture("_VaporBruto",bruto);
                    cmd.Clear();
                    cmd.SetRenderTarget(bruto);
                    cmd.DrawProcedural(Matrix4x4.identity,mat,2,MeshTopology.Triangles,3);
                    cmd.SetRenderTarget(mapa);
                    cmd.DrawProcedural(Matrix4x4.identity,mat,3,MeshTopology.Triangles,3);
                    Graphics.ExecuteCommandBuffer(cmd);
                    luzAnterior = luz;
                    trajetoAnterior = trajeto;
                    formaAnterior = forma;
                }
                Shader.SetGlobalTexture(Vapor,mapa);
                Shader.SetGlobalFloat(Forca,Mathf.Clamp01(forca));
            }

            public void Dispose()
            {
                cmd.Release();
                bruto.Release();
                mapa.Release();
                CoreUtils.Destroy(bruto);
                CoreUtils.Destroy(mapa);
            }
        }

        sealed class NuvensPass : ScriptableRenderPass
        {
            internal readonly Material material;
            internal int divisor;
            internal NuvensPass(Material mat)
            {
                material = mat;
                // Unity troca o nome do objeto principal pelo nome do arquivo.
                foreach (var textura in Resources.LoadAll<Texture3D>("Atmosfera"))
                {
                    if (textura.format == TextureFormat.R8) material.SetTexture("_Relevo", textura);
                    else if (textura.name == "Turbulencia") material.SetTexture("_Turbulencia", textura);
                }
                renderPassEvent = RenderPassEvent.BeforeRenderingTransparents;
                ConfigureInput(ScriptableRenderPassInput.Depth);
            }

            sealed class Dados
            {
                internal Material material;
                internal TextureHandle nuvens;
            }

            public override void RecordRenderGraph(RenderGraph graph, ContextContainer frame)
            {
                var f = frame.Get<UniversalResourceData>();
                if (!f.cameraDepthTexture.IsValid()) return;
                var desc = graph.GetTextureDesc(f.cameraDepthTexture);
                desc.name = "Solana · Luz e opacidade";
                desc.format = GraphicsFormat.R16G16B16A16_SFloat;
                desc.msaaSamples = MSAASamples.None;
                desc.bindTextureMS = false;
                desc.clearBuffer = false;
                desc.filterMode = FilterMode.Bilinear;
                desc.width = (desc.width+divisor-1)/divisor;
                desc.height = (desc.height+divisor-1)/divisor;
                var volume = graph.CreateTexture(desc);
                using (var pass = graph.AddRasterRenderPass<Dados>("Solana · Volume 3D",out var dados))
                {
                    dados.material = material;
                    pass.UseTexture(f.cameraDepthTexture,AccessFlags.Read);
                    pass.SetRenderAttachment(volume,0,AccessFlags.WriteAll);
                    pass.SetRenderFunc(static (Dados d, RasterGraphContext ctx) =>
                        ctx.cmd.DrawProcedural(Matrix4x4.identity,d.material,0,MeshTopology.Triangles,3,1));
                }
                using (var pass = graph.AddRasterRenderPass<Dados>("Solana · Compor céu",out var dados))
                {
                    dados.material = material;
                    dados.nuvens = volume;
                    pass.UseTexture(volume,AccessFlags.Read);
                    pass.UseTexture(f.cameraDepthTexture,AccessFlags.Read);
                    pass.SetRenderAttachment(f.activeColorTexture,0,AccessFlags.Write);
                    pass.SetRenderFunc(static (Dados d,RasterGraphContext ctx) =>
                        Blitter.BlitTexture(ctx.cmd,d.nuvens,new Vector4(1,1,0,0),d.material,1));
                }
            }
        }
    }
}
