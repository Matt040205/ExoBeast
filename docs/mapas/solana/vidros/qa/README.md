# Reflexos na CenaMapaNOVO · QA de 14 de dezembro de 2026

[Guia de integração](../../../VidrosSolana.md) · [Vitrine em movimento](vitrine.mp4) · [Caminhada com a câmera do jogador](caminhada.mp4) · [Giro na esquina](esquina.mp4) · [Medições](tempos.csv)

**Resultado no Player.** O letreiro VIDEO 99 ganhou definição sem inverter as letras. As plantas dos canteiros recuperaram o recorte e a cor, Ayame deixou de aparecer como uma silhueta lilás e os vidros dos carros agrupados voltaram a receber a película. A referência mais exigente continua sendo a esquina, em que várias fachadas disputam duas vistas precisas. A cobertura de efeitos tem ressalvas descritas na seção de combate.

| Vitrine Pizza Club | Antes | Depois |
| --- | --- | --- |
| 3440 × 1440 | [![Antes, Ultrawide](vitrine-ultra-antes.png)](vitrine-ultra-antes.png) | [![Depois, Ultrawide](vitrine-ultra-depois.png)](vitrine-ultra-depois.png) |
| 1920 × 1080 | [Abrir original](vitrine-1080-antes.png) | [Abrir original](vitrine-1080-depois.png) |
| Fonte isolada, sem composição | [768 × 432](fonte-antes.png) | [2560 × 1024](fonte-depois.png) |
| Câmera de partida, Cinemachine | [Antes](jogo-antes.png) | [Depois](jogo-depois.png) |

## 1. Origem e reprodução

Testes em Windows, Unity 6000.3.10f1, Direct3D 12, Radeon RX 9070 XT. O projeto resolve URP e VFX Graph 17.3.0 e Cinemachine 3.1.4. O perfil PC usa `meuURP` e `PC_Renderer` em Deferred. HDR ativo, escala 1, MSAA 1, câmera sem AA e sem resolução dinâmica. A cena usa pós-processamento. As vistas dos espelhos não repetem o pós. A iluminação, os modelos e as configurações globais de renderização foram preservados.

| Família | Caminho observado | Diagnóstico e decisão |
| --- | --- | --- |
| Vitrine, casa, prédio, carro | Malha → catálogo `Vidros` → película por face → duas vistas planares e grade 3D → `PeliculasSolana` após os opacos | A primeira perda estava na fonte. A projeção usa o plano real, com recorte sobre as faces coplanares. A composição conserva as quatro tonalidades e Fresnel. |
| Outras orientações | Rua fixa e objetos opacos móveis → grade de 320 × 96 × 320 células → busca pelo raio refletido | Cada célula mede 50 cm. Corrigidos o uso do atlas de cor do Bairro e a interpretação do alfa de vento. Geometria fina e transparências têm menos fidelidade nesta fonte. |
| Água | `Fundo.png` e `Ribeira.png` → perfil lateral, arcos e céu → ação próxima → inclinação das ondas, brilho solar e espuma em `Rio.shader` | Os perfis não contêm atores. A captura dinâmica complementa o perfil. A identidade da água continua dependente da direção do sol. |
| Metal pintado, fachadas opacas, lâmpadas e placas | Cores de vértice ou atlas → `Bairro.shader` → luz, brilho direcional e emissão | A bicicleta é um alvo do reflexo. Seu próprio brilho é especular. A pintura e as letras pintadas continuam no material de origem. |
| Horizonte distante, oceano e fonte decorativa | Cor e movimento próprios de `Pacifico` e `FonteBlueBay` | Inspeção de código. Sem alteração de material ou aprovação visual específica dessas duas famílias. |

Os caminhos de vidro e rio não usam SSR, cubemaps ou Reflection Probes como fonte da imagem da rua. Os alvos planares usam filtro bilinear, sem compressão, mipmaps ou histórico temporal e com amostragem no nível zero. Não há mapa de rugosidade ou normal perturbando a projeção dos painéis. As ondulações da água são intencionais.

