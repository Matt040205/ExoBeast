# Solana · revisão de arquitetura

[Distrito da Ponte](Ponte.md) · [CenaMapaNOVO](../../Assets/Cenas/CenaMapaNOVO.unity) · [Blender](../../Tools/Blender/Solana.blend) · [FBX](../../Assets/Mapas/Solana/Solana.fbx) · [Inventário das 99 malhas](solana/arquitetura/distrito.csv)

**13 de dezembro de 2026** · Unity 6000.3.10f1, URP, DX12 e Blender 5.2. A unidade de revisão foi o modelo do distrito ou a variante de lote. Os 61 grupos principais incluem o viaduto, os portais, o letreiro na encosta, a quadra e o horizonte. O horizonte reúne 41 torres dentro de uma malha. Há ainda 40 construções em setores gerados e três grupos de sinalização e transporte. Esses números descrevem hierarquias diferentes e não devem ser somados como prédios independentes.

![Centro e arredores em Play Mode](solana/arquitetura/geral.jpg)

## Ajustes de fachada após a revisão dos telhados

A correção de 13 de dezembro de 2026 foi feita nos vértices de cinco malhas do [Blender](../../Tools/Blender/Solana.blend). Os nomes dos objetos, os pivôs, as cores por canto, os materiais e a topologia de origem foram preservados. O [FBX](../../Assets/Mapas/Solana/Solana.fbx) foi exportado após reabrir o arquivo e as [sombras do piso](../../Assets/Mapas/Solana/Sombras.png) foram recalculadas.

| Modelo em Solana/Distrito | Ajuste verificado |
| --- | --- |
| 20 Villa Alameda | A trepadeira da direita passou para a sacada, com ganchos no guarda-corpo. As três jardineiras das janelas receberam apoios ajustados e ramos mais curtos. A folga vertical mínima calculada sobre o perfil das telhas é de 16 cm. |
| 21 Casa Mariposa | Redimensionei e alinhei as duas janelas superiores, incluindo venezianas, vidros, molduras e peitoris. A janela à esquerda ficou acima da água inclinada do telhado da garagem. |
| 23 Pacific Villas | Reassentei três janelas por piso na lateral, compensando o recuo do andar superior. Reposicionei as floreiras e os suportes associados. A trepadeira fica no centro da sacada e os três algarismos de 841 ficam entre o batente e a janela. |
| 24 Cinema Aurora | Ajustei MOVIES ao espaço livre das duas laterais da marquise, preservando a leitura do M e do S. |
| 01 Prefeitura | O remate de cada uma das quatro bandeiras fica 24,5 cm acima do friso. Os losangos têm relevo mais baixo e ficam afastados das pilastras. |

[Comparação das cinco fachadas](solana/arquitetura/fachadas.jpg) · [Detalhes dos encaixes](solana/arquitetura/encaixes.jpg)

Foram capturados 28 pares no mesmo enquadramento, 12 vistas complementares e 29 vistas com a câmera principal reposicionada em Play Mode local. Após reabrir a cena e sair do teste, o arquivo da cena e o .meta do modelo continuaram idênticos aos iniciais. As 498 referências, os 1.352 nós de Mapa e Solana e os 585 colisores ativos foram preservados. O NavMesh manteve 8.562 vértices e 11.274 índices. O teste usou um arquivo separado e o progresso original ficou intacto. Os 952 renderizadores de malha ativos mantiveram suas referências. A exportação eliminou 40 faces internas adicionais, reduzindo o total de 3.279.242 para 3.279.162 triângulos ativos. A validação foi feita no editor, sem testar o executável.

As imagens das seções seguintes registram as etapas anteriores à correção das fachadas.

## Correção dos telhados residenciais

A metade direita de várias paredes triangulares sob as telhas exibia o interior da cobertura. Em nove telhados, as duas metades da parede tinham orientações opostas. Uma das inclinações do telhado também estava invertida. Havia frestas entre os arremates e a parede. Na ala lateral de Pacific Villas faltava uma das inclinações.

