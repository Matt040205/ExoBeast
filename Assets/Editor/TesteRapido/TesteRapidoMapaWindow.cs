using System.Collections.Generic;
using System.Linq;
using ExoBeasts.Managers;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;

namespace ExoBeasts.Editor
{
    /// <summary>
    /// Janela do teste rapido: escolhe comandante e torres e entra jogando direto no mapa.
    /// O Play comeca pela MenuScene (via playModeStartScene, sem abrir nem alterar cenas no Editor)
    /// e o TesteRapidoMapaRuntime sobe o host no mapa com a equipe escolhida.
    /// </summary>
    public class TesteRapidoMapaWindow : EditorWindow
    {
        private const string MenuScenePath = "Assets/Cenas/MenuScene.unity";

        private List<CharacterBase> _personagens = new List<CharacterBase>();
        private List<CharacterBase> _comandantes = new List<CharacterBase>();
        private int _indiceComandante;
        private readonly HashSet<CharacterBase> _torres = new HashSet<CharacterBase>();
        private string _cenaMapa = TesteRapidoMapaRuntime.DefaultMapScene;
        private Vector2 _scroll;

        [MenuItem("Tools/ExoBeasts/Teste Rapido do Mapa...", priority = 100)]
        private static void Abrir()
        {
            GetWindow<TesteRapidoMapaWindow>("Teste Rapido").Show();
        }

        [MenuItem("Tools/ExoBeasts/Teste Rapido - Repetir Ultimo", priority = 101)]
        private static void RepetirUltimo()
        {
            if (string.IsNullOrEmpty(EditorPrefs.GetString(TesteRapidoMapaRuntime.CommanderKey, string.Empty)))
            {
                Abrir();
                return;
            }

            Iniciar();
        }

        [MenuItem("Tools/ExoBeasts/Teste Rapido - Repetir Ultimo", true)]
        private static bool RepetirUltimoValidar()
        {
            return !EditorApplication.isPlayingOrWillChangePlaymode;
        }

        private void OnEnable()
        {
            Recarregar();
        }

        private void Recarregar()
        {
            _personagens = TesteRapidoMapaRuntime.LoadCharacterLibrary();
            _comandantes = _personagens.Where(c => c.commanderPrefab != null).ToList();

            string comandanteGuid = EditorPrefs.GetString(TesteRapidoMapaRuntime.CommanderKey, string.Empty);
            _indiceComandante = Mathf.Max(0, _comandantes.FindIndex(c => Guid(c) == comandanteGuid));

            _torres.Clear();
            string torresGuids = EditorPrefs.GetString(TesteRapidoMapaRuntime.TowersKey, string.Empty);
            foreach (string guid in torresGuids.Split(';'))
            {
                CharacterBase torre = _personagens.Find(c => Guid(c) == guid);
                if (torre != null && torre.towerPrefab != null && _torres.Count < TesteRapidoMapaRuntime.MaxTowers)
                    _torres.Add(torre);
            }

            _cenaMapa = EditorPrefs.GetString(TesteRapidoMapaRuntime.MapSceneKey, TesteRapidoMapaRuntime.DefaultMapScene);
        }

        private void OnGUI()
        {
            EditorGUILayout.HelpBox(
                "Entra jogando direto no mapa com a equipe escolhida, pulando a selecao de personagens e a escolha de mapa.\n" +
                "O Play comeca pela MenuScene (onde fica o NetworkManager) e segue sozinho para o mapa. " +
                "Nenhuma cena e alterada e o save do jogador nao e gravado.",
                MessageType.Info);

            if (_comandantes.Count == 0)
            {
                EditorGUILayout.HelpBox("Nenhum CharacterBase com commanderPrefab foi encontrado.", MessageType.Warning);
                if (GUILayout.Button("Recarregar lista"))
                    Recarregar();
                return;
            }

            _scroll = EditorGUILayout.BeginScrollView(_scroll);

            EditorGUILayout.LabelField("Comandante", EditorStyles.boldLabel);
            _indiceComandante = EditorGUILayout.Popup(
                _indiceComandante,
                _comandantes.Select(c => c.name).ToArray());

            EditorGUILayout.Space();
            EditorGUILayout.LabelField(
                $"Torres ({_torres.Count}/{TesteRapidoMapaRuntime.MaxTowers})",
                EditorStyles.boldLabel);

            foreach (CharacterBase personagem in _personagens)
            {
                if (personagem.towerPrefab == null)
                    continue;

                bool marcada = _torres.Contains(personagem);
                using (new EditorGUI.DisabledScope(!marcada && _torres.Count >= TesteRapidoMapaRuntime.MaxTowers))
                {
                    bool novo = EditorGUILayout.ToggleLeft(
                        new GUIContent(personagem.name, AssetDatabase.GetAssetPath(personagem)),
                        marcada);
                    if (novo && !marcada) _torres.Add(personagem);
                    else if (!novo && marcada) _torres.Remove(personagem);
                }
            }

            EditorGUILayout.Space();
            _cenaMapa = EditorGUILayout.TextField("Cena do mapa", _cenaMapa);

            EditorGUILayout.EndScrollView();

            EditorGUILayout.Space();
            using (new EditorGUILayout.HorizontalScope())
            {
                if (GUILayout.Button("Recarregar lista"))
                    Recarregar();

                using (new EditorGUI.DisabledScope(EditorApplication.isPlayingOrWillChangePlaymode))
                {
                    if (GUILayout.Button("Jogar no mapa", GUILayout.Height(28)))
                    {
                        Salvar();
                        Iniciar();
                    }
                }
            }

            if (EditorApplication.isPlaying)
                EditorGUILayout.HelpBox("Saia do Play Mode para iniciar outro teste.", MessageType.None);
        }

