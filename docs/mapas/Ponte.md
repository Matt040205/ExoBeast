# Solana · distrito da Ponte

[Voltar aos mapas](README.md) · [Revisão de arquitetura](ArquiteturaSolana.md) · [Cena de jogo](../../Assets/Cenas/CenaMapaNOVO.unity) · [Modelo editável](../../Tools/Blender/Solana.blend)

**Revisão de 16/12/2026** · [Entardecer, ruas, plantio, semáforos e limite do rio](solana/polimento/README.md) · [Comparar 11 vistas](solana/polimento/index.html)

A pista de duas faixas passou de 6,24 m para 7,24 m entre guias. Para as medidas atuais, a colisão do leito urbano e a rotina de reimportação, consulte a revisão acima. As capturas e medidas anteriores neste documento registram as etapas de construção do bairro.

Solana é um bairro fictício de Los Angeles na virada dos anos 1990 para os 2000. A Prefeitura é o objetivo da defesa. O cristal turquesa na torre marca a chegada das duas rotas e fica visível acima das copas. A experiência alterna entre o comandante em terceira pessoa e o planejamento de torres e armadilhas com câmera aérea.

![Entrada do bairro, com cinema e posto](solana/bairro.jpg)

## Rotas dos monstros

Na vista de construção, **SPAWN 1** identifica a saída amarela a oeste e **SPAWN 2** identifica a saída turquesa ao sul. Os anúncios das ondas e as notificações usam os nomes de exibição em `HordaManager → Spawn Paths`. Os nomes internos Ponte e Esgoto identificam os mesmos grupos na hierarquia.

[Vista completa](solana/rota-azul-geral.jpg) · [Saída oeste](solana/rotas-spawn-oeste.jpg) · [Saída sul](solana/rota-azul-sul.jpg) · [Passagem sob a ponte](solana/rota-azul-canal.jpg) · [Rampa e chegada à base](solana/rota-azul-leste.jpg)

Ajuste o percurso amarelo em `HordaManager → Ponte → Pontos`. O ponto `0A - Acesso oeste` evita o atalho pelo terreno. Os pontos `5A - Avenida` e `5B - Cruzamento` mantêm a patrulha na pista antes da Prefeitura. O ponto `2B - Viaduto` mantém o aviso de metade do caminho no cruzamento da avenida. A rota tem 12 pontos e mede 399,78 m. As medições anteriores de 8 pontos e 406,32 m descrevem a versão antiga.

Ajuste a rota azul em `HordaManager → Esgoto → Pontos`. A lista do Spawn 2 tem 16 pontos e o caminho calculado mede 417,77 m. O aviso de metade do percurso continua na saída do ponto `4`. O ponto `4A - Sob o viaduto` fica no canal, cerca de 10 m abaixo da pista amarela. As setas indicam a entrada e a saída da passagem. Na vista aérea, o tracejado azul fica mais fino nas laterais da ponte e dá espaço à rota amarela no cruzamento. O ponto `5A - Rampa Aqua` orienta o retorno à rua. As medições de 9 pontos e 420,29 m abaixo são históricas.

Os guias de [Solana.blend](../../Tools/Blender/Solana.blend) são desenhos estáticos. As cores seguem em paralelo na reta de chegada. Ao mudar a patrulha, confira os guias no Blender, exporte com [ExportarSolana.py](../../Tools/Blender/ExportarSolana.py) e confira o resultado na camada `Trilhas`.

**Verificação no Unity em 13 de dezembro de 2026.** A projeção da sinalização amarela sobre o asfalto manteve pelo menos 20 cm de margem, incluindo o anel de saída e as setas. A placa aérea fica fora dessa medição. Os 12 trechos amarelos passaram em 73 posições de partida por trecho, incluindo deslocamentos de 0,6 e 1,2 m. A cápsula de raio 0,5 m passou livre em 3.348 amostras do eixo. Em uma simulação isolada com a mesma malha de navegação e os parâmetros de movimento do Capanga, 12 agentes chegaram ao fim e permaneceram na pista nas 42.348 posições registradas. A simulação não incluiu combate nem efeitos de provocação.

**Verificação da rota azul no Unity em 13 de dezembro de 2026.** Os 16 trechos retornaram `PathComplete` nas 1.168 consultas à malha de navegação, com 73 origens por trecho. A cápsula de raio 0,5 m passou livre em 3.514 amostras. Nos trechos pavimentados, o anel de saída, as setas e os traços azuis ficaram dentro do asfalto. A placa aérea e a indicação da travessia subterrânea ficam fora dessa medição.

Em uma simulação isolada com a mesma malha de navegação e os parâmetros do Capanga, os 12 agentes passaram pelo canal sob o viaduto e chegaram ao destino. Cada agente passou a até 37 cm do centro de cada uma das 26 setas em planta. As 29.473 posições registradas nos trechos de rua ficaram dentro do asfalto. O teste cobre a patrulha livre de combate e de provocação.

## Bosque noroeste

[Antes](solana/bosque-noroeste/antes.jpg) · [Depois](solana/bosque-noroeste/depois.jpg) · [Vista com o rio](solana/bosque-noroeste/panorama.jpg)

A depressão retangular entre a serra e o rio ficava fora da área jogável. O novo relevo ocupa a faixa de X −200 a −44,73 e Z 251,95 a 293,94. `Mapa/Terrain` e seu colisor usam o mesmo [mapa de alturas](../../Assets/Mapas/Solana/Leito.asset). A correção preservou o curso do rio e as barreiras da cena.

O [plantio dos arredores](../../Assets/Mapas/Solana/Arredores.solanavale) ajusta a altura de 30 plantas existentes e acrescenta 30 árvores e 133 arbustos nos setores cenográficos `Vale -2 2` e `Vale -1 2`. A [vegetação baixa](../../Assets/Mapas/Solana/MargensEBosque.solanaverde) foi recalculada na borda oeste de `Ribeira/Várzea norte 3`. No Editor, 7.040 amostras do colisor coincidiram com o piso dentro da tolerância de 4 cm.

## Colina oeste e West Tunnel

[Antes](solana/colina-oeste/antes.jpg) · [Depois](solana/colina-oeste/depois.jpg) · [Vista da estrada](solana/colina-oeste/estrada.jpg)

Em **Solana → Vegetação → Parque → Colina oeste**, cada uma das 76 árvores tem pivô na raiz e pode ser movida separadamente. Em **Solana → Vegetação → Colina oeste**, a cobertura baixa se divide em **Encosta sul**, **Encosta norte** e **Sobre o túnel**. Os três trechos somam 6.244 pontos de capim, arbustos, samambaias e flores.

Para refazer apenas os três trechos, use **Tools → ExoBeast → Solana → Replantar colina oeste**. O [plantio](../../Assets/Editor/Solana/PlantarSolana.Colina.cs) acompanha o terreno e a superfície de `08 Encosta` sobre a estrada. As árvores mantêm os ajustes manuais.

Na cena, `Solana/Distrito/08 Solana Hills` fica desativado. O [importador do vale](../../Assets/Editor/Solana/ValeSolana.cs) exclui de `11 Margem` os 12 pedestais e as 72 pedras alinhadas sob o letreiro. O FBX original preserva a composição anterior. Ao trocar o modelo, confira a seleção dessas peças no importador.

## Gramados dos arredores

Na [CenaMapaNOVO](../../Assets/Cenas/CenaMapaNOVO.unity), abra **Solana → Vegetação → Gramados**. Cada um dos 59 trechos tem malha e pivô próprios. Selecione um trecho para ajustar a cobertura de uma área. Os canteiros de **Mobiliário urbano** continuam independentes.

| Vista do Editor | Antes | Depois |
| --- | --- | --- |
| Cidade vista de cima | [Original](solana/gramados/antes-vista.jpg) | [Atual](solana/gramados/depois-vista.jpg) |
| Torres e encosta | [Original](solana/gramados/antes-serra.jpg) | [Atual](solana/gramados/depois-serra.jpg) |
| Lotes comerciais | [Original](solana/gramados/antes-lotes.jpg) | [Atual](solana/gramados/depois-lotes.jpg) |
| Entre as casas | [Original](solana/gramados/antes-perto.jpg) | [Atual](solana/gramados/depois-perto.jpg) |

O [shader do bairro](../../Assets/Mapas/Solana/Bairro.shader) usa a textura Campina no terreno e na base da serra. [Pisos](../../Assets/Mapas/Solana/Pisos.hlsl) combina três escalas de folhagem conforme o tamanho do pixel no mundo. [Alameda](../../Assets/Mapas/Solana/Alameda.hlsl) define a transição do gramado para o piso. A névoa entra gradualmente além dos bosques.

**Tools → ExoBeast → Solana → Replantar gramados dos arredores** recalcula os setores de Gramados e recria trechos ausentes. O [plantio](../../Assets/Editor/Solana/PlantarSolana.Gramados.cs) consulta a planta de ruas, lotes e acessos, além das malhas visíveis das vias e dos passeios. As raízes seguem a altura e a inclinação do Terrain ou a face superior de Horizonte e Serra. O [importador](../../Assets/Editor/Solana/SolanaVegetacao.cs) gera as malhas locais a partir de [MargensEBosque](../../Assets/Mapas/Solana/MargensEBosque.solanaverde).

Em 13/12/2026, o plantio acrescentou 28.432 touceiras de grama e capim, 2.815 arbustos, 2.521 samambaias e 2.922 grupos de flores. Uma segunda execução produziu o mesmo arquivo. Os 95 setores anteriores mantiveram os dados originais. As 36.690 raízes ficaram fora das vias e calçadas verificadas. O acréscimo foi de 59 renderizadores e 294.046 triângulos antes do descarte pela câmera, sem novos colisores. As comparações foram feitas no Editor. O desempenho em partida e no build ainda não foi medido.

## Como editar os demais objetos da cidade

Na [CenaMapaNOVO](../../Assets/Cenas/CenaMapaNOVO.unity), expanda a pasta do local e selecione o objeto numerado na Hierarchy. Os filhos de cada peça acompanham seu Transform. No Octane, por exemplo, mover **Bomba 02** leva a mangueira, a base da bomba e a colisão. As outras bombas, a ilha de concreto e a cobertura ficam onde estavam.

| Objeto | Caminho na Hierarchy |
| --- | --- |
| Bombas e edifício do posto | `Solana → Mobiliário urbano → 01 Comércio → Octane` |
| Linhas e batentes de vaga | `01 Comércio → Mirage` ou `Riviera → Estacionamento` |
| Guias, divisórias e hachura | `03 Prefeitura e parque → Estacionamento` |
| Arcos do bicicletário | `03 Prefeitura e parque → Praça da Prefeitura → Bicicletário` |
| Cestas, alambrados, refletores, bancos e piso | `03 Prefeitura e parque → Pacific Park` |
| Estruturas do cais | `03 Prefeitura e parque → Aqua 04` e `04 Clube e orla → Cais` |
| Pórticos | `06 Margem oeste → Pórticos`. O [Pórtico Solana](solana/placa-solana.jpg) exibe apenas **SOLANA**, centralizado nas duas faces. |
| Reservatórios e volumes físicos | `Solana → Distrito → 35 Reservatorio 01` a `04` |
| Torres e prédios externos | `Solana → Arredores → Centro financeiro` e `Lotes urbanos` |
| Árvores, arbustos e coqueiros | `Solana → Vegetação → Parque` e `Solana → Arredores → Lotes urbanos` |
| Pedras e resíduos | `Solana → Margens do rio`, por área e trecho |
| Plataformas de construção | `Mapa → LocalTorre` e suas sete variantes. Mova o pai para levar o colisor, o acabamento e a guia. Confira a navegação e as áreas de construção antes de alterar os pontos de jogo. |

| Conjunto completo | Uma peça desativada para o teste |
| --- | --- |
| ![Posto com três bombas](solana/objetos/separado-posto.jpg) | ![Somente a bomba central oculta](solana/objetos/isolado-posto.jpg) |
| ![Quadra com as duas cestas](solana/objetos/separado-quadra.jpg) | ![Cesta oeste oculta, alambrado preservado](solana/objetos/isolado-quadra.jpg) |
| ![Bicicletário com três arcos](solana/objetos/separado-bicicletario.jpg) | ![Arco central oculto](solana/objetos/isolado-bicicletario.jpg) |

A [lista de conjuntos](../../Assets/Mapas/Solana/Conjuntos.solanagrupos) indica os modelos de origem, a distância de união das partes e a quantidade de peças esperada. O [importador](../../Assets/Editor/Solana/ConjuntosSolana.cs) mantém juntos os componentes de um objeto e gera [malhas locais](../../Assets/Editor/Solana/PecasSolana.cs) com chaves baseadas na posição original. O [parque](../../Assets/Editor/Solana/SolanaCopas.cs) tem 782 árvores individuais. O [vale](../../Assets/Editor/Solana/ValeSolana.cs) separa as 40 edificações, os coqueiros e o plantio urbano. [PlantarSolana](../../Assets/Editor/Solana/PlantarSolana.cs) continua reconhecendo os obstáculos após a separação.

Os lotes originais substituídos no FBX ficam desativados em `Distrito`. Reativá-los sobrepõe modelos inteiros aos objetos individuais. A mata contínua distante, a cobertura rasteira natural, as vias e os traçados das rotas conservam a divisão por setor ou percurso. As fachadas e os componentes de cada modelo permanecem juntos. Depois de mover as peças, atualize as sombras do piso.

**Validação de 13 de dezembro de 2026.** As 2.945 peças visuais passaram por deslocamento, rotação, desativação e restauração no Editor. A exclusão de cópias em uma cena de prévia cobriu 2.933 conjuntos, incluindo os acabamentos e guias que pertencem ao mesmo objeto. Cada reservatório tem um colisor próprio, verificado com raycast após reimportar. As 96 áreas de plantio permaneceram na cena.

A contagem de `Mapa` e `Solana` manteve 3.223.281 triângulos, com os mesmos totais por material. Os MeshRenderers ativos passaram de 1.127 para 4.033 antes do descarte pela câmera. As medições de desempenho anteriores são históricas. O custo desta organização em Play Mode e no build ainda não foi medido.

## Canteiros independentes · 13 de dezembro de 2026

Em `Solana → Mobiliário urbano`, abra o local e selecione **Floreira**, **Canteiro** ou **Jardim** para mover, girar, duplicar ou excluir o conjunto. Por exemplo, em `01 Comércio → Star Arcade → Floreira 01`, a borda e o colisor ficam no objeto principal. Expanda-o para ajustar somente **Flores e folhagem**, **Forração** ou **Coqueiro 01**. A lixeira ao lado continua independente.

| Conjunto completo | Mesmo enquadramento com um conjunto desativado |
| --- | --- |
| ![Floreiras do Star Arcade](solana/plantio/final-arcade.jpg) | ![Floreira 01 oculta e floreira vizinha preservada](solana/plantio/oculto-arcade.jpg) |
| ![Quatro jardins na praça Blue Bay](solana/plantio/final-azul.jpg) | ![Jardim 01 oculto e os outros três intactos](solana/plantio/oculto-azul.jpg) |

- **20 floreiras e 22 canteiros de calçada** têm malhas locais para as flores e a forração. Foram recuperados 727 pontos dos dois setores apagados. Os tufos acompanham a posição e a orientação da peça, inclusive no [Aurora](solana/plantio/final-aurora.jpg) e no [Stardust](solana/plantio/novo-vista.jpg).
- **39 jardins** têm borda, solo, flores e forração próprios. O gramado acompanha o objeto. Os 40 tufos da encosta do cais continuam em `Solana → Vegetação → Cidade → Gramado 0 0`.
- **15 canteiros da avenida** agrupam as [flores e o coqueiro](solana/plantio/final-avenida.jpg) sob a respectiva borda. Nos 96 conjuntos, as 67 árvores e palmeiras vinculadas podem ser selecionadas separadamente.

Depois dos ajustes, use **Tools → ExoBeast → Solana → Atualizar sombras do piso** para reposicionar as sombras gravadas. Durante a edição, a sombra antiga pode ficar visível no piso, como na comparação acima. Não é necessário replantar para reposicionar um conjunto.

[SolanaPalmas](../../Assets/Editor/Solana/SolanaPalmas.cs) gera as peças e os [contornos de plantio](../../Assets/Editor/Solana/JardinsSolana.cs). [SolanaVegetacao](../../Assets/Editor/Solana/SolanaVegetacao.cs) usa esses contornos e a posição de origem para converter os pontos de [MargensEBosque](../../Assets/Mapas/Solana/MargensEBosque.solanaverde) em malhas locais. [PlantarSolana](../../Assets/Editor/Solana/PlantarSolana.cs) mantém a distribuição no espaço de origem quando o plantio é reconstruído. Os materiais são compartilhados. Editar um material afeta todas as peças que o utilizam.

**Verificação no Editor.** Após reimportar os dois arquivos, os 96 conjuntos conservaram 379 malhas distintas. Cada conjunto foi deslocado, girado, desativado e restaurado. Uma cena de prévia permitiu excluir as 96 cópias em sequência e conferir as peças restantes após cada exclusão.

## Postes e canteiros · 13 de dezembro de 2026

| Antes | Cena atual |
| --- | --- |
| ![Postes e cabos junto à ponte](solana/iluminacao/beira-antes.jpg) | ![Poste com braço curvo junto à ponte](solana/iluminacao/beira.jpg) |
| ![Luminária antiga do cais](solana/iluminacao/lampiao-antes.jpg) | ![Lanterna da praça Blue Bay](solana/iluminacao/lampiao.jpg) |
| ![Poste em frente à casa 719](solana/iluminacao/vila-antes.jpg) | ![Canteiro ampliado na casa 719](solana/iluminacao/vila.jpg) |

A [cena](../../Assets/Cenas/CenaMapaNOVO.unity) ficou sem a rede aérea. Saíram 52 postes de energia, 51 vãos de cabo com seus componentes, as fixações e 30 colisores. Os arquivos antigos de outras cenas continuam disponíveis. A iluminação de rua e os semáforos são independentes.

- **59 postes de rua** em `Solana → Mobiliário urbano → 08 Infraestrutura → Iluminação`. O pivô fica no pé, a escala é unitária e o eixo local +Z aponta para a pista. O topo fica a 8,85 m do pivô. A coluna e o braço têm caixas de colisão nas 28 posições que já tinham colisão. Os demais são cenográficos. Os postes junto ao [cinema](solana/iluminacao/aurora.jpg), ao túnel e à curva da serra foram reassentados. [Avenida](solana/iluminacao/largada.jpg) · [Margem oeste](solana/iluminacao/mar.jpg)
- **7 lanternas de passeio** de cerca de 4 m ficam nos grupos dos locais atendidos. São três na [Blue Bay](solana/iluminacao/jardim.jpg), duas na praça da Prefeitura, uma na Aqua 04 e uma no Aurora. A luz quente vem do material emissivo. A cena mantém as luzes dinâmicas anteriores.
- **4 canteiros** mantêm seus vínculos e ajustes de Transform. No Mirage, os comprimentos passaram a 3,73 m na [reciclagem](solana/iluminacao/canteiro.jpg) e a 5,99 m na [passagem](solana/iluminacao/loja.jpg). No [Tapes 99](solana/iluminacao/discos.jpg), a ilha mede 2 × 3,19 m. Na Mariposa, o canteiro acompanha a frente da casa por 4,37 m. A borda, a terra e as fileiras floridas seguem o novo contorno. As dimensões vêm de [SidewalkBeds](../../Assets/Editor/Solana/PlantarSolana.Quadras.cs). O pivô preserva a chave de importação anterior em [SolanaPalmas.Canteiros.cs](../../Assets/Editor/Solana/SolanaPalmas.Canteiros.cs).

