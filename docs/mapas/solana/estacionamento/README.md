# Estacionamento do Solana Park

O pátio entre a quadra e as fachadas do Beach e do Café Luna tem quatro vagas paralelas de 6,16 × 2,60 m. A picape e o esportivo permanecem no lugar. A área hachurada ao lado do esportivo fica livre para circulação, e o extremo oeste fica reservado para manobras. A faixa se alinha ao vão entre os canteiros, em X = 61,045 m.

![Pátio reconstruído em vista superior](patio.jpg)

## Comparações

Na [planta](alto.jpg), a primeira vista é histórica e a segunda mostra a reconstrução. Nos pares abaixo, o estado anterior fica à esquerda. As duas versões foram capturadas com a mesma câmera no player de teste.

| Trecho | O que conferir |
| --- | --- |
| [Acesso a partir da rua](rua.jpg) | A guia baixa acompanha a curva. As setas distinguem os dois sentidos de circulação. |
| [Travessia a partir do café](cafe.jpg) | O piso tátil e as barras formam um caminho contínuo até a quadra. As antigas divisórias desaparecem da calçada. |
| [Manobra no fundo](destaque.jpg) | A seta de retorno e as cinco listras nas cores da quadra ficam fora da primeira vaga. |

## Manutenção

- Em [Vias.asset](../../../../Assets/Mapas/Solana/Vias.asset), o rebaixo fica em `Asfalto 1 -2` e a rampa de colisão em `Passeio 1 -2`. Se substituir as vias, preserve os dois trechos. A boca do acesso segue a direção (−0,60, −0,80) em XZ a partir do centro da curva (90,36, −102,76). Para conferir a junção, lance um raio vertical em X = 84,66 e Z = −110,36. A rampa deve aparecer acima do terreno, perto de Y = 20,06.
- [Urbanismo.hlsl](../../../../Assets/Mapas/Solana/Urbanismo.hlsl) define o contorno, a curva de raio 4 m, a faixa de circulação de 4,64 m e a pintura. [Bairro.shader](../../../../Assets/Mapas/Solana/Bairro.shader) aplica o desenho às superfícies sobrepostas e neutraliza as antigas marcações de vértice. [Alameda.hlsl](../../../../Assets/Mapas/Solana/Alameda.hlsl) preserva o passeio nas bordas do gramado.
- [TravessiaSolana.cs](../../../../Assets/Editor/Solana/TravessiaSolana.cs) recupera colisores ativos das vias que perderam a forma física ao reimportar. A verificação ocorre no editor com `CenaMapaNOVO` aberta.

## Verificação

No player Windows com DirectX 12, 185 amostras na entrada e 41 na travessia encontraram piso. Na entrada, a maior diferença vertical entre amostras consecutivas, tomadas a cada 25 cm, passou de 8,4 para 2 cm. O controlador do personagem fez três trajetos em cada sentido pelo acesso e mais três em cada sentido pela faixa, sem contato lateral nem perda de chão. Os carros são cenográficos. A verificação não simulou direção de veículos.
