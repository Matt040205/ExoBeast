using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

// Atalhos para rever a composição no mapa carregado. Nenhuma câmera ou objeto da cena é editado.
internal static class MenuVistasSolana
{
    const string Mapa = "Assets/Cenas/CenaMapaNOVO.unity";
    const string Menu = "Tools/ExoBeast/Solana/Vistas/";
    static SceneView anterior;
    static Vector3 centro;
    static Quaternion giro;
    static float tamanho;
    static bool ortografica;

    [MenuItem(Menu + "01 Agua Azul")]
    static void Agua() => Ver(new(58.14f, 23.14f, -3.41f), new(76.09f, 25.61f, -4.29f));

    [MenuItem(Menu + "02 Side B")]
    static void Fita() => Ver(new(103.38f, 22.46f, -3.69f), new(91.15f, 23.66f, -4.33f));

    [MenuItem(Menu + "03 Riviera Video")]
    static void Video() => Ver(new(58.5f, 24.5f, 12.24f), new(78.61f, 24.85f, 12.24f));

    [MenuItem(Menu + "04 Star Arcade e parada")]
    static void Arcade() => Ver(new(94.32f, 21.57f, 49.65f), new(93.0f, 25.0f, 35.24f));

    [MenuItem(Menu + "05 Cinema Aurora")]
    static void Cinema() => Ver(new(99.4f, 24.6f, -61.81f), new(126.5f, 34.4f, -61.81f));

    [MenuItem(Menu + "06 Alameda")]
    static void Alameda() => Ver(new(80.1f, 21.65f, 41.32f), new(79.27f, 24.9f, 56f));

    [MenuItem(Menu + "07 Mariposa")]
    static void Mariposa() => Ver(new(102.3f, 21.57f, 42.3f), new(103.52f, 24.87f, 58.3f));

    [MenuItem(Menu + "08 Mudança no Sunset")]
    static void Mudanca() => Ver(new(121.5f, 22.2f, 48.7f), new(125f, 21.8f, 55.4f));

    [MenuItem(Menu + "09 Estacionamento do Mirage")]
    static void Mirage() => Ver(new(64.12f, 22.73f, -24.77f), new(62.45f, 21.1f, -18.72f));

    [MenuItem(Menu + "10 Posto Octane")]
    static void Posto() => Ver(new(99.62f, 23.12f, -52.31f), new(99.62f, 24.35f, -37.25f));

    [MenuItem(Menu + "11 Serviço da Aqua 06")]
    static void Aqua() => Ver(new(56.76f, 22.47f, -33.54f), new(49.34f, 22.24f, -33.975f));

    [MenuItem(Menu + "12 Coleta da Mariposa")]
    static void Fundos() => Ver(new(90.7f, 21.83f, 50.3f), new(92.35f, 21.23f, 55.82f));

    [MenuItem(Menu + "13 Varal das Villas")]
    static void Varal() => Ver(new(115.76f, 26.01f, -4.96f), new(125.99f, 28.04f, -2.23f));

    [MenuItem(Menu + "14 Quintal da Alameda")]
    static void Quintal() => Ver(new(78.2f, 21.93f, 73.21f), new(80.57f, 21.18f, 68.9f));

    [MenuItem(Menu + "15 Stardust Diner")]
    static void Diner() => Ver(new(115.4f, 23.11f, -40.23f), new(127.2f, 25.7f, -31.55f));

    [MenuItem(Menu + "16 Vista Palms")]
    static void Pizza() => Ver(new(111.23f, 22.51f, 10.42f), new(126.4f, 24.73f, 10.42f));

    [MenuItem(Menu + "17 Swim Club")]
    static void Clube() => Ver(new(25.7f, 23.75f, 42.77f), new(45.4f, 27.34f, 42.77f));

    static bool Disponivel(SceneView vista) =>
        vista && !vista.in2DMode && !EditorApplication.isPlayingOrWillChangePlaymode &&
        PrefabStageUtility.GetCurrentPrefabStage() == null && SceneManager.GetActiveScene().path == Mapa;

    static void Ver(Vector3 olho, Vector3 alvo)
    {
        var vista = SceneView.lastActiveSceneView;
        if (!Disponivel(vista))
        {
            Debug.Log("Abra a CenaMapaNOVO em edição, com a aba Scene em 3D.");
            return;
        }
        if (anterior != vista)
        {
            anterior = vista;
            centro = vista.pivot;
            giro = vista.rotation;
            tamanho = vista.size;
            ortografica = vista.orthographic;
        }
        var eixo = alvo - olho;
        var rotacao = Quaternion.LookRotation(eixo);
        // O ângulo de visão da janela é uma preferência de cada artista.
        vista.LookAt(alvo, rotacao, eixo.magnitude * .5f, false, true);
        float distancia = vista.cameraDistance;
        if (distancia > .001f)
            vista.LookAt(alvo, rotacao, vista.size * eixo.magnitude / distancia, false, true);
        vista.Repaint();
    }

    [MenuItem(Menu + "Retornar à vista inicial", false, 100)]
    static void Retornar()
    {
        if (!Disponivel(anterior)) return;
        anterior.LookAt(centro, giro, tamanho, ortografica, true);
        anterior.Repaint();
        anterior = null;
    }

    [MenuItem(Menu + "Retornar à vista inicial", true)]
    static bool PodeRetornar() => anterior == SceneView.lastActiveSceneView && Disponivel(anterior);
}
