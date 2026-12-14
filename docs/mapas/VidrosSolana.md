# Vidros de Solana

O efeito atende apenas `Assets/Cenas/CenaMapaNOVO.unity`. A câmera principal do jogo e a Scene View recebem as películas depois dos opacos. A câmera ortográfica e a vista alta dispensam a passagem. O céu continua sob o relógio de `CeuSolana`. Cada processo da partida produz a imagem localmente.

[Revisão da frota e continuidade da cidade](solana/vidros/frota/README.md) · [Avenida vista da Prefeitura](solana/vidros/frota/avenida.png) · [Inventário anterior à troca](solana/vidros/frota/veiculos.csv) · [Veículos e posições atuais](solana/veiculos/README.md)

[Histórico das fachadas](solana/vidros/persistencia/README.md) · [Casa 719 e Swim Club](solana/vidros/persistencia/fachadas.png) · [Inventário de edifícios](solana/vidros/persistencia/edificios.csv)

[Histórico de cobertura e estabilidade](solana/vidros/cobertura/README.md) · [Inspeção por modelo](solana/vidros/cobertura/index.html) · [Comparativo dos carros](solana/vidros/cobertura/carros.png)

[Histórico de alcance e transição](solana/vidros/alcance/README.md) · [Afastamento da vitrine](solana/vidros/alcance/afastamento.mp4)

[Revisão técnica e visual anterior de 14 de dezembro de 2026](solana/vidros/qa/README.md) · [Comparação da vitrine](solana/vidros/qa/vitrine.mp4) · [Câmera de jogo](solana/vidros/qa/caminhada.mp4)

## Como funciona

- [ImportarVidros.cs](../../Assets/Editor/Solana/ImportarVidros.cs) cria um catálogo a partir das malhas originais, dos conjuntos divididos, do vale e dos três modelos de carro texturizado. As películas usam a posição local das faces encontradas e acompanham o transform da peça editável. Os materiais, o FBX do artista, os pivôs e as colisões ficam independentes da película.
- [ReflexosSolana.cs](../../Assets/Mapas/Solana/ReflexosSolana.cs) agrupa painéis coplanares e escolhe até duas vistas conforme a área, o ângulo, a distância e a posição da porção visível na tela. Cada vista usa projeção oblíqua, profundidade e os materiais originais da URP. Cada câmera auxiliar reserva um alvo de até 1920 × 1024 em Full HD ou 2560 × 1024 em ultrawide. Só cresce quando a largura da câmera passa de 2200 pixels. A resolução efetiva do recorte varia em passos de dois texels por eixo. A meta é de 1,55 texel por pixel até 36 m, limitada pelas dimensões do alvo. A densidade diminui gradualmente até o fim do alcance.
- A câmera do jogo e a Scene View têm históricos independentes. Cada plano prioritário ganha 22% de preferência para evitar trocas repetidas. Ao perder a vaga, a captura se mistura à imagem atual do atlas ao longo de 0,32 s. Depois disso a nova captura entra com a mesma curva. O avanço é limitado em quadros demorados e a entrada pode inverter o sentido antes de terminar. Um corte de câmera reinicia a seleção. A pausa da Scene View por si só preserva o histórico.
- [RuaRefletida.shader](../../Assets/Mapas/Solana/Resources/RuaRefletida.shader) desenha a geometria opaca de apoio em um atlas de 3072 × 2048 com profundidade. Até 96 planos recebem recortes dimensionados pela área projetada na câmera, incluindo as laterais. Cada plano promovido conserva o espaço reservado enquanto ocupa uma das vistas URP. Adereços e vegetação perdem contribuição de 37 a 48 m depois do vidro. Prédios com vidro e vias urbanas seguem a profundidade da câmera original. As ruas usam as cores de vértice do asfalto e do passeio. A passagem de vidro dentro de outra captura usa o horizonte, o sol e as nuvens sem recursão.
- [PeliculasSolana.shader](../../Assets/Mapas/Solana/Resources/PeliculasSolana.shader) usa a normal local de cada superfície. A máscara da faixa recebe a mesma reflexão do painel. Nos planos selecionados a captura dá lugar ao atlas entre 58 e 80 m na arquitetura e entre 27 e 40 m nos veículos. A cor original volta gradualmente de 68 a 92 m e de 36 a 50 m, respectivamente. Os demais planos usam o atlas e o céu enquanto a película estiver visível. O panorama de nuvens de 256 × 64 reaproveita o campo de densidade, fase e deslocamento do céu. A sombra solar modula o destaque do sol.
- Cada cliente mantém até duas câmeras auxiliares para os vidros e uma para o rio, criadas sob demanda e liberadas com o mapa. Elas ficam desativadas, sem tag, áudio ou pós-processamento próprio. A vista precisa inclui transparentes, partículas e VFX do mundo que passam pela máscara da câmera e pelo renderer. UI, trilhas de construção e películas recursivas ficam de fora. Nenhuma habilidade é executada para produzir o reflexo.
- [VincularVidrosSolana.cs](../../Assets/Editor/Solana/VincularVidrosSolana.cs) cria [vínculos](../../Assets/Mapas/Solana/VinculosVidrosSolana.cs) na cópia processada da CenaMapaNOVO antes do agrupamento estático. O Player resolve malha original e película por referência. A busca por índices e dimensões permanece como recurso auxiliar quando um veículo agrupado carece de vínculo explícito.
- O rio mantém o perfil de margem e combina a ação próxima com a água por uma captura de 576 × 324. Durante essa vista os materiais do bairro e da vegetação escrevem profundidade e cor transparente. A máscara de folhas continua recortada. As ondulações, a espuma, a trilha solar e a resposta angular ficam no material da água.

