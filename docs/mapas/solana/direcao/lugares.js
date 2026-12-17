// X e Z são centros de referência no inventário de 16/12, nunca posições de spawn de objetos.
// p é só a posição do número na prancha. A linha termina na projeção do centro em Y = 20,1.
const lugares = [
  {
    nome:"Água Azul", grupo:"Pacific · balcão oeste", ref:"M1094", x:68.03,z:-1.39,p:[920,316],
    foto:"pacific-rev01.png", recorte:"agua", alt:"Estudo B da Água Azul com o copo inclinado e três guarda-sóis em fila.",
    visto:"A fachada B já chama de longe. De perto, as duas vitrines ainda lembram as estantes da locadora. As três mesas da frente seguem Z −1,39.",
    gesto:"Na janela dos sucos, caixa de laranjas, liquidificador e pedido 47 para dois, esquecido na bandeja. Na outra, um vidro quase livre. Trocar o desenho de hambúrguer no cavalete pelo sabor do dia.",
    vida:"O recibo preso sob a bandeja levanta só na ponta. Nas mesas, retirar um copo duplicado e deixar uma marca de condensação.",
    livre:"Manter o eixo do mosaico até a porta. Recolher uma cobertura exigiria rever também o volume de salto V0449."
  },{
    nome:"Side B Tapes", grupo:"Pacific · vitrine leste", ref:"M1131", x:101.44,z:-5.066,p:[1244,357],
    foto:"pacific-rev01.png",recorte:"fita",alt:"Versão B da loja de fitas com o banco à esquerda e duas vitrines cheias.",
    visto:"A pintura desce pelo vão da porta. Dois mostruários simétricos repetem a mesma disposição. O banco encosta na aproximação reta do estudo.",
    gesto:"Conservar o cassete pintado. Tirar uma fileira para montar um ponto de escuta com o fone largado no balcão, um vão onde estava a fita e um ingresso para a sessão das sete.",
    vida:"Um medidor analógico se mexe atrás do vidro até o fim da fita. O clique de parada é ouvido só ali, sem reiniciar a cada aproximação.",
    livre:"Manter a entrada e a passagem pelo lado +Z do banco. O desvio de 80 cm foi ensaiado em laboratório e precisa de conferência na cena completa."
  },{
    nome:"Riviera Video", grupo:"Pacific · curva da locadora", ref:"M0018", x:85.47,z:12.24,p:[972,200],
    foto:"../video99.jpg",alt:"Loja na curva, toldos listrados, estantes coloridas e porta central.",
    visto:"O prédio alto orienta a curva. No térreo, as lombadas em grade repetem as da Side B. A marquise VIDEO 99 já identifica o uso.",
    gesto:"Concentrar fitas e DVDs numa janela. Na outra, dois cartazes do programa do Aurora, uma moldura vazia com fita adesiva e devolução noturna embutida. Um VHS ficou preso pela metade.",
    vida:"Um monitor de tubo atrás do vidro mostra o fim de uma prévia e volta ao fundo azul. Usar uma troca discreta de imagem, sem estrobo.",
    livre:"Sem caixa avançando no passeio. Preservar esquina, acesso às vagas e curva da Ponte. Conferir a folga dos apoios V0085–V0094."
  },{
    nome:"Star Arcade", grupo:"Salão aberto · parada 06", ref:"M1108",x:99.16,z:32.33,p:[1097,69],
    foto:"../fliperama.jpg",alt:"Esquina do salão aberto do Arcade diante de uma plataforma de construção.",
    visto:"Há duas fileiras de cinco gabinetes da mesma malha e duas mesas de air hockey. O salão permite ver os aparelhos de perto.",
    gesto:"Manter a ordem das máquinas. Uma faixa pintada em degraus leva ao placar que espera a última inicial do recorde. No outro lado, dois gabinetes apagados e um aviso de manutenção dobrado. Manter a bicicleta no lugar.",
    vida:"Só uma máquina entra em demonstração entre partidas. Na parada, uma cópia desbotada do panfleto da Side B.",
    livre:"Manter o vão do abrigo, placa 06, telhado, os dois acessos do salão e as plataformas de X 77,80 e 106,74."
  },{
    nome:"Mirage Motel", grupo:"Estacionamento · recepção",ref:"M1025",x:62.66,z:-17.98,p:[981,459],
    foto:"../polimento/depois-mirage.jpg",alt:"Estacionamento ao lado do Mirage com carros angulares e marquise da recepção.",
    visto:"Os carros se alinham aos batentes. A picape, os três esportivos e o sedã permitem contar uma partida apressada com os veículos já posicionados.",
    gesto:"Dar à placa MOTEL o contorno de um chaveiro de quarto. Na picape, mala amarrada e uma cinta sobrando na caçamba. Uma persiana levantada pela metade sugere o último quarto ocupado. Deixar as outras janelas quietas.",
    vida:"Uma cortina por trás do vidro volta devagar à posição. Nos demais quartos, alternar apenas abertura e temperatura da luz interna.",
    livre:"Manter as vagas, batentes, cavaletes da lateral e silhueta dos carros. Nada saliente na altura de passagem ou do salto."
  },{
    nome:"Octane", grupo:"Posto · Civic Dr",ref:"M1029",x:103.423,z:-34.42,p:[1088,407],
    foto:"../polimento/depois-civic.jpg",alt:"Cobertura do posto, bombas, cruzamento e o carro azul estacionado ao lado.",
    visto:"Três bombas dividem a cobertura. Um carro já parou perto da terceira. A faixa iluminada orienta o cruzamento.",
    gesto:"Na faixa repintada, deixar o contorno antigo sob o novo visor. Na terceira bomba, recibo pela metade e o último valor no mostrador. No minimercado, um mapa rodoviário de papel e uma prateleira esvaziada.",
    vida:"Só a extremidade do papel reage à rajada. Se o som do compressor competir com o combate, manter apenas o movimento.",
    livre:"Manter mangueiras dentro do suporte, passagens entre as bombas e o carro e toda a aproximação ao cruzamento das duas rotas."
  },{
    nome:"Vista Palms", grupo:"Palms Records · Pizza Club",ref:"M1193",x:124.09,z:14.31,p:[1326,233],
    foto:"../polimento/depois-norte.jpg",alt:"Fachada de Palms Records e Pizza Club do outro lado da Sunset, com bloqueio ao fundo.",
    visto:"Palms Records divide a frente com a pizzaria. A mesa com pizza já existe. Nesse trecho, parte das lojas ultrapassa a barreira leste.",
    gesto:"Diferenciar os discos usados das fitas da Side B com capas grandes de frente e divisórias escritas à mão. Na pizzaria, uma só caixa com a tampa apoiada e o contorno de uma fatia ausente.",
    vida:"Na mesa vazia, sobra a sombra do toldo. Um canto do papel da caixa reage ao vento apenas quando a tampa o permite.",
    livre:"Trabalhar nas superfícies voltadas para X menor que 128,31. Preservar os cones, o hidrante, o bloqueio norte e a leitura do ônibus ao fundo."
  },{
    nome:"Aurora e Stardust",grupo:"Civic Dr · bloqueio sul",ref:"M1246",x:121.5501,z:-53.486,p:[1326,531],
    foto:"../polimento/depois-avenida.jpg",alt:"Cruzamento do cinema Aurora e Stardust com a programação da sexta-feira na marquise.",
    visto:"O anúncio de sexta-feira já traz TIDES AT 7. Cinema e lanchonete têm silhuetas fortes. O banco do cinema e as mesas da lanchonete ficam no lado acessível.",
    gesto:"Retomar a sessão das sete com uma conta presa sob os condimentos do Stardust e um copo de pipoca no extremo do banco. Na bilheteria, deixar a persiana pela metade.",
    vida:"Na marquise, uma fileira de lâmpadas demora um instante para acender. Preservar a leitura contínua do nome e dos horários.",
    livre:"A bilheteria é cenário. Não sugerir fila atravessável ou ultrapassar o bloqueio. Conferir o cruzamento, a plataforma de X 105,84 e o retorno à base."
  },{
    nome:"Terminal e Prefeitura",grupo:"City Hall · linha 06",ref:"M1345",x:92.931,z:-56.963,p:[1107,578],
    foto:"../polimento/depois-jogo.jpg",alt:"Câmera de jogo próxima ao Terminal 06, com a fonte em funcionamento e o banco da praça.",
    visto:"O terminal já conecta City Hall, Arcade, River Dr e Sunset Ct no itinerário. Fonte, letreiro e cristal ajudam a orientar a chegada.",
    gesto:"Deixar o adro limpo. No verso do quadro de horários, um aviso municipal datilografado cobre só parte de um anúncio antigo. No bicicletário, um cadeado fechado sem a bicicleta.",
    vida:"A fonte continua sozinha. Um único trecho de anúncio no alto-falante se interrompe antes do destino, somente numa pausa segura da partida.",
    livre:"Não cobrir o itinerário, piso tátil, assentos, totem ou cristal. Preservar a chegada do jogador e a convergência das duas rotas na Prefeitura."
  },{
    nome:"Alameda e Mariposa",grupo:"Casas · Sunset Court",ref:"M1415",x:103.38,z:53.74,p:[1190,61],
    foto:"../moradias.jpg",alt:"Garagem, caixa de correio e varandas das residências perto da Sunset.",
    visto:"Portões, caixa de correio e varandas dão escala à calçada. A rua enquadra o ônibus para além das barreiras.",
    gesto:"Uma garagem continua fechada, com uma fresta de luz. Na casa ao lado um jornal dobrado emperra a caixa de correio. Deixar a terceira casa impecável, até a mangueira enrolada.",
    vida:"Em um único lote, um aspersor dá dois pulsos e para. A umidade termina dentro do canteiro, com marca curta na base do muro.",
    livre:"Não abrir entradas falsas na borda norte. Manter o passeio da rota amarela, as varandas e o acesso aos fundos que já existe."
  },{
    nome:"Sunset Swim e Blue Bay",grupo:"Orla · praça da fonte",ref:"M1365",x:57.41,z:67.404,p:[896,75],
    foto:"../fonte/praca.jpg",alt:"Fonte da Blue Bay entre canteiros e bancos na praça do clube.",
    visto:"O clube se reconhece pelos óculos e pela cobertura curva. A praça tem três bancos e uma fonte. A bicicleta do clube já está perto da entrada.",
    gesto:"Amarrar uma toalha desbotada ao guidão da bicicleta. No banco junto à praça, óculos de natação e uma marca úmida. Repetir a listra da equipe na toalha e no mural de horários.",
    vida:"Só a barra inferior da toalha mexe. Perto da fonte, o movimento existente da água basta.",
    livre:"Proteger o passeio do clube, a passagem atrás dos bancos, as bordas da fonte e o acesso à água. A loja ao norte permanece fundo."
  },{
    nome:"Viaduto do Sol",grupo:"Travessia · dois níveis",ref:"M0004",x:19.8562,z:9.21,p:[820,222],
    foto:"../polimento/depois-ceu.jpg",alt:"Tabuleiro do viaduto, mosaicos laterais, plataformas e pórtico Solana ao poente.",
    visto:"O eixo para o pórtico está livre. O tabuleiro e o canal cruzam em alturas diferentes. A repetição da luminária cria o ritmo da obra pública.",
    gesto:"Manter a simetria no alto. No lado interno de um pilar, só um retângulo mais claro onde retiraram uma faixa e duas abraçadeiras. Embaixo, identificar o mesmo vão pelo número de inspeção.",
    vida:"Deixar sombras das copas e nuvens percorrerem o piso. Um retalho curto preso à abraçadeira responde só à rajada forte.",
    livre:"Não pendurar nada no vão ou sobre as guias. Proteger as duas plataformas do tabuleiro, os guarda-corpos e a vista de baixo."
  },{
    nome:"River Drive",grupo:"Parada oeste · bosque",ref:"M1494",x:-31.32,z:4.135,p:[522,363],
    foto:"../vale-trilha.jpg",alt:"Trilha de terra que encontra o passeio junto à margem arborizada.",
    visto:"O abrigo oeste repete o módulo do Arcade. A trilha já conduz do asfalto à vegetação. Os pontos de uso são bem diferentes.",
    gesto:"No abrigo, manter o horário atual sobre uma cópia antiga com fita de reparo no canto. No começo da trilha, um mapa de caminhada gasto só na dobra, preso ao suporte do lado do bosque.",
    vida:"Folhas acumulam junto ao pé fechado do painel. Afastando-se do abrigo, só o vento existente nas árvores.",
    livre:"Manter entrada e verso da placa, banco e acesso ao gramado. Nada de peças sobre o piso tátil ou ao lado das plataformas do parque."
  },{
    nome:"West Tunnel",grupo:"Oeste · Spawn 1",ref:"M1492",x:-82,z:39,p:[353,102],
    foto:"../polimento/depois-parque.jpg",alt:"Perspectiva para West Tunnel no meio das árvores com a faixa de rodagem livre.",
    visto:"O túnel é uma pausa longa antes da rua comercial. A flâmula da estrada já oferece um ponto de interesse na lateral.",
    gesto:"Preservar a vista comprida. Mostrar a interrupção do trabalho do parque por uma faixa estreita de grama recém-aparada que termina de repente. Nada largado no asfalto.",
    vida:"A copa projeta movimento lento sobre a guia. Manter o trecho junto ao portal sem estímulo extra na chegada da onda.",
    livre:"Não alterar portal, árvores de borda, anel, aviso ou corredor do Spawn 1. Não simular uma trilha que ultrapasse o limite oeste."
  },{
    nome:"Acesso sul",grupo:"Estrada · Spawn 2",ref:"M1486",x:-53,z:-79,p:[442,647],
    foto:"../rotas-spawn-sul.jpg",alt:"Sinal turquesa e ponto de saída do Spawn 2 visto de cima.",
    visto:"A via entra pelo sul e acompanha a curva até o vale. Por trás da saída, o asfalto se prolonga além da zona de circulação.",
    gesto:"Sugerir manutenção interrompida com uma faixa de reparo já seca junto à sarjeta e um resto de fita no poste lateral. Diminuir os sinais humanos antes da descida de terra.",
    vida:"Deixar uma janela de silêncio até a curva. Evitar papéis em movimento na guia turquesa e perto do anúncio da onda.",
    livre:"Preservar o acesso sul, a travessia de River Drive e a descida. Não transformar o prolongamento cenográfico da rua em saída aparente."
  },{
    nome:"Canal e rampa Aqua",grupo:"Leito · sob o viaduto",ref:"M0029",x:34.75,z:-9.725,p:[808,420],
    foto:"../polimento/depois-rio.jpg",alt:"Viaduto visto do canal, com a água caminhável e a rampa à direita.",
    visto:"Já há vários sacos nas duas bordas da rampa e no pé do talude. A água, as pedras e o arco têm presença suficiente para situar o jogador.",
    gesto:"Concentrar os resíduos em um ponto de retenção e abrir trechos limpos. Usar marca de cheia, reparo de concreto e a linha de sujeira atrás de um apoio para explicar o percurso da água.",
    vida:"A água e o rastro do jogador dão a velocidade. Testar um papel encharcado preso à margem, sem emissor de detritos soltos.",
    livre:"Não mexer no apoio submerso nem nas margens atravessáveis. Revisar qualquer retirada de volume. Preservar a silhueta da subida em ambas as direções."
  },{
    nome:"Aqua 06 e Pacific Park",grupo:"Reservatórios · borda da quadra",ref:"M1293",x:69.75,z:-85.2682,p:[946,728],
    foto:"../quadra.jpg",alt:"Arquibancada e quadra esportiva junto aos reservatórios, em vista aérea de arquivo.",
    visto:"O piso está centrado em Z −95,50. A barreira passa em −88,24. Os dois bancos em −85,27 e a bicicleta em −82,71 estão do lado de dentro.",
    gesto:"Uma camisa do time virada do avesso sobre a bicicleta e uma garrafa pela metade no canto do banco. Nos tanques, números de manutenção de idades diferentes, sem novos letreiros.",
    vida:"Uma ponta de tecido solta. A rede e o campo ficam quietos. Perto da captação, o motor residual é a única presença sonora proposta.",
    livre:"Nada que convide a buscar uma bola no centro da quadra. Manter banco, bicicleta, gradil, percurso entre tanques e chegada sul da Prefeitura."
  }
];