        private void Salvar()
        {
            CharacterBase comandante = _comandantes[Mathf.Clamp(_indiceComandante, 0, _comandantes.Count - 1)];
            EditorPrefs.SetString(TesteRapidoMapaRuntime.CommanderKey, Guid(comandante));

            // Mantem a ordem da lista de personagens para os slots das torres ficarem estaveis.
            string torres = string.Join(";", _personagens.Where(_torres.Contains).Select(Guid));
            EditorPrefs.SetString(TesteRapidoMapaRuntime.TowersKey, torres);

            EditorPrefs.SetString(
                TesteRapidoMapaRuntime.MapSceneKey,
                string.IsNullOrWhiteSpace(_cenaMapa) ? TesteRapidoMapaRuntime.DefaultMapScene : _cenaMapa.Trim());
        }

        private static void Iniciar()
        {
            if (EditorApplication.isPlayingOrWillChangePlaymode)
                return;

            SceneAsset menu = AssetDatabase.LoadAssetAtPath<SceneAsset>(MenuScenePath);
            if (menu == null)
            {
                EditorUtility.DisplayDialog("Teste Rapido", $"Cena nao encontrada: {MenuScenePath}", "OK");
                return;
            }

            TesteRapidoMapaPlayModeRestore.Arm(menu);
            EditorApplication.EnterPlaymode();
        }

        private static string Guid(Object asset)
        {
            return AssetDatabase.AssetPathToGUID(AssetDatabase.GetAssetPath(asset));
        }
    }

    /// <summary>
    /// Troca o playModeStartScene so durante o teste rapido e devolve o valor anterior logo depois,
    /// para o Play normal continuar comecando pela cena aberta.
    /// </summary>
    [InitializeOnLoad]
    internal static class TesteRapidoMapaPlayModeRestore
    {
        private const string RestoreKey = "ExoBeasts.TesteRapido.CenaInicialAnterior";
        private const string NoPreviousScene = "<nenhuma>";

        static TesteRapidoMapaPlayModeRestore()
        {
            EditorApplication.playModeStateChanged -= OnPlayModeStateChanged;
            EditorApplication.playModeStateChanged += OnPlayModeStateChanged;
        }

        public static void Arm(SceneAsset startScene)
        {
            SceneAsset previous = EditorSceneManager.playModeStartScene;
            SessionState.SetString(
                RestoreKey,
                previous != null ? AssetDatabase.GetAssetPath(previous) : NoPreviousScene);

            EditorSceneManager.playModeStartScene = startScene;
            SessionState.SetString(TesteRapidoMapaRuntime.ArmedKey, System.DateTime.UtcNow.Ticks.ToString());
        }

        private static void OnPlayModeStateChanged(PlayModeStateChange state)
        {
            if (state != PlayModeStateChange.EnteredPlayMode && state != PlayModeStateChange.EnteredEditMode)
                return;

            // De volta ao Edit Mode, um pedido que sobrou nao serve mais. No Play, quem consome o pedido
            // e o TesteRapidoMapaRuntime (a ordem entre ele e EnteredPlayMode nao e garantida).
            if (state == PlayModeStateChange.EnteredEditMode)
                SessionState.EraseString(TesteRapidoMapaRuntime.ArmedKey);

            string previous = SessionState.GetString(RestoreKey, string.Empty);
            if (string.IsNullOrEmpty(previous))
                return;

            SessionState.EraseString(RestoreKey);
            EditorSceneManager.playModeStartScene = previous == NoPreviousScene
                ? null
                : AssetDatabase.LoadAssetAtPath<SceneAsset>(previous);
        }
    }
}
