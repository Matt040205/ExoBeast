# Solana · Sombras das nuvens

[Vídeo de 39 segundos](solana.mp4) · [Vista em 3440 × 1440](solana-12.png) · [Pacific](pacific-0.png) · [Câmera em transição](meio-80.png)

![Nuvens ao pôr do sol em Solana](sol-6.png)

## O que observar

| Tempo | Tomada |
|---|---|
| 0 a 12 s | Letreiro de Solana em tempo normal. Observe a deformação da silhueta das nuvens em relação às árvores. |
| 12 a 23 s | Duas câmeras no mesmo instante. Acima fica o céu isolado visto do cruzamento. Abaixo, o sol volta a alcançar a calçada da Civic Drive. O tempo do vento avança 4×. |
| 23 a 33 s | A sombra desliza pelas fachadas e coberturas do Vista Palms. Vento a 5×. |
| 33 a 39 s | Vista da Pacific em tempo normal. |

O vídeo usa 1.170 quadros de saída a 1280 × 720 e 30 fps. As capturas e medições foram feitas no Unity em uma cópia isolada da revisão `D113D7CDE071` do mapa. Uma edição paralela salvou a revisão `10512AFF8AA6` depois das capturas. O bloco de ambiente, o sol, sua transformação e o vínculo com o céu permaneceram idênticos. Alguns objetos da cidade podem ter mudado de lugar. A montagem não mede a taxa de quadros do jogo.

- **Escala e movimento.** [Antes](letreiro-antes.png) e [depois](letreiro-0.png) no mesmo enquadramento. O maior raio horizontal do banco principal à esquerda caiu de 455 para 221 metros. A distribuição mudou para abrir intervalos entre as torres. A trajetória compartilhada com a vegetação foi mantida. A deformação do volume varia em três escalas, com cisalhamento pela altura e condensação mais rápida.
- **Paleta.** Compare [a paleta roxa](sol-6-roxo.png) com [a atual](sol-6.png) na mesma geometria e fase. As bases recebem luz difusa rosada, os meios-tons são pêssego e os recortes claros têm cor de creme. A paleta não altera a opacidade usada para calcular a sombra.
- **Luz direta.** Na Civic, compare [sombra ativa](civic-166.png) e [projeção desligada](semcivic-166.png) na fase 166. Na [fase 205](civic-205.png) a luz voltou a atingir a faixa de pedestres. Veja também os prédios [com projeção](predios-140.png) e [sem projeção](sempredios-140.png) na fase 140.

## Ajustes

No [material Pacifico](../../../../../Assets/Mapas/Solana/Pacifico.mat), **Sombra das nuvens** vale 0,60. O valor 0 desliga a projeção sem desligar o céu. Com o padrão, a nuvem mais opaca pode tirar até 60% da parcela de luz solar nos pontos totalmente iluminados. A cor final ainda recebe a luz ambiente. **Deformação das nuvens** vale 1 na nova escala de 0 a 2. Em 0, a massa é transportada pelo vento sem alteração interna. Para reproduzir uma fase exata, use velocidade zero e ajuste o tempo inicial em segundos. Restaure a velocidade 1 e o tempo inicial 0 para o jogo.

## Projeção

[CeuSolana.cs](../../../../../Assets/Mapas/Solana/CeuSolana.cs) usa a direção atual da luz solar da cena e dois alvos R8 de 192 × 96, cerca de 36 KiB de dados de imagem. As câmeras compartilham a projeção quando o instante, a luz e a forma são iguais. O céu e a projeção percorrem o mesmo campo 3D em [NuvensSolana.shader](../../../../../Assets/Mapas/Solana/Resources/NuvensSolana.shader), com um passo fixo de referência para a projeção e sem calcular cor nesse passe. Um filtro suaviza as bordas no plano solar. A sombra não depende da visibilidade da nuvem na tela.

[LuzSolana.hlsl](../../../../../Assets/Mapas/Solana/LuzSolana.hlsl) projeta cada ponto 3D da superfície no plano perpendicular ao sol. Isso respeita a diferença de altura entre telhados e ruas. A atenuação diminui onde a própria cidade já bloqueia a luz. A integração alcança os materiais que usam `SombraSolana`, como ruas, prédios, copas, vegetação, troncos, água e fonte. Materiais externos que não usam esse cálculo, incluindo shaders próprios de personagens, ficam fora do efeito. O bake, o perfil de pós-processamento e a cena no disco foram preservados.

O teste de alinhamento comparou oito posições e doze fases. O centro do disco foi considerado visível quando os canais verde e azul da captura sem pós atingiram pelo menos 250/255. A classificação simples pelo centro do texel coincidiu em 92 de 96 casos. Nos 55 casos com oclusão até 25 ou a partir de 230 em 255, acertou os 55. As quatro diferenças ocorreram em transições parciais, onde o filtro integra uma área maior que o centro do disco. [Leituras de alinhamento](raios.csv).

## Custo medido

