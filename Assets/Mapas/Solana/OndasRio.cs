using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ExoBeasts.Solana
{
    // Efeito local. Usa a posição exibida de cada jogador, inclusive o remoto
    // cujo CharacterController pode estar desabilitado. Não altera física nem rede.
    [DisallowMultipleComponent]
    internal sealed class OndasRio : MonoBehaviour
    {
        const int Limite = 4;
        const float Duracao = 1.35f;
        static readonly int Quantidade = Shader.PropertyToID("_SolanaTotalOndas");
        static readonly int Movimento = Shader.PropertyToID("_SolanaPassosRio");
        static readonly int Entrada = Shader.PropertyToID("_SolanaEntradasRio");

        sealed class Rastro
        {
            public GameObject jogador;
            public CharacterController controle;
            public Vector2 posicao, velocidade, origem;
            public float idade = Duracao;
            public bool molhado;
        }

        readonly List<GameObject> jogadores = new(Limite);
        readonly Rastro[] rastros = new Rastro[Limite];
        readonly Vector4[] passos = new Vector4[Limite];
        readonly Vector4[] entradas = new Vector4[Limite];
        float proximaBusca;
        Renderer agua;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSceneLoad)]
        static void Instalar()
        {
            Shader.SetGlobalFloat(Quantidade, 0);
            SceneManager.sceneLoaded -= AoCarregar;
            SceneManager.sceneLoaded += AoCarregar;
        }

        static void AoCarregar(Scene cena, LoadSceneMode modo)
        {
            if (cena.path != "Assets/Cenas/CenaMapaNOVO.unity") return;
            foreach (var raiz in cena.GetRootGameObjects())
            {
                if (raiz.name != "Mapa") continue;
                var rio = raiz.transform.Find("Water");
                if (rio && rio.TryGetComponent<Renderer>(out var r) &&
                    r.sharedMaterial && r.sharedMaterial.shader.name == "ExoBeast/Solana/Rio" &&
                    !rio.TryGetComponent<OndasRio>(out _))
                    rio.gameObject.AddComponent<OndasRio>();
            }
        }

        void OnEnable()
        {
            agua = GetComponent<Renderer>();
            proximaBusca = 0;
        }

        void OnDisable() => Shader.SetGlobalFloat(Quantidade, 0);

        void AtualizarJogadores()
        {
            // Funciona também no cliente. A lista de conexões é exclusiva do servidor.
            jogadores.Clear();
            GameObject.FindGameObjectsWithTag("Player", jogadores);
            for (int i = 0; i < Limite; i++)
                if (rastros[i] != null && (!rastros[i].controle || !jogadores.Contains(rastros[i].jogador)))
                    rastros[i] = null;

            foreach (var jogador in jogadores)
            {
                int livre = -1;
                for (int i = 0; i < Limite; i++)
                {
                    if (rastros[i]?.jogador == jogador) { livre = -1; break; }
                    if (livre < 0 && rastros[i] == null) livre = i;
                }
                if (livre >= 0 && jogador.TryGetComponent<CharacterController>(out var controle))
                    rastros[livre] = new Rastro { jogador = jogador, controle = controle };
            }
        }

        void LateUpdate()
        {
            if (Time.unscaledTime >= proximaBusca)
            {
                AtualizarJogadores();
                proximaBusca = Time.unscaledTime + .35f;
            }
            Publicar(agua.bounds, Time.deltaTime);
        }

        void Publicar(Bounds limites, float dt)
        {
            int total = 0;
            foreach (var r in rastros)
            {
                if (r == null || !r.controle || !r.jogador.activeInHierarchy) continue;
                var tr = r.jogador.transform;
                var p = tr.TransformPoint(r.controle.center);
                float altura = r.controle.height * Mathf.Abs(tr.lossyScale.y);
                p.y -= altura * .5f;
                var atual = new Vector2(p.x, p.z);
                float imersao = limites.max.y - p.y;
                bool molhado = imersao > .025f && imersao < altura &&
                    p.x > limites.min.x && p.x < limites.max.x && p.z > limites.min.z && p.z < limites.max.z;
                var delta = atual - r.posicao;
                r.idade += dt;
                if (molhado && (!r.molhado || delta.sqrMagnitude > 4f))
                {
                    r.origem = atual;
                    r.idade = 0;
                    r.velocidade = Vector2.zero;
                }
                else if (dt > .0001f)
                {
                    var alvo = molhado ? Vector2.ClampMagnitude(delta / dt, 10f) : Vector2.zero;
                    r.velocidade = Vector2.Lerp(r.velocidade, alvo, 1f - Mathf.Exp(-14f * dt));
                }
                r.molhado = molhado;
                r.posicao = atual;
                if (r.idade >= Duracao && r.velocidade.sqrMagnitude < .035f) continue;
                passos[total] = new Vector4(atual.x, atual.y, r.velocidade.x, r.velocidade.y);
                entradas[total] = new Vector4(r.origem.x, r.origem.y, Mathf.Clamp01(r.idade / Duracao), 0);
                total++;
            }

            Shader.SetGlobalFloat(Quantidade, total);
            if (total == 0) return;
            Shader.SetGlobalVectorArray(Movimento, passos);
            Shader.SetGlobalVectorArray(Entrada, entradas);
        }
    }
}
