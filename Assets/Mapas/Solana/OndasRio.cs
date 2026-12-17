using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ExoBeasts.Solana
{
    // Efeito local. Usa a posição exibida de cada jogador, inclusive o remoto
    // cujo CharacterController pode estar desabilitado. Não altera física nem rede.
    [DefaultExecutionOrder(120), DisallowMultipleComponent]
    internal sealed class OndasRio : MonoBehaviour
    {
        const int Limite = 4;
        const float Duracao = 1.35f;
        static readonly int Quantidade = Shader.PropertyToID("_SolanaTotalOndas");
        static readonly int Movimento = Shader.PropertyToID("_SolanaPassosRio");
        static readonly int Entrada = Shader.PropertyToID("_SolanaEntradasRio");

        static readonly int Pernas = Shader.PropertyToID("_SolanaPernasRio");
        static readonly int Pulsos = Shader.PropertyToID("_SolanaPulsosRio");
        static readonly int Contato = Shader.PropertyToID("_SolanaContatoRio");
        static readonly int Nivel = Shader.PropertyToID("_SolanaNivelRio");

        sealed class Rastro
        {
            public GameObject jogador;
            public CharacterController controle;
            public Vector2 posicao, velocidade, origem;
            public float idade = Duracao;
            public bool molhado, iniciado, peEsqBaixo, peDirBaixo;
            public Transform esq, dir;
            public Vector2 passo;
            public float imersao, impacto, pulso = 1, passada, respingo, gotejo;
        }

        readonly List<GameObject> jogadores = new(Limite);
        readonly Rastro[] rastros = new Rastro[Limite];
        readonly Vector4[] passos = new Vector4[Limite];
        readonly Vector4[] entradas = new Vector4[Limite];
        readonly Vector4[] pernas = new Vector4[Limite];
        readonly Vector4[] pulsos = new Vector4[Limite];
        readonly Vector4[] contatos = new Vector4[Limite];
        ParticleSystem gotas;
        Material materialGotas;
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

        void OnDisable()
        {
            Shader.SetGlobalFloat(Quantidade, 0);
            if (gotas) gotas.Clear();
        }

        void OnDestroy()
        {
            if (materialGotas) Destroy(materialGotas);
            if (gotas) Destroy(gotas.gameObject);
        }

        // Um único emissor em espaço de mundo para os quatro jogadores.
        void CriarGotas()
        {
            var shader = Resources.Load<Shader>("RespingosRio");
            if (!shader) return;
            var obj = new GameObject("Respingos do rio");
            obj.transform.SetParent(transform, true);
            gotas = obj.AddComponent<ParticleSystem>();
            gotas.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            var main = gotas.main;
            main.simulationSpace = ParticleSystemSimulationSpace.World;
            main.scalingMode = ParticleSystemScalingMode.Shape;
            main.maxParticles = 144;
            main.gravityModifier = 1.1f;
            main.playOnAwake = false;
            main.cullingMode = ParticleSystemCullingMode.AlwaysSimulate;
            var emissao = gotas.emission;
            emissao.enabled = false;
            var forma = gotas.shape;
            forma.enabled = false;
            var tamanho = gotas.sizeOverLifetime;
            tamanho.enabled = true;
            tamanho.size = new ParticleSystem.MinMaxCurve(1, AnimationCurve.EaseInOut(0, 1, 1, .05f));
            materialGotas = new Material(shader) { name = "Gotas de Solana" };
            var render = gotas.GetComponent<ParticleSystemRenderer>();
            render.sharedMaterial = materialGotas;
            render.shadowCastingMode = UnityEngine.Rendering.ShadowCastingMode.Off;
            render.receiveShadows = false;
            gotas.Play();
        }

        void Respingar(Vector2 ponto, float y, float forca, int quantidade, bool saindo = false)
        {
            if (!gotas) CriarGotas();
            if (!gotas) return;
            for (int i = 0; i < quantidade; i++)
            {
                // Sequência local, sem consumir o gerador aleatório do jogo.
                float angulo = i * 2.4f + Time.time * 9;
                float f = Mathf.Repeat(i * .618f + Time.time * 7, 1);
                var dir = new Vector3(Mathf.Cos(angulo), 0, Mathf.Sin(angulo));
                var param = new ParticleSystem.EmitParams
                {
                    position = new Vector3(ponto.x, y, ponto.y) + dir * (.06f + f * .033f),
                    velocity = dir * (.35f + f * forca) + Vector3.up * (saindo ? .12f : .58f + (1.6f - f) * forca),
                    startSize = .019f + (.019f + f * .04f) * forca,
                    startLifetime = saindo ? .19f : .2f + forca * .22f,
                    startColor = new Color(.86f, .97f, 1, .78f)
                };
                gotas.Emit(param, 1);
            }
        }

        static Rastro Registrar(GameObject jogador, CharacterController controle)
        {
            var r = new Rastro { jogador = jogador, controle = controle };
            // Os pés da 02b usam um rig Generic, separado do Animator Humanoid.
            foreach (var osso in jogador.GetComponentsInChildren<Transform>())
            {
                if (osso.name == "Foot.L") r.esq = osso;
                if (osso.name == "Foot.R") r.dir = osso;
            }
            return r;
        }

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
                    rastros[livre] = Registrar(jogador, controle);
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
                bool saltoDePosicao = !r.iniciado || delta.sqrMagnitude > 4f || Mathf.Abs(imersao - r.imersao) > 1.5f;
                float velocidade = dt > .0001f && !saltoDePosicao ? Mathf.Min(10, delta.magnitude / dt) : 0;
                r.idade += dt;
                r.pulso = Mathf.Min(1, r.pulso + dt * 2.5f);
                if (saltoDePosicao)
                {
                    r.velocidade = Vector2.zero;
                    r.idade = Duracao;
                    r.gotejo = 0;
                    r.pulso = 1;
                }
                if (molhado && (!r.molhado || saltoDePosicao))
                {
                    float queda = saltoDePosicao ? 0 : (imersao - r.imersao) / Mathf.Max(.001f, dt);
                    r.origem = atual;
                    r.idade = r.passada = 0;
                    r.impacto = Mathf.Lerp(.53f, 1.65f, Mathf.InverseLerp(1, 13, queda));
                    r.gotejo = 0;
                    Respingar(atual, limites.max.y, r.impacto, Mathf.RoundToInt(11 * r.impacto));
                }
                if (r.molhado && !molhado && !saltoDePosicao)
                {
                    r.gotejo = .27f;
                    r.origem = atual;
                    r.idade = 0;
                    r.impacto = .38f;
                    Respingar(atual, limites.max.y, .42f, 5);
                }
                if (r.gotejo > 0 && !molhado)
                {
                    if ((int)(r.gotejo * 15) != (int)((r.gotejo - dt) * 15))
                        Respingar(atual, p.y + .12f, .24f, 2, true);
                    r.gotejo -= dt;
                }
                if (dt > .0001f && !saltoDePosicao)
                {
                    var alvo = molhado ? Vector2.ClampMagnitude(delta / dt, 10f) : Vector2.zero;
                    r.velocidade = Vector2.Lerp(r.velocidade, alvo, 1f - Mathf.Exp(-14f * dt));
                }
                r.iniciado = true;
                r.imersao = imersao;
                r.molhado = molhado;
                r.posicao = atual;
                if (!molhado && r.idade >= Duracao && r.velocidade.sqrMagnitude < .035f) continue;

                var lado = tr.right * .13f;
                Vector3 e = r.esq ? r.esq.position : p - lado;
                Vector3 d = r.dir ? r.dir.position : p + lado;
                bool baixoE = e.y < p.y + .065f, baixoD = d.y < p.y + .065f;
                bool batidaE = baixoE && !r.peEsqBaixo, batidaD = baixoD && !r.peDirBaixo;
                r.peEsqBaixo = baixoE;
                r.peDirBaixo = baixoD;
                r.passada += dt;
                bool passo = r.esq && r.dir ? batidaE || batidaD : r.passada > .37f;
                if (molhado && velocidade > .25f && passo && r.passada > .13f)
                {
                    Vector3 pe = batidaE ? e : d;
                    r.passo = new Vector2(pe.x, pe.z);
                    r.pulso = r.passada = 0;
                    r.respingo = Mathf.Lerp(.24f, .91f, Mathf.InverseLerp(1, 8, velocidade));
                    Respingar(r.passo, limites.max.y, r.respingo, velocidade > 6 ? 7 : 3);
                }
                pernas[total] = new Vector4(e.x, e.z, d.x, d.z);
                pulsos[total] = new Vector4(r.passo.x, r.passo.y, r.pulso, r.respingo);
                contatos[total] = new Vector4(molhado ? imersao : 0, r.impacto, 0, 0);
                passos[total] = new Vector4(atual.x, atual.y, r.velocidade.x, r.velocidade.y);
                entradas[total] = new Vector4(r.origem.x, r.origem.y, Mathf.Clamp01(r.idade / Duracao), 0);
                total++;
            }
            Shader.SetGlobalFloat(Quantidade, total);
            if (total == 0) return;
            Shader.SetGlobalFloat(Nivel, limites.max.y);
            Shader.SetGlobalVectorArray(Pernas, pernas);
            Shader.SetGlobalVectorArray(Pulsos, pulsos);
            Shader.SetGlobalVectorArray(Contato, contatos);
            Shader.SetGlobalVectorArray(Movimento, passos);
            Shader.SetGlobalVectorArray(Entrada, entradas);
        }
    }
}
