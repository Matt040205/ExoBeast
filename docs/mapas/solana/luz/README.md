# Solana · Céu, luz e sombra

## Reflexos e espuma do rio · 13 de dezembro de 2026

[Vídeo de 26 segundos](rio/rio.mp4) · [Poente em 1080p](rio/poente.png) · [Antes e depois, controles e desempenho](rio/README.md)

O rio reflete as duas margens e o viaduto. O brilho segue o poente e diminui com a passagem das nuvens. A espuma acompanha o contato com a rampa e as pedras. Depois de editar a margem, use **Tools → ExoBeast → Solana → Atualizar reflexos do rio**.

## Sombras de nuvens e céu de fim de tarde · 13 de dezembro de 2026

[Ver 39 segundos no Unity](sombra-nuvens/solana.mp4) · [Vista ultrawide](sombra-nuvens/solana-12.png) · [Sol encoberto](sombra-nuvens/civic-166.png) · [Sol livre](sombra-nuvens/civic-205.png) · [Ajustes e validação](sombra-nuvens/README.md)

Os bancos distantes ficaram menores e mudam de forma com o vento. A base assume tons de rosa e pêssego com menos roxo. A luz direta da cidade responde à passagem do vapor na direção do sol, inclusive na câmera de construção. A comparação abaixo registra a implementação anterior.

## Histórico · Nuvens volumétricas · 13 de dezembro de 2026

[Vídeo de 34 segundos](volumes/nuvens.mp4) · [Pacific em ultrawide](volumes/pacific-ultrawide.png) · [Travessia](volumes/travessia.png) · [Ajustes, testes e reversão](volumes/README.md)

O céu atual da `CenaMapaNOVO` usa duas faixas de vapor tridimensional. O vento orienta as folhas, transporta as nuvens e segue o tempo da partida em rede. O material `Pacifico` conserva o sol e o gradiente. A seção seguinte registra a versão anterior. O gerador de PNGs deixou de controlar o céu em uso.

## Histórico · Nuvens panorâmicas do poente · 13 de dezembro de 2026

[Ver 40 segundos no Unity](ceu/nuvens.mp4) · [Céu anterior](ceu/anterior.png) · [Novo poente](ceu/poente.png) · [Torre Pacific](ceu/pacifico.png) · [Vista oposta no Aurora](ceu/aurora.png)

O [material Pacifico](../../../../Assets/Mapas/Solana/Pacifico.mat) é o céu de `CenaMapaNOVO`. A direção do sol vem da luz principal e usa o vetor original do material como reserva. Os dois bancos maiores se movem ao redor do vão do pôr do sol. As nuvens menores passam na frente do disco, os cirros avançam devagar e o horizonte tem uma camada mais distante. O brilho difuso permanece nas bordas durante a passagem. O efeito fica no fundo da câmera. A cidade mantém o sol, as cores ambientes, o pós-processamento e a máscara do piso. As nuvens não projetam novas sombras nas ruas.

### Ajustes

- Em [Pacifico.shader](../../../../Assets/Mapas/Solana/Pacifico.shader), **Velocidade do vento** em 1 reproduz o ritmo da prévia. Use 0 para pausar e **Tempo inicial (s)** para inspecionar uma fase específica. A fase 0 abre o vão e a fase 27 mostra a passagem de uma nuvem pelo sol. Em jogo o tempo corre continuamente. Na janela Scene a atualização em repouso depende da opção de animação dos materiais.
- [GerarNuvens.mjs](../../../../Tools/Solana/GerarNuvens.mjs) define os volumes elipsoidais e calcula o relevo e as faixas de luz fora do jogo. Para redesenhar as formas, execute `node Tools/Solana/GerarNuvens.mjs` com Node 22 ou posterior na raiz do projeto. Isso substitui apenas os três PNGs do céu. Mantenha os arquivos `.meta` junto deles. Mudar a velocidade ou mover os objetos da cidade não exige gerar nuvens novamente.
- Os panoramas `Cumulos` e `NuvensBaixas` armazenam duas direções de iluminação em RG, relevo em B e cobertura em A. Repetem em U e limitam a borda em V. `Cirros` repete nos dois eixos, com vento em RG e filetes em BA. Os três mapas são lineares. No PC os dados BC7 com mipmaps somam aproximadamente 14,7 MiB, sem contar cópias e estruturas internas do Editor. O shader usa o passe de céu existente, sem câmera adicional, componente de atualização ou integração volumétrica por pixel.

