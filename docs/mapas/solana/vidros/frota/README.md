# Frota e continuidade da cidade refletida

14 de dezembro de 2026 · CenaMapaNOVO · [Funcionamento e manutenção](../../../VidrosSolana.md) · [Inventário por veículo](veiculos.csv) · [Posições de teste](testes.csv)

## A avenida vista pela porta da Prefeitura

A câmera direta mostrava a cidade depois do cruzamento da Octane. A projeção principal interrompia os desenhos detalhados de 48 a 76 m após o plano do vidro. No atlas de apoio até os prédios começavam a desaparecer aos 37 m e sumiam aos 48 m.

![Mesma câmera antes e depois da revisão](avenida.png)

A vista detalhada agora continua com vias e fachadas até o limite de visão da câmera de origem. Os prédios distantes usam a forma simplificada das malhas da cidade, com cor de vértice, iluminação aproximada, profundidade e perspectiva atmosférica. O atlas também preserva a rua quando as duas capturas principais estão ocupadas. Asfalto e passeio recuperaram as cores do piso. O alcance do efeito sobre os vidros, a curva de transição, a resolução e a quantidade de câmeras continuam iguais.

[Comparação com o atlas isolado](apoio.png) · [Reflexo no para-brisa da linha 08](linha-08.png) · [Borda do para-brisa da picape em diagnóstico](picape.png)

Para reproduzir a porta, use a posição mundial `(113.09, 22.68, -80.73)`, mirando `(113.29, 22.68, -82.184)` com campo vertical de 55°. Para a vista direta, mire `(113.09, 22.68, -56)`. Os recortes comparam o Player antes e depois a 3440 × 1440. A porta também foi testada a 1920 × 1080.

## O que foi verificado nos veículos

- A revisão contabilizou 75 automóveis gerados, 22 automóveis texturizados e seis ônibus. Das 213 malhas de película do catálogo, só a da picape mudou na comparação binária da geometria. Três triângulos estreitos por picape compartilhavam a aresta com o vidro confirmado e tinham a mesma cor de máscara e orientação. As sete instâncias ganharam 21 triângulos ao todo. A frota passou de 2.850 para 2.871 triângulos, mantendo 780 planos.
- O desvio máximo medido das faces em relação ao plano associado foi de 12,01 mm. Os cortes específicos de 20 e 26 mm dos veículos permanecem suficientes para as malhas atuais.
- O teste percorreu os 780 planos e, separadamente, os 125 painéis dos ônibus, incluindo portas e o para-brisa bipartido. Cada posição final teve ao menos um pixel com fonte de reflexão no centro de 6 × 6 e zero pixels de falta de fonte detectados no quadro. O diagnóstico usa imagens de 448 × 252. As câmeras foram ajustadas onde colunas, letras ou barras cobriam a amostra. O CSV guarda os alvos finais. O teste mede cobertura e a inspeção visual por amostragem verifica o conteúdo.
- **Interferência de cenário corrigida.** Nesta captura, o `Sedã 04` de `09 Trânsito externo/Leste/Horizonte` ainda estava dentro da `Torre 14` do Centro financeiro/Norte, próximo de `(232.36, 20.70, 201)`. Os oito planos receberam uma fonte em câmeras internas. A [revisão de posicionamento](../../veiculos/README.md) registra a mudança do sedã e a troca dos três carros do Aurora depois deste inventário.

## Custo observado

Medianas do quadro completo em milissegundos, em Player local Windows, URP PC, DirectX 12 e Radeon RX 9070 XT. Cada caso usou 24 quadros de aquecimento e 36 ou 48 de amostra. Os valores incluem a cena e a execução do teste. A medição de GPU isolada retornou zero e foi descartada.

| Vista | Antes | Depois |
| --- | ---: | ---: |
| Porta da Prefeitura, 3440 × 1440 | 2,84 | 3,94 |
| Ônibus de frente, 1920 × 1080 | 3,50 | 4,16 |
| Estacionamento do cinema, 3440 × 1440 | 4,53 | 6,32 |
| Posto, 3440 × 1440 | 5,79 | 8,38 |
| Percurso de câmera, 3440 × 1440 | 7,28 | 7,67 |

A primeira tentativa, com mais geometria em detalhe, chegou a 26,24 ms no percurso. O resultado final usa as fachadas simplificadas. Elementos pequenos, árvores e atores continuam com alcance mais curto que os prédios. Os números variam com o equipamento e a carga da máquina. Os testes foram locais, sem vários clientes. O laboratório voltou a registrar o conflito da fonte Fraunces e a exceção de lobby ao iniciar direto no mapa, anteriores ao ajuste.
