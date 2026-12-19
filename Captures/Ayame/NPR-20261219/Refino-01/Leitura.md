# Ayame 06p · Contorno e brilho

[Comparação interativa](Comparar.html) · [Vídeo do Player](Brilhos.mp4) · [Guia do estúdio](../../../../Assets/CharacterNPR/README.md)

**Inspecionado no estúdio isolado.** Mesma malha, pose, iluminação e câmeras do piloto. O traço refinado está ativo por padrão. As duas opções de linha do Inspector preservam o efeito novo nas roupas. A [comparação anterior](../Comparar.html) registra a versão original.

## O que as referências mostram

| Trecho | Observação e escolha |
| --- | --- |
| 23-14-28 · 00:07,5 e 00:37,5 | Em Furina a linha quente do queixo é mais leve que os cílios. Na vista de corpo inteiro da Lauma os recortes do traje permanecem distintos. A Ayame agora usa uma curva separada para o maxilar. |
| 23-17-07 · 00:04,8 | Na Herta as linhas internas nas pontas da franja são finas e as formas escuras têm mais peso. Reduzi a linha que competia com a faixa de cabelo da Ayame. Ainda vale testar uma máscara que afine só as pontas das mechas e elimine parte da segunda linha no topo. |
| 23-17-07 · 00:38,4 | Em Cyrene a pintura e a transparência definem a borda dos tecidos claros. Os pontos aparecem muito pequenos. A região das fitas da Ayame emite em toda a extensão e a da saia acompanha o alfa da barra. |

O enquadramento de jogo da Ayame é mais distante que os exemplos de menu. As medidas abaixo comparam apenas as duas versões da Ayame. As gravações orientam as decisões artísticas.

## Evidência

- Player isolado D3D11 em textura 1920 × 1080, MSAA 8×. As séries 0, 1 e 2 correspondem a sem contorno, inicial e refinado. As estrelas ficaram desligadas durante essas comparações. Contamos pixels com uma diferença maior que 12 em algum canal de 8 bits contra a imagem sem linha. A área externa usa como base os pixels de fundo no controle.
- Rosto, 43.689 → 29.168 pixels de traço, queda de 33,2%. Câmera de jogo a 4,60 m, 2.225 → 2.778 pixels na borda externa, aumento de 24,9%. Área visível não equivale a espessura linear.
- Máscara gerada a partir das regiões 09, 14 e 15. A barra contém 278 centros no alfa original de 102 a 243 em 255. O laço recebe 730 e as fitas 3.225 no atlas, antes da filtragem e do piscar. Os pontos têm fases próprias e quatro velocidades. O pulso amplia o intervalo aceso. Não alteramos o alfa das peças.
- Gravamos 240 quadros a 30 fps. Ao amostrar a cada três quadros nos períodos com câmera fixa, todos os 4.369 pixels de frente que ultrapassaram 50 níveis de brilho voltaram a até dois níveis da base. Nas costas foram 5.326 de 5.327. O vídeo usa um recorte central e dois pulsos simulados.
- [Teste do Player](Player/checks.txt) e [medições](QA/resultados.txt). O script medir.py usa todos os quadros da pasta Detail gerada pelo coletor isolado. Nesta pasta de revisão ficaram os PNGs selecionados e o MP4. O [teste do Editor](../20261219-002004/verificacao.txt) registrou 105 execuções individuais e nove controles sem o passe.

Não medimos novamente o custo de GPU. A validação cobre a pose do estúdio, a câmera em giro e a habilidade simulada. A borda em poses de combate e a estabilidade no mapa ainda exigem avaliação.
