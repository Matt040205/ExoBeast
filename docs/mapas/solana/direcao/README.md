# Solana • Antes das sete

**Agora no mapa jogável.** Abra [CenaMapaNOVO](../../../../Assets/Cenas/CenaMapaNOVO.unity). Em **Tools → ExoBeast → Solana → Vistas**, escolha uma loja, uma casa ou um pátio. [Ver o que entrou e como a movimentação foi testada](integracao-estudo.md).

**Sondagem de arte de 16/12/2026.** Histórico da direção de arte. [Abrir o mapa com 17 pontos](index.html) · [Movimento nas vitrines](index.html#vitrines) · [Comparar as mesas](index.html#mesas) · [Próximos modelos](fachadas.svg) · [Fachadas da revisão anterior](pacific-rev01.png) · [Distrito da Ponte](../../Ponte.md)

**Piloto 3D de Pacific.** [Abrir a galeria com 57 comparações](pacific02/index.html) · [Letreiros vizinhos](pacific02/index.html#vizinhas) · [Perspectiva da calçada](pacific02/index.html#rua_vizinhas) · [Cenas, escolhas e testes](pacific02.md)

**Vizinhança 03.** [Casas, vagas e áreas de serviço em 60 vistas](vizinhanca03/index.html) · [Comparar os apoios](vizinhanca03/index.html#res_piso/rua/comparar) · [Doze impressos do bairro](vizinhanca03/impressos.jpg) · [Cenas aditivas e testes](vizinhanca03.md)

## Uma sexta-feira que parou no meio

A marquise do Cinema Aurora já anuncia *Tides* às sete. A cidade tinha um compromisso naquela noite. Alguém comprou ingressos e foi ouvir uma fita enquanto os sucos ficavam prontos. O jogador encontra o fone fora do suporte, o ingresso no balcão e o pedido 47 esperando por duas pessoas. No outro quarteirão, o letreiro do cinema dá sentido ao ingresso. É uma interpretação possível de peças que ficaram para trás. O motivo da evacuação permanece em aberto.

**Eu começaria pelo térreo de Pacific.** A [comparação da Revisão 01](pacific-rev01.png) mostra duas boas assinaturas de longe. Ao se aproximar, o copo começa a sair do enquadramento e a loja de suco, a de fitas e a locadora oferecem variações de uma estante de retângulos. A próxima diferença precisa sobreviver à perda do letreiro. Manteria a luz pêssego, as sombras violetas, as cores chapadas, os mosaicos e o contraste entre a mata e o comércio.

![Proposta em elevação para as três vitrines](vitrines.svg)

**O que a cena já tem.** No [inventário de 16/12](../colisoes/inventario.csv), as mesas M1093–M1095 e as coberturas M1090–M1092 alinham-se em Z −1,39 m. As cadeiras já variam de ângulo. O que denuncia a cópia são os pequenos usos repetidos. Comparando o centro de cada copo com o da mesa mais próxima do mesmo conjunto, **7 dos 9 copos** de mobiliário têm exatamente o deslocamento X −0,111 e Z −0,314 m na precisão do CSV. São M1087, M1098, M1102, M1192, M1197, M1213 e M1218. A repetição atravessa Soda 99, Pizza Club e Stardust. A regra de montagem deve diferenciar os pedidos e os clientes antes de variar rotações.

### O que torna a rua de Solana reconhecível

Eu usaria a virada dos anos 1990 para os 2000 como período de convivência. De carro, reconhece-se uma loja pelo recorte do anúncio. Do outro lado da rua, lê-se o serviço. A pé, encontra-se uma pessoa pelo que ela deixou. A linguagem do bairro aparece em detalhes que atravessam endereços.

- **Negócios de donos diferentes.** Na Água Azul, preço trocado à mão e nome da fruta também em espanhol no cavalete. Na Side B, uma fotocópia de duas tintas anuncia a coletânea *Mix 06*. A mesma arte, mais desbotada, reaparece na parada perto do Arcade. A Riviera colocou a palavra DVD ao lado da inscrição VHS e continua pedindo para rebobinar as fitas. Conferir grafia e preço entre as versões antes de modelar.
- **Uma cidade usada todos os dias.** As paradas da 06 conservam a mesma tipografia, altura, tinta e sistema de fixação. Envelhecer a folha do horário no painel exposto ao sol e conservar a tinta onde a moldura protegia o suporte. Na avenida, um risco no batente da vaga coincide com a altura do pneu. Nas casas, a terra escura alcança só o fim do arco do aspersor.
- **Uma saída recente.** O que aconteceu há anos fica na arquitetura. A urgência se vê num gesto que levaria segundos para concluir. Um único ingresso conecta duas lojas e o cinema. Deixar outras ruas em silêncio preserva a dúvida sobre as pessoas que passaram por ali. Evitar datas que fixem um ano ainda em aberto, slogans inventados em série e uma camada uniforme de destruição.

O [ensaio de seis segundos](index.html#vitrines) separa a rajada na ponta do recibo e o fim da fita no medidor analógico. A Riviera permanece imóvel para comparar a leitura. É uma sequência ilustrativa sem áudio. As lojas dão para lados diferentes, portanto os sinais não precisam de uma linha do tempo comum em jogo.

## Como usar as duas matrizes

O estudo adotou a composição B das duas lojas. Para rever as alternativas, use as cenas de referência. Abra a [quadra de laboratório](../../../../Assets/Experiments/Storefronts/Revisao01/Pacific_Rev01.unity) ou a [galeria com as quatro variantes](../../../../Assets/Experiments/Storefronts/Revisao01/Fachadas_Rev01.unity) em ambiente separado. A [cena de partida](../../../../Assets/Cenas/CenaMapaNOVO.unity) continua sendo a referência de circulação.

| Matriz experimental | O que transferir | Onde interromper a repetição |
| --- | --- | --- |
| [Água Azul B](../../../../Assets/Experiments/Storefronts/Revisao01/AguaAzul_B_QA.prefab) sobre 29 Soda | Objeto de perfil reconhecível, apoio visível, nome assimétrico e a mesma marca em escala humana no pedido | Reservar o copo acima da cobertura para esta loja. Um toldo mais gasto e um balcão ocupado bastam no térreo. |
| [Side B, versão B](../../../../Assets/Experiments/Storefronts/Revisao01/SideB_B_QA.prefab) sobre 30 Tapes | Desenho adaptado à parede, tinta seguindo as juntas e uma linha de fita que devolve o olhar à porta | Preservar o vão. Se a inscrição desaparecer na sombra, comparar a [Side B A](../../../../Assets/Experiments/Storefronts/Revisao01/SideB_A_QA.prefab) sob a mesma luz. Não aplicar grafite em todas as paredes. |
| 28 Riviera Video | Contrapor uma fachada que acumulou reformas. Marquise antiga, cartazes trocados e boca de devolução embutida | Deixar uma moldura vazia. O serviço distingue a loja mesmo com a marca coberta. |

As duas lojas dão para lados opostos. O pedido de suco resolve a chegada do viaduto pelo oeste. O balcão de escuta resolve a chegada pela avenida a leste. A locadora amarra as duas pontas pela curva. Conservar as laterais, os fundos e as coberturas que entram na câmera aérea.

![Três elevações conceituais em escala comparável](fachadas.svg)

Para o **Mirage**, reaproveitar o suporte vertical de MOTEL e estudar um chaveiro de quarto em duas escalas, na placa e na recepção. Verificar o perfil oblíquo para não tapar as varandas. No **Arcade**, pintar a barra da fachada em degraus, preservar as oito colunas e apoiar o placar na estrutura de fundo. No **Octane**, repintar parte da própria faixa, sem novo poste. A escala da prancha corresponde à envoltória global X × Y de M0021, M0022 e M1031. Posições dos vãos e grafismos são indicativas. O Octane ativo está dividido entre loja, cobertura e bombas no mobiliário urbano. Conferir o conjunto antes de editar a antiga malha 33 do distrito.

### Três distâncias para cada modelo

- **Na esquina**, testar em miniatura e com o nome oculto. Distinguir suco, música, motel ou posto pelo perfil e pelo uso. Deixar os edifícios de fundo mais quietos.
- **Passando a pé**, alternar alturas de exposição, intervalos sem estoque e vidro livre. Usar uma caixa com profundidade real, uma cortina recuada ou um suporte preso à alvenaria. Limitar miudezas às áreas que o jogador consegue visitar.
- **Junto do balcão**, desenhar preços, adesivos, ingressos, dobras e pequenas falhas com origem física. As letras precisam dizer algo revisado. Sem pseudotexto, desgaste distribuído por igual, marcas copiadas, caixas flutuantes ou o mesmo conjunto espelhado. Tecido preso tem uma borda fixa. Papel solto para na sarjeta.

## Roteiro dentro das paredes

As âncoras são referências de localização, nunca instruções de posicionamento. As fichas do mapa separam observação, proposta, movimento e área protegida.

| Ponto | Referência local | O que ficaria quando todos saíssem |
| --- | --- | --- |
| [01 Água Azul](index.html#p01) | M1094 · mesas de Soda 99 | Uma mesa usada, a do meio recém-limpa, outra ainda com o pedido anterior. Na janela, duas bebidas prontas e ninguém para levar. |
| [02 Side B](index.html#p02) | M1131 · banco de Tapes 99 | Fone ligado, ingresso das sete, um espaço no expositor. Nada novo no trajeto ao lado do banco. |
| [03 Riviera](index.html#p03) | M0018 · curva | VHS pela metade na devolução e moldura vazia entre cartazes. Deixar a curva limpa. |
| [04 Star Arcade](index.html#p04) | M1108 · bicicleta do salão | Duas fileiras de cinco máquinas com estados distintos. Uma espera a terceira inicial. Deixar o vão da parada 06 livre. |
| [05 Mirage](index.html#p05) | M1025 · picape | Uma mala ainda amarrada, uma persiana incompleta. O estacionamento continua alinhado. |
| [06 Octane](index.html#p06) | M1029 · terceira bomba | Recibo preso, visor parado e a marca da repintura. As outras duas bombas descansam. |
| [07 Vista Palms](index.html#p07) | M1193 · Pizza Club | Falta uma fatia. Palms Records expõe discos de frente em vez das lombadas da Side B. O ônibus do outro lado permanece cenário. |
| [08 Aurora e Stardust](index.html#p08) | M1246 · banco do cinema | Pipoca no banco e conta sob os condimentos. A programação do cinema encerra a pista da fita. |
| [09 Terminal e Prefeitura](index.html#p09) | M1345 · banco da 06 | Aviso municipal no verso do horário e cadeado vazio. A fonte funcionando faz a espera parecer recente. O adro e o cristal continuam livres. |
| [10 Casas e Sunset Court](index.html#p10) | M1415 · correio da Mariposa | Jornal dobrado preso na caixa, outra casa com uma fresta de luz, uma terceira perfeitamente arrumada. |
| [11 Clube e Blue Bay](index.html#p11) | M1365 · banco da praça | Toalha na bicicleta do clube, óculos de natação no banco. A água da fonte se mantém como movimento principal. |
| [12 Viaduto do Sol](index.html#p12) | M0004 · travessia | Marca de uma faixa removida em um pilar, o mesmo número de inspeção visto por baixo. Manter a simetria no alto. |
| [13 River Drive](index.html#p13) | M1494 · abrigo oeste | Horário antigo sob a folha nova e um mapa de trilha com a dobra gasta. A placa conserva a mesma silhueta do Arcade. |
| [14 West Tunnel](index.html#p14) | M1492 · flâmula | Grama aparada até metade de um trecho. O restante é mata, vento e uma vista desimpedida da saída oeste. |
| [15 Acesso sul](index.html#p15) | M1486 · estrada | Remendo na sarjeta junto à flâmula. Evitar movimento sobre a guia do Spawn 2 e na descida. |
| [16 Canal e rampa](index.html#p16) | M0029 · Arroyo | Resíduos retidos a jusante de um apoio. Marcas de cheia e concreto reparado. Intercalar trechos limpos entre os grupos que já existem. |
| [17 Aqua e Pacific Park](index.html#p17) | M1293 · banco norte | Camisa na bicicleta e garrafa no banco. Número de manutenção repintado em um tanque. Sem pista interativa no centro da quadra. |

## Dar movimento sem atrapalhar a partida

A ideia é que a infraestrutura tenha continuado ligada durante a saída. A cidade se esvaziou há minutos. Diferenciar o que já estava velho, o que aconteceu hoje e o que aconteceu no instante da saída.

| Tempo | Forma de variar | Manter estável |
| --- | --- | --- |
| Anos | Marcas do letreiro anterior no Octane, faixa de tinta que protegeu o reboco, um reparo claro de concreto na ponte, etiqueta de locadora gasta | Identidade, escala, datas coerentes, quinas, encaixes, postes e marcações oficiais |
| Última tarde | Selecionar combinações completas por local. Mesa limpa, pedido para dois ou copo levado com a marca no tampo. Vitrine em uso ou em reposição. Guardar a escolha na autoria | Fatos centrais, posições de colisão, rotas, visada, objetos de referência |
| Agora | Recibo preso pelo peso da bandeja, tecido que reage depois da rajada, um único visor esperando. A rua seguinte pode ficar completamente imóvel | Direção do vento comum, água, fontes, anúncios importantes, desempenho do jogo |

**Primeiro ensaio.** Fixar manualmente as três histórias centrais. Não sortear letras, cor das rotas, número da linha, tamanho dos móveis ou posição de objetos sólidos. Para variar partidas, experimentar em cópia apenas combinações cosméticas compatíveis e localizadas. Uma semente de estudo como 2006, mais uma chave estável de quadra e de conjunto, permite repetir a mesma seleção. Evitar IDs temporários, a ordem da hierarquia ou o gerador aleatório do jogo. Sem uma semente comum já disponível, manter a composição salva. Nada precisa de mensagem de rede nova nesta fase.

**Ritmo.** Onde o vento atua, consultar a direção comum de [CeuSolana](../../../../Assets/Mapas/Solana/CeuSolana.cs) e os exemplos de [queda de folhas](../../../../Assets/Mapas/Solana/QuedaFolhasSolana.cs). Dar uma resposta curta ao papel e uma lenta ao tecido, com ancoragem e uma pausa ao fim. Experimentar no máximo um movimento narrativo forte por vista e retirar o que pareça indicação de alvo. Usar o rio e as fontes onde já bastam. Um clique de fita ou um fragmento de anúncio teria alcance local e prioridade abaixo dos sinais de jogo. Evitar uma sirene contínua.

**Prova econômica e alternativa.** Começar com balcões, vidro, estados de estoque, pintura, etiqueta e recibo. O conjunto físico fica igual. Comparar com uma versão que recolhe só o guarda-sol do meio, revelando a mesa vazia. A segunda exige rever a haste e o topo V0448–V0449, sombra, salto, câmera e eventuais pontos de pouso. Não ocultar uma cobertura deixando seu colisor suspenso. Preferir a primeira se já comunicar a pressa na altura de jogo.

## Onde termina o campo de intervenção

As faces internas das seis caixas de `Mapa/VoltaCidade` foram recalculadas com as transformações globais da cena em disco e conferidas com V0018–V0023 em [volumes em jogo](../colisoes/volumes-em-jogo.csv). Em XZ, a aproximação é a união abaixo.

| Trecho | X em metros | Z em metros |
| --- | --- | --- |
| Corpo do mapa | −164,90 a 128,31 | −88,24 a 79,17 |
| Extensão sudoeste | −164,90 a −7,59 | −131,80 a −88,24 |

É um recorte de trabalho. O relevo, as fachadas, a cápsula, os demais sólidos e os limites de construção restringem a circulação. Os pequenos encontros entre caixas estão simplificados. A posição central de um prédio pode cair fora mesmo com parte da fachada à vista. No leste, privilegiar a face pública e os passeios. Ao norte, frear a sugestão de novas entradas. A oeste, deixar a mata filtrar o fim do cenário. Ao sul, interromper o convite à exploração antes da quadra e da rua exterior. Preservar a parede do rio, o apoio submerso e a travessia.

O desenho dos limites usa [a vista de construção](../polimento/depois-construcao.jpg) em 1440 × 810, câmera em (−10, 201, −21), rotação X 90° e FOV vertical 60°, conforme [câmeras](../polimento/cameras.csv). A referência plana Y = 20,1 m equivale a cerca de 3,88 pixels por metro nessa captura. Há deslocamento de perspectiva nos telhados e no leito. A extensão sul extrapola a foto em cerca de 25 pixels. As oito plataformas V0009–V0016 e as 17 âncoras usam a mesma projeção. Os números e linhas são anotações. A captura já contém as duas trilhas.

## Verificação antes de estender a arte

1. **Cópia de trabalho.** Conferir o projeto ativo e as sessões em uso. Abrir uma cópia isolada para o piloto. Preservar instâncias, GUIDs, dependências, cena e geradores de produção. Os [modelos revisados](../../../../Assets/Experiments/Storefronts/Revisao01) e as fontes de Blender em [Originais~/Fontes_e_modelos.zip](../../../../Assets/Experiments/Storefronts/Originais~/Fontes_e_modelos.zip) são a base de estudo. Os prefabs de demonstração não substituem automaticamente os volumes das lojas. Conferir V0095 em diante e as substituições locais de prefab. Consultar a [otimização dos canteiros](../colisoes/otimizacao.md) antes de mudar as bordas.
2. **Câmeras.** Repetir com a mesma luz e FOV vertical de 60°. Água Azul de (58,15 / 23 / −4,31) para +X e Side B de (109,17 / 23 / −3,61) para −X, no percurso deslocado do banco. Fazer também o eixo reto em Z −4,41. O recorte de fachadas usou uma cápsula de 2,40 m de altura e 1,00 m de diâmetro. O estudo de colisões da Ayame 02b usou 1,50 m e 0,75 m. Conferir a personagem ativa. O desvio de +0,80 m do banco foi testado no primeiro recorte e não garante a passagem na cena completa. Fazer ida, volta, aproximação ao balcão, sombra e vista aérea. Usar a câmera real em jogo, mira e transição para construção.
3. **Comparação.** Com a versão de referência e a proposta enquadradas igualmente, testar primeiro sem ler as letras. É possível distinguir os três negócios? O que a pessoa estava prestes a fazer? Um objeto parece saqueável, um perigo ou uma porta que se abre por engano? Se a história depender de ler o recibo, aumentar a clareza da bandeja e da janela. Verificar sobreposição, contato, cintilação, reflexo e repetição nos fundos.
4. **Circulação.** Manter os 12 pontos da Ponte, 16 do Esgoto, 8 plataformas e 2 spawns. Conferir os guias em combate e construção, o cristal da Prefeitura e o canal sob o tabuleiro. Se um sólido mudar, repetir os [trajetos pertinentes](../colisoes/trajetos-otimizacao.csv), navegação, salto, corrida, dash e retorno com os controladores em uso. As limitações anteriores do dash no banco do terminal e no hidrante estão no [relatório de colisões](../colisoes/README.md).
5. **Custo.** Evitar uma câmera por vitrine, luz dinâmica por placa, transparências empilhadas, materiais exclusivos para cada etiqueta e um componente de atualização por papel. Só expandir depois de comparar quadro mediano, p95, GPU, memória, chamadas e estabilidade visual no mesmo percurso com horda, em condições pareadas. Não extrapolar os custos da galeria isolada para a cidade.

### Referências com funções diferentes

- [Getty Research Institute · Streets of Los Angeles](https://www.getty.edu/projects/ed-ruschas-streets-los-angeles/) e [12 Sunsets](https://12sunsets.getty.edu/) permitem procurar o mesmo quarteirão em épocas diferentes. A [análise das frentes de loja da Sunset, figuras 18.6 e 18.7](https://www.getty.edu/publications/ruscha/_assets/downloads/PerchukPughGilbert_RuschaStreetsOfLA.pdf#page=193) mostra usos, pinturas e letreiros que se renovam em ritmos diferentes. Buscar esses intervalos na mudança de VHS para DVD, nos suportes reaproveitados e na loja reformada ao lado da antiga.
- [Los Angeles Conservancy · Angel Food Donuts Sign](https://www.laconservancy.org/learn/historic-places/angel-food-donuts-sign/) explica como um produto ampliado funciona como referência para quem passa de carro. É uma herança de décadas anteriores que cabe na Los Angeles dos anos 1990 e 2000. Preservar a ideia no copo da Água Azul, sem transplantar marcas ou replicar esculturas gigantes em série.
- [Metro de Los Angeles · plano de 2002, p. 7](https://boardarchives.metro.net/items/2002/09_September/4_005.pdf#page=7) fornece referência para a relação entre parada, poste e veículo. Usar a linha fictícia 06 e sua sequência de paradas. Variar a informação temporária no verso dos painéis, sem descaracterizar o serviço público.
- [Library of Congress · Los Angeles River Bridges](https://www.loc.gov/item/ca2896/) reúne fotografias e desenhos para estudar o ritmo dos arcos, pilares e encontros com o canal. Preservar a liberdade de desenho do Viaduto do Sol. Aplicar manutenção e marcas d’água onde a estrutura as justifica.

### Escopo e procedência

**Parcialmente inspecionado.** O estudo usa capturas existentes do [polimento](../polimento/README.md), das revisões de [arquitetura](../../ArquiteturaSolana.md), colisões e fachadas. A comparação local `pacific-rev01.png` é uma cópia integral de `Fachadas/001/Quadra.png` da Revisão 01. Os desenhos de vitrine e fachada são propostas em 2D. As combinações, efeitos, história e escolha da dupla B não foram aprovados nem aplicados à cena. Os dados da revisão de colisão foram comparados à cena salva em 16/12, inclusive depois da troca das 42 referências de canteiro documentada na otimização. A sondagem não reproduziu uma partida, build ou sessão em rede nem mediu desempenho da proposta.

A página do projeto lê as capturas de `polimento/` e das revisões anteriores por caminhos relativos. Os registros de `colisoes/` e os experimentos de fachadas também são trabalhos locais desta data. Ao levar a pasta para outro checkout, conferir se essas dependências estão presentes.