Reconstruí dez coberturas fechadas no [modelo de origem](../../Tools/Blender/Solana.blend), duas em Villa Alameda, três na Casa Mariposa, três em Sunset Court e duas em Pacific Villas. As vinte paredes triangulares de frente e fundos têm faces voltadas para fora. Quatro coberturas menores ganharam espessura. Fechei as extremidades das telhas e cumeeiras e completei o lado ausente em Pacific Villas, preservando a chaminé. O acabamento usa as cores e o material existentes. Os 40 lotes gerados dos arredores foram revistos em vistas aéreas. As 30 casas desses lotes usam telhados de quatro águas e ficaram intactas.

[Frentes e lateral](solana/arquitetura/telhados.jpg) · [Beirais e fundos](solana/arquitetura/beirais.jpg) · [Câmera do jogo](solana/arquitetura/telhados-jogo.jpg)

![Comparação das quatro casas](solana/arquitetura/telhados.jpg)

Após reabrir o Blender, conferi o pareamento de todas as arestas nos dez volumes e a orientação das duas faces triangulares de cada um. As outras 95 malhas mantiveram os dados originais desta etapa. Reexportei o [FBX](../../Assets/Mapas/Solana/Solana.fbx), reabri a cena e atualizei as [sombras do piso](../../Assets/Mapas/Solana/Sombras.png). A revisão acrescentou 5.950 triângulos ativos em Mapa e Solana, de 3.273.292 para 3.279.242 (+0,18%). O arquivo da cena, o identificador de importação, as 498 referências, os 585 colisores e as transformações permaneceram iguais.

A comparação inclui 38 enquadramentos equivalentes e oito vistas adicionais com a câmera principal reposicionada em Play Mode local. O arquivo de progresso permaneceu intacto. As imagens da revisão geral abaixo registram a etapa anterior ao reparo dos telhados.

## Antes e depois da revisão geral

A coluna da esquerda mostra o estado anterior. A direita mostra a revisão no mesmo enquadramento. [Fachadas](solana/arquitetura/detalhes.jpg) · [Casas](solana/arquitetura/casas.jpg) · [Comércio e placas](solana/arquitetura/comercio.jpg) · [Arredores](solana/arquitetura/vale.jpg) · [Calçada da Mariposa](solana/arquitetura/plantio.jpg) · [Vista da entrada](solana/arquitetura/base.jpg) · [Cinema e terminal](solana/arquitetura/centro2.jpg)

![Villa Alameda, uma casa dos arredores e a parada da linha 06 com a câmera do jogo](solana/arquitetura/jogo.jpg)

## Origem e manutenção

| Camada | O que editar e como conferir |
| --- | --- |
| Autoria do distrito | `Tools/Blender/Solana.blend` contém 99 malhas, incluindo cinco de colisão e três guias. Não encontrei o gerador original do lote no projeto nem scripts internos no arquivo. A fonte editável disponível é a malha. Foram alterados 56 dos 61 grupos, além de 19 e 43. Os outros 41 objetos do arquivo mantiveram vértices, faces, arestas, normais e cores. |
| Exportação | [ExportarSolana.py](../../Tools/Blender/ExportarSolana.py) usa unidades FBX, -Z para frente, Y para cima, cor sRGB e nenhuma animação. A última execução suprimiu 12.422 faces cobertas na cópia de exportação. Reabrir o Blender reproduziu os vértices, os índices de canto, os tamanhos das faces e as cores das 58 revisões. Preserve nomes, origens e o [.meta](../../Assets/Mapas/Solana/Solana.fbx.meta). |
| Unity | `Solana/Distrito` é uma instância vinculada ao modelo. A escala de importação é 1. A cena mantém materiais e substituições por objeto. O viaduto usa [RiverDrive.solanavia](../../Assets/Mapas/Solana/RiverDrive.solanavia). Os grupos 18, 19 e 43 originais ficam desativados e têm elementos em `Solana/Mobiliário urbano`. A quadra usa uma base separada. [PecasSolana.cs](../../Assets/Editor/Solana/PecasSolana.cs) extrai as peças e mantém os pivôs individuais. Os bancos, terminais e demais móveis continuam independentes. |
| Arredores | [Arredores.solanavale](../../Assets/Mapas/Solana/Arredores.solanavale) fornece classe, medidas, posição, pisos, entrada e semente para [ValeSolana.cs](../../Assets/Editor/Solana/ValeSolana.cs), versão 21. A função `Building` gera 30 casas A, oito edifícios B e dois escritórios C, distribuídos por sete dos 55 setores. A planta, as sementes e as posições ficaram intactas. |
| Vegetação de calçada | [MargensEBosque.solanaverde](../../Assets/Mapas/Solana/MargensEBosque.solanaverde) guarda o plantio em coordenadas do mundo. Na Casa Mariposa, 20 pontos voltaram para a primeira floreira ao zerar o deslocamento de −2,96 m do setor `Canteiros 1`. Outros dez pontos foram deslocados −3,30 m em Z na fonte para acompanhar a segunda floreira. O coqueiro e a floreira permanecem nas posições manuais. O setor ainda é compartilhado. Ao mudar uma floreira, atualize só o plantio correspondente. |

