# O céu volumétrico de Solana

Esta página registra a primeira versão volumétrica. A [revisão do pôr do sol](../sombra-nuvens/README.md) substitui os tamanhos, a paleta e a deformação e adiciona a projeção de sombras sobre a cidade.

[Ver 34 segundos no Unity](nuvens.mp4) · [Antes](pacific-antes.png) · [Depois](pacific-0.png) · [3440 × 1440](pacific-ultrawide.png) · [Sol parcialmente encoberto](poente-60.png) · [Solana](solana-0.png) · [Centro](centro-0.png)

![Pacific e o sol entre dois bancos de nuvens](pacific-0.png)

## Como ler a gravação

O vídeo reúne 1.023 quadros de `CenaMapaNOVO` renderizados no Unity a 1280 × 720 e montados a 30 fps. Usa câmeras de teste e tempos controlados. A taxa do arquivo não mede desempenho.

| Trecho | O que observar |
|---|---|
| 0 a 11 s | Pacific em tempo normal. A câmera fica parada. Observe o recorte claro, as folhas e a mudança interna das nuvens. |
| 11 a 18 s | O tempo avança 22,5 vezes mais rápido para mostrar uma mudança de direção e a passagem diante do sol. |
| 18 a 24,5 s | A fase fica congelada. A câmera cruza o banco a 135 m. A [travessia vista de cima](travessia.png) mostra a região de contato. |
| 24,5 a 28 s | Subida e descida por um trecho aberto. |
| 28 a 31,5 s | Mesmo movimento em outro lugar, dentro da formação. Cada trecho completo da transição dura 0,8 s. |
| 31,5 a 34,1 s | Inversão antes de chegar à altura de construção. |

## Controle artístico

Ajuste o [material Pacifico](../../../../../Assets/Mapas/Solana/Pacifico.mat) na cena. Os valores iniciais são iguais em todos os clientes. Ao editar o asset compartilhado, restaure os valores da partida antes de publicar.

| Controle | Padrão | Efeito |
|---|---|---|
| Detalhe 3D | 1 | Econômico, Equilibrado ou Alto. Todos percorrem o mesmo volume. |
| Ajuste da cobertura | 0 | Entre −1 e 1. Aumenta ou reduz a condensação ao redor dos mesmos núcleos. |
| Velocidade do vento | 1 | 0 congela a fase e 1 usa o ritmo natural. Também afeta as folhas. |
| Tempo inicial (s) | 0 | Com velocidade zero, compare 0, 60 e 140 na orla. Em outro ponto o alinhamento com o sol muda pela paralaxe. |

O [arquivo de formações](../../../../../Assets/Mapas/Solana/Resources/Atmosfera.solanaceu) começa com a semente 781. Cada linha de dados fornece centro XYZ e raios XYZ em metros da camada principal. X aponta para a direita de quem olha o pôr do sol, Y para cima e Z para o poente. Mantenha os raios positivos. O [importador](../../../../../Assets/Editor/Solana/SolanaNuvens.cs) gera lóbulos secundários, um campo de distâncias 256 × 64 × 256 e ruído vetorial 64³. O Unity reimporta o arquivo após edição. Os panoramas anteriores não alimentam o passe atual.

## Implementação e limites

- [CeuSolana.cs](../../../../../Assets/Mapas/Solana/CeuSolana.cs) amostra a posição da câmera e o relógio. [OclusaoSolana.cs](../../../../../Assets/Mapas/Solana/OclusaoSolana.cs) agenda os passes somente em `Assets/Cenas/CenaMapaNOVO.unity`, na vista de cena ou câmera principal de perspectiva com céu ativo. Os recursos são liberados ao descarregar o mapa.
- [NuvensSolana.shader](../../../../../Assets/Mapas/Solana/Resources/NuvensSolana.shader) integra a densidade até a profundidade dos opacos. As camadas começam em Y = 103 e 188. A de baixo usa escala 0,116 e outra origem. O cálculo percorre ar vazio em passos maiores, interrompe em alta opacidade e simplifica o detalhe distante. A iluminação interna usa amostras na direção da luz e uma paleta de violeta, coral e creme.
- O perfil Equilibrado usa metade da largura e da altura para o vapor a 1080p. O Alto usa resolução integral. O Econômico usa passos maiores e reduz a resolução acima de 2560 × 1440. A composição volta à resolução da tela e consulta profundidade. Não usa histórico de quadros. A adaptação depende da vista, resolução e distância, sem trocar a qualidade por uma estimativa de FPS.
- O movimento combina transporte, deformação e condensação. A integral do vento desloca as camadas. A derivada orienta a flexão em [Brisa.hlsl](../../../../../Assets/Mapas/Solana/Brisa.hlsl), `Copas` e `Vegetacao`. Os troncos conservam os pesos dos modelos. O vento é visual e não aplica forças à jogabilidade.
- A trajetória é limitada e os bancos principais preservam a abertura artística do poente. A visibilidade do disco varia conforme a posição do observador. As nuvens não mudam a luz da cidade, não geram sombras extras sobre as ruas e não alteram o bake.
- Em construção, apenas a opacidade visível diminui gradualmente perto do centro, segundo a altura e a inclinação. No alto, olhando para baixo, o passe deixa de ser enviado. A formação continua evoluindo no mesmo lugar. A câmera não cria névoa ao entrar no modo.