[Iluminacao.solanaluz](../../Assets/Mapas/Solana/Iluminacao.solanaluz) define as cores em hexadecimal. [LuzSolana.cs](../../Assets/Editor/Solana/LuzSolana.cs) produz as duas malhas e uma textura RGBA de 512 × 256, com a emissão no alfa. [Iluminacao.mat](../../Assets/Mapas/Solana/Iluminacao.mat) usa a superfície Luminaria do [shader do bairro](../../Assets/Mapas/Solana/Bairro.shader). A edição da paleta é compartilhada. Cada peça pode ser movida separadamente na cena. Após mudanças de posição, atualize as sombras do piso. [Emblema da base](solana/iluminacao/base.jpg) · [Braço e difusor](solana/iluminacao/noar.jpg)

**Conferência no Editor.** As 66 peças passaram pelo teste de deslocamento e restauração individual. Os 64 trajetos de referência, com 9.044 amostras, ficaram livres de colisão com as luminárias. Os oito trechos da Ponte e os nove do Esgoto tiveram caminho completo no NavMesh e passaram pela mesma verificação de postes. As demais colisões da cidade permaneceram iguais. O teste é específico à iluminação. Em `Mapa` e `Solana`, as malhas ativas passaram de 3.279.162 para 3.212.906 triângulos. As sombras foram recalculadas e os vínculos foram conferidos após salvar, reimportar e reabrir. As capturas são do Editor. A validação em partida ficou incompleta após o encerramento inesperado do Unity durante um teste local.

## Entrada da base · Prefeitura de Solana

| Antes | Acesso atual |
| --- | --- |
| ![Faixa entre o estacionamento e as portas](solana/entrada/portico-antes.jpg) | ![Piso contínuo com mosaico e floreiras](solana/entrada/portico-piso.jpg) |

[Vista do estacionamento](solana/entrada/portico-acesso.jpg) · [Detalhe da floreira](solana/entrada/estrelicias.jpg)

**Imagens anteriores à retirada da faixa** · [Vista geral](solana/entrada/civica.jpg) · [Planta](solana/entrada/planta.jpg) · [Entrada em jogo](solana/entrada/avenida.jpg)

Abra `Solana → Mobiliário urbano → 03 Prefeitura e parque` na [cena](../../Assets/Cenas/CenaMapaNOVO.unity). Os quatro conjuntos podem ser ajustados separadamente.

| Conjunto | Distribuição e peças editáveis |
| --- | --- |
| [Entrada da Prefeitura](solana/entrada/portico.jpg) | A calçada cobre o fim do asfalto. O mosaico de sol e ondas acompanha o eixo das portas. Para mover uma floreira com as estrelícias e o colisor, selecione a raiz dela. O piso e o mosaico têm pivôs independentes. |
| [Terminal de ônibus 06](solana/entrada/terminal.jpg) | O banco da linha, as máquinas e o itinerário estão voltados para a via. O piso tátil acompanha o meio-fio e a pintura BUS delimita a parada. A [placa sul](solana/entrada/linha06.jpg) fica na altura da cobertura. Solana / City Hall identifica o destino pelo lado da praça. |
| [Praça da Prefeitura](solana/entrada/fonte.jpg) | A Fonte da Prefeitura ocupa o lugar do antigo sol de oito pontas, em X 99,53 e Z −63,72. Mova a raiz da fonte para levar junto a pedra, a água e os dois colisores. As duas praças compartilham o material e as malhas da fonte Blue Bay. Os bancos, a bicicleta e o bicicletário são independentes. |
| [Estacionamento](solana/veiculos/aurora.jpg) | O recuo em frente ao Cinema Aurora tem cinco vagas. Em Veículos ficam os dois esportivos e a picape da [revisão da frota](solana/veiculos/README.md). Uma vaga comum e a vaga acessível estão livres. A área hachurada continua livre e dá acesso à calçada. Os carros, os batentes e as placas têm pivôs próprios. |

As [peças da entrada](../../Assets/Mapas/Solana/EntradaPrefeitura.asset) usam os materiais do bairro. O [importador do abrigo](../../Assets/Editor/Solana/PecasSolana.cs) retira o antigo letreiro de metrô. O [importador das vias](../../Assets/Editor/Solana/TravessiaSolana.cs) rebaixa as guias e interrompe o tracejado na área de manobra. As floreiras do cinema levam o plantio ao serem movidas. Atualize as sombras do piso após o ajuste.

As [malhas do pórtico](../../Assets/Mapas/Solana/PorticoSolana.asset) usam os materiais Cores e ViasUrbanas. A faixa, a linha de parada e as placas táteis dessa travessia saíram da cena. A calçada e o mosaico aproveitam a colisão do piso existente. Em 17 segmentos de teste no Editor, as 1.037 amostras de passagem entre a área hachurada, a praça, os pontos de chegada e as três portas ficaram livres de obstáculos. O NavMesh retornou caminhos completos para os oito trechos da Ponte e os nove do Esgoto. As sombras do piso foram atualizadas. Essas verificações foram feitas fora do Play Mode.

**Histórico anterior à mudança do pórtico.** Após reabrir a cena, oito percursos de pedestres e cinco manobras simuladas com uma caixa do tamanho de um carro ficaram livres. Os caminhos do `HordeManager` permaneceram completos na Ponte (8/8) e no Esgoto (9/9). Na chegada à base, 648 amostras de passagem nesses caminhos não encontraram bloqueios. Os pontos de patrulha foram mantidos.

Na versão com faixa, em Play Mode local, Ayame percorreu [a plataforma](solana/entrada/embarque.jpg), deu a volta na [fonte](solana/entrada/praca-jogo.jpg) e chegou à Prefeitura pela faixa e pelo eixo central. A [vista da pista](solana/entrada/terminal-jogo.jpg) mostra os assentos e a sinalização. As verificações não incluem direção de veículos, partida completa, multiplayer remoto ou build.

## Fonte Blue Bay · praça da orla

[Antes](solana/fonte/antes.jpg) · [Depois](solana/fonte/depois.jpg) · [Vista da praça](solana/fonte/praca.jpg) · [Em jogo](solana/fonte/jogo.jpg)

Na praça junto à ponte, a fonte ocupa o centro do antigo sol sobre as ondas, em X 54 e Z 70,91. A borda mede 3,58 m de diâmetro. O desenho foi removido de [Urbanismo.hlsl](../../Assets/Mapas/Solana/Urbanismo.hlsl).

Para mover a fonte com seus dois colisores, selecione `Solana → Mobiliário urbano → 04 Clube e orla → Praça Blue Bay → Fonte Blue Bay`. As [malhas](../../Assets/Mapas/Solana/FonteBlueBay.asset) se dividem entre bacia de pedra, coluna e taças, água das bacias, cascatas e jorro central. O [material](../../Assets/Mapas/Solana/FonteBlueBay.mat) controla as cores e a velocidade da água. O [shader](../../Assets/Mapas/Solana/FonteBlueBay.shader) anima o fluxo, os respingos e as ondas.

Em Play Mode local, a personagem completou uma volta de 14,63 m por 24 pontos e parou na borda ao tentar atravessá-la. Os antigos trajetos de teste que cruzavam o centro do desenho agora precisam contornar a bacia. A tabela de mobiliário abaixo já inclui os jardins individualizados.

## Como mover uma peça na Hierarchy

Abra a [CenaMapaNOVO](../../Assets/Cenas/CenaMapaNOVO.unity) e expanda `Solana → Mobiliário urbano`. No Soda 99, por exemplo, o primeiro conjunto fica em `01 Comércio → Soda 99 → Conjunto 01`.

- Selecione **Cadeira 01** e pressione **F** com o cursor sobre a Scene para enquadrá-la. Use **W** para mover ou **E** para girar. O colisor acompanha a cadeira.
- **Cadeira 02**, **Mesa**, **Guarda-sol**, **Copo 01** e **Copo 02** estão no mesmo nível. Para mover a mesa com os copos, selecione as três peças. Para mover tudo, selecione **Conjunto 01**. O pivô do conjunto fica na base da mesa.
- Salve as alterações na cena. Ao concluir a distribuição, atualize as sombras gravadas em **Tools → ExoBeast → Solana → Atualizar sombras do piso** fora do Play Mode. Confira também as passagens, a navegação e as marcas de contato no chão. O piso das vias segue a planta original. A vegetação dos canteiros acompanha cada peça.

| Posição salva na cena | Teste com uma cadeira deslocada 61,5 cm e girada 25° |
| --- | --- |
| ![Mesa do Soda 99 com as duas cadeiras](solana/hierarquia/cadeira.jpg) | ![Só a cadeira da direita se afastou da mesa](solana/hierarquia/cadeira-movida.jpg) |

### Onde encontrar cada peça

| Grupo em Mobiliário urbano | Peças | Exemplos |
| --- | ---: | --- |
| 01 Comércio | 156 | Soda 99, Tapes 99, Mirage, Octane e Star Arcade |
| 02 Avenida | 91 | Pizza Club, Stardust e Palms Records |
| 03 Prefeitura e parque | 159 | Pórtico, praça, quadra, cinema e parada 06 |
| 04 Clube e orla | 56 | Cais, Sunset Swim e praça Blue Bay |
| 05 Residências | 65 | Alameda, Mariposa e Sunset Court |
| 06 Margem oeste | 43 | Esgoto, River Drive e estrada da ponte |
| 07 Arredores | 177 | Cafés, serviços e palmeiras da avenida |
| 08 Infraestrutura | 101 | Drenagem, iluminação e semáforos |
| 09 Trânsito externo | 89 | Veículos por direção e trecho |

Na cena atual, o grupo reúne 937 objetos com malha e 442 colisores ativos. Algumas peças menores e elementos distantes são apenas visuais. As fachadas, o terreno e a vegetação de fundo conservam a divisão por edificação ou setor. Os volumes físicos estão vinculados aos objetos correspondentes.

[Peças de Solana](../../Assets/Editor/Solana/PecasSolana.cs) gera malhas individuais na importação e mantém os materiais compartilhados. Os comandos **Aplicar arredores** e **Aplicar coqueiros** preservam os ajustes de Transform. As chaves das malhas usam o tipo e as coordenadas de origem. Para reposicionar uma peça, edite o Transform na cena. Mudar essas coordenadas nos arquivos de origem exige rever os vínculos das malhas. Os grupos originais `10 Paseo`, `19 Downtown Details` e `43 Pacific Line 06` ficam desligados no FBX da cena para evitar duplicação.

### Verificação inicial da hierarquia · histórico anterior à retirada da rede

- No Editor, o teste moveu e restaurou cada uma das 618 peças, verificando as vizinhas e os colisores associados. A alteração isolada de **Cadeira 01** persistiu após reimportação, reaplicação dos dois comandos, salvamento e reabertura. A posição original foi restaurada e salva.
- As duas caixas coletivas do salão de jogos deram lugar a dez caixas, uma por máquina, com a mesma cobertura das duas filas. Em `Mapa` e `Solana`, os outros 560 colisores mantiveram tipo, camada, tag e configuração de gatilho. A variação máxima medida em posição e tamanho foi de 0,1 mm.
- Em Play Mode local, a personagem completou os trajetos junto ao [Soda 99](solana/hierarquia/soda.jpg) e às fileiras [oeste](solana/hierarquia/arcade-oeste.jpg) e [leste](solana/hierarquia/arcade-leste.jpg) do Star Arcade. As 618 peças tinham malha e os 51 cabos mantiveram as duas referências. O arquivo de progresso permaneceu igual.
- A comparação usou 31 vistas do Editor. Nas raízes `Mapa` e `Solana`, os pares ativos de MeshFilter e MeshRenderer passaram de 535 para 924, com os mesmos 3.080.536 triângulos. O impacto no tempo de quadro e o comportamento em build ou multiplayer remoto ficaram fora deste teste. As medições das seções seguintes registram revisões anteriores.

## Acessos, fachadas e circulação · 13 de dezembro de 2026

[Galeria com 33 comparações e 26 vistas adicionais](solana/revisao/index.html) · [Planta geral](solana/revisao/img/plano.jpg) · [Câmera de construção](solana/revisao/img/play-build.jpg) · [Percursos e coordenadas](solana/revisao/percursos.csv) · [Resultados do Unity](solana/revisao/validacao.txt)

Abra a galeria localmente e escolha **Comparar** para arrastar a divisão. As vistas de edição repetem posição, orientação, campo de visão e resolução. Os três pares de câmera mostram testes intermediários e o resultado na mesma posição da Ayame. O próprio Cinemachine ajusta a distância. No estacionamento sul, a comparação começa antes da remarcação, com as mesas já instaladas.

| Setor | Problema e decisão | Evidência |
| --- | --- | --- |
| Octane e Mini Mart | A floreira cortava a saída. O piso contorna as bombas, com entrada pelo lado da loja, ilha central, retorno e placa voltada para quem sai. | [Antes](solana/revisao/img/pista-antes.jpg) · [Depois](solana/revisao/img/pista-depois.jpg) · [Saída em jogo](solana/revisao/img/play-octane-sul.jpg) |
| Mirage e Riviera | O mastro avançava sobre a manobra e o hidrante atravessava um poste. Recuei a flâmula, separei os apoios e transferi um carro do Riviera para a fileira sul do Mirage. As doze vagas têm oito veículos, cinco no Mirage e três no Riviera. | [Mirage](solana/revisao/img/mirage-depois.jpg) · [Esquina](solana/revisao/img/esquina-depois.jpg) · [Video 99](solana/revisao/img/play-riviera.jpg) |
| Soda 99 e Tapes | O pátio estava vazio e o banco entrava no canteiro. Mesa e cardápio ladeiam a porta. As mesas do beco, o banco e a lixeira deixam uma passagem contínua. | [Antes](solana/revisao/img/cafe-antes.jpg) · [Em jogo](solana/revisao/img/play-soda.jpg) · [Beco](solana/revisao/img/cafe2-depois.jpg) · [Jardim](solana/revisao/img/jardim-depois.jpg) |
| Palms Records, Pizza Club, Stardust e Villas | A coleta junto às lojas e o plantio na curva da Ponte comprometiam a leitura da rua. Separei serviço, bicicleta e mesas. A pizza e os condimentos distinguem os restaurantes sem uma segunda cobertura sob os toldos. | [Lojas](solana/revisao/img/comida-depois.jpg) · [Pizza](solana/revisao/img/prato.jpg) · [Diner](solana/revisao/img/mesa.jpg) · [Avenida](solana/revisao/img/play-stardust.jpg) |
| Mariposa, Alameda e Sunset Court | A garagem da casa 719 tinha floreiras, poste e correio na frente. Abri a soleira e recuei o mobiliário. Alinhei também o acesso da picape e a sinalização da esquina. | [Antes](solana/revisao/img/passarela-antes.jpg) · [Depois](solana/revisao/img/passarela-depois.jpg) · [Esquina](solana/revisao/img/esquina-atual.jpg) · [Picape](solana/revisao/img/garagem-depois.jpg) |
| Star Arcade, River Drive e oeste | As floreiras e as lixeiras apertavam a espera. Liberei a ligação com as lojas, alinhei os bancos com os abrigos e tirei o cone da descida do Esgoto. | [Arcade](solana/revisao/img/arcade-depois.jpg) · [Oeste](solana/revisao/img/parada2-depois.jpg) · [Rampa](solana/revisao/img/esgoto-depois.jpg) |
| Prefeitura, linha 06 e cinema | O letreiro atravessava a câmera perto das máquinas. Ajustei os volumes superiores, a espera em torno do mosaico e o banco voltado à bilheteria. | [Teste anterior](solana/revisao/img/play-abrigo-pre.jpg) · [Mesmo ângulo corrigido](solana/revisao/img/play-abrigo-pos.jpg) · [Cinema](solana/revisao/img/cinema-depois.jpg) |
| Clube e orla | A placa disputava espaço com a travessia e os assentos com a curva. A bicicleta marca a entrada do clube. Os bancos ficam em recuos do jardim e um deles se volta para o mosaico. | [Clube](solana/revisao/img/clube-depois.jpg) · [Praça](solana/revisao/img/praca2-depois.jpg) · [Chegada em jogo](solana/revisao/img/play-orla.jpg) |
| Aqua e Pacific Park | A coleta disputava o acesso à fachada. Agrupei o serviço no trecho sem porta e coloquei bicicleta e lixeiras nos acessos à quadra. | [Aqua](solana/revisao/img/wash-depois.jpg) · [Parque](solana/revisao/img/esporte2-depois.jpg) |
| Extremos sul, norte e leste | O [estacionamento do Solana Park](solana/estacionamento/README.md) tem acesso em curva com guia rebaixada, quatro vagas paralelas, área de manobra e uma faixa entre os canteiros. No restante, mesas nos cafés e bancos voltados às vitrines alternam com passeios livres. | [Antes e depois](solana/estacionamento/alto.jpg) · [Pátio anterior](solana/revisao/img/sulplan2.jpg) · [Café Luna anterior](solana/revisao/img/beach-depois.jpg) · [Coffee](solana/revisao/img/norte-depois.jpg) · [Lojas](solana/revisao/img/lojas-depois.jpg) · [Serviços](solana/revisao/img/serv-depois.jpg) |

### O que foi testado

