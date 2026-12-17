# Solana • Colisões da água, câmera e habilidades

16/12/2026 · Unity 6000.3.10f1 · [CenaMapaNOVO](../../../../Assets/Cenas/CenaMapaNOVO.unity) · [Etapas 1 e 2](otimizacao.md) · [Inventário inicial](README.md)

A referência inclui os 42 canteiros otimizados e a busca de alvos da IA já revisada. Os testes ocorreram em uma cópia isolada do projeto. A etapa 3 compara geometrias no mesmo processo. A etapa 4 compara as consultas antigas e novas na cena da etapa 3, com o mesmo conjunto de obstáculos e alvos. Os tempos são medianas por lote no Editor. Eles medem trabalhos diferentes e não se somam.

## Etapa 3 • Fontes e captação Aqua

O [importador de colisões](../../../../Assets/Editor/Solana/ColisaoAguaSolana.cs) lê as [duas origens](../../../../Assets/Mapas/Solana/ColisaoAgua.solanaagua) e gera três malhas físicas. As duas fontes reutilizam a mesma malha. A cena mudou em três referências de malha física, um novo componente e sua inclusão na lista do objeto da captação. Os modelos, materiais, transformações e colisores das demais peças continuam iguais.

- **Blue Bay e Prefeitura.** O prisma sólido existente em cada fonte já cobre o interior da bacia. Foram removidos apenas triângulos com os três vértices dentro do volume inscrito, com margem de segurança. Cada bacia passou de 4.416 para 1.792 triângulos, uma redução de 59,4%. Os dois núcleos de 124 triângulos permanecem.
- **Captação Aqua 06.** A divisão no vão de 12,42 m separou as caixas envolventes dos dois conjuntos. Os 18.816 triângulos e os relevos externos foram preservados. A malha física compartilha vértices de posição idêntica, com 11.744 posições contra 12.832 do modelo visual. O objeto continua o mesmo, agora com dois MeshColliders estáticos. O total de volumes da varredura passou de 1.506 para 1.507.
- **Alternativas descartadas.** As versões de 15.936 e 13.776 triângulos removiam aros e faixas dos tubos. Embora a contagem de acertos se mantivesse, a distância de contato mudou em até 1,406 m. A divisão sem cortar o relevo preservou as superfícies de apoio.

[40 medições por versão e por região](medicoes-agua.csv) · [50 medições por versão na grade](grade-agua.csv). Estado 0 indica a referência e 1, a etapa 3. Foram dez rodadas alternando a ordem, com aquecimento descartado.

| Região | Consultas por lote | Antes | Etapa 3 | Redução | Acertos antes e depois |
| --- | ---: | ---: | ---: | ---: | ---: |
| Duas fontes | 3.456 | 29,65 ms | 24,49 ms | 17,4% | 3.456 |
| Tubos e suportes | 11.088 | 86,96 ms | 85,81 ms | 1,3% | 10.588 |
| Vão entre estações | 3.072 | 4,78 ms | 4,37 ms | 8,6% | 3.016 |
| Grade urbana | 8.204 | 10,24 ms | 10,17 ms | 0,6% | 1.489 |

As sondagens usaram a cápsula de 1,50 × 0,75 m e a esfera de câmera de raio 0,20 m. Nas 14.544 comparações detalhadas, o primeiro objeto atingido ou a ausência de contato coincidiu em todos os casos. As diferenças máximas de distância foram 0,15 mm nas fontes e 3,35 mm nos tubos. A grade e o vão comparam contagens de acertos. A redução junto aos tubos oscilou entre rodadas, inclusive com uma rodada exploratória mais lenta. O benefício mais claro ficou nas fontes.

A grade original de 8.204 lançamentos mede colisão estática. O ensaio isolado da cena final marcou 9,48 ms, mas a comparação alternada ficou em **10,17 ms**. A meta de 9,5 ms ainda não foi demonstrada de forma consistente. Os ganhos da etapa 4 não entram nessa grade.

## Etapa 4 • Consultas recorrentes

A [câmera](../../../../Assets/Personagens/Player/CameraController.cs) usa uma esfera com o mesmo raio e máscara, ignora gatilhos e descarta o próprio jogador. Busca o impacto mais próximo entre todos os válidos. A [aura da comandante](../../../../Assets/Personagens/Ayame/CoreScripts/CommanderPassiveAura.cs) e as habilidades de armadura, cura, legado, renascimento, multi-tiro e Dança das Nove Caudas usam [consultas por instância](../../../../Assets/Personagens/Ayame/CoreScripts/ConsultaEmEsfera.cs). O buffer cresce e a consulta é repetida quando a capacidade é atingida. Isso evita perder o último candidato em áreas densas.

Os quatro prefabs com TowerController estão na camada Towers. Os três com EnemyHealthSystem estão na camada Enemy. Novos prefabs desses tipos precisam manter a camada correspondente no objeto que contém o componente e o colisor. As consultas preservam a regra global de gatilhos das habilidades. A comandante elimina alvos repetidos. Cura, multi-tiro e os pulsos mantêm as ocorrências por colisor do comportamento anterior.

