# Antisserrilhamento e qualidade gráfica do ExoBeast

**Estado em 14 de dezembro de 2026** · Unity 6.3 LTS (6000.3.10f1) · URP 17.3.0 · perfil PC

A imagem 3D permanece em **100% da resolução de saída**. O perfil de PC solicita **MSAA 8×** e as câmeras principais de Solana e do menu usam **SMAA Alto**. Esta é uma escolha fixa voltada à qualidade visual. O menu de opções gráficas, a migração de Unity, o upscaling e a geração de quadros ficam para avaliação futura.

## Comparação em Solana

Abra as imagens em tamanho original. Compare as bordas da marquise, as diagonais do toldo, as travessas da caixa-d’água à direita e os caixilhos nas janelas à esquerda.

| Sem antisserrilhamento | MSAA 8× e SMAA Alto |
| --- | --- |
| [![Fachada do Soda 99 sem AA](soda-antes.png)](soda-antes.png) | [![Fachada do Soda 99 com os dois métodos](soda-depois.png)](soda-depois.png) |

[Ver a captura intermediária apenas com MSAA 8×](soda-msaa.png)

**O que mudou na imagem.** O MSAA reduziu os degraus nas linhas inclinadas das fachadas e nas barras da torre. O SMAA suavizou bordas locais que permaneceram nas letras e nos recortes da vegetação. As setas das duas rotas continuam distinguíveis na vista aérea. Alguns traços muito finos e folhas ainda podem cintilar em movimento. O formato poligonal das letras e dos modelos faz parte da malha e não desaparece ao suavizar os pixels.

**Como foi observado.** O teste usou uma Radeon RX 9070 XT, Direct3D 12, espaço de cor Gamma e 1920 × 1080. Uma câmera de jogo temporária no Editor reproduziu a projeção e o pós-processamento da câmera principal, com alvos de uma ou oito amostras. O Unity aceitou oito amostras nos alvos de teste. Foram 12 capturas, três configurações para cada uma de quatro vistas do mapa. A fachada acima foi registrada da posição `(65.5, 25.2, -3.9)`, mirando `(89.4, 26.5, -6.6)`, com campo de visão vertical de 51°. A câmera ficou fixa em cada série. O vento e o céu avançam entre quadros, por isso pequenas diferenças nas folhas e na iluminação são esperadas.

A verificação cobre quadros estáticos em Edit Mode e a configuração salva. Permanecem pendentes a partida com personagem e efeitos, o menu em execução, a build distribuível, outras placas, medições de desempenho e a estabilidade em movimento. A aba Scene do Editor usa sua própria câmera. Para avaliar o resultado final, use Game em escala 1× ou a build.

## Antisserrilhamento na aba Scene

O [complemento da Scene View](../../Assets/Editor/AntisserrilhamentoSceneView.cs) fica ativo por padrão. Para comparar sem mexer no jogo, use **Tools → ExoBeast → Antisserrilhamento na Scene**. A marca no menu indica que o recurso está ligado. A escolha vale para as janelas Scene da sessão e sobrevive à recompilação. Ao reabrir o Editor, o recurso volta a ficar ligado.

- Use o modo **Shaded**. O complemento deixa o modo de malha de arame, as visualizações de diagnóstico e a filtragem de objetos sob controle do Editor.
- Com **Effects → Post Processing** ligado, a Scene recebe SMAA Alto. Ao desligar o pós-processamento da própria vista, o MSAA ainda pode suavizar a geometria. O complemento preserva essa preferência.
- O MSAA acompanha o perfil URP atual, limitado pelo suporte do renderizador, do formato e da GPU. O destino final da Scene continua com uma amostra. Os alvos intermediários de cor e profundidade recebem as múltiplas amostras e o URP combina o resultado para exibição.

