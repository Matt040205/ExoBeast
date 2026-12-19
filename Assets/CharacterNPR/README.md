# Character NPR · Estúdio da Ayame 06p

## Comparar em menos de um minuto

1. Abra `Assets/Personagens/Ayame/Estudio06p/NPR/Cenas/Ayame_06p_NPR.unity`. Escolha **Tools → Character NPR → Selecionar estúdio** e veja a aba **Game**. O Inspector de **Estúdio NPR** funciona em modo de edição.
2. Alterne **Referência Lit** e **Anime**. O modelo e a câmera são os mesmos. Em **Corpo**, gire e varie o zoom. Com **Contorno** ligado, alterne **Traço inicial** e **Traço refinado** na mesma câmera. O refinado é o padrão. O modo inicial recupera a linha anterior e mantém a purpurina nova. **Jogo** posiciona a câmera atrás da personagem a 4,60 m com inclinação de 12° e FOV vertical de 60° no zoom 1. A câmera ortográfica de corpo usa tamanho 0,98.
3. Em **Rosto**, selecione **Lateral** e mova **Direção**. Alterne **Mapa facial**. O diagnóstico **Face** exibe o fator de iluminação do rosto e o lado usado. Na aba **Scene**, os eixos da cabeça aparecem em ciano e vermelho.
4. Em **Traje**, ajuste o giro para 180° e escolha **Fundo escuro**. Mantenha **Habilidade** em 0 e clique em **Simular pulso**. O brilho das três áreas sobe por 0,18 s, fica no pico até 0,70 s e retorna até 1,35 s. O slider fixa a intensidade mínima. Use **Estrelas** para comparar com a pintura sem emissão.
5. Experimente **Oclusão**, **Sombra**, **Azul local**, **Contraluz** e **Quente**. Pause o giro antes de usar **Tools → Character NPR → Verificar**. Os PNGs e os contadores de execução vão para uma pasta por ensaio em `Captures/Ayame/NPR-20261219`. A opção **Restaurar vista de frente** recompõe o enquadramento inicial. As opções de material permanecem editáveis.

## Onde editar

O perfil da 06p é o conjunto dos oito arquivos em `Assets/Personagens/Ayame/Estudio06p/NPR/Materiais`. Edite o arquivo .mat, selecione o estúdio e use **Recarregar materiais editados**. Os materiais marcados “(NPR)” são cópias temporárias por slot. A cena guarda os materiais Lit e as referências a ambos os conjuntos. Os seis mapas de cor e o FBX são os da referência original. Não aplique overrides ao FBX.

| Renderizador | Slots, na ordem | Filas |
| --- | --- | --- |
| corpo.001 | Saia | 3001 |
| corpo.002 | Boca | 3002 |
| corpo.005 | Traje, Fitas, Cabelo, Rosto, Nuca, Boca, Iris | 2000, 3000, 2000, 2000, 2000, 3002, 2000 |

Boca compartilha o arquivo de material entre duas malhas. Cada uma recebe a sua cópia local. Traje, saia e fitas usam a mesma pintura. O campo **Superfície** seleciona a interpretação dos dados em cada material. Para ajustar o traço, comece em **Espessura a 1080p**, **Tinta** e **Presença à distância**. O tamanho depende da altura projetada, da resolução e da configuração da peça. Na curva refinada, em 1080p, o cabelo vai de aproximadamente 1,33 px no close para 1,71 px à distância. O maxilar recebe uma curva própria. A íris tem largura zero. A saia e as fitas recebem um escurecimento fino na superfície. O alfa vem da cor original.

## Como os mapas são lidos

Os dados em `NPR/Mascaras` são PNGs independentes, editáveis no Krita. Preserve o tamanho, o alfa e os valores numéricos dos canais. Importe em modo linear, sem compressão e com Clamp. Mantenha uma cópia de qualquer retoque antes de regenerar.

