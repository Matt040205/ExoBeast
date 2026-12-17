# Solana • Desempenho das colisões e da busca de alvos

> **Etapas 3 e 4** · [Fontes, captação Aqua, câmera e habilidades da Ayame](otimizacao-3-4.md). Os números abaixo registram a fase anterior a essas mudanças.

16/12/2026 · Unity 6000.3.10f1 · [CenaMapaNOVO](../../../../Assets/Cenas/CenaMapaNOVO.unity) · [Revisão anterior](README.md)

A referência para esta comparação é a cena **com as colisões já corrigidas**. A alta histórica de 45,8% veio de um lote de 8.204 consultas após a correção de colisores. A busca da IA é uma operação diferente. Os ganhos das duas etapas não podem ser somados.

## Etapa 1 • Contornos físicos de 42 canteiros

O [importador](../../../../Assets/Editor/Solana/ContornoJardinsSolana.cs) lê a [lista de peças](../../../../Assets/Mapas/Solana/ContornoJardins.solanabordas) e deriva as malhas de colisão de `Coqueiros.solanapalmas`. A cena recebeu somente 42 alterações de referência `MeshCollider.m_Mesh`. Os vínculos visuais originais continuam nos filtros de malha. O perfil mantém o tampo, os dois chanfros, os contornos internos e externos e os pisos dos 19 canteiros fechados. Os 23 jardins abertos conservaram o centro livre. As paredes abaixo dos chanfros passaram a ser retas.

**14.686 → 10.566 triângulos físicos**, redução de 28,1%. Os protótipos de 8.506 e 6.446 triângulos perderam contatos, inclusive em Tapes 99, e foram descartados. A prioridade foi preservar os contatos acima do piso.

| Lote de consultas | Mediana anterior | Mediana atual | Redução | P95 anterior → atual |
| --- | ---: | ---: | ---: | ---: |
| Grade urbana, 8.204 | 12,669 ms | 12,373 ms | 2,34% | 14,168 → 13,901 ms |
| Regiões dos canteiros, 10.752 | 51,532 ms | 44,172 ms | 14,28% | 56,434 → 48,365 ms |

[120 medições dos canteiros](medicoes-canteiros.csv). Na mesma execução isolada, o teste alternou a ordem das versões por dez rodadas, descartando duas passagens de aquecimento e medindo seis por versão em cada rodada. Os 2.051 centros da grade geral e os 64 centros por canteiro usam quatro direções, alcance de 2,65 m e cápsula de 0,75 × 1,50 m. A grade geral melhorou em oito das dez rodadas. A grade dos canteiros melhorou em todas.

A meta experimental de 9,5 ms para a grade urbana ficou em aberto. Uma execução avulsa da versão otimizada mediu 12,522 ms. A mediana de 11,742 ms registrada em uma sessão anterior usava outra janela de tempo. Para isolar o custo da geometria, o comparativo acima alterna as duas versões no mesmo processo.

### Conferência da geometria

- As 18.956 consultas de deslocamento tiveram o mesmo primeiro obstáculo ou a mesma ausência de impacto nas duas versões. A maior diferença na distância de contato foi de 2,351 mm na grade urbana e 1,30 mm junto aos canteiros.
- A sondagem de 3.032.349 pontos das malhas repetiu as mesmas posições e normais. Mudaram 98 primeiros resultados, incluindo 86 transições entre impacto e passagem em amostras de forração. Em todas as mudanças de objeto ou distância acima de 3 mm, a cápsula de teste atingia a peça com a base ao menos 46 cm abaixo da altura do terreno amostrada. A parede baixa simplificada tem geometria diferente nessa região.
- A reimportação de 13 recursos e a reabertura conservaram as 42 referências. As verificações da navegação existente e da navegação recalculada deram o mesmo resultado que a referência. Ponte 12/12, Esgoto 16/16, oito plataformas com 72 posições válidas, 22.407 sondas de vias sem lacunas e 691 troncos acessíveis. O NavMesh do projeto principal não foi regravado.
- A cena depende do importador, da lista de peças e de seus dois arquivos `.meta`. Se a origem mudar o perfil vertical ou trocar as chaves de peças, o importador sinaliza a incompatibilidade. Revalide a geometria antes de atualizar a lista.