## Sincronização

No solo a fase acompanha o tempo escalado do Unity e congela com a pausa. Na sessão compartilhada, o Netcode fornece `ServerTime.Time`. Pequenas correções são suavizadas. A semente é fixa para este mapa. Os pares precisam usar a mesma versão dos dados de nuvem e os mesmos controles de fase, velocidade e cobertura. O detalhe é local. Não há tráfego de geometria ou novos RPCs.

Dois processos Windows usaram Unity Transport em loopback com cenas carregadas em momentos diferentes. O cliente aguardou 1,75 s antes de carregar. A comparação amostrou quatro tempos, com a câmera do host no alto em uma das amostras e a do cliente na rua. Durante parte do teste `timeScale` ficou em zero e o relógio de rede continuou avançando. A maior diferença de fase registrada foi 2,91 ms. A medição inclui a diferença entre os instantes de captura. Não houve autenticação EOS, entrada por lobby nem teste em máquinas remotas.

[Dados de vento e fase](rede.csv) · [Host em 12 s, Equilibrado](host-12.png) · [Cliente em 12 s, Econômico](client-12.png) · [Host em 21 s](host-21.png) · [Cliente em 21 s](client-21.png)

## Construção e partida

O ensaio em Play Mode usou uma cópia isolada, o NetworkManager do menu, o inicializador de partida local e uma equipe de teste. O tutorial ficou desativado. Como o teste em lote não tem cursor, a cópia substituiu a origem do raio do mouse por uma busca de plataforma na câmera, deu saldo de teste e chamou os métodos do BuildManager. A validação da superfície e o posicionamento passaram pelo código do jogo. Nenhuma dessas adaptações entrou no projeto principal.

A torre Sylvi encontrou uma plataforma válida em Y de câmera 90,67, 0,427 s depois da entrada em construção. A sessão confirmou uma torre e um edifício de rede. A câmera chegou a Y = 201, retornou ao nível da rua e também inverteu a subida em Y = 125,60. A primeira onda iniciou com 12 inimigos previstos e três ativos no registro. Os testes não cobrem um clique manual no HUD.

[Seleção](jogo-selecao.png) · [Subida](jogo-subida.png) · [Vista de construção](jogo-alto.png) · [Inversão](jogo-inverter.png) · [Retorno à rua](jogo-retorno.png) · [Primeira onda](jogo-onda.png)

## Custo de renderização

Player Windows, Unity 6000.3.10f1, Direct3D 12, Radeon RX 9070 XT, 1920 × 1080. O primeiro executável manteve os objetos visuais do mapa e os volumes, com gameplay desabilitado. O roteiro fez duas baterias de três rodadas por cenário e perfil, cada uma com 36 quadros de aquecimento e 144 medidos. Foi usada uma câmera em textura de renderização sem HUD nem apresentação ao monitor. Os números medem o intervalo total entre quadros. O contador isolado da GPU retornou zero. Não são uma garantia de FPS durante uma partida.

| Cenário | Mediana anterior (ms) | Mediana equilibrada (ms) | P95 equilibrado (ms) | P99 equilibrado (ms) | Pior equilibrado (ms) |
|---|---:|---:|---:|---:|---:|
| Pôr do sol | 1,58 | 1,59 | 2,44 | 3,53 | 4,66 |
| Nuvem densa | 0,68 | 0,71 | 0,85 | 1,10 | 1,22 |
| Caminhada | 3,07 | 3,08 | 4,88 | 7,36 | 18,78 |
| Giro | 1,88 | 2,25 | 3,59 | 4,22 | 5,26 |
| Subida | 2,40 | 2,55 | 5,29 | 6,72 | 19,78 |
| Descida | 2,64 | 2,73 | 5,89 | 7,63 | 10,19 |
| Inversão | 1,98 | 2,08 | 2,76 | 3,38 | 5,20 |
| Vista aérea | 4,77 | 4,70 | 7,85 | 9,19 | 14,64 |