| Arquivo | Conteúdo |
| --- | --- |
| Regioes.png · 2048² | R identifica tecido, pele, bota ou metal em 0, 85, 170 ou 255. G pondera a sombra. B controla o reflexo. A modula a tinta. A amostragem trilinear suaviza os limites. |
| RostoLR.png · 512² | R e G guardam os limiares de luz para direita e esquerda da cabeça. B define o contato da franja e A indica cobertura. Gerado sobre as UVs reais, com dilatação de borda e sem mipmaps. É um campo de limiares direcionais aproximado. |
| Estrelas.png · 2048² | R define a energia do ponto. G e A codificam fase e velocidade, multiplicadas por R para a filtragem. B identifica a peça. A região 09 é recortada pelo alfa original da barra. A região 10, avesso, fica sem emissão. O laço 14 tem menos pontos por área que as fitas 15, que brilham por toda a extensão. A habilidade aumenta brilho e duração sem reiniciar as fases. |

**Tools → Character NPR → Regenerar apenas estrelas** regenera exclusivamente Estrelas.png a partir do KRA e do alfa de Ayame_06p_Corpo.png. Não requer salvar a cena. A prévia em modo de edição é animada ao selecionar o estúdio. Mantenha o mapa e o shader da mesma revisão juntos.

**Tools → Character NPR → Atualizar piloto** só deve ser usado para reconstruir os mapas e restaurar os parâmetros de fábrica dos materiais. O comando substitui os dados derivados e salva a cena do piloto. Requer a cena salva e a fonte local `docs/personagens/ayame-06p/Fontes/Krita/Ayame_06p_Acessorios.kra` com as camadas numeradas 01–23. A geração está em `Editor/AyameMaps.cs`, com semente 1606. A fonte original permanece somente para leitura.

## Adaptar a outra personagem

1. Use Unity 6 com URP 17.3 e Render Graph. Adicione **OutlineCamera** uma vez à câmera base. Mantenha as malhas em camadas visíveis tanto para opacos quanto para transparentes. No projeto atual, a camada OutlineChar exclui os transparentes. O passe local CharacterNPROutline ocorre antes dos transparentes e testa a profundidade existente. A vista de cena usa a câmera principal da cena ativa se **Include Scene View** estiver ligado.
2. Crie materiais com **CharacterNPR/Surface** para opacos e **CharacterNPR/Transparent** para transparências. Configure a superfície, a pintura sRGB no UV0, descarte de faces, fila e largura. Preserve UV1. Ajuste o limiar, a transição, a sombra, a influência do ambiente e os reflexos por peça. Revise o sentido das tangentes antes de ligar o reflexo do cabelo.
3. Adicione **CharacterLook** e preencha **Surfaces** com um registro por SkinnedMeshRenderer. Informe as listas Lit e Anime com comprimentos iguais, uma entrada por submalha na ordem do renderizador. Configure a altura em metros. Atribua o osso da cabeça com +Z para frente e +X para a direita ou um transform auxiliar alinhado. O código de execução independe dos nomes de ossos e peças.
4. Crie mapas próprios para o UV0 da personagem. Sem campo facial, desmarque **Usar dados por região**. Sem estrelas, deixe o mapa vazio e zere Repouso e Habilidade. A distribuição vertical da emissão pressupõe a origem junto aos pés e Y para cima. Ajuste a função Celestial para outras proporções.
5. Acione `look.Pulse()` para a curva curta e `look.StopPulse()` para interromper. Para uma curva própria, escreva em `look.skill` de 0 a 1 e retorne a zero no fim. Os valores mudam nas instâncias locais. Use `look.ReloadMaterials()` após editar as referências originais. Desative o componente antes de trocar a lista de renderizadores.
6. Para reutilizar apenas o núcleo, copie Runtime e Shaders com os respectivos .meta. O LookStudio é opcional. Os utilitários AyamePilot e AyameMaps em Editor dependem especificamente da 06p. Confirme os custos e o enquadramento na nova malha antes da integração.

A cena isolada não registra eventos de jogo, rede ou animação da comandante. A câmera, o giro, a luz e o sinal de habilidade são locais. Veja [a comparação do primeiro refinamento](../../Captures/Ayame/NPR-20261219/Refino-01/Comparar.html) e [o relatório original do piloto](../../Captures/Ayame/NPR-20261219/Relatorio.md).
