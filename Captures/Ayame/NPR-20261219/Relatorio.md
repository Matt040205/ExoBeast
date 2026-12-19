# Ayame 06p • Relatório do piloto NPR

[Comparar Lit e Anime](Comparar.html) · [Giro 360° e pulso](Ayame-06p-NPR.mp4) · [Guia do estúdio](../../../Assets/CharacterNPR/README.md) · [Cena isolada](../../../Assets/Personagens/Ayame/Estudio06p/NPR/Cenas/Ayame_06p_NPR.unity)

**Estado visual parcialmente inspecionado.** Rodamos o estudo no Editor e em um Player Windows de desenvolvimento feito apenas para a cena. Há evidência de giro, iluminação em arco, oclusão, rotação da cabeça, transparência e brilho por instância. A direção de arte ainda precisa avaliar a espessura, a sombra facial e a intensidade das estrelas. A 06p permanece em pose de referência. O ensaio não cobre movimento de combate, deformação da roupa em clipes, mapa, multiplayer ou integração com a comandante.

## Resultados por sprint

| Etapa | Verificação e evidência |
| --- | --- |
| 01 · Isolamento | A prova inicial usou o [cabelo](20261218-234831/verificacao.txt). O FBX de 1,65 m conserva três renderizadores, oito materiais distintos, nove slots e seis mapas de cor. O [Player](Movimento/checks.txt) encontrou 120 ossos por renderizador, todos válidos, dois canais UV e tangentes. Os 34 arquivos de referência, inclusive .meta, coincidem com a cópia local inicial. |
| 02 · Contorno | A versão final do Editor gerou [114 capturas e seus contadores](20261219-000758/verificacao.txt). Foram 105 imagens com uma execução e nove controles com zero. A câmera externa não recebeu o passe. Conferimos a [oclusão](20261219-000758/Oclusao.png) em 21 posições no Player. A expansão vertical foi corrigida para projeções invertidas. Foram usadas as normais existentes. |
| 03 · Materiais | [Frente](20261219-000758/Frente.png), [luz quente](20261219-000758/Quente.png), [ponto azul](20261219-000758/Azul.png) e [sombra projetada](20261219-000758/Sombra.png). A pele preserva a cor da pintura, as meias recebem menos brilho que o couro e o dourado. Conferimos IDs 0, 85, 170 e 255 na textura base. Os mipmaps podem interpolar regiões em detalhes distantes. |
| 04 · Rosto | [Normais](20261219-000758/Normal.png), [luz de um lado](20261219-000758/Lateral.png), [outro lado](20261219-000758/LateralOposta.png) e [campo facial](20261219-000758/Campo.png). Há 25 posições de luz no Editor e sete poses da cabeça no Player, de [−30°](Player/Head0.png) a [+30°](Player/Head60.png). Usamos limiares gerados sobre as UVs e máscara de franja. Não há SDF de distância exata pintado à mão. A rotação de cabeça válida é a do Player, pois a captura síncrona de uma rodada anterior do Editor não atualizou a deformação a cada foto. Não validamos expressões faciais. |
| 05 · Cabelo | [Com reflexo](20261219-000758/Escuro.png), [sem reflexo](20261219-000758/SemReflexo.png) e [sem recorte](20261219-000758/EscuroSemRecorte.png). A resposta de tangente é limitada às mechas claras. A máscara de luminosidade reaproveita a faixa pintada. Direção artística e estabilidade em animação continuam em revisão. |
| 06 · Transparência | [Referência](20261219-000758/LitTraje.png), [estudo](20261219-000758/Traje.png) e [perfil](20261219-000758/PerfilEsquerdo.png). Fitas, saia e boca preservam filas 3000, 3001 e 3002, descarte de faces e alfa originais. A boca permaneceu legível. A ordem entre triângulos de uma mesma malha ainda pode variar com a pose. |
| 07 · Estrelas | [Repouso](20261219-000758/Repouso.png), [pico](20261219-000758/Pico.png), [laço](20261219-000758/Laco.png), [recuperação na sombra](Movimento/SombraRecuperacao.png). Os 201 pontos de saia, 160 de laço e 603 de fitas são centros gerados na textura antes da filtragem. O avesso 10 é excluído. [Duas instâncias](Player/Duas.png) tiveram sinais independentes. Conferimos [ausência de mapas opcionais](Movimento/SemMapas.png). |
| 08 · Estabilidade | [Registro do Player](Player/checks.txt) com seis ciclos de ativação, duas recargas, pulso, interrupção, recuperação e teste com [cinco modelos](Player/Cinco.png). Contagem estável de nove instâncias de material por personagem. O botão de contorno elimina o passe. O pico de brilho não aumenta a contagem de desenhos. |