- A revisão começou no [trecho entre o Mirage e o Octane](solana/revisao/img/piloto.jpg), incluindo comércio, cruzamento e ligação com a praça. A inspeção seguiu pela orla, moradias, vias de ligação, serviços e quadras externas. A [vista aérea](solana/revisao/img/panoramica.jpg) e os pares de rua registram escalas diferentes da mesma cena.
- No Editor, 58 percursos a pé somaram 7.086 amostras. Seis trajetos de manobra somaram 873. Todos encontraram piso e nenhum retornou bloqueio no teste. A cápsula de referência tem 1 m de diâmetro e 2,40 m de altura, com a base 6 cm acima do piso. A caixa orientada pelo trecho mede 1,94 × 4,29 × 1,34 m, com a base a 20 cm. O passo máximo foi de 16 cm. O teste excluiu gatilhos, piso, objetos com as tags `Local` e `Path` e volumes até 23 cm sobre o chão. A inspeção visual complementou os testes para detalhes sem colisão. Somente as rotas de inimigos usaram o NavMesh.
- Entre o spawn e os pontos de patrulha do `HordeManager`, o NavMesh calculou caminhos completos na Ponte (8 de 8, 406,32 m) e no Esgoto (9 de 9, 420,29 m). Nas 5.201 amostras, uma cápsula de raio 50 cm, com centros a 58 cm e 1,85 m da malha, não encontrou volumes de `Solana` ou `Mapa/Cidade`, descontados os pisos da ponte e da rampa. Um raio de cima atingiu primeiro o centro de cada uma das oito plataformas de torre.
- Em Play Mode, um host local isolado carregou o mapa pelo menu. A ferramenta temporária colocou Ayame no início de cada percurso e enviou comandos ao `PlayerMovement` durante a caminhada. A última sessão registrou sete percursos completos, incluindo volta pelas bombas e saída, Riviera até a loja, três terraços, máquinas da linha 06 e quadra. Testes anteriores cobriram também o Mini Mart, a travessia sul e o caminho do clube à praça da orla. As capturas usam a câmera principal e não incluem o HUD sobreposto. Houve alternância entre `CM_Normal` e `Build Camera`. O arquivo de progresso permaneceu igual.
- Duas execuções finais de importação, geração, salvamento e reabertura deram os mesmos hashes para cena, vegetação, quadras e sombras e a mesma lista de colisores. O mapa reaberto tinha 535 pares ativos de MeshFilter e MeshRenderer, 3.080.536 triângulos nesse recorte e nenhum MeshFilter ativo sem malha nas raízes `Mapa` e `Solana`. Esses totais descrevem o conteúdo carregado. Não medem custo por quadro.
- **Limites.** Para além das barreiras leste, norte e sul, a verificação foi visual. As manobras usam o volume de um carro, sem simulação de direção. Os testes locais não cobrem todos os ângulos de câmera, as outras personagens, uma partida inteira, construção efetiva nas oito plataformas, multiplayer remoto, build ou desempenho. Mesas e sinais de uso são cenográficos.

### Onde manter os ajustes

Os objetos urbanos herdados estão em `Solana/Mobiliário urbano` na [cena](../../Assets/Cenas/CenaMapaNOVO.unity). Os ajustes são locais. Os prédios, prefabs compartilhados, arquivo FBX, dados de navegação, pontos de defesa e scripts de partida foram preservados.

- [ValeSolana.cs](../../Assets/Editor/Solana/ValeSolana.cs) e [ValeSolana.Urbanismo.cs](../../Assets/Editor/Solana/ValeSolana.Urbanismo.cs) recompõem a sinalização e a flâmula a partir do modelo de origem. As listas por local fornecem a geometria de origem. [ValeSolana.Terracos.cs](../../Assets/Editor/Solana/ValeSolana.Terracos.cs) constrói as peças estáticas na paleta e nos materiais compartilhados do distrito.
- [PlantarSolana.Quadras.cs](../../Assets/Editor/Solana/PlantarSolana.Quadras.cs) mantém 22 floreiras pequenas e limpa os antigos lotes que viraram passagem. [SolanaPalmas.cs](../../Assets/Editor/Solana/SolanaPalmas.cs), [Coqueiros.solanapalmas](../../Assets/Mapas/Solana/Coqueiros.solanapalmas) e [Urbanismo.hlsl](../../Assets/Mapas/Solana/Urbanismo.hlsl) controlam plantio, acessos, marcações e transições. Para deslocar um coqueiro junto da floreira, selecione ambos na cena. Os volumes associados acompanham as peças.
- Para regenerar, reimporte [Arredores.solanavale](../../Assets/Mapas/Solana/Arredores.solanavale). Em **Tools → ExoBeast → Solana**, execute **Aplicar arredores** e **Urbanizar jardins**, nessa ordem. Reimporte **Coqueiros.solanapalmas**, execute **Atualizar sombras do piso** e salve a cena. As saídas incluem [Quadras.png](../../Assets/Mapas/Solana/Quadras.png), [MargensEBosque.solanaverde](../../Assets/Mapas/Solana/MargensEBosque.solanaverde) e [Sombras.png](../../Assets/Mapas/Solana/Sombras.png).

**Histórico.** Imagens, contagens e medições das seções seguintes registram etapas anteriores, incluindo a distribuição de quatro carros por pátio e as 23 floreiras. Os resultados acima correspondem à revisão atual.

## Ruas, jardins e praças · 13 de dezembro de 2026

As vistas abaixo registram as praças antes das fontes. O jogador chegava à Prefeitura pela lateral da parada 06 e passava pelo sol de oito pontas em frente ao cinema. Na orla, o sol sobre as ondas identificava o caminho entre o Sunset Swim e o Blue Bay. A praça ocupa o recuo entre as fachadas e a curva do passeio leva à margem. Os bancos e o centro do desenho ficam antes da barreira existente. A faixa mais distante do jardim continua cenográfica.

| Praça da Prefeitura | Praça da orla |
| --- | --- |
| ![Sol de oito pontas e bancos junto à parada 06](solana/urbanismo-civica.jpg) | ![Caminho entre o Blue Bay e o Sunset Swim](solana/urbanismo-orla.jpg) |

[Praça da orla vista de cima](solana/urbanismo-jardim.jpg) · [Cruzamento da Sunset](solana/urbanismo-sunset.jpg) · [Centro em 3440 × 1440](solana/urbanismo-centro.jpg)

### Bordas dos gramados maiores

Os 39 canteiros maiores da cidade têm a borda do Vista Palms e uma fileira interna de folhagem jade com primaveras rosa e coral. A fileira fica mais baixa e estreita nas faixas do Sunset Court e da Prefeitura. O centro mantém a grama e as árvores existentes. Na praça da orla, cada trecho de jardim acompanha as curvas do passeio e os recuos dos bancos.

[SolanaPalmas.Gramados.cs](../../Assets/Editor/Solana/SolanaPalmas.Gramados.cs) lê o perfil e as cores da borda original, prolonga a face interna até a grama e deixa o centro aberto. O contorno usa o canal vermelho de [Quadras.png](../../Assets/Mapas/Solana/Quadras.png). Só a cópia de trabalho recebe os recuos das palmeiras, das árvores e do mobiliário de [ValeSolana.Urbanismo.cs](../../Assets/Editor/Solana/ValeSolana.Urbanismo.cs). A faixa abaixo do cais pertence à encosta.

[SolanaPalmas.cs](../../Assets/Editor/Solana/SolanaPalmas.cs) gera o conjunto em `09 Palmeras` na importação de [Coqueiros.solanapalmas](../../Assets/Mapas/Solana/Coqueiros.solanapalmas). A revisão é visual e mantém o plantio central, as colisões e as rotas existentes. Após alterar o perfil ou as reservas de mobiliário no código, reimporte os coqueiros e use **Tools → ExoBeast → Solana → Atualizar sombras do piso**. As imagens e medições anteriores não incluem estas bordas.

### Floreiras pequenas das calçadas

As 23 ilhas pequenas de grama do comércio, do clube e das ruas residenciais receberam a borda arredondada do coqueiro da esquina do Vista Palms, com terra recuada, folhagem jade e primaveras em rosa e coral. Os canteiros estreitos têm duas fileiras. Os demais têm três. O centro recebe flores onde não há tronco. A parada do Star Arcade tem uma floreira curta ao lado do abrigo. As floreiras originais dos coqueiros conservam o plantio anterior.

[PlantarSolana.Quadras.cs](../../Assets/Editor/Solana/PlantarSolana.Quadras.cs) reúne as áreas de calçada e os limites das floreiras em `SidewalkBeds`. [PlantarSolana.cs](../../Assets/Editor/Solana/PlantarSolana.cs) assenta a forração na altura da terra. [SolanaPalmas.cs](../../Assets/Editor/Solana/SolanaPalmas.cs) extrai o molde em X 121,25 e Z 37,45 do FBX. [SolanaPalmas.Canteiros.cs](../../Assets/Editor/Solana/SolanaPalmas.Canteiros.cs) ajusta os trechos retos e planta as flores na própria malha `09 Palmeras`. A troca é visual e conserva as colisões e as rotas da cena.

Em **Tools → ExoBeast → Solana**, use **Padronizar floreiras das calçadas** para atualizar o piso e a forração nesses lotes. Se mudar apenas o formato ou a posição de uma floreira no código sem alterar o piso, reimporte também [Coqueiros.solanapalmas](../../Assets/Mapas/Solana/Coqueiros.solanapalmas). Finalize com **Atualizar sombras do piso**. As imagens e medições anteriores não incluem as 23 floreiras novas.

### Canteiros do Vista Palms e das Pacific Villas

Na calçada da rota dos inimigos, três floreiras seguem o eixo do coqueiro da esquina. Quatro floreiras sem coqueiro ocupam os intervalos ao longo da rua. O passeio junto às vitrines fica contínuo. As imagens e medições abaixo são anteriores a esse ajuste.

Para retocar apenas essa frente, use **Tools → ExoBeast → Solana → Canteiros do Vista Palms**. O comando mantém o plantio dos fundos. Em [Coqueiros.solanapalmas](../../Assets/Mapas/Solana/Coqueiros.solanapalmas), as duas últimas colunas opcionais identificam a floreira original no FBX. Ao deslocar o plantio na cena, selecione o coqueiro e a floreira e atualize as sombras do piso.

### Calçadas do Photo Lab e Kings

A fileira comercial da lavanderia ao Photo Lab recebeu piso contínuo sob os prédios e nas laterais das lojas. Na casa azul do Sunset Court, o canteiro de esquina acompanha a profundidade do vizinho e deixa a passagem lateral pavimentada. O comando **Tools → ExoBeast → Solana → Calçadas do Photo Lab e Kings** atualiza apenas esses dois recortes da máscara e do plantio. As capturas e medições a seguir são anteriores a essa revisão.

### Demais calçadas e jardins da cidade

[PlantarSolana.Quadras.cs](../../Assets/Editor/Solana/PlantarSolana.Quadras.cs) recompõe a grama urbana na máscara [Quadras.png](../../Assets/Mapas/Solana/Quadras.png) a partir de canteiros separados. Isso remove a faixa antiga sob Blue Bay, Oceana, Coffee, Radio 98 e Music. O piso acompanha as entradas das casas, o acesso lateral do Aqua, o clube, as floreiras elevadas e a arquibancada do Pacific Park. A área de plantio da encosta e o desgaste do piso têm tratamento independente.

Em **Tools → ExoBeast → Solana**, o comando **Recompor calçadas dos demais quarteirões** altera a cobertura rasteira da área selecionada no [plantio](../../Assets/Mapas/Solana/MargensEBosque.solanaverde). Preserva as floreiras elevadas, o jardim do cais, os fundos das lojas e as áreas das duas revisões anteriores. **Urbanizar jardins** continua disponível para regenerar o conjunto.

Nos arredores, [ValeSolana.cs](../../Assets/Editor/Solana/ValeSolana.cs) desenha uma faixa de piso de 1,5 m ao redor das fundações, liga as fachadas comerciais a leste aos passeios e completa o piso diante do Beach e do Cafe Luna. A importação da planta externa aplica esses ajustes. As imagens, contagens e medições a seguir são anteriores a esta revisão.

### Comparação no Editor

As imagens de cada par usam a mesma posição, lente e luz. A última linha mostra a via de serviço que passa atrás das torres.

| Trecho | Antes | Depois |
| --- | --- | --- |
| Riviera e Arcade | ![Estacionamento sobre ladrilhos](solana/urbanismo-entrada-antes.jpg) | ![Pátio com acesso independente](solana/urbanismo-entrada.jpg) |
| Mirage | ![Piso anterior do motel](solana/urbanismo-mirage-antes.jpg) | ![Duas fileiras de três vagas](solana/urbanismo-mirage.jpg) |
| Avenida | ![Alinhamento anterior](solana/urbanismo-avenida-antes.jpg) | ![Coqueiros e travessias](solana/urbanismo-avenida.jpg) |
| Residências | ![Recuos anteriores](solana/urbanismo-moradia-antes.jpg) | ![Jardins e acessos individuais](solana/urbanismo-moradia.jpg) |
| Centro | ![Planta anterior](solana/urbanismo-plano-antes.jpg) | ![Ruas, gramados e pátios](solana/urbanismo-plano.jpg) |
| Fundo das torres | ![Fileira das 19 casas](solana/urbanismo-fundo-antes.jpg) | ![Bosque e via de serviço](solana/urbanismo-fundo.jpg) |

### O que foi alterado

1. **Riviera.** O acesso de 5 m fica entre a floreira e o poste 09. A calçada atravessa a entrada. O asfalto do pátio termina antes da circulação junto às vitrines.
2. **Quadras.** Os gramados acompanham os recuos, com caminhos para portas e garagens. Na planta externa, saíram somente as 19 casas da fileira atrás das torres. Entraram 47 árvores em grupos. As outras 30 casas externas, as quatro residências do núcleo e os modelos originais foram preservados.
3. **Travessias.** Os rebaixos do Riviera, Mirage, Octane e Sunset Court usam a mesma superfície visual e física. As travessias externas acompanham os passeios. Os eixos da pista e as barreiras de jogo foram mantidos.
4. **Estacionamentos.** Riviera e Mirage têm seis vagas cada, com quatro veículos e duas vagas livres por pátio. Octane, Sunset Court, Beach e Cafe Luna receberam acabamentos próprios. Os dez carros do grupo de objetos da cidade, os 12 veículos externos e os 14 setores da frota cenográfica conservaram os limites das malhas. Os 77 registros de veículos na planta, incluindo cinco ônibus, são os mesmos.
5. **Praças.** A árvore junto ao ponto de entrada foi deslocada 2,99 m para o lado e as duas luminárias recuaram para a lateral do piso. A saída da personagem ficou livre. O ponto de entrada, o objetivo da defesa e o volume de construção permaneceram no lugar.
6. **Plantio.** A avenida recebeu 15 coqueiros em três trechos de quatro, sete e quatro árvores com 12 m entre pés no mesmo trecho. As aberturas coincidem com os cruzamentos. O plantio urbano passou de 19.452 para 23.405 registros. Todos os 149.454 registros dos 72 setores fora de Cidade permaneceram idênticos, byte por byte. Duas gerações seguidas produziram os mesmos arquivos de plantio e de piso.
7. **Mobiliário.** Foram conferidos os quatro semáforos com seus colisores. O de River Dr manteve a orientação. Civic Dr, Canal St e Sunset tiveram ajustes de posição ou giro. Bancos, oito hidrantes, luminárias, lixeiras, grelhas e árvores de sombra compartilham duas malhas e os materiais Cores e Copas.
8. **Partida.** No Editor, a Ayame percorreu os caminhos, a câmera alternou entre terceira pessoa e construção e as ondas 3 e 4 completaram as duas rotas em sessão local. A verificação foi repetida na saída da praça depois do ajuste de visibilidade.

### Câmeras e circulação

| Entrada da Ayame | Construção com a onda em curso |
| --- | --- |
| ![Chegada à parada e ao mosaico](solana/urbanismo-jogador.jpg) | ![Inimigos nos dois percursos](solana/urbanismo-construcao.jpg) |
| [Terceira pessoa em 3440 × 1440](solana/urbanismo-jogador-largo.jpg) | [Construção em 3440 × 1440](solana/urbanismo-construcao-largo.jpg) |

As imagens da partida foram renderizadas diretamente pela câmera de jogo em 1152 × 648 e 3440 × 1440, sem a interface sobreposta. A sessão usou um host local, preparação abreviada e avanço acelerado das ondas. Os resultados abaixo são de testes amostrados.

- Após reabrir a cena, a cápsula de 1 m por 2,40 m passou por 12.551 amostras em 113 trechos sem sobreposição. Nas retas testadas da avenida e na saída da praça, amostras paralelas cobriram ao menos 1,80 m de passagem. O controle da Ayame percorreu os mesmos trechos nos dois sentidos em passos de até 10 cm. Houve dois contatos laterais em 226 passagens na zona residencial, com desvio final máximo de 1,18 cm e nenhum bloqueio.
- A malha de navegação, os 19 caminhos completos (nove da Ponte e dez do Esgoto), o mapa de alturas e os limites medidos permaneceram iguais. Na ponte, 67.138 raios encontraram piso e as 1.466 posições testadas estavam livres. As oito plataformas passaram na verificação de mira, limite de construção e validade do posicionamento.
- Nas ondas 3 e 4, 29 inimigos partiram pela Ponte e sete pelo Esgoto. As 29.119 posições registradas permaneceram na navegação e os 36 percursos terminaram na Prefeitura. A medição completa das ondas precedeu o último ajuste do jardim. Depois dele, foram repetidos os testes dos caminhos, da personagem, das plataformas e da troca de câmera durante a onda 3.

### Custo e limites da medição

O inventário dos grupos Mapa e Solana passou de 531 para 535 renderizadores com malha, de 3.033.618 para 3.078.614 triângulos e de 318,1 para 322,3 MiB na soma por malha renderizada. A diferença de 44.996 triângulos e 4,24 MiB inclui o que está fora da câmera. A soma pode contar recursos compartilhados mais de uma vez.

| Mediana de renderização em ms | Planta | Riviera | Entrada | Orla | Torres | Panorâmica |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Antes | 9,73 | 11,51 | 23,35 | 24,74 | 19,88 | 26,73 |
| Depois de reabrir | 10,64 | 11,76 | 18,69 | 12,86 | 12,89 | 20,41 |

Cada ponto teve um aquecimento e 11 renderizações de 1152 × 648 com leitura síncrona de 2 × 2 pixels. O tempo variou entre repetições. A panorâmica, por exemplo, oscilou entre 4,14 e 27,32 ms em três novas passagens. A memória alocada pelo Editor ao final delas foi de 1.646,5, 1.649,6 e 1.668,3 MiB. A memória gráfica informada pelo Editor ficou em 1.643,9, 1.639,5 e 1.644,9 MiB. As medições incluem o Editor e as capturas. Não permitem concluir ganho de FPS nem descartar vazamentos em sessões longas.

O menu registrou divisão por zero em `GraphicsSettingsManager.InitializeResolutions` e a inicialização avisou sobre `ObjectiveHealthSystem` ausente em `ManagersDaPartida`. A partida local prosseguiu. Faltam medições em executável, teste prolongado de memória e validação de sincronização com cliente remoto.

### Como regenerar

Na cena CenaMapaNOVO, o menu **Tools → ExoBeast → Solana** oferece os comandos **Aplicar travessia**, **Aplicar arredores**, **Urbanizar jardins**, **Aplicar coqueiros** e **Atualizar sombras do piso**. Usar nessa ordem e salvar a cena. O comando de jardins recalcula apenas o plantio urbano.

