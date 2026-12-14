# Solana • Reflexos simultâneos

Revisão de 14 de dezembro de 2026 para `CenaMapaNOVO`. [Funcionamento e manutenção](../../../VidrosSolana.md) · [Inspeção das 213 malhas](index.html) · [Inventário de cada objeto](cobertura.csv) · [Triagem completa](triagem.csv)

## Resultado visual

[Curva com os carros e a rua em 2560 × 1080](curva.mp4) · [Aproximação lado a lado](aproximacao.mp4) · [Extremo direito em 3440 × 1440](lateral.png) · [Octane](posto.png)

A parte superior de cada comparativo mostra o controle. A parte inferior usa os mesmos pontos de câmera no Player novo. Os vídeos reúnem quadros exportados pelo Unity. O ritmo da reprodução foi fixado em 24 e 10 quadros por segundo, respectivamente. Os tempos de execução foram medidos em uma rodada separada, sem gravar imagens.

![Três veículos nas vagas do Aurora](carros.png)

O teste abaixo desliga as duas capturas URP nas duas versões para isolar a imagem de apoio. Compare a bicicleta à esquerda, as estantes e o reflexo da personagem na livraria.

![Vitrine com as duas vagas prioritárias indisponíveis](vitrine.png)

## O que estava falhando

1. A grade antiga representava a rua com células de meio metro. Quando um plano perdia uma das duas capturas principais, a variação de definição ficava muito evidente. O novo atlas usa perspectiva e profundidade por plano, inclusive nos cantos do campo de visão. A textura de apoio recebe geometria nova a cada quadro. Geometria estática pode reutilizar os comandos de desenho se a projeção, os recortes, a máscara e a visibilidade continuam idênticos.
2. O agrupamento estático do Player deixava veículos parecidos sem identificação inequívoca. A cena processada agora guarda a referência original por renderer. Esse vínculo é criado no processamento da cena. O arquivo de cena, as malhas e os materiais originais permanecem intactos.
3. As janelas laterais de Blue Bay, Oceana, Coffee, Radio 98 e Music tinham um rebaixo menor. A verificação também passou a considerar a largura de 25 cm nesses modelos. A altura e o recuo continuam sendo verificados. O ajuste recuperou 260 triângulos em 130 painéis.
4. O recorte chegava ao limite visível da câmera e o filtro perdia contribuição na borda. O cálculo agora conserva margem na captura e no atlas. O filtro usa quatro leituras bilineares. A projeção acompanha a grade de pixels quando cabe em resolução nativa. O acabamento perde opacidade em ângulos quase tangentes para evitar linhas alternadas de um pixel.

## Conferência das malhas

O levantamento listou 4.197 componentes com malha, com 3.934 identificadores distintos de origem. A análise geométrica incluiu 3.931 malhas. As outras três pertencem ao efeito de rachadura do chão. A classificação combinou assinatura UV3, UV de carro, cores, dimensões, molduras, normais e comparação das películas com as faces de origem. O inventário do importador não registrou casos ambíguos. Os abrigos, pórticos, viadutos e reservatórios, incluindo a torre d'água Pacific, ficaram com os materiais originais.

| Grupo | Objetos com película |
| --- | ---: |
| Carros gerados e carros com UV | 75 + 22 |
| Ônibus | 6 |
| Casas centrais e residências do vale | 4 + 30 |
| Prédios e escritórios do vale | 8 + 2 |
| Torres, comércio misto e escritórios do centro | 41 + 26 + 8 |
| Comércio e serviços | 11 |
| Octane, peça ativa e matriz inativa | 2 |

Há 235 vínculos em 213 malhas distintas. Dos 235, 234 estão ativos e totalizam 26.200 triângulos de película. Com a matriz inativa, são 26.344. A conferência de 6.506 triângulos com assinatura explícita nas malhas únicas preservou o perfil e o sinal de cada face. A comparação entre o Editor e o Player usou a multiplicidade de cada combinação de nome de objeto, malha de origem e número de triângulos. Nenhuma combinação faltou ou sobrou. O controle anterior reconhecia 158 objetos no Player. A diferença é de 76 veículos e da loja ativa do posto.