**Câmeras.** A referência recebida foi tirada na Scene View. Reproduzi o conjunto Pizza Club e Records com o letreiro, bicicleta, canteiros, mesas e meio-fio. A [vista da rua](rua.png) ajuda a localizar os alvos. A [Scene View aberta após a recompilação](editor.png) tem outro enquadramento e nenhum jogador. As imagens de comparação vêm da Main Camera no Player, renderizada para uma textura para isolar a cena do HUD.

- Frontal em (121,60 · 22,24 · 17,50), olhando para +X, FOV vertical de 42°. Ayame está atrás da câmera, em (119,35 · 21,33 · 15,00). Use zoom de 100% nos PNGs para conferir as letras, os aros e as folhas. As fontes isoladas ainda estão na orientação da câmera auxiliar. O preto pode corresponder ao fundo sem cobertura. O céu e o tingimento entram no receptor.
- Na [caminhada](caminhada.mp4), a Cinemachine acompanhou o personagem por 36 deslocamentos de 6,5 cm com o CharacterController. Houve 18 leituras em 3440 × 1440, reduzidas para o vídeo. A posição inicial da câmera foi aproximadamente (118,50 · 23,076 · 16,40), rumo +X, FOV 60°. O controle de colisão ficou ativo. Os demais enquadramentos foram impostos à mesma Main Camera para repetir as posições.
- [Percurso original](percurso-anterior.txt), [trajetos adicionais](percurso-controle.txt) e [frontal após a materialização](percurso-cotejoA.txt). Para as linhas de câmera, as colunas são nome, largura, posição XYZ, alvo XYZ, FOV, número de amostras e, quando presente, posição e alvo finais. A altura é 1080 para 1920 e 1440 para 3440. As outras larguras usam 16:9. Os arquivos documentam os comandos de laboratório. O controlador de QA ficou fora do jogo entregue.

## 2. Definição e custo da captura

O limite antigo era 768 × 432, com queda para 384 × 216 quando a área era menor ou havia 32 submalhas móveis próximas. Assim, a fachada podia receber o mesmo número de amostras em ambas as telas. Os degraus das listras e letras já estavam na textura bruta. Nenhum filtro posterior recuperaria a forma original.

O plano próximo dominante passou a 1792 × 1024 no caso Full HD e 2560 × 1024 em Ultrawide. A textura é HDR quando disponível. Os demais níveis são 1024 × 576, 576 × 324 e 320 × 180. A área do recorte, a distância e a largura da câmera determinam o nível. A contagem de atores deixou de reduzir a resolução. Uma primeira captura URP ampla trouxe geometria distante demais. Limitar o volume visível independentemente da matriz oblíqua reduziu o trabalho mantendo a rua do lado oposto.

## 3. Materiais, máscaras e água

| Controle | Antes | Depois | Leitura |
| --- | --- | --- | --- |
| Sedã em (97,78 · 20,82 · 13,23) | [Máscara ausente](mascara-antes.png) | [Máscara verde](mascara-depois.png) | No executável a malha estava combinada e o renderer usava matriz de mundo com translação zero. A correspondência agora depende de submalha, contagem de índices e limites transformados. |
| Vidro automotivo | [Antes](carro-antes.png) | [Depois](carro-depois.png) | A janela traseira reflete o prédio. Lataria e rodas mantêm a pintura. A lateral pode estar na grade aproximada. |
| Residência | [Antes](casa-antes.png) | [Depois](casa-depois.png) | Suavidade residencial, molduras e floreiras preservadas. |
| Laundry | [Antes](predio-antes.png) | [Depois](predio-depois.png) | Quina comercial em distância média com duas orientações. |
| Ponte | [Antes](ponte-antes.png) | [Depois](ponte-depois.png) | Permanecem arcos, cor do canal e variação das ondas. |
| Margem, câmera (21 · 13 · −11) | [Antes](rio-antes.png) | [Depois](rio-depois.png) | [Ação extraída](rio-acao.png). Personagem posicionada para QA em (21 · 10,95 · −6), sem simular navegação em água. |

A pintura auxiliar única excluía transparentes e ignorava propriedades de alguns shaders. As vistas selecionadas usam a URP com os materiais reais e profundidade. Copas e vegetação conservam recorte alfa e o deslocamento do passe original. O relógio e a sombra das nuvens são preparados antes da captura. Os passes da câmera principal são inseridos depois para evitar que o renderer os consuma prematuramente. A segunda fachada usa uma película angular com horizonte, nuvens e sol a até 44 m da câmera refletida. Não há abertura recursiva de outras vistas.