- [Planta externa](../../Assets/Mapas/Solana/Arredores.solanavale) e [coqueiros](../../Assets/Mapas/Solana/Coqueiros.solanapalmas) guardam as posições de origem. A cena guarda os ajustes manuais.
- [Pisos e mosaicos](../../Assets/Mapas/Solana/Urbanismo.hlsl), [quadras](../../Assets/Editor/Solana/PlantarSolana.Quadras.cs) e [travessia](../../Assets/Editor/Solana/TravessiaSolana.cs) definem as superfícies.
- [Mobiliário e sinalização](../../Assets/Editor/Solana/ValeSolana.Urbanismo.cs) geram as peças e os volumes de colisão. A geometria é preparada durante a importação.

## Bosques das encostas · 13 de dezembro de 2026

A mata acompanha as duas pontas do rio e sobe pelas encostas ao sul da estrada. Copas de alturas diferentes se sobrepõem no miolo do bosque. Junto à curva, o capim cede lugar à relva mais baixa perto da calçada.

| Região | Antes | Depois |
| --- | --- | --- |
| Curva e encosta sul | ![Encosta sul anterior](solana/encostas-sul-antes.jpg) | ![Mata na encosta sul](solana/encostas-sul.jpg) |
| Remanso norte | ![Margem norte anterior](solana/encostas-norte-antes.jpg) | ![Bosque no remanso norte](solana/encostas-norte.jpg) |
| Estrada da floresta | ![Passeio anterior](solana/encostas-via-antes.jpg) | ![Forração ao longo do passeio](solana/encostas-via.jpg) |

### Plantio e verificação

- O bloco `Bosques das encostas` em `Assets/Mapas/Solana/Arredores.solanavale` contém 1.820 árvores e 1.623 grupos de arbustos em 16 setores existentes. Os troncos acompanham a altura do Terrain e das malhas Horizonte e Serra.
- `PlantarSolana.Ribeira.cs` usa os segmentos da estrada em `Arredores.solanavale` para distribuir 1.805 touceiras de relva e capim, 303 samambaias e 276 arbustos. As raízes ficam a pelo menos 7 m do eixo. O comando `Tools/ExoBeast/Solana/Replantar orla` reproduziu o mesmo arquivo em duas execuções. Os setores Várzea sul e Remanso sul receberam os novos registros em `MargensEBosque.solanaverde`. Todos os registros anteriores foram preservados.
- Depois de reabrir a cena, os 19 trechos de navegação estavam completos e as 3.027 amostras dos 52 percursos estavam livres. Os testes de piso e os registros de colisores permaneceram iguais. As malhas verificadas ganharam 83.352 triângulos e cerca de 10,8 MiB no editor, mantendo os 525 renderizadores medidos. Essa verificação não mede FPS ou o consumo total durante uma partida.

## Mata ciliar e captação da Aqua 06 · 13 de dezembro de 2026

Em `Assets/Cenas/CenaMapaNOVO.unity`, a vegetação cobre as encostas do Swim Club e da Aqua 06 até as muretas. A cobertura continua nas duas margens além do limite do Terrain. O desenho acompanha as pedras e mantém aberta a rampa do Esgoto. O acabamento do solo em `Bairro.shader` intercala verde e terra nos intervalos. Os dois murais foram retirados.

Os reservatórios 01 e 03 recebem um par de tubos cada. As quatro tomadas entram na água, passam pelas travessas de concreto e chegam à parte inferior dos tanques por cima do guarda-corpo. O trecho sobre o passeio deixa cerca de 2,7 m de vão livre. A geometria é cenográfica e não simula bombeamento.

### Manutenção

- `Tools/ExoBeast/Solana/Replantar orla` recompõe os dez setores de `Solana/Vegetação/Ribeira` em `MargensEBosque.solanaverde`. O comando de replantio completo também inclui essa faixa. O plantio parcial preservou byte a byte os 83 setores anteriores e duas execuções consecutivas produziram o mesmo arquivo.
- `PlantarSolana.Ribeira.cs` usa a altura e a inclinação do terreno. Nos remansos, projeta as raízes sobre a superfície mais alta entre Horizonte e Serra. Os 25.155 novos registros incluem 18.040 touceiras de grama e capim, 822 juncos, 2.929 arbustos, 1.335 samambaias e 2.029 conjuntos de flores.
- `Arredores.solanavale` acrescenta 138 árvores e sete maciços de arbustos nos setores existentes. `ValeSolana.Captacao.cs` gera uma malha única em `Solana/Arredores/Captação Aqua 06` com o material Cores. Os eixos dos tanques também orientam o recuo dos arbustos. Para reassociar as malhas na cena, usar `Tools/ExoBeast/Solana/Aplicar arredores`.

### Verificação no editor

Após salvar e reabrir, os 19 trechos de navegação da Ponte e do Esgoto permaneceram completos. Os 52 percursos amostrados deram 3.027 pontos sem bloqueio. A travessia manteve 67.138 testes de piso sem falha e 1.466 posições livres. Os registros de colisores verificados e o mapa de alturas permaneceram iguais. A malha do terreno, o nível do rio e o tráfego foram preservados.

O levantamento das malhas da cena registrou mais 242.302 triângulos e cerca de 19,2 MiB, com 11 renderizadores adicionais. A contagem abrange as malhas carregadas, inclusive as que ficam fora da câmera. Não foram medidos FPS, consumo de uma partida ou desempenho em build.

[Antes](solana/ribeira-antes.jpg) · [Visão geral](solana/ribeira-margem.jpg) · [Swim Club](solana/ribeira-clube.jpg) · [Aqua 06](solana/ribeira-aqua.jpg) · [Tubos vistos do rio](solana/ribeira-lateral.jpg) · [Curva norte](solana/ribeira-foz.jpg) · [Curva sul](solana/ribeira-serra.jpg)

## Tráfego dos arredores · 13 de dezembro de 2026

A [cena de jogo](../../Assets/Cenas/CenaMapaNOVO.unity) ganhou 77 veículos cenográficos fora das barreiras do jogador e do volume de construção. Há 28 sedãs, 21 hatches, 17 peruas, 6 táxis e 5 ônibus da Pacific Line. As linhas 06 Solana, 08 Playa e 12 Vista se distinguem pela cor, pelo destino e pelo número. A distribuição alterna pequenas filas nas avenidas, carros espaçados nas ruas residenciais e três veículos depois da barreira da floresta. Os veículos de fases anteriores continuam nos seus grupos originais.

| Antes | Depois |
| --- | --- |
| ![Bairro norte sem o tráfego novo](solana/trafego-bairro-antes.jpg) | ![O mesmo enquadramento com a frota](solana/trafego-bairro.jpg) |
| [Vista atrás da barreira da cidade](solana/trafego-jogador.jpg) | [Vista aérea de construção](solana/trafego-aerea.jpg) |
| [Linha 06 na rua comercial](solana/trafego-solana.jpg) | [Linha 08 no leste](solana/trafego-playa.jpg) |
| [Linha 12 nos sobrados em 3440 × 1440](solana/trafego-vista.jpg) | [Táxi no cruzamento](solana/trafego-taxi.jpg) |
| [Estrada da floresta](solana/trafego-bosque.jpg) | [Avenida sul ao entardecer](solana/trafego-sul.jpg) |

### Edição e escala

A [planta](../../Assets/Mapas/Solana/Arredores.solanavale) guarda os veículos no fim do arquivo. Cada linha informa o tipo (`D`, `H`, `W`, `T` ou `U`), X, Y no contato com o piso, Z, rotação em graus a partir de +Z e índice da pintura ou número da linha. As vias de malha estão a 20,06 m e as extensões usadas na planta a 19,996 m. Os centros das faixas ficam a 1,56 m ou 1,64 m do eixo, conforme o trecho. Ao mudar setores, executar **Tools → ExoBeast → Solana → Aplicar arredores** e salvar a cena.

O [importador](../../Assets/Editor/Solana/ValeSolana.cs) agrupa os veículos em 14 malhas em `Solana/Arredores/Tráfego X Z`. A [modelagem](../../Assets/Editor/Solana/ValeSolana.Trafego.cs) usa o material compartilhado Cores. O [shader do bairro](../../Assets/Mapas/Solana/Bairro.shader) usa a planta em [ViasUrbanas](../../Assets/Mapas/Solana/ViasUrbanas.mat) para desenhar contato sob os pneus e travessias sobre o passeio existente nos acessos. As travessias são visuais. A frota é estática, sem colisores, luzes, agentes de navegação ou scripts por veículo.

### Conferência no editor

- Os carros medem de 3,92 a 4,33 m de comprimento, incluindo acabamentos. Os ônibus têm carroceria de 11,53 × 2,38 m e largura total de 2,84 m com retrovisores. A menor folga lateral calculada com os vértices e as faixas foi de 12,8 cm nos ônibus e 49,9 cm nos carros.
- Após reabrir a cena, os 308 pneus apresentaram menos de 1 mm de diferença em relação ao piso. Os volumes da frota ficaram separados entre si e dos veículos anteriores. A menor distância até o volume de construção foi de 1,53 m, com mais de 10 m de recuo das barreiras externas que delimitam a circulação.
- A triangulação da navegação e os 19 trechos das rotas Ponte e Esgoto coincidiram com a medição anterior. As 3.027 amostras de passagem em 52 trechos de calçada ficaram livres.
- O acréscimo medido foi de 54.458 triângulos e 5.005.128 bytes de malhas no editor. As capturas foram feitas com câmeras de revisão no modo de edição. O custo por quadro em partida e no executável não foi medido nesta fase.

## Vale, bairros e trilha do Esgoto · 13 de dezembro de 2026

![Saída da calçada para a trilha, vista do pedestre](solana/vale-entrada.jpg)

O caminho de serviço começa nas juntas do passeio e se abre em saibro, com cascalho e dois rastros suaves. As bordas ganharam 810 tufos de capim, 133 samambaias, 17 arbustos e 25 grupos de flores. No lado oeste, o bosque acompanha o relevo até a serra, com clareiras entre as copas. Do lado urbano há 49 casas, oito edifícios de uso misto e dois blocos de escritórios. A rua de fundo recua antes do Beach. A área além da zona jogável é cenográfica e mantém as mesmas restrições de circulação.

| Vista | Antes | Atual |
|---|---|---|
| Cruzamento | ![Fim do passeio](solana/vale-trilha-antes.jpg) | ![Juntas desgastadas e capim](solana/vale-trilha.jpg) |
| Grama de cima | ![Planos de perfil](solana/vale-chao-antes.jpg) | ![Cobertura baixa e leques](solana/vale-chao.jpg) |
| Copa contra o céu | ![Copa anterior](solana/vale-copas-antes.jpg) | ![Volume entre os ramos](solana/vale-copas.jpg) |
| Saída sul da mata | ![Borda da mata](solana/vale-sul-antes.jpg) | ![Mata até o sopé](solana/vale-sul.jpg) |
| Bairro norte | ![Vazio atrás do comércio](solana/vale-norte-antes.jpg) | ![Ruas, casas e jardins](solana/vale-norte.jpg) |
| Conjunto | ![Limites antigos](solana/vale-geral-antes.jpg) | ![Vale visto de cima](solana/vale-geral.jpg) |

[Vista da trilha em 3440 × 1440](solana/vale-caminho.jpg) · [Vista alta com as rotas](solana/vale-alto.jpg) · [Telhados e fundos](solana/vale-vizinhos.jpg) · [Casas em 16∶9](solana/vale-colonia.jpg) · [Mata em 16∶9](solana/vale-bosque.jpg) · [Partida local](solana/vale-partida.png)

### Como manter o vale

- Na amostra da mata, os vãos persistiram com o vento desligado e o terreno temporariamente oculto. O efeito vinha em parte da orientação e do recorte das folhas. [SolanaVegetacao](../../Assets/Editor/Solana/SolanaVegetacao.cs), [SolanaFolhas](../../Assets/Editor/Solana/SolanaFolhas.cs) e [SolanaCopas](../../Assets/Editor/Solana/SolanaCopas.cs) geram a camada baixa, a inclinação das raízes e o volume dos ramos. [Vegetacao.shader](../../Assets/Mapas/Solana/Vegetacao.shader) e [Copas.shader](../../Assets/Mapas/Solana/Copas.shader) filtram planos quase de perfil com o mesmo recorte em cor e profundidade. A cobertura fica no lugar e os leques secundários perdem presença gradualmente entre 10 e 2,5 pixels por metro. Não há troca de malha em tempo de execução. A geometria continua sendo enviada à GPU.
- [PlantarSolana.Trilha](../../Assets/Editor/Solana/PlantarSolana.cs) reproduz a distribuição da borda na regeneração do plantio. Para preservar o restante do jardim, nesta edição os novos pontos foram acrescentados só aos setores `Bosque/-1 0` e `Bosque/-1 1` de [MargensEBosque.solanaverde](../../Assets/Mapas/Solana/MargensEBosque.solanaverde). O arco de raio 3,9 m deve coincidir com o de [Alameda.hlsl](../../Assets/Mapas/Solana/Alameda.hlsl). O friso perde intensidade e a areia entra por ladrilho.
- [Arredores.solanavale](../../Assets/Mapas/Solana/Arredores.solanavale) contém a planta em metros e sementes fixas. Cada linha descreve uma via, um passeio existente, um lote, uma planta ou uma construção. O eixo de acesso dos imóveis usa ±1 para ±Z e ±2 para ±X. As alturas de base foram calculadas com o terreno, o prolongamento e a serra. Conferir as cotas ao editar o relevo ou deslocar um lote. O [importador do vale](../../Assets/Editor/Solana/ValeSolana.cs) agrupa os registros em setores de 108 m. Depois de mudar os setores, usar **Tools → ExoBeast → Solana → Aplicar arredores** na cena oficial e salvar.
- Os 55 setores em `Solana/Arredores` compartilham os materiais de cor, copas e palmas. Há 2.245 árvores de folha larga, 147 coqueiros e 1.105 arbustos no arquivo, incluindo a reposição de 108 árvores de `11 Margem`. O importador separa os 108 troncos e as 216 ilhas das copas antigas sem modificar o FBX. Se a topologia de `Solana.fbx` mudar, revisar a seleção. A malha filtrada preserva as pedras fora da antiga fileira do letreiro, os resíduos e os demais detalhes da margem.
- A máscara linear de 1024 × 1024 gerada na importação guia asfalto, passeios, sombra de contato e lotes em [Calcada.mat](../../Assets/Mapas/Solana/Calcada.mat) e [Serra.mat](../../Assets/Mapas/Solana/Serra.mat). [Bairro.shader](../../Assets/Mapas/Solana/Bairro.shader) prolonga o verde pela base da serra e conserva a névoa das cristas. Os setores de fundo não têm colisores, sombras dinâmicas nem scripts individuais.

### Verificação da cena salva

A comparação da [CenaMapaNOVO](../../Assets/Cenas/CenaMapaNOVO.unity) por identificador encontrou os 2.980 blocos originais, incluindo o cabeçalho. A única alteração nos blocos preexistentes foi a inclusão do grupo em Solana e a substituição da malha visual de `11 Margem`. Os 222 blocos novos são o grupo e seus 55 filhos com Transform, MeshFilter e MeshRenderer. A cena foi reaberta e o registro do NavMesh com os 19 caminhos completos, a grade de alturas e a verificação de passagens coincidiram com a referência. Os 67.138 raios encontraram piso e as 1.466 cápsulas ficaram livres.

O teste local usou o Editor Unity 6.3 LTS, DX12, host em loopback, Ayame e preparação antecipada da terceira onda. A simulação das ondas rodou a 4×, sem torres causando dano. As oito plataformas aceitaram o teste de posição. O controlador percorreu 52 segmentos, com um contato lateral em X 105,63 a 108,37 e Z 58,47, sem desvio horizontal mensurável no fim. A câmera foi e voltou com inimigos ativos.

| Onda | Ponte | Esgoto | Amostras fora do NavMesh |
|---|---:|---:|---:|
| 3 | 14 | 3 | 0 de 13.489 |
| 4 | 15 | 4 | 0 de 14.793 |

