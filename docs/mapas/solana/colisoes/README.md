# Solana • Colisões e exploração com a Ayame 02b

> **Etapas 3 e 4** · [Fontes, captação Aqua, câmera e habilidades da Ayame](otimizacao-3-4.md). Os números abaixo registram a fase anterior a essas mudanças.

Revisão de 16/12/2026 em [CenaMapaNOVO](../../../../Assets/Cenas/CenaMapaNOVO.unity), Unity 6000.3.10f1. A personagem de referência mede 1,65 m na pose de referência. A cápsula em jogo mede 1,50 m de altura e 0,75 m de diâmetro.

> **Atualização de 16/12/2026** — [Otimização dos canteiros e da busca de alvos](otimizacao.md). As medições e os hashes abaixo registram a etapa anterior à otimização.

[Instâncias e sondagens](inventario.csv) · [Volumes e contatos](volumes-em-jogo.csv) · [56 trajetos](trajetos.csv) · [Histórico do mapa](../polimento/README.md)

## Paradas de ônibus

Reproduzi a travessia nas placas verticais “06” do Arcade e de River Drive. A malha de cada abrigo reúne placa, painéis e cobertura. Os volumes antigos protegiam parte da estrutura e deixavam a placa frontal livre. Cada placa recebeu uma caixa de 1,145 × 1,896 × 0,079 m. Os identificadores são V0403 e V0778. Ajustei o apoio da cobertura e separei os painéis laterais e a faixa superior.

| Teste com a mesma aproximação | Antes | Depois |
| --- | --- | --- |
| Arcade, caminhar contra a placa desde X 83,52 e Z 42,10 | Atravessou até Z 38,895 | Parou em Z 40,224 |
| Oeste, correr desde X −33,27 e Z 7,05 | Atravessou até Z 3,885 | Parou em Z 5,214 |
| Arcade, sair pelo verso da placa | Cruzou até Z 41,03 | Parou por dentro em Z 39,23 |
| Entrada livre ao lado, X 84,80 | Chegou a Z 39,961 | Chegou a Z 39,961 |
| Pouso na cobertura do Arcade | Centro da personagem em Y 23,633 | Y 23,986, com apoio em Y 23,156 |
| Banco do terminal | Centro em Y 22,059, acima do assento | Y 21,495, com apoio no assento em Y 20,665 |

No terminal, o quadro de horários já barrava a aproximação. O novo contorno acompanha as duas faces impressas. A cabeça do totem tem volume próprio. A placa suspensa BUS 06 permite passar por baixo. Em um salto vertical a personagem encontrou a face inferior e deslizou pela borda. A câmera pode perder a visão da personagem atrás de um painel opaco. Esse efeito de oclusão é distinto de cruzar a placa.

## Inventário e intervenções

A unidade do inventário é uma instância de malha ativa identificada pelo caminho completo, com a posição e o recurso de origem. Uma malha agrupada pode conter várias peças. A coluna de partes alteradas e a tabela de volumes detalham as intervenções. IDs locais podem se repetir em instâncias de prefab. Use o caminho junto com o ID. As posições são globais, em metros. Os CSV usam ponto decimal e campos separados por ponto e vírgula.

| Setor | Malhas consideradas | Malhas com intervenção |
| --- | ---: | ---: |
| Margens do rio | 911 | 178 |
| Vegetação | 755 | 0 |
| Mobiliário urbano | 605 | 120 |
| Distrito | 29 | 14 |
| Efeitos de piso da floresta | 24 | 0 |
| Plataformas de construção | 24 | 0 |
| Ruas | 15 | 0 |
| Arredores | 2 | 1 |
| Água | 1 | 0 |
| **Total** | **2.366** | **313** |

