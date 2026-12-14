using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.SceneManagement;

namespace ExoBeasts.Solana
{
    // Profundidade da cidade vista do sol. Fica ancorada no mundo, sem
    // acompanhar a câmera. Os personagens continuam no mapa dinâmico da URP.
    internal static class SolPoente
    {
        const int Tamanho = 4096;
        static readonly int Atlas = Shader.PropertyToID("_SolanaPoente");
        static readonly int Ativo = Shader.PropertyToID("_SolanaPoenteAtivo");
        static RenderTexture profundidade;
        static Material opacos;
        static Vector3 direcao;
        static int cena;
        static bool atualizar;

        internal static void Invalidar()
        {
            if (!Application.isPlaying) atualizar = true;
        }
#if UNITY_EDITOR
        internal static UnityEditor.UndoPropertyModification[] AoEditar(UnityEditor.UndoPropertyModification[] alteracoes)
        {
            if (!Application.isPlaying && profundidade)
                foreach (var item in alteracoes)
                    if (item.currentValue?.target is Transform t && t.gameObject.scene.handle == cena)
                    {
                        string nome = t.root.name;
                        if (nome == "Solana" || nome == "Mapa") { atualizar = true; break; }
                    }
            return alteracoes;
        }
#endif

        internal static void Liberar()
        {
            Shader.SetGlobalFloat(Ativo, 0);
            Shader.SetGlobalTexture(Atlas, null);
            if (profundidade)
            {
                profundidade.Release();
                CoreUtils.Destroy(profundidade);
            }
            if (opacos) CoreUtils.Destroy(opacos);
            profundidade = null;
            opacos = null;
        }

        internal static void Preparar(Scene mapa)
        {
            var sol = RenderSettings.sun;
            if (!sol || !sol.isActiveAndEnabled || sol.type != LightType.Directional ||
                sol.shadows == LightShadows.None || sol.transform.forward.y >= -.01f)
            {
                if (profundidade) Liberar();
                return;
            }
            Vector3 luz = -sol.transform.forward;
            Shader.SetGlobalFloat("_SolanaForca", sol.shadowStrength);
            if (!atualizar && profundidade && profundidade.IsCreated() && cena == mapa.handle &&
                (direcao - luz).sqrMagnitude < 1e-9f) return;

            Shader.SetGlobalFloat(Ativo, 0);
            if (!SystemInfo.SupportsRenderTextureFormat(RenderTextureFormat.Shadowmap) ||
                SystemInfo.maxTextureSize < Tamanho) return;
            if (!opacos)
            {
                Shader shader = Resources.Load<Shader>("ProfundidadeSolana");
                if (!shader || !shader.isSupported) return;
                opacos = CoreUtils.CreateEngineMaterial(shader);
            }
            if (!profundidade)
                profundidade = new RenderTexture(Tamanho, Tamanho, 16, RenderTextureFormat.Shadowmap)
                {
                    name = "Solana · Profundidade do poente",
                    hideFlags = HideFlags.HideAndDontSave,
                    filterMode = FilterMode.Bilinear,
                    wrapMode = TextureWrapMode.Clamp,
                    useMipMap = false,
                    autoGenerateMips = false
                };
            if (!profundidade.IsCreated() && !profundidade.Create()) return;

            // Eixos ortogonais à luz. A faixa vertical menor reserva resolução
            // para a dimensão mais comprimida pelo sol baixo.
            Vector3 eixo = Vector3.Cross(luz, Vector3.up);
            Vector3 u = eixo.sqrMagnitude > .0001f ? eixo.normalized : Vector3.right;
            Vector3 v = Vector3.Cross(u, luz).normalized;
            Vector3 centro = new Vector3(20, 32, 0);
            Vector4 Linha(Vector3 n, float largura) =>
                new Vector4(n.x, n.y, n.z, largura * .5f - Vector3.Dot(n, centro)) / largura;
            Shader.SetGlobalVector("_SolanaU", Linha(u, 432));
            Shader.SetGlobalVector("_SolanaV", Linha(v, Mathf.Max(168, 420 * luz.y + 44)));
            Shader.SetGlobalVector("_SolanaD", Linha(luz, 800));
            Shader.SetGlobalFloat("_SolanaTexel", 1f / Tamanho);
            using var cmd = new CommandBuffer { name = "Solana · Atualizar sombra da cidade" };
            cmd.SetRenderTarget(profundidade);
            cmd.ClearRenderTarget(true, false, Color.clear);
            int partes = 0;
            int trilhas = LayerMask.NameToLayer("Trilhas");
            foreach (GameObject raiz in mapa.GetRootGameObjects())
            {
                if (raiz.name != "Solana" && raiz.name != "Mapa") continue;
                foreach (var r in raiz.GetComponentsInChildren<MeshRenderer>())
                {
                    if (!r.enabled || r.shadowCastingMode == ShadowCastingMode.Off ||
                        r.gameObject.layer == trilhas) continue;
                    if (!r.TryGetComponent(out MeshFilter filtro) || !filtro.sharedMesh) continue;
                    var materiais = r.sharedMaterials;
                    for (int i = 0; i < materiais.Length; i++)
                    {
                        Material original = materiais[i];
                        if (!original || original.renderQueue > (int)RenderQueue.GeometryLast) continue;
                        int pass = original.FindPass("ProfundidadePoente");
                        if (pass >= 0) cmd.DrawRenderer(r, original, i, pass);
                        else
                        {
                            if (original.FindPass("ShadowCaster") < 0 || !original.GetShaderPassEnabled("ShadowCaster")) continue;
                            cmd.DrawRenderer(r, opacos, i, 0);
                        }
                        partes++;
                    }
                }
            }
            if (partes == 0)
            {
                Liberar();
                return;
            }
            Graphics.ExecuteCommandBuffer(cmd);
            Shader.SetGlobalTexture(Atlas, profundidade);
            Shader.SetGlobalFloat(Ativo, 1);
            direcao = luz;
            cena = mapa.handle;
            atualizar = false;
        }
    }
}