Para reexportar, execute na raiz do projeto com Blender 5.2. No Unity, espere a importação, abra a cena e use **Tools → ExoBeast → Solana → Atualizar sombras do piso** após mudanças de silhueta.

```powershell
blender -b --factory-startup --disable-autoexec Tools/Blender/Solana.blend --python-exit-code 1 --python Tools/Blender/ExportarSolana.py
```

## Acabamento

- **Geometria** · O piloto usou Casa Mariposa, Cinema Aurora e Vista Palms. Na revisão completa, 54 faces duplicadas saíram das luminárias e suportes, e 74 faces internas saíram de junções específicas. Houve 1.356 ajustes locais de profundidade em superfícies de cores diferentes. O número inclui situações de risco e não mede quantas cintilavam no jogo. Não houve soldagem ou recálculo global de normais. Permanecem contatos entre sólidos, planos abertos, molduras aplicadas e encaixes ocultos.
- **Vegetação** · Seis modelos receberam 57 conjuntos com recipientes, terra, folhas dobradas, flores e sete trepadeiras pendentes. As casas distantes usam folhas e flores mais simples. A folhagem arquitetônica é estática, opaca e usa cores por canto. O vento da vegetação externa permanece separado. A solução evita deslocar vasos, grades ou paredes.
- **Materiais** · As malhas arquitetônicas editadas usam sombreamento plano e não dependem de UVs. O atributo `Tinta` segue para [Cores](../../Assets/Mapas/Solana/Cores.mat) e [Bairro.shader](../../Assets/Mapas/Solana/Bairro.shader). O alfa regula o brilho. Reduzi localmente o excesso em bordas das placas e na marquise. Mantive o shader, a iluminação, o pós-processamento e os materiais compartilhados. Vidros, esquadrias e madeira mantêm o tratamento estilizado por cor.
- **Textos** · Mantive os nomes principais. Refiz as duas mensagens de vitrine de cada um dos 26 lotes comerciais, com texto em inglês. Dezesseis expositores receberam objetos ligados à atividade da loja. A placa da parada do Sunset Court agora diz BUS nos dois sentidos. A indicação do terminal da Prefeitura já estava correta. As letras são parte da malha, independentes das fontes da interface.

## Validação

| Verificação | Resultado |
| --- | --- |
| Documento salvo e reaberto | Na comparação com a cena aberta no início, a única diferença serializada é o Z do setor de forração. As alterações manuais abertas no início foram salvas. Os 1.352 nós de Mapa e Solana mantiveram caminhos, componentes, rotações, escalas e materiais. |
| Reimportação | 498 identificadores do FBX preservados. Distrito conectado. 952 renderizadores de malha ativos e nenhuma malha ativa ausente. Uma segunda importação e reabertura repetiram referências, malhas, lista de colisores e arquivo da cena. |
| Malhas | A análise dos 63 grupos de origem selecionados não encontrou duplicatas exatas de mesma orientação, normais nulas ou faces invertidas nas caixas reconhecidas. Nove pares de faces opostas na fonte são contatos de peças distintas. A checagem não classifica toda interseção parcial como defeito. A geração dos 40 lotes passou de 2.702 para zero triângulos contrários às normais e terminou sem triângulos degenerados. |
| Gameplay | Os 585 colisores ativos mantiveram limites, tipos, camadas, tags e estado de gatilho. A triangulação do NavMesh manteve 8.562 vértices e 11.274 índices. Host local em Play Mode com arquivo de teste separado e verificação do save normal sem mudanças. |
| Custo | Em Mapa e Solana, 3.121.595 → 3.279.162 triângulos ativos, acréscimo de 157.567 ou 5,05% com os telhados e as fachadas. A soma inclui objetos fora do campo da câmera e conta cada instância. Não houve medição de FPS. |

