# Veículos de Solana

14 de dezembro de 2026 · [CenaMapaNOVO](../../../../Assets/Cenas/CenaMapaNOVO.unity) · [Inventário de posicionamento](veiculos.csv) · [Reflexos](../../VidrosSolana.md)

## Cinema Aurora

![Estacionamento com os três veículos do Mirage](aurora.jpg)

Em `Solana/Mobiliário urbano/03 Prefeitura e parque/Estacionamento/Veículos`, as três vagas ocupadas receberam as malhas e os materiais dos carros de `01 Comércio/Mirage`. Os originais continuam no Mirage. As instâncias do Aurora mantêm os identificadores da cena e os colisores ajustados às novas carrocerias.

| Vaga a partir do canteiro com o banco | Antes | Agora | Origem no Mirage |
| --- | --- | --- | --- |
| 1 | Compacto verde | Esportivo magenta | Carro esportivo 03 |
| 2 | Livre | Livre | — |
| 3 | Perua vermelha | Picape vermelha | Picape |
| 4 | Sedã branco | Esportivo azul | Carro esportivo 01 |
| 5 | Acessível, livre | Acessível, livre | — |

A faixa hachurada permanece livre. A comparação de dois bakes com a mesma iluminação isolou 184 pixels de diferença na máscara de contato e sombra distante. A atualização de `Sombras.png` se limita a esses pixels.

## Leste

![Sedã 04 na faixa livre](sedan.jpg)

O `Sedã 04` de `Solana/Mobiliário urbano/09 Trânsito externo/Leste/Horizonte` avançou 29,5 m na mesma faixa, de `(232.36, 19.996, 201)` para `(232.36, 19.996, 171.5)`. O nome da malha contém a posição de origem do importador. Para verificar a posição atual, use o Transform da instância. O sedã homônimo do Sul permanece na posição anterior.

Na [vista aérea](pista.jpg), a Torre 14 ainda ocupa parte da pista cenográfica do Leste. Essa faixa está livre junto ao sedã, mas permanece interrompida na altura do edifício.

## Verificação

- O levantamento cobriu 97 automóveis, dos quais 72 usam malhas geradas e 25 usam modelos FBX, além de seis ônibus. Os 103 aparecem no registro de vidros do Player. Só quatro entradas mudaram entre as duas execuções.
- A comparação das caixas das carrocerias com os triângulos do entorno acima de 16,5 cm da base e a consulta de colisores sólidos no Unity não indicaram outras interseções. Os três batentes do Aurora também passaram no teste de contato com as malhas. A menor separação horizontal entre as caixas de dois veículos foi de aproximadamente 73 cm.
- O CSV informa o centro visual e a folga vertical em metros em quatro pontos por veículo, um por quadrante em coordenadas mundiais. A distância ao piso visível considera a malha de superfície e a altura do Terrain. Os 412 pontos ficaram a até 2 cm da superfície. A última coluna registra os casos em que o raio de física encontra uma base mais baixa que a pista desenhada, com diferença superior a 22 mm.
- A inspeção visual usou o Player Windows local em DX12 a 1920 × 1080 e 3440 × 1440. O teste não incluiu uma partida multiplayer nem uma nova simulação de rotas. O laboratório voltou a registrar o conflito no asset de fonte Fraunces e a exceção de lobby na abertura direta do mapa, já documentados na [revisão anterior](../vidros/frota/README.md).
