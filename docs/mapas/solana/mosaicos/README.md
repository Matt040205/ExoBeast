# Mosaicos de Solana

**CenaMapaNOVO · 14 de dezembro de 2026**

O alinhamento do Swim Club foi corrigido em 1,23 m. A imagem compara o primeiro mosaico à esquerda com a revisão à direita, diante da mesma porta.

![Concha alinhada à porta do Sunset Swim Club](eixo.jpg)

A estrela ficou exclusiva do Star Arcade. As demais peças compartilham o aro de pedra, os filetes dourados e os tons de terracota, marfim e azul-petróleo.

![Soda 99, Tapes 99, Cinema Aurora, Solana Park, reservatórios e jardins da Prefeitura](simbolos.jpg)

## Conferência dos 13 pontos

A primeira comparação mostra o percurso antigo em cima e o atual embaixo. Nas outras, a pintura original da calçada aparece à esquerda e o mosaico à direita. As coordenadas são medidas em metros no plano XZ da cidade. Os nomes e a numeração seguem a ordem do levantamento.

### 01 · Soda 99 · passagem da foto

Com as mesas e os canteiros reposicionados, a faixa segue em linha reta até o centro da porta dupla. O [copo com canudo](soda-reto.jpg), os losangos e os filetes compartilham o eixo Z = −4,31 no trecho do Soda 99 em `MosaicoSolana`, no arquivo [Mosaicos.hlsl](../../../../Assets/Mapas/Solana/Mosaicos.hlsl). A faixa conserva os 2,04 m de largura. Após o novo cálculo do NavMesh, as 387 amostras no eixo e nas duas laterais tiveram piso navegável.

![Soda 99 com os móveis atuais e os dois traçados, curvo acima e reto abaixo](soda-eixo.jpg)

Histórico da primeira versão com desvio entre os canteiros · [Pintura e mosaico](01.jpg) · [Detalhe](sodaz.jpg) · [Vista da rua](rua.jpg) · [Vista ultrawide](foto.jpg)

### 02 · Tapes 99 · jardins

A [fita cassete](vistaTapes.jpg) acompanha o centro longitudinal dos dois jardins em X 100,76. A faixa passa livre do banco e chega à porta em Z −4,41.

![Antes e depois em Tapes 99 · jardins](02.jpg)

### 03 · Video 99 · fachada

O [sinal de reprodução](vhs.jpg) coincide com o centro da porta em Z 12,24. Os losangos terminam antes das extremidades do painel, fora dos batentes.

![Antes e depois em Video 99 · fachada](03.jpg)

### 04 · Video 99 · esquina

O avanço duplo fica no meio das duas colunas em X 99,14. Os módulos seguem de 1,11 em 1,11 m. A moldura termina a 12 cm da face dos pilares.

![Antes e depois em Video 99 · esquina](04.jpg)

### 05 · Star Arcade · entrada

A [estrela de oito pontas](arcade.jpg) foi reservada ao Arcade. Seu eixo em X 93,00 coincide com o meio da soleira. Os recortes deixam as duas floreiras à frente livres.

![Antes e depois em Star Arcade · entrada](05.jpg)

### 06 · Sunset Swim Club · entrada

A [concha em leque](vistaClube.jpg) e os dois recortes centrais da moldura compartilham o eixo da porta em X 54,92. A ponta mais próxima do degrau termina em Z 22,635 e deixa 13 cm de respiro. [Vista oblíqua](frente.jpg)

![Antes e depois em Sunset Swim Club · entrada](06.jpg)

### 07 · Swim Club · junto ao tablado

O tablado cobre quase toda a área original. Mantivemos a área junto à laje sem ornamento para evitar a sobra que aparecia na pintura inicial.

![Antes e depois em Swim Club · junto ao tablado](07.jpg)

### 08 · Orla · fonte

O [aro de arcos](vista8.jpg) acompanha a bacia de raio 2,06 m, centrada em X 54,00 e Z 70,91. O acesso da Blue Bay fica no mesmo eixo. A moldura acomoda bancos e luminárias.

![Antes e depois em Orla · fonte](08.jpg)