### Verificação

Na cópia de teste, o Unity 6000.3.10f1 em Direct3D 12 renderizou as vistas com o mesmo perfil da cidade. O vídeo usa 1.200 quadros do mapa a 1440 × 810, com a fase avançando em passos de 1/30 s. Também foram conferidas a direção oposta ao sol, a vista para cima, a câmera aérea e a animação pelo relógio do Unity. A fachada dos arcos, sem céu no enquadramento, produziu PNGs idênticos com o material antigo e nas fases 0 e 27.

As capturas e medições usam a versão da cena com SHA-256 iniciado em `DDD35DC59A7D`. Uma edição paralela alterou objetos da cena depois da captura. Na revisão seguinte, `DB2EA36D96D4`, o bloco de ambiente, a referência ao céu, a transformação e os componentes do sol continuaram idênticos. O perfil `FimDeTarde.asset` e a máscara `Sombras.png` também mantiveram seus hashes.

Mediana do tempo por renderização em ms a 1920 × 1080, na Radeon RX 9070 XT. Foram dez lotes por condição em ordem alternada, com aquecimento e sincronização da GPU nos limites de cada lote. Cada lote usou 120 chamadas a `Camera.Render` para céu isolado ou 24 para a cena. A [série de medições](ceu/tempos.txt) inclui CPU e GPU no Editor em lote. Essas diferenças pequenas ficam dentro da variação entre repetições. O teste não mede FPS em partida nem isola o custo de GPU do shader.

| Vista | Anterior | Nuvens animadas |
|---|---:|---:|
| Céu isolado | 0,981 | 0,959 |
| Orla | 2,615 | 2,587 |
| Torre Pacific | 2,962 | 2,907 |
| Aérea | 4,934 | 4,940 |

## Oclusão nas fachadas e no piso

[Comparar seis vistas](index.html?oclusao=1) · [Villa Alameda no executável](contato/jogo.png) · [Sombras do poente](index.html) · [Voltar ao mapa](../../Ponte.md)

## Revisão de contato · 13 de dezembro de 2026

Em `CenaMapaNOVO`, a sombra que atravessa a rua continua apontando na direção do pôr do sol. A oclusão ambiente dá volume aos encontros de superfícies. A parede entre as peças deve manter o tom violeta sem repetir silhuetas.

### Diagnóstico e correção

- **Fachadas.** Desligar apenas a oclusão de tela eliminou as cópias dos arcos, frisos e blocos da Villa Alameda. Antes, seis direções em dois anéis reproduziam partes da silhueta a até 34 pixels de distância. O [shader de contato](../../../../Assets/Mapas/Solana/Resources/OclusaoSolana.shader) usa 12 pontos em espiral, nove rotações distribuídas pela tela e filtragem 3 × 3 que respeita a profundidade. O raio projetado é de 16 cm, limitado a 18 pixels. A influência espacial cai até zerar em 42 cm. A intensidade máxima passou de 32% para 20%. A iluminação direta continua a cargo do mapa solar.
- **Objetos pequenos.** Desligar apenas a oclusão de tela manteve quatro manchas sob os recipientes suspensos de coleta seletiva. Elas desapareceram ao desativar o canal vermelho de [Sombras.png](../../../../Assets/Mapas/Solana/Sombras.png). A [projeção do piso](../../../../Assets/Editor/Solana/ProjecaoSolana.shader) passou a considerar o trecho dos apoios entre 1,8 e 32 cm acima de Y = 20, com queda a partir de 14 cm. Ela rejeita pisos planos e limita o deslocamento para cobrir as faces verticais junto à base. [Bairro.shader](../../../../Assets/Mapas/Solana/Bairro.shader) restringe esse reforço às superfícies voltadas para cima. A leitura extra que alargava a marca foi removida.
- **Câmeras.** [OclusaoSolana.cs](../../../../Assets/Mapas/Solana/OclusaoSolana.cs) usa um alvo temporário de dois canais de 16 bits para o contato e a profundidade. A textura ocupa cerca de 7,9 MiB a 1920 × 1080. A oclusão diminui entre 28 e 54 m de profundidade e entre Y = 42 e 70. A câmera alta de construção dispensa os dois passes. O mapa solar permanece ativo.
- **Manutenção.** Após mudar os modelos ou a direção solar, execute **Tools → ExoBeast → Solana → Atualizar sombras do piso** na cena fora do Play Mode. O teste com 673 renderizadores preservou todos os 4.194.304 valores do canal verde da textura de reserva. A máscara continua específica do piso da arena. A oclusão de tela só considera a geometria visível.

