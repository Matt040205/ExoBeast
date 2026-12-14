using System;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ExoBeasts.Solana
{
    // Gravado somente na cópia da cena do Player, antes de combinar as malhas.
    [AddComponentMenu("")]
    public sealed class FontesFolhasSolana : MonoBehaviour
    {
        [Serializable]
        public struct Copa
        {
            public MeshRenderer origem;
            public Vector3 centro;
            public float raio, piso;
            public int especie; // 0 plátano, 1 carvalho, 2 jacarandá
            public bool urbana;
        }

        public Copa[] copas;
        public Vector4[] ruas; // Posições no piso em espaço de mundo e peso da faixa.
#if UNITY_EDITOR
        public static Func<Scene, Copa[]> LerNoEditor;
        public static Func<Scene, Vector4[]> LerRuas;
#endif
    }
}