### 09 · Orla · banco do cais

O painel estreito segue o centro dos pés do banco em X 46,33 e Z 72,36. A moldura fica dentro do recuo entre os dois jardins.

![Antes e depois em Orla · banco do cais](09.jpg)

### 10 · Reservatórios · passagem

A [gota sobre a água](gota.jpg) fica em X 74,48 e Z −63,85. Os dois nichos laterais têm centros distintos para acomodar os bancos.

![Antes e depois em Reservatórios · passagem](10.jpg)

### 11 · Solana Park · quadra

A [bola de basquete](vista11.jpg) coincide com a [linha de meio de quadra](sport.jpg) em X 62,15. O vão dos canteiros está 1,11 m a oeste. Os retornos acompanham esse vão e recuam junto às bases dos refletores e ao poste.

![Antes e depois em Solana Park · quadra](11.jpg)

### 12 · Praça cívica e Aurora

Os ladrilhos radiais da [fonte da linha 06](vista14.jpg) seguem a bacia em X 99,53 e Z −63,72. A [moldura do pórtico](sol.jpg) contorna os vasos, a floreira e o estacionamento. O [sol da Prefeitura](vista15.jpg) permanece em X 113,43. A [bobina do Aurora](cine.jpg) fica no eixo da bilheteria em Z −61,849, com o friso entre as placas e o cavalete.

![Antes e depois em Praça cívica e Aurora](12.jpg)

### 13 · Prefeitura · jardins dos fundos

[Quatro folhas](jardins.jpg) apontam para os quatro jardins. O centro da cruz fica em X 139,55 e Z −87,50. A passagem termina antes do poste e da marcação transversal do passeio.

![Antes e depois em Prefeitura · jardins dos fundos](13.jpg)

## Manutenção

[Voltar ao mapa](../../Ponte.md) · [Mosaicos.hlsl](../../../../Assets/Mapas/Solana/Mosaicos.hlsl) · [Pisos.hlsl](../../../../Assets/Mapas/Solana/Pisos.hlsl)

- `PasseioBase` aplica os mosaicos antes do grão e do desgaste. As juntas das placas de concreto desaparecem dentro das peças. A iluminação e as sombras continuam a cargo do shader do bairro.
- `MosaicoSolana` define cada contorno em metros no plano XZ de Solana. Ao mover uma entrada ou um canteiro, ajuste o centro, o tamanho e o limite de descarte correspondentes. Para as praças, veja também `MzOrla` e `MzCivica`. Não é preciso refazer o bake para alterar o desenho.
- A primeira versão com estrelas repetidas foi substituída. A antiga pintura no canal verde de `Quadras.png` fica como registro histórico. O shader deixou de usá-la para delimitar os ornamentos. As máscaras de grama e desgaste continuam nos canais vermelho e azul.
- A largura de um pixel no chão controla a suavização. Entre 7,2 e 29 cm por pixel, a cor média substitui progressivamente os detalhes finos e preserva o contorno do piso. Não foram adicionadas malhas, materiais, texturas de jogo ou passes de desenho.

## Verificação da primeira revisão dos 13 pontos

A cópia isolada da cena gravada foi executada em Unity 6000.3.10f1, Windows e DX12, com capturas em Full HD e ultrawide. Foram geradas 67 capturas da revisão. A verificação incluiu a vista de rua e câmeras a 126 e 165 m de altura em coordenadas de mundo. As alterações pendentes no editor principal ficaram fora da cópia de teste.

Em 80 quadros por enquadramento a 3440 × 1440, a mediana de tempo de quadro variou de 3,43 a 8,84 ms na revisão e de 3,39 a 9,08 ms na versão anterior com estrelas. O contador de GPU retornou zero. Esses valores incluem a carga do sistema e não isolam o custo do shader.

O build concluiu sem erros de shader. O log também registrou avisos de compilação em funções existentes, um conflito no arquivo da fonte Fraunces e uma exceção em `LobbyManager.GetOrderedMembers` na abertura direta do mapa. A revisão abrangeu os pisos. O fluxo multiplayer ficou fora do teste.