### Verificação visual

As comparações do Editor usam a mesma câmera, pós e geometria nos dois lados. Na cópia testada, os prefixos SHA-256 eram `ED8C3D91A2B3` para o FBX e `20910EAA8FCF` para a cena. As imagens registram o estado anterior às mudanças paralelas nos postes. As coordenadas abaixo são em pixels a partir do canto superior esquerdo e o limite final é exclusivo.

| Recorte | Antes | Depois |
|---|---|---|
| [Detalhe do arco](index.html?oclusao=1#contato/arco), x de 258 a 300 e y de 228 a 292 | 32 colunas com escurecimento | 14 colunas, com queda gradual |
| [Coleta seletiva](index.html?oclusao=1#contato/coleta), x de 275 a 750 e y de 345 a 395 | 23.748 pixels escurecidos sob a parte suspensa | Nenhum acima do limiar |
| Pé esquerdo da coleta, x de 142 a 189 e y de 415 a 425 | 470 pixels escurecidos | 470 pixels escurecidos |

A medição usa uma captura de controle sem oclusão de tela e sem contato vermelho, mantendo a sombra solar. O limiar é uma queda maior que um nível na média dos canais RGB de 8 bits. No arco, a comparação usa a média vertical de cada coluna. Os resultados descrevem esses recortes.

### Executável de teste

A partida local passou pela Villa Alameda, Arcade, cinema, três ciclos de construção, uma troca interrompida, a primeira onda e o retorno ao menu. O shader compilou com dois passes. O indicador do mapa solar voltou a zero no menu em todas as rodadas.

| Rodada | Quadros | Mediana | P95 | Máximo | Acima de 16,67 ms |
|---|---:|---:|---:|---:|---:|
| 1 | 8.244 | 2,31 ms | 3,36 ms | 654,76 ms | 2 |
| 2 | 8.551 | 2,10 ms | 3,23 ms | 6,25 ms | 0 |
| 3 | 8.249 | 2,05 ms | 3,58 ms | 14,28 ms | 0 |

Os picos de 146 e 655 ms ocorreram na subida, com Y = 164,21 e 23,77. A causa continua indeterminada. A medição agrega caminhada, troca de câmera e onda, usando o tempo de quadro do Player Windows em uma textura de 1920 × 1080 sem HUD nem apresentação ao monitor. Direct3D 12, Radeon RX 9070 XT. O contador de GPU retornou zero. As medições não garantem o mesmo desempenho na tela.

O build de teste terminou com `Succeeded` e as mesmas 253 ocorrências de erro do teste anterior, incluindo o conflito na fonte Fraunces e referências quebradas de cenas. Não houve erro de compilação do shader de contato, de projeção ou dos scripts alterados. O host local usou credenciais de teste sem autenticação EOS.

Depois dos testes, a edição paralela de postes atualizou a cena e o Unity registrou nova projeção com 621 renderizadores. A leitura da máscara refeita confirmou os dois apoios no lugar dos quatro cestos. As medições de desempenho e os pares da galeria usam a versão de 673 renderizadores.

---

# Histórico · Sombras do pôr do sol

[Comparar seis enquadramentos](index.html) · [Revisão de luz anterior](index.html?historico=1) · [Voltar ao mapa](../../Ponte.md)

## Revisão de direção e distância · 13 de dezembro de 2026

O sol está **16,78° acima do horizonte**. A direção para o sol é (−0,938331, 0,288717, 0,190202). A sombra em um plano horizontal avança 3,25 m em X e recua 0,66 m em Z por metro de altura. O céu e a luz estavam alinhados. A versão anterior projetava o contato inteiro na vertical e limitava a inclinação e a altura da projeção distante. Telhados e fachadas perdiam a sombra dinâmica com a distância.

### Funcionamento nesta etapa

- [SolPoente.cs](../../../../Assets/Mapas/Solana/SolPoente.cs) monta um mapa de profundidade de **4096 × 4096** na direção do sol para as malhas estáticas com projeção de sombra habilitada em `Solana` e `Mapa`. O formato D16 testado usa 32 MiB. Não há uma segunda câmera de jogo. O mapa é reutilizado entre enquadramentos e reconstruído ao alterar a direção solar. Na edição, a hierarquia, alterações no projeto e edições de transformações também invalidam o mapa. Ao sair da cena, o recurso é liberado.
- [ProfundidadeSolana.hlsl](../../../../Assets/Mapas/Solana/ProfundidadeSolana.hlsl) e [o shader de profundidade](../../../../Assets/Mapas/Solana/Resources/ProfundidadeSolana.shader) projetam o mundo nos eixos da luz. A grade acompanha as arestas principais dos quarteirões. [LuzSolana.hlsl](../../../../Assets/Mapas/Solana/LuzSolana.hlsl) compara a altura de cada superfície com a geometria na direção do sol. A filtragem 5 × 5 usa nove leituras de comparação ponderadas e compensa a inclinação da superfície. No trecho próximo, a sombra dinâmica da URP complementa a projeção da cidade. Unidades móveis continuam sujeitas ao alcance de 50 m. Fora da cobertura do mapa solar, o shader mantém o recurso de reserva de cada material.
- [Bairro](../../../../Assets/Mapas/Solana/Bairro.shader), [Copas](../../../../Assets/Mapas/Solana/Copas.shader), [Troncos](../../../../Assets/Mapas/Solana/Troncos.shader), [Vegetação](../../../../Assets/Mapas/Solana/Vegetacao.shader), [Rio](../../../../Assets/Mapas/Solana/Rio.shader) e [a piscina da fonte](../../../../Assets/Mapas/Solana/FonteBlueBay.shader) leem a sombra conforme a posição de cada ponto. As folhas das copas mantêm o recorte. A projeção distante usa a posição de repouso da folhagem. [Pacifico.shader](../../../../Assets/Mapas/Solana/Pacifico.shader) acompanha a luz principal e usa a direção do material como reserva.
- [OclusaoSolana.cs](../../../../Assets/Mapas/Solana/OclusaoSolana.cs) ativa o mapa solar na cena e limita a [oclusão de tela](../../../../Assets/Mapas/Solana/Resources/OclusaoSolana.shader) à vista próxima. A oclusão combina o contato ambiente com um peso maior para bloqueios na direção do sol. Ela continua desligada a partir de Y = 70. As sombras de prédios permanecem na vista de construção.
- [SolanaShadows.cs](../../../../Assets/Editor/Solana/SolanaShadows.cs) e [ProjecaoSolana.shader](../../../../Assets/Editor/Solana/ProjecaoSolana.shader) geram a [máscara de reserva](../../../../Assets/Mapas/Solana/Sombras.png). O vermelho contém apenas o contato curto das bases, deslocado no sentido da sombra. O verde mantém a projeção solar completa, sem o teto anterior de 18 m. A referência de piso dessa máscara continua em Y = 20. O recálculo encontrou 673 renderizadores.

**Manutenção** — Depois de alterar o sol ou a arquitetura, abra `CenaMapaNOVO` fora do modo de jogo e execute **Tools → ExoBeast → Solana → Atualizar sombras do piso**. Isso atualiza a reserva gravada. Preserve as raízes `Mapa` e `Solana`. Para mudanças de geometria em tempo real, o mapa reutilizado representa a arquitetura estática da cena. Personagens, inimigos e construções móveis dependem do passe dinâmico. A configuração global da URP ficou intacta.

### Verificações

As seis comparações usam o mesmo FBX (`EA72372FF60B`), cena (`20910EAA8FCF`), câmera e pós nos dois lados. Os prefixos são de SHA-256. Depois das capturas, outra atualização de arquitetura chegou ao projeto (FBX `ED8C3D91A2B3`). O Editor registrou uma nova importação e o recálculo da máscara para 673 objetos. A galeria mantém o par usado na medição. A aba anterior registra uma etapa diferente da arquitetura. Os arquivos PNG da galeria são saídas diretas do Unity.

| Ensaio | Resultado |
|---|---|
| [Poste de 3 m em piso plano](poente/sol72_0_0.png) | Alcance esperado de 9,948 m. A leitura ficou em 9,945 m nas alturas de câmera de 12, 28, 46, 72 e 120 m sobre o piso. |
| [Giro de 90° do sol](poente/sol72_90_0.png) | A sombra acompanhou o giro. O alcance estimado foi de 10,00 m. |
| [Piso 2 m acima da base](poente/sol72_0_2.png) | Alcance de 3,30 m para 1 m de altura exposta. O esperado era 3,32 m. |
| Contorno do telhado no Arcade | O desvio quadrático médio da borda em relação à reta ajustada caiu de **2,02 para 0,12 pixel** no trecho medido. Esse número descreve uma aresta da imagem. |
| Partida local | Um único recurso de profundidade permaneceu ativo na caminhada, nas subidas e descidas, na interrupção da troca e na primeira onda. O sinal de ativação voltou a zero no menu. |

O ensaio do poste usa uma peça de 45 cm de largura, câmera voltada para baixo e 40 pixels por metro. A medição estima o fim da sombra pelo ponto médio de contraste e desconta a meia largura projetada da peça. A resolução do teste é de 2,5 cm por pixel. Para a diagonal do Arcade, foram analisadas as linhas 460 a 589 do PNG de 1720 × 596. Em cada linha, a posição interpolada em que a diferença R − B cruza −10 identifica a passagem do violeta ao tom iluminado. A medida é a raiz da média dos quadrados dos resíduos horizontais em relação à reta ajustada.

### Desempenho nesta etapa

Player Windows x64, Unity 6000.3.10f1, Direct3D 12, Radeon RX 9070 XT, perfil PC. Cada cenário inclui três passagens. A câmera renderizou em uma textura de 1920 × 1080, sem HUD e sem apresentação ao monitor. O contador de GPU retornou zero, portanto o tempo de GPU separado continua indisponível.

| Percurso | Quadros | Mediana | P95 | Máximo |
|---|---:|---:|---:|---:|
| Rua | 1.868 | 2,49 ms | 3,56 ms | 6,03 ms |
| Subida | 1.047 | 2,91 ms | 5,02 ms | 10,45 ms |
| Descida | 1.151 | 2,67 ms | 4,62 ms | 7,01 ms |
| Onda | 2.017 | 3,60 ms | 5,21 ms | 9,53 ms |

A rodada final ficou abaixo de 16,67 ms nos 6.083 quadros medidos. Uma variante intermediária registrou um pico de 39,52 ms na subida. Essa medição não garante 60 FPS na tela com HUD ou ondas mais cheias. O build de teste terminou com `Succeeded` e as mesmas 253 ocorrências de erro anteriores. Os quatro avisos já presentes em `Pisos.hlsl` e `Urbanismo.hlsl` permanecem. Não apareceram erros de compilação dos novos shaders ou scripts. O teste local não dependeu de autenticação EOS.

---

# Histórico · Primeira revisão de luz

[Comparar oito enquadramentos](index.html?historico=1) · [Assistir à troca de câmera](percurso.mp4) · [Voltar ao mapa](../../Ponte.md)

Em 13 de dezembro de 2026, a revisão da `CenaMapaNOVO` preservou a direção do sol, a luz dourada, os violetas e as cores dos letreiros. A rua ganhou sombras de contato e detalhe na luz. Na construção, as duas rotas e as oito plataformas continuam visíveis. Os arquivos são locais a [Solana](../../../../Assets/Mapas/Solana/). A cena, a arquitetura, os materiais, a câmera, o perfil global e as configurações de qualidade permaneceram fora da alteração.

## 1 · Referência visual

O comparativo usa pares renderizados pelo Unity com a mesma geometria, câmera e pós ligado em cada enquadramento. As capturas originais do pedido orientaram as posições. As imagens do Editor usam uma câmera de teste em perspectiva, com HDR e sombras, orientada pelo alvo abaixo e vetor vertical Y. A galeria identifica separadamente a câmera da partida.

| Enquadramento | Posição XYZ | Alvo XYZ | FOV vertical | Pixels |
|---|---|---|---:|---:|
| Civic Dr | 101 / 32 / −38 | 119 / 20,2 / −51 | 39° | 1720 × 596 e 3440 × 1440 |
| Arcade | 97 / 43 / −14 | 83 / 21 / 18 | 43° | 1720 × 596 |
| Estacionamento | 105 / 24 / 12 | 96 / 21 / 14 | 43° | 1330 × 630 |
| Cinema | 108 / 23 / −62 | 128 / 22 / −60 | 48° | 1330 × 630 |
| Contraluz | 110 / 24 / 16 | 59 / 24 / 18 | 50° | 1330 × 630 |
| Construção no Editor | −10 / 201 / −21 | rotação 90° / 0° / 0° | 60° | 1440 × 810 |

A tabela mede o brilho médio aparente dos PNGs em uma escala de 0 a 255, com pesos RGB de 0,2126, 0,7152 e 0,0722. A última coluna conta pixels com pelo menos um canal em 254 ou 255. Isso inclui cores saturadas intencionais, como neon. Não equivale à medição física de exposição ou à porcentagem de pixels brancos.

| Câmera do Editor | Brilho médio antes → depois | Pixels próximos ao limite antes → depois |
|---|---:|---:|
| Civic Dr | 126,6 → 106,2 | 11,584% → 0,010% |
| Arcade | 125,0 → 106,5 | 6,520% → 0,026% |
| Estacionamento | 95,5 → 78,2 | 0,260% → 0,000% |
| Cinema | 120,9 → 101,0 | 14,803% → 0,376% |
| Contraluz | 111,6 → 91,8 | 5,167% → 0,130% |
| Construção | 114,7 → 112,5 | 0,397% → 0,000% |

## 2 · Luz direta e céu

Baixar a intensidade da luz de 1,51 para 1,05 manteve o brilho médio da Civic Dr em 126,6. Subir a força da sombra de 0,85 para 1 baixou a média para 122,5, mas deixou 10,879% dos pixels perto do limite. Desligar o pós elevou essa fração a 14,140%. O próprio material do bairro calcula a maior parte dos tons claros. Por isso, os valores do sol foram preservados, assim como céu, água, direção das sombras e bias.

## 3 · Materiais

- [Bairro.shader](../../../../Assets/Mapas/Solana/Bairro.shader) reduz o preenchimento nas áreas frias, o brilho de borda, o espalhamento e o véu em contraluz. [LuzSolana.hlsl](../../../../Assets/Mapas/Solana/LuzSolana.hlsl) comprime os picos acima de 0,78 com um fator comum aos três canais para preservar o matiz. A emissão das placas segue um ramo próprio.
- [Copas.shader](../../../../Assets/Mapas/Solana/Copas.shader), [Troncos.shader](../../../../Assets/Mapas/Solana/Troncos.shader) e [Vegetacao.shader](../../../../Assets/Mapas/Solana/Vegetacao.shader) compartilham a leitura de sombras e a referência de altura. Permanecem os recortes da vegetação e a pintura por vértice.

## 4 · Oclusão e sombras

- **Piso.** O canal R de `Sombras.png` pesa 69% na leitura fina de perto, antes 42%. Entre 12 e 66 m, a mistura retorna gradualmente à leitura mais suave. O canal G assume a sombra distante durante a saída da sombra dinâmica. Isso evita duas silhuetas concorrentes na mesma calçada.
- **Borda.** No caminho Direct3D de uma cascata sem sombras suaves, quatro leituras de comparação ponderadas simulam um filtro 3 × 3 nos materiais de Solana. Os demais caminhos usam a função da URP. O atlas de 2048, a distância de 50 m, a máscara de 2048 e o renderer compartilhado foram mantidos. Unidades móveis continuam usando o alcance e os materiais originais.
- **Contato.** [OclusaoSolana.cs](../../../../Assets/Mapas/Solana/OclusaoSolana.cs) agenda [um passe de profundidade](../../../../Assets/Mapas/Solana/Resources/OclusaoSolana.shader) antes das transparências na vista de cena e na câmera principal em perspectiva do mapa. Usa duas distâncias em seis direções e limita o escurecimento a 32% no canal de maior efeito. A influência diminui entre 28 e 54 m de profundidade e entre Y = 42 e 70. A partir de Y = 70 o passe sai da fila. A oclusão depende da geometria visível e não substitui sombras de objetos fora da tela.

## 5 · Pós e construção

O perfil [FimDeTarde.asset](../../../../Assets/Mapas/Solana/FimDeTarde.asset) controla o brilho. Bloom passou de 0,31 para 0,20, com limiar de 0,981 para 1,045. O reflexo de lente herdado de 3,8 recebeu uma substituição local de 0,25. O teste com Neutral atenuou também os neons. A configuração final conserva o mapeamento de tons desligado, exposição de −0,11 EV, contraste 3 e saturação 6.

A interpolação para a vista de construção continua entre Y = 70 e 158. No executável, a câmera passou de Y ≈ 23,7 para Y = 201 e voltou. No teste com `VisibilidadeReduzida`, a névoa de densidade 0,015 saiu durante a construção e foi restaurada na rua. A camada `Trilhas` fez o inverso. Interromper a subida e a descida preservou o estado final esperado. O material do passe foi liberado ao voltar ao menu.

## 6 · Integração e custo

**Ambiente.** Unity 6000.3.10f1, Windows x64, Direct3D 12, Radeon RX 9070 XT, perfil PC, `meuURP`, Gamma, 1920 × 1080, VSync desligado. Os testes rodaram em cópia isolada com preferências e dados temporários. As compilações usaram as mesmas cenas, o mesmo ajuste de serialização e o mesmo roteiro local para os dois lados. A comparação final usa `Solana.fbx` com SHA-256 iniciado em `F4DAE5917749`, cena `20910EAA8FCF` e máscara `358F8E0EEB4C`. O par final incorpora o reposicionamento de `Canteiros 1`. O vídeo e as rodadas anteriores usam a posição anterior desse canteiro.

**Percurso.** Após aquecimento, um host local carrega o mapa a partir do menu com Ayame. A câmera principal parte de (94,21 / 23,67 / 8,25) em frente ao Arcade. Três caminhadas de 1,6 s começam no mesmo ponto, seguidas de três subidas e descidas de 1,1 s em frente ao cinema. A onda 1 é medida do alto em três trechos sucessivos de 2,5 s com 1 a 3 inimigos. A preparação foi acelerada entre medições. Os trechos medidos rodam em velocidade normal.

**Limite da medição.** O executável em modo de lote não apresentou a imagem na janela oculta. A câmera foi renderizada explicitamente a cada quadro em uma textura de 1920 × 1080 e as imagens foram conferidas. Os números abaixo usam o intervalo de quadro do Unity, sem HUD sobreposto e sem apresentação no monitor. O contador de GPU retornou zero, portanto não há mediana de GPU válida. A diferença entre execuções inclui a variação de carga da máquina.

| Percurso | FPS médio antes → depois | Mediana em ms | P95 em ms | Máximo em ms |
|---|---:|---:|---:|---:|
| Rua | 511,2 → 415,0 | 1,874 → 2,315 | 2,567 → 3,737 | 5,049 → 6,206 |
| Subida | 452,2 → 470,7 | 2,109 → 1,964 | 3,068 → 2,962 | 6,725 → 8,970 |
| Descida | 496,2 → 528,9 | 1,822 → 1,742 | 3,118 → 2,784 | 5,790 → 4,647 |
| Onda | 371,3 → 379,3 | 2,601 → 2,499 | 3,422 → 3,462 | 5,777 → 5,733 |

Na rua, o acréscimo mediano foi de 0,441 ms. Nenhum dos 8.145 quadros medidos depois do ajuste no par final excedeu 16,67 ms. No [histórico das medições](quadros.csv), houve picos isolados tanto na referência quanto na revisão. Uma rodada anterior em lote registrou 69,0 ms antes e 97,2 ms depois na subida. A janela oculta chegou a 108,0 ms durante a onda, na vista aérea com o passe de contato desligado. A origem desses picos permanece indeterminada. Para validar 60 FPS contínuos, ainda é preciso medir o jogo apresentado na tela com HUD, tempo de GPU válido e ondas mais cheias. O vídeo a 24 FPS é apenas uma referência visual.

**Isolamento e verificações.** No Editor de teste, a câmera de referência foi renderizada a Y = 24 e Y = 201 nas oito cenas habilitadas e o mapa foi reaberto. Apenas a vista baixa de `CenaMapaNOVO` criou o passe. `NetworkBootstrap`, `MenuScene`, `LobbyScene`, `CenaSeleçao`, `EscolherCaminho`, `Win` e `Lose` ficaram sem ele. As referências diretas aos materiais do bairro nas cenas e ao perfil de volume também ficaram restritas ao mapa. No executável, o roteiro automatizado abriu uma sessão local, percorreu o mapa e voltou ao menu. Não houve autenticação EOS, percurso interativo pelo lobby e seleção, partida remota ou vitória e derrota jogadas.

**Compilação.** Em [CenaMapaNOVODirectPlayBootstrap.cs](../../../../Assets/CoreScripts/Managers/CenaMapaNOVODirectPlayBootstrap.cs), `allowOutsideEditor` agora é serializado nos dois ambientes e fica oculto no Inspector. O valor padrão continua falso no executável e o Editor continua permitindo o início direto. Essa diferença de campos bloqueava a geração do Player. Os dois builds concluíram com `Succeeded`, embora o relatório ainda conte 253 erros em ambos, incluindo mensagens de conflito no recurso de fonte Fraunces. Permanecem avisos anteriores dos shaders de piso em `Pisos.hlsl` e `Urbanismo.hlsl`, além de avisos de NavMesh no teste. Não houve erro de compilação de C# ou dos novos shaders. A cópia de teste usou configuração local de EOS sem credenciais reais.

### Manutenção

Depois de mover modelos ou mudar a direção do sol, abra a cena fora do Play Mode e use **Tools → ExoBeast → Solana → Atualizar sombras do piso**. O recálculo na cópia da cena reproduziu byte a byte a máscara do projeto. `Calcada.mat`, `Asfalto.mat` e `ViasUrbanas.mat` apontam para ela. Novas alterações na arquitetura exigem repetir a verificação.

Para ajustar apenas as sombras próximas, use os limites de alcance e oclusão em `Resources/OclusaoSolana.shader`. Mantenha a altura de término em sincronia com `OclusaoSolana.cs`. Se a cena mudar de caminho, atualize a constante `Mapa`. Preserve o caminho de fallback da URP para plataformas sem o filtro local de Direct3D. A exposição, os neons e as transições devem ser conferidos novamente na câmera do jogador antes de mudar o perfil global.
