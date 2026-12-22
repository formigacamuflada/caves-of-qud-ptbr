/**
 * Script do Google Apps Script para criar automaticamente o Google Forms ILUSTRADO
 * (com 2 imagens oficiais de apresentação + os 9 prints do jogo embutidos nas seções certas!)
 * sobre Pronomes e Linguagem Neutra na Tradução PT-BR de Caves of Qud.
 *
 * COMO USAR (leva ~2 minutos):
 * 1. Suba a pasta "docs/prints_parecer" (com todas as 11 imagens 00_... até 09_...) para o seu Google Drive.
 * 2. Abra essa pasta no Google Drive e copie a URL da barra de endereço
 *    (ex.: https://drive.google.com/drive/folders/1AbCdEfGhIjKlMnOpQrStUvWxYz)
 *    OU apenas o ID final dela.
 * 3. Cole essa URL ou ID na variável PASTA_DRIVE abaixo.
 * 4. Acesse https://script.google.com -> "Novo projeto" -> apague o código padrão e cole este arquivo.
 * 5. Salve (Ctrl+S) e clique em "Executar" (função criarFormularioParecerQud).
 *    Na primeira vez, autorize o acesso ao Google Forms e ao Google Drive.
 * 6. No "Registro de execução" embaixo vão aparecer o link de EDIÇÃO e o link para COMPARTILHAR!
 */

// Cole aqui a URL inteira da pasta no Google Drive (ou só o ID dela):
var PASTA_DRIVE = 'COLE_AQUI_A_URL_OU_ID_DA_PASTA_NO_DRIVE';

function extrairIdPasta_(entrada) {
  if (!entrada || entrada.indexOf('COLE_AQUI') >= 0) return '';
  var m = entrada.match(/\/folders\/([a-zA-Z0-9_-]+)/);
  if (m && m[1]) return m[1];
  var m2 = entrada.match(/[?&]id=([a-zA-Z0-9_-]+)/);
  if (m2 && m2[1]) return m2[1];
  return entrada.trim();
}

function carregarPrints_(folderId) {
  var mapa = {};
  if (!folderId) return mapa;
  var pasta = DriveApp.getFolderById(folderId);
  var arquivos = pasta.getFiles();
  while (arquivos.hasNext()) {
    var arq = arquivos.next();
    var nome = arq.getName();
    var m = nome.match(/^(\d{2}[a-z]?)_/i);
    if (m) {
      mapa[m[1].toLowerCase()] = arq;
    }
  }
  return mapa;
}

function adicionarPrint_(form, mapaPrints, num, titulo, legenda, stats) {
  var arq = mapaPrints[num];
  if (!arq) {
    Logger.log('[AVISO] Print ' + num + ' não encontrado na pasta do Drive.');
    return;
  }
  form.addImageItem()
    .setTitle(titulo)
    .setHelpText(legenda)
    .setImage(arq.getBlob())
    .setAlignment(FormApp.Alignment.CENTER);
  stats.anexados++;
}