## Continuidade da cidade refletida

As distâncias de 92 m para a arquitetura e 50 m para os veículos se referem à distância entre a câmera e o vidro. A profundidade do que aparece dentro do reflexo tem outro cálculo.

- As capturas principais mantêm a geometria detalhada no trecho próximo. O limite de detalhe soma a distância perpendicular da câmera ao plano com 88 a 56 m, conforme o vidro se afasta. Além desse corte, as vias e as construções do catálogo continuam no volume de visão refletido da câmera original, com teste de profundidade. A passagem reaproveita o alvo da captura. A água mantém o corte anterior.
- O atlas usa as mesmas vias e construções. Preserva a geometria original em torno do receptor e usa as fachadas simplificadas no restante do recorte quando há suporte a instanciamento. As duas representações são mutuamente exclusivas em cada plano. Fragmentos com contribuição nula dos adereços deixam de gravar profundidade.
- O catálogo gera uma malha de fundo nas edificações de maior complexidade. Conserva os triângulos a partir de 0,2 m² no espaço da malha, considerando as unidades locais dos prédios atuais. Reutiliza o original em malhas pequenas ou quando a redução tem pouco efeito. O alcance da cidade ao fundo depende das vias e fachadas existentes. Vegetação distante, veículos, personagens, interiores, detalhes pequenos e efeitos especiais continuam com custo e alcance limitados.
- Nos veículos com textura, os triângulos estreitos nas bordas precisam ter cor de vidro na máscara, compartilhar uma aresta com um triângulo de vidro confirmado e acompanhar a normal dele. A condição preserva os aros e a carroceria mesmo quando usam a mesma tinta.

## Evitar reflexos da própria fachada

O importador agrupa vidros de profundidade semelhante. Arcos, painéis e faixas podem ter alguns centímetros de diferença. A película admite 60 mm em relação ao plano de reflexão. Para arquitetura, a captura URP e o atlas descartam a geometria até 62 mm à frente desse plano. A posição óptica da câmera refletida permanece a mesma. Mantenha a margem de recorte maior que a tolerância se alterar `EspessuraFachada`. Os veículos e o rio têm cortes próprios.

O importador procura faixas próximas também nas duas colunas vizinhas da grade de centímetros e confere o alinhamento físico. Nas torres do centro, a face acesa precisa coincidir em altura com a fita de vidro e avançar 30 mm para fora. O perfil comercial conserva o tom da sala. A reimportação regenera essas associações.

## Marcar uma fachada

No Blender, crie o atributo de malha `VidroSolana`, inteiro no domínio Face. O [exportador](../../Tools/Blender/ExportarSolana.py) grava o valor na coordenada U do terceiro canal UV e usa 17 em V como assinatura. Ele recusa sobrescrever outro UV3. O primeiro UV e o canal de emissão `Tinta.a` são preservados. Mantenha uma única submalha nos modelos divididos por Conjuntos. Use o exportador em background sobre a cópia de trabalho habitual.

| Valor | Aparência | Cor de diagnóstico |
| --- | --- | --- |
| 0 | Usar detecção e correções | Sem marca própria |
| 1 | Vitrine com destaque para a rua | Turquesa |
| 2 | Residencial suave | Laranja |
| 3 | Comercial espelhado | Violeta |
| 4 | Automotivo tonalizado | Verde |
| −1 a −4 | Faixa de brilho do tipo correspondente | Rosa |
| 5 | Preservar pintura, sem reflexo | Original |

