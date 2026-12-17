# Câmeras de comparação

A equipe preenche uma ficha por enquadramento recorrente. O agente consulta essas fichas. Na ausência de cadastro, ele pode registrar câmeras provisórias nas notas da execução. Os exemplos abaixo não definem medidas do projeto.

## Cadastro

| ID | Cena e área | Câmera, rig ou marcador | Objetivo da vista | Referência | Estado |
| --- | --- | --- | --- | --- | --- |
| — | — | — | — | — | — |

## Ficha para duplicar

```text
ID estável
Cena, versão e ponto de entrada
Caminho do objeto ou rig e estado em Play Mode
Posição XYZ e espaço de coordenadas
Ângulos de Euler em graus ou quatérnio XYZW e espaço de coordenadas
Pai ou alvo de acompanhamento e deslocamento
Projeção e FOV com eixo, tamanho ortográfico ou parâmetros físicos
Altura da câmera em relação ao chão e escala do mundo
Resolução, proporção, escala de renderização e nível de qualidade
Hora do dia, clima, exposição, pós-processamento e estado do jogo
Tempo de estabilização antes da captura e semente, se aplicável
Elemento que deve ser legível e elementos que devem ficar inalterados
Referência associada e restrições
```

Para uma câmera dinâmica, identifique o personagem, o estado do rig e a forma de repetir o enquadramento. Registre a pose final observada. Não confunda a altura do jogador com a altura da câmera.

## Sugestões para um quarteirão

| ID ilustrativo | O que enquadrar | O que verificar |
| --- | --- | --- |
| `aproximacao` | A entrada pela rota de jogo | Destino, travessia e silhueta |
| `esquina` | A calçada, o meio-fio e a fachada em ângulo | Escala, rampas e transições |
| `reflexo` | A superfície sob incidência oblíqua | Nitidez, continuidade e objetos refletidos |
| `contato` | A base de um poste ou banco | Suporte físico, sombra e sobreposição |
| `retorno` | O mesmo local visto no sentido inverso | Oclusão, fachadas e regressões |

Use apenas as vistas úteis para a tarefa. Consulte os [percursos](paths.md) quando o defeito depender do movimento.