O rio usa uma textura de 576 × 324 perto de atividade detectada. Os sólidos da cidade escrevem apenas profundidade e cor transparente nessa vista. A contribuição diminui entre 25 e 48 m. Uma nova geração isolada do perfil de 2048 × 384 devolveu o mesmo canal de distância à margem, com diferenças RGB pequenas (PSNR de 37,5 a 41,8 dB por canal). O arquivo original foi preservado. O ensaio não certifica cada ponto da margem.

## 4. Personagens e efeitos

A validação usou host local, equipe de teste e as habilidades reais acionadas por `Ability.Activate`. A primeira onda tinha três inimigos ativos. A preparação foi abreviada no laboratório. As emissões foram consultadas na criação, em amostras intermediárias e após a dissipação. Os tempos de simulação, partículas e poses não são determinísticos entre processos. O percurso comparável usa o céu fixado na mesma fase. A validação não inclui o fluxo integral de input ou o lobby remoto.

| Personagem | Ações exercitadas | Evidência e limite |
| --- | --- | --- |
| Ayame | Lâmina Cortante, Paz de Espírito, Dança das Nove Caudas | [Corpo visível fora do enquadramento direto](visivel.png) e [obstáculo no caminho refletido](oclusao.png). Os emissores de cura foram detectados. Não foi possível distinguir cada partícula da cura no original. |
| Sylvi | Voo Gracioso, Perseguindo as Presas, Caçadora Noturna | [Origem](voo-direto.png), [textura](voo-fonte.png), [vidro](voo-vidro.png) e [jogo](voo-jogo.png). Penas e rastros verdes aparecem na captura. [Parede](voo-parede.png) oculta o corpo. Partículas entre a parede e o vidro ainda podem aparecer. [Após o efeito](voo-fim.png). Voo requer estado aéreo. |
| Coral | Bomba de Spray, Mergulho na Tinta, Obra-Prima do Caos | O mergulho ocultou a personagem nas duas vistas. CaminhoInk, SmokeVFX e UltInk apareceram no inventário em execução. Não se confirmou visualmente cada saída do VFX Graph. |
| Brunnhild | Postura de Baluarte, Aqui Não, Temor Sísmico | A postura falhou fora de contato com o piso e foi reativada no solo com posicionamento controlado. O corte no chão gerou emissores. O detalhe visual individual permanece sem aprovação. |

[Registros das ativações e dos emissores](habilidades.txt). As 12 ações aceitaram ativação ao menos uma vez. A prova visual mais forte é Voo Gracioso. Nenhuma habilidade ou prefab de combate foi alterado. As câmeras auxiliares preparam os VFX e usam a fila transparente da URP. A grade das demais orientações continua limitada à geometria opaca. Efeitos que dependem da cor ou profundidade copiada da câmera, decals especiais e transparências de ordenação complexa ainda exigem verificação individual.

## 5. Estabilidade

O [vídeo lateral](vitrine.mp4) reúne 41 posições, de Z 18 até 12, com 1280 × 720 por metade. A [caminhada](caminhada.mp4) mostra a câmera seguindo Ayame. O [giro](esquina.mp4) usa 27 direções e a volta rápida foi amostrada em sete. Os vídeos são sequências de capturas com cadência de apresentação definida para inspeção. Não medem FPS.

Nas 17 posições de ida em Full HD e 17 de volta em Ultrawide, o plano principal ficou em X 128,657, normal −X, peso de composição 1. O segundo plano mudou sem substituir a vitrine principal. Não identifiquei salto de escala entre painéis coplanares nesse trecho. Continuam presentes degraus finos em diagonais e possível diferença de nitidez quando outra direção perde a vaga planar. A composição recua para a grade nas bordas e na disputa de prioridade. A segunda imagem refletida é aproximada. [Planos da vitrine](planos-vitrine.txt) e [seleção na esquina e no percurso](planos-percurso.txt).

Na [construção](construcao.png), a câmera chegou a Y 201, com zero receptores e zero capturas. Na [volta](volta.png) retomou sete receptores e duas vistas. Também foram amostradas subida e descida controladas, aproximação oblíqua, recuo, mudança de orientação junto ao estacionamento e passagem pela margem.

