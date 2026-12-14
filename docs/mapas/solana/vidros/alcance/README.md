# Alcance dos reflexos de Solana

14 de dezembro de 2026 · [Como funciona](../../../VidrosSolana.md) · [QA anterior](../qa/README.md)

[Comparação em movimento](afastamento.mp4) · [Vitrine a 27,5 m](vitrine-27m5.png) · [Vitrine a 35 m](vitrine-35m.png) · [Ultrawide a 30 m](ultrawide-30m.png)

![Vitrine a 35 metros antes e depois](vitrine-35m.png)

## O que mudou

No recuo em Full HD a versão anterior passou de 1792 × 1024 para 1024 × 576 por volta de 10 m e caiu para 576 × 324 perto de 25 m. A profundidade adicional da rua refletida também caía de 68 para 42 m aos 22 m. A 27,5 m o peso da captura na vitrine era 0,374 e saltava para 0,912 no meio metro seguinte. Aos 33,5 m, dois carros nas extremidades tomavam ambas as capturas.

Agora o recorte acompanha a área visível, com a mesma meta de densidade nas duas capturas. A projeção usa dimensões pares para preservar o centro dos texels. No recuo da vitrine, a relação horizontal de amostras por pixel foi 1,00 dos dois lados do antigo corte a 10 m e aproximadamente 1,55 dos dois lados do corte a 25 m. O limite físico da textura ainda se aplica quando uma fachada preenche a tela. O alcance adicional do fundo passa de 76 para 48 m em curva suave entre 36 e 80 m.

A seleção dá preferência à parte do painel que se vê na tela. Quando uma terceira orientação ganha prioridade, o plano anterior cede lugar à representação compartilhada da rua e o novo entra gradualmente. A curva é de 180 ms por etapa, com avanço máximo de 50 ms por quadro. Não há mistura de cores de quadros passados. Cortes de câmera e planos que saem inteiramente de vista não esperam essa curva. Os intervalos de distância da película estão em [Vidros de Solana](../../../VidrosSolana.md).

## Verificação visual

- Player isolado do mapa em Unity 6000.3.10f1, URP PC, Direct3D 12. Câmera principal com campo vertical de 53°, olhando em +X, com Y de 22,65 e Z de 17. O plano da loja fica em X de 128,657. A distância mencionada nas imagens é perpendicular ao plano.
- Em 1920 × 1080, 57 posições de 7 a 35 m com passos de 0,5 m. Em 3440 × 1440, 29 posições por sentido com passos de 1 m. Nas 115 amostras, o plano da vitrine manteve peso 1. O vídeo mostra recortes centrais na escala original a 11 amostras por segundo. A simulação ficou congelada para comparar os mesmos objetos.
- A fachada larga do prédio azul, vista de (139, 35, −148), passou a receber uma das duas capturas, mesmo com o centro da malha fora do quadro. Também foram conferidas vistas de uma casa, da Laundry e do estacionamento.
- [Transição na vista elevada](elevacao.mp4) com 36 posições em Full HD. O centro da fachada em (151, 35, −138) fica a cerca de 27 m no início e 105 m no final. O recorte vertical mostra o prédio e a rua. Com X fixo em 151, a câmera sobe de 53 a 105,5 m enquanto Z recua de −158 para −216,33 m. A reserva de textura se manteve em 1920 × 1024. Para o plano frontal, a densidade horizontal efetiva foi de 1,47, 1,15, 0,92 e 0,76 amostras por pixel nos quadros 10, 16, 20 e 24, contados de zero. O shader também reduz o peso da captura por distância.
- Em Y de 178 m o contador indicou zero capturas. Depois de descarregar o mapa não restou textura de espelho criada.

## Tempo por quadro

[Resultados das duas versões](tempos.csv) · Radeon RX 9070 XT. Em cada combinação, três repetições de 72 quadros com 24 quadros de aquecimento por repetição, três inimigos presentes e duas capturas. Foram 2160 quadros medidos por versão. As posições fixas de perto, meio e longe na planilha representam 7, 22,4 e 30 m. A medição inclui o intervalo inteiro entre quadros. O contador dedicado da GPU retornou zero.

| Recuo de 7 a 35 m | Mediana anterior | Mediana atual | P95 anterior | P95 atual |
| --- | ---: | ---: | ---: | ---: |
| 1920 × 1080 | 3,38 ms | 4,23 ms | 7,47 ms | 5,09 ms |
| 3440 × 1440 | 3,97 ms | 4,63 ms | 7,39 ms | 5,68 ms |

O custo mediano cresceu. No percurso, o percentil 95 caiu nas duas resoluções. Na vista fixa a 22,4 m em ultrawide, ele subiu de 3,77 para 5,83 ms. A memória indicada pelo Unity para o conjunto de alvos chegou a 80 MiB após abrir a vista ultrawide. O tamanho reservado é mantido até a liberação do mapa.

O ensaio usa uma sessão local com simulação parada. Não mede uma partida online. O build isolado concluiu com o conflito preexistente na fonte Fraunces. O início direto no mapa registrou a mesma exceção de lobby nas duas versões. Essas ocorrências ficaram fora da alteração dos vidros.
