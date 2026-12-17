# Percursos e eventos reproduzíveis

A equipe cadastra trajetos ou sequências usados na validação. O agente pode anotar um trajeto provisório nas evidências da execução. Um percurso pode usar entrada gravada, animação existente, marcadores com tempos ou uma sequência manual descrita com precisão.

## Cadastro

| ID | Cena | Câmera inicial | Método de reprodução | Duração | Evento ou risco |
| --- | --- | --- | --- | --- | --- |
| — | — | — | — | — | — |

## Ficha para duplicar

```text
Identificador e versão da cena
Câmera e estado inicial do jogador
Método de reprodução e controles necessários
Pontos do caminho, ordem, tempo em segundos e orientação da câmera
Velocidade, pausas, mudanças de direção e alvo observado
Gatilhos, clima, iluminação, semente e estado dos efeitos
Resolução, qualidade, taxa de captura e escala do tempo
Intervalos críticos e resultado esperado
Condições para reiniciar a sequência
```

## Exemplo ilustrativo de inspeção de reflexos

| Tempo | Ação | Sinal a observar |
| --- | --- | --- |
| 0–2 s | Estabilizar a câmera diante da fachada | Referência de exposição e nitidez |
| 2–5 s | Caminhar lateralmente mantendo a fachada visível | Deslizamento, distorção e troca de probes |
| 5–7 s | Girar até o elemento refletido sair do campo da câmera | Dependência de informação visível na tela |
| 7–10 s | Repetir o trecho no sentido oposto | Reaparecimento, cintilação e consistência |

O exemplo não presume uma técnica de reflexão. Para VFX, substitua as etapas por disparo, pico, dissipação e reativação. Para LOD, aproxime-se e afaste-se do mesmo objeto.

Se só houver quadros isolados, registre os tempos amostrados e as lacunas. Consulte [câmeras](cameras.md) e [validação visual](../docs/Visual/VISUAL_QA.md).
