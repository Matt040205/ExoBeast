# Solana ao entardecer

[Voltar ao distrito da Ponte](../../Ponte.md) · [Comparar 11 vistas](index.html) · [Ver a Ayame usada na medição](Ayame-Samurai-Variant.png) · [Consultar os ensaios](medicoes.txt) · [Colisões com a Ayame 02b](../colisoes/README.md)

Revisão de 16/12/2026 em [CenaMapaNOVO](../../../../Assets/Cenas/CenaMapaNOVO.unity), Unity 6000.3.10f1, URP. Para comparar, abra `index.html` localmente com os JPGs na mesma pasta. Arraste a divisão ou use as setas com o controle em foco. Cada par de imagens mantém a [posição, rotação, campo de visão e máscara](cameras.csv) em 1440 × 810. Nuvens, água e animação da personagem podem variar entre partidas.

![Câmera da Ayame no Terminal de ônibus 06](depois-jogo.jpg)

## Escala e circulação

A biblioteca de comandantes liga [Ayame.asset](../../../../Assets/Personagens/Ayame/DataScripableObjects/Ayame.asset) ao [Samurai Variant](../../../../Assets/Personagens/Ayame/Prefabs/Samurai%20Variant.prefab). Em partida, o objeto foi `Samurai Variant(Clone)`. O controlador tem 2 m de altura local, raio de 0,50 m e escala vertical de 1,2. A cápsula ocupa **1,00 × 2,40 m** no mundo. Essas medidas descrevem a colisão. O cabelo, a roupa e a pose alteram a silhueta. O estudo Visual 02b fica fora desta medição.

| Referência em metros | Antes | Depois |
| --- | ---: | ---: |
| Pista entre guias em Civic Dr | 6,24 | 7,24 |
| Cada faixa | 3,12 | 3,62 |
| Eixo até a guia | 3,12 | 3,62 |
| Guia até a borda externa do passeio na seção regular de Civic Dr | 2,71 | 2,21 |
| Folga de cada lado do esportivo de 1,93 m centralizado na faixa | 0,59 | 0,84 |
| Vaga do Mirage entre eixos das linhas | 2,745 | 2,745 |

O sedã do Mirage mede cerca de 1,87 × 4,17 m, o esportivo 1,93 × 4,29 m e a picape 2,01 × 3,87 m. A largura do passeio acima inclui a guia e o acabamento. A passagem livre varia com o mobiliário. A ampliação de **16%** preserva o eixo da pista e os limites dos lotes. O perfil desloca o meio-fio 50 cm de cada lado, acompanha os raios das curvas e se reduz nas saídas cenográficas. O tabuleiro mantém os apoios e guarda-corpos. A pintura, as travessias, as grelhas, o embarque do ônibus e os cones acompanham as novas guias. A textura do piso usa coordenadas do mundo.

Os dois conjuntos presentes na cena ficam na Civic Dr, perto do Aurora, e na Sunset Av. Cada braço sustenta duas caixas, uma para cada sentido, centradas a 1,81 m do eixo. A borda inferior fica cerca de 5,28 m acima do asfalto. Foram removidas lentes e viseiras duplicadas do lado oposto e reposicionadas as barras de retenção para circulação pela direita. As bases e as placas de rua permaneceram no lugar. A sinalização é cenográfica.

## Ambiente e jogabilidade