- A cena contém 4.192 instâncias de malha ativas. O recorte conservador pelas seis barreiras de `Mapa/VoltaCidade` excluiu 1.826 com limites inteiramente externos. As 2.366 restantes apareceram na partida. O inventário registra também 24 efeitos de chama sem superfície de malha.
- Houve amostras em 2.317 malhas. Das outras 49, 37 pertencem a árvores externas, oito são fundos de fissuras sob o terreno e quatro têm limites amplos sem ponto válido no recorte. As quatro são Asfalto 2 −2, Horizonte, Vale −2 −2 e 08 Serra. As sondagens dos troncos confirmaram 691 acessíveis. As copas podem ultrapassar o perímetro.
- A intervenção acrescentou 222 caixas e 192 colisores estáticos de malha, além de redimensionar ou reposicionar 53 caixas. Os 467 volumes revisados foram identificados novamente em partida pelo caminho, tipo, centro e dimensões. Na área, a cena passou de 1.091 para 1.505 volumes sólidos ativos. O apoio submerso criado durante a partida completa 1.506.
- As caixas separam assentos e encostos, painéis, postes, hidrantes, máquinas, veículos, pilares, marquises, varandas e outras faces salientes. As malhas preservam formas irregulares, por exemplo bordas de canteiros e pedras. Nas peças que misturam vegetação e resíduos, os volumes se restringem aos corpos salientes. Folhagem leve, pinturas de piso e detalhes menores permanecem livres.
- A cena editável guarda as alterações e as substituições locais de prefab. A revisão preservou a arte, a iluminação, os prefabs de origem, os geradores, as configurações do jogador, o salto, as animações e o dash. Reimporte os recursos com as instâncias presentes. Se o distrito for reconstruído apagando as instâncias, reconcilie os caminhos e os volumes com os CSV antes de salvar.

## O que as sondagens medem

A comparação antes e depois usou **3.032.349 pontos por versão** em faces, quinas e emendas. A grade espacial variou de 16 a 80 cm conforme as dimensões do conjunto. A sonda aplicou a matriz de colisão do jogador e ignorou gatilhos. A proximidade de um sólido a 14,5 cm aumentou de 1.016.157 para 1.117.393 pontos. Os lançamentos de cápsula com impacto passaram de 751.776 para 843.204. Uma sonda pode atingir piso, peça vizinha ou volume compartilhado. A tabela identifica os três primeiros obstáculos mais frequentes por malha. Essas contagens não representam uma porcentagem de aprovação.

Em Play Mode, um controlador auxiliar reproduziu as dimensões, camada, limite de inclinação, degrau de 30 cm e margem de contato de 8 cm da Ayame. Primeiro houve raios em quatro direções e de cima, com avanço incremental quando o primeiro obstáculo era o alvo. Uma segunda rodada variou o ponto de partida e a direção.

| Condição de contato com o controlador | Volumes | Interpretação |
| --- | ---: | --- |
| Centro | 1.362 | Contato por pelo menos uma aproximação central |
| Outro ângulo | 119 | Contato com todos os vizinhos ativos por outro ponto da superfície |
| Isolado | 25 | Contato após suspender temporariamente vizinhos na cópia de teste |
| **Total** | **1.506** | **1.481 diretamente no conjunto** |

Os 25 casos isolados também receberam impactos de sondas de cápsula com o cenário completo, somando 6.964 primeiros contatos. O acesso independente com o controlador continua sem comprovação nesses 25 casos. Consulte a coluna de contato em `volumes-em-jogo.csv`. Um campo de contato central zero pode indicar uma peça coberta por outra. A malha da via foi verificada também por faixa. As sondagens não comprovam todas as poses, todos os pontos da superfície nem todas as combinações de saltos com a personagem.

## Validação de gameplay

Os [trajetos](trajetos.csv) usam a Ayame 02b como comandante local no Teste Rápido, em cópia separada do projeto. O teste injetou comandos de movimento e salto no controlador com passo de 1/60 s. Cada cenário começou com reposicionamento, exceto as sequências internas de saltos e retornos. As colunas de posição registram o ponto de referência da personagem. Apoio final indica o estado de chão, inclusive se o dash já cruzou um obstáculo.