Em faces explícitas marque tanto o vidro quanto as faixas antigas. Para modelos inéditos prefira o perfil positivo sozinho. Confira as faces em ângulo e a orientação das normais. O catálogo conhece os arquivos de origem listados em `Fontes`. Para um FBX separado, inclua a nova origem e a conversão do seu referencial no importador.

Uma correção localizada do FBX principal pode ser adicionada em [Vidros.solanavidros](../../Assets/Mapas/Solana/Resources/Vidros.solanavidros). Use o nome da malha, o centro no espaço do modelo convertido por `PecasSolana.World`, a largura e a altura em metros e o perfil. O ponto decimal é obrigatório. A marca explícita prevalece. A correção é destinada aos painéis retangulares verticais. Uma correção ausente ou ambígua é indicada no subasset de texto Inventário. Confira os registros de revisão antes de aceitar a exportação.

Os carros com UV usam a região de vidro da textura original de referência de cada família. Variações de pintura da mesma família precisam conservar o layout de UV. Nos veículos e construções gerados, marque o painel junto com a chamada de geração, mantendo a sequência de cores e os identificadores da peça.

## Conferir ou desativar

Em `ExoBeasts.Solana.ReflexosSolana`, alterne `Diagnostico` para verificar cobertura e `Ativos` para comparar com a pintura original. O menu `Tools > ExoBeast > Solana > Vidros` oferece os mesmos controles. A opção `LimiteDeCapturas` aceita de 0 a 2 projeções precisas. Com zero, a representação compartilhada continua ativa. Para desligar todo o efeito use `Ativos = false`. Os contadores `Capturas`, `Receptores` e `Desenhos` são relativos à última câmera atendida. Um receptor pode conter muitos painéis. `Capturas` conta apenas os planos de vidro. `Desenhos` conta os desenhos explícitos do atlas. Os desenhos da URP têm contagem própria. Desligar `Ativos` também desliga o complemento dinâmico da água.

Em `Tools > ExoBeast > Solana > Vidros > Mostrar fontes do reflexo`, ciano indica predominância completa da captura principal. Verde indica o atlas disponível, inclusive durante a mistura. Magenta indica ausência de recorte para um pixel que precisa dele. `Mostrar superfícies` continua exibindo os perfis do importador. As duas visualizações são mutuamente exclusivas no menu.

Uma fonte disponível ainda pode mostrar a própria janela. Volte à vista normal e observe a rua refletida de frente e de lado no arco da casa 719 e nos quatro vãos acima do letreiro Swim Club. Repita com `LimiteDeCapturas = 0` para isolar o atlas. Restaure o valor original. O [registro por plano](solana/vidros/persistencia/planos.csv) inclui posições de câmera para repetir a verificação após mudanças nas malhas.

Confira a quina da Soda, a fachada da Laundry, as casas Alameda e Mariposa e as vagas do cinema Aurora. Compare em rua, a média distância e na construção. Um objeto que sai da câmera ainda deve aparecer no vidro se o caminho refletido estiver livre. Faça o objeto passar atrás de uma parede, desligue o Renderer e reative-o. Confira que letreiros, grades, rodas e pintura permanecem com o material de origem.

## Histórico de 13 de dezembro de 2026

Os resultados, custos e limites a seguir descrevem a versão anterior à revisão de 14 de dezembro.

[Vídeo dos quatro percursos](solana/vidros/Reflexos-Solana.mp4) · [Antes](solana/vidros/antesesquina.png) · [Depois](solana/vidros/finalesquina.png) · [Diagnóstico](solana/vidros/diagesquina.png) · [Carro](solana/vidros/finalsedan.png) · [Fachada](solana/vidros/finaltorre.png)