A conferência combinou quatro ângulos isolados, detalhes, vistas instaladas e a câmera principal em Play Mode. O isolamento foi feito por objeto do distrito ou por lote reconstruído com a mesma semente. Para as 41 torres, o isolamento é do grupo 07, com vistas específicas de cada volume. Algumas vistas incluem postes e árvores em primeiro plano. Há ângulos complementares apenas do resultado final. A câmera foi posicionada para a inspeção, inclusive em áreas cenográficas fora das rotas jogáveis.

**Limites** · Sem teste do executável, partida completa, multiplayer remoto, percurso exaustivo a pé ou todas as condições de câmera e luz. A revisão não garante ausência de cintilação em qualquer distância. O editor continua avisando sobre conflito preexistente em `Fraunces_72pt_SuperSoft-Regular SDF.asset` da interface. Esse arquivo permaneceu intacto.

## Registro por modelo

As contagens são da fonte anterior à remoção de faces ocultas na exportação. As variantes dos arredores vêm em tabela separada.

| Grupo do arquivo | Faces antes → depois | Intervenção |
| --- | ---: | --- |
| 01 Prefeitura | 3.086 → 3.086 | Encontros dos frisos e painéis da torre e da fachada. |
| 02 Viaduto do Sol | 9.140 → 9.140 | Ponte e arcos mantidos. A instância usa RiverDrive.solanavia. |
| 03 Drive In | 1.034 → 1.034 | Portais e placas das rotas mantidos. O nome do grupo é histórico. |
| 07 Downtown | 5.285 → 5.285 | 41 torres em uma malha de horizonte. Ajuste das faixas nas fachadas. |
| 08 Solana Hills | 214 → 214 | Letras e estrutura no morro preservadas. A leitura é pela frente. |
| 17 Griffith | 305 → 305 | Arremates da entrada e suporte do letreiro WEST TUNNEL. |
| 18 Pacific Transit | 5.656 → 5.656 | Três abrigos conferidos em ambos os sentidos. Mantidos terminal, bancos e overrides. |
| 19 Downtown Details | 2.494 → 2.494 | Frisos das placas viárias com brilho reduzido. A cena utiliza as peças separadas. |
| 20 Villa Alameda | 8.355 → 25.894 | Retornos do guarda-corpo, apoio e folhagem na varanda. 10 floreiras. |
| 21 Casa Mariposa | 6.900 → 18.290 | Encontro das alas, fechamento da cobertura, arco, alpendre e guarda-corpo lateral. 7 floreiras. |
| 22 Sunset Court | 6.865 → 23.693 | Empenas laterais rebaixadas e quatro conjuntos de janelas liberados. 9 floreiras. |
| 23 Pacific Villas | 11.602 → 43.560 | Sete conjuntos de janela e encontros das paredes laterais. Apoios da varanda. 20 floreiras. |
| 24 Cinema Aurora | 5.003 → 5.075 | Pilares atrás de AURORA, arandelas, cartazes, bilheteria e marquise. |
| 25 Vista Palms | 12.436 → 25.188 | Vinte postes reduzidos à altura do guarda-corpo e suportes duplicados removidos. 10 floreiras. |
| 26 Stardust | 2.762 → 3.636 | Fundo de contraste, moldura e sustentação de STARDUST. 1 floreiras. |
| 27 Sunset Swim | 7.927 → 7.927 | Remates do clube e separação de superfícies. Cobertura curva mantida. |
| 28 Riviera Video | 5.428 → 5.426 | Separação dos frisos e painéis da loja e remoção de faces internas. |
| 29 Soda | 1.906 → 1.906 | Separação dos detalhes da fachada e do balcão. Nome e listras mantidos. |
| 30 Tapes | 1.384 → 1.384 | Arremates dos painéis e da fachada. Nome e toldos mantidos. |
| 31 Mirage Motel | 9.797 → 9.797 | Encontros de elementos da fachada. Letreiros MIRAGE e LOBBY mantidos. |
| 32 Star Arcade | 2.678 → 2.678 | Ajuste localizado de duas faces. Neon e vãos preservados. |
| 33 Octane | 2.363 → 2.361 | Separação dos acabamentos e remoção de duas faces internas. |
| 34 Aqua 06 | 1.524 → 1.524 | Encontros das molduras e frisos da entrada AQUA 06. |
| 35 Reservatorio 01 | 1.458 → 1.494 | Duas placas com frisos. Degraus de escada com espessura reduzida. |
| 35 Reservatorio 02 | 1.516 → 1.552 | Duas placas com frisos. Separação das faces junto à escada. |
| 35 Reservatorio 03 | 1.552 → 1.588 | Duas placas com frisos. Degraus de escada com espessura reduzida. |
| 35 Reservatorio 04 | 1.490 → 1.526 | Duas placas com frisos. Degraus de escada com espessura reduzida. |
| 36 Torre Pacific | 1.062 → 1.062 | Tanque elevado, apoios e faixa PACIFIC mantidos. |
| 40 00 Laundry | 2.284 → 2.437 | Letreiro e vitrines com WASH e DRY. Expositores temáticos. Suportes da placa superior. |
| 40 01 Carlos | 1.698 → 1.894 | Letreiro e vitrines com OPEN e SALE. |
| 40 02 Downtown | 2.330 → 2.586 | Letreiro e vitrines com OPEN e 24 HRS. |
| 40 03 Bayside | 1.592 → 1.800 | Letreiro e vitrines com OPEN e SALE. Suportes da placa superior. |
| 40 04 Lotus | 2.563 → 2.819 | Letreiro e vitrines com OPEN e 24 HRS. |
| 40 05 Kings | 1.719 → 1.915 | Letreiro e vitrines com OPEN e SALE. |
| 40 06 Photo Lab | 2.098 → 2.295 | Letreiro e vitrines com FILM e PRINTS. Expositores temáticos. Suportes da placa superior. |
| 40 07 Vista | 2.564 → 2.760 | Letreiro e vitrines com OPEN e SALE. |
| 40 08 Blue Bay | 1.629 → 1.885 | Letreiro e vitrines com OPEN e 24 HRS. |
| 40 09 Oceana | 2.757 → 2.965 | Letreiro e vitrines com OPEN e SALE. Suportes da placa superior. |
| 40 10 Coffee | 1.877 → 2.329 | Letreiro e vitrines com COFFEE e BREW. Expositores temáticos. |
| 40 11 Radio 98 | 2.018 → 2.301 | Letreiro e vitrines com FM 98 e ON AIR. Expositores temáticos. |
| 40 12 Music | 1.878 → 1.904 | Letreiro e vitrines com VINYL e TAPES. Expositores temáticos. Suportes da placa superior. |
| 40 13 Beach | 1.356 → 1.552 | Letreiro e vitrines com OPEN e SALE. |
| 40 14 Cafe Luna | 2.352 → 2.694 | Letreiro e vitrines com COFFEE e CAFE. Expositores temáticos. |
| 40 15 Royal | 1.967 → 2.175 | Letreiro e vitrines com OPEN e SALE. Suportes da placa superior. |
| 40 16 Dreams | 1.964 → 2.220 | Letreiro e vitrines com OPEN e 24 HRS. |
| 40 17 Studio 7 | 2.763 → 3.216 | Letreiro e vitrines com STUDIO e OPEN. Expositores temáticos. |
| 40 18 Mesa | 1.647 → 1.915 | Letreiro e vitrines com OPEN e 24 HRS. Suportes da placa superior. |
| 40 19 Paloma | 2.592 → 2.788 | Letreiro e vitrines com OPEN e SALE. |
| 40 20 Pacific | 2.207 → 2.463 | Letreiro e vitrines com OPEN e 24 HRS. |
| 40 21 Vista Sur | 2.391 → 2.599 | Letreiro e vitrines com OPEN e SALE. Suportes da placa superior. |
| 40 22 Tires | 2.026 → 2.173 | Letreiro e vitrines com TIRES e AUTO. Expositores temáticos. |
| 40 23 Patio | 1.930 → 2.126 | Letreiro e vitrines com OPEN e SALE. |
| 40 24 Peach | 2.432 → 2.700 | Letreiro e vitrines com OPEN e 24 HRS. Suportes da placa superior. |
| 40 25 Plaza | 2.132 → 2.328 | Letreiro e vitrines com OPEN e SALE. |
| 41 00 Offices | 1.048 → 1.174 | Quatro acessos com marquise, luz e apoio. Encontros de caixilhos e frisos. |
| 41 01 Offices | 1.312 → 1.438 | Quatro acessos com marquise, luz e apoio. Encontros de caixilhos e frisos. |
| 41 02 Offices | 1.260 → 1.388 | Quatro acessos com marquise, luz e apoio. Encontros de caixilhos e frisos. |
| 41 03 Offices | 1.244 → 1.370 | Quatro acessos com marquise, luz e apoio. Encontros de caixilhos e frisos. |
| 41 04 Offices | 1.208 → 1.336 | Quatro acessos com marquise, luz e apoio. Encontros de caixilhos e frisos. |
| 41 05 Offices | 1.460 → 1.586 | Quatro acessos com marquise, luz e apoio. Encontros de caixilhos e frisos. |
| 41 06 Offices | 972 → 1.098 | Quatro acessos com marquise, luz e apoio. Encontros de caixilhos e frisos. |
| 41 07 Offices | 1.508 → 1.634 | Quatro acessos com marquise, luz e apoio. Encontros de caixilhos e frisos. |
| 42 Pacific Park | 6.701 → 6.701 | Piso, cercamento, aros e placas mantidos. Bancos e refletores independentes. |
| 43 Pacific Line 06 | 3.717 → 4.101 | A antiga indicação METRO passou a BUS nas duas faces da placa. Ônibus e banco preservados. |