A inspeção visual foi por amostragem. O teste [numérico](QA/comparacoes.txt) percorreu as 114 capturas finais do Editor, as 31 do Player e as 25 de movimento. Não encontrou quadros vazios nem o padrão magenta de falha de shader. A comparação absoluta de pixels também inclui a oscilação temporal das estrelas. Use a sequência final em `20261219-000758` como referência. As outras pastas datadas registram etapas intermediárias.

## Desempenho do ensaio isolado

Unity 6000.3.10f1, URP 17.3.0, qualidade PC, meuURP e PC_Renderer em Forward+, Render Graph, Gamma, escala 1. Ryzen 7 7700X e Radeon RX 9070 XT em D3D11. Player Development, VSync 0, limite −1, RenderTexture 1920 × 1080, MSAA 8×. Em cada configuração houve 60 quadros de aquecimento, 30 de intervalo antes de cada série e três séries de 300 amostras. As vistas de uma e cinco personagens têm zoom diferente. Compare modos **na mesma quantidade de personagens**.

| Instâncias | Modo | Desenhos | SetPass | Triângulos | Intervalo mediano / p95 em ms |
| --- | --- | ---: | ---: | ---: | ---: |
| 1 | Lit | 16 | 6 | 16.139 | 0,450 / 0,568 |
| 1 | Anime sem contorno | 16 | 6 | 16.139 | 0,444 / 0,535 |
| 1 | Anime | 21 | 7 | 23.863 | 0,459 / 0,568 |
| 1 | Pico | 21 | 7 | 23.863 | 0,463 / 0,589 |
| 5 | Lit | 72 | 6 | 80.687 | 0,534 / 0,671 |
| 5 | Anime sem contorno | 72 | 6 | 80.687 | 0,538 / 0,679 |
| 5 | Anime | 97 | 7 | 119.307 | 0,565 / 0,761 |
| 5 | Pico | 97 | 7 | 119.307 | 0,547 / 0,704 |

O custo observável do traço foi de cinco submissões e 7.724 triângulos por modelo, mais uma mudança SetPass no total. A íris está entre os opacos submetidos, mas seu traço é descartado por largura zero. Com DepthNormals, os dois modos sem traço submetem a mesma geometria. A [rodada anterior](QA/antes-de-DepthNormals.csv) registra o custo antes desse ajuste. O restante dos módulos é controlado por parâmetros e não retira passes.

Os intervalos são do loop do ensaio, medidos por Time.unscaledDeltaTime. A janela oculta não apresentou quadros automaticamente. Descartamos os ensaios sem desenho e renderizamos a câmera explicitamente em textura. FrameTimingManager e o marcador de GPU devolveram zero. **Tempo da thread de renderização e GPU indisponíveis.** O marcador de CPU ao redor de Camera.Render é auxiliar. Não extrapolar FPS do jogo. As medianas de uma Ayame Anime variaram entre 0,452 e 0,465 ms e as de cinco entre 0,538 e 0,600 ms. A alocação gerenciada por quadro ficou em 0 B no p95 nas 16 configurações. A memória total mediana do processo medida pelo contador do Unity ficou próxima de 988 MB. Não é uma medida da memória isolada do shader.

[Resumo por modo](Player/resumo.csv) · [14.400 amostras](Player/samples.csv) · [Captura 1080p](20261219-000758/FullHD.png) · [Captura 1440p](20261219-000758/QHD.png)

## Reproduzir

O comando de verificação no estúdio usa RenderTexture com MSAA 4× para os PNGs do Editor. Os contadores vêm do enfileiramento de câmera e do callback do passe no Render Graph. Não foi feita uma leitura manual no Frame Debugger nem no Render Graph Viewer. A validação de execução usou o Player isolado. O Play Mode no projeto completo e os hooks EOS e FMOD ficaram fora do teste. O vídeo tem 300 quadros a 30 Hz com recorte central de 1440 × 1080.

O código de ensaio fica exclusivamente em [QA](QA). Em um projeto de teste descartável com as dependências da 06p, coloque PlayerLabBuild.cs na pasta Editor e Probe.cs fora dela. Compile somente a cena do piloto pelo método PlayerLabBuild.Build. O Player executa o ensaio ao iniciar e encerra sozinho. O argumento `-film` gera o segundo conjunto. Nunca inclua o coletor de ensaio no jogo. Para recriar os resumos, resumo.py recebe a pasta Player e conferir.py recebe a pasta deste relatório. O segundo script usa NumPy e Pillow.