- Os 56 casos terminaram com apoio. Houve pouso nas três coberturas, banco, carro esportivo, sedã, caixa de correio, lixeira, mureta e floreira. A sequência do Arcade confirmou subida e retorno à rua. A do terminal confirmou salto, novo pouso no banco e descida.
- As seis barreiras seguraram as aproximações. As 4.027 verificações do piso pela borda interna encontraram suporte. Um ensaio inicial no oeste havia colocado a personagem em Y 21,16, abaixo do terreno local de Y 34,87. A repetição partindo da superfície terminou apoiada em X −164,445. Esse caso anterior foi descartado.
- O rio continua caminhável. Os dois trajetos de ida e volta seguiram 44 m em cada sentido, em X 6,80 e X 18, incluindo a passagem sob o viaduto. A distância máxima entre a linha nominal da água e a base da cápsula foi 25 cm. A rampa Aqua foi exercitada separadamente.
- No NavMesh existente, Ponte completou 12/12 trechos e Esgoto 16/16, com 4.104 amostras sem obstrução ou falta de piso. Após gerar a navegação novamente na cópia, os 28 trechos permaneceram completos em 4.096 amostras. O perfil escalonado do cone no oeste eliminou sete contatos da rota recalculada de controle. O NavMesh do projeto principal foi preservado.
- As três posições de surgimento examinadas ficaram livres. As oito plataformas somaram 72 posições válidas com a torre de teste, além de quatro controles negativos rejeitados. As 22.407 amostras de ruas e curvas encontraram piso marcado como caminho. Não houve compra de torre ou partida com clientes remotos.
- A cópia foi reaberta após a reimportação forçada de 13 recursos. As 31 malhas de vias conservaram referências. A verificação não encontrou material inválido ou colisor de malha sem forma. O aviso de shader sobre `TransmissaoSolana` já existia.

## Dois casos para o game designer

Na mesma origem, caminhe, corra e depois acione o dash sem mover a direção. Reinicie no ponto indicado antes de cada tentativa. Os valores de Y são do jogador já apoiado. O teste ativou a habilidade do prefab. A lógica em [CuttingBladeLogic.cs](../../../../Assets/Personagens/Ayame/CoreScripts/CuttingBladeLogic.cs) permanece intacta.

| Caso e posição inicial XYZ em metros | Direção | Caminhada e corrida | Dash |
| --- | --- | --- | --- |
| Banco do terminal (90,72 / 20,83 / −56,95) | +X | Param em X 92,16 | **Cruza até X 98,72** |
| Hidrante (118,75 / 20,98 / 3,68) | +X | Param em X 120,64 | **Cruza até X 126,75** |
| Horários (91,15 / 20,83 / −60,90) | +X | Param em X 92,47 | Para em X 92,42 |
| Arcade (83,52 / 21,00 / 42,10) | −Z | Param em Z 40,22 | Para em Z 40,22 |

## Custo e limites

Em 30 medições após cinco aquecimentos, a mediana de um lote sintético de 8.204 varreduras de cápsula passou de 8,06 para 11,74 ms, alta de 45,8% ou cerca de 0,45 µs por consulta. O percentil 95 passou de 8,60 para 12,61 ms. Nas janelas comparáveis do Play Mode automatizado, a mediana entre registros passou de 2,25 para 2,21 ms e o percentil 95 de 3,22 para 3,20 ms. São tempos do ensaio no Editor com passo fixado. O custo em build, GPU e multiplayer permanece sem medição. Acompanhar as consultas físicas se o número de agentes simultâneos aumentar.

A revisão foi aplicada à cena com SHA-256 `9301E13194116D5A639EEB6AE235B921A108C84C7240499322A89383E02C0D56`. A versão imediatamente anterior ao ajuste de colisões tinha SHA-256 `08B8A03B7E0792C2FD90E02AA6E7EC95DE675A9860C9D59F71ED7159D990C0D8`.