Player Windows, Unity 6000.3.10f1, Direct3D 12 e Radeon RX 9070 XT. A câmera renderizou em textura de 1920 × 1080 com o perfil Equilibrado e os objetos visuais da cidade. As duas condições usam as mesmas nuvens novas. Somente a projeção muda entre 0 e 0,60. Foram duas baterias com três rodadas por condição e cenário, 36 quadros de aquecimento e 144 medidos em cada rodada. Os percursos animados usam fases controladas. A subida é uma trajetória de teste.

| Cenário | Mediana sem projeção | Mediana com projeção | P95 com projeção | P99 com projeção |
|---|---:|---:|---:|---:|
| Pôr do sol | 1,91 ms | 1,94 ms | 2,45 ms | 2,89 ms |
| Civic Drive | 1,81 ms | 1,86 ms | 2,72 ms | 3,03 ms |
| Prédios | 1,81 ms | 1,90 ms | 3,02 ms | 3,21 ms |
| Giro | 2,58 ms | 2,65 ms | 4,75 ms | 5,83 ms |
| Subida | 2,62 ms | 3,12 ms | 6,98 ms | 8,03 ms |
| Construção no alto | 5,44 ms | 5,48 ms | 8,52 ms | 9,87 ms |

Cada condição teve um quadro acima de 16,67 ms entre 5.184. Os picos no giro foram 46,57 ms sem projeção e 20,51 ms com projeção. Não se repetiram na segunda bateria. O contador de GPU isolado retornou zero. Os intervalos incluem o custo total por quadro da cena visual sem HUD, combate ou apresentação ao monitor. As diferenças entre medianas incluem a variação do sistema e não são um custo exato de GPU. [Resumo](resumo.csv) e [dados por quadro](tempos.csv) usam perfil 0 para a projeção desligada e 1 para a ligada.

A saída do mapa zerou a força da sombra e liberou a textura nos dois testes. A reentrada voltou a usar o material Pacifico. O executável foi gerado com sucesso, com duas mensagens sobre marcadores de conflito já presentes na fonte Fraunces. Não houve erro de compilação do céu. A sincronização continua usando o relógio existente. Não foi repetido o teste entre clientes nesta revisão.

## Sombras das nuvens nas personagens

**Pendente até a entrega dos modelos 3D e materiais definitivos.** A projeção já funciona na cidade. A integração com as personagens ainda não foi implementada nem medida. O objetivo é que a mesma sombra atravesse a rua, o corpo e o rosto de cada personagem, respeitando a altura de cada superfície e o ângulo baixo do pôr do sol em `CenaMapaNOVO`.

### Integração proposta

1. Quando os modelos chegarem, conferir os materiais de pele, cabelo, roupas e acessórios nas versões jogáveis de [CharacterBase](../../../../../Assets/CoreScripts/Base/CharacterBase.cs) (`commanderPrefab`). Conferir também `towerPrefab` quando representar a mesma personagem. Identificar quais materiais já compartilham o cálculo de luz solar.
2. Reutilizar a projeção que [CeuSolana.cs](../../../../../Assets/Mapas/Solana/CeuSolana.cs) já calcula para a cidade. Consultar `TransmissaoSolana` em [LuzSolana.hlsl](../../../../../Assets/Mapas/Solana/LuzSolana.hlsl) com a posição mundial de cada fragmento da malha animada. Usar apenas a posição dos pés faria o corpo inteiro mudar de luz ao mesmo tempo.
3. Aplicar a transmissão uma única vez à luz direta do sol, preservando a iluminação ambiente, as emissões e os contornos. Se o material já chamar `SombraSolana`, a transmissão já está incluída. Se usar iluminação própria, seguir a mesma regra de transição nas áreas já sombreadas pelos prédios para evitar escurecimento duplo.
4. Manter o efeito neutro quando a projeção estiver desligada ou indisponível. Compartilhar o mapa existente entre personagens, sem gerar texturas por modelo ou transmitir dados adicionais pela rede.

### Validação quando os modelos estiverem disponíveis

- Na Civic Drive, congelar o vento e comparar as fases [166](civic-166.png) e [205](civic-205.png). Voltar à velocidade 1 e atravessar a borda da sombra andando. Conferir pés, rosto e cabelo em movimento, inclusive sob uma marquise.
- Verificar se as personagens continuam legíveis na rua e na câmera de construção. Comparar os jogadores local e remoto no mesmo ponto e instante. Confirmar que sair do mapa ou zerar **Sombra das nuvens** restaura a iluminação original.
- Medir o custo no Player com os modelos finais, mantendo o mesmo enquadramento e número de personagens com a projeção ligada e desligada. As medições da cidade acima não incluem essa integração.

## Reversão

[Cópia dos seis arquivos anteriores](anterior.zip). O conteúdo segue a estrutura de `Assets/Mapas/Solana`, incluindo `Resources`. Antes de restaurar, compare eventuais edições posteriores e mantenha os arquivos `.meta` existentes. Para testar apenas o custo da projeção basta ajustar **Sombra das nuvens** para 0.
