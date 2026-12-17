# Solana · Antes das sete no mapa de partida

**Inspecionado em 16 de dezembro de 2026 no Unity 6000.3.10f1.** A [CenaMapaNOVO](../../../../Assets/Cenas/CenaMapaNOVO.unity) já contém as fachadas e a montagem Estudo da vizinhança. Na janela **ExoBeast — CenaMapaNOVO**, abra a aba **Scene** em 3D, fora do Play Mode, e use **Tools → ExoBeast → Solana → Vistas**. O comando **Retornar à vista inicial** recupera o enquadramento que estava ativo antes do primeiro atalho. Os atalhos movem a vista de edição e preservam a câmera do jogo.

| 01 · Agua Azul | 02 · Side B |
| --- | --- |
| ![Balcão, laranja e assinatura em pincel na antiga Soda 99](integracao/agua-azul.jpg) | ![Fachada e balcões em forma de fita na antiga Tapes 99](integracao/side-b.jpg) |
| **06 · Alameda** | **08 · Mudança no Sunset** |
| ![Bicicleta no portão, luz acesa na sala e flores na varanda](integracao/alameda.jpg) | ![Veículo com caixas e abajur diante da casa](integracao/sunset.jpg) |

As imagens vêm da cena de partida em Play Mode. O recibo da Octane indica 18h21 e o aviso no abrigo anuncia um ônibus extra às 18h30. A largura da aba Scene e o ângulo de visão escolhido no editor podem mudar o corte.

## Percurso sugerido

| Vistas | O que procurar |
| --- | --- |
| 01 a 03 | Agua Azul, Side B e Riviera. Do copo na cobertura à comanda 47, do letreiro de fita ao medidor analógico, dos carretéis do Video 99 à devolução pela metade. |
| 04 e 05 | Star Arcade e Aurora. Letras em segmentos no salão, letras móveis na marquise. O bilhete de Tides na Side B aponta para a sessão das sete. |
| 06 a 08 | As casas conservaram os volumes existentes. Camisa na bicicleta da 715, jornal na caixa da 719, garagem entreaberta e uma mudança interrompida na Sunset Court. |
| 09 a 12 | Bagagem da vaga 208 no Mirage, papel térmico na Octane, exaustor e manômetros na Aqua 06, coleta na Mariposa. |
| 13 e 14 | O vão no varal das Villas e a mangueira junto à porta dos fundos da Alameda. |
| 15 a 17 | A assinatura cursiva do Stardust, o contraste entre Palms Records e Pizza Club e as letras de uniforme do Swim Club. |

A cena sugere uma sexta-feira interrompida no sul da Califórnia, na passagem dos anos 1990 para os 2000. Os sinais de uso variam por endereço. Cada carga tem um destino e cada balcão conserva um trabalho por terminar. As peças ficam em posições fixas para que o jogador possa aprender os saltos. O movimento vem da comanda, da agulha da fita, do varal, do recibo e do exaustor, com ciclos de durações diferentes.

## O que foi integrado

- [FachadasEstudo](../../../../Assets/Mapas/Solana/FachadasEstudo.prefab) reúne os letreiros de dez prédios, três bombas e a cobertura da Octane, as mesas, o cavalete e a [placa revista da linha 06](../../../../Assets/Mapas/Solana/AbrigoLinha06.asset). A base das lojas é a segunda versão da Agua Azul e da Side B. O Arcade usa a opção Norte. As versões alternativas das mesas e do Arcade ficam nas cenas de referência.
- [VizinhancaEstudo](../../../../Assets/Mapas/Solana/VizinhancaEstudo.prefab) usa a variante completa de [Vizinhança 03](vizinhanca03.md), com os conjuntos residenciais, de serviço e das vagas. Os [apoios físicos](../../../../Assets/Mapas/Solana/ApoiosVizinhanca.asset) acompanham as quatro cargas, os bancos e os objetos de rua.
- Os dois conjuntos estão sob a raiz **Solana** para acompanhar as sombras. As duas referências de lojas e os desenhos de letra estão em [Pacific 02](pacific02.md). Evite sobrepor as cenas de estudo ao mapa, pois elas conteriam cópias das mesmas peças.
- A montagem desativa 21 renderizadores de origem e mantém os objetos correspondentes. A caixa do letreiro da parada ocupa a faixa de 22,735 a 23,160 m no eixo vertical. O banco e a cobertura mantêm suas posições. Nenhuma parede invisível foi reposicionada.
- Quinze malhas de apoio atendem à vizinhança. Outras quinze caixas acompanham os dois balcões, os pilares da Aqua 06 e o letreiro da Agua Azul. Os dois grupos ficam fora da geração de NavMesh. As rotas da IA usam a malha já gravada. O validador da cena no editor não encontrou scripts ausentes nem referências quebradas de prefab.
- Onze referências de malha em **Reflexos da rua** mantêm os 73 planos do sistema de vidros. Seus renderizadores não têm materiais e não lançam sombras. A conferência encontrou os 8.460 vértices de vidro nas novas fachadas com erro inferior a 0,02 mm. Em 116 comparações de câmera, a contagem de receptores e a de capturas coincidiram em cada par. Essa conferência mede cobertura, sem exigir igualdade de cor entre as imagens.