Em Solana, no Unity 6000.3.10f1 com DX12 e RX 9070 XT, a medição na própria `SceneCamera` registrou três quadros com MSAA 8× em cor e profundidade e SMAA Alto. Com o complemento desligado registrou três quadros com uma amostra e AA de câmera desativado. Após reativar o menu, voltou a 8× e SMAA Alto. O enquadramento permaneceu o mesmo, com destino de 1979 × 678.

**Manutenção.** O arquivo fica em `Assets/Editor` e só registra a extensão em memória durante o desenho da vista. Para aplicar o MSAA antes da criação dos alvos, o código consulta por reflexão a propriedade protegida `ScriptableRenderer.rendererFeatures` do URP 17.3. Ao atualizar o Unity, conferir a assinatura e a ordem de criação dos alvos, repetir a comparação e verificar os gizmos. Se a propriedade mudar de tipo ou desaparecer, o complemento avisa no Console e preserva o comportamento padrão. As câmeras Game, os arquivos de cena e o asset de renderização são independentes desse botão.

## Onde a configuração está aplicada

| Arquivo | Configuração e alcance |
| --- | --- |
| [QualitySettings.asset](../../ProjectSettings/QualitySettings.asset) | O nível PC usado em Standalone seleciona `meuURP`. Essa seleção tem precedência sobre o perfil global `PC_RPAsset` de [GraphicsSettings.asset](../../ProjectSettings/GraphicsSettings.asset). O perfil global permanece com o valor anterior. |
| [meuURP.asset](../../Assets/ShadersGlobais/meuURP.asset) | `m_MSAA` passou de 1 para 8. O URP usa Forward+ no [PC_Renderer](../../Assets/Configurações/Settings/PC_Renderer.asset). A escala continua em 1 e o filtro permanece automático. |
| [CenaMapaNOVO.unity](../../Assets/Cenas/CenaMapaNOVO.unity) e [MenuScene.unity](../../Assets/Cenas/MenuScene.unity) | Em cada Main Camera, `m_Antialiasing` passou de 0 para 2, valor de SMAA no URP 17.3. A qualidade já era 2, ou Alto. Ambas já permitiam MSAA e tinham pós-processamento habilitado. |
| [TopDownCameraManager.cs](../../Assets/CoreScripts/Towers/TopDownCameraManager.cs) | O Cinemachine alterna a prioridade das câmeras virtuais. A configuração fica na câmera de saída e atende à vista do comandante e à construção. |

O MSAA abrange câmeras que usam esse perfil e permitem a técnica. O número efetivo de amostras depende da GPU, do formato e do destino de renderização. Uma câmera que desenha em RenderTexture precisa de um alvo compatível. As demais cenas conservaram suas escolhas de pós-processamento. Nenhum componente em tempo de execução força a configuração a cada quadro.

### Por que combinar os métodos

MSAA amostra a cobertura da geometria em vários pontos de cada pixel. Ajuda em grades, postes e quinas dos prédios. Uma folha desenhada com recorte de transparência pode continuar serrilhada dentro de um triângulo. SMAA procura padrões de borda na imagem renderizada e trata parte desses casos. A combinação usa apenas o quadro atual, preservando a intenção de linhas nítidas do estilo ilustrado. O custo em memória e largura de banda pode ser alto, especialmente em ultrawide.

FXAA foi reservado como alternativa econômica. TAA permanece como candidato para reduzir cintilação após validar a vegetação animada e os contornos dos personagens. O [manual de antisserrilhamento do URP 6.3](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/anti-aliasing) explica a incompatibilidade entre MSAA e TAA.

### Conferência e reversão

1. Conferir no nível PC o perfil `meuURP`, MSAA 8× e Render Scale 1. Na câmera principal, verificar Allow MSAA, Post Processing, SMAA e qualidade High.
2. Conferir no Frame Debugger a contagem de amostras do alvo da câmera e os passes de detecção, pesos e mistura do SMAA. Se uma captura divergir da tela, conferir primeiro se a ferramenta redirecionou a câmera para um alvo de uma amostra.
3. Em partida, observar por 15 segundos a fachada, girar a câmera, passar perto das folhas e alternar para a construção. Verificar se o contorno dos personagens, os marcadores de torre, as trilhas e os textos permanecem legíveis. Repetir com inimigos, habilidades e reflexos visíveis.
4. Para isolar o custo, testar primeiro apenas MSAA, depois apenas SMAA e por fim os dois. Para retornar ao estado inicial, colocar o MSAA de `meuURP` em Disabled e o AA das duas câmeras em None. Preservar a qualidade High, o pós-processamento e as demais edições das cenas.