A [galeria](index.html) contém quatro projeções por malha antes e com a máscara, com as instâncias listadas por nome, posição e material. É uma verificação da geometria disponível nesta versão. Os modelos futuros e superfícies sem indicação geométrica ou de material precisam de uma nova conferência. O [guia de marcação](../../../VidrosSolana.md#marcar-uma-fachada) descreve como marcar vidro em uma exportação nova.

## Campo de visão e troca de prioridade

O Player usou render targets com projeção da câmera ajustada para cada largura e altura. Foram exercitados 1280 × 960, 1366 × 768, 1920 × 1080, 1920 × 1200, 2560 × 1080, 2560 × 1440, 3440 × 1440, 3840 × 1080, 3840 × 2160 e 5120 × 1440. A [lista de posições, alvos e ângulos](cameras.csv) traz o campo horizontal calculado por projeção perspectiva a partir do campo vertical e da proporção. São formatos simulados na câmera. Nenhuma configuração do monitor foi alterada.

Nos [102 quadros de diagnóstico](enquadramentos.csv), os 40 primeiros combinaram quatro cenas com os dez formatos. Vieram em seguida 20 posições adicionais e 42 quadros de rotação. O maior enquadramento pediu 64 planos. Nenhum excedeu a capacidade. A contagem procurou pixels com R e B acima de 203 e 190, respectivamente, e G abaixo de 63. O diagnóstico em magenta indica uma película presente sem a fonte de apoio necessária. Foram zero detecções. Uma superfície ausente do catálogo ficaria fora desse teste, por isso a conferência de malhas foi separada.

O [trajeto de ida e volta](transicao.csv) acompanhou as equações dos planos, mesmo quando uma vista trocou de índice. Em 720 quadros, cinco planos se alternaram nas duas vagas. Houve 236 quadros com pelo menos uma mistura intermediária e o maior avanço de peso por plano foi de 5,19 pontos percentuais entre quadros consecutivos. A seleção conserva as duas vagas URP. A saída e a entrada passam pelo atlas e usam o relógio real, inclusive com a simulação parada. Os dois tempos de 0,32 s são nominais. Cortes reais de câmera reiniciam o histórico. O monitoramento mede pesos de composição e não substitui a inspeção de cor e oclusão.

## Estabilidade

A câmera de teste isolou a vitrine a aproximadamente 18 m com o céu e a simulação pausados. O recorte ocupa x de 440 a 1429 e y de 492 a 656 em Full HD. A máscara de superfícies selecionou cerca de 106,7 mil pixels. Uma reversão mede a parcela da alteração de RGB que voltou ao valor anterior no terceiro quadro. Para três amostras A, B e C, aplica-se `(d(A,B) + d(B,C) − d(A,C)) / 2 > 8`, com distância média absoluta nos canais de 8 bits.

| Trajeto | Quadros | Reversões antes | Reversões agora |
| --- | ---: | ---: | ---: |
| Imóvel | 21 | 1.554 | 0 |
| Lateral de 5,5 cm | 27 | 5.432 | 476 |
| Aproximação de 1,8 m | 31 | 10.677 | 42.160 |

Na câmera parada, o recorte de vidro ficou idêntico ao longo dos 21 quadros. No deslocamento curto a redução foi de 91,2%. Em avanço rápido, letras, livros e grades mais nítidos atravessam o mesmo pixel em sequência. A métrica bruta piorou nesse percurso e mistura movimento real com cintilação. Como verificação adicional, contei luminâncias que saíram em mais de oito níveis da faixa observada nos dois quadros vizinhos, numa área de 7 × 7. Essa contagem passou de 441 para 638 na aproximação e de 1.450 para 20 no deslocamento curto. Ainda pode haver cintilação de detalhes finos em movimento. Com o teste de vizinhança, o maior grupo de pixels contíguos com variação no trajeto lateral caiu de 130 para 3. No avanço restaram linhas verticais de um ou dois pixels de largura em alguns caixilhos. A tentativa com quatro amostras de cobertura elevou a memória medida a 117 MiB e aumentou as ocorrências na vizinhança na aproximação. Foi descartada. O atlas mantém as formas da rua e elimina a alternância espontânea observada com a câmera parada.

## Custo e limites

Unity 6000.3.10f1, Windows, Direct3D 12, perfil PC e Radeon RX 9070 XT. [Dados por vista](desempenho.csv). Foram seis trajetos ou posições por resolução, dois ciclos com 24 quadros de aquecimento e 72 medidos por caso. As 2.592 amostras de cada versão representam intervalos entre quadros do Player, incluindo a cena e o controlador do teste. O contador de tempo exclusivo de GPU retornou zero nessa execução e foi descartado.

| Resolução | Mediana anterior | Mediana atual | P95 anterior | P95 atual |
| --- | ---: | ---: | ---: | ---: |
| 1920 × 1080 | 3,76 ms | 5,30 ms | 6,41 ms | 7,63 ms |
| 3440 × 1440 | 4,24 ms | 5,99 ms | 7,55 ms | 9,58 ms |
| 5120 × 1440 | 4,60 ms | 6,65 ms | 8,23 ms | 10,24 ms |

Em 3440 × 1440, os três carros do cinema passaram de 4,19 para 4,88 ms na mediana. A travessia passou de 4,53 para 6,86 ms. O maior custo adicional na série foi de 3,34 ms no deslocamento em 5120 × 1440. São diferenças entre medições do cenário completo, sujeitas à variação da máquina.

O orçamento da rua é de 72 MiB de cor e profundidade. O sistema anterior podia usar duas grades de 37,5 MiB quando havia atores. As duas vistas URP reservam juntas até 60 MiB em Full HD ou 80 MiB nas larguras maiores testadas. O atlas limita os recortes a 96 planos e reduz a escala coletiva se necessário. O limite de desenho da rua de apoio considera a distância depois do ponto de reflexão. Essa camada aproxima a iluminação e cobre geometria opaca, incluindo personagens. Transparências, partículas, efeitos de habilidades e o segundo vidro detalhado dependem da seleção URP. O rio continua com orçamento independente.

O teste usa a cena carregada em cópia isolada, cliente local, personagem carregada e três inimigos. Os testes do vidro registraram a liberação dos alvos ao sair do mapa. O build terminou com sucesso. Há mensagens anteriores sobre conflito no asset da fonte Fraunces e sobre `LobbyManager.GetOrderedMembers` no atalho que carrega o mapa sem passar pelo lobby. Na reconexão ao Editor houve uma mensagem do transporte MCP sobre um objeto descartado. A conexão voltou e a validação da cena informou zero problemas. A revisão não alterou esses sistemas. Não houve partida multiplayer real nem medição em outros modelos de GPU.
