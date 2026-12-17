# Solana · Correnteza, sedimentos e reflexos do rio

[Voltar à iluminação da cidade](../README.md)

![Água turva e reflexo do viaduto com a nova correnteza](fluxo-viaduto.png)

## Travessia e contato em 16 de dezembro de 2026

Na cena `CenaMapaNOVO`, ajuste a imersão em `Mapa/Water → LimiteRioSolana → Profundidade`. O valor de 0,25 m é a distância da superfície à base da cápsula em repouso no canal. A animação desloca as botas alguns centímetros em relação a essa referência. Nas margens, o personagem acompanha o terreno e o concreto de `COL Arroyo`. A versão que devolvia o jogador à margem é histórica.

O apoio é uma malha de colisão gerada uma vez por partida. Ela usa a camada `Ignore Raycast` com colisões restritas a `Player` e `PlayerEmDash`. A altura compensa a margem de contato do CharacterController local. A paisagem, o terreno, a ponte, os caminhos do NavMesh e o mapa de profundidade continuam usando o leito original. O limite inferior da câmera de exploração atua perto da superfície. A saída do Cinemachine também protege o plano de corte durante transições.

`OndasRio.cs` transmite ao shader do rio os contatos dos pés, a velocidade e a intensidade de entrada na água. O rastro em V se alarga com a corrida. A espuma, a transmissão de cor perto das botas e as gotas de `Resources/RespingosRio.shader` são efeitos locais. O shader `AyameCel.shader` aplica uma pequena distorção e uma tonalidade fria só nos trechos imersos. Esses efeitos dispensam mensagens de rede.

Na cópia de teste em Play Mode, a Ayame 02b atravessou a partir da rampa Aqua e correu 44 m em cada sentido sob o viaduto. O controlador da camada Enemy alcançou o fundo original, a 2,33 m da superfície no teste no canal sul. O raio com a máscara de construção atingiu o terreno sob o viaduto. Houve teste de salto, aterrissagem, ponte e câmera baixa. O ensaio foi local, sem clientes remotos e sem build.

## Histórico da água do canal em 14 de dezembro de 2026

A superfície de `Mapa/Water` continua turva. As ondulações maiores ficaram mais baixas e os reflexos se dividem em traços curtos. A corrente perde velocidade perto da margem e se desvia em torno de pedras e pilares. A descarga do Arroyo forma uma faixa de sedimentos que se abre rio abaixo. Na beirada rasa, a água deixa aparecer até 25,5% da cor do terreno ou da rampa já desenhados.

O [shader](../../../../../Assets/Mapas/Solana/Rio.shader) usa a profundidade e a direção de `Fundo.png` junto da distância à margem em `Ribeira.png`. O desvio da água e a recirculação atrás de obstáculos são aproximações visuais. Os fios de espuma, as folhas, os papéis e as garrafas são detalhes de superfície. A posição da descarga parte de X 22,45 e Z −9,17 e deve acompanhar mudanças na rampa.

### Controles do [material Rio](../../../../../Assets/Mapas/Solana/Rio.mat)

| Controle | Valor | O que observar |
| --- | ---: | --- |
| Correnteza | 0,93 | Velocidade da água, dos resíduos e da espuma. |
| Ondulação | 0,91 | Inclinação da superfície que deforma os reflexos. |
| Sedimentos | 0,77 | Variação entre tons de oliva, cinza e terra. |
| Reflexo da paisagem | 0,92 | Silhueta do viaduto e árvores na água. |
| Caminho do sol | 1 | Brilho do poente nas cristas das ondas. |
| Espuma nas margens | 0,91 | Intensidade global da espuma, inclusive nos rastros. |
| Fios de espuma na corrente | 1 | Fragmentos que atravessam o canal. |
| Película de óleo | 1 | Variação de cor em manchas na água lenta e na descarga. |
| Resíduos flutuantes | 0,86 | Visibilidade de folhas, papéis e garrafas. Zero desativa a camada. |

### Reação aos jogadores

[OndasRio.cs](../../../../../Assets/Mapas/Solana/OndasRio.cs) se conecta ao rio ao carregar a CenaMapaNOVO em execução. A cada 0,35 s, procura até quatro jogadores ativos com a tag `Player` e um `CharacterController`. Lê o centro e a altura da cápsula mesmo quando o controle remoto está desabilitado. O contato com a altura da superfície abre um anel por 1,35 s. O deslocamento gera um rastro em V e dispersa sedimentos. O shader reduz esses efeitos entre 29 e 44 metros. A reação é visual e local, sem mensagens de rede nem alteração de colisões.

### Verificação

- Oito câmeras fixas na cópia da CenaMapaNOVO, com as mesmas posições e fases do céu antes e depois, em Unity 6000.3.10f1 e DirectX 12. Foram capturados 460 quadros por versão a 30 quadros por segundo de vídeo no viaduto, nas pedras, na rampa e no poente.
- O ensaio de contato no Editor usou a altura e o centro da cápsula de `Player 1`, com controle desabilitado. Foram verificados entrada, deslocamento a 4 m/s, parada e limite de quatro rastros simultâneos. Partida multiplayer, build e custo em GPU ainda não foram medidos nesta revisão.
- O shader compilou com o mesmo aviso anterior em `TransmissaoSolana` de `LuzSolana.hlsl`. Os resultados de desempenho e as imagens abaixo registram a revisão anterior.

## Histórico de reflexos e espuma

[Vídeo da revisão anterior · 26 s](rio.mp4) · [Poente em 1080p](poente.png)

![Reflexo do poente na curva do rio antes do ajuste de correnteza](poente.png)

### Personagens e efeitos próximos