## Deslocamento e saltos

A conferência da hierarquia foi feita no editor do projeto, em Direct3D 12. Para preservar o trabalho das outras sessões, a execução em Play Mode ocorreu em uma cópia isolada com Direct3D 11, mesma versão do Unity e a mesma cena gravada. Entre os 291 arquivos comparados, os 290 relativos à cena, à versão do Unity, às quatro pastas de arte, aos novos recursos e aos controles coincidiram byte a byte. A diferença prevista foi o inicializador do Teste Rápido, que no laboratório usa preferências de sessão, conclui os avisos do tutorial e limita a conexão à própria máquina.

A partida começa no menu e carrega a cena pelo Teste Rápido, com um jogador como anfitrião. Um teclado virtual envia caminhada, corrida e salto pelo sistema de entrada do jogo. O controlador, a gravidade, a câmera e a colisão de cada personagem vêm do seu prefab. A posição inicial e o sentido de entrada são os mesmos nos dois mapas. A volta começa no ponto de pouso, sem reposicionar a personagem. A prova suspende as hordas e dispensa os tutoriais. O passo fixo da captura não mede o desempenho da máquina.

O vídeo de percurso foi gravado antes dos dois ajustes finais nos colisores. Nos 24 trechos usados na montagem, comparei os 2.705 quadros de simulação das idas com as repetições finais. As posições das personagens, os comandos e o contato com o chão coincidiram na precisão do registro. A posição da câmera de jogo variou até 1,3 cm. A tomada externa da parada mostra o mesmo salto de outro ângulo.

Na referência, a mesma cena usa a geometria anterior do letreiro, com as duas montagens novas desligadas e os 21 renderizadores originais visíveis. Os registros de referência foram preservados. Após o ajuste dos apoios, os 485 trajetos e as 60 tentativas de saída foram repetidos em cada configuração. Os resultados foram pareados por personagem, passo, código do percurso e quadro.

| Personagem | Passo | Travessias livres | Saltos com pouso | Retornos | Limites | Presa no abrigo antes → depois |
| --- | --- | --- | --- | --- | --- | --- |
| Ayame | 1/60 s | 207/207 | 229/229 | 80/80 | 7/7 | 40 → 0 de 60 |
| Coral | 1/60 s | 207/207 | 229/229 | 80/80 | 7/7 | 0 → 0 de 60 |
| Brunnhild | 1/60 s | 207/207 | 229/229 | 80/80 | 7/7 | 0 → 0 de 60 |
| Sylvi | 1/60 s | 207/207 | 229/229 | 80/80 | 7/7 | 60 → 0 de 60 |
| Ayame | 1/30 s | 207/207 | 229/229 | 80/80 | 7/7 | 40 → 0 de 60 |

**Leitura das provas**

- **Circulação.** Cada conjunto de 485 percursos contém 256 caminhadas ou corridas e 229 saltos. As 207 travessias livres cobrem 69 trechos a pé, correndo e no sentido contrário. As 24 aproximações contra bloqueios verificam se obstáculos conhecidos continuam impedindo passagem. Os sete ensaios de limite distribuem-se pelas seis paredes invisíveis.
- **Saltos.** São 142 testes em vias e travessias, 32 sobre picapes, 20 em mobiliário, 25 junto a objetos, sete contra as barreiras e três sob o abrigo. As 80 saídas repetem a manobra a partir de apoios, pontos junto à fachada e banco. As saídas são manobras adicionais medidas separadamente dos saltos de ida.
- **Abrigo.** Além dos percursos, a prova começa em dez posições sob o letreiro, com seis sequências de entrada. O critério de saída é voltar à calçada e cruzar Z 41,4 m. Em 120 de 300 aproximações na montagem final, a câmera ficou a menos de 1 m do centro da personagem sob o teto. Para a Sylvi, a folga vertical permite apenas um salto curto.
- **Navegação.** A triangulação de 4.808 triângulos é idêntica à anterior. O controle de 63 caminhos retornou 61 completos e dois parciais nas duas versões. A40 e A63 são referências contra o muro leste.
- **Resultados.** Nas cinco rodadas, as quatro picapes somaram 160 saltos de ida, com 160 retornos. A altura da superfície de pouso aumentou de 6,7 cm a 1,45 m, conforme a carga e o ponto de contato. No abrigo, o teste adicional passou de 140 retenções em 300 tentativas para nenhuma. A maior diferença horizontal de pouso nos 142 saltos de circulação por rodada foi de 1,8 cm.

