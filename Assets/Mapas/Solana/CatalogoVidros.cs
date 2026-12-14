using System;
using UnityEngine;

namespace ExoBeasts.Solana
{
    // As películas contêm apenas as faces de vidro, no referencial original.
    // Não substituem o MeshFilter, nem participam de colliders ou sombras.
    public sealed class CatalogoVidros : ScriptableObject
    {
        [Serializable] public struct Plano
        {
            public Bounds limites;
            public Vector3 normal,ponto;
        }

        [Serializable] public struct Peca
        {
            public Mesh origem, pelicula, fundo;
            public Plano[] planos;
            public Bounds[] paredes;
            public bool veiculo,duplaFace;
        }

        public Peca[] pecas;
    }
}