function criarFormularioParecerQud() {
  var folderId = extrairIdPasta_(PASTA_DRIVE);
  var prints = {};
  var stats = { anexados: 0 };

  if (folderId) {
    prints = carregarPrints_(folderId);
  } else {
    Logger.log('[AVISO] PASTA_DRIVE não preenchida — o formulário será criado sem os prints.');
  }

  var form = FormApp.create('Parecer: Pronomes e Linguagem Neutra — Tradução PT-BR de Caves of Qud');
  form.setDescription(
    'Olá! Muito obrigado por nos ajudar a revisar as escolhas de pronomes e linguagem neutra da tradução não oficial ' +
    'em Português (Brasil) de Caves of Qud.\n\n' +
    'SOBRE O JOGO: Caves of Qud é um RPG de ficção científica-fantasia retrofuturista (vencedor do Prêmio Hugo 2025 de Melhor Jogo e ' +
    'do IGF de Excelência em Narrativa), famoso pela escrita literária, liberdade radical de mundo e representatividade genuína de gênero — ' +
    'com NPCs não binários marcantes, terceiros gêneros do próprio universo (como os hartind e os elverson) e escolha livre de gênero e neopronomes.\n\n' +
    'Os prints reais do jogo já estão incluídos aqui ao longo das seções (e também no PDF de apoio). ' +
    'Não existe resposta certa ou errada — queremos ouvir o que soa natural, respeitoso e confortável na leitura antes de começarmos a traduzir os ~16.000 diálogos da campanha.\n\n' +
    'Todas as perguntas são opcionais: fique à vontade para responder só o que quiser comentar!'
  );
  form.setCollectEmail(false);
  form.setAllowResponseEdits(true);
  form.setConfirmationMessage(
    'Muito obrigado pela sua contribuição! Suas observações vão guiar diretamente os ajustes do mod e a tradução dos diálogos. Viva e beba!'
  );

  // --- Imagens oficiais de apresentação do jogo ---
  adicionarPrint_(form, prints, '00',
    'Caves of Qud — Arte oficial',
    'Um RPG de mundo aberto em um futuro distante de desertos de sal, selvas bioluminescentes e ruínas antigas, onde você pode jogar como mutante, cibernético, planta ou animal consciente.', stats);
  adicionarPrint_(form, prints, '00b',
    'Mapa-múndi oficial de Caves of Qud',
    'A estética retro em pixel art combina inspiração dos roguelikes clássicos com uma escrita literária super rica — onde cada ação gera descrições dinâmicas com pronomes e concordância.', stats);

  // --- Identificação opcional ---
  form.addTextItem()
    .setTitle('Como você gostaria de ser chamade/creditade (opcional)?')
    .setHelpText('Se quiser constar nos agradecimentos da tradução, coloque seu nome/apelido e pronomes. Se preferir anonimato, pode deixar em branco.');

  // --- Seção 1: Sistema de pronomes e neopronomes ---
  form.addPageBreakItem()
    .setTitle('1. Sistema de pronomes e neopronomes')
    .setHelpText(
      'Caves of Qud tem NPCs que usam they/them singular, terceiros gêneros do lore (hartind dos hindren, elverson dos mopango) e neopronomes.\n\n' +
      'Mapeamento atual no mod:\n' +
      '• they/them singular, hartind, sie/hir, qe/qem e sorteados -> elu / delu / si mesme\n' +
      '• ey/em/eir (elverson) -> ile / dile / si mesme\n' +
      '• xe/xem/xyr -> ilu / dilu / si mesme\n' +
      '• ze/zir -> el / del / si mesme'
    );

  form.addMultipleChoiceItem()
    .setTitle('1.1. O que você acha de usar o sistema "elu/delu" como padrão principal e as equivalências ile, ilu e el?')
    .setChoiceValues([
      'Aprovo como está (faz sentido e soa natural)',
      'Aprovo a base "elu/delu", mas sugiro ajustar algum neopronome específico',
      'Prefiro outra abordagem (explico abaixo)'
    ]);

  form.addParagraphTextItem()
    .setTitle('1.2. Comentários ou sugestões sobre pronomes e neopronomes (resposta aberta)')
    .setHelpText('Ex.: alguma forma como "el/del" ou "ilu/dilu" soou estranha? Preferiria unificar mais ou usar outro neopronome?');

  // --- Seção 2: Artigos neutros (le/ume) ---
  form.addPageBreakItem()
    .setTitle('2. Artigos neutros (le/les e ume/umes)')
    .setHelpText(
      'Hoje o artigo de personagens segue os pronomes escolhidos:\n' +
      '• Exemplos: "Le clone de Leoncettgewood se banha ao sol.", "Le lavradore de vinha-d\'água colhe uma bolacha-de-vinha.", "Você passa por ume viajante."\n\n' +
      '• Exceção: plantas, objetos e animais selvagens não falantes seguem o gênero gramatical da palavra em PT ("a trepadeira", "o crocodilo"), reservando a linguagem neutra para personagens, o jogador, clones e seres sapientes/nomeados.'
    );

  form.addMultipleChoiceItem()
    .setTitle('2.1. Como você avalia o uso dos artigos "le/les" e "ume/umes" para personagens de pronomes neutros?')
    .setChoiceValues([
      'Aprovo "le/les" e "ume/umes" como estão',
      'Gosto, mas prefiro omitir o artigo sempre que a frase permitir',
      'Prefiro outra forma de artigo ou outra estratégia (explico abaixo)'
    ]);

  form.addParagraphTextItem()
    .setTitle('2.2. Comentários sobre os artigos neutros e a regra para plantas/animais (resposta aberta)')
    .setHelpText('Conte se alguma frase com "le/ume" soou boa ou estranha, e se concorda com a exceção para plantas e animais selvagens.');

  // --- Seção 3: Flexão em -e em status, adjetivos e títulos (Prints 3 a 8) ---
  form.addPageBreakItem()
    .setTitle('3. Flexão em "-e" em status, adjetivos e títulos (com prints do jogo)')
    .setHelpText(
      'Veja nos prints reais abaixo como a terminação "-e" aparece hoje no HUD, no personagem jogável, em mascotes e em NPCs não binários / hartind.'
    );

  adicionarPrint_(form, prints, '03',
    'Print 3 — Barra superior (HUD) de personagem elu',
    'Exibe "Satisfeite Tumescente" (em humanoides: "Satisfeite Saciade" / "Faminte" / "Sedente").', stats);
  adicionarPrint_(form, prints, '04',
    'Print 4 — Olhar no próprio personagem elu',
    'Exibe "Amistose, Mediane" e "Perfeite".', stats);
  adicionarPrint_(form, prints, '05',
    'Print 5 — Mascote Moldfella (usa they/them no original)',
    'Exibe "Amistose, Mediane", "Perfeite" e usa elu/delu nas mensagens de ação.', stats);
  adicionarPrint_(form, prints, '06',
    'Print 6 — Guardiane Une (usa they/them no original)',
    'Título "Guardiane Une", "Neutre", "Envolte num pesado casaco... elu parece...", "Amade / Admirade / Odiade por..." e "Perfeite". (Obs.: já vamos ajustar "ancorado astralmente" para "ancorade"!).', stats);
  adicionarPrint_(form, prints, '07',
    'Print 7 — Prefeite Haddas (árvore sábia de Ezra, they/them)',
    'Título "Prefeite Haddas", "Neutre", "Elu se ergue ao alto...", "Amade por...", "Malviste por..." e "Perfeite".', stats);
  adicionarPrint_(form, prints, '08',
    'Print 8 — Lulihart, pária hindren (3º gênero hartind)',
    'Exibe "Neutre", "...elu se equilibra sobre os cascos...", "Amade", "Malviste" e "Perfeite".', stats);

  form.addMultipleChoiceItem()
    .setTitle('3.1. Olhando os prints reais do jogo, qual abordagem você prefere para status, adjetivos e títulos?')
    .setChoiceValues([
      'Manter a flexão explícita em "-e" (como nos prints — deixa a identidade neutra bem visível)',
      'Manter "-e" na maioria, mas trocar alguns termos específicos por alternativas invariáveis/epicenas',
      'Priorizar reescritas invariáveis/sem marcação de gênero sempre que possível (ex.: "Sem ferimentos" em vez de "Perfeite")'
    ]);

  form.addParagraphTextItem()
    .setTitle('3.2. Quais palavras dos prints funcionaram bem e quais soaram estranhas ou forçadas? (resposta aberta)')
    .setHelpText('Ex.: o que achou de "Guardiane", "Prefeite", "Sidreire", "Perfeite", "Neutre", "Malviste", "Envolte", "Satisfeite"? Sugere alguma troca?');

  // --- Seção 4: Termos de tratamento e parentesco nos diálogos (Print 9) ---
  form.addPageBreakItem()
    .setTitle('4. Termos de tratamento e parentesco nos diálogos (pré-Etapa 5)')
    .setHelpText(
      'Termos neutros atuais: pessoa, criança, amigue, filhe, irmane (pl. irmanes), "irmane de água" (ou "água-irmane" para water-sib), progenitore (pl. progenitores) e "hartind" mantido do lore.'
    );

  adicionarPrint_(form, prints, '09',
    'Print 9 — Ritual da Água com Mehmet',
    'Mehmet cumprimenta o personagem elu com "Viva e beba, irmane de água.", enquanto o personagem responde chamando Mehmet de "irmão de água".', stats);

  form.addMultipleChoiceItem()
    .setTitle('4.1. Para o Ritual da Água ("water-sib"), qual forma você prefere nos diálogos?')
    .setChoiceValues([
      'irmane de água (como no Print 9: "Viva e beba, irmane de água.")',
      'água-irmane (hifenizado, mais próximo de "water-sib")',
      'Outra sugestão (escrevo abaixo)'
    ]);

  form.addParagraphTextItem()
    .setTitle('4.2. Comentários sobre amigue, filhe, irmane, progenitore e outros termos de tratamento (resposta aberta)')
    .setHelpText('Algum termo soa pouco natural em diálogos literários de sci-fi/fantasia? Ex.: "progenitore" vs "genitore" vs "progenitor", etc.');

  // --- Seção 5: Rótulos na criação de personagem (Prints 1 e 2) ---
  form.addPageBreakItem()
    .setTitle('5. Rótulos na tela de criação de personagem')
    .setHelpText(
      'Veja abaixo como aparecem as janelas "Escolher Gênero" e "Escolher Conjunto de Pronomes" na criação de personagem.'
    );

  adicionarPrint_(form, prints, '01',
    'Print 1 — Janela "Escolher Gênero"',
    'Destaque para "não especificado (elu)" (original: nonspecific) e "pessoa neutra (ele/ela conforme o nome)" (original: neuterperson, que usa it/its em inglês).', stats);
  adicionarPrint_(form, prints, '02',
    'Print 2 — Janela "Escolher Conjunto de Pronomes"',
    'Exibe elu/delu, ilu/dilu (de xe/xem) e el/del (de ze/zir) + termos de tratamento. (Obs.: já vamos limpar a repetição visual "elu/elu/delu/delu".)', stats);

  form.addMultipleChoiceItem()
    .setTitle('5.1. Sobre o rótulo "não especificado (elu)" na janela Escolher Gênero:')
    .setChoiceValues([
      'Manter "não especificado (elu)" (fiel ao original "nonspecific")',
      'Mudar para "não binário / não especificado (elu)"',
      'Mudar para "não binário (elu)"',
      'Outra sugestão (escrevo abaixo)'
    ]);

  form.addParagraphTextItem()
    .setTitle('5.2. Como você adaptaria "neuterperson" (pessoas que usam "it/its" em inglês) e os rótulos das Prints 1 e 2? (resposta aberta)')
    .setHelpText('Hoje está "pessoa neutra (ele/ela conforme o nome)". Faz sentido ou há uma solução melhor para quem usa it/its em português?');

  // --- Seção 6: Possessivos e Jogador Plural ---
  form.addPageBreakItem()
    .setTitle('6. Possessivos ("seu/sua" vs. "sue") e Jogador Plural ("vocês")')
    .setHelpText(
      '• Possessivo: hoje usamos "seu/sua" concordando com o objeto ("sua espada") + "delu/dile" para marcar quem possui, e "sue" só diante de substantivo neutro de pessoa ("sue irmane de água").\n' +
      '• Jogador plural: em inglês "You" serve para singular e plural, mas em PT milhares de mensagens fixas têm "Você...", misturando "Você passa por uma porta" com "Vocês acariciam Moldfella".'
    );

  form.addParagraphTextItem()
    .setTitle('6.1. O que você acha da regra atual de possessivos ("seu/sua" + "delu", usando "sue" só em casos como "sue irmane")? (resposta aberta)');

  form.addMultipleChoiceItem()
    .setTitle('6.2. Para quem escolhe o conjunto de pronomes PLURAL do jogador (ex.: mente coletiva / plural):')
    .setChoiceValues([
      'Padronizar a 2ª pessoa do jogador como "você" singular para evitar a mistura de "Você..." e "Vocês..."',
      'Preservar "vocês" onde o jogo suporta, mesmo que algumas mensagens fixas ainda digam "Você..."',
      'Outra ideia (comento abaixo)'
    ]);

  form.addParagraphTextItem()
    .setTitle('6.3. Comentários sobre possessivos ou jogador plural (resposta aberta)');

  // --- Seção 7: Espaço livre ---
  form.addPageBreakItem()
    .setTitle('7. Observações gerais e dicas para a Etapa 5 (Diálogos)')
    .setHelpText('Espaço 100% livre para qualquer impressão geral, cuidado que devemos ter ao traduzir os diálogos, referências úteis ou detalhes que você notou nos prints.');

  form.addParagraphTextItem()
    .setTitle('7.1. Algum outro comentário, crítica, elogio ou recomendação geral? (resposta aberta)');

  Logger.log('=== FORMULÁRIO CRIADO COM SUCESSO ===');
  Logger.log('Imagens anexadas automaticamente: ' + stats.anexados + '/11');
  Logger.log('Link para EDITAR (seu): ' + form.getEditUrl());
  Logger.log('Link para ENVIAR (compartilhar): ' + form.getPublishedUrl());
}