- **Luz.** A descrição artística orientou a paleta. A direção baixa do sol foi preservada. A intensidade passou de 1,51 para 1,435 e a força das sombras suaves, de 0,85 para 0,81. O céu combina pêssego, rosa claro e lavanda. A névoa distante tende ao azul-violeta e perde força na câmera de construção. O rio e os reflexos acompanham o céu. A exposição passou de −0,11 para −0,08, a saturação de +6 para +2 e o bloom de 0,20 para 0,17. A cena não tinha Reflection Probes. Materiais de marca, emissivos comerciais, tipografia e letreiros foram preservados.
- **Árvores.** A área acessível contém 626 árvores de parque, 15 árvores urbanas e 50 coqueiros. O ajuste usa a seção da madeira a 1,05 m do pé e uma cápsula vertical por tronco. As copas ficam livres. Quinze volumes distantes foram desativados. Cinco coqueiros do norte e da região do Coffee foram vinculados a jardins, três troncos foram realinhados no Mirage, Sunset Court e Coffee e um coqueiro do Esgoto passou do piso para o gramado. As sombras de contato foram recalculadas.
- **Água.** O jogador pode atravessar o rio e caminhar no sentido da corrente. `LimiteRioSolana` em `Mapa/Water` gera um apoio submerso para jogadores com 25 cm de imersão máxima da cápsula. A entrada acompanha a margem e a rampa. A regra anterior de retorno à margem foi retirada. Consulte [travessia e contato](../luz/rio/README.md) para detalhes e validação.

## O que foi verificado

| Ensaio | Resultado |
| --- | --- |
| Reimportação dos geradores | 31 de 31 malhas de vias referenciadas. Nenhum MeshCollider sólido ativo sem forma após a reimportação. |
| Asfalto e curvas | 20.153 raios em 11 retas e 2.254 em sete curvas, distribuídos em sete posições transversais até 3,54 m do eixo. Todos encontraram a superfície Path. |
| NavMesh | 12 trechos da Ponte e 16 do Esgoto completos. Em 4.104 amostras projetadas no piso, a cápsula de raio 0,48 m não encontrou bloqueios nem falta de apoio. |
| Inimigos em Play Mode | O Capanga atingiu 12/12 pontos da Ponte e a Aranha 16/16 do Esgoto, incluindo a descida, o trecho sob o viaduto e a rampa Aqua. Foram usados os prefabs e a rotina PatrolTick em uma simulação local isolada, acelerada 5×, sem combate ou seleção de alvos. |
| Construção | GridPlacement aceitou 72/72 amostras em oito plataformas com uma torre da biblioteca. Também foram conferidos os raios verticais de y = 201 m no centro. Não houve compra em partida. |
| Troncos | Dois raios ortogonais por tronco no Editor. Em Play Mode, uma sonda CharacterController com dimensões e camada da Ayame foi bloqueada pelos 691/691 troncos. Nenhum colisor ativo nas árvores externas examinadas. |
| Margens | Em host local de teste, a Ayame 02b entrou pela rampa Aqua e saiu na outra margem. Percorreu 44 m em cada sentido sob o viaduto, em contato contínuo com o apoio. A imersão da cápsula chegou a 25 cm. O NavMesh retornou caminhos completos na Ponte (12/12) e no Esgoto (16/16). |
| Renderização | Nenhum erro de compilação nos shaders de Solana nem material ausente nos MeshRenderers examinados. Capturas da câmera de partida, da câmera de construção no Editor e de nove câmeras temporárias. |
| Integridade | A cena salva e a cópia de estudo validada têm o mesmo SHA-256. O NavMesh, Vias.asset, Solana.fbx, Solana.blend e a fonte de vidros coincidiram com os arquivos iniciais. |

A primeira contagem em partida, por nome de malha, reconheceu apenas o parque. O agrupamento estático da Unity usa nomes de malhas combinadas no setor comercial. A segunda verificação usou os objetos e colisores para identificar os 641 troncos de árvores e 50 coqueiros, com aproximação em passos de 7,5 cm por um lado desobstruído. O teste isolou o tronco acima da borda dos canteiros.

### Tempo por quadro

Play Mode no Editor, host local, mesma câmera, 1920 × 1080, sem agentes ativos. Cada amostra usa 120 quadros após 30 de aquecimento. Os lotes e triângulos são leituras do Editor ao final de cada janela.