1. A esquina da Soda apresenta duas orientações. A cápsula vermelha fora do campo de visão aparece na vitrine, passa atrás de uma parede e reaparece. A tela não depende da visibilidade do ator pela câmera principal.
2. O [inventário de origem](solana/vidros/inventario.txt) discrimina as malhas que geraram películas. A [cobertura da cena](solana/vidros/cobertura.csv) contém 233 renderizadores ativos com alguma superfície identificada. São 49 da arquitetura principal, 41 dos conjuntos, 40 do vale, 81 da frota e 22 de veículos com textura. Contagens de painéis se referem a pares de triângulos. Máscaras UV e leques triangulares são contabilizados por triângulos. Os 1.412 candidatos do levantamento inicial cobriam apenas uma família de pares com faixas. A seleção automática ainda requer inspeção artística de casos novos.
3. A [prova do Blender](solana/vidros/fbx-test.txt) usou uma malha pequena com UV3 de painel e faixa. Duas importações e uma cópia com deslocamento de 1,5 m preservaram ID local, perfil, uma submalha e alfa 153. A [reimportação dos ativos reais](solana/vidros/reimport.txt) repetiu duas vezes o processamento do vale, conjuntos e catálogo. O hash inclui IDs de malha, transforms e contagens. As três leituras coincidiram, sem MeshFilter ativo vazio.
4. A janela da Laundry foi conferida a aproximadamente 20 m e a lateral da picape a 14 m. Os objetos refletem o deslocamento e a cor do ator de teste. A grade compartilhada foi exercitada separadamente com limite zero de capturas. A oclusão dessa grade é aproximada e detalhes menores que uma célula podem desaparecer.
5. Host e cliente em dois Players locais via Unity Transport observaram ângulos diferentes. O host passou a zero capturas na vista elevada, enquanto o cliente manteve duas. Ambos voltaram a duas ao nível da rua. As imagens não trafegam pela rede. O teste usou o relógio sincronizado do céu, sem lobby EOS. A validação das poses finais, do mergulho da Coral, dos gestos, da troca de ombro e da câmera por colisão ainda depende de uma sessão de jogo com os personagens.
6. O laboratório usou o mapa real em uma cópia do projeto com sistemas de partida desativados. A horda de 55 cápsulas móveis mede custo de desenho e atualização, sem IA, combate ou animação esquelética. A retirada do mapa zerou os contadores e liberou os alvos dos vidros. A passagem de nuvens da URP manteve um alvo temporário no pool do render graph.

### Desempenho

Windows, Unity 6000.3.10f1, Direct3D 12, Radeon RX 9070 XT, 1920 × 1080. Renderização para textura no Player em lote. Três rodadas de 96 quadros por configuração após 24 de aquecimento, alternando a ordem. Variações negativas fazem parte da dispersão entre rodadas. O tempo inclui trabalho de CPU e sincronização. A GPU retornou zero no FrameTimingManager, portanto não há medição isolada de GPU.

[Dados por cenário](solana/vidros/desempenho.csv). Perfil 0 desliga o efeito, 1 usa até duas projeções e 2 limita a uma. A coluna de desenhos registra os comandos auxiliares do efeito. A coluna de memória mede a alocação do Unity sem estimar VRAM. As distâncias de transição são as acima. O custo inicial de preparar a grade e as reconstruções ao percorrer a cidade podem gerar picos fora dessas amostras.

| Cenário | P95 desligado | P95 com reflexos | Diferença |
| --- | ---: | ---: | ---: |
| Vitrine | 5,37 ms | 6,00 ms | +0,63 ms |
| Esquina | 7,33 ms | 8,03 ms | +0,71 ms |
| Bairro | 2,53 ms | 4,00 ms | +1,48 ms |
| Horda simulada | 7,84 ms | 9,72 ms | +1,88 ms |
| Construção alta | 8,61 ms | 8,89 ms | +0,28 ms |

Na esquina com uma única projeção o P95 foi 7,58 ms. A versão anterior ao recorte teve 116 desenhos auxiliares em média com duas capturas. Na versão final foram 40. A horda oscilou entre +2,02 e +1,88 ms nas rodadas após o recorte. Para comparar versões futuras, mantenha o mesmo percurso e repita a medição com atores do jogo.

### Limites de uso

- O catálogo identifica os modelos conhecidos no carregamento do mapa. Os edifícios e carros de cenário são tratados como paisagem fixa para a grade. Novas instâncias móveis fora do catálogo aparecem como objetos refletidos opacos. A busca por novos renderizadores ocorre a cada 0,24 s. Atores já encontrados são consultados a cada quadro. Transparências, dissolução parcial em shader e animações pausadas fora da tela precisam de verificação específica.
- A aparência depende do suporte a texturas 3D graváveis e geometry shaders para a grade compartilhada. A verificação gráfica foi feita no Windows DX12. Evite extrapolar os tempos para GPUs integradas ou outras plataformas.
- O Player de laboratório compilou e executou. O relatório de build registrou um conflito de merge preexistente em `Assets/UI/fontes/Fraunces_72pt_SuperSoft-Regular SDF.asset`. O pacote de vidros não modifica essa fonte.