## Registro dos 40 lotes gerados

P00 a P39 seguem as linhas A, B e C da planta em ordem de arquivo. Cada lote foi reconstruído isoladamente. A conferência instalada usou os setores importados. Todos passaram no teste final de orientação dos triângulos.

| Lote | Fachada e posição | Triângulos antes → depois | Inversões antes → depois |
| --- | --- | ---: | ---: |
| P00 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 15 × 11 m, 1 pav. em X 76.5, Z 117.5. | 802 → 1.258 | 71 → 0 |
| P01 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 11 × 10 m, 1 pav. em X 95.5, Z 117. | 654 → 938 | 51 → 0 |
| P02 · Edifício com sacadas B | Sacadas, retornos das grades, toldo e cobertura. Lote de 14 × 12 m, 5 pav. em X 135, Z 118. | 1.636 → 3.980 | 82 → 0 |
| P03 · Edifício com sacadas B | Sacadas, retornos das grades, toldo e cobertura. Lote de 17 × 14 m, 4 pav. em X 156.5, Z 119. | 1.412 → 3.268 | 74 → 0 |
| P04 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 11 × 9 m, 2 pav. em X 74.5, Z 133.5. | 794 → 1.388 | 57 → 0 |
| P05 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 11 × 9 m, 2 pav. em X 95.5, Z 133.5. | 794 → 1.388 | 57 → 0 |
| P06 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 11 × 10 m, 2 pav. em X 136.5, Z 133. | 890 → 1.516 | 57 → 0 |
| P07 · Edifício com sacadas B | Sacadas, retornos das grades, toldo e cobertura. Lote de 18 × 12 m, 4 pav. em X 96, Z 163. | 1.452 → 3.324 | 74 → 0 |
| P08 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 12 × 9 m, 2 pav. em X 134, Z 165.5. | 802 → 1.436 | 61 → 0 |
| P09 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 15 × 11 m, 2 pav. em X 154.5, Z 166.5. | 1.130 → 2.096 | 81 → 0 |
| P10 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 11 × 9 m, 1 pav. em X 111.5, Z -162.5. | 582 → 850 | 51 → 0 |
| P11 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 12 × 12 m, 1 pav. em X 130, Z -164. | 662 → 962 | 55 → 0 |
| P12 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 12 × 9 m, 1 pav. em X 149, Z -162.5. | 590 → 874 | 55 → 0 |
| P13 · Edifício com sacadas B | Sacadas, retornos das grades, toldo e cobertura. Lote de 17 × 15 m, 4 pav. em X 171.5, Z -165.5. | 872 → 2.128 | 74 → 0 |
| P14 · Edifício com sacadas B | Sacadas, retornos das grades, toldo e cobertura. Lote de 16 × 14 m, 5 pav. em X 192, Z -165. | 1.076 → 2.740 | 82 → 0 |
| P15 · Edifício com sacadas B | Sacadas, retornos das grades, toldo e cobertura. Lote de 13 × 15 m, 4 pav. em X 213.5, Z -165.5. | 856 → 2.112 | 74 → 0 |
| P16 · Escritórios C | Cobertura, ventilação, toldo e caixilharia. Lote de 15 × 15 m, 6 pav. em X 194.5, Z -125.5. | 1.620 → 2.572 | 50 → 0 |
| P17 · Escritórios C | Cobertura, ventilação, toldo e caixilharia. Lote de 13 × 14 m, 7 pav. em X 212.5, Z -125. | 880 → 912 | 50 → 0 |
| P18 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 11 × 10 m, 1 pav. em X 79.5, Z 239. | 346 → 542 | 51 → 0 |
| P19 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 14 × 10 m, 2 pav. em X 101, Z 239. | 520 → 1.254 | 77 → 0 |
| P20 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 12 × 10 m, 2 pav. em X 121, Z 239. | 440 → 922 | 61 → 0 |
| P21 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 15 × 11 m, 2 pav. em X 161.5, Z 239.5. | 528 → 1.262 | 81 → 0 |
| P22 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 14 × 10 m, 2 pav. em X 183, Z 239. | 520 → 1.254 | 77 → 0 |
| P23 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 11 × 9 m, 2 pav. em X 200.5, Z 238.5. | 400 → 842 | 57 → 0 |
| P24 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 12 × 9 m, 2 pav. em X 80, Z 266.5. | 408 → 890 | 61 → 0 |
| P25 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 15 × 9 m, 2 pav. em X 100.5, Z 266.5. | 496 → 1.230 | 81 → 0 |
| P26 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 11 × 10 m, 1 pav. em X 119.5, Z 267. | 316 → 512 | 51 → 0 |
| P27 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 11 × 10 m, 2 pav. em X 159.5, Z 267. | 432 → 874 | 57 → 0 |
| P28 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 14 × 11 m, 2 pav. em X 179, Z 267.5. | 520 → 1.254 | 77 → 0 |
| P29 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 15 × 9 m, 1 pav. em X 197.5, Z 266.5. | 364 → 708 | 71 → 0 |
| P30 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 12 × 10 m, 1 pav. em X 63, Z 296. | 324 → 536 | 55 → 0 |
| P31 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 15 × 12 m, 2 pav. em X 81.5, Z 297. | 528 → 1.262 | 81 → 0 |
| P32 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 13 × 11 m, 2 pav. em X 100.5, Z 296.5. | 512 → 1.174 | 73 → 0 |
| P33 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 14 × 9 m, 2 pav. em X 120, Z 295.5. | 488 → 1.222 | 77 → 0 |
| P34 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 15 × 11 m, 1 pav. em X 139.5, Z 296.5. | 380 → 724 | 71 → 0 |
| P35 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 11 × 11 m, 2 pav. em X 158.5, Z 296.5. | 432 → 874 | 57 → 0 |
| P36 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 13 × 11 m, 2 pav. em X 176.5, Z 296.5. | 512 → 1.174 | 73 → 0 |
| P37 · Casa A | Telhado, alpendre, apoios, soleira e floreiras. Lote de 12 × 12 m, 2 pav. em X 196, Z 297. | 440 → 922 | 61 → 0 |
| P38 · Edifício com sacadas B | Sacadas, retornos das grades, toldo e cobertura. Lote de 12 × 17 m, 5 pav. em X 310, Z -80.5. | 1.228 → 3.708 | 98 → 0 |
| P39 · Edifício com sacadas B | Sacadas, retornos das grades, toldo e cobertura. Lote de 12 × 18 m, 5 pav. em X 310, Z 14. | 1.328 → 3.808 | 98 → 0 |

## Outros grupos do distrito

O [inventário completo](solana/arquitetura/distrito.csv) liga cada objeto do Blender à malha, aos materiais, ao estado e à transformação da instância. Os grupos 04 e 14 contêm plataformas e sinalização horizontal. Encosta, serra, canteiros, parque, passeios, cais, margens, canal e resíduos foram considerados na implantação. As cinco malhas de colisão e os três guias das rotas foram preservados. Esses itens auxiliares não entraram na contagem de variantes de edifícios.

As [41 torres](solana/arquitetura/horizonte.csv) estão na ordem dos volumes da malha 07. As posições identificam o centro do corpo principal, sem contar a cobertura.