Os 36 agentes chegaram à área da Prefeitura. A travessia da Ponte ocorreu em Y 20,16 e a passagem inferior em Y 10,35 a 10,41. Permanecem os 15 avisos preexistentes de criação de agentes longe da malha no preenchimento do [pool de inimigos](../../Assets/CoreScripts/Enemy/EnemyPoolManager.cs#L138), antes de posicioná-los.

### Custo e limites da medição

| Medida no Editor | Referência | Cena salva |
|---|---:|---:|
| Triângulos das malhas habilitadas em Solana e Mapa | 2.155.620 | 2.653.506 |
| Soma de tamanhos de malhas por MeshFilter | 256,7 MiB | 283,3 MiB |
| Mediana da captura após aquecimento | 10,3 ms | 10,1 ms |
| Percentil 90 da captura | 13,1 ms | 13,1 ms |
| Pico observado de memória alocada pela Unity durante os ciclos | 1.369,0 MiB | 1.420,6 MiB |
| Pico do contador de memória do driver gráfico da Unity | 1.044,2 MiB | 1.136,1 MiB |

O inventário inclui malhas fora do enquadramento e pode contar recursos compartilhados mais de uma vez. A expansão em si soma 126.864 triângulos. A maior parte do acréscimo vem da folhagem próxima. As capturas usaram cinco ciclos de oito posições em 1152 × 648, descartando o primeiro ciclo para os tempos. Cada amostra inclui `Camera.Render` e leitura síncrona de um pixel. A repetição após a partida teve mediana de 10,3 ms e percentil 90 de 13,2 ms. Os tempos variaram entre lotes. O contador gráfico inclui recursos do Editor e caches. Após o teste, duas leituras separadas indicaram 1.215,5 e 1.215,6 MiB gráficos. Isso não estabelece o custo isolado do mapa, FPS em build ou ausência de vazamento em sessões longas.

A Game View mudou de 1920 × 1080 para 401 × 664 durante o teste. A imagem da partida em retrato registra essa condição. Os comparativos horizontais usam câmera de inspeção no Editor, com pós-processamento. As seções abaixo documentam as passagens anteriores, inclusive as medições e capturas históricas.

## Travessia da River Drive · 13 de dezembro de 2026

![Travessia da mata para o Sunset Swim Club](solana/travessia-luz.jpg)

| Trecho | Antes | Depois |
| --- | --- | --- |
| Curva da floresta | ![Corte diagonal no piso](solana/travessia-sul-antes.jpg) | ![Passeio acompanhando a pista](solana/travessia-sul.jpg) |
| Cruzamento do parque | ![Chegada antiga pelo parque](solana/travessia-parque-antes.jpg) | ![Travessias e acesso ao caminho de terra](solana/travessia-parque.jpg) |
| Entrada da cidade | ![Guia atravessando o asfalto](solana/travessia-acesso-antes.jpg) | ![Ponte ligada à avenida](solana/travessia-acesso.jpg) |

Os quatro arcos do [passeio da floresta](solana/travessia-bosquetodo.jpg) acompanham o eixo da pista, com raio de 4,88 m e largura típica de passeio de 3,15 m além da guia. A [borda de terracota](solana/travessia-curva.jpg) acompanha as curvas até o parque. O encontro em T tem duas faixas e quatro rebaixamentos com piso de alerta. A abertura do passeio leva ao caminho do esgoto. Na [chegada à cidade](solana/travessia-vistas.jpg), a guia que cruzava a pista foi retirada. Os quatro muros laterais se abrem em curva nas cabeceiras. Os frisos verdes e dourados e os quatro sóis no piso retomam as cores dos pilares. A pista conserva 6,24 m de largura.

### Como atualizar a travessia

- O [importador da travessia](../../Assets/Editor/Solana/TravessiaSolana.cs) usa as malhas originais de Vias.asset e Solana.fbx. O arquivo [RiverDrive.solanavia](../../Assets/Mapas/Solana/RiverDrive.solanavia) define o raio das esquinas do T, atualmente 1,32 m, ajustável de 1 a 1,55 m. Se mudar a topologia das fontes, confira os recortes, as cotas e os encaixes das torres. A importação ocorre no Editor. Se uma reimportação deixar um colisor da travessia sem volume, o pós-processador recompõe a forma física na cena aberta.
- [Alameda.hlsl](../../Assets/Mapas/Solana/Alameda.hlsl) define o contorno dos passeios e as juntas do revestimento. Atualize os arcos e as tangentes se o traçado de Vias.asset mudar. [Pisos.hlsl](../../Assets/Mapas/Solana/Pisos.hlsl) limita a pintura ao domínio urbano. [Bairro.shader](../../Assets/Mapas/Solana/Bairro.shader) usa [SuperficieSolana.cs](../../Assets/Editor/Solana/SuperficieSolana.cs) para listar os tipos de piso no Inspector com os mesmos identificadores.
- [PlantarSolana.cs](../../Assets/Editor/Solana/PlantarSolana.cs) e [MargensEBosque.solanaverde](../../Assets/Mapas/Solana/MargensEBosque.solanaverde) retiram 412 tufos que invadiam os passeios e acrescentam 355 em cinco áreas das margens. Para reassociar as malhas em CenaMapaNOVO, use **Tools → ExoBeast → Solana → Aplicar travessia** e depois **Atualizar sombras do piso**. A cena e [Sombras.png](../../Assets/Mapas/Solana/Sombras.png) já foram atualizadas.

### Verificações da travessia

Após recompilar, reimportar e reabrir a cena, os 67.138 raios nos acessos, na pista e nos passeios encontraram piso. A maior diferença de altura entre amostras vizinhas foi de 2,02 cm. As 1.466 amostras com cápsula ao longo dos dois passeios e das duas faixas ficaram livres. As oito plataformas responderam no centro e os 19 caminhos consultados no NavMesh das rotas Ponte e Esgoto continuaram completos.

As quatro malhas visuais alteradas passaram de 23.281 para 22.252 triângulos. Essa conta exclui os colisores. A reforma reaproveita os objetos da cena. Os testes foram feitos no Editor, fora do Play Mode. Falta medir desempenho em partida e conferir o posicionamento das torres durante o jogo.

Na [vista de construção](solana/travessia-top.jpg), conferir a visibilidade da sinalização ao girar a câmera. No [enquadramento vertical do cruzamento](solana/travessia-parque2.jpg), o pórtico ainda encobre parte de uma faixa. A fiação desta captura foi retirada na revisão dos postes.

## Canteiros de Solana · 13 de dezembro de 2026

| Antes | Depois |
| --- | --- |
| ![Moitas antigas ao pé do coqueiro](solana/canteiros-antes.jpg) | ![Primaveras e arbustos no mesmo local](solana/canteiros-avenida.jpg) |

Dos 20 canteiros com coqueiro, 12 recebem a composição B com folhagem densa e primaveras em coral e rosa nas [avenidas](solana/canteiros-passeio.jpg) e no [cinema Aurora](solana/canteiros-cinema.jpg). Quatro usam a A, mais baixa, com margaridas e papoulas nas [esquinas](solana/canteiros-esquina.jpg) e na Mariposa. Os outros quatro usam a C, com folhas arqueadas e agapantos lilases nos [acessos do parque e do rio](solana/canteiros-brisa.jpg). Os seis vasos dos [bancos do cais](solana/canteiros-bancos.jpg) alternam B e C com forração A. [Vista de construção](solana/canteiros-aerea.jpg).

### Manutenção dos canteiros

- O [importador dos coqueiros](../../Assets/Editor/Solana/SolanaPalmas.cs) separa as partes conectadas do FBX. Em `09 Palmeras`, preserva as caixas e as pétalas soltas. Em `38 Cais`, substitui apenas as moitas dos vasos. A seleção depende da topologia original. Revise `CopyBeds` se o FBX mudar.
- [SolanaPalmas.Canteiros.cs](../../Assets/Editor/Solana/SolanaPalmas.Canteiros.cs) define o plantio e a distribuição por região. [FloresDeSolana.cs](../../Assets/Editor/Solana/FloresDeSolana.cs) gera oito recortes num atlas de 1.024 × 512. [Canteiros.mat](../../Assets/Mapas/Solana/Canteiros.mat) usa a variante `_CANTEIROS` de [Copas.shader](../../Assets/Mapas/Solana/Copas.shader). Cada grupo recebe uma submalha e compartilha o material, sem objetos por planta.
- [PlantarSolana.cs](../../Assets/Editor/Solana/PlantarSolana.cs) respeita a laje do cais. Em [MargensEBosque.solanaverde](../../Assets/Mapas/Solana/MargensEBosque.solanaverde), a correção local retirou 235 tufos do passeio e assentou outros 84 na encosta. Para reassociar as malhas na cena, use **Tools → ExoBeast → Solana → Aplicar coqueiros** e depois **Atualizar sombras do piso**.

### Conferência histórica dos 20 canteiros originais

Os troncos, as copas e as bordas dos 20 canteiros conservaram a geometria. O grupo `10 Paseo` ficou intacto. Os 19 resultados de caminho no NavMesh e as 3.027 amostras de passagem com cápsula em 52 segmentos coincidiram com os anteriores, sem bloqueios.

Os grupos 09 e 38 passaram de 79.301 para 77.274 triângulos. No Editor, `Profiler.GetRuntimeMemorySizeLong` mediu 9,76 MiB nas malhas anteriores e 8,87 MiB nas novas com o atlas de flores contado uma vez. A comparação exclui as texturas inalteradas, a memória total da cena e o custo por quadro. As medições da seção de coqueiros abaixo antecedem esta reforma.

## Coqueiros de Solana · 13 de dezembro de 2026

| Antes | Depois |
| --- | --- |
| ![Folhas antigas na entrada do parque](solana/coqueiros-antes.jpg) | ![Folhas novas no mesmo enquadramento](solana/coqueiros-parque.jpg) |

Os 74 coqueiros mantêm duas malhas na instância do distrito. As copas abertas de 44 exemplares A deixam espaço para as fachadas das avenidas. Os 16 exemplares B têm três camadas mais cheias nos jardins e no parque. Nos 14 exemplares C junto ao rio e aos acessos, a copa acompanha a direção da brisa. O tronco junto à Casa Mariposa se curva para fora da varanda.

[Avenida e cinema](solana/coqueiros-avenida.jpg) · [Margem do rio](solana/coqueiros-rio.jpg) · [Vista de construção](solana/coqueiros-aerea.jpg)

### Manutenção dos coqueiros

- Edite [Coqueiros.solanapalmas](../../Assets/Mapas/Solana/Coqueiros.solanapalmas) para ajustar grupo, variante, base em coordenadas de mundo, altura, deslocamento horizontal da copa e raio. Os números usam ponto decimal. Mantenha os grupos `09 Palmeras` e `10 Paseo`. A inclinação para sul acima de 3 m usa a curva antecipada da Casa Mariposa.
- O [importador](../../Assets/Editor/Solana/SolanaPalmas.cs) separa os 29.727 triângulos dos canteiros e da vegetação baixa no grupo 09 do FBX original. Se o modelo mudar, revise a separação por altura e os totais em `CopyBeds`. As malhas novas substituem as antigas na cena. Não há scripts nem objetos por coqueiro.
- O [gerador de folhas](../../Assets/Editor/Solana/FolhasDeCoqueiro.cs) monta oito recortes em um atlas de 2.048 × 256 com mipmaps e compressão BC3 nos alvos desktop configurados. [Coqueiros.mat](../../Assets/Mapas/Solana/Coqueiros.mat) usa o shader de copas e o vento do bosque. Os troncos compartilham [Troncos.mat](../../Assets/Mapas/Solana/Troncos.mat).
- Para restaurar as associações na cena, use **Tools → ExoBeast → Solana → Aplicar coqueiros** fora do Play Mode. Após editar o plantio, execute **Atualizar sombras do piso** no mesmo menu e salve. O FBX continua disponível como referência. O plantio ativo está no arquivo de texto.

### Verificação dos coqueiros

Na cena salva e reaberta, as posições dos triângulos dos canteiros foram preservadas. A comparação da geometria das palmeiras com fachadas e 139 objetos urbanos apontou folga nos locais ajustados. O teste comparou os limites dos triângulos em repouso com margem para o vento. A navegação manteve os 19 trechos completos e os 3.027 testes de cápsula ficaram livres.

| Recursos ativos nos dois grupos | Antes | Depois |
| --- | ---: | ---: |
| Vértices | 147.703 | 136.531 |
| Triângulos | 66.135 | 115.007 |
| Malhas e novo atlas em MB decimais | 14,38 | 13,88 |

As medições usam `Profiler.GetRuntimeMemorySizeLong` no Editor, contando o atlas compartilhado uma vez. São tamanhos dos recursos da comparação. A memória total da Unity inclui o FBX original, caches, outros recursos e os processos de importação. Os testes desta etapa foram feitos em modo de edição. O custo por quadro em partida e a estabilidade em sessões longas seguem sem medição. As capturas das seções seguintes são anteriores à troca dos coqueiros.

## Folhas ao vento · 14 de dezembro de 2026

Na avenida da Aqua 04, as duas árvores soltam poucas folhas entre os coqueiros. No parque e na mata dos arredores, a queda é mais frequente. As folhas acompanham a direção do vento das copas, giram e perdem opacidade perto do chão. Os coqueiros, os arbustos e os canteiros ficam fora da emissão.

- **Densidade.** Em [QuedaFolhasSolana.cs](../../Assets/Mapas/Solana/QuedaFolhasSolana.cs), `IntervaloCidade` vale 9,5 s e `IntervaloMata` vale 1,36 s. São intervalos de referência por árvore, com variação individual. Aumentar o intervalo reduz a quantidade. O efeito se concentra perto da câmera e some na vista de construção.
- **Movimento.** O deslocamento entre o instante em que a folha se solta e o atual vem de [CeuSolana.Movimento](../../Assets/Mapas/Solana/CeuSolana.cs). O [shader](../../Assets/Mapas/Solana/Resources/QuedaFolhasSolana.shader) aplica a brisa local, dobra a folha e recorta as três silhuetas de [FolhasDoParque](../../Assets/Editor/Solana/FolhasDoParque.cs). [OclusaoSolana](../../Assets/Mapas/Solana/OclusaoSolana.cs) agenda uma chamada de desenho para até 96 folhas por câmera, com teste de profundidade antes das transparências.
- **Origens.** [FontesDoBosque](../../Assets/Editor/Solana/FontesDoBosque.cs) identifica a submalha com `Copas.mat` e lê o recorte da espécie nas árvores individuais. Nos setores agrupados, usa os registros F, V e J de [Arredores](../../Assets/Mapas/Solana/Arredores.solanavale) descontando as peças já individualizadas. Ao mudar as chaves de [PecasSolana](../../Assets/Editor/Solana/PecasSolana.cs) ou a divisão de setores de [ValeSolana](../../Assets/Editor/Solana/ValeSolana.cs), conferir a contagem para evitar duplicatas. Na cena salva desta revisão foram identificadas 337 árvores urbanas, 858 do parque e 3.968 agrupadas em 53 setores.
- **Cena e build.** O Editor lê os dados do plantio sem salvar emissores. O processamento de build inclui [FontesFolhasSolana](../../Assets/Mapas/Solana/FontesFolhasSolana.cs) na cópia da cena antes da combinação das malhas. Os centros são calculados ao preparar o mapa. A distribuição pressupõe árvores fixas em partida.

Na cópia de validação em Unity 6000.3.10f1 com URP e Direct3D 12, 900 amostras ao longo de 180 s na vista da Aqua 04 deram de 0 a 3 folhas enviadas ao shader por quadro. A câmera aérea a 201 m, a ortográfica e a auxiliar sem a tag da câmera principal ficaram sem o passe. As contagens são anteriores ao teste de profundidade. A medição cobre o efeito isolado no Editor.

### Folhas nas ruas e calçadas

As folhas no chão ficam mais concentradas perto das guias da mata. A quantidade depende das copas próximas, da distância e da frequência de queda de cada árvore. A posição é estável enquanto o plantio e o piso permanecem iguais. A brisa levanta as pontas das folhas. O tempo de partida não aumenta o acúmulo.

- [PisoDasFolhas](../../Assets/Editor/Solana/PisoDasFolhas.cs) amostra as malhas de `Mapa/ruas/Vias` no Editor e no processamento da cópia da cena. Usa os códigos de UV de `ViasUrbanas` para distinguir pista, passeio e pintura. Nas calçadas junto à pista, consulta também a altura de `Mapa/Terrain`. Se esses códigos ou caminhos mudarem, conferir os pontos de apoio.
- [FolhaSolana](../../Assets/Mapas/Solana/FolhaSolana.hlsl) compartilha o recorte das três espécies entre o ar e o chão. [FolhasNoPiso](../../Assets/Mapas/Solana/FolhasNoPiso.hlsl) dobra duas metades ao longo da nervura e calcula luz e sombra de contato. O passe faz uma chamada adicional quando há folhas no piso, até 512 por câmera e a 23 m de alcance.

Na cópia de validação, a câmera da Aqua 04 enviou 10 folhas do piso ao shader. As seis vistas de rua da mata enviaram de 76 a 245. O teste do pré-processamento repetiu as posições das folhas ao carregar os dados do registro da cena no Editor.

## Árvores de Solana · 13 de dezembro de 2026

| Antes | Depois, no mesmo ponto da calçada |
| --- | --- |
| ![Copas facetadas](solana/copas-antes.jpg) | ![Folhas recortadas e galhos curvos](solana/copas-entrada.jpg) |

Os **566 carvalhos (B)** têm copa larga e verde profundo. No interior da floresta, eles ocupam 528 das 629 posições (84%). Os **193 plátanos (A)** levam tons mais claros às bordas, às pistas e à margem. Os **23 jacarandás (C)** marcam os acessos e as curvas com pequenos cachos lilás. A seleção de 782 árvores a partir das 1.173 posições originais dá espaço às copas maiores e afasta as bases da água e das pistas. As palmeiras continuam independentes.

[Interior do bosque](solana/copas-bosque.jpg) · [Jacarandás](solana/copas-jacaranda.jpg) · [Vista aérea das duas rotas](solana/copas-aerea.jpg)

### Manutenção das copas

- Edite [Bosque.solanacopas](../../Assets/Mapas/Solana/Bosque.solanacopas) para trocar espécie, posição, altura, raio ou semente. Use ponto decimal. O [importador](../../Assets/Editor/Solana/SolanaCopas.cs) gera as 15 malhas do parque no Editor. Os 347 exemplares mais afastados recebem menos ramificações. O [atlas de ramos](../../Assets/Editor/Solana/FolhasDoParque.cs) tem oito variações em 2.048 × 1.024 com mipmaps. Reimporte o arquivo de plantio ao mudar os geradores.
- Em `CenaMapaNOVO`, os 15 objetos `Solana > Distrito > 16 Parque …` usam substituições de malha e materiais na instância do FBX. Os originais continuam como referência no Blender. Para restaurar as substituições, use **Tools → ExoBeast → Solana → Aplicar árvores do parque** fora do Play Mode e salve a cena. Após mudar a distribuição ou a silhueta, rode também **Atualizar sombras do piso** no mesmo menu.
- [Copas.mat](../../Assets/Mapas/Solana/Copas.mat) controla a brisa e a luz nas pontas. O [shader de folhas](../../Assets/Mapas/Solana/Copas.shader) usa normais por tufo, recorte de silhueta e o [vento compartilhado com a relva](../../Assets/Mapas/Solana/Brisa.hlsl). O [shader de troncos](../../Assets/Mapas/Solana/Troncos.shader) desenha duas faixas de luz, manchas suaves e um fio de contraluz sobre os volumes curvos. As duas câmeras usam a mesma geometria.
- Para recriar a distribuição a partir do modelo original, execute o [exportador](../../Tools/Blender/ExportarBosque.py) na raiz do projeto com Blender 5.2. O comando abaixo escreve uma cópia para comparar antes de substituir o plantio manual. Ele pressupõe a topologia original das árvores em `Solana.blend`.

```powershell
blender -b Tools/Blender/Solana.blend --python-exit-code 1 --python Tools/Blender/ExportarBosque.py -- Bosque-teste.solanacopas
```

### Testes com o novo bosque

Na revisão anterior à separação dos objetos, o segundo processamento no Blender reproduziu o arquivo de plantio byte por byte. Ao reabrir a cena, a comparação dos 2.979 registros serializados apontou alterações apenas na instância do distrito. Os 15 setores do parque passaram de 112.608 a 498.644 triângulos. O conjunto ativo de `Mapa` e `Solana` permaneceu com 451 renderizadores de malha e passou de 1.724.828 a 2.110.864 triângulos.

- A malha de navegação e os 19 trechos com caminho completo coincidiram com a versão anterior. As 3.027 verificações de espaço livre e os 52 trajetos com o controlador da personagem deram resultados idênticos. As oito plataformas passaram nos testes de seleção, área e posicionamento, sem instalar torres.
- Em [partida local com a câmera de construção](solana/copas-onda.png), nas ondas 3 e 4, 29 inimigos passaram pela Ponte e 7 pelo Esgoto. Em 28.019 amostras de agentes ativos, todos estavam na malha. A criação antecipada dos inimigos em [EnemyPoolManager](../../Assets/CoreScripts/Enemy/EnemyPoolManager.cs#L138) ainda registrou 15 avisos de posição inicial fora do NavMesh nas duas versões.
- Em Play Mode no Editor a 1.920 × 1.080 e velocidade 4×, comparei os segundos simulados 5 a 340 das ondas, com 6.934 quadros antes e 8.907 depois. O tempo mediano de GPU passou de **2,12 para 2,49 ms**, considerando apenas leituras positivas (5.864 e 6.957). A mediana de lotes por quadro passou de 890 para 921. A mediana do tempo total por quadro variou de 11,74 para 9,05 ms entre as duas sessões. A carga do Editor varia entre testes. O desempenho em build ainda precisa de medição.

As capturas e métricas das seções anteriores de desenvolvimento, abaixo, foram feitas antes da substituição das copas.

## Vegetação de Solana · 12 de dezembro de 2026

O bosque combina clareiras de relva baixa com manchas de capim, samambaias, arbustos e pequenas flores. As bordas das calçadas ficam baixas. Na margem oeste, os juncos marcam o encontro com a água. A leste, o capim cresce entre pedras, pneus e sacos ao lado da rampa da Aqua 06. A faixa de lama, o concreto e a entrada do canal continuam visíveis.

| Antes | Com vegetação |
| --- | --- |
| ![Piso exposto no bosque](solana/vegetacao-bosque-antes.jpg) | ![Forração na borda do parque](solana/vegetacao-bosque.jpg) |
| ![Resíduos junto à rampa](solana/vegetacao-aqua-antes.jpg) | ![Capim entre os resíduos](solana/vegetacao-aqua.jpg) |

[Vista do rio](solana/vegetacao-orla.jpg) · [Canteiros na cidade](solana/vegetacao-jardim.jpg) · [Câmera de construção](solana/vegetacao-aerea.jpg) · [Terceira onda em partida](solana/vegetacao-onda.png)

### Distribuição e manutenção

Em `CenaMapaNOVO`, abra `Solana > Vegetação`. É possível desligar a camada ou cada região separadamente. O setor `Margens > Aqua` controla a vegetação junto ao lixo. As pedras e os resíduos continuam independentes em `Solana > Margens do rio`. Alternar a vegetação mantém a cor de fundo do solo.

| Área | Touceiras | Setores |
| --- | ---: | ---: |
| Bosque e encostas | 94.311 | 40 |
| Margens, exceto a rampa | 23.155 | 21 |
| Rampa da Aqua 06 | 3.521 | 1 |
| Gramados urbanos | 18.676 | 17 |
| 20 canteiros de palmeiras | 1.011 | 4 |
| **Total** | **140.674** | **83** |

- [PlantarSolana.cs](../../Assets/Editor/Solana/PlantarSolana.cs) lê o relevo, as obstruções, os canteiros e a máscara de gramados de `Quadras.png`. Após editar essas áreas, mantenha os elementos do cenário ativos, use **Tools → ExoBeast → Solana → Replantar vegetação** fora do Play Mode e salve a cena. O comando substitui [MargensEBosque.solanaverde](../../Assets/Mapas/Solana/MargensEBosque.solanaverde) e atualiza os setores. Um segundo plantio gerou os mesmos dados, byte por byte.
- [SolanaVegetacao.cs](../../Assets/Editor/Solana/SolanaVegetacao.cs) transforma os pontos de plantio em malhas na importação. [SolanaFolhas.cs](../../Assets/Editor/Solana/SolanaFolhas.cs) desenha oito recortes em um atlas de 2.048 × 1.024 com mipmaps. Ao mudar a geração das malhas ou do atlas, reimporte o arquivo de plantio.
- [Vegetacao.mat](../../Assets/Mapas/Solana/Vegetacao.mat) controla a força da brisa e a luz nas folhas. O [shader URP](../../Assets/Mapas/Solana/Vegetacao.shader) mantém a raiz fixa, move as pontas e combina as sombras da cena com `Sombras.png`. As duas câmeras usam as mesmas malhas. A vista aérea reduz o contraste das pontas iluminadas conforme a câmera sobe.
- [Bairro.shader](../../Assets/Mapas/Solana/Bairro.shader) e [Pisos.hlsl](../../Assets/Mapas/Solana/Pisos.hlsl) ajustam o fundo entre as plantas e a transição para a lama. A vegetação é decorativa, sem colisores, scripts por planta ou sombras projetadas adicionais.

### Verificação da cena salva

A malha de navegação e os cantos dos 19 caminhos completos permaneceram idênticos. Nas 3.027 verificações com cápsula ao longo de 52 trajetos não houve bloqueios. O controlador de Ayame repetiu os 52 trajetos com o mesmo contato lateral pontual que já existia e desvio final horizontal zero. As oito plataformas passaram no teste de raycast, limites e `GridPlacement.IsPlacementValid`. O teste não instalou torres.

No Editor, o host local entrou pela cena de inicialização e avançou à preparação da terceira onda. Na onda 3, 14 inimigos passaram pela Ponte e 3 pelo Esgoto. Na onda 4, foram 15 e 4. Os 36 percursos passaram na altura correta no cruzamento das rotas. Nas 27.436 amostras dos agentes ativos, todos estavam na NavMesh. O pool registrou 15 avisos sobre distância à NavMesh ao instanciar inimigos em cada execução, inclusive na de referência, antes do posicionamento. Permanecem os três avisos anteriores de `Bairro.shader` sobre `Asfalto`, `Passeio` e `Solo`.

### Custo medido

Comparação local no Editor em 1.920 × 1.080, com as pedras e o lixo presentes nas duas execuções. Os valores mostram a mediana antes e depois de acrescentar a vegetação. As vistas do bosque e da margem usam a câmera de jogo em posições fixas. A construção e as ondas usam a câmera aérea.

| Vista | Quadro em ms | GPU em ms | Batches |
| --- | ---: | ---: | ---: |
| Início | 9,85 → 10,56 | 1,40 → 1,80 | 641 → 717 |
| Bosque | 9,95 → 10,88 | 1,40 → 1,80 | 691 → 791 |
| Margem | 10,59 → 10,36 | 1,40 → 1,79 | 570 → 658 |
| Construção | 9,17 → 9,91 | 1,40 → 1,79 | 685 → 834 |
| Ondas 3 e 4 a 4× | 11,26 → 11,86 | 1,66 → 2,06 | 745 → 890 |

A janela das ondas cobre do 5º ao 340º segundo simulado. Foram 7.149 quadros antes e 6.877 depois. O percentil 95 do tempo de quadro passou de 15,11 para 15,48 ms. A GPU foi medida pelo `FrameTimingManager` com 6.558 e 5.906 amostras positivas. As outras leituras de GPU foram descartadas. Os números incluem a sobrecarga do Editor e do teste. Não houve medição em build ou com clientes remotos.

A primeira implantação completa tinha 987.222 triângulos de folhagem. O ajuste dos planos de grama, arbustos e samambaias reduziu esse total a 736.520 com os mesmos 140.674 pontos. Em conjunto, os 451 MeshRenderers ativos de `Mapa` e `Solana` somam 1.724.828 triângulos antes do descarte por câmera. O contador de renderização por quadro inclui múltiplos passes.

Os testes de densidade e as medições das etapas abaixo são históricos e antecedem esta vegetação.

## Teste de densidade nas margens

Na hierarquia de `CenaMapaNOVO`, abra `Solana > Margens do rio`. Desative o grupo inteiro para voltar à distribuição anterior ou alterne `Pedras` e `Lixo` separadamente. Cada grupo tem quatro setores. Os objetos preexistentes da orla e da rampa continuam em `11 Margem` e `45 Residuos`.

| Rio em direção ao viaduto | Acúmulo junto à rampa |
| --- | --- |
| ![Pedras nas duas margens](solana/margens-teste.jpg) | ![Sacos, caixas, pneu e embalagens](solana/margens-detalhe.jpg) |

A camada de teste acrescenta 926 pedras e 173 peças de lixo em oito malhas sem colisores, com o material `Cores`. São 36.213 triângulos adicionais, totalizando 988.308 em 368 MeshRenderers ativos de `Mapa` e `Solana` antes do descarte por câmera. [Modelo editável](../../Tools/Blender/Margens.blend) · [FBX da Unity](../../Assets/Mapas/Solana/Margens.fbx)

A cena salva foi reaberta. Os 19 trechos da Ponte e do Esgoto mantiveram os caminhos completos e os pontos anteriores. As medições de desempenho e testes em partida da urbanização abaixo antecedem essa camada.

## Calçadas, jardins e abertura do rio · 12 de dezembro de 2026

![Esquina da Video 99 junto à River Drive](solana/passeio-riviera.jpg)

| Antes | Depois, na mesma câmera |
| --- | --- |
| ![Passeio sem grão e guia](solana/antes-piso.jpg) | ![Modulação da calçada, tampa de inspeção, fissuras e pétalas](solana/piso.jpg) |
| ![Canteiro do Sunset Swim](solana/antes-jardim.jpg) | ![Canteiro recuado e acesso livre](solana/jardim.jpg) |
| ![Chegada à Prefeitura](solana/antes-praca.jpg) | ![Paginação da praça e acesso central](solana/praca.jpg) |
| ![Curva estreita ao sul da ponte](solana/antes-sul.jpg) | ![Abertura na margem da mata](solana/sul.jpg) |
| ![Margem ao norte](solana/antes-norte.jpg) | ![Árvores replantadas e curva ampliada](solana/norte.jpg) |

### Distribuição e autoria

- **River Drive e comércio.** O concreto de [Pisos.hlsl](../../Assets/Mapas/Solana/Pisos.hlsl) tem placas de 1,316 m, juntas com bordas chanfradas, grão, desgaste e fissuras. As trilhas de pneu acompanham as bordas do asfalto. O detalhe da tampa fica em X = 75,67 e Z = 16,45. As pétalas são geometria. A pintura viária conserva as cores do modelo.
- **Sunset Swim, Aurora, Vista Palms, Arcade e acesso oeste.** Os 20 jardins das palmeiras têm cantos arredondados, terra recuada, flores e bordas a 26 cm do piso, antes 54 cm. Os volumes `Jardim` e `Palmeira` acompanham as novas bases. Os postes mantêm as próprias fundações. Em Mariposa, o canteiro fica à direita da entrada de veículos.
- **Prefeitura, moradias e parque.** As faixas cerâmicas e os anéis laterais separam a praça do eixo de chegada. Os gramados ocupam recuos laterais. O passeio entre a quadra e a Aqua 06 acompanha a faixa plantada e mantém a abertura entre os dois jardins. [Casas](solana/moradias.jpg) · [Quadra](solana/faixa-parque.jpg) · [Cinema](solana/cinema-jardins.jpg)
- **Bosque e margem.** Nove árvores precisaram de outra posição em planta. Ao todo, 71 árvores tiveram ajuste de altura, incluindo essas nove. Três palmeiras da aproximação sul mudaram de posição. Pedras e juncos seguem as cotas da nova margem e o capim se concentra em ilhas. [Vista da orla](solana/juncos.jpg) · [Bosque](solana/capim.jpg)
- **Materiais.** `Calcada.mat`, `ViasUrbanas.mat` e o novo `Passeios.mat` compartilham coordenadas de mundo. A malha `37 Passeios` usa a superfície 5. `Cores.mat` continua nas fachadas. Os três mapas lineares 1024² têm mipmaps, filtro trilinear, anisotropia e BC7 no alvo Standalone. `Agregado.png` combina grão, pedrisco e fissuras. `Campina.png` contém folhas, estratos e cascalho com projeção em três eixos nos taludes. `Quadras.png` guarda gramado, a pintura histórica dos ladrilhos e desgaste em RGB. O contorno e os ornamentos dos [13 trechos de mosaico](solana/mosaicos/README.md) agora vêm de [Mosaicos.hlsl](../../Assets/Mapas/Solana/Mosaicos.hlsl). A máscara cobre 208 m desde X = −40, Z = −112, com borda fixa. A vista superior dispensa grão e relevo fino.

### Água e travessia

A escavação avançou apenas pelo oeste. O nível permanece em Y = 10,74. A carta de profundidade e corrente foi recalculada após aplicar o relevo. Cada linha abaixo conta os centros dos pixels molhados de 25 cm de `Fundo.png`. A amostragem direta do Terrain em coordenadas inteiras de 25 cm pode incluir uma célula adicional.

| Seção | Largura anterior | Largura final | Profundidade máxima final |
| --- | ---: | ---: | ---: |
| Sul, Z = −30 | 6,25 m | 18,25 m | 2,06 m |
| Ponte, Z = 0 | 12,00 m | 12,00 m | 0,69 m |
| Norte, Z = 80 | 27,75 m | 37,75 m | 3,02 m |

Em toda a carta, a área molhada passa de 10.757 para 11.309 m². A soma da profundidade vezes a área de cada célula estima 14.157 → 15.247 m³, cerca de 7,7% a mais. Essa medida descreve o leito representado pelo shader. Não há simulação hidráulica. As 2.048 seções contêm água e as bordas externas da carta continuam secas.

### Validação da urbanização

- **Pedestres.** A cápsula de 1 m de diâmetro e 2,40 m de altura passou por 3.027 posições em 52 segmentos, com passo de até 10 cm. Houve zero sobreposições. A verificação inclui os dois lados dos 20 canteiros, a curva da Video 99, acessos residenciais e a faixa da quadra. Em host, movimentos programados de `CharacterController.Move` sobre a própria Ayame completaram os 52 trechos. Houve um único sinal de contato lateral perto da Mariposa, sem desvio no fim do trecho. A personagem foi reposicionada entre testes. O ensaio não cobriu todas as trajetórias possíveis por teclado.
- **Vias.** As 72.800 amostras confirmaram 6,24 m úteis sem invasão do terreno. Os 17.304 raios do viaduto e 1.140 da rampa encontraram piso. Em 87.576 consultas de superfície, os 5.620 pontos `Path` permaneceram na mesma categoria. Mudanças entre `Local` e `Untagged` acompanham os canteiros e os troncos.
- **Rotas.** Os 19 trechos do NavMesh resultaram em `PathComplete` e as 3.343 amostras das rotas ficaram livres de contato. Os caminhos medem 406,32 m pela Ponte e 420,29 m pelo Esgoto, iguais aos anteriores. O NavMesh foi preservado. A navegação livre por encostas fora das rotas não foi validada.
- **Partida.** Host local com Ayame, preparo da onda 3 antecipado, simulação a 4× e sem torres causando dano. As oito plataformas aceitaram o teste de posição. Na onda 3 chegaram 14 pela Ponte e 3 pelo Esgoto. Na onda 4 chegaram 15 e 4. Os 36 emitiram aviso de metade do caminho e passaram pela zona de chegada na Prefeitura. Não houve agente ativo fora da malha nas 27.824 amostras. Os 29 da Ponte passaram em Y ≈ 20,16 e os 7 do Esgoto em Y ≈ 10,32–10,41 sob o viaduto. A configuração das 20 ondas, com 390 entradas da Ponte e 241 do Esgoto, e os identificadores de rede coincidem com a cópia inicial.
- **Alcance.** Para os Capangas da Ponte, as medianas de permanência no raio horizontal de 10 m das duas plataformas da curva foram 4,42 e 4,55 s na onda 3 e 4,38 e 4,56 s na onda 4. O cálculo usa as trajetórias registradas. Não mede cadência ou acertos de torres.

[Vista de construção](solana/plano-urbano.jpg) · [Ponte](solana/passagem-ponte.jpg) · [Esgoto sob o viaduto](solana/passagem-canal.jpg) · [Rampa](solana/passagem-rampa.jpg)

### Desempenho no Editor

Unity 6000.3.10f1 em DX12, 1920 × 1080. Cada par mostra referência → urbanização. Os tempos são medianas, exceto o percentil 95. A CPU corresponde ao contador `Main Thread`, a GPU a `FrameTimingManager`. Os lotes e triângulos são de `UnityStats` por quadro e incluem as passagens de renderização.

| Enquadramento | Quadro (ms) | P95 (ms) | CPU (ms) | GPU (ms) | Lotes | Triângulos (milhões) |
| --- | ---: | ---: | ---: | ---: | ---: | ---: |
| Ayame, câmera fixa | 8,40 → 8,64 | 9,97 → 10,35 | 8,42 → 8,63 | 1,13 → 1,22 | 615 → 627 | 1,78 → 1,90 |
| Construção em preparação | 8,36 → 8,02 | 10,21 → 10,70 | 8,35 → 8,02 | 1,11 → 1,17 | 668 → 669 | 1,81 → 1,88 |
| Construção nas ondas 3 e 4 | 10,00 → 9,88 | 13,15 → 13,11 | 9,99 → 9,87 | 1,14 → 1,20 | 727 → 729 | 2,25 → 2,32 |

A primeira coleta, com contadores de desenho invariáveis, foi descartada para desempenho. A referência repetida usou os modelos, o terreno, as posições dos canteiros e os materiais anteriores carregados temporariamente em Play Mode. A câmera a pé foi fixada em (97,14 · 23,08 · −76,39), olhando para +Z com inclinação de 6°, por cerca de quatro segundos úteis em cada versão. Na construção foram considerados os últimos dois segundos da preparação e o intervalo de 25 a 350 segundos simulados, com 7.770 e 7.813 quadros nas ondas. A variação de centésimos de milissegundo no Editor não permite concluir ganho de FPS.

Os três mapas acrescentam aproximadamente 4 MiB de dados BC7 com mipmaps. O Editor reportou 8,13 MiB para os três objetos de textura, ante 28,13 MiB no teste sem compressão. O contador global de texturas ficou em cerca de 211 MiB a pé e 215 MiB nas ondas da versão final. A referência repetida mantém recursos das duas versões carregados, o que impede atribuir a diferença de memória total ao mapa. Não foi medido um executável.

Na rodada de isolamento com a mesma câmera, a mediana da GPU foi 1,223 ms com tudo aplicado, 1,210 ms com a vegetação antiga, 1,230 ms com as sombras antigas e 1,177 ms com os materiais antigos. Com a referência inteira foi 1,154 ms. O piso explica a maior diferença observada nessa rodada. A mediana total de quadro alternou de ordem entre as duas rodadas a pé. Os caminhos de câmera alta já dispensam os detalhes finos do piso e os novos grupos de plantas aproveitam as malhas existentes.

**Pendências do projeto.** O teste registrou 15 avisos de criação antecipada de agentes em [EnemyPoolManager.cs](../../Assets/CoreScripts/Enemy/EnemyPoolManager.cs#L138) e um aviso de conflito no atlas Fraunces. O Editor também registrou avisos de script desconhecido ao recarregar. A inspeção da hierarquia de `CenaMapaNOVO`, incluindo objetos inativos, encontrou zero componentes com script ausente. Não foram alterados o pool, as fontes nem os scripts de rede. O arquivo de progresso do jogador manteve o mesmo SHA-256.

## Vale do Rio Solana

![A enseada vista da cidade, com o parque e a serra ao fundo](solana/enseada.jpg)

| Margem antes da remodelação | Mesma câmera após a reforma |
| --- | --- |
| ![Canal de concreto e limite do terreno](solana/antes-vale.jpg) | ![Enseada, bancos de areia e mata](solana/enseada.jpg) |
| ![Vale anterior visto do alto](solana/antes-panorama-vale.jpg) | ![Vale e ponte com o novo perfil de terreno](solana/vale.jpg) |

A colina oeste, o parque e o fundo do rio pertencem ao mesmo terreno. A malha `08 Encosta` fecha só a cobertura do túnel. A faixa de concreto junto à Aqua 06, os arcos e a descida de serviço continuam no lado urbano. A mata recua na parte sul, onde o rio abre uma enseada de 44 m perto de Z = −93,25. Após a urbanização, a curva ao norte chega a 37,75 m em Z = 80 na carta de profundidade. O canal passa por baixo do viaduto com cerca de 12 m de água em Z = 0.

O fundo varia de bancos rasos a cerca de 4,07 m de profundidade. As curvas alternam barrancos rochosos com praias baixas e juncos. A direção das ondas acompanha a faixa mais profunda. A largura é a soma das amostras molhadas de 25 cm de uma seção transversal. A profundidade usa a superfície em Y = 10,74. As 2.048 linhas da textura contêm água e as duas bordas laterais ficam secas.

| Colina com o antigo letreiro (histórico) | Via do parque | Sob o viaduto |
| --- | --- | --- |
| ![Letreiro apoiado na colina](solana/colinas.jpg) | ![Parada e travessia da River Drive](solana/curva-parque.jpg) | ![Rio na direção da ponte](solana/margem-parque.jpg) |

### Estrada e rotas da defesa

A seção útil de 6,24 m continua da cidade até o túnel e a estrada sul. As guias têm 21 cm de cada lado. Na junção em T, a guia abre para a pista do Esgoto. A pintura não interfere na colisão. Os sete setores atualizados têm malhas de colisão próprias com a etiqueta `Path`. Saíram os 58 objetos antigos de colisão desse trecho.

A rota da Ponte usa `2A - River Park` em X = −17, Z = 9,25. As unidades passam em frente à parada. O aviso de metade do caminho ocorre na passagem do ponto `3` para `3A - Avenida`, perto de X = 70,14 e Z = 10,26. A regra usa o índice intermediário da lista. A malha de navegação dos dois níveis permanece a mesma. Veja os pontos atuais do Esgoto em [Rotas dos monstros](#rotas-dos-monstros). O traçado fora dos corredores das hordas precisa de nova validação caso a mata passe a receber outras unidades de navegação livre.

| Câmera de construção na onda 3 | Passagem na curva |
| --- | --- |
| ![Partida local com as trilhas e as duas hordas](solana/partida-vale.png) | ![Horda seguindo a pista em frente à parada](solana/horda-parque.jpg) |

### Histórico de testes do vale antes da urbanização

- A malha física da estrada passou por 72.800 amostras nos segmentos de faixa completa. A seção ficou dentro de 1,1 cm da largura prevista e o terreno ficou abaixo do asfalto. A varredura de 87.576 raios encontrou 5.620 posições `Path`, ante 5.586. Mudaram 62 posições de `Local` para `Path` e 28 no sentido inverso.
- Todos os trechos retornaram `PathComplete`. A cápsula de raio 0,45 m percorreu 3.343 amostras sem contato com os colisores de Solana. Os 17.304 raios do tabuleiro e as 1.140 amostras da rampa encontraram apoio.
- Em host local com Ayame, cada um dos oito centros de plataforma passou no raycast, em `GridPlacement.IsPlacementValid` e no limite de construção. A partida avançou à preparação da onda 3 e rodou as ondas 3 e 4 a 4×, sem instalar torres. As unidades chegaram à Prefeitura, 14 pela Ponte e 3 pelo Esgoto na terceira onda, 15 e 4 na quarta. Os 29 cruzamentos por cima e 7 por baixo mantiveram cerca de 10 m de separação vertical. Nenhuma das 31.309 observações de agente indicou saída do NavMesh.
- A lista serializada de ondas permaneceu idêntica, incluindo tempos, ordem e tipos. Os identificadores de rede da cena se mantiveram. O teste terminou ao iniciar a quinta onda.

As janelas abaixo estimam quanto tempo um Capanga fica a menos de 10 m do centro de cada plataforma no plano XZ. Usam o alcance de referência de Ayame. Disparos, linha de visão e seleção de alvo precisam de teste em combate. Os tempos são segundos de simulação desde a primeira amostra de cada agente, com intervalo de amostragem de aproximadamente 0,15 s.

| Medida | Onda 3 antes | Onda 3 agora | Onda 4 antes | Onda 4 agora |
| --- | ---: | ---: | ---: | ---: |
| Alcance de LocalTorre, mediana | 0 s | 4,39 s | 0 s | 4,44 s |
| Alcance de LocalTorre (5), mediana | 5,57 s | 4,45 s | 5,61 s | 4,72 s |
| Entrada no viaduto, mediana | 39,00 s | 38,60 s | 38,95 s | 38,92 s |
| Primeiro aviso de metade da Ponte | 61,22 s | 60,49 s | 60,85 s | 59,63 s |
| Última posição junto à Prefeitura, mediana | 121,19 s | 120,65 s | 121,19 s | 121,90 s |

A primeira plataforma voltou a cobrir o trajeto. A segunda perdeu cerca de um segundo, mas manteve alcance. O ajuste preserva os atributos dos personagens. No trecho entre X = −43 e X = −5,85, os 29 agentes passaram entre Z = 8,80 e 9,75, junto ao eixo da pista em Z = 9,22.

### Histórico de custo na construção antes da urbanização

Host local no Editor, câmera em (−10, 201, −21), saída de 1920 × 1080 e tempo de jogo a 4×. Medianas das amostras entre 5 e 130 segundos de cada onda. Os triângulos indicam o trabalho de renderização informado por UnityStats, incluindo os passes e a partida.

| Onda | Lotes antes → agora | Triângulos antes → agora | Intervalo de quadro antes → agora | Percentil 95 antes → agora |
| --- | ---: | ---: | ---: | ---: |
| 3 | 672 → 725 | 2.103.005 → 2.244.378 | 7,98 → 3,59 ms | 11,20 → 11,17 ms |
| 4 | 688 → 741 | 2.322.448 → 2.462.105 | 8,09 → 3,63 ms | 11,28 → 7,62 ms |

A versão final exigiu mais lotes e triângulos. A janela Game ficou maximizada na coleta final e o tempo vem de amostras esparsas no Editor. Essa diferença impede atribuir um ganho de FPS ao mapa. Uma rodada com imagem preta e contadores congelados foi descartada. Falta medir CPU e GPU no executável.

A captura da partida inclui a interface. As demais imagens desta seção usam câmeras de inspeção na Unity. Em cada rodada, inclusive antes da alteração, o log registrou 15 avisos de criação de agente fora da malha ao instanciar inimigos no pool (`EnemyPoolManager.cs`, linha 138). O código ativa e reposiciona o agente no ponto de surgimento. A verificação dos percursos cobre os inimigos ativos. O menu e o encerramento do host mantêm as falhas descritas em Observações de teste.

## Viaduto do Sol e canal da Aqua 06

![Luz da tarde sob o Viaduto do Sol](solana/viaduto.jpg)

| Antes | Agora |
| --- | --- |
| ![Tubo entre a rua e o canal](solana/antes-canal.jpg) | ![Rampa aberta entre a estação e o viaduto](solana/arroyo.jpg) |
| [Passeio e pista sobre a ponte](solana/travessia.jpg) | [Rotas sobrepostas vistas de cima](solana/rotas-canal.jpg) |

A pista acompanha as duas faixas da avenida. Arcos, pilares com medalhões, guarda-corpos e luminárias enquadram os passeios e as duas plataformas de construção. A passagem de baixo dá acesso à [rampa de manutenção](solana/rampa.jpg) junto à Aqua 06. O trecho tem cerca de 29,5 m de projeção horizontal. O filete de água segue pelo centro. Sacos amarrados, papel, latas, garrafas e caixas se acumulam nas laterais. São peças estáticas, agrupadas sem colisão individual.

[Vista junto à água](solana/agua.jpg) · [Panorama](solana/rio-atual.jpg)

O [shader do rio](../../Assets/Mapas/Solana/Rio.shader) usa a profundidade para variar o tom do sedimento e posicionar a espuma. O brilho das ondas responde ao sol e à câmera. O reflexo dos arcos é uma aproximação calculada para esta posição da ponte. A superfície é opaca e dispensa outra câmera. A correnteza é visual e não desloca unidades nem objetos.

## Calçadas da River Drive e perfil da serra

![Curva da Video 99](solana/video99-rua.jpg)

O recuo mede a menor distância horizontal amostrada entre a borda externa do meio-fio e a fachada, incluindo detalhes baixos da vitrine. A faixa pavimentada acompanha a curva e se alarga nas entradas. A passagem livre depende também de postes, jardins e plataformas.

| Fachada ou conjunto | Antes | Agora |
| --- | ---: | ---: |
| [Video 99](solana/video99.jpg) | 0,67 m | 3,62 m |
| [Mirage Motel](solana/mirage-recuo.jpg) | 0,69 m | 3,32 m |
| [Stardust](solana/stardust-recuo.jpg) | A vitrine avançava sobre a guia | 3,27 m |
| Cinema Aurora | 0,70 m | 3,19 m |
| Aqua 06 | 1,00 m | 3,08 m |
| Reservatório 02 | 0,76 m | 3,27 m |
| Cinco prédios de Blue Bay a Music | 1,58 a 1,73 m | 3,13 a 3,27 m |

| Mirage antes | Mirage depois |
| --- | --- |
| ![Fachada junto ao asfalto](solana/mirage-antes.jpg) | ![Passeio contínuo até a entrada](solana/mirage-recuo.jpg) |
| [Vitrines na altura do pedestre](solana/river-dr.jpg) | [Esquina do Stardust](solana/stardust-recuo.jpg) |

A serra tem três planos de relevo, com normais e cores interpoladas. A primeira amostra de vértice da malha `08 Serra` acima de Y = 30 passou de 207 para 356 m da origem do mapa no plano XZ. A altura máxima passou de Y = 199,36 para Y = 155,79. A [colina oeste](solana/colina-oeste/depois.jpg) acompanha o túnel. [Vista da ponte](solana/serra-ponte.jpg).

| Serra anterior | Serra após o ajuste |
| --- | --- |
| ![Serra anterior](solana/serra.jpg) | ![Novas cristas vistas do parque](solana/serra-nova.jpg) |

## Pacific Park e ruas de Solana

No lote entre os tanques da Aqua 06 e as palmeiras, a quadra ocupa 28 × 15 unidades entre as linhas. Os dois aros ficam a 3,05 acima do piso. O alambrado nos fundos, os bancos e as luminárias delimitam o parque. A quadra é cenográfica e o limite sul de circulação continua no mesmo lugar.

| [Pacific Park visto dos tanques](solana/quadra-aerea.jpg) | [Ônibus na parada da linha 06](solana/linha-06.jpg) |
| --- | --- |
| ![Quadra com duas cestas](solana/quadra.jpg) | ![Pacific Line 06](solana/linha-06.jpg) |
| ![Calçada junto ao cinema](solana/calcadas.jpg) | ![Travessias e rampas](solana/esquina.jpg) |
| ![Carros em duas faixas](solana/carros.jpg) | ![Serra vista da orla](solana/serra-orla-nova.jpg) |

A referência de escala é uma unidade por metro. A largura útil da pista urbana passou de 5,24 para 6,24 m ao estreitar cada guia de 71 para 21 cm. As duas faixas medem 3,12 m cada nos trechos retos. A largura típica do passeio é de 2,68 m e há alargamentos junto às vitrines, com rebaixos nas travessias e recortes nas entradas. As curvas da mata e a ponte acompanham a largura da avenida.

| Veículo | Largura | Comprimento | Folga lateral em cada lado de uma faixa reta |
| --- | ---: | ---: | ---: |
| Carros antes | 3,45 a 3,78 m | 7,27 a 8,37 m | Excediam a faixa |
| Carros agora | 1,87 a 2,01 m | 3,86 a 4,29 m | Pelo menos 55 cm |
| Ônibus | 2,38 m na carroceria e 2,85 m nos espelhos | 11,53 m | 37 cm na carroceria e 13,5 cm nos espelhos |

Os dez carros existentes tiveram escala e colisão ajustadas. Os doze veículos adicionais em `Solana/Mobiliário urbano/09 Trânsito externo` e o ônibus da parada do Sunset Court são estáticos, fora do perímetro jogável. As barreiras marcam o fim da circulação do jogador. Não há simulação de tráfego.

## Diagnóstico e direção de arte

| Problema observado na cena de partida | Decisão de projeto |
| --- | --- |
| O piso claro, o céu rosa e as plataformas magenta competiam pela atenção. Os prédios ao fundo tinham silhuetas parecidas. | Luz de fim de tarde, sombras violetas, ruas em azul-ardósia e fachadas em tons quentes. A serra e os prédios distantes perdem contraste com a distância. |
| À altura do personagem, casas e lojas tinham pouca profundidade. | Quatro casas com telhados, esquadrias, venezianas, ferragens, floreiras e numeração. O cinema Aurora, o edifício Vista Palms e a lanchonete Stardust dão referências diferentes a cada esquina do lado leste. |
| Faltavam pistas sobre o uso dos lugares. | A locadora, o fliperama, a bilheteria, as vitrines do posto, a recepção do motel e a parada da linha 06 trazem objetos na escala do personagem. A sinalização suspensa e as máquinas de bebidas exploram o detalhe de rua do [vídeo de referência](https://x.com/norio/status/2131707015533871262). |
| O percurso inferior desaparecia no cruzamento e todas as ondas usavam a Ponte. | A Ponte recebe setas âmbar e o Esgoto recebe setas turquesa. O guia azul acompanha o canal sob o viaduto, com um tracejado discreto na vista aérea. As placas identificam os dois acessos e a base. A previsão no alto mostra os grupos por rota. |

| Avenida antes | Avenida depois |
| --- | --- |
| ![Avenida antiga](solana/antes.jpg) | ![Avenida de Solana](solana/avenida.jpg) |

| Villa Alameda na curva norte | Pacific Villas e Vista Palms a leste |
| --- | --- |
| ![Villa Alameda](solana/alameda.jpg) | ![Pacific Villas](solana/villas.jpg) |

## Implantação e distância de leitura

A margem oeste é o parque. A via que recebe a horda da Ponte atravessa as árvores e termina no túnel da encosta. A margem leste recebe as casas, o comércio, a Prefeitura e os equipamentos públicos. O canal permanece aberto no sentido norte–sul. O viaduto cruza o vale e a rampa junto à estação liga o leito à rua inferior. O calçadão do clube e o cais da estação acompanham a borda de concreto.

| Vista geral da implantação | Vista ao longo da água |
| --- | --- |
| ![Parque, canal e quarteirões vistos de cima](solana/implantacao.jpg) | ![Leito do canal e as duas margens](solana/rio-atual.jpg) |

| Sunset na versão anterior de Solana | Nova entrada sul, na mesma câmera |
| --- | --- |
| ![Fachada anterior](solana/clube-anterior.jpg) | ![Fachada atual](solana/clube.jpg) |

O Sunset Swim Club ocupa um único volume. A fachada da ponte recebe as letras entre os dois óculos, a entrada da avenida tem relógio e boias e a face do canal recebe o mosaico do sol. Os arcos da claraboia percorrem a cobertura. A malha antiga de `PredioHexagonal` saiu da cena.

| Cobertura do clube | Calçadão do canal |
| --- | --- |
| ![Claraboia e marquises](solana/cobertura.jpg) | ![Passeio ao lado da água](solana/orla.jpg) |

A distância é medida visualmente a partir das ruas jogáveis. Os quarteirões que aparecem atrás das casas têm tratamento nas quatro faces. Os 26 lotes comerciais e residenciais e as oito torres de escritórios usam ritmos de janela diferentes, com vitrines, varandas, escadas, aparelhos de ar-condicionado e casas de máquinas conforme o uso do imóvel. A alameda de pedestres liga os fundos das casas às lojas. Só os edifícios do horizonte usam as formas simplificadas de `07 Downtown`.

| Quarteirões anteriores | Quarteirões atuais, na mesma câmera |
| --- | --- |
| ![Volume anterior](solana/quarteiroes-anteriores.jpg) | ![Bairro visto por cima das casas](solana/quarteiroes.jpg) |

| Alameda atrás das casas | Edifícios da segunda fileira |
| --- | --- |
| ![Comércio na alameda](solana/alameda-norte.jpg) | ![Escritórios e lojas a leste](solana/escritorios.jpg) |

O Star Arcade tem salão aberto e aproveita as máquinas e mesas da cena. As demais edificações são cenográficas, com portas fechadas. O detalhamento além dos limites de construção serve à vista a partir da arena e não amplia a área jogável.

![Star Arcade e acesso leste do clube](solana/fliperama.jpg)

## Jogo e navegação

![Vista de construção e trilhas sem a interface](solana/rota-azul-geral.jpg)

Posições em unidades Unity no formato `(x, y, z)`. O comprimento soma os segmentos de caminhos completos entre os pontos projetados sobre o NavMesh.

| Referência na hierarquia | Posição | Uso |
| --- | --- | --- |
| `RespawnPoint/Cidade` | `(97.14, 22.35, -72.59)` | Chegada perto da parada de ônibus |
| `HordaManager/Ponte/SpawnHorda (Ponte)` | `(-113.23, 21.91, 33.07)` | Spawn 1, rota 0 com 12 pontos e aproximadamente 399,78 unidades |
| `HordaManager/Esgoto/SpawnHorda (Esgoto)` | `(-59.43, 21.49, -104.75)` | Spawn 2, rota 1 com 16 pontos e aproximadamente 417,77 unidades. Desce ao canal e cruza cerca de 10 unidades abaixo da ponte |
| `Mapa/Cidade/PrefeituraRework` | `(113.43, 19.65, -85.10)` | As rotas convergem na frente da Prefeitura, perto de `(113, 20, -76)` |
| `Build Camera` | `(-10, 201, -21)` | Vista aérea. A camada `Trilhas` fica oculta na câmera do comandante |

A referência ativa de navegação é `Assets/Cenas/CenaMapaNOVO/NavMesh-NavMeshSurface 1.asset`. A cena mantém o GUID `e36a5a77355919c4b82f4f9dfc65fe20`, o índice 5 entre as cenas habilitadas e as identidades de rede dos objetos da cena.

### Bloqueios da avenida · 14 de dezembro de 2026

Em `Solana → Mobiliário urbano → 02 Avenida`, os cavaletes marcam a parede `barreira (3)` a partir de X = 128,31. As duas fileiras de cones no asfalto ficam em X = 127,54. Nas calçadas, os cones recuam para X = 127,99. As extensões terminam junto às fachadas e aos canteiros. O colisor da parede manteve posição e tamanho.

| Trecho | Antes | Atual | Capturas |
| --- | --- | --- | --- |
| Bloqueio norte · ônibus 06 | 3 cones e 2 cavaletes | 13 cones e 8 cavaletes | [Comparação](solana/bloqueios/norte.jpg) · [Rua](solana/bloqueios/norte-rua.jpg) |
| Bloqueio sul · Stardust e Cinema Aurora | 5 cones e 3 cavaletes | 9 cones e 6 cavaletes | [Comparação](solana/bloqueios/sul.jpg) · [Rua](solana/bloqueios/sul-rua.jpg) |

[Vista do jogador nas duas ruas](solana/bloqueios/avenida.jpg) · [Mosaico reto do Soda 99](solana/mosaicos/soda-reto.jpg)

Após reabrir uma cópia da cena, a cápsula de 0,5 m de raio passou livre em 59 posições por rua em X = 126. Nas 118 posições, os raios horizontais à altura dos olhos encontraram a parede e o NavMesh interrompeu o trajeto para fora do mapa.

**Navegação.** Para repetir o cálculo, use `Physics Colliders` em `NavMeshSurface`, com voxel de 0,225 m e ladrilhos de 96 voxels. A malha visual interrompia a rota inferior na região do viaduto. Com os colisores, os 28 trechos de patrulha retornaram `PathComplete`. Uma cápsula de raio 0,48 m percorreu 4.139 amostras projetadas sem encontrar obstáculos. Antes deste cálculo, as rotas mediam 399,63 e 418,13 m. Os pontos de patrulha permanecem nas mesmas posições.

**Oclusão.** O [bake de visibilidade](../../Assets/Cenas/CenaMapaNOVO/OcclusionCullingData.asset) abrange os 123 renderizadores estáticos configurados na cena. O comando **Tools → ExoBeast → Solana → Atualizar sombras do piso** regenerou [Sombras.png](../../Assets/Mapas/Solana/Sombras.png) a partir de 1.592 objetos, incluindo os 23 novos. A oclusão em tela continua dinâmica.

### Construção

`BuildManager.playableAreaBounds` usa o volume de limites que já existia na cena. O terreno e as plataformas têm a tag `Local`. A pista tem a tag `Path`. As oito plataformas continuam sob `Mapa`, nos seguintes pontos do plano XZ.

| Área | Plataformas |
| --- | --- |
| Parque e acesso da Ponte | `LocalTorre (-37.67, 15.72)` e `LocalTorre (5) (-13.29, 2.42)` |
| Viaduto | `LocalTorre (2) (21.34, 16.12)` e `LocalTorre (8) (21.34, 2.36)` |
| Curva do Esgoto | `LocalTorre (4) (-27.65, -36.75)` |
| Fliperama e curva norte | `LocalTorre (6) (77.80, 39.70)` e `LocalTorre (7) (106.74, 40.21)` |
| Prefeitura | `LocalTorre (3) (105.84, -51.01)` |

### Ondas

As 20 ondas personalizadas preservam as 631 entradas expandidas, na mesma ordem, com os mesmos tipos, intervalos individuais e preparação configurada de 30 segundos. Dos 631 inimigos, 390 usam a Ponte e 241 usam o Esgoto. A distribuição considera grupos inteiros quando possível. O horário de chegada à base varia com a velocidade e o comprimento da rota. Modificadores de partida continuam sob controle de `HordeManager`.

| Onda | Ponte | Esgoto | Onda | Ponte | Esgoto |
| --- | ---: | ---: | --- | ---: | ---: |
| 1 | 12 | 0 | 11 | 25 | 15 |
| 2 | 17 | 0 | 12 | 18 | 12 |
| 3 | 14 | 3 | 13 | 11 | 7 |
| 4 | 15 | 4 | 14 | 29 | 21 |
| 5 | 23 | 7 | 15 | 19 | 15 |
| 6 | 15 | 5 | 16 | 28 | 22 |
| 7 | 14 | 6 | 17 | 17 | 15 |
| 8 | 20 | 10 | 18 | 4 | 4 |
| 9 | 23 | 12 | 19 | 15 | 15 |
| 10 | 6 | 3 | 20 | 65 | 65 |

## Fim de tarde

![Pôr do sol na margem leste do canal](solana/entardecer.jpg)

| Luz anterior | Sol baixo a oeste |
| --- | --- |
| ![Ponte antes do ajuste](solana/ponte-luz-anterior.jpg) | ![Ponte com a luz de fim de tarde](solana/ponte-sol.jpg) |

O sol fica a 16,8° de elevação, alinhado ao céu e ao reflexo do canal. A névoa ganha tons de damasco em contraluz. No sentido oposto, a serra e o centro ficam azul-violeta. O perfil local reduz a vinheta e preserva os amarelos claros. Na câmera de construção a 201 unidades de altura, o shader dispensa o brilho de contraluz e a névoa direcional para manter as duas trilhas legíveis.

| Vista para a cidade | Avenida do Aurora |
| --- | --- |
| ![Canal e fachadas](solana/canal-sol.jpg) | ![Posto e cinema](solana/cinema-sol.jpg) |

Estas cinco imagens comparam a luz na própria Unity com pós-processamento em 1376 × 576. O primeiro bloco da página reúne as imagens da revisão dos recuos.

## Custo da cena

Com a urbanização, `Mapa` e `Solana` somam **360 MeshRenderers ativos e 952.095 triângulos** antes do descarte por câmera. A etapa do vale somava 914.284. A diferença de 37.811 triângulos inclui os novos canteiros e a cobertura vegetal. As medições das duas câmeras estão na seção de desempenho da urbanização.

### Histórico da limpeza anterior à reforma das ruas

O inventário compara o distrito já remodelado com o mesmo distrito após a limpeza. Os valores abrangem os objetos de `Mapa` e `Solana` antes do descarte por câmera. As dependências abrangem a cena inteira.

| Métrica | Antes | Depois |
| --- | ---: | ---: |
| Objetos nas duas hierarquias | 1.092 | 768 |
| MeshRenderers ativos | 653 | 365 |
| Triângulos dessas malhas | 782.146 | 752.344 |
| MeshRenderers antigos ocultos sob `Mapa` | 167 | 0 |
| Malhas de asfalto visíveis | 310 | 22 |
| Terrenos com colisor | 5 | 1 |
| Instâncias de árvore ocultas no terreno | 3.061 | 0 |
| Dependências retornadas por `AssetDatabase.GetDependencies` | 630 | 457 |

- Naquela etapa, [Leito.asset](../../Assets/Mapas/Solana/Leito.asset) mantinha as alturas originais e o limite externo usava seis quadriláteros sem colisão. Ambos foram remodelados na revisão do vale.
- [Vias.asset](../../Assets/Mapas/Solana/Vias.asset) reúne o asfalto em setores de 64 unidades e a extensão do horizonte. Foram retirados 19 trechos visuais além do túnel ou do limite sul, 14 cópias sobrepostas e 15 objetos de colisão de vias duplicados ou fora do perímetro. Sete peças receberam ajustes nas emendas. Os colisores de jogo com a etiqueta `Path` continuam separados da malha visual.
- O pórtico tem volumes para cada pilar e para o letreiro. O poste duplicado e o cabo sem destino saíram da cena. Os 51 vãos e seus componentes de cabo foram removidos na revisão de iluminação.
- As contagens de objetos e triângulos medem o conteúdo carregado. O ganho em tempo de quadro depende da plataforma e do campo de visão. O erro de importação da fonte `Fraunces_72pt_SuperSoft-Regular SDF.asset`, que já tinha marcadores de conflito no repositório, limita a interpretação da contagem de dependências.

## Edição

![Chegada à Prefeitura](solana/prefeitura.jpg)

- **Geometria** — [Solana.blend](../../Tools/Blender/Solana.blend) tem 94 malhas visuais e cinco malhas auxiliares de colisão. A coleção `Canal` reúne a rampa `44 Arroyo` e os resíduos e plantas de margem de `45 Residuos`. A coleção `Centro` reúne os grupos 01 e 20 a 36. A coleção `Quarteiroes` guarda os 26 lotes do grupo 40 e os oito escritórios do grupo 41. As peças de cada objeto podem ser selecionadas com `L` no modo de edição. Em visualização sólida, use a cor de atributo. O atributo `Tinta` guarda cor por canto da face. O alfa regula o brilho no shader da Unity. Zero corresponde ao brilho máximo e um desativa a emissão.
- **Exportação** — Mantenha origens, escala e nomes dos objetos. Use [ExportarSolana.py](../../Tools/Blender/ExportarSolana.py) no Blender em modo background. O script retira apenas quadriláteros de caixas inteiramente cobertos por outro sólido do mesmo objeto. A exportação da revisão arquitetônica suprimiu 12.382 faces e preservou o arquivo de autoria. O conjunto inclui a coleção `Colisores`, e gera [Solana.fbx](../../Assets/Mapas/Solana/Solana.fbx) com eixos `-Z Forward` e `Y Up`, escala `FBX Units Scale`, cores `sRGB` e animação desativada. Preserve o arquivo `.meta`. Na instância de `Solana`, os três guias usam `Guias` na camada `Trilhas`, `08 Serra` e `08 Encosta` usam `Serra`, `02 Viaduto do Sol` e `44 Arroyo` usam `Canal` e os demais grupos visíveis usam `Cores`. Os grupos de colisão originais de Sunset, Pacific e Tratamento ficam desativados na cena após a separação.
- **Física** — A raiz `Mapa` conserva a Prefeitura de jogo, as ruas, o relevo e os oito pontos de construção. Em `Solana`, os antigos grupos de colisão do bairro e da arquitetura deram lugar a volumes sob os prédios, equipamentos, pórticos e alambrados correspondentes. Os quatro reservatórios têm colisores individuais. `COL Viaduto` e `COL Arroyo` continuam no Distrito para os comandos da ponte e do rio.
- **Ruas.** [Vias.asset](../../Assets/Mapas/Solana/Vias.asset) contém 15 setores urbanos atualizados, um setor alinhado ao viaduto e seis setores refeitos no parque, a extensão do horizonte, sete malhas de colisão dos passeios e sete da estrada. Os objetos `Passeio` usam a etiqueta `Local`. Na mata e no viaduto os colisores `Path` usam submalhas próprias dos setores `Asfalto`. O material `ViasUrbanas` usa a componente X de UV0 para distinguir asfalto (0), calçada (1) e pintura ou acabamento (2). Ao alterar os cruzamentos, mantenha os rebaixos alinhados ao piso físico e atualize as sombras.
- **Trilhas.** As malhas `Guia Ponte` e `Guia Esgoto` exibem as rotas. A sinalização da base usa a peça `Guia da base`. Se alterar pontos, altura do canal ou a malha de navegação, atualize o desenho estático. Confira o cruzamento no modo de construção com inimigos passando nos dois níveis.
- **Iluminação.** [Bairro.shader](../../Assets/Mapas/Solana/Bairro.shader) trata cores por vértice, texturas reaproveitadas, pavimento e margens. [Pacifico.shader](../../Assets/Mapas/Solana/Pacifico.shader) desenha o céu. Mantenha a direção solar de `Pacifico.mat` alinhada ao inverso do eixo frontal da luz direcional. `FimDeTarde.asset` reúne bloom e ajustes de cor locais. Os materiais antigos fora de Solana e o perfil global do URP foram preservados.
- **Sombras do pôr do sol.** [Comparativo interativo](solana/luz/index.html) · [Parâmetros, medições e manutenção](solana/luz/README.md). Em `CenaMapaNOVO`, `SolPoente.cs` conserva a profundidade do bairro na direção do sol. `LuzSolana.hlsl` combina as sombras da cidade com as das unidades móveis. A projeção alcança telhados e fachadas também na construção. A oclusão próxima sai a partir de Y = 70. O perfil local mantém o controle do bloom e dos reflexos de lente.
- **Rio e leito.** [Rio.mat](../../Assets/Mapas/Solana/Rio.mat) controla correnteza, ondulação e sedimentos. Depois de editar [Leito.asset](../../Assets/Mapas/Solana/Leito.asset), a altura da água ou `COL Arroyo`, abra a cena fora do Play Mode e use `Tools > ExoBeast > Solana > Atualizar profundidade do rio`. [SolanaRio.cs](../../Assets/Editor/Solana/SolanaRio.cs) grava [Fundo.png](../../Assets/Mapas/Solana/Fundo.png) em RGB linear, 384 × 2.048. O vermelho codifica a profundidade de 0 a 4,5 m. Verde e azul guardam a direção da corrente no plano XZ. Cada texel cobre 25 cm por lado. Se reposicionar a ponte, ajuste também o reflexo e o intervalo de sombra em `Rio.shader`. Confira os atalhos por baixo da ponte antes de recalcular a navegação.
- **Sombras do piso.** Se mudar o sol ou a geometria, abra a cena fora do Play Mode e use `Tools > ExoBeast > Solana > Atualizar sombras do piso`. [SolanaShadows.cs](../../Assets/Editor/Solana/SolanaShadows.cs) projeta as malhas estáticas de `Mapa` e `Solana` em `Sombras.png`. O canal vermelho suaviza o contato e o verde representa a sombra distante. A projeção cobre 400 × 400 unidades em torno da origem e assume piso perto de Y = 20. A camada de trilhas fica de fora. Sombras de unidades móveis continuam dependendo do alcance configurado no URP.
- **Interface e rede.** O painel de anúncio lista as rotas e o contador de construção usa o mesmo material de texto. [HordeManager.cs](../../Assets/CoreScripts/Managers/HordeManager.cs) recebeu a acentuação dos títulos de preparação. [EnemyPoolManager.cs](../../Assets/CoreScripts/Enemy/EnemyPoolManager.cs) mantém o objeto de rede inativo na fila após `Despawn(false)`. Tentar mudar o pai após a remoção da rede provocava `SpawnStateException` no host.

## Validações anteriores à reforma do vale em 12 de dezembro de 2026

| Verificação | Resultado |
| --- | --- |
| Comparação dos dados da cena | Tipos, sequência e tempos conferidos nas 20 ondas. Mantidos os três identificadores de rede da cena. |
| Navegação | A triangulação permaneceu igual, com precisão de 0,01 unidade. Todos os trechos retornaram `PathComplete`. Apenas os dois pontos de chegada mudaram. Na primeira simulação nove agentes se acumularam na borda da Prefeitura. A Ponte termina agora em X = 114,40 e o Esgoto em X = 112,31, ambos em Z = −75,15, dentro da malha. |
| Ocupação | Nos 87.576 raios verticais com passo de uma unidade, foram preservadas as 5.520 amostras originais de `Path`. Mais 66 ficaram livres, incluindo 23 na revisão dos recuos. As amostras que atingem `Local` passaram de 76.274 para 73.030 na limpeza, para 73.196 na primeira reforma das ruas, para 73.472 com os recuos e para 73.016 com a nova ponte e rampa, considerando também o cenário além da área de construção. O raio sobre o centro da claraboia alcançou a cobertura em Y = 34,91. |
| Calçadas | Em Edit Mode, uma cápsula de 1 m de diâmetro e 2,40 m de altura ficou livre em 4.100 posições distintas dentro do perímetro jogável. O teste amostrou duas linhas por trecho, a 0,68 e 1,84 m da guia nas retas. Inclui a curva da Video 99 e os arredores do Arcade. Em 22 pontos a superfície de apoio era a plataforma e em um era o terreno na borda da plataforma. O teste não simula a construção de uma torre ou movimento contínuo. |
| Canal e viaduto | Os 17.304 raios sobre a pista e os passeios encontraram piso. Todas as 1.140 amostras do centro da rampa e suas faixas laterais encontraram malha de navegação e piso, com diferença vertical de 0,08 a 0,40 m. A comparação com a revisão anterior preservou as 5.586 amostras de `Path`, os percursos, os identificadores de rede e as ondas. |
| Host local após a troca da ponte | Teste com Ayame a partir da preparação da onda 3, a 4× durante a travessia. Passaram 14 + 3 unidades na onda 3 e 15 + 4 na 4. Em 508 amostras das duas ondas com inimigos ativos, todos os agentes consultados estavam no NavMesh. O teste chegou ao início da onda 5. As oito plataformas passaram na verificação de posicionamento. [Sobre a ponte](solana/onda-ponte.jpg) · [No canal](solana/onda-canal.jpg) · [Na rampa](solana/onda-rampa.jpg) |
| Corredores | Uma cápsula de raio 0,45 em 3.355 posições projetadas na malha de navegação dos dois caminhos não tocou nenhum dos 144 colisores ativos de Solana. A amostra usa o eixo da rota, sem simular empurrões de outras unidades. |
| Interferências | O teste no Blender cruzou superfícies entre os grupos dos edifícios e os demais grupos visuais, as malhas remanescentes da cena e 51 trechos aproximados de fiação. A repetição após a reforma não apontou cruzamentos da quadra, dos carros e do ônibus com as fachadas. Há contatos de postes, canteiros e palmeiras com o pavimento e na junção do asfalto com a ponte. A verificação não cobre peças internas da mesma malha, objetos móveis nem todas as variações de câmera. |
| Host local antes da revisão dos recuos | Entrada via `NetworkBootstrap`, menu e host de teste em loopback com Ayame. O teste avançou diretamente à preparação da onda 3, acelerou a simulação e acompanhou a terceira e a quarta ondas até não haver agentes ativos em cada uma. Os 14 agentes da Ponte e as 3 aranhas do Esgoto ficaram no NavMesh. Na onda seguinte, os 15 agentes da Ponte e os quatro do Esgoto também estavam no NavMesh. O arquivo de progresso do jogador manteve o mesmo SHA-256. A exceção do pool não voltou a ocorrer. |
| Câmeras e construção | A câmera normal esconde os guias. Na construção, os oito centros de plataforma passaram no teste de raio, limites e `GridPlacement.IsPlacementValid` com a seleção de teste. |
| Arte | O editor resolveu todas as malhas e shaders do novo modelo. As capturas anteriores à reforma do vale usam câmeras de inspeção da própria Unity, sem HUD. |

### Observações de teste

A captura contínua anterior saturou o orçamento de memória não local do Direct3D 12. A cena foi recuperada e as capturas posteriores foram limitadas a pequenos lotes. A verificação de luz e geometria não substitui um teste prolongado em build.

Na primeira entrada em host local pelo atalho de teste houve divisão por zero na lista de resoluções do menu e acesso prematuro ao serviço de membros do lobby. Ao encerrar essa sessão, `SpiderWebDebuffPlayer.OnDestroy` tentou alterar uma variável de rede. A segunda rodada inicializou o lobby antes de carregar o mapa. Nas verificações das novas ruas e da troca da ponte voltaram a ocorrer a divisão por zero no menu e a exceção de rede ao sair do Play Mode. Essas duas falhas permanecem abertas. O fluxo completo com EOS ainda precisa de validação.

### Pontos para a próxima rodada de testes

1. Completar uma partida sem avançar ondas e avaliar o equilíbrio da divisão, em especial a chegada de 65 inimigos por rota na onda 20.
2. Testar compras, reposicionamento, armadilhas, colisão junto às fachadas e visibilidade com efeitos de combate ativos. Conferir HUD em proporções diferentes de 16∶9.
3. Repetir a seleção por `CenaSeleçao` com host e cliente via EOS, verificar sincronização da defesa, vitória, derrota e reprodução única de áudio de cada evento.
4. Medir CPU, GPU e memória no build alvo com o Profiler. A parte visível do FBX soma 1.278.228 vértices e 636.985 triângulos em 94 malhas antes do descarte pela câmera. As copas, as fachadas e as sombras merecem atenção na câmera aérea.
