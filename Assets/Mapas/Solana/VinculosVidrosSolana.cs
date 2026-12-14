using UnityEngine;

namespace ExoBeasts.Solana
{
    // Preenchido durante o processamento da cena, antes do batching estático.
    // As referências não dependem de posição, nome ou ordem na hierarquia.
    [AddComponentMenu("")]
    public sealed class VinculosVidrosSolana : MonoBehaviour
    {
        public MeshRenderer[] receptores;
        public Mesh[] originais;
    }
}