## Plano futuro de qualidade e desempenho

### 1. Medir o custo de Solana e definir os perfis

Usar uma build Windows em DX12 e fazer cada comparação na mesma resolução de saída e no mesmo trecho da partida. Começar por 1920 × 1080, 2560 × 1440 e 3440 × 1440. Medir separadamente a praça em frente ao Soda 99, as vitrines no nível da rua, a rotação rápida da câmera, uma horda numerosa e a entrada e saída da visão de construção.

- Desligar V-Sync e limitador apenas no ensaio. Fixar qualidade, trajeto, quantidade de inimigos e momento da onda. Aquecer os shaders antes da coleta.
- Fazer três passagens de 60 segundos por caso. Registrar hardware, driver, versão da build, API gráfica, resolução interna e de saída, método efetivamente ativo, tempos de CPU e GPU, mediana e percentil 95 do tempo de quadro, consumo de VRAM e ocorrências de engasgos.
- Usar 16,7 ms para 60 FPS e 33,3 ms para 30 FPS como referências iniciais. Uma média alta pode esconder travadas durante o combate.
- Repetir o trecho com escala de renderização reduzida. Se a GPU ficar mais rápida e o quadro continuar limitado pela CPU, investigar simulação da horda, animação e envio de desenhos antes de reduzir a imagem novamente.

| Perfil proposto | Ponto de partida para testar | O que observar |
| --- | --- | --- |
| Econômico | FXAA, escala de 75% a 85%, bilinear ou FSR 1, reflexos desligados e nuvens econômicas | Leitura das trilhas, alvos e contornos em vídeo integrado |
| Equilibrado | SMAA Alto em nativo ou STP se houver ganho de GPU, uma captura de reflexo e nuvens equilibradas | Estabilidade em giros, custo perto de vidros e legibilidade de placas |
| Alto | Resolução nativa, MSAA 4× com SMAA Alto ou reconstrução temporal em Qualidade | Nitidez dos personagens, vento e estabilidade das grades |
| Máximo | MSAA 8× solicitado com SMAA Alto, imagem nativa, até duas capturas de reflexo | Referência de qualidade para avaliar a perda de detalhe nas demais opções |

Os perfis são hipóteses para testes. Os efeitos do mapa já têm pontos de controle úteis.

- [ReflexosSolana.cs](../../Assets/Mapas/Solana/ReflexosSolana.cs) expõe `Ativos` e `LimiteDeCapturas`. Comparar desligado, uma e duas capturas quando houver superfícies visíveis. A vista aérea muito alta já evita parte desse trabalho.
- [Pacifico.shader](../../Assets/Mapas/Solana/Pacifico.shader) e [CeuSolana.cs](../../Assets/Mapas/Solana/CeuSolana.cs) usam `_Detalhe` para as nuvens. Mudar a amostragem local, mantendo o relógio e a trajetória do vento. Não gravar preferências do jogador no material compartilhado.
- [OclusaoSolana.cs](../../Assets/Mapas/Solana/OclusaoSolana.cs) registra o contato dos objetos com o piso. Se for caro, controlar apenas esse passe. Desativar todo o sistema também afetaria a preparação do céu, dos reflexos e do pôr do sol.
- Medir sombras, partículas e transparências separadamente. Manter áreas de dano, indicadores e efeitos que comunicam ações do jogador em todos os níveis.

### 2. Oferecer opções no Unity 6.3