## Dois ajustes de colisão no setor da linha 06

Em uma tentativa de corrida e salto a 1/30 s, a Ayame se prendeu na ponta esquerda do banco. O contato com o porta-folhetos a desviava para a lateral da parada. Reduzi em cerca de 5,5 cm a parte mais saliente do colisor do porta-folhetos. O letreiro e a luminária continuaram na mesma posição. Quatro séries de doze aproximações pela extremidade, com Ayame e Coral, terminaram com saída livre.

A bandeja da máquina do terminal tinha uma extensão de colisão de 10,6 cm além da borda visível. O recuo preservou a frente da peça e alinhou esse lado com o objeto. No retorno B19 da Ayame a 1/30 s, a diferença horizontal até a partida caiu de 33 cm para 5,5 cm. O critério de proximidade usado nos retornos comuns é de 18 cm. A saída do abrigo tem um destino próprio na calçada.

## O que merece atenção na revisão visual

- Na passagem paralela ao abrigo, a Sylvi agora segue a linha solicitada. A placa anterior desviava a personagem em 7,8 cm. Os saltos ao lado da placa também mudaram ligeiramente. Os pontos de chegada das demais travessias livres não mudaram na precisão da captura.
- Nos testes de aproximação forçada, a cápsula de movimento ainda cruza parte do desenho dos medidores, da caixa de correio e das bombas. O teste mede a interseção com a malha visual. O bloqueio efetivo vem do colisor de jogo. Há também um contato lateral com a mudança ao passar junto à guia. Nenhum desses casos bloqueou os trechos livres medidos.
- A passagem de câmera junto à caixa de laranjas foi corrigida com um apoio acompanhando a mercadoria. Há oclusões breves ao saltar junto à fachada da Riviera e aos letreiros do Arcade e do Stardust. A câmera se aproxima sob a cobertura da linha 06 e do terminal. A câmera de jogo conserva sua configuração.
- Na A28, a Brunnhild atravessa o corredor de manutenção voltada para a câmera. O mesmo ocorre na referência. O modelo e a orientação de personagem foram preservados.
- Permanecem sete blocos de conflito já presentes no histórico de `Assets/UI/fontes/Fraunces_72pt_SuperSoft-Regular SDF.asset`. O mapa anterior e o atual têm as mesmas referências de interface. O letreiro do Mirage emprega geometria própria.
- A montagem acrescenta 50 renderizadores com material e 57.247 triângulos de geometria visível ao total do conjunto substituído, antes do descarte por câmera. Essa soma não mede chamadas de desenho nem tempo de GPU. Partidas com outros clientes, ondas de inimigos, habilidades, construção e o executável final ainda precisam de validação própria.

## Repetição no editor

1. Abra a [cena de partida](../../../../Assets/Cenas/CenaMapaNOVO.unity). Na hierarquia, confira **Solana → FachadasEstudo** e **Solana → VizinhancaEstudo**.
2. Use **Vistas → 01 Agua Azul**. Confira o copo acima da loja e a bandeja no balcão. Em **02 Side B**, compare a agulha do medidor e a borda da fita.
3. No Teste Rápido, caminhe junto à calçada da 715, siga pela garagem da 719 e salte sobre a mudança da Sunset. Volte para a guia pelo mesmo lado. Repita nas malas do Mirage, nas fitas da Riviera e nas latas do Aurora.
4. Na linha 06, tente sair do banco pelo meio e pelas extremidades. Teste a personagem mais alta também. Caminhe nas duas direções ao longo do letreiro e fique de frente para a rua ao sair.
5. Confira a passagem lateral da Aqua, o registro junto ao pilar e a circulação entre as bombas. Em uma sessão de desempenho, registre as mesmas vistas com horda e interface.

[Direção de arte](README.md) · [Lojas e tipografia](pacific02.md) · [Residências e serviço](vizinhanca03.md)