## 6. Desempenho e persistência

Player local em lote, sincronização vertical desligada, sem limite de FPS, sem gravação de PNG durante os blocos cronometrados. Cada condição teve três rodadas com 24 quadros de aquecimento e 72 amostras por rodada. São 6.912 amostras de quadro no total. A versão com reflexos antigos ligados serve como controle. A sequência principal executou a versão corrigida primeiro. A sequência de veículo e água inverteu a ordem. As poses estáticas têm o tempo pausado. A onda avançou com três inimigos e duas ativações. A prova de água com personagem manteve quatro inimigos e o tempo pausado.

| Caso | Full HD, mediana em ms | Ultrawide, mediana em ms | P95 final em ms, Full HD / Ultrawide |
| --- | --- | --- | --- |
| Vitrine | 2,349 → 3,048 | 3,785 → 4,766 | 3,529 / 4,918 |
| Esquina | 4,905 → 5,544 | 5,850 → 6,551 | 6,342 / 7,590 |
| Casa | 2,084 → 3,152 | 2,801 → 3,535 | 3,436 / 4,354 |
| Carro | 2,304 → 2,896 | 3,066 → 3,605 | 3,429 / 4,144 |
| Ponte | 3,877 → 4,693 | 4,304 → 5,147 | 5,375 / 6,082 |
| Água com personagem | 3,560 → 4,619 | 3,791 → 4,837 | 5,957 / 6,123 |
| Vista alta | 3,746 → 3,784 | 4,554 → 4,547 | 4,664 / 5,649 |
| Onda na vitrine | 2,535 → 3,324 | 3,642 → 3,762 | 3,915 / 4,977 |

[Resumo com CPU, picos, dispersão e duração](tempos.csv) · [Amostras](amostras.csv) · [Condições da medição](medicao.txt) · [Condições adicionais](medicao-extra.txt).

Esses valores incluem CPU, espera e sincronização de um quadro do laboratório. Há variação entre execuções. A diferença de 0,007 ms na vista alta está dentro dessa variação. Não encontrei um teto de tempo de quadro definido para o projeto. O FrameTimingManager devolveu zero para GPU. Não foi possível isolar o tempo de GPU por passe nem medir VRAM. A coluna de desenhos auxiliares mudou de significado com a migração dos opacos para a URP e não serve como total de draw calls.

A maior leitura de memória alocada pelo Unity nas séries foi 145 MiB. Separadamente, a soma reportada por `GetRuntimeMemorySizeLong` para as texturas dos espelhos chegou a 96,30 MiB após alternar entre as duas resoluções e várias superfícies na mesma sessão, contra 9,49 MiB na anterior. O percurso misto retém os dois tamanhos de vitrine para evitar desalocação e nova criação a cada troca. A grade preexistente usa até duas texturas de 37,5 MiB. Não some essas métricas para estimar VRAM. A saída da cena zerou os receptores e as texturas de espelho criadas.

**Verificação de entrega.** Os testes abriram repetidamente a mesma cena em uma cópia isolada, com a mesma assinatura SHA-256 do arquivo da cena aberta no projeto. O Player reproduz a inicialização local com transporte de loopback e equipe selecionada pelo laboratório. A instrumentação está fora da entrega. As leituras diretas das texturas substituíram o Frame Debugger nesta investigação. Uma tentativa de leitura por propriedade do material falhou na ferramenta de QA. A verificação final usou a textura da câmera auxiliar. A cena do editor principal permaneceu sem edição. A validação da Unity indicou zero scripts ausentes e zero prefabs quebrados.

O build local terminou com estado `Succeeded` e sem erros de compilação C# ou de shader. O relatório registrou duas ocorrências do conflito de merge preexistente em `Assets/UI/fontes/Fraunces_72pt_SuperSoft-Regular SDF.asset`. O início local sem lobby também registrou exceções em `LobbyManager.GetOrderedMembers` chamadas por `BuildManager`, além de avisos de NavMesh e troca de material de VFXRenderer. Esses problemas também apareceram no controle. Não houve reparo de fonte, lobby, navegação ou materialização de personagens nesta revisão. A validação de rede entre máquinas e a aprovação visual individual dos efeitos restantes continuam pendentes.