O [GraphicsSettingsManager](../../Assets/CoreScripts/Managers/GraphicsSettingsManager.cs) já trata resolução e tela cheia. Usá-lo como ponto de entrada da interface e manter a aplicação gráfica em um serviço local que sobreviva às trocas de cena. O cliente escolhe a qualidade independentemente do host. A partida, a rede e o arquivo de progresso não precisam receber esses valores.

| Escolha | Comportamento recomendado |
| --- | --- |
| Nativo | Escala em 100%. Oferecer Desligado, FXAA, SMAA Alto, MSAA 2×/4×/8×, combinação de MSAA com SMAA e TAA somente após validar o movimento. |
| FSR 1 ou bilinear | Reconstrução espacial para placas mais simples. Manter FXAA ou SMAA disponível para tratar bordas. FSR 1 exige Shader Model 4.5. |
| STP | Testar em placas com compute shaders. O URP usa o caminho temporal da câmera. Desligar MSAA e bloquear combinações manuais incompatíveis. |
| TAA em nativo | Desligar MSAA, manter pós-processamento, escala fixa e câmera sem empilhamento ou resolução dinâmica no URP 17.3. Comparar nitidez, cintilação e rastros. |

O [manual do URP 6.3](https://docs.unity.com/en-us/engine/6000.3/manual/render-pipelines/universal-render-pipeline/urp-reference/universalrp-asset) diferencia o FSR 1 espacial do STP temporal. Escolher FSR no perfil desta versão do projeto seleciona FSR 1.0.

Manter separadas a resolução do monitor e a resolução interna da cena 3D. Renderizar o HUD de tela na saída nativa. Conferir textos no mundo, barras dos inimigos e marcadores de construção, que podem ser processados junto com a cena. A tabela ilustra divisores usuais para uma saída de 1920 × 1080. Consultar a resolução calculada por cada tecnologia.

| Modo de referência | Divisor por eixo | Entrada aproximada | Redução de pixels da imagem 3D |
| --- | --- | --- | --- |
| Nativo | 1 | 1920 × 1080 | 0% |
| Qualidade | 1,5 | 1280 × 720 | 55,6% |
| Equilibrado | 1,7 | 1129 × 635 | 65,4% |
| Desempenho | 2 | 960 × 540 | 75% |
| Ultra desempenho | 3 | 640 × 360 | 88,9% |

A redução segue `1 − 1/divisor²`. Reconstrução, CPU, sombras e capturas auxiliares têm custos próprios. Evitar Ultra desempenho como padrão em 1080p, pois a entrada de 360p sacrifica detalhes finos.

### 3. Validar o caminho temporal antes de adotar FSR e DLSS

1. Inspecionar profundidade e vetores de movimento no Frame Debugger e na visualização de movimento. Conferir primeiro a cena parada, depois deslocamento lateral, corrida e vento com a câmera imóvel.
2. [Vegetacao.shader](../../Assets/Mapas/Solana/Vegetacao.shader) e [Copas.shader](../../Assets/Mapas/Solana/Copas.shader) deformam vértices pelo vento e recortam folhas por alfa. Não encontrei passe explícito `MotionVectors` nesses dois shaders. Se houver rastros, calcular a posição atual e a anterior com a mesma deformação e o mesmo recorte usado na cor e na profundidade. O movimento da câmera sozinho não representa a brisa. Ver [vetores de movimento no URP](https://docs.unity.com/en-us/engine/6000.3/manual/cameras/urp/motion-vectors/render-pass).
3. Testar o contorno dos personagens contra céu claro e ruas escuras. Verificar vidros, água, reflexos, partículas e números de dano. Avaliar máscaras reativas para transparências se a integração escolhida as expuser.
4. Verificar a transição entre comandante e construção em [TopDownCameraManager.cs](../../Assets/CoreScripts/Towers/TopDownCameraManager.cs). Reiniciar o histórico em cortes reais, teleporte ou mudança de resolução quando necessário. Preservar as transições contínuas do Cinemachine.
5. Manter o espaço de cor Gamma atual durante a comparação inicial. Verificar se a integração faz as conversões necessárias. Uma troca global para Linear exigiria revisão própria de cor, iluminação e materiais. A [orientação da AMD](https://gpuopen.com/amd-fsr-upscaling/) descreve os requisitos de cor, profundidade, deslocamento subpixel e movimento.

### 4. Avaliar o Unity 6.7 LTS em uma cópia isolada

O [Unity 6.7](https://docs.unity.com/en-us/engine/6000.7/manual/whats-new/unity67) apresenta uma lista de prioridade de upscalers no URP. Avaliar essa via antes de contratar plugins ou integrar bibliotecas nativas diretamente. Manter a versão 6.3 como base de comparação até validar importação, shaders, Render Graph, Cinemachine, FMOD, login, menu, seleção, partida local e multiplayer.

| Tecnologia | Integração e condição de aceite |
| --- | --- |
| AMD FSR 4.1 | O pacote do Unity anuncia FSR 4 em Windows com DX12. O [SDK 2.4 da AMD](https://gpuopen.com/amd-fsr-sdk/) fornece 4.1.2 para Radeon RX 6000, 7000, 9000 e APUs compatíveis. O pacote instalado e o driver determinam a versão disponível. Verificar [GetFeatureVersion](https://docs.unity.com/en-us/engine/6000.7/script-reference/unityengine/amd/graphicsdevice/getfeatureversion) e validar a execução na RX 9070 XT antes de publicar a revisão 4.1 no menu. |
| AMD FSR 3 e 2 | Testar como alternativas em outras GPUs. No [URP 6.7 para Windows](https://docs.unity.com/en-us/engine/6000.7/manual/cameras/urp/change-resolution-scale-urp/upscaling-introduction), FSR 3 usa DX12 e FSR 2 também aceita DX11 e Vulkan. Confirmar a versão antes de anunciar FSR 3.1. |
| NVIDIA DLSS 4.5 Super Resolution | Habilitar o módulo NVIDIA e conferir em uma GeForce RTX física. Testar o modo recomendado pelo driver e o custo dos modelos nas séries RTX 20 e 30, conforme [orientação da NVIDIA](https://www.nvidia.com/en-us/geforce/news/dlss-4-5-super-resolution-available-now/). |
| Outras GPUs | Manter opções de ampla compatibilidade. Medir STP, FSR 1, bilinear e nativo em vídeo integrado e placas de entrada. |

Priorizar o recurso compatível com a GPU em modo Automático. Oferecer FSR 3 ou 2, STP e uma opção espacial como alternativas. Só expor métodos realmente utilizáveis. A [API de troca em execução](https://docs.unity.com/en-us/engine/6000.7/manual/cameras/urp/change-resolution-scale-urp/upscaling-change-at-runtime) distingue registro e suporte físico. Usar a lista de prioridade para a escolha automática e conferir o método ativo após cada troca. Deixar geração de quadros fora desta etapa.

### 5. Critérios de entrega do futuro menu

- Exibir perfil, resolução, modo de tela, AA, upscaler, qualidade de reconstrução e nitidez quando aplicáveis. Oferecer limite de FPS e V-Sync separadamente.
- Desabilitar controles incompatíveis. Preservar a escolha anterior de AA nativo ao entrar e sair de um método temporal. Evitar aplicar TAA duas vezes ou somar dois filtros de nitidez.
- Guardar preferências por identificadores estáveis. Revalidar no início, depois de trocar monitor ou GPU e ao restaurar o perfil. Para mudanças de tela, oferecer confirmação com reversão automática em 15 segundos.
- Validar iniciar direto no mapa e pelo menu, trocar resolução e modo durante uma partida, reiniciar o jogo e restaurar padrões. Verificar também um computador sem suporte aos módulos dos fabricantes.
- Aprovar com capturas em movimento e medições repetíveis em build. Registrar limitações por GPU e driver no relatório. Reverter para a configuração nativa validada se houver tela preta, perda de informação de jogo ou artefatos persistentes.
