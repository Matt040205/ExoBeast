# Mapas do ExoBeast

O mapa de jogo é [Solana, distrito da Ponte](Ponte.md). A cena [CenaMapaNOVO](../../Assets/Cenas/CenaMapaNOVO.unity) continua na lista de build e recebe a partida de defesa da Prefeitura. O nome interno foi mantido por compatibilidade com a seleção de equipe e o carregamento em rede.

| Conteúdo | Onde editar |
| --- | --- |
| Terreno, pistas, cenário herdado e prefabs | [Ponte](../../Assets/Mapas/Ponte) e raiz `Mapa` na cena |
| Quarteirões, materiais, iluminação e trilhas | [Solana](../../Assets/Mapas/Solana) e raiz `Solana` |
| Vidros de edifícios e veículos | [Reflexos, marcação de faces e desempenho](VidrosSolana.md) |
| Relva, arbustos e margens | [Plantio e manutenção](Ponte.md#distribuição-e-manutenção) em `Solana > Vegetação` e [gerador no Editor](../../Assets/Editor/Solana/PlantarSolana.cs) |
| Coqueiros de rua, parque e margem | [Manutenção dos coqueiros](Ponte.md#manutenção-dos-coqueiros), [plantio](../../Assets/Mapas/Solana/Coqueiros.solanapalmas) e [importador](../../Assets/Editor/Solana/SolanaPalmas.cs) |
| Copas, troncos e espécies do parque | [Manutenção das copas](Ponte.md#manutenção-das-copas), [plantio](../../Assets/Mapas/Solana/Bosque.solanacopas) e [exportador do Blender](../../Tools/Blender/ExportarBosque.py) |
| Arquitetura e vegetação em Blender | [Solana.blend](../../Tools/Blender/Solana.blend) |
| Referências de navegação | [Dados de navegação](../../Assets/Cenas/CenaMapaNOVO) e `HordaManager` na cena |
| Fluxos de partida | [Estado do multiplayer](../../Assets/CoreScripts/Docs/Estado_Atual_Multiplayer.md) |

A pasta `Assets/Mapas/Futuro` segue separada. `Assets/Cenas/Rastros.unity` continua desativada na lista de build.
