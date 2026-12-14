# Reflexos das fachadas de Solana

14 de dezembro de 2026 · `CenaMapaNOVO` · [Guia de manutenção](../../../VidrosSolana.md) · [131 construções](edificios.csv) · [659 planos e câmeras](planos.csv)

![A janela da casa 719 e os quatro vãos centrais do Swim Club, antes à esquerda e depois à direita](fachadas.png)

O arco da Casa Mariposa já refletia a rua. A parte de baixo ficava 30 mm à frente do arco e aparecia na própria captura. O mesmo acontecia nos quatro vãos acima do letreiro do Sunset Swim Club. As capturas abaixo reproduzem os enquadramentos no Player a 3440 × 1440 com o relógio da simulação parado.

| Fachada | Duas capturas disponíveis | Apenas atlas |
| --- | --- | --- |
| Casa 719 | [Comparar](casa-719.png) | [Comparar](casa-719-atlas.png) |
| Swim Club | [Comparar](swim-club.png) | [Comparar](swim-club-atlas.png) |

## Correções

- A película aceitava superfícies até 60 mm do plano compartilhado. A câmera descartava só os primeiros 26 mm e o atlas, 20 mm. Havia 38 planos com geometria além desses cortes em Villa Alameda, Casa Mariposa, Pacific Villas, Sunset Swim e oito escritórios. Parte do risco envolvia apenas faixas de brilho. O novo corte de arquitetura fica a 62 mm. A projeção, os materiais originais, a intensidade, as resoluções, o alcance e a transição continuam iguais.
- O importador agora encontra oito faixas na Prefeitura e quatro na Aqua 06 que arredondavam para a coluna vizinha. A seleção confere dimensões, alinhamento e distância ao painel.
- Nas 41 torres do centro, 240 faces externas de salas iluminadas cobriam a película com a cor original. Elas agora também recebem reflexo com a mesma preservação de cor usada nas salas dos escritórios. As laterais internas dessas caixas ficam fora da máscara.

## Como foi conferido

1. O inventário da cena listou 4.197 componentes com malha. A verificação de arquitetura considerou as 131 construções ativas com vidro. A matriz inativa da Octane ficou fora dessa contagem. O catálogo conservou todos os triângulos anteriores e ganhou 504. São 13.224 triângulos de vidro e 10.630 de brilho em 659 planos. O maior avanço medido foi de 39 mm. Nenhum triângulo identificado ficou fora da tolerância de associação.
2. Em uma cópia de teste, o Player para Windows com DirectX 12 registrou os 131 vínculos de arquitetura em cinco execuções. A varredura usou um ponto por plano a 448 × 252, com 45° de campo vertical. Em 35 posições a câmera encontrou uma obstrução ou precisou sair de uma construção vizinha. O CSV contém as posições finais em coordenadas mundiais. Nas 659 vistas finais houve indicação de captura ou atlas na amostra central de 6 × 6 pixels e nenhum pixel de diagnóstico magenta. Um plano pode atender muitas janelas. O teste mede disponibilidade de fonte e precisa ser complementado pela inspeção da imagem refletida.
3. A conferência visual incluiu as duas fachadas em ângulos frontal e lateral, as portas do clube ao nível da rua, um escritório, uma torre, a Prefeitura e a Aqua 06. As vistas laterais foram feitas a 1920 × 1080. Após desligar e reativar o efeito e alternar a quantidade de capturas entre duas, zero e duas, as imagens com duas capturas coincidiram pixel a pixel em quatro enquadramentos com o tempo parado.
4. A reimportação forçada do catálogo no laboratório produziu dados idênticos para as 213 malhas de película e seus planos, incluindo os veículos. O inventário textual conservou todas as linhas, com variação de ordem. O editor do projeto principal recompilou e reimportou o catálogo. A validação da cena indicou zero problemas de vínculo de prefabs ou scripts ausentes. O arquivo da cena manteve o mesmo hash.

Os testes foram locais, sem uma partida entre clientes. O ambiente de teste registrou um conflito já existente na fonte Fraunces e uma exceção de lobby ao iniciar diretamente pelo mapa. A compilação do Player e as capturas foram concluídas. Nenhum arquivo de UI ou de multiplayer foi modificado.