Na [revisão de 14 de dezembro](../../vidros/qa/README.md), uma vista planar de 576 × 324 passou a fornecer a ação próxima à superfície. O cenário recorta os atores por profundidade. A contribuição diminui entre 25 e 48 metros da câmera e acompanha a inclinação das ondas. O perfil `Ribeira.png` continua responsável pela paisagem. [Cena anterior](../../vidros/qa/rio-antes.png) · [Cena daquela revisão](../../vidros/qa/rio-depois.png) · [Camada de ação](../../vidros/qa/rio-acao.png)

### Comparação anterior na CenaMapaNOVO

Cada par usa a mesma posição, o mesmo campo de visão e a mesma fase do céu. A água anterior seguia o tempo do Editor, por isso a posição de cada onda varia. O vídeo reúne seis movimentos de câmera renderizados no Unity a 30 quadros por segundo de vídeo.

| Trecho | Antes | Agora |
| --- | --- | --- |
| Poente em água aberta | ![Antes do ajuste no poente](trilha-antes.png) | ![Faixa de sol entre as ondas](trilha.png) |
| Curva sombreada | ![Antes do ajuste no bosque](sul-antes.png) | ![Reflexo das margens e claridade do horizonte](sul.png) |
| Viaduto | ![Antes do ajuste nos arcos](canal-antes.png) | ![Arcos e margens refletidos](canal.png) |
| Rampa do Arroyo | ![Antes do ajuste da espuma na rampa](espuma-antes.png) | ![Fios de espuma no concreto](espuma.png) |
| Pedras | ![Antes do ajuste nas pedras](pedras-antes.png) | ![Contato em torno das pedras](pedras.png) |
| Vista elevada | ![Antes na vista elevada](aereo-antes.png) | ![Vista elevada atual](aereo.png) |

### Controles da primeira revisão

Em `Mapa/Water`, o [material Rio](../../../../../Assets/Mapas/Solana/Rio.mat) usa o [shader do rio](../../../../../Assets/Mapas/Solana/Rio.shader). Na primeira revisão, reflexo, caminho do sol e espuma começavam em 1. A tabela no início da página registra os valores atuais.

- **Reflexo da paisagem** regula as cores das margens, do céu e do viaduto. A vista de cima favorece a leitura do leito.
- **Caminho do sol** regula a faixa de luz na direção do sol da cena. As ondulações dividem o brilho em traços. A incidência direta enfraquece à sombra. A claridade difusa do poente continua visível em ângulos próximos.
- **Espuma nas margens** regula os fios e fragmentos animados. A largura segue a distância horizontal ao contato com o terreno, a rampa e os obstáculos. O detalhe diminui com a distância da câmera.

A animação usa o relógio do céu quando disponível. A transmissão das nuvens muda o brilho na superfície. Compare a [projeção ligada](encoberto.png) e o [controle com a projeção desligada](controle.png) na fase 270 s, com as mesmas ondas.

## Quando a margem mudar

Com a cena aberta fora do Play Mode, use o menu **Tools → ExoBeast → Solana**.

1. Se o leito ou a rampa mudou, execute **Atualizar profundidade do rio** para recalcular `Fundo.png`.
2. Depois de mover pedras, vegetação ou construções junto ao canal, execute **Atualizar reflexos do rio**. O [gerador do Editor](../../../../../Assets/Editor/Solana/SolanaReflexosRio.cs) atualiza [Ribeira.png](../../../../../Assets/Mapas/Solana/Ribeira.png), que reúne os dois perfis de cor e a distância no canal alfa. Preserve o alfa, a amostragem linear e as dimensões de 2048 × 384.
3. Confira a margem de perto e a curva a partir da ponte. O modelo dos arcos usa as coordenadas do viaduto em `span`. Mudar o viaduto exige revisar esses valores.

O shader consulta os perfis com a direção refletida e uma estimativa da distância até a margem. A representação é aproximada, especialmente ao longo do canal. Os perfis são estáticos e não incluem o movimento de personagens e veículos. As câmeras de captura existem apenas no comando de Editor. A textura RGBA32 com mipmaps ocupa cerca de 4 MiB. A renderização continua em uma passagem de água.

## Validação de 13 de dezembro de 2026

Cópia isolada da cena no Unity 6000.3.10f1, DirectX 12, Radeon RX 9070 XT. Em 1920 × 1080, cada valor representa a mediana de 27 médias de lote em três rodadas por versão. Cada lote usou 24 chamadas a `Camera.Render` com a cena ou 160 com a camada de água isolada. Houve sincronização com a GPU nos limites dos lotes. Os tempos incluem o custo do Editor e da câmera.

| Enquadramento | Antes, ms | Agora, ms | Diferença, ms |
| --- | ---: | ---: | ---: |
| Água isolada no poente | 0,906 | 0,951 | +0,044 |
| Água isolada na rampa | 0,988 | 1,000 | +0,012 |
| Cena na curva sul | 7,503 | 7,315 | −0,188 |
| Cena no viaduto | 7,627 | 8,015 | +0,388 |
| Cena na rampa | 4,486 | 4,406 | −0,080 |

Diferenças calculadas antes do arredondamento. Houve variação na cena completa, sobretudo no viaduto. Os valores isolados são a referência mais direta para o custo da mudança. Não foi medido o desempenho em uma build ou partida multiplayer.

O Editor principal importou os arquivos e confirmou as referências a `Fundo` e `Ribeira`. O diagnóstico de shader na cópia isolada mostrou o mesmo aviso sobre possível variável não inicializada em `TransmissaoSolana` antes e depois da mudança. Nenhum erro de compilação foi identificado. A cena, a iluminação, o céu e a configuração da URP permaneceram intactos.