| Partida | Mediana | Percentil 95 | Lotes | Triângulos |
| --- | ---: | ---: | ---: | ---: |
| Antes | 12,36 ms | 13,37 ms | 5.117 | 7.212.305 |
| Depois | 18,84 ms | 21,00 ms | 5.130 | 7.177.049 |

**O tempo aumentou nas duas amostras comparadas.** A carga externa e o foco do Editor não foram isolados entre as partidas. Na cena revisada, em uma segunda experiência offline com câmera fixa, foram alternadas seis janelas de 120 quadros após 45 de aquecimento cada. A mediana das três medianas ficou em 16,26 ms com colisões dos troncos e 16,74 ms sem elas. Esse ensaio não identifica a causa da diferença entre as partidas. Falta medir CPU e GPU em builds equivalentes com a mesma horda.

### Testes do projeto e limites

A suíte Edit Mode `ExoBeasts.EditorTests` executou 199 testes. Foram 194 aprovações e cinco falhas em arquivos fora desta revisão. Um teste espera oito cenas e encontrou nove. Dois apontam marcadores de conflito na fonte Fraunces e dois reportam referências ao objeto ausente `77245396` em `CenaSeleçao.unity`. Esses arquivos permaneceram intactos.

Ainda faltam uma partida com cliente remoto, uma horda completa em combate e a medição em build. O primeiro host ficou associado à porta local 7777 após a saída do Play Mode. O segundo usou 17797 apenas durante o teste. Nenhuma mudança de transporte foi gravada no projeto.

## Arquivos e manutenção

| Origem | O que controla |
| --- | --- |
| [CenaMapaNOVO.unity](../../../../Assets/Cenas/CenaMapaNOVO.unity) | Transformações individuais, hierarquia dos jardins, luz, ambiente, referências de superfícies, colisores e profundidade de caminhada no rio. |
| [TravessiaSolana.cs](../../../../Assets/Editor/Solana/TravessiaSolana.cs) e [Alameda.hlsl](../../../../Assets/Mapas/Solana/Alameda.hlsl) | Perfil gerado de RiverDrive.solanavia a partir de Vias.asset e Solana.fbx, encontro com a ponte, faixa, pintura e colisão. Leito urbano substitui os 61 colisores antigos desativados nessa área. |
| [ValeSolana.cs](../../../../Assets/Editor/Solana/ValeSolana.cs) e [ValeSolana.Urbanismo.cs](../../../../Assets/Editor/Solana/ValeSolana.Urbanismo.cs) | Importação de Arredores.solanavale e geometria dos semáforos. |
| [TroncosSolana.cs](../../../../Assets/Editor/Solana/TroncosSolana.cs) e [LimiteRioSolana.cs](../../../../Assets/Mapas/Solana/LimiteRioSolana.cs), com seus .meta | Comando de ajuste das cápsulas e apoio submerso dos jogadores. |
| [Assets/Mapas/Solana](../../../../Assets/Mapas/Solana) | Pacifico.mat, Pacifico.shader, FimDeTarde.asset, LuzSolana.hlsl, Bairro.shader, Copas.shader, Troncos.shader, Vegetacao.shader, Rio.shader, Resources/NuvensSolana.shader, Resources/RuaRefletida.shader e Sombras.png. |
| [Documentação do mapa](../../Ponte.md) e esta pasta | Revisão, comparador local, 22 capturas, foto da comandante, parâmetros das câmeras e medições. |

Reimportar `RiverDrive.solanavia` e `Arredores.solanavale` atualiza as malhas vinculadas. A cena é a fonte das posições de cada peça. Para restaurar vínculos de vias após substituir objetos, use **Tools → ExoBeast → Solana → Aplicar travessia** com o mapa aberto em modo de edição. Após mudar o plantio, use **Ajustar colisões dos troncos** e **Atualizar sombras do piso** no mesmo menu. Se as barreiras de `Mapa/VoltaCidade` mudarem, confira os limites usados em `TroncosSolana.Acessivel`. Revise o resultado antes de salvar.
