# Direção de arte e QA visual para Unity 6

Um conjunto de instruções para orientar o agente em trabalhos de cenário, iluminação, reflexos, VFX e desempenho. Os sete guias estão em inglês. O agente conversa e entrega relatórios em português brasileiro. As fichas da equipe também estão em português.

## Integração no ExoBeast

O [AGENTS.md](AGENTS.md) do projeto encaminha as tarefas visuais para [UNITY_VISUAL.md](UNITY_VISUAL.md). Os guias ficam em `docs/Visual/`, com a grafia usada no repositório. A instalação abaixo serve para uma cópia nova. Preserve a integração existente ao atualizar o pacote.

## Instalação

1. Extraia o ZIP em uma pasta temporária. Abra a pasta `Unity6_Visual_Agents`.
2. Localize a raiz do projeto Unity, onde ficam `Assets/`, `Packages/` e `ProjectSettings/`. Copie para esse nível as pastas `docs/Visual/` e `ArtRef/`. Preserve qualquer arquivo existente de mesmo nome e mescle seu conteúdo. Deixe os guias fora de `Assets/`.
3. Se ainda não houver um `AGENTS.md` na raiz do projeto, copie o [arquivo principal](AGENTS.md) para lá. Se já houver, siga a integração abaixo. Mantenha este guia na mesma raiz para preservar os links.
4. Inicie uma nova sessão do Codex na raiz do projeto Unity. Faça primeiro a verificação de leitura abaixo. Em um monorepo, abra o diretório do projeto Unity ou faça o guia da raiz apontar para o arquivo do subprojeto.

Estes arquivos orientam o agente. A instalação não modifica o Editor nem cria uma integração automática para capturar imagens. A validação visual exige acesso a renders, imagens ou vídeos. Se o agente só puder ler o repositório, ele deve explicar essa limitação.

## Se já existe um arquivo de instruções

Você pode integrar as seções ao arquivo atual ou salvar o `AGENTS.md` do pacote como `UNITY_VISUAL.md` ao lado dele, mantendo o conteúdo e os caminhos relativos. Na segunda opção, acrescente o trecho abaixo ao arquivo de instruções ativo. Evite criar um `AGENTS.override.md` apenas para instalar este pacote.

```markdown
## Unity visual tasks

For scene art, environment layout, lighting, reflections, materials, VFX
or rendering performance, read and apply [Unity visual guidance](UNITY_VISUAL.md)
before acting. Follow the linked guides relevant to the task.
```

Se houver um `AGENTS.override.md` ativo no mesmo diretório, integre a chamada nele. O Codex seleciona um arquivo de instruções por nível. Confira também se algum guia do projeto já estabelece outra política de branches, assets ou validação.

## Primeira verificação

Envie este pedido ao agente com o projeto aberto.

> Faça uma auditoria somente de leitura. Identifique o guia visual ativo, a versão da Unity, o pipeline e o renderer em uso, a câmera de jogo e os meios disponíveis para obter capturas. Diga quais documentos você usaria para investigar reflexos que desaparecem ao girar a câmera. Separe o que conseguiu confirmar do que ainda depende de executar a cena. Não altere arquivos.

Para um teste local, o agente deve selecionar iluminação e QA, preservar a direção aprovada e consultar desempenho se houver custo relevante. Se o agente abrir todos os módulos para qualquer tarefa, verifique a integração das instruções.

## Onde registrar cada decisão

| Documento | Quando usar |
| --- | --- |
| [UNITY_VISUAL.md](UNITY_VISUAL.md) | Escolher o fluxo, proteger o projeto e definir a autonomia |
| [ART_DIRECTION.md](docs/Visual/ART_DIRECTION.md) | Registrar a identidade, os limites do projeto e as decisões aprovadas ou rejeitadas |
| [VISUAL_QA.md](docs/Visual/VISUAL_QA.md) | Comparar capturas, classificar evidências e encerrar o refinamento |
| [ENVIRONMENT_ART.md](docs/Visual/ENVIRONMENT_ART.md) | Construir ruas, praças, vegetação, arquitetura e detalhes com função |
| [LIGHTING.md](docs/Visual/LIGHTING.md) | Investigar luz, exposição, atmosfera, materiais e reflexos |
| [VFX.md](docs/Visual/VFX.md) | Conferir leitura, tempo, movimento e custo dos efeitos |
| [PERFORMANCE.md](docs/Visual/PERFORMANCE.md) | Registrar metas por plataforma e comparar medições equivalentes |

Cadastre as informações conhecidas nas fichas de [referências](ArtRef/README.md), [câmeras](ArtRef/cameras.md) e [percursos](ArtRef/paths.md). A equipe edita essas fichas. O agente mantém a pasta protegida. Os exemplos são ilustrativos. Um traço nas tabelas significa que o dado está em aberto.

## Dois pedidos para começar

**Correção localizada de reflexos**

> Na cópia de trabalho da cena, investigue por que a fachada perde detalhes refletidos ao virar a câmera. Preserve os prédios, a iluminação aprovada e os assets compartilhados. Compare a origem do reflexo com o resultado no material e teste uma hipótese de cada vez. Mostre o mesmo enquadramento antes e depois e o trecho em movimento. Se a correção depender de configuração global, apresente o diagnóstico e o impacto da mudança.

**Estudo de um quarteirão**

> Trabalhe em um quarteirão piloto. Preserve edifícios, rotas e a câmera de gameplay. Reorganize a ligação entre calçadas, travessias, estacionamento e praça. Mostre duas alternativas rápidas para a entrada da praça se houver uma escolha real de composição. Compare as vistas de chegada e retorno. Não expanda para o restante do mapa nesta etapa.

## Como avaliar a entrega

Exija evidência para o que foi observado. Uma captura sozinha não demonstra estabilidade em movimento. Um teste no Editor não confirma o desempenho no dispositivo final. Se o resultado já atende ao objetivo, o agente pode encerrar sem inventar defeitos. Registre a escolha aprovada e o motivo para que a próxima tarefa preserve o que funcionou.

## Fundamentos e fontes

O conteúdo adapta o guia original de trabalho visual para o fluxo da equipe. As regras de autonomia, proteção, composição e revisão são escolhas de produção ajustáveis ao projeto. Consulte a documentação correspondente à versão instalada.

- [OpenAI · Como o Codex localiza instruções](https://learn.chatgpt.com/docs/agent-configuration/agents-md) — ordem de leitura e escopo por diretório.
- [OpenAI · Trabalho visual iterativo](https://learn.chatgpt.com/docs/long-running-work?surface=app) — inspeção dos renders e refinamento.
- [Unity · Referências entre assets](https://docs.unity3d.com/6000.0/Documentation/Manual/assets-direct-reference.html) e [materiais compartilhados](https://docs.unity3d.com/6000.0/Documentation/ScriptReference/Renderer-sharedMaterial.html) — identidade e dependências.
- [Unity · Overrides de instâncias de prefab](https://docs.unity3d.com/6000.0/Documentation/Manual/PrefabInstanceOverrides.html) — diferenças entre a instância e o original.
- [Unity · Reflection Probes no URP](https://docs.unity.com/en-us/engine/6000.0/manual/lighting-overview/lighting/reflection-probes/introduction) — volumes de influência e transições.
- [Unity · Frame Debugger](https://docs.unity3d.com/6000.0/Documentation/Manual/FrameDebugger.html) e [Profiler](https://docs.unity3d.com/6000.0/Documentation/Manual/Profiler.html) — análise de renderização e desempenho.
