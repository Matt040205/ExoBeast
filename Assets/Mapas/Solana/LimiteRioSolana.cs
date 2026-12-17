using System.Collections.Generic;
using Unity.Cinemachine;
using UnityEngine;

namespace ExoBeasts.Solana
{
    // O canal continua profundo para a paisagem e para a rota do Esgoto.
    // Apenas o controlador dos jogadores encontra este apoio, montado uma vez por cena.
    [DisallowMultipleComponent, RequireComponent(typeof(Renderer))]
    public sealed class LimiteRioSolana : MonoBehaviour
    {
        [SerializeField] Terrain terreno;
        [SerializeField] MeshCollider rampa;
        [SerializeField, Range(.12f, .4f)] float profundidade = .25f;

        Bounds volume;
        Mesh leito;
        MeshCollider apoio;

        CharacterController local;
        CameraController cameraLocal;
        float buscarEm;
        Vector3 origemApoio;

        void Awake()
        {
            volume = GetComponent<Renderer>().bounds;
            if (!terreno || !terreno.terrainData) return;
            CriarApoio();
            if (apoio) origemApoio = apoio.transform.position;
        }

        void OnEnable()
        {
            if (apoio) apoio.enabled = true;
            CinemachineCore.CameraUpdatedEvent.AddListener(ProtegerCamera);
        }

        void OnDisable()
        {
            CinemachineCore.CameraUpdatedEvent.RemoveListener(ProtegerCamera);
            if (apoio) apoio.enabled = false;
            if (cameraLocal) cameraLocal.MinimumCameraHeight = float.NegativeInfinity;
        }

        void OnDestroy()
        {
            if (apoio) Destroy(apoio.gameObject);
            if (leito) Destroy(leito);
        }

        // O CharacterController para uma skinWidth acima da superfície.
        // Descontá-la apenas no apoio local, sem alterar a cápsula ou a malha visual.
        void Update()
        {
            if (!apoio) return;
            if (local && local.enabled && local.gameObject.activeInHierarchy)
            {
                if (cameraLocal)
                {
                    Vector3 alvo = local.transform.position;
                    bool noCanal = alvo.x >= volume.min.x && alvo.x <= volume.max.x &&
                                   alvo.z >= volume.min.z && alvo.z <= volume.max.z &&
                                   alvo.y < volume.max.y + cameraLocal.normalMaxDistance;
                    cameraLocal.MinimumCameraHeight = noCanal ? volume.max.y + .52f : float.NegativeInfinity;
                }
                return;
            }
            if (cameraLocal) cameraLocal.MinimumCameraHeight = float.NegativeInfinity;
            if (Time.unscaledTime < buscarEm) return;
            buscarEm = Time.unscaledTime + .35f;
            foreach (var p in FindObjectsByType<PlayerMovement>(FindObjectsSortMode.None))
            {
                if (!p.IsOwner || !p.TryGetComponent<CharacterController>(out var cc)) continue;
                local = cc;
                cameraLocal = p.GetComponentInChildren<CameraController>(true);
                apoio.transform.position = origemApoio - Vector3.up * cc.skinWidth;
                break;
            }
        }

        void CriarApoio()
        {
            int jogadores = LayerMask.GetMask("Player", "PlayerEmDash");
            if (jogadores == 0) return;
            var origem = terreno.transform.position;
            var fim = origem + terreno.terrainData.size;
            float x0 = Mathf.Max(origem.x, volume.min.x), z0 = Mathf.Max(origem.z, volume.min.z);
            float largura = Mathf.Min(fim.x, volume.max.x) - x0;
            float comprimento = Mathf.Min(fim.z, volume.max.z) - z0;
            if (largura <= 0 || comprimento <= 0) return;

            // Grade em metros. A área seca não gera triângulos. A última faixa
            // continua sob a margem para não produzir uma borda vertical no caminho.
            int nx = Mathf.CeilToInt(largura) + 1, nz = Mathf.CeilToInt(comprimento) + 1;
            var vertices = new Vector3[nx * nz];
            var indices = new List<int>();
            var caixa = rampa ? rampa.bounds : default;
            float nivel = volume.max.y;
            float inicio = profundidade * .6f;
            var ativo = new bool[vertices.Length];
            for (int j = 0; j < nz; ++j)
            for (int i = 0; i < nx; ++i)
            {
                int n = j * nx + i;
                var p = new Vector3(x0 + largura * i / (nx - 1), nivel, z0 + comprimento * j / (nz - 1));
                float piso = terreno.SampleHeight(p) + origem.y;
                if (rampa && p.x >= caixa.min.x && p.x <= caixa.max.x && p.z >= caixa.min.z && p.z <= caixa.max.z &&
                    rampa.Raycast(new Ray(p + Vector3.up * 2, Vector3.down), out var hit, 12))
                    piso = Mathf.Max(piso, hit.point.y);

                float fundo = nivel - piso;
                ativo[n] = fundo > inicio;
                // Concordância com o terreno raso. A derivada chega a zero no centro.
                float t = Mathf.Clamp01((fundo - inicio) / (2 * (profundidade - inicio)));
                p.y = nivel - Mathf.Lerp(inicio, profundidade, t * (2 - t));
                vertices[n] = p;
                if (i == 0 || j == 0) continue;
                int a = n - nx - 1, b = n - nx, c = n - 1;
                if (!ativo[a] && !ativo[b] && !ativo[c] && !ativo[n]) continue;
                indices.Add(a); indices.Add(c); indices.Add(b);
                indices.Add(b); indices.Add(c); indices.Add(n);
            }
            if (indices.Count == 0) return;
            leito = new Mesh { name = "Leito raso de Solana" };
            if (vertices.Length > 65535) leito.indexFormat = UnityEngine.Rendering.IndexFormat.UInt32;
            leito.vertices = vertices;
            leito.SetTriangles(indices, 0);

            // O BuildManager usa DefaultRaycastLayers. Não criar piso para torres,
            // nem incluir a malha na navegação que já foi preparada para o mapa.
            var obj = new GameObject("Apoio submerso") { layer = LayerMask.NameToLayer("Ignore Raycast") };
            obj.transform.SetParent(transform, true);
            apoio = obj.AddComponent<MeshCollider>();
            apoio.layerOverridePriority = 100;
            apoio.includeLayers = jogadores;
            apoio.excludeLayers = ~jogadores;
            apoio.sharedMesh = leito;
        }

        // Atuar depois da colisão e do blend de câmeras. Não mudar o pitch, o alvo
        // ou o zoom do jogador. A pequena folga também protege o plano de corte.
        void ProtegerCamera(CinemachineBrain brain)
        {
            var cam = brain.OutputCamera;
            if (!cam || !cam.CompareTag("MainCamera") || cam.orthographic) return;
            var p = cam.transform.position;
            float minimo = volume.max.y + Mathf.Max(.16f, cam.nearClipPlane * 1.6f);
            if (p.y >= minimo + .2f || p.x < volume.min.x || p.x > volume.max.x ||
                p.z < volume.min.z || p.z > volume.max.z || !terreno ||
                terreno.SampleHeight(p) + terreno.transform.position.y >= volume.max.y) return;
            float h = Mathf.Clamp01((p.y - minimo + .2f) / .4f);
            p.y = minimo + .2f * h * h;
            cam.transform.position = p;
        }
    }
}
