#if UNITY_EDITOR
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using ExoBeasts.Multiplayer.Core;
using Unity.Netcode;
using UnityEditor;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace ExoBeasts.Managers
{
    /// <summary>
    /// Teste rapido do mapa (somente Editor).
    /// Disparado por Tools > ExoBeasts > Teste Rapido do Mapa. O Play comeca pela MenuScene, que tem o
    /// NetworkManager real; este componente aplica a equipe escolhida na janela e sobe o host direto no mapa,
    /// pulando CenaSeleçao e EscolherCaminho. O caminho ate o spawn e o mesmo que o CaminhoManager usa.
    /// Nao altera nenhuma cena e nao grava o save do jogador.
    /// </summary>
    public class TesteRapidoMapaRuntime : MonoBehaviour
    {
        // SessionState: marca de tempo (ticks UTC) gravada pela janela ao apertar "Jogar".
        public const string ArmedKey = "ExoBeasts.TesteRapido.Armado";
        // EditorPrefs: escolhas da janela, lembradas entre sessoes do Editor.
        public const string CommanderKey = "ExoBeasts.TesteRapido.Comandante";
        public const string TowersKey = "ExoBeasts.TesteRapido.Torres";
        public const string MapSceneKey = "ExoBeasts.TesteRapido.Cena";

        public const string DefaultMapScene = "CenaMapaNOVO";
        public const string MenuSceneName = "MenuScene";
        public const int MaxTowers = 7;

        // Um pedido de teste vale por este tempo. Evita que um Play comum, horas depois, vire teste rapido
        // quando a entrada no Play Mode anterior falhou (por exemplo, erro de compilacao).
        private const double ArmedWindowSeconds = 300d;

        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
        private static void OnFirstSceneLoaded()
        {
            string armed = SessionState.GetString(ArmedKey, string.Empty);
            if (string.IsNullOrEmpty(armed))
                return;

            SessionState.EraseString(ArmedKey);

            if (!long.TryParse(armed, out long ticks))
                return;

            double age = (System.DateTime.UtcNow - new System.DateTime(ticks, System.DateTimeKind.Utc)).TotalSeconds;
            if (age < 0d || age > ArmedWindowSeconds)
            {
                Debug.LogWarning("[TesteRapidoMapa] Pedido de teste rapido expirado. Ignorado; Play normal.");
                return;
            }

            GameObject runner = new GameObject("[TesteRapidoMapa]");
            DontDestroyOnLoad(runner);
            runner.AddComponent<TesteRapidoMapaRuntime>();
        }

        private IEnumerator Start()
        {
            // Deixa Awake/Start da MenuScene rodarem (NetworkBootstrap, GameModeManager, MenuManager).
            yield return null;

            yield return Run();

            Destroy(gameObject);
        }

        private IEnumerator Run()
        {
            string activeScene = SceneManager.GetActiveScene().name;
            if (activeScene != MenuSceneName)
            {
                Debug.LogError($"[TesteRapidoMapa] Esperava comecar na {MenuSceneName}, mas a cena ativa e '{activeScene}'. Teste cancelado.");
                yield break;
            }

            NetworkManager networkManager = NetworkManager.Singleton;
            if (networkManager == null)
            {
                Debug.LogError($"[TesteRapidoMapa] NetworkManager nao encontrado na {MenuSceneName}. Teste cancelado.");
                yield break;
            }

            CharacterBase commander = LoadCharacter(EditorPrefs.GetString(CommanderKey, string.Empty));
            if (commander == null)
            {
                Debug.LogError("[TesteRapidoMapa] Nenhum comandante escolhido. Abra Tools > ExoBeasts > Teste Rapido do Mapa.");
                yield break;
            }

            List<CharacterBase> towers = LoadTowers(EditorPrefs.GetString(TowersKey, string.Empty));
            string mapScene = EditorPrefs.GetString(MapSceneKey, DefaultMapScene);
            if (string.IsNullOrEmpty(mapScene))
                mapScene = DefaultMapScene;

            // Mesmo reset que o menu faz ao entrar em singleplayer (limpa lobby, cache e NGO).
            GameModeManager.EnsureInstance();
            yield return MultiplayerRuntimeReset.ResetToOfflineLocal();
            GameModeManager.ReturnToSingleplayer();
            ModificacaoRunState.Clear();

            GameDataManager dataManager = GameDataManager.EnsureInstance(LoadCharacterLibrary());
            if (dataManager == null)
            {
                Debug.LogError("[TesteRapidoMapa] GameDataManager nao inicializou. Teste cancelado.");
                yield break;
            }

            dataManager.GarantirBibliotecaOriginal();
            ApplyTeam(dataManager, commander, towers);
            dataManager.nivelAtualCaminho = 0;

            int commanderIndex = dataManager.bibliotecaOriginalPersonagens.FindIndex(
                c => c != null && CleanName(c) == CleanName(commander));
            if (commanderIndex < 0)
            {
                Debug.LogError($"[TesteRapidoMapa] '{commander.name}' nao esta em bibliotecaOriginalPersonagens. Teste cancelado.");
                yield break;
            }

            // Igual ao CaminhoManager: registra o comandante ANTES do StartHost.
            CharacterChoiceCache.SetHostCharacterIndex(commanderIndex, "TesteRapidoMapa");

            if (!networkManager.StartHost())
            {
                Debug.LogError("[TesteRapidoMapa] StartHost() falhou. Teste cancelado.");
                yield break;
            }

            SceneEventProgressStatus status = networkManager.SceneManager.LoadScene(mapScene, LoadSceneMode.Single);
            if (status != SceneEventProgressStatus.Started)
            {
                Debug.LogError($"[TesteRapidoMapa] NGO recusou carregar '{mapScene}' (status: {status}). " +
                               "Se for InvalidSceneName, rode Tools > ExoBeasts > Repair Build Scene List.");
                networkManager.Shutdown();
                yield break;
            }

            string towerNames = towers.Count > 0 ? string.Join(", ", towers.Select(t => t.name)) : "nenhuma";
            Debug.Log($"[TesteRapidoMapa] Carregando '{mapScene}' com comandante '{commander.name}' e torres: {towerNames}.");
        }

        private static void ApplyTeam(GameDataManager dataManager, CharacterBase commander, List<CharacterBase> towers)
        {
            // Mesmo formato do SelecaoEquipeFlowManager no singleplayer: slot 0 = comandante, 1..7 = torres.
            CharacterBase[] team = new CharacterBase[MaxTowers + 1];
            team[0] = commander;
            for (int i = 0; i < towers.Count && i < MaxTowers; i++)
                team[i + 1] = towers[i];

            dataManager.equipeSelecionada = team;
        }

        private static List<CharacterBase> LoadTowers(string joinedGuids)
        {
            var towers = new List<CharacterBase>();
            if (string.IsNullOrEmpty(joinedGuids))
                return towers;

            foreach (string guid in joinedGuids.Split(';'))
            {
                CharacterBase tower = LoadCharacter(guid);
                if (tower != null && !towers.Contains(tower) && towers.Count < MaxTowers)
                    towers.Add(tower);
            }

            return towers;
        }

        private static CharacterBase LoadCharacter(string guid)
        {
            if (string.IsNullOrEmpty(guid))
                return null;

            string path = AssetDatabase.GUIDToAssetPath(guid);
            return string.IsNullOrEmpty(path) ? null : AssetDatabase.LoadAssetAtPath<CharacterBase>(path);
        }

        public static List<CharacterBase> LoadCharacterLibrary()
        {
            return AssetDatabase.FindAssets("t:CharacterBase")
                .Select(guid => AssetDatabase.LoadAssetAtPath<CharacterBase>(AssetDatabase.GUIDToAssetPath(guid)))
                .Where(c => c != null)
                .OrderBy(c => c.name)
                .ToList();
        }

        private static string CleanName(CharacterBase character)
        {
            return character.name.Replace("(Clone)", "").Trim();
        }
    }
}
#endif