[24 medições alternadas por versão e lote](medicoes-consultas.csv), após três rodadas de aquecimento. Estado 0 indica a consulta antiga e 1, a nova. O host local tinha oito torres Samurai reais. Os inimigos do ensaio eram objetos controlados com EnemyHealthSystem e um ou dois colisores. Os lotes de aura e pulso medem a coleta dos alvos, sem aplicar dano ou simular a horda inteira.

| Lote | Antes | Etapa 4 | Redução | Resultado antes e depois |
| --- | ---: | ---: | ---: | ---: |
| Câmera, 1.024 consultas | 2,555 ms | 2,005 ms | 21,5% | 258 obstruções |
| Aura da comandante, 384 consultas | 10,567 ms | 0,482 ms | 95,4% | 212 ocorrências de torres |
| Pulso de 5 m, 256 consultas com 32 inimigos | 6,033 ms | 1,111 ms | 81,6% | 4.606 ocorrências de alvos |

A mediana da variação de memória gerenciada em uso por lote passou de 76 KiB, 2.580 KiB e 1.656 KiB, respectivamente, para 0 KiB após o aquecimento. Não houve coleta registrada nos lotes finais. São variações de memória do Mono no Editor, sujeitas à granularidade do alocador. O contador de bytes por thread retornou zero até para um vetor de controle de 65.536 bytes e foi descartado. A criação das instâncias e o crescimento dos buffers ainda podem alocar memória.

### Equivalência em jogo

- **Câmera.** Em 1.120 consultas de teste, inclusive uma sequência com 96 obstáculos, a distância divergiu em 70 consultas por até 0,0015 mm. O buffer chegou a 128 posições. Em uma execução adicional com os dois cálculos no mesmo quadro, as 9.791 distâncias de jogo foram idênticas. A comparação de 252 amostras da câmera entre partidas independentes registrou até 8,35 mm de deslocamento transitório na primeira passagem e 1,34 mm na última, sem mudança de ângulo. A causa dessa variação entre partidas permanece indeterminada.
- **Torres.** Nas 769 buscas, ordem, multiplicidade e lista de torres distintas coincidiram. O caso mais denso teve 96 colisores de oito torres. A velocidade de ataque foi de 3 para 3,45 e voltou a 3. A armadura foi de 0 para 0,2 e voltou a 0. O legado retirou os bônus na saída e excluiu a própria torre. Com dois colisores, a cura levou a vida de 1 a 11. O renascimento recuperou 4 pontos, os 20% esperados, e ativou 90 s de recarga.
- **Inimigos.** As 1.280 consultas com 0, 1, 8, 32 e 64 inimigos coincidiram na identidade, ordem e repetição dos alvos. Houve até 86 colisores válidos. A consulta após a remoção ficou vazia. Os testes de multi-tiro e da Dança das Nove Caudas cobriram os candidatos, sem reproduzir uma partida de combate completa.
- **IA da etapa 2.** As 384 decisões do host coincidiram com a busca sem limite, incluindo 30 casos em que o buffer antigo atingia a capacidade. O registro voltou a zero após remover as oito torres.

## Regressão de movimento e do mapa

[Comparação dos 68 trajetos por etapa](trajetos-agua-consultas.csv). Cada etapa foi comparada à versão anterior à etapa 3. Foram 56 trajetos anteriores e 12 focados nas fontes e na captação. Com a Ayame 02b no Teste Rápido a 60 passos por segundo, as 9.431 posições e estados de apoio coincidiram em cada partida. As duas fontes, os dois conjuntos de tubos e o topo da captação continuaram acessíveis. A imersão máxima no rio permaneceu em 25 cm.

As rotas da Ponte e do Esgoto passaram em 12/12 e 16/16 trechos. A navegação pré-existente e a reconstruída na cópia produziram os mesmos resultados de verificação. As oito plataformas aceitaram as 72 posições previstas e as quatro tentativas inválidas foram rejeitadas. Os 4.027 pontos de perímetro continuaram com piso. Os 691 troncos acessíveis mantiveram colisão. A classificação de contato mudou apenas com a divisão da captação em dois volumes. Os 25 volumes que exigem verificação isolada continuam nessa categoria.

As [limitações do dash já documentadas](README.md) permanecem. A mudança preserva movimento, animações, tempos das habilidades, regras de dano e configurações globais de física. Build, clientes remotos, carga sustentada de hordas e FPS de uma partida completa não foram medidos.

| Cena | SHA-256 |
| --- | --- |
| Após etapas 1 e 2 | `654F3ACC72138980E459E1E8331D8CD4D1C8CAA185C72415C550CE9774DFCA3D` |
| Após etapas 3 e 4 | `04E9E1E69D26A8D6CE2230493101D12D9F81E1A2530D18A1B579B78D384B9C34` |