## Etapa 2 • Busca de construções pelos inimigos

[EnemyController.cs](../../../../Assets/CoreScripts/Enemy/EnemyController.cs) consulta os registros de torres e construções já mantidos por [BuildManager.cs](../../../../Assets/CoreScripts/Towers/BuildManager.cs). O filtro usa distância horizontal para ordenar os alvos e testa o alcance tridimensional contra os colisores habilitados da raiz. Mantém a alternância entre jogador e construção. Quando o registro está indisponível ou vazio, quando há empate ou forma não suportada, a busca usa a física. Se a consulta de contingência preencher o vetor, ele cresce e a busca se repete.

### Partida com oito torres

O Teste Rápido local carregou a Ayame 02b. O ensaio instanciou e registrou oito cópias de `TorretaSamurai` pela rede local do jogo. A comparação usou uma sonda com o componente real de IA em 384 origens e raios, executando os dois algoritmos no mesmo cenário. A referência de precisão foi uma busca de esfera sem o limite de 64, seguida da seleção do alvo elegível mais próximo.

| Resultado por lote | Anterior | Atual |
| --- | ---: | ---: |
| Mediana de 16 repetições | 42,425 ms | 0,663 ms |
| Percentil 95 | 49,948 ms | 0,710 ms |
| Consultas com alvo | 288 | 296 |
| Resultados idênticos à referência | 376/384 | 384/384 |

A mediana caiu **98,44% para a rotina isolada no Editor**. Esse lote concentra 384 decisões consecutivas. O teste não representa 384 inimigos ativos nem mede ganho de FPS. O custo de localizar componentes ausentes no Editor também pode diferir do custo em build. O teste registrou a alternância entre a comandante e a torre e a volta dos dois registros de oito para zero depois da remoção das torres.

### Casos controlados

[Tempos e alocações](medicoes-alvos.csv) · [44 decisões divergentes](alvos-divergentes.csv)

Com 0, 1, 4, 8, 16 e 32 conjuntos de teste, foram 384 casos por quantidade e 30 medições de cada algoritmo por conjunto. As buscas coincidiram com a referência completa em 2.304/2.304 casos na nova versão e 2.260/2.304 na antiga. Todos os 44 erros antigos ocorreram com a esfera cheia. Foram 29 alvos omitidos e 15 escolhas diferentes. Uma distância anterior em branco indica ausência de alvo válido. Também foram conferidos alcance no limite, altura, colisores desligados, retorno ao estado ativo, destruição e recuperação de torre local e busca de contingência com 96 obstáculos.

## Regressão com as duas etapas

[56 trajetos e 8.087 registros por partida](trajetos-otimizacao.csv). A etapa 1 repetiu as posições anteriores em todos os registros. Com ambas as etapas, houve uma diferença vertical transitória de até 5,28 mm durante sete registros logo após o reposicionamento do caso lateral. Os estados de apoio e as posições finais permaneceram iguais. As duas partidas preservaram os 25 cm máximos de imersão no rio e a classificação dos 1.506 volumes, incluindo os 25 que exigem isolamento para o teste do controlador. O dash mantém as duas limitações já registradas.

As etapas 3 e 4 permanecem fora desta alteração. Não houve mudança em fontes, captação de água, câmera, habilidades, movimento ou configurações globais da física. Build, clientes remotos e carga sustentada de hordas em multiplayer permanecem sem medição.

| Referência | SHA-256 |
| --- | --- |
| Cena antes da etapa 1 | `9301E13194116D5A639EEB6AE235B921A108C84C7240499322A89383E02C0D56` |
| Cena aplicada | `654F3ACC72138980E459E1E8331D8CD4D1C8CAA185C72415C550CE9774DFCA3D` |
| EnemyController aplicado | `41DC9E19D05AA76BA6AD18E098E5C79F37C8CDF8FBB0E7AC809E9AEB181AD6D8` |