Em cada versão 2 de 6.912 quadros superaram 16,67 ms. No Equilibrado houve um pico na subida da primeira bateria e outro na caminhada da segunda. Não se repetiram no mesmo trecho. No céu anterior houve um no giro e outro na subida. O Econômico e o Alto foram medidos apenas no poente e na nuvem densa. A mediana na vista densa foi de 0,70 ms no Econômico e 1,71 ms no Alto. A alocação observada no fim de cada série ficou entre 108 e 110 MiB pelo contador do Unity, que não mede a VRAM total.

[Resumo](resumo.csv) · [Dados por quadro](tempos.csv). Os perfis −1, 0, 1 e 2 correspondem ao céu anterior, Econômico, Equilibrado e Alto. A comparação usa o mesmo executável e alterna o material antigo com o novo. A rotina de vegetação está presente nos dois casos e usa o comportamento de reserva quando o céu antigo está ativo.

### Primeira onda no Player

O segundo executável manteve os sistemas de jogo ativos. Um host local alternou construção e rua, iniciou a primeira onda e comparou os dois céus em três rodadas intercaladas. A câmera renderizou em textura de 1920 × 1080 com 20 quadros de aquecimento e 144 medidos por condição em cada rodada. Havia três a quatro inimigos ativos, com variação durante os testes. Essa amostra não mede uma onda cheia.

| Céu | Mediana | P95 | P99 | Pior quadro | Acima de 16,67 ms |
|---|---:|---:|---:|---:|---:|
| Anterior | 4,71 ms | 6,10 ms | 6,97 ms | 15,29 ms | 0 de 432 |
| Equilibrado | 4,86 ms | 6,14 ms | 6,70 ms | 7,46 ms | 0 de 432 |

[Quadro do Player](combate.png) · [Amostras da onda](onda.csv)

### Escopo da verificação

- Os arquivos `CenaMapaNOVO.unity`, `Sombras.png` e `FimDeTarde.asset` conservaram os prefixos SHA-256 `D113D7CDE071`, `B0212ACB3BB3` e `187C809ECFD6`. O enquadramento sem céu da fachada dos arcos gerou PNGs idênticos com ambos os materiais. Foram verificados também giro, zênite, interior, resoluções ímpares e ultrawide. Logo após a importação, o Editor principal indicava cena limpa. Na conferência final havia edições em memória. A cena não foi salva nem recarregada durante a integração.
- O primeiro Player confirmou pausa solo, saída para uma cena vazia e reentrada no mapa. O vento global voltou a zero na saída de ambos os Players. O roteiro não testou a navegação manual pelo menu ou pela sala EOS. Os vídeos e medições vieram de cópias de teste. Nenhum inicializador de teste ou componente de rede foi acrescentado ao projeto principal.
- Ambos os builds de laboratório terminaram com `Succeeded`, cada um com duas ocorrências de conflito de merge no asset de fonte Fraunces. O próprio arquivo do projeto já continha os marcadores. A inicialização direta sem lobby produziu exceções em `LobbyManager.GetOrderedMembers`. Houve avisos de NavMesh e VFX durante a partida e uma exceção em `SpiderWebDebuffPlayer.OnDestroy` ao encerrar o Play Mode. Não houve erro de compilação dos scripts ou shaders do céu. Esses outros sistemas ficaram fora da alteração.

## Reversão

O [arquivo de referência](anterior.zip) contém os seis arquivos originais de `Assets/Mapas/Solana`. Compare as versões se houver mudanças posteriores. Para voltar ao céu anterior, restaure em conjunto `Pacifico.mat`, `Pacifico.shader`, `OclusaoSolana.cs`, `Brisa.hlsl`, `Copas.shader` e `Vegetacao.shader`, mantendo os respectivos arquivos `.meta`. Os panoramas antigos permanecem disponíveis. Após tirar as chamadas ao passe novo, os arquivos novos `CeuSolana.cs`, `Resources/NuvensSolana.shader`, `Resources/Atmosfera.solanaceu` e `Assets/Editor/Solana/SolanaNuvens.cs` deixam de ser necessários. A reversão não exige substituir a cena, refazer o bake ou alterar o renderer global.
