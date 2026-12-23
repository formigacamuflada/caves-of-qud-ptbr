# Bateria de testes no jogo — Etapas 1, 2 e 4 + motor (pronomes, concordância, tokens)

> Versão do mod: último commit de 2026-12-11 (ver `git log`; instalado com `tools/deploy_mod.ps1`). **Teste em andamento: 2026-12-11** — jogo build **2.0.213.20** (Diaspora Beta).
> Tempo estimado: 40–60 min. Marque `[x]` no que passar e anote o que falhar (print + passo).
> Ainda **é esperado** ver em inglês: nomes de itens, criaturas, líquidos, terrenos e zonas (Etapa 3), diálogos e missões
> (Etapa 5), nomes de facções e lugares lendários (Etapa 6). Não precisa anotar esses.

---

## ✅ Bateria das Etapas 1, 2, 3, 4 e Partes do Corpo concluída (2026-12-14). Próximo: Etapa 5.

## Partes do Corpo (`Bodies.xml` + `PortugueseBodyPartPatches.cs`) — teste no jogo (2026-12-14) — ✅ aprovado
- ✅ **Tela de Equipamento 100% em PT-BR** (personagem Caranguejo Mutante do *Diaspora* + Braços Múltiplos): `Cabeça`, `Braço Superior Direito/Esquerdo`, `Pinça Superior Direita/Esquerda`, `Nas Pinças Superiores`, `Braço Inferior Esquerdo`, `Mão Inferior Esquerda`, `Perna Dianteira/Média/Traseira Esquerda/Direita`. Quebra de linha e concordância de gênero/número impecáveis.
- *(Pendente apenas conferir de passagem um membro decepado novo em combate e um implante cibernético.)*

## Etapa 3 — 3ª rodada / Reteste final (2026-12-14, 4 prints pós-reinício) — ✅ aprovado
- ✅ **Loja do Tam 100% PT-BR:** botão `TUDO`, botão `NEGOCIAR`, todas as categorias (`Armadura`, `Comida`, `Fontes de Luz`, `Armas Corpo a Corpo`, `Armas à Distância`, `Sucata`, `Remédios`, `Recipientes de Água`), modificadores concordando em gênero (`armadura de couro batido escamada`, `capa de couro laqueada`, `chapa de metal amassada`, `Dirthacrab molhada`).
- ✅ **Ritual da Água e Joppa:** `Guardiã Yrame compartilha a localização de Bloodcleft, vila de goatfolk.` (singular corrigido), `vinha-d'água molhada`, barra de habilidades e HUD completos. (Apenas `the Fellowship of Wardens` em inglês — Etapa 6, `Factions.xml`.)
- ✅ **Tela de Equipamento (inventário):** `TUDO` e todas as categorias/itens em PT-BR. No diagrama do corpo à esquerda ficaram apenas os slots de **Partes do Corpo** (`Face`, `Head`, `Body`, `Upper Right Pincer`, `Worn on Back`, `Floating Nearby`, `Thrown Weapon`...) — pendência já mapeada (`Bodies.xml` + patch C#).

## Etapa 3 — 2ª rodada (2026-12-14, 12 prints + `Player.log`: baú, loja, pântano, subterrâneo e combate)
- ✅ **Reteste aprovado:** baú cheio (`Abrindo um baú`) e baú vazio (`Não há nada dentro disso. Deseja guardar um item?`), `O lavrador` / `A lavradora de vinha-d'água`, `[deitada em uma cama]`, abas do Diário (`Cronologia`, `Histórias de Vilas`) e `Em ritual sagrado, você compartilhou sua água com Mehmet.`, loja do Tam (armas, armaduras, comidas, sucata, odres), mapa-múndi (`Rocha Vermelha`), zonas (`pântano salgado, superfície`, `pântano salgado subterrâneo, 1 estrato abaixo`), combate (`O crocodilo fica estonteado.`, `Abre-Homens fende a armadura do crocodilo.`, `puxador encravado ensanguentado`, `xisto ensanguentado`, `camada de resina extrudada por Shug'ruith`).
- ✅ **`Player.log`:** zero patches ignorados e zero erros de XML do mod.
- ❌→🔧 **Categorias de inventário em inglês** na loja do Tam e no baú (`Food`, `Missile Weapons`, `Scrap`, `Trade Goods`, `Ammo`, `Armor`, `Light Sources`, `Melee Weapons`, `Meds`, `Water Containers`) + `TRADE`/`ALL`: `TradeLine`/`PickGameObjectLine` exibem a chave interna sem chamar `GetDisplayName`. Corrigido em `PortugueseScreenLabelPatch` (`PortugueseUiTextPatches.cs`) traduzindo cabeçalhos `[-] X` / `[+] {{K|X}}` via tabela `Physics (Inventory) Category`, + `TRADE`/`ALL` em `Rótulo de Tela`.
- ❌→🔧 **`craggy ledge`** (`Ground material splinters and opens onto a void.`): `PitMaterial.PaintPit` sobrescreve o nome e descrição hardcoded no C#. Corrigido com `PitMaterialPatch` em `PortugueseStage3Patches.cs` (`saliência escarpada`, F, `OverrideIArticle="uma"`).
- ❌→🔧 **`Você gain Rapidez Elevada!`**: o jogo (v2.0.213.23) corrigiu o typo original `gain gain` no ID de `BuyRandomMutation Gain Mutation` → adicionada entrada sem typo em `Strings.Etapa4.Parte1.xml`.
- ❌→🔧 **Sangramento/vazamento no `Player.log`** (`begin sangrando`, `stop sangrando`, `takes 2 damage from sangrando.`): `Bleeding.cs` interpola o nome traduzido do `Liquids.xml`. Adicionadas entradas em `Strings.DidX.xml` e `Strings.Fixas.Manual.xml` (`sangrando`, `vazando`, `escorrendo`, `fluindo`).
- ❌→🔧 **`A crocodilo`** (artigo feminino em crocodilo fêmea): `AnimalEpiceno` em `PortuguesePronounPatches.cs` simplificado para cobrir todos os animais selvagens não falantes (seguindo sempre `FromWord` / `<xtagGrammar>`).
- ❌→🔧 **`Você revira o lixo ao leste, but you find nothing.`** (`Garbage.cs`), **`Your attack passes through ...!`** (`Combat.cs`), nomear item inspirado (`You swell with the inspiration...`) e `You don't have a high enough reputation with ...`: adicionados em `Strings.Fixas.Manual.xml` e `Strings.Etapa4.Parte1.xml`.
- ❌→🔧 **`Fashworoq compartilham a localização do berço de Girsh Rermadon.`** (2 prints extras da mesma sessão): `Strings.Fixas.Parte1.xml` tinha entradas duplicadas do Ritual da Água com `{v:compartilha}` que sobrescreviam o fix no singular de `Strings.Fixas.Manual.xml` (em inglês, NPCs com `they/them` usam verbo sem `-s`). Removidas as duplicatas em `Parte1`/`Parte4`/`Manual` e fixado singular em `Parte1` (`compartilha`, `ensina`).
- ⏳ **Restante dos 2 prints extras e do `Player.log`:** `crocodilo's left hindfoot` (`Body.Dismember` → pendência de partes do corpo / `Bodies.xml`), `Locations > Covis` (**Etapa 5**), `the Gyre wights` (`Factions.xml`), `Bridesmaid of Qas` (`Naming.xml`) e `the villagers of Dukesh` (`VillageBase`) (**Etapa 6**), além das demais entradas de `String table miss` das **Etapas 5 e 6** (`Conversation*`, `Quests UI*`, `Journal - Village Notes`, `HistoricEvent*`, `SultanShrine Description`, `Faction Heirloom Name`, `Cookbook*`, `VillageBase*`).

## Etapa 3 — 1ª rodada completa (2026-12-14, 15 prints em Joppa e criação)
- ✅ Mascotes (`Escolher Mascote`): todos os 18 nomes em PT (`um / outro`, `Lusco-Fusco`, `peixe importante`, `Iopinax, o Jovem`, `Abre-Homens`, `Lorent Epsome, Cavaleiro-Fantasma Aberrante`); o sprite de asterisco do Lorent Epsome é original do DLC (`LorentEpsomeSummoner` herda de `Widget`).
- ✅ Objetos, mobília e log em Joppa: `"santuário de Resheph, o Último Sultão"`, `"rede gravada"`, `"Perfeita"`, `"Você passa por uma porta / uma cama robusta / uma almofada de chão / um talo-salino / uma vinha-d'água / um vaso / uma poça de sal açucarado"`, `"colhe uma bolacha-de-vinha"`, `"se senta na almofada de chão"`, `"cai no sono"`, `"Guardiã Yrame"`.
- ❌→🔧 **`O lavradora de vinha-d'água`** (artigo masculino em NPC feminina): `DefiniteArticle`/`IndefiniteArticle` em `TranslatorPortuguese.cs` liam `<xtagGrammar Gender="M" />` antes de consultar o gênero da criatura (`PortugueseGender.Classify`). Corrigido: criaturas (`Brain != null`) usam `PortugueseGender.Classify(obj)` direto (`A lavradora`, `O lavrador`, `Le lavradore`, mantendo `FromWord` para animais epicenos e plantas).
- ❌→🔧 **`yells, 'Que beleza!...'`** e **`'s glow dims until it's extinguished.`** (`Luminous.cs`): padrões adicionados em `Base/Strings.Fixas.Manual.xml` (`* yells, '*'`, `* yells, {{*|'*'}}`, `Your glow dims...`, `*'s glow dims...`).
- ❌→🔧 **`rede gravada [pendurado]`** (sem concordância): `Strings.Etapa4.Parte3.xml` (`Hangable DisplayName Tag`) ajustado para `{{y|[pendurad{g:o:a:e}]}}`.
- ❌→🔧 **Tela `Active Effects - lavradora de vinha-d'água [lying on uma cama]` e detalhes de `Prone`** (`-6 Agility. / -5 DV. / -80 move speed. / Must spend a turn to stand up.`): `PortugueseDescriptionBuilder.ToString()` agora traduz `[{{B|lying on ...}}]`, `[{{B|prone}}]`, `[{{B|sitting ...}}]` com `{g:o:a:e}`; `BookUIShowBookPatch` em `PortugueseStage3Patches.cs` traduz `Active Effects` → `Efeitos Ativos`, `No active effects.` e o resumo de `Prone`.
- ❌→🔧 **`In sacred ritual you shared your água with Mehmet.`** (`WaterRitual.cs` → `JournalAPI.AddAccomplishment`): `JournalAccomplishmentPatch` em `PortugueseStage3Patches.cs` traduz entradas fixas da Cronologia (ritual da água e `You ate X.`).
- ❌→🔧 **Abas do Diário (`Sultan Histories`, `Chronology`...):** adicionadas as 7 abas em `Rótulo de Tela` (`Base/Strings.Efeitos.xml`) para traduzir na UI sem alterar as chaves internas do `JournalScreen.cs`.
- ⏳ **Etapa 5** (esperado em inglês): diálogos do Mehmet (`A waterhand? Aye...`, `[begin trade]`, `[End]`), missões (`What's Eating the Watervine?`, `Fetch Argyve a Knickknack`, `Quest Giver`).
- ⏳ **Etapa 6** (esperado em inglês): nomes de facções (`antelopes`, `Apes`, `Arachnids`, `the villagers of Joppa`, `the Fellowship of Wardens`), coluna de segredos na Reputação, textos procedurais de santuário/gravura/história de sultão (`The shrine depicts...`, `=sultanTerm=` = `sultan`, `After striking a deal...`, `the Spiceborn Order`, `known by the villagers of Joppa`).
- **Próximo reteste:** reabrir o jogo e conferir `A lavradora de vinha-d'água`, `grita: '...'`, `rede gravada [pendurada]`, tela `Efeitos Ativos` (`[deitada em uma cama]`), abas do Diário e **baú cheio e vazio**!

## Etapa 3 — líquidos e nomes (2026-12-12, primeiro teste)
- ✅ "O salthopper **ensanguentado** acerta você", "uma **poça de sangue**", "dogthorn tree **manchado de sangue**",
  "clone de Wepoldorletarch... **melada de seiva**" (feminino), "Lyy **ensanguentado salgado**", "uma poça de **seiva
  salgada**", "Você coleta 1 dracma de **sal açucarado**", "**Você se encharca** com 1 dracma de seiva salgada!", barra
  "**murcha**, **melada de seiva salgada**", "**perdida**", "Você está **agarrada**!".
- Dois "cobertos" juntos ("incrustada de sal melada de seiva", "gosmenta ensanguentada melada de seiva salgada"): **aprovado como está** pelo usuário (sem "e").
- ❌→🔧 Comprar atributo: "Você elevou o atributo **Strength**...", "**Your Toughness is 25.**" → tabela "Termo" no motor
  (nome do atributo capturado vira Força/Vigor...) + padrões ("Vigor atual: 25.").
- ⏳ "dogthorn tree" sai no masculino ("manchado") até o nome virar "árvore" na Etapa 3 (aí fica "manchada").

## Último reteste (atualizado 2026-12-11, fim da sessão noturna)

**Feche o jogo por completo e abra de novo** — o mod só é carregado ao ABRIR o jogo. Não precisa de jogo novo: carregue
o save (o que é gravado na criação, como o nome de um clone já existente, não muda).
- [ ] Diário: "Você anota a localização de ... na seção Locations > Mercadores do seu diário"; categorias (Mercadores,
  Povoados, Sítios Históricos...); "Última visita: ..."; seção "Boatos e Saber".
- [ ] Janela de subir nível de mutação: "Aumentar o nível de X em 1 custa 1 ponto de mutação.", "* O nível base é 2.",
  "Você aumentou o nível base de X para 2!".
- [ ] Reputação: "Sua reputação com X caiu 16, para 84.", "Como desprezam X, sua reputação com ...", "Agora você é
  malvista por ...".
- [ ] Ritual da água: "X presenteia você com ...!", "X compartilha um boato com você.".
- [ ] Descrição de armadura: "-1 para acertar corpo a corpo", "+2 de Resistência a Calor"; "+: Traz a marca de ...".
- [ ] Tela de morte: "Você foi mordida até a morte por ..." (concorda com o seu gênero).
- [ ] Um clone NOVO (próximo nível de Clonagem / broto): "clone de ...".
- [ ] Plantas sem gênero (jilted lover, seed-spitting vine): artigo comum ("um/o"), não "le/ume".
- [ ] Fogueira: cozinhar, receitas, conservar; descrição de refeição na barra de efeitos.
- Depois: passos 3 a 6 abaixo. Ao terminar, mande o `Player.log` (ou procure `Context="Mensagem Fixa"`, `"DidX"`,
  `"Efeito"`, `"Texto Flutuante"`, `"Motivo da Morte"`).

**Resultado do reteste (2026-12-12 ~00:00, jogo reaberto, personagem nova "Opertapertalock")** — ✅ aprovado
- ✅ "clone **de** Opertapertalock"; "Você acaricia Man Opener."; fogueira ("O fogo sopra seu calor sobre seus ossos.",
  "Improvisar uma refeição", "Conservar seus alimentos frescos"); "Você monta acampamento."; "Você não pode comer alimentos.".
- ✅ Ritual da água: "Você compartilha um pouco de water com Warden Yrame e inicia o Ritual da Água."; reputação:
  "Sua reputação com ... aumentou em 100, para -50.", "Como admiram / Como não gostam de Warden Yrame, sua reputação
  com ... caiu 50, para -350."; Olhar: "Amada por / Admirada por / Malvista por ...", "Vocês estão vinculados pela água.".
- ✅ Combate: "O giant dragonfly mergulha para atacar.", "Você erra com o staff! [4 vs. 8]", "Machucado, Hostil, Mediano";
  subir de nível e ganhos; "Os traços da sua espécie se tornam mais pronunciados!".
- ❌→🔧 Janela "Species trait rank advancement" ("X's rank remains at 2.", "Choose a species trait...") → título e
  introdução da `Popup.PickOption` passam pelo motor de mensagens fixas (linha a linha).
- ❌→🔧 "You break free from o snapjaw warrior's whip" (DidX) → "se liberta de ..."; "Você coleta ... from o
  waterskin" → "de"; log não registra mais como ausente texto que já está em português.
- ⏳ Etapa 3: "wet" (efeito de líquido), "[wading]" na lista de objetos próximos, "chitters happily" (mascote),
  descrição da Yrame; Etapa 5: diálogos ("Live and drink, water-irmã", "Your reputation with ... is -50"); Etapa 6:
  "por defending their village", segredos das facções. Partes do corpo ("stem (body)", "body") — pendência.
- Não visto ainda: diário, janela de nível de mutação, tela de morte, bônus de armadura (conferir de passagem).

## Rodadas anteriores (registro)

**Antes de tudo: feche e abra o jogo** (os patches C# só entram ao iniciar). Mini-mod de pronomes ligado.

**A. Criação de personagem** (Novo Jogo → Mutante → até a última tela)
- [ ] Janela **"Escolher Gênero"**: opções em português ("feminino (ela)", "masculino (ele)", "não especificado (elu)"...).
- [ ] Janela **"Escolher Conjunto de Pronomes"**: "ela/dela/si mesma/mulher/menina/amiga/filha/irmã/mãe"; os neopronomes
  com "pessoa/criança/amigue/filhe/irmane/progenitore"; **ilu** com "si mesme".
- [ ] As linhas **"Gênero:"** e **"Pronomes:"** mostram o rótulo em português.
- Escolha **feminino** (ou neutro) e entre em Joppa.

**B. Olhar (L) — concordância com quem é olhado**
- [ ] Você mesma: "**Perfeita**", "**Amistosa**" (neutro: Perfeite / Amistose).
- [ ] Uma NPC feminina (ex.: **Warden Yrame**, em Joppa): "**Neutra**"; reputação "**Amada / Admirada / Odiada / Malvista
  por** ..."; "Mediana" se for o caso. **"Equipado:" fica como está.**
- [ ] Um mascote/companheiro: "**Estilo de combate: agressivo**" (antes "Engagement style: aggressive").

**C. Exploração** (autoexplorar)
- [ ] "Você vê um ... ao norte **e para de** explorar / se mover" (antes "deixa de seguir se mover").
- [ ] Notas de diário: "**Você anota esta informação na seção** ... **do seu diário**."

**D. Combate — passo 3 abaixo, com atenção às frases que eram montadas no código**
- [ ] Corpo a corpo e arremesso: "**Você acerta** X com Y (x2), **causando** 5 **de dano**!"; NPC: "**O snapjaw acerta** ...";
  grupo: "**Os snapjaws acertam** ...".
- [ ] Armadura: "**Você não penetra a armadura de** X com Y." / "**O snapjaw não penetra sua armadura** ...".
- [ ] Arma à distância (revólver do Pistoleiro): barra de mira "**selecionar | travar (F1) | Disparar Arma à Distância**";
  acerto "**Você acerta** X (x3) com Y, causando N de dano!"; tiro perdido "**... dispara a esmo!**".
- [ ] Bicho voando: "**O glowcrow começa a voar.**"
- [ ] Morte de companheiro (ex.: o clone de planta): "**Membro do seu grupo, ..., morreu** ...".
- [ ] Inventário: categoria "**Armas à Distância**" (antes "Armas de Disparo").
- [ ] Barra de status: "**Faminta / Satisfeita**" (ou "Satisfeite") conforme o gênero.

**Resultado da rodada (Flor Mutante, gênero feminino + pronomes ilu, 2026-12-11) — ⚠️ bug grave corrigido**
- ✅ A: rótulos de gênero/pronomes ("Gênero: feminino (ela)", lista "ela/dela/si mesma/...", neopronomes com
  "pessoa/criança/amigue...", ilu com "si mesme"). B: "Amistose, Mediane, Perfeite" (você, ilu); Yrame "Neutra,
  Perfeita"; lavradores com gêneros sorteados ("Neutra, Perfeita" / "Neutro, Perfeito"). C: "Você vê uma croc ao oeste e
  **para de** explorar"; "Você anota esta informação na seção ... do seu diário". D: "Membro do seu grupo, ..., morreu",
  "A baboon acerta o baboon com um small stone (x2), causando 3 de dano!", "não penetra sua armadura", "Armas à
  Distância"/"Nenhuma arma à distância equipada".
- ❌→🔧 **Verbos na 2ª pessoa** ("se banha**s**", "grita**s**", "colhe**s**", "morre**s**", "fica**s** estonteada",
  "acerta**s**", "esta**s**"): o patch novo de reputação (`GivesRepDescriptionPatch`) achou 2 versões do método
  ("Ambiguous match"), o Harmony parou e **os patches seguintes não foram aplicados** (conjugação, barra de fome
  "Satisfeito", rótulos da barra de mira...). Corrigido + proteção `PortuguesePatchGuard`: agora um patch com falha só
  pula a si mesmo e grava "TraducaoPTBR: patch X ignorado" no `Player.log`.
- ❌→🔧 "O giant dragonfly **begins flying**" seguia em inglês (filtro de otimização do motor de mensagens fixas) → removido.
- ❌→🔧 Golpe corpo a corpo e bloqueio ("You hit (x2) for 5 damage with...", "A croc hits (x1) for 4 damage with o
  bite.", "You critically hit...", "You block with o iron buckler! (+2 AV)", "takes no damage from bleeding",
  "begins/stops leaking") → padrões novos.
- ❌→🔧 Barra de habilidades: "Aggressive Stance", "Defensive Stance" e mais 25 nomes fixos no código → traduzidos
  (Postura Agressiva/Defensiva/de Duelo, Estocada, Varredura...). Vale para personagens novos.
- ⏳ Etapa 3/5/6 (esperado): nomes de itens/criaturas, descrições, partes do corpo na tela de equipamento ("Right Leaf",
  "Thrown Weapon"), "Ilu was bitten to death by..." (motivo da morte), histórias dos sultões, "You note the location of
  ... in the Locations > Historic Sites" (diário, contexto JournalMapNote).
- ⚠️ Decisão pendente: artigo para personagens neutros — hoje o clone de uma personagem "gênero feminino + pronomes ilu"
  sai "**A** clone" (o artigo segue o gênero; os adjetivos seguem os pronomes: "Amistose").
- **Reteste:** reiniciar o jogo; conferir que os verbos voltaram ("se banha", "colhe", "morre", "fica estonteada"), a
  barra "Satisfeite", golpes corpo a corpo em português e, no `Player.log`, que não há "patch ... ignorado".
- 🔧 Artigo le/ume (pronomes neutros) **instalado** e registrado no GLOSSARIO.md seção 6 → conferir "**Le clone**".
- 🔍 `Player.log` da rodada anterior (19:45, antes da correção): o único erro era o "Ambiguous match" já corrigido;
  as 34 mensagens fixas e os DidX "begin/stop leaking" que faltavam já estão na tabela. Novo: verbos de teletransporte
  chegavam ao DidX já traduzidos ("desaparece") → entradas `aparece`/`desaparece` em `Strings.DidX.xml`.
  Esperado (Etapas 5/6): nomes de lugar com "the" ("localização de the Bibashan Barrio"), nome de missão em inglês.

**Resultado do reteste (Flor Mutante "Frardirnuleaf", neutra, 2026-12-11 ~19:56)**
- ✅ Verbos de volta: "se banha ao sol e absorve", "acerta você", "morre!", "fica estonteade/estonteado", "continua
  atordoado", "não penetra sua armadura", "Você erra com...", "Você bloqueia com o iron buckler! (+2 AV)".
- ✅ Barra "Satisfeite Saciade"; Olhar: "Amistose, Mediane, Perfeite"; aranha "Hostil, Mediano, Perfeito".
- ✅ Artigo neutro: "Você perdeu **le** clone ... de vista", "**Le** clone ... se banha".
- ✅ "Você acerta (x1), causando 4 de dano com o iron long sword!" **sem o nome do alvo é o comportamento original**
  (conferido pelo usuário sem o mod: "You hit (x1) for 1 damage with your bronze battle axe!").
- ❌→🔧 "**clone of** Frardirnuleaf": string `Cloning - Renaming a proper name` tinha ficado fora da Etapa 4 → "clone de ...".
  Vale para clones novos (o nome fica gravado no clone existente).
- ❌→🔧 "Le clone ... está **agarrado** por ume jilted lover" (sem concordância) e "você está **stuck in** um web" →
  entradas DidX `are agarrado por *` / `are stuck in *` (agarrade, presa em ...).
- ❌→🔧 **Nomes de efeito** fixos no código ("defensive stance", "stunned", "bleeding"... ~120) → motor novo
  `PortugueseEffectPatches.cs` + `Base/Strings.Efeitos.xml` (contexto `Efeito`, com concordância `{g:o:a:e}`).
- ❌→🔧 **Textos flutuantes** ("*stunned*", "*stuck*", "*critical hit*", "*block (+2 AV)"...) → mesmo motor, contexto
  `Texto Flutuante` ("*estonteado*" já saía em português porque esse passa pela tabela do jogo).
- ❌→🔧 "porque **something is shooting at you**" e outros motivos de interrupção fixos → `Strings.Fixas.Manual.xml`.
- ⚠️ Barra de habilidades "Aggressive Stance"/"Defensive Stance": personagem criado antes da correção (o nome fica
  gravado no save); conferir num personagem novo.
- ❌→🔧 Plantas (jilted lover, seed-spitting vine) saíam "**Le**/**ume**": no jogo, criatura com cérebro e sem gênero
  definido recebe "nonspecific" (they) por padrão. **Decisão do usuário: seguem o gênero da palavra** (GLOSSARIO seção 6)
  → `PortugueseGender.NaoEspecificoPadrao`. Conferir: "**Uma/Um** jilted lover", "**A/O** seed-spitting vine" (gênero
  definitivo virá com os nomes da Etapa 3); clone e jogador continuam "le".
- ⏳ Etapa 3: "iron buckler", "dogthorn tree", "shale", "stairs down", "fangs", "**acesa torch**" (ordem
  adjetivo+nome: `=adjectives.join=`), descrição da aranha ("Ele is Spindle-limbed..."); "sappy clone" (o original
  diz "sappy" quando o clone está coberto de seiva — `Liquids.xml`). Etapa 6: "outskirts, Red Rock".
- 🔍 Levantamento: ~336 strings do `Strings.example.xml` fora das Etapas 5/6 ainda sem tradução (Campfire/culinária
  ~116, MissilePerformance, ModGigantic, Berate, MenacingStare, Baetyl...): o filtro da Etapa 4 as excluiu por engano.
  → **464 traduzidas** (`Strings.Etapa4.Parte7..10.xml`, 4 lotes paralelos). Testar: fogueira (cozinhar, receitas,
  conservar, Panaceias), descrição de refeição na barra de efeitos, tela de reputação (Facções), armas com modificadores.
  Corrigido no motor: `=x.a.number=` dava "a 15% de chance".
  **Termos escolhidos pelos tradutores, a confirmar:** preserve → "conservar"; disease onset → "doença incipiente";
  nostrum (texto corrido) → "panaceia"; dreadroot tuber → "tubérculo de raiz-do-pavor"; lah petal → "pétala de lah";
  starjuice → "suco estelar"; yuckwheat → "trigo-nojento"; Cloaca Surprise / Crystal Delight → "Surpresa da Cloaca" /
  "Delícia de Cristal"; salve injector → "injetor de unguento"; faction rank → "posto"; Annals of Qud → "Anais de Qud";
  Trim → "se apara"; To-Hit segue "para acertar" (padrão já usado no mod). Itens/plantas devem ser revistos na Etapa 3.

**Rodada 20:23–20:28 (personagem novo, feminina) — ⚠️ o jogo NÃO foi reiniciado depois da instalação das 20:14**
(só "Novo Jogo"): por isso "Uma **clone of** ...", "defensive stance" na barra e "You are stuck!" seguiram em inglês. Os
patches C# e as tabelas só entram ao **abrir o jogo**. Retestar esses três.
- ✅ Personagem novo: barra de habilidades "Postura Agressiva / Postura Defensiva", "Disparar Laser (2 cargas)";
  "Satisfeita Tumescente"; "Ferida, Hostil, Mediana"; "Você acerta em cheio (x4)"; "Você investe contra ... com o escudo!";
  "Você morreu."; menu de morte em português.
- ❌→🔧 "se empala nos espinhos **de você**", "dano do feixe de laser **de você**" → motor converte "artigo + coisa +
  de você" em possessivo depois das contrações ("nos seus espinhos", "do seu feixe de laser") —
  `PortugueseGrammarHelper.PossessivoDeVoce`.
- ❌→🔧 Tela de morte "**You were bitten to death by** uma matron weeater." → motor novo
  `PortugueseDeathReasonPatches.cs` + tabela `Motivo da Morte` em `Strings.Efeitos.xml` ("Você foi mordida até a morte
  por uma matron weeater."). Ainda em inglês: a versão em 3ª pessoa (lápide/resumo do jogo, `RoughConvertSecondPersonToThirdPerson`).
- ❌→🔧 "You don't penetrate a {{r|bloody tortoise's}} armor..." (possessivo dentro da cor) → normalizado no motor.
- ❌→🔧 "You switch to aggressive stance." (DidX) → "assume a postura agressiva"; "You can't auto-equip X." → fixa.
- ⏳ Etapa 3: "matron weeater", "bite", "salty blood", "rear parasol", "kite sail", "bloody" (líquido na barra de efeitos).

**Prints 20:38 (ainda sem reiniciar o jogo):** "*block (+2 AV)*" e "sappy **clone of**" esperados (correções não
carregadas). Pelo `Player.log`, corrigido agora:
- 🔧 Janela de nível de mutação/atributo ("It will cost {{C|1}} mutation point...", "* This mutação's base rank is 2.",
  "You have increased X's base rank to 2!"): o motor de mensagens fixas agora traduz **linha a linha** as mensagens de
  várias linhas que não casam inteiras.
- 🔧 Diário: "You note the location of ... in the Locations > Merchants section of your journal." (contexto
  `JournalMapNote`, excluído antes como Etapa 5) + nomes das categorias (Mercadores, Sítios Históricos, Covis,
  Acidentes Naturais, Curiosidades, Povoados, Bétilos, Boatos, Dimensões). "Locations" é fixo do diário (Etapa 5);
  "Kith and Kin" fica para a Etapa 6.
- ⏳ "Lyy croaks, '*croak*!'" (mascote, PetsPack/Etapa 3); "bine (body)" (partes do corpo, Bodies.xml);
  "workshop of Kauun, legendary hatter" (Etapa 6).
- **Para testar não precisa de jogo novo:** feche e abra o jogo e carregue o save. Só o que é gravado na criação fica como
  estava (o clone que já existe segue "clone of"; o próximo sai "clone de").

**Rodada 20:44 (jogo reaberto às ~20:39, antes da instalação das 20:40)**
- ✅ Efeitos e textos flutuantes: "*presa*"/"*preso*", "postura defensiva" na barra e no Olhar. Tela de Reputação:
  "não se importam com você, mas os agressivos atacarão você", "Você não é bem-vinda nos lugares sagrados", "Reputação:".
  Menu de item ("substituir célula", "equipar (auto)"...).
- ⏳ Instalados às 20:40, ainda não carregados: diário ("Você anota a localização..."), categorias do diário, janela de
  nível de mutação.
- ❌→🔧 Reputação: "Your reputation with X decreased by 16 to 84.", "Because they despise X, your reputation with...",
  "You are now disliked by X." → padrões (com malvista/amada/desprezada concordando com o jogador).
- ❌→🔧 Ritual da água: "Kauun gift you ...!", "Kauun share some gossip with you." (o `Does()` sai sem conjugar) →
  "presenteia você com", "compartilha um boato com você"; também receita, localização e evento de sultão.
- ❌→🔧 "Would you like to walk to the nearest stairway down/up?"; "seção Gossip and Lore" → "Boatos e Saber";
  "Last visited on ..." → "Última visita: ..."; "You have no active quests.".
- ⏳ Coluna de segredos da tela de Reputação ("Antelopes are interested in trading secrets about the locations of...":
  contextos `Faction Secret Description` + `FactionInterest`, ~100 strings) e nomes de facção — **Etapa 6** (decisão do usuário).
- ⏳ Diário: "Locations" (fixo no `JournalScreen`), "1 parasang north of Joppa" (montado no código) — Etapa 5;
  "o workshop de Kauun, legendary hatter", boatos ("Somebody gave the villagers of...") — Etapa 6.

**Tela de Equipamento / descrição de item (20:5x)**
- ✅ "Emplumado: Este item concede a quem o usa +250 de reputação com as aves.", "+200 de reputação com mollusks",
  "Gravado: este item traz gravada uma cena da vida do antigo...", "Peso:", "Perfeito", "Recipientes de Água", "[vazio]",
  "[32 dracmas de ...]", rodapé ("Navegar", "Definir Membro Principal", "Opções de Exibição").
- ❌→🔧 "-1 to hit in melee" e os demais bônus de armadura ("Heat Resistance", "Strength", "carry capacity"...): rótulos
  fixos em `Armor.DescribeBonus` → `PortugueseArmorBonusPatch` (em `PortugueseStatusPatches.cs`): "-1 para acertar
  corpo a corpo", "+2 de Resistência a Calor".
- ❌→🔧 "+: Este armadura bears the mark of Kauun..." (contexto `MakersMark`, excluído antes por engano) → "Traz a marca
  de Kauun, ...". Sem "Este/Esta": o gênero vinha do item e a categoria era outra palavra ("Este armadura").
- ⏳ Etapa 3: nome e descrição do item ("electric snail shell", "A spiral cavemouth..."), ordem e concordância dos
  adjetivos ("emplumado gravado electric snail shell"), "fresh water", "waterskin". Etapa 6: "the Order of the Terror
  of Alamor", "sultan Artadokht", história gravada, "Kauun, legendary hatter".
- ⏳ **Partes do corpo** na tela de equipamento ("Peduncle", "Sensory Nodule", "Left Pinnule", "Left Frond", "Body",
  "Worn on Back", "Worn on Pinnules"): vêm do `Bodies.xml`, fora do `ExampleLanguage` → precisa de patch C# próprio
  (pendência já listada no HANDOFF; resolve também "bine (body)" e as frases de desmembramento).
- ⏳ Interface: botão de filtro "ALL", unidade "lbs." (decidir se fica).

**E. Depois da sessão:** mande o `Player.log`, ou procure nele `Context="Mensagem Fixa"` e `Context="DidX"`: são as frases
inglesas que o motor encontrou e ainda não tem na tabela.

---

## 0. Preparação (5 min)

- [x] Abrir o jogo pela Steam. **Se aparecer qualquer janela ou texto vermelho de erro ao carregar, tire print** (é o teste mais importante: o motor C# mudou bastante).
- [x] Menu Principal → **Mods**: "Tradução Português (Brasil)" habilitado.
- [x] Idioma: **Português (Brasil)** (coluna da direita do menu).
- [x] Ligar o registro de textos sem tradução:
  1. **Opções → Aplicativo →** marcar **"Mostrar opções avançadas"**.
  2. **Opções → Depuração →** marcar **"Mostrar opções de Depuração (Tradução)"**.
  3. **Opções → Depuração (Tradução) →** marcar **"Registrar no Player.log strings ausentes na tradução"**.
- [x] (Opcional, ajuda muito) **Opções → Depuração →** marcar **"Habilitar salvar e carregar manual"**, para recarregar e repetir testes.
- [x] **Ligar a escolha de gênero e pronomes** (o jogo vem com ela desligada; necessária para os passos 1, 4 e 5):
  1. Conferir que a pasta do mini-mod está em
     `%USERPROFILE%\AppData\LocalLow\Freehold Games\CavesOfQud\Mods\TesteEscolhaPronomes`.
     Se não estiver, copiar do projeto (PowerShell, na pasta do projeto):
     `Copy-Item -Recurse tools\mod_teste_pronomes\TesteEscolhaPronomes "$env:USERPROFILE\AppData\LocalLow\Freehold Games\CavesOfQud\Mods\"`
  2. Menu Principal → **Mods** → habilitar **"[Teste] Escolha de gênero e pronomes"** (deixar a tradução também habilitada).
  3. **Reiniciar o jogo** (o jogo lê `Genders.xml`/`PronounSets.xml` só ao iniciar).
  4. Onde aparece: na **última tela da criação de personagem** (a de **Nome:** e **Mascote:**) surgem as linhas
     **"Gênero:"** e **"Pronomes:"**. Selecione a linha e escolha na janela "Escolher Gênero" / "Escolher Conjunto de Pronomes".
     Os nomes dos gêneros podem aparecer em inglês (female, male, nonspecific...), pois o `Genders.xml` não é traduzível.
  5. Já no jogo, dá para trocar os pronomes na **ficha do personagem** (tecla **P** na tela de atributos).
  6. **Depois de terminar os testes, desabilite o mini-mod** em Mods.


**Resultado do passo 0 — ✅ aprovado**
- Sem tela de erro; mod com "# SCRIPTS" e "# PATCHES DO HARMONY". `Player.log`: tradutor carregado
  (`Loaded translator provider ... TranslatorPortuguese pt-BR`), nenhuma exceção.
- ⚠️ 3 avisos de compilação: `GameObject.GetVerb` obsoleto em `PortugueseTokenPatches.cs` (funciona; trocar pelo replacer
  `=object.verb:...=` numa próxima rodada).
- ⚠️ Jogo atualizado para **2.0.213.20** (a varredura foi na .19): conferir se há strings novas no `ExampleLanguage`.
- ❌ Inglês na interface (corrigir): título **"OPTIONS"** da tela de opções; tela de **Mods**: "Version", "Size",
  "Location", "Tags", **"[Esc] Back"**, **"[r] Save and Reload"**, **"[u] Undo"**.

---

## 1. Criação de personagem (10 min)

Comece **Novo Jogo → Mutante → Personalizar**.

- [x] **Tela de mutações:** os nomes abaixo devem estar em português:
  - [x] Chifres [V], Bico [V], Garras Escavadoras [V]
  - [x] Ferrão (Veneno Desnorteante / Paralisante / Tóxico)
  - [x] Geração de Gás Corrosivo, Geração de Gás Sonífero
  - [x] Descrição de **Chifres**: "Chifres despontam da sua cabeça" e "Chifres são uma arma natural..." (sem "jut"/"are")
- [x] Apertar **[V]** em Chifres: variantes em português (chifre, elmo ósseo, galhada, chifre espiral).
- [x] **Escolha de gênero/pronomes** (com o mini-mod do passo 0 ligado; última tela, linhas "Gênero:" e "Pronomes:"):
  escolher gênero **female** e Pronomes `<do gênero>` → personagem feminina (usada no passo 4).
  Para o teste neutro: gênero **nonspecific** ("não especificado") ou Pronomes **elu/delu**.
  Se as linhas não aparecerem, o mini-mod não está ativo: refazer o passo 0 e reiniciar.
- [x] **Local inicial:** os cartões mostram **"colinas / vila"** (local em destaque na 1ª linha) e a barra de cima mostra "colinas", não "vila das".

**Com o DLC Diaspora** (opcional, mais 5 min): Novo Jogo → **Planta Mutante → Trepadeira Mutante**:
- [x] Vocações humanoides em português (**Arconauta**, Pistoleiro, Saqueador... e "Alastradora"/"Traidora" para a trepadeira).
- [x] Na origem "ermos": linha "**+200 de reputação com** ..." (o nome da facção ainda pode estar em inglês). (Player.log 2026-12-11: "+200 de reputação com the Consortium of Phyta.")
- [x] Barra de habilidades no jogo: **Enraizar** e **Banhar-se ao Sol** (antes: "Take Root", "Bask").


**Resultado do passo 1 (1ª rodada) — ⚠️ aprovado com correções**
- ✅ Nomes de mutações e variantes (Chifres/Chifre/Elmo Ósseo/Galhada/Chifre Espiral, Bico, Ferrões, Gerações de Gás,
  Garras/Garras Escavadoras, incompatibilidade "Garras é incompatível com Garras Escavadoras"), vocações (Arconauta,
  Pistoleiro...), barra de navegação e local de origem (Joppa). Chegada em Joppa e registro em português.
- ❌→🔧 Descrição dos Chifres mostrava `=horns.isPlural:...=` cru e "A/An chifre": na criação o chifre não é objeto ainda.
  Corrigido com `=horns.verb:desponta=`/`=horns.verb:é=` + patch de plural para esse caso (`GenderedNounVerbPatch`).
- ❌→🔧 "rounds" (Duração/Recarga): faltava `Templates.xml` (unidade padrão) → criado com "rodada".
- ❌→🔧 Janela "Choose variant" → patch de títulos de `Popup.PickOption` ("Escolher variante").
- ❌→🔧 Informações do genótipo redefinidas pelo Diaspora ("Mutations + 12 mutation points", "Balanced attribute
  progression", "Hands make it easy to wield guns" + 3) → traduzidas.
- ⏳ Nomes de facção (birds, antelopes, goatfolk, mysterious strangers) → Etapa 6. "chrome revolver" → Etapa 3.
- ℹ️ **Não há escolha de gênero/pronomes**: o jogo vem com `EnableSelection="false"`. Para testar, instalei o mini-mod
  **"[Teste] Escolha de gênero e pronomes"** (fonte em `tools/mod_teste_pronomes/`): habilite-o em **Mods** e reinicie;
  a opção aparece em **Personalizar**. Desligue-o depois dos testes.
- **Reteste** (após reiniciar o jogo): descrição de Chifres e variantes, "rodadas", título "Escolher variante",
  informações do genótipo, e criação com gênero **feminino**.

**Reteste do passo 1 (3ª rodada, jogo reiniciado, commit `05cb04d`) — ✅ aprovado**
- Mutações: Elmo Ósseo / Chifre Espiral "… desponta da sua cabeça", "Chifradas podem causar sangramento", janela
  **"Escolher variante"** (Chifres, Chifre, Elmo Ósseo, Galhada, Chifre Espiral); gases "Libera gás por 3 **rodadas**",
  "Recarga: 40 **rodadas**".
- Personagem **neutra** (Jaspesewood, Trepadeira): barra "**Satisfeite** Tumescente", olhar a si "**Perfeite**",
  habilidades "**Enraizar**" e "**Banhar-se ao Sol**". Mascote Gloaming (*they*): descrição com "**elu**" e "seu".
- ⏳ "+100 de reputação com antelopes e goatfolk" (facções, Etapa 6); "acesa torch" (item, Etapa 3 + ordem do adjetivo).
- ❌→🔧 Ao olhar (L): atitude ("Amistoso", "Neutro"), dificuldade ("Mediano") e reputação ("Amado/Admirado/
  Malvisto/Odiado por ...") ficavam no masculino (ex.: Warden Yrame, feminina: "Perfeita" certo, mas "Neutro",
  "Malvisto"). Corrigido em `PortugueseStatusPatches.cs` (`FeelingDifficultyPatch`, `GivesRepDescriptionPatch`).
  Reteste após reiniciar: Yrame → "Neutra", "Amada/Admirada/Odiada/Malvista por"; personagem neutra → "Amistose".

**Resultado do reteste do passo 1 / início do passo 2 (2ª rodada, print da chegada em Joppa) — ⚠️ correção no motor**
- ✅ Registro de chegada em português (Joppa, Alvorada da Colheita, "Você parte rumo às cavernas de Qud", introdução).
- ❌→🔧 **"You pet NaN-N/A."** — não está na tabela de strings: o jogo monta a frase com `XDidYToZ(ator, "pet", alvo)`.
  Essa família (`DidX`, `DidXToY`, `XDidY`, `XDidYToZ`, `WDidXToYWithZ`) gera ~500 mensagens com o verbo em inglês,
  inclusive a morte (`DidX("die")` → "X dies!"). Criado o motor `PortugueseDidXPatches.cs` + tabela
  `Base/Strings.DidX.xml` (contexto `DidX`, ~300 frases; 393 das 449 chamadas de texto fixo cobertas).
  Esperado agora: "**Você acaricia** NaN-N/A.", "**O snapjaw morre!**", "**Você pega** ...".
- ⏳ "NaN-N/A rattles in awe." → tag `PetResponse` do mascote (PetsPack1) → Etapa 3 (aceita tokens `=verb:...=`).
- ⏳ "watervine farmer and Mechanimist convert", "chrome revolver" → Etapa 3; "Six Day Stilt" → Etapa 6.
- ℹ️ "Satisfeito" (fome) segue no masculino: rótulo de status ainda sem concordância (ver HANDOFF, pendências).
- **Reteste:** acariciar o mascote (ação "Acariciar" no menu do mascote) e matar algo; no `Player.log`, procurar
  `Context="DidX"` para ver frases montadas que ainda faltam na tabela.

**Criação Diaspora (Animal/Planta Mutante) — ❌→🔧 quebrada pelo mod (2026-12-11)**
- Com o mod: vocações de planta repetidas (Planta de Vaso Fugitiva / Planta Selvagem duas vezes) com **quadrados brancos**
  no lugar do ícone; vocações humanoides misturadas na mesma tela com ícone de humano; "Humanoid Callings" em inglês.
- **Referência vanilla (mod desligado, prints do usuário):** a tela "escolha a vocação" mostra só **3 opções** com ícone da
  espécie — Mascote Fugitivo / Animal Selvagem (ou Planta de Vaso Fugitiva / Planta Selvagem) + **Vocações Humanoides**.
  Escolhendo Vocações Humanoides, abre a lista humanoide com ícones da espécie (gato, flor...) e, no fim, a opção de voltar
  (**Vocações Animais** / **Vocações Vegetais**). Plantas: em seguida vem a tela **Locomoção** (Bolsas de Gás, Raízes Móveis,
  Vaso com Rodas). Nomes próprios por espécie: Flor → Flor-de-Guarda (Wallflower), Mercador de Orvalho (Dew Merchant).
- Causa: `DLC_Diaspora/Genotypes.xml` declarava `<subtypes>` (arquivo de idioma é lido como dado e duplicava os blocos).
  Correção: blocos removidos + `PortugueseChargenPatches.cs` traduz os nomes depois da carga.
- **Reteste:** Novo Jogo → Animal Mutante → Gato e Planta Mutante → Flor: comparar com a referência acima (ícones, 3 opções,
  nomes em português, tela de Locomoção nas plantas).
- ✅ **Reteste aprovado (Trepadeira Mutante → Vocações Humanoides):** ícones de trepadeira, nomes próprios da espécie
  (**Alastradora**, **Traidora**), demais vocações traduzidas, opção de voltar **"Vocações Vegetais"** e etapa **Locomoção**
  na barra.
- ✅ **Reteste aprovado (Gato Mutante → Vocações Humanoides):** ícones de gato, vocações traduzidas e opção de voltar
  **"Vocações Animais"**. Criação do Diaspora corrigida.

**Escolha de gênero e pronomes (mini-mod ligado) — ❌→🔧**
- ✅ As linhas "Gênero:" / "Pronomes:" aparecem em Personalizar; títulos "Escolher Gênero" / "Escolher Conjunto de Pronomes".
- ❌→🔧 Opções em inglês: gêneros (nonspecific, neuterperson, male, female, collective, males, females) e conjuntos
  ("she/her/her/hers/herself/woman/girl/..."); nos neopronomes, termos em inglês ("elu/.../si mesme/human/child/friend/
  child/sib/progenitor"). Corrigido: `PortuguesePronounLabels.cs` (só o texto exibido; o nome interno é chave) e
  termos de tratamento no `PronounSets.xml` (pessoa/criança/amigue/filhe/irmane/progenitore — também valem nos diálogos).
- **Reteste:** abrir as duas janelas; esperado "feminino (ela)", "não especificado (elu)"... e
  "ela/dela/si mesma/mulher/menina/amiga/filha/irmã/mãe"; a linha "Gênero:" mostra o rótulo em português.
- ✅ Decisão do usuário: o conjunto **ilu** passa a usar o reflexivo "**si mesme**" (antes "si mesmu"), como elu e el.

**Passo 2 (Trepadeira Mutante feminina, Joppa) — ⚠️**
- ✅ Motor DidX no jogo: "**Você acaricia sappy Man Opener.**"; "Você passa por...", "Você vadeia uma poça de...",
  "O watervine farmer colhe um vinewafer.", "Você descobre a localização de Kinip.", "É você." (olhar a si mesma),
  hora do dia "Sol de Sal Crescente".
- ❌→🔧 Barra de habilidades: "**Bask**" (mutação Photosynthesis do Diaspora passa o nome fixo no código) → patch
  `AbilityNamePatch` (nome procurado na tabela sem contexto). Vale para **personagens novos**.
- ❌→🔧 Barra de status: "**Satisfeito**" com personagem feminina → `SustenanceLabelPatch` (Satisfeita/Satisfeite,
  Sedenta, Faminta...). Esperado já no save atual.
- ❌→🔧 Nível de ferimento ao olhar (L): "Perfeito" para personagem feminina → `WoundLevelPatch` (Perfeita/Perfeite,
  Ferida, Machucada, Danificada...), conforme quem é olhado. **Os patches C# só valem depois de reiniciar o jogo.**
- ❌→🔧 Livro: "[←] Prev Page / Next Page / Close Book" → "Página Anterior / Próxima Página / Fechar Livro".
- ⏳ Etapa 3: "sappy clone of ...", nomes de itens/criaturas/móveis, descrição do vaso, "Sappy Man Opener gives você a
  playful shove." (tag `PetResponse` do mascote), "gravado vase" (ordem adjetivo+nome, pendência do motor de nomes).
- ⏳ Etapa 5: diálogos ("Let's trade. [begin trade]", "Don't want trouble.", "*Man Opener ducks her head...*"), livro
  "Good Things Don't Last", diário ("You note the location of ... section of your journal", contexto JournalMapNote),
  missões ("You have received a new quest, X!" e "You note this piece of information..." — **fixos no código**:
  `Quest.cs` e `JournalSultanNote/VillageNote/Observation.cs`, vão precisar de patch C#).
- ℹ️ Os patches C# desta rodada não apareceram porque o jogo foi aberto às 17:31 e eles foram instalados às 17:45:
  **reiniciar o jogo** para ver "Satisfeita"/"Faminta", "Perfeita" e "Banhar-se ao Sol" (personagem novo).
- ✅ Gênero de NPC funcionando: animais herdam `RandomGender="male,female"` (cada indivíduo sorteia) → "**A** weeater",
  "**A** glowcrow" / "**O** glowcrow"; clone de personagem feminina → "**A** clone"; descrição da Man Opener (texto
  da Etapa 3) já com "**ela**". Bom teste de pronome sem diálogos: olhar (L) NPCs e mascotes.
- ❌→🔧 DidX ausentes no `Player.log`: "begin bleeding", "stop bleeding", "are agarrado por..." → adicionados.
- ❌ **Mensagens fixas no código** (3ª categoria, ~500): o código cola pedaços em inglês e manda direto ao registro,
  sem tabela e sem DidX — "You don't penetrate X's armor with...", "You hit X with Y (x1) for N damage!",
  "X begins flying", "X's shot goes wild!", "Engagement style: aggressive". Precisa de motor próprio (ver HANDOFF).
  Mais exemplos (nível 2, deserto): "Your companion, a clone of X, died. She was accidentally killed by você."
  (`GameObject.cs`), "Man Opener slips on the slime!", "A central lobe sprouts from your body!", barra de mira
  "Space-select | unlock (F1) | Fire Missile Weapon" (`MissileWeapon.cs`).
- ✅ Subir de nível: "Você subiu de nível! Agora está no nível 2!", "Você ganha 7 de Pontos de Vida / 50 de Pontos de
  Perícia / 1 de Ponto de Mutação", "Você começa a produzir um novo broto!", "Disparar Laser (4 cargas)", "Pós-Sol".
- ⚠️ `MODERROR [Diaspora] NullReferenceException em HistoryKit.HistoricSpice.Init` ao gerar o mundo: vem do
  HistorySpice do próprio DLC (o mod não tem HistorySpice); conferir com o mod desligado se também ocorre.
- ⏳ Etapa 6: gravação histórica do vaso ("While traveling through Kinip..."), "Stained Lure Khothridukhtgift".

---

**Motor de mensagens fixas (2026-12-11, antes do passo 3)** — `PortugueseFixedMessages.cs` + `Strings.Fixas.*.xml`
(~575 padrões: 4 lotes gerados do código + `Manual.xml`). Simulado com frases reais dos prints: "Você não penetra a
armadura de Man Opener com o torch.", "Os glowcrows começam a voar.", "Você acerta ... (x3) com ..., causando 12 de dano!",
"O snapjaw hunter dispara a esmo!", "Membro do seu grupo, ..., morreu, vítima acidental de você.". Também: barra de mira
("selecionar | travar", "Disparar Arma à Distância", modos de tiro), "Estilo de combate: agressivo", e "e **para de** se
mover" (antes "deixa de seguir se mover"). **Reteste no passo 3** (combate); no `Player.log`, procurar
`Context="Mensagem Fixa"` para frases inglesas ainda sem padrão.
- ✅ Decisão do usuário: "missile weapon" → **arma à distância** (18 trocas em 9 arquivos; glossário atualizado).
- ⚠️ Decisões de termo pendentes (usuário): "Death From Above" (perícia nova, sem tradução no mod) → provisório "Morte Vinda de Cima";
  "glitch" → "começa a falhar"; "life drain" → "dreno de vida".

## 2. Primeiros passos e registro de mensagens (10 min)

- [x] **Autoexplorar** (tecla de explorar): mensagens "**Você passa por** ..." (o objeto ainda em inglês é esperado).
- [x] Quando aparecer uma criatura: "**Você vê** ... **a leste/ao norte** ... e para de explorar" — direção em português.
- [x] Ouvir/perceber algo à distância: "**do norte**", "**de cima**" etc. (nada de "to the north"/"from above"). (2026-12-12: "do sudoeste" em projéteis; ❌→🔧 "flinches out of the way of ..." e "whiz past" → "se esquiva de ..., que vem do sudoeste", "passa zunindo, vindo do sudoeste"; ✅ "Você entra em disparada!", "nos seus espinhos", "Os espinhos sofrem uma rachadura.")
- [x] **Contrações:** em nenhuma mensagem deve aparecer "**de o**", "**em a**", "**a o**" — devem sair "do", "na", "ao", "à".
- [x] Barra de status (topo): data "**23º de Kisu Ux**" (o "º" pode parecer "°" pela fonte — está certo).

---

## 3. Combate — verbos e plural (10 min)

Lute com um **grupo** (snapjaws perto de Joppa são ideais) e depois com uma criatura sozinha.

- [x] Singular: "**O snapjaw sofre** X de dano..." (não "sofres"). (2026-12-11: "A matron weeater sofre 5 de dano do golpe de escudo!")
- [x] Plural/grupo ou "conjoined": "**Os ... sofrem** X de dano" (não "sofre"). (2026-12-12: "Os furs sofrem uma rachadura.")
- [x] Você: "**Você sofre** X de dano..." (não "Você take"). (2026-12-12: ❌→🔧 "You take 2 damage from bleeding." → padrão "sofre X de dano do sangramento"; também
  "Cai no chão: bronze battle axe **de você**" → "O seu bronze battle axe cai no chão." — conversor "de você" agora aceita
  nomes de até 4 palavras. ✅ "Você desliga/liga Carnear Cadáveres", "Você começa a sangrar!", "Você decepa um dos
  próprios membros". ⏳ partes do corpo: "(right hand)", "Shwuyuroomir's right hand".) Reteste: ✅ "Você sofre 1 de dano do sangramento."; ❌→🔧 "O bronze battle axe de você
  cai no chão" (a cor de "{{w|bronze}}" impedia a troca) → palavras coloridas contam no conversor "de você". Reteste:
  ✅ "O seu bronze battle axe cai no chão."; ✅ plural: "Os furs sofrem uma rachadura."; ❌→🔧 "The zealot yells 'Cast
  down your artifacts!...'" (falas fixas do zelote, `SixDayZealot.cs`) → "O zelote grita '...'".
  Reteste (personagem masculino "Shwuyuroomir"): ✅ falas do zelote no registro; ✅ tela de morte "Você foi abatido por
  ..."; ✅ "desfere uma rajada de golpes!", "Você toma um gole de água fresca de seu waterskin.", "Está sem right hand.".
  ❌→🔧 balões do zelote no mapa ("Piety compels you...") → tabela `Texto Flutuante`; ❌→🔧 "Você começa em disparada!" /
  "Você para em disparada." → "Você entra em disparada!" / "Você deixa de estar em disparada.". ⏳ Etapa 3: "a acesa
  torch", "zealot of the Six Day Stilt", "fist", "scrap saw", "bloody" (efeito de líquido).
- [x] Morte de inimigo: "**... morre!**" / plural "**... morrem!**".
- [x] Erros/esquivas: nenhuma frase com "misses", "dodges", "you" em inglês. (2026-12-12, grupo de amebas: "O giant amoeba erra o golpe em você com o ...! [4 vs. 9]", "acerta você em cheio (x2)", "Você não penetra a armadura do giant amoeba com o staff.", "Você fica estonteada.", flutuante "*acerto crítico*")
- [x] **Subir de nível:** "**Você subiu de nível!** Agora você está no nível 2!" (ou equivalente) e "**Você ganha** 1 Ponto de Vida" (antes: "Você gain").
- [ ] "**níveis**" escrito corretamente onde houver plural (antes saía "nívéis"). (2026-12-12, ficha → Atributos e Poderes: ✅ janela de nível de mutação traduzida
  linha a linha — "Este nível:", "Próximo nível:", "* O nível base é 1.", "+ O nível desta característica aumenta em 4
  devido ao avanço.", "Aumentar o nível de Clonagem em 1 custa 1 ponto de mutação.", "Deseja aumentar o nível?",
  "Você ainda não pode avançar esse nível."; ❌→🔧 "- This mutação's rank is capped at 3 due to your level." e demais
  motivos de `BaseMutation.cs`; ❌→🔧 painel da direita: "[Physical Mutation]" (atributo `DisplayType` das categorias,
  faltava no `Mutations.xml`) → "[Mutação Física]", "RANK 3/10" → "NÍVEL 3/10", "This rank:"/"Next rank:" nos detalhes.
  ✅ (conferido 2026-12-12: "ATRIBUTOS SECUNDÁRIOS", "RESISTÊNCIAS", "[Mutação Física]", "NÍVEL 1/10", "Este nível:" /
  "Próximo nível:" no painel, "40 rodadas") Títulos fixos da tela (vêm do layout, não do código): "SECONDARY ATTRIBUTES", "RESISTANCES" → patch em
  `UITextSkin.Apply` + tabela `Rótulo de Tela` (Strings.Efeitos.xml) — conferir; novos títulos fixos de outras telas
  entram só com uma linha na tabela (texto exato); "[wading]"/"wet" junto ao nome: Etapa 3.)
- [x] Chance em porcentagem: "**há 25% de chance**" (sem "um 25%"). (Visto na janela de Regeneração: "20% de chance por rodada de regenerar um membro perdido"; `=x.a.number=` corrigido em 2026-12-11.)

---

## 4. Concordância de gênero — personagem feminina (10 min)

Com a personagem **feminina** do passo 1:

- [x] Ficar com fome/sede (esperar/descansar bastante): "**Você está faminta**" (não "faminto"). (2026-12-12, personagem masculino: "Você está faminto! Você agirá mais devagar até comer de novo.", barra "Faminto"/"Esfomeado"; feminino já visto em "Satisfeita", "estonteada", "presa".)
- [x] ~~Usar **Disparada** (sprint) até cansar: "**exausta**".~~ **Item errado:** a Disparada não causa exaustão; no
  código, o efeito Exausto só vem da mutação **Desintegração** (verificado em 2026-12-12). A mensagem já concordava
  ("Você está exaust=player.gen=!"); o texto flutuante "*exausto*" e ~30 rótulos de efeito vindos da tabela do jogo
  ("faminto", "estonteado", "cego", "congelado"...) eram fixos no masculino → 🔧 entradas com `{g:o:a:e}` nas tabelas
  `Efeito`/`Texto Flutuante` (`Strings.Efeitos.xml`). Conferir com personagem feminina: barra "faminta, estonteada".
- [x] Ser congelada/presa (se acontecer): "**congelada**", "**presa**". (2026-12-11: texto flutuante "*presa*", "Você fica estonteada.")
- [ ] Habilidade que mire em si mesma, se tiver (ex.: Proselitizar/Dominação em si): "**si mesma**".
- [x] **Morrer** de propósito (fogo é bom: "cozida viva"): tela de morte e mensagem final no feminino. (2026-12-12: "Você foi abatido por bloody Stephekunah Jehokenah, Chrome-Tauted." — masculino; motor concorda pelo gênero.)
- [x] **Nenhum** texto deve mostrar algo cru como `=player.gen:o:a:e=` ou `=subject.gen...=`. **Se aparecer, print imediato** (nenhum visto em 2026-12-11/12; indica um campo que o jogo não processa).

Opcional: repetir alguns itens com personagem de **pronome neutro** (se disponível) → esperar "faminte", "exauste", "si mesme".

---

## 5. Pronomes e NPCs (10–15 min)

Levantamento feito nos arquivos do jogo (`Creatures.xml`, pets do DLC) + wiki. Pronome esperado em português entre parênteses.

**Acessíveis logo no início**
- [x] **Joppa — lavradores de vinha-d'água** (*watervine farmers*): o gênero deles é sorteado e pode incluir "they"
  ou **neopronomes gerados pelo jogo**. Olhe (**L**) vários e leia a descrição/mensagens. Esperado: ele/ela/**elu**.
  Pronomes inventados pelo jogo agora viram **elu/delu**; se aparecer algum pronome estranho em inglês (ex.: "fae", "vae"), **print**.
- [x] **Grit Gate** (enclave dos Barathrumitas, a nordeste de Joppa; missão principal logo depois de Joppa):
  - [x] **Neek** — *they* (**elu/delu**) (2026-12-12, chamada por desejo Ctrl+W: "Neutre, Impossível"; descrição "Occasionally elu beam a grin...")
  - [ ] **Shem -1** — robô chromeling, *they* (**elu/delu**)
  - [ ] **Euclid** — planta na sala de estudos de Barathrum, *it* (**ele**)
  - [ ] Demais Barathrumitas: gênero sorteado (podem ter "they"/neopronome)
- [x] **Mascotes** (DLC *Pets of Harvest Dawn*; escolha em "Escolher Mascote" na criação). Pronomes conforme os arquivos do jogo:

  | Pronome no jogo | Mascotes | Esperado em PT |
  | :--- | :--- | :--- |
  | xe/xem/xyr | **Frondzie** | ilu / dilu |
  | *they* | **Ercolano**, **Gloaming**, **Herman**, **Moldfella** | elu / delu |
  | *it* | important fish, Lorent Epsome | ele/ela (gênero da palavra) |
  | sorteado | Snakelite | varia |
  | masculino | Esbear, Hylaeus, Iopinax the Younger, Lyy, Uthabatafah | ele |
  | feminino | **Man Opener** | ela |
  | padrão da criatura | E-Ros, Ebenshabat, either / or, NaN-N/A | varia |

  Melhores para testar: **Frondzie**, **Ercolano** ou **Moldfella**, e **Man Opener**. Olhe o mascote (**L**) e veja as
  mensagens de ações dele ("ilu ataca", "elu segue você"...).

**Resultado (2026-12-12, três personagens: feminina "Golisprig", plural "Moshwuroshur", e anteriores)**
- ✅ **Moldfella** (they → elu): "Amistose, Mediane", "Perfeite"; Man Opener (ela). Lavradores de Joppa: em dois saves
  nenhum com neopronome — normal (o jogo vem com `EnableGeneration="false"`; eles saem com os gêneros comuns). O caso
  neutro está coberto pelo Moldfella e pelo jogador com pronomes neutros/plurais.
- ✅ Personagem feminina: "Murcha Saciada", "Você murchou!", "Satisfeita Saciada"; metabolizar refeição ("+1 Força ...
  +3 Resistência a Ácido"); "Você toma um gole de água fresca de seu recycling suit".
- ❌→🔧 Barra "EFEITOS ATIVOS: **murcho**" (feminina) → "murcha" (concordância).
- ❌→🔧 Personagem com pronome **plural**: "**Vocês acaricia** Moldfella." → verbo no plural para o jogador com o
  conjunto plural ("Vocês acariciam").
- ❌→🔧 Lápide e resumo do jogo: "You were killed by um waydroid." (lidos direto de `Game.DeathReason`) → mesmo tradutor
  da tela de morte. ⏳ Cronologia ("You journeyed to Grit Gate.", "On the 28º of ..., you were killed by ...") e
  "Mensagens Finais": diário/conquistas — Etapa 5.
- ❌→🔧 Dano com origem: "You take 2 damage pela descarga elétrica de o waydroid's!", "takes 5 damage from your
  explosion!", "Um seed hits you (x2) do nordeste for 4 damage!", "slips on the slime!", "You regain your bearings.",
  "Spacetime gurgles in the local region." → padrões novos.
- ❌→🔧 "**Talk** | [Selecione uma direção]" e os outros 14 rótulos de escolha de direção (Abrir, Usar, Empurrar...).
- ⏳ Etapa 3: "Moldfella pets you." (resposta do mascote), descrição do Moldfella ("Seu cap droops..."), "moldy knob",
  "Expose Berries" (habilidade do Diaspora, conferir). Etapa 5: diálogo do Moldfella.

**Um pouco mais adiante (opcional, nível ~8–20)**
- [ ] **Bey Lah** (vila dos hindren, missão opcional *Kith and Kin*): hindren têm gênero sorteado entre fêmea, macho e
  **hartind** (**elu**); **Lulihart**, pária hindren, é *hartind*. Termos: "gamo", "minha corça", "filhote".
- [ ] **Mecanimistas** (Six Day Stilt) e **Buscadores da Senda sem Vista**: gênero/pronome sorteado, incluindo gerados.

**Só no meio/fim do jogo (não precisa testar agora):** mopango (*elverson* → **ile**), Asphodel, Sixshrew e Santalalotze
(*xe* → **ilu**), Haddas, Pax Klanq, Une, Rainwater (*they* → **elu**), Ehalcodon (*qe/qem/qyr* → **elu**),
Oboroqoru (divino → **Ele/Dele**, com maiúscula).

**O que observar:** descrição ao olhar (L), mensagens de combate/ações do NPC ("**elu** ataca", "**delu**"),
concordância ("ferid**e**") e termos de tratamento ("amigu**e**", "irman**e**") nos diálogos que já estiverem traduzidos.

---

## 6. Interface (5 min)

- [x] **Inventário:** categorias em português (Armas Corpo a Corpo, Munição, Comida, Tônicos...). (Visto: "Recipientes de Água", "Armas à Distância".)
- [x] Ações de item: "**seu/sua** + item" concordando (ex.: "sua adaga", "seus espinhos"). (Visto: "nos seus espinhos", "O seu bronze battle axe".)
- [x] Ficha do personagem: abas e textos de habilidades/mutações em português. (2026-12-12: Atributos e Poderes, painel de mutação.)
- [ ] Gerenciador de habilidades: nomes e estados (Ligada/Desligada, recarga em "rodadas").
- [x] Campo de busca: "**<buscar>**".
- [ ] Carregar zona nova: barra inferior "**Construindo zona...**".

---

## 7. O que me enviar depois

1. **Prints** de tudo que falhou, com o número do passo (ex.: "3 — plural").
2. O arquivo **Player.log** (ou as linhas com "string table" / "TraducaoPTBR" / "Exception"):
   `C:\Users\SEU_USUARIO\AppData\LocalLow\Freehold Games\CavesOfQud\Player.log`
   (copie o arquivo para a pasta do projeto ou cole as partes com erro aqui).
3. Qualquer frase em português que soou estranha, mesmo que "funcione".

---

## 8. Etapa 5 — Campanha, Diálogos e Missões

**Rodada 1 — Joppa, Missões e Ritual da Água (2026-12-16, 8 prints + `Player.log`) — ✅ maioria aprovada, 6 ajustes aplicados**
- ✅ Chegada em Joppa, diálogo do Mehmet (voz e opções), Ritual da Água com concordância neutra/feminina (`irmane de água`, `irmã de água`, `[encerrar o ritual da água]`), recebimento/conclusão de missões do Argyve no registro, loja do Tam (categorias, itens, tônicos, células de energia).
- ✅ **`PortugueseQuestLoaderPatch` validado no jogo:** etapa `Retorne a Argyve` concedeu os **75 XP** corretamente (`NV: 1 Exp: 75 / 220`); zero `patch ... ignorado` e zero erros de C#/XML no `Player.log`.
- ❌→🔧 **Etapa 4 (`Strings.Etapa4.Parte3.xml`):** grito do zelote de Joppa trazia `"no Sacred Well"` → corrigido para `"no Poço Sagrado"`.
- ❌→🔧 **Etapa 5 / Motor (`PortugueseConversationPatches.cs`):** bloco hardcoded de reputação do Ritual da Água (`Your reputation with ... is ...`, `... can award an additional ... reputation.`) e tags hardcoded de escolha (`[-50 reputation]`, `[begin water ritual; ...]`, `[Accept Quest]`, `[Fight]`, `[Give Books]`, `[Liked by ...]`, etc.) → traduzidos via `WaterRitualDisplayTextPatch` + `ConversationChoiceTagForPatch`/`TryPatch` (+ chave `Converstaion AddSlynthCandidate Tag` em `Strings.Etapa5.UIeDiario.xml`).
- ❌→🔧 **Etapa 4/5 (`PortugueseMessagePatches.cs`):** `"na seção Locations > Povoados do seu diário"` (`JournalScreen.STR_LOCATIONS` fixo em C#) → substituído `"{{W|Locations > "` por `"{{W|Locais > "`.
- ❌→🔧 **Etapa 4/5 (`Strings.Fixas.Parte4.xml`):** popup de conclusão de etapa saía `"You have finished the step, Retorne a Argyve, of the quest Traga uma Quinquilharia para Argyve!\nVocê ganha 75 XP!"` porque o padrão guloso `*&#10;You gain {{C|*}} XP!` capturava a 1ª linha sem traduzi-la → trocado para `You gain {{C|*}} XP!` (1 linha), permitindo a tradução linha a linha de ambas as frases.
- ❌→🔧 **Etapa 3/5 / Motor (`PortugueseConversationPatches.cs`):** `=player.apparentSpecies=` / `=x.species=` saía em inglês (`"human amigue"`) → `SpeciesTokenPatch` traduz todas as 99 espécies do jogo + *Diaspora*, com concordância para `human` (`humano/humana/humane`). Alinhado também `dromade` → `dromad` na fala do Tam (`Strings.Conversations.Joppa.xml`).
- ❌→🔧 **Etapa 2/4 (`Strings.Etapa4.Parte6.xml`):** `"66/330 lbs."` na tela de comércio → unificado para `"lb"`.
- ⏳ **Etapa 6 (esperado em inglês por enquanto):** nomes de facções (`the Fellowship of Wardens`, `the Girsh`, `the villagers of Joppa/Shammu/Sutum`) e adjetivo procedural de local (`Pomar de maçãs-estrela remote`).
- ⏳ **Lote 4 (Etapa 5):** 3 misses no `Player.log` de `Conversation Neelahind.*` e `IQuestKithAndKin.*` (pertencem ao Lote 4 — Bey Lah).

**Rodada 2 — DLC *Diaspora* após atualização `2.0.213.26` (2026-12-18, 1 print) — ❌→🔧 traduzido**
- ❌→🔧 **Etapa 1/2/3 (`DLC_Diaspora`, novidade da `2.0.213.26`):** o jogo atualizou de `2.0.213.23` para `2.0.213.26` e adicionou o genótipo **`Mutated Spider`** (em inglês na tela *Escolher Linhagem Animal*). Também na mesma atualização entraram a mutação **`Fangs`** (e habilidade `Envenom` + 3 variantes de veneno), 6 personagens prontos do *Diaspora*, `Digging Maw` / `Digging Claw`, a descrição ampliada de camuflagem do camaleão e a troca de `and` por `&&` em `Categories.xml`.
  - Traduzido em `DLC_Diaspora/Genotypes.xml` (**Aranha Mutante**, sem `<subtypes>`), `BodyObjects.xml` (`BodyMutatedSpider` → **Aranha**), `Strings.DiasporaChargen.xml` (6 linhas de descrição da Aranha Mutante, `&&` em `Categories.xml`, `webwalking` → `sobre teias`, e 5 strings de `Fangs`/`Envenom`), `Mutations.xml` (**Presas**), `Items.MutationEquipment.xml` (`presas` + 3 variantes), `ActivatedAbilities.xml` (**Envenenar** + atualização de `CommandMutatedChameleonCamo`), `Items.xml` (**bocarra escavadora** / **garra escavadora**) e `EmbarkModules.xml` (6 prontos: *Ondina*, *Urso em Dobro*, *Slinx*, *Corvo-de-Fumaça*, *Trepadeira Cospe-Semente*, *Velho Estouro*).
  - ℹ️ *Besouro Mutante* não apareceu na lista porque `MutatedBeetle.xml` está marcado com `Hidden="true"` no DLC original.

---

### ▶ Bateria de testes final — Etapa 5 completa + *Diaspora* `2.0.213.26` + Sistema Elu (2026-12-21)

> **Antes de começar:** feche o jogo por completo e abra de novo (os 125 arquivos já foram instalados via `deploy_mod.ps1`).
> Dica: ative `OptionDebugStringTableMisses` nas opções de depuração para o `Player.log` registrar qualquer texto perdido.
> Ainda **é esperado** em inglês (Etapa 6): nomes de facções (`the Fellowship of Wardens`, `the villagers of ...`, `the Girsh`), segredos da tela de Reputação, textos procedurais de santuários/sultões/vilas aleatórias e livros gerados por Markov (`Corpus/`).

#### Bloco A — Manual, Criação de Personagem (*Diaspora* `2.0.213.26`) e Pronomes (5 min)
- [x] **Manual do Jogo** (Menu Principal → *Ajuda* ou `F1` em jogo): **100% aprovado!** Cabeçalho `AJUDA`, todos os 12 títulos no índice lateral em PT-BR (`Guia Rápido`, `Atributos`, `Perícias`, `Mutações e Defeitos`, `Artefatos`, `Tônicos`, `Armas e Armaduras`, `Combate`, `Testes de Resistência`, `Custos de Ação`, `Créditos`, `Licenças de Código Aberto`) e corpo com atalhos `~Cmd...` validados!
- [x] **Aranha Mutante (*Diaspora*):** aprovada na Rodada 3 (`Presas (Veneno Desnorteante)`, `Envenenar`, `Fiandeiras`, descrição completa). *(Opcional: dar uma olhada nos 6 prontos do Diaspora.)*
- [x] **Sistema Elu (revisão 2026-12-17):** aprovado na Rodada 3 (`não especificade (ê/elu/e)`, lista de pronomes limpa, `i/ilo/i` em ação).

#### Bloco B — Joppa, Palafita, Missões e Ritual da Água
- [x] **Zelote / Convertida em Joppa:** grito da convertida aprovado.
- [x] **Ritual da Água (Mehmet):** aprovado na Rodada 3 (`água-irmani` ↔ `água-irmão`, tags, reputação).
- [x] **Missões e Diário (`Locais`):** popup do Argyve, Rocha Vermelha e direções em parasangas aprovados.
- [x] **Comércio (Tam) e peso `lb`:** aprovados na Rodada 4 (`196/390 lb`, `Peso: 18 lb`, categorias em `lb`).
- [ ] **Palafita dos Seis Dias (já que você está lá!):** falar com **Sheba Hagadias** (Bibliotecária Mecanimista), **Papai Escavador / mercadores** ou **Escoteiro** para validar os diálogos do Lote 3 em jogo real.

#### Bloco C — DLC *Pets of Harvest Dawn* (Livros + Conversas — 10 min)
- [x] **Livros de história dos mascotes:** *Material Promocional* (Snakelite), *Por Falta de um Alunamento* (NaN-N/A) e *Novo em Folha* (Frondzie) aprovados!
- [x] **Conversar com mascotes no jogo:** **Moldfella** (`Fica bonzinho, Carnudo, ganha petisco depois.` — confirmando o casamento de ID com inicial cortada!), **Frondzie** (`Hostil, Mediane`, `Perfeite`, `bastão-pastelão`), **Lorent Epsome** (ciano + alertas censurados em vermelho) aprovados! *(Obs.: `NaN-N/A` invocada via `Ctrl+W` nasce neutra/hostil e recusa conversa — só fala como mascote inicial ou amiga.)*

#### Bloco D — Livros da Campanha e Lore via `Ctrl+W` (5–10 min)
- [x] `Corpus` (*Corpus Choliys*), `Across1` (*Através do Moghra'yi, Vol. I: Os Sunderlies*), `MurmursPrayer` (*A Prece dos Murmúrios* com moldura ASCII e `vós`) e **Cronologia** (`Você leu Corpus Choliys.`, `Você leu Através do Moghra'yi...`, `Você leu A Prece dos Murmúrios.`) — **aprovados!** *(Corrigido o nome cru `ink` na cura de Monocromia via `CorpusCholiysCureLiquidPatch`.)*
- [x] `reshephgospel` (*Histórias de Sultões — História de Resheph*): **aprovado!** *(Corrigido o bug do motor `Grammar.ConvertAtoAn` que trocava `"a"` português por `"an"` antes de vogal!)*

#### Bloco E — Hubs Avançados, Pronomes Neutros e Fim de Jogo via `Ctrl+W` (10–15 min, em save descartável!)
Use `Ctrl+W` → `god` (invencibilidade) e teste saltos rápidos pelos hubs da Etapa 5:
- [x] **Portão do Pedrisco (`gritgate` ou `stage3`):** **Q Girl** aprovada (`Quetzal! Quem é você, forasteire?` + Ritual da Água). *(Opcional: Otho, Mafeo e Barathrum.)*
- [ ] **Terra Franca de Yd (`ydfreehold`):** falar com **Goek**, **Bep**, **Une**, **Tillifergaewicz** e **ManyEyes** (conferir se o readout criptografado em ciano dispara normalmente — `*READOUT*`).
- [x] **Tumba dos Devoradores (`tombbetastart` / `tombbetainside`):** **Vivira** aprovada (linguagem neutra Mopango impecável: `Pela Luz Dela, amigue.`, `minhes amiges`, `outres mopango`, `Cospe-Luz`, `Neutre, Impossível`, `Perfeite` + `PowerTransmissionBehaviorPatch` validado!). *(Opcional: Agyra para conferir *"umes aes outres"* e Shomer das Águas da Chuva.)*
- [x] **Chavvah (`chavvah:warp`):** **Tikva** (`Ilo se chama Tikva, humilde e pequeni.` — 3ª pessoa `i/ilo/i` perfeita!) e **Santalalotze** (`'Parasita', tão negativo. É tipo... ah... simbiose econômica?`) aprovados!
- [x] **Fim de Jogo (`postgolem`):** log de conclusão `...concluiu a missão O Golem! / ...ganha 12660 de XP!` aprovado. *(⚠️ Cuidado: `postgolem` dispara conquistas da Steam; opcional espiar Resheph/Coda depois se quiser.)*

#### Bloco F — Reteste rápido dos fixes da Rodada 4 + `Player.log`
- [x] **Rodada 3 já validados:** botão `apagar`, `crocodilo` / `salamandra` epicenos, `umas dunas de sal`, Diário `Locais` em parasangas, *Heranças de Qud*.
- [x] **Menu de Pausa (`Esc`) e Controles:** opções em PT-BR e cabeçalho `MAPEAMENTO DE CONTROLES` aprovados!
- [x] **Comércio (`selecione uma ação`):** aprovado (`Olhar`, `Adicionar à troca`). *(Só falta confirmar `Este Item` / `Item Equipado` ao comparar dois equipamentos, se quiser.)*
- [x] **Criaturas `neuterperson` e papéis sociais:** aprovados (`O escorpioque...`, `O verme-de-outeiro...`, `puma quitinoso e pária de seu povo`, `planador-da-aurora`).
- [x] **Nicho da Ascensão:** aprovado (`Você não é aristocrata. Adeus.`, `Créditos / Nível de Licença / Pontos Usados`).
- [x] **Manual do Jogo (índice lateral):** aprovado (`AJUDA`, `[-]> GUIA RÁPIDO`, 12 títulos laterais em PT-BR).
- [x] **Reteste de *Corpus Choliys* e redes de energia:** ***Corpus Choliys*** validado (`um dracma de tinta sem adulteração` — `ink` → `tinta`!) e **`PowerTransmissionBehaviorPatch`** validado em Vivira (`Contém fiação que permite seu funcionamento como parte de uma rede elétrica, consumindo carga elétrica.`). *(Ainda opcional conferir Evangelho `reshephgospel` sem `"an"`, `nenhum bit`, crítico à distância, `chip de perícia` e placa `Nela se lê:`.)*
- [x] **`Player.log` inspecionado (2026-12-22):** **0** `TraducaoPTBR: patch ... ignorado`, **0** exceções de C#/XML do mod! Detectado e corrigido 1 bug oculto em `Strings.Etapa4.Parte10.xml` (`Faction Holy Place Text` usava `=subject.gen=` em vez de `=player.gen=`, gerando `KeyNotFoundException: Variable replacer =Faction.gen= not found`), além de traduzidas 15 strings de reputação (`Reputation Modify*`/`SetFactionRank`), `Castas`/`Vocações` e habilidades de criatura (`CrungleGaze`/`StoneGaze`/`UrchinBelcher`) que apareceram nos misses do log.

**Rodada 3 — Bateria Etapa 5 Parte 1: Tutorial, Aranha Mutante, Pronomes, Snakelite, Joppa e Missões (2026-12-22, 16 prints) — ✅ quase tudo aprovado, 2 correções aplicadas**
- ✅ **Aprovados:** Tutorial (`GUIA DO TUTORIAL` + combate na caverna), **Aranha Mutante** (`Presas (Veneno Desnorteante)`, `Fiandeiras`, descrição completa), **Sistema Elu** (`não especificade (ê/elu/e)`, lista de pronomes sem repetição, `Satisfeiti Tumescente`, `Amistosi, Mediani`, `Perfeiti` no `i/ilo/i`), **Snakelite** (Olhar + livro *Material Promocional* 100% PT-BR), grito da convertida mecanimista em Joppa, diálogo e Ritual da Água do **Mehmet** (`água-irmani` ↔ `água-irmão`, tags `[iniciar ritual da água; ...]`, `[-50 de reputação]`, `[encerrar o ritual da água]`, bloco de reputação em PT-BR), missão da Rocha Vermelha e popup de etapa concluída do Argyve (`Você concluiu a etapa Retorne a Argyve... / Você ganha 75 de XP!`).
- ℹ️ **Esperado (não são bugs):** entradas antigas de 2023 em *Jornadas Encerradas* (salvas em inglês no `HighScores.json` antes do mod; a entrada nova de 2026 está 100% em PT-BR); `le/elu/e` na lista de pronomes é intencional (neopronome `sie/hir`); `the villagers of Joppa` e `Apple Matz` são **Etapa 6** (`Factions.xml` / receitas).
- ❌→🔧 **Etapa 3 / Motor (`PortuguesePronounPatches.cs`):** no tutorial apareceu `"uma urso"` / `"A urso"` porque `BaseAnimal` herda `<part Name="ConversationScript" ConversationID="Animals" />`, fazendo `AnimalEpiceno` descartar todo `BaseAnimal`! Corrigido para ignorar as 18 `ConversationID` genéricas de sons animais (`Animals`, `Antelopes`, `Birds`, `Reptiles`, etc.) e só excluir NPCs com diálogo próprio.
- ❌→🔧 **Etapa 1/2 UI (`Base/Strings.Efeitos.xml`):** botão `delete` na tela *Jornadas Encerradas* → adicionado `<string Context="Rótulo de Tela" ID="delete">apagar</string>`.
- ❌→🔧 **Etapa 5 / Motor (`PortugueseConversationPatches.cs` — print extra do Diário + *Por Falta de um Alunamento*):** livro *Por Falta de um Alunamento* (NaN-N/A) 100% aprovado; no Diário (`Locais > Povoados`), `"2 parasangs east and 2 parasangs north of Red Rock"` era montado hardcoded em `LoreGenerator.GenerateLandmarkDirectionsTo` → adicionado `LandmarkDirectionsPatch` traduzindo parasangas, pontos cardeais, estratos de profundidade e todos os 10 marcos com contração (`da Rocha Vermelha`, `do Portão do Pedrisco`, `da Palafita dos Seis Dias`, `da Terra Franca de Yd`, etc.).
- ❌→🔧 **Etapa 5 / Motor (`PortugueseConversationPatches.cs` — prints *Eta e o Terráqueo* + *Heirlooms of Qud* no save da Dirthacrab):** *Eta e o Terráqueo, Canto I* 100% aprovado; *Heirlooms of Qud* (`XRL.World.Parts.HeirloomsBook`) é gerado hardcoded em C# fora do `Books.xml` → adicionados `HeirloomsBookTitlePatch` (`Heranças de Qud`) e `HeirloomsBookContentsPatch` (prefácio de Sheba Hagadias + 13 categorias de herança em PT-BR; nomes das facções na coluna esquerda entram na Etapa 6 com `Factions.xml`).
- ❌→🔧 **Etapa 3/5 / Motor (`PortugueseConversationPatches.cs` — print `granadeira e Mechanimist convert` + `"Humble before my Fathers, I walk."`):** `ConvertSpawner.cs` grava papéis hardcoded em `SocialRoles` (`Mechanimist convert`, `worshipper of Oboroqoru`, `denizen of the Yd Freehold`) e falas extras hardcoded em `ConversationScript.Append` (peregrinos mecanimistas, convertidos mecanimistas e convertidos de Kyakukya). Corrigido com `SocialRolesDisplayPatch` (com concordância de gênero + párias/jollyfriend) e `ConversationAppendPatch` — ambos atuam em tempo de exibição, funcionando inclusive em saves já existentes.
- ❌→🔧 **Etapa 3 / Motor (`PortuguesePronounPatches.cs` + `TranslatorPortuguese.cs` — print `"Você passa por umes cânions desérticos."`):** objetos inanimados no plural (`obj.Brain == null` com `Gender="plural"`, como `cânions desérticos`, `botas`, `luvas`, `óculos`) estavam recebendo `GeneroPT.PluralNeutro` (`ês/umes`) após a revisão de 2026-12-17. Corrigido para usar sempre o gênero da palavra (`FromWord` / `uns/umas`, `os/as`) quando `obj.Brain == null`, preservando `ês/elus/es` apenas para criaturas/entidades plurais.
- ❌→🔧 **Etapa 5 / Motor (`PortugueseStage3Patches.cs` + `Strings.Etapa5.UIeDiario.xml` — prints Cronologia + ruínas esquecidas):** adicionados em `JournalAccomplishmentPatch` os registros hardcoded `You read X.` (`Book.cs` → `Você leu X.`) e `Your genome destabilized and you gained the X mutação.` (`StatusScreen.cs` → `Seu genoma se desestabilizou e você ganhou a mutação X.`); adicionada `QudHistoryFactory Name Chance` (`some forgotten ruins` → `algumas ruínas esquecidas`, vale para mundos novos). *(Nota: `"A crocodilo ensanguentada"` no log era o bug de `AnimalEpiceno` já corrigido antes do reinício; as 3 conquistas de Joppa em inglês da Cronologia foram gravadas no save antigo da Dirthacrab antes do Lote 1 — em saves novos já saem em PT-BR pelo `Quests.xml`.)*

**Rodada 4 — Reteste dos fixes + Manual do Jogo (2026-12-22, 5 prints pós-reinício) — ✅ 4 de 5 aprovados, 1 bug do motor no Manual corrigido**
- ✅ **Retestes aprovados:** botão `apagar` em *Carregar Jogo*; Diário `Locais` 100% em PT-BR (`4 parasangas a leste e 1 parasanga ao sul de Joppa`, `8 parasangas a leste e 3 parasangas ao norte da Terra Franca de Yd`, `perto da Rocha Vermelha`, etc.); livro **Heranças de Qud** no save da Dirthacrab; loja do Tam com peso em `lb` (`196/390 lb`); corpo do **Manual (*Guia Rápido*)** 100% PT-BR com todos os atalhos `~Cmd...` resolvidos (`Num 8`, `Space`, `L`, `Ctrl+F`, `Backspace`).
- ❌→🔧 **Etapa 5 / Motor (`PortugueseConversationPatches.cs` + `Base/Strings.Efeitos.xml` — print do Manual):** bug do jogo base em `XRLManual.HandleTopicNode` — o método lê `xml.ReadString()` **antes** de `xml.ParseAttribute("DisplayName", ...)`, avançando o leitor para `</topic>` e descartando o `DisplayName` traduzido dos 12 tópicos (por isso o índice lateral e o subtítulo continuavam `Quickstart`, `Attributes`...). Corrigido com `ManualDisplayTopicPatch` (capturando `name` e `DisplayName` no Prefix e aplicando em `page.DisplayTopic` no Postfix) + `<string Context="Rótulo de Tela" ID="HELP">AJUDA</string>` para o cabeçalho `HELP`.
- ❌→🔧 **Etapa 4 (`Strings.Fixas.Manual.xml` + `Strings.Etapa4.Parte7.xml` — 3 prints da fogueira/refeição):** `"Você come the meal."` (capturado pelo curinga `You eat *.`) → adicionada entrada exata `You eat the meal.` → `Você come a refeição.`; `"You start to metabolize the meal..."` (contexto `CookingRecipe ApplyEffects Popup`) → traduzido em `Strings.Etapa4.Parte7.xml`. *(Os textos procedurais de preparo `"You gather whatever you can find..."` / `"Rummaging over your surroundings..."` / `"You toss them in a pot and stir."` vêm do `HistorySpice.jsonc` — **Etapa 6**.)*
- ❌→🔧 **Etapa 1/2/4 / Motor (`PortugueseDidXPatches.cs`, `PortugueseMessagePatches.cs`, `Strings.Fixas.Manual.xml`, `Strings.Etapa4.Parte1.xml`, `Strings.Efeitos.xml` — 4 prints: menu de pausa, controles, mutação e engolfamento):**
  - **Bug grave em `PortugueseDidXPatches.cs` (`"Você é engolfada por umi ."`):** `FraseObjeto` / `Montar` usavam `=object.a=` / `=subject.A=` (que gera só o artigo indefinido sem o nome!) em vez de `=object.an=` / `=subject.An=` → corrigido para `.an=`/`.An=`, restaurando o nome de todas as criaturas/objetos em mensagens `DidX` indefinidas (`"Você é engolfada por umi cunha gelatinosa."`). *(Nota: `BaseOoze` tem `Gender="neuterperson"` no jogo original, por isso `umi`/`i` é o pronome canônico da cunha gelatinosa.)*
  - **Menu de Pausa (`XRLCore.cs`):** adicionado `PauseMenuOptionsPatch` em `PortugueseMessagePatches.cs` traduzindo as 6 opções hardcoded (`Definir Ponto de Controle`, `Restaurar Ponto de Controle`, `Mapeamento de Controles`, `Opções`, `Informações da Partida`, `Salvar e Sair`, preservando `&K`).
  - **Mapeamento de Controles:** cabeçalho `CONTROL MAPPING` → `MAPEAMENTO DE CONTROLES` em `Strings.Efeitos.xml` *(a lista individual de comandos vem de `Commands.xml`, fora do `ExampleLanguage/`)*.
  - **Possessivo inglês sem `s` (`Braços Múltiplos'` / `sementes'`) e `mutação's`:** adicionadas variantes `*' base rank` / `*' shot goes wild!` e `digestive enzymes!` em `Strings.Fixas.Manual.xml`; corrigido `+ O nível de =possessiveTerm= aumenta...` em `Strings.Etapa4.Parte1.xml` → `+ O nível aumenta em =bonus= devido ao avanço.`.
- ❌→🔧 **Etapa 2/4 / Motor (`PortugueseMessagePatches.cs` + `Strings.Etapa4.Parte1/2/3/6` + `Strings.Fixas.Parte2` — print do `taco suprema`):**
  - `"Agora você está  e ."` vinha de `Food.cs:209` (`You are now {{|}} and {{|}}.`, bug do jogo base onde `GetNutritionLevelEvent` não tem handler e sempre retorna vazio; o espaço em `Strings.Fixas.Manual.xml` era aparado pelo loader e caía no curinga `You are now * and *.`). Corrigido removendo `"\nYou are now {{|}} and {{|}}."` em `PortugueseMessageContractionPatch`.
  - Unificadas as 8 ocorrências restantes de `lbs.` (como `[-] Livros |3 lbs.|`) para `lb` em todo o inventário/UI.
- ❌→🔧 **Etapa 3/4 / Motor (`PortuguesePronounPatches.cs`, `Strings.Fixas.Manual.xml`, `Strings.DidX.xml` — prints crocodilo, salamandra e `Umi marfim jovem strikes ao sudoeste!`):**
  - ✅ Confirmados `"um crocodilo"`, `"uma salamandra"` e `"Abre-Homens gosmenta salgada"`!
  - **Bug sistêmico de `neuterperson` em monstros/plantas/robôs (`"Umi marfim jovem"` / `"umi cunha gelatinosa"`):** `Creatures.xml` usa `Gender="neuterperson"` em todas as bases não mamíferas (`BasePlant`, `BaseOoze`, `BaseInsect`, `BaseSpider`, `BaseCrab`, `BaseFish`, `BaseWorm`, `BaseClam`, `BaseUrchin`, `TinkerTurret`, `Galgal`, `Mimic`...). Adicionada `NeutroPessoalNaoHumanoide` em `PortuguesePronounPatches.cs`: mantém `i/ilo/i` para o jogador, clones, humanoides, aldeões nomeados e NPCs com nome próprio/diálogo próprio (Tikva, Dreamer, Euclid, Snakelite quando sorteado), mas usa o gênero gramatical da palavra (`um marfim jovem`, `uma cunha gelatinosa`, `uma aranha`, `uma torreta`) para monstros/plantas/máquinas genéricos.
  - **`Impaler.cs` (`"strikes ao sudoeste!"`):** adicionados `* strikes *!` / `* strikes!` em `Strings.Fixas.Manual.xml` e `strike` em `Strings.DidX.xml`.
- ❌→🔧 **Etapa 3/4 / Motor (`PortugueseDeathReasonPatches.cs`, `PortugueseMessagePatches.cs`, `PortugueseConversationPatches.cs`, `Strings.Efeitos.xml` — print da morte da Abre-Homens):**
  - **Motivo da morte em 3ª pessoa (`"She died in the explosion of ..."`):** implementado `PortugueseDeathReason.TraduzirTerceiraPessoa` + entrada `died in the explosion of *` → `morreu na explosão de {1}` em `Strings.Efeitos.xml` (e integrado a `"Membro do seu grupo, X, morreu. ..."` em `PortugueseMessageContractionPatch`).
  - **Sufixo `" mine"` / `" bomb"` (`"granada de alto explosivo mk I mine"`):** adicionado `LayMineDisplayNamePatch` em `PortugueseConversationPatches.cs` (Postfix em `Tinkering_LayMine.CreateBomb` substituindo `"granada"` → `"mina"`/`"bomba"` com `PTBR_Gender="F"`). Bônus: alinhado `Argent Well` → `Poço Argênteo` em `Strings.Efeitos.xml`.
- ❌→🔧 **Etapa 2 UI (`Base/Strings.Efeitos.xml` — print comparativo de espadas):** cabeçalhos do tooltip comparativo `This Item` → `Este Item` e `Equipped Item` → `Item Equipado` adicionados em `Rótulo de Tela`. *(✅ `Peso: 18 lb`, menu de ações do item e partes do corpo já 100% PT-BR!)*
- ❌→🔧 **Etapa 2 UI / Motor (`PortugueseMessagePatches.cs` — print menu de ações do vendedor no Tam):** `TradeUI.cs:1134–1161` montava hardcoded `"select an action"` + `Look`, `Add to trade`, `Identify`, `Repair`, `Recharge`, `Read`. Traduzidos via `PortuguesePopupTitlePatch` + `PauseMenuOptionsPatch` (`selecione uma ação`, `Olhar`, `Adicionar à troca`, `Identificar`, `Reparar`, `Recarregar`, `Ler`).
- ❌→🔧 **Etapa 3 / Motor (`PortugueseConversationPatches.cs` — prints do `Skillsoft [Wilderness Lore: Marshes]`):** bug do jogo base em `SkillFactory.GetSkillOrPowerName` (devolvia `entry.Name` em inglês em vez de `entry.GetDisplayName()`) + nomes e descrições hardcoded em `CyberneticsSingleSkillsoft`, `CyberneticsTreeSkillsoft` e `CyberneticsSchemasoft` (`You gain the skill ...`, `You gain access to the ... skill tree.`, `You gain access to every schematic of ...`, `Skillsoft [...]`, `Skillsoft Plus [...]`, `Schemasoft [...]`). Corrigidos via `SkillOrPowerDisplayNamePatch`, `CyberneticsChipBehaviorPatch` e `CyberneticsChipDisplayNamePatch` (ex.: `chip de perícia [Conhecimento dos Ermos: Pântanos]` / `Você adquire a perícia Conhecimento dos Ermos: Pântanos.`, inclusive em saves existentes). *(✅ Também confirmados nos prints dessa sequência: `crocodilo` no masculino, `O crocodilo morre!`, `Você passa por umas dunas de sal.`, `parede de vidro tetraxenônico`, `nicho da ascensão`, `suporte de cibernéticos`.)*
- ❌→🔧 **Etapa 3 / Motor (`PortugueseConversationPatches.cs` — prints de `stone statue of ...` e `sal-gema grafitado`):** `RandomStatue.SetCreature` montava hardcoded `"stone statue of X"` e `"This statue worked from stone intricately depicts X:"`. Adicionado `RandomStatuePatch` traduzindo nome e descrição (`estátua de pedra de ...` / `Esta estátua esculpida em pedra retrata em minúcias ...:`, além de `mármore`, `madeira`, `entalhe`, etc.). *(ℹ️ No 5º print, o texto verde rabiscado do grafite vem de `=markovShort:18|obfuscate=` — **Etapa 6**; toda a moldura `sal-gema grafitado` e `Há grafites rabiscados na superfície. Eles dizem:` já está 100% PT-BR.)*
- ❌→🔧 **Etapa 3 / Motor (`PortugueseConversationPatches.cs` — print do `queimador a gás`):** `IPowerTransmission.GetBehaviorDescription` (e o readout de scanner técnico em `HandleEvent(GetShortDescriptionEvent)`) montava hardcoded `"Contains plumbing enabling it to function as part of a hydraulic transmission system, consuming hydraulic power."` e equivalentes elétricos/mecânicos/biomecânicos. Adicionados `PowerTransmissionBehaviorPatch` e `PowerTransmissionReadoutPatch` cobrindo todas as 4 redes (`elétrica`, `hidráulica`, `mecânica`, `biomecânica`) em tempo de exibição (vale inclusive para saves existentes).
- ❌→🔧 **Etapa 2/3 UI / Motor (`PortugueseConversationPatches.cs` — print do Nicho da Ascensão `You are no aristocrat. Goodbye.`):** todas as 13 telas de `XRL.UI.CyberneticsScreen` eram 100% hardcoded em C# (incluindo o rodapé `Credits / License Tier / Points Used`, despedida, menu principal, aprender sobre cibernética, instalar, desinstalar, escolha de parte do corpo, aprimorar licença e telas de conclusão). Adicionados `CyberneticsTerminalFooterPatch` e `CyberneticsTerminalContentPatch` traduzindo o terminal inteiro do Nicho da Ascensão em tempo real (UI moderna e clássica).
- ❌→🔧 **Etapa 3 / Motor (`PortugueseConversationPatches.cs` + `Strings.Fixas.Manual.xml` — print da placa `It reads, 'Borrões de Tinta'.` na Palafita dos Seis Dias):** `Chat.HandleEvent(GetShortDescriptionEvent)` montava hardcoded `"It reads, 'X'."`, `"It bears ..."` e `"It says, 'X'."`. Adicionado `ChatShortDescriptionPatch` (`Nela se lê: 'Borrões de Tinta'.` / `Ela traz ...` / `Ela diz: '...'`, com concordância pelo gênero do objeto, vale para saves existentes) + `* [say], '*'.` para `Chat.PerformChat`. *(ℹ️ No print anterior da lápide `Rest in Peace / Overdosed on um injetor de sal de esfinge`, o epitáfio vem de `HistorySpice.jsonc` — **Etapa 6**.)*
- ✅/ℹ️ **Tela de Missões (save da Dirthacrab):** aprovadas a moldura (`MISSÕES`, `Ofertante: <desconhecido>`, `cânion desértico subterrâneo, 1 estrato abaixo`, `missão:` no mapa) e a missão nova **`Pétalas ao Vento`** (`Lulihart, pária hindren / Arraial da Palafita`). *(ℹ️ `Weirdwire Conduit... Eureka!` ficou em inglês só porque foi aceita no save antigo antes do `Quests.xml` da Etapa 5; `Visit Ippar`, `Visit Mabywar` e `Recover Glass' Ecstasy` vêm de `HistoricEvent AddQuestsForRegion/Relic` em `Strings.example.xml:571–577` — **Etapa 6**.)*
- ✅ **Retestes pós-reinício aprovados (10 prints):**
  - Menu de Pausa (`Definir/Restaurar Ponto de Controle`, `Mapeamento de Controles`, `Opções`, `Informações da Partida`, `Salvar e Sair`, `Sair Sem Salvar`), cabeçalho `MAPEAMENTO DE CONTROLES`, menu de comércio `selecione uma ação` (`[l] Olhar`, `[t] Adicionar à troca`).
  - Manual: cabeçalho **`AJUDA`** e seções internas (**`[-] ATRIBUTOS`**, corpo completo).
  - Criaturas `neuterperson` + papéis sociais + combate: **`O escorpioque golpeia você com seu ferrão!`**, **`O verme-de-outeiro entra em disparada!`**, **`puma quitinoso e pária de seu povo`**, **`planador-da-aurora`** + sermão na Palafita, retalhamento e saque 100% em PT-BR, `Exalted Godhed Imphaemoh` (`Neutre, Mediane`, `tolhide`) e `Shofo` (`[iniciar ritual da água; 1 dracma de óleo]`, `Viva e... permaneça sempre sem ferrugem.`).
  - *(ℹ️ Esperado na **Etapa 6**: nomes/razões de facção e títulos lendários `Exalted Godhed` / `distinguished Barathrumite lecturer`, além dos ingredientes procedurais de `Você fuça por aí e encontra a rare dawnglider egg...` vindos de `HistorySpice.jsonc`.)*
- ❌→🔧 **Etapa 5 / Motor (`PortugueseConversationPatches.cs` — print do índice lateral do Manual):** segundo bug do jogo base em `Qud.UI.LeftSideCategory.setData` (linha 65), que mostrava `helpDataRow.CategoryId` (chave inglesa) em vez de `helpDataRow.Description` (`DisplayTopic` traduzido). Corrigido com `HelpSidebarTopicPatch` — agora o índice lateral também exibe os 12 títulos em PT-BR.
- ❌→🔧 **Etapa 4/5 / Motor (`Strings.Fixas.Manual.xml` + `PortugueseConversationPatches.cs` — prints `You spot a dromad caravan.`):** `DromadCaravan.cs:104–111` tinha hardcoded `"You spot a {{w|dromad}} caravan."` e `"A {{w|dromad}} caravan"` no Diário. Adicionadas as frases em `Strings.Fixas.Manual.xml` (`Você avista uma caravana de {{w|dromad}}.`) e `DromadCaravanMapNotePatch` (traduzindo a nota ao adicionar ou revelar, inclusive em saves antigos + `some forgotten ruins`).
- ✅ **Bateria Pets + Livros + Cronologia + Resheph + Manual (15 prints, 2026-12-22) — ✅ quase tudo 100% aprovado, 3 bugs importantes do motor corrigidos:**
  - ✅ **Aprovados:** Manual completo (`AJUDA` + todos os 12 títulos no índice lateral em PT-BR!), **Frondzie** + *Novo em Folha*, **Moldfella** (`Fica bonzinho, Carnudo, ganha petisco depois.` — confirmando `Unindent()` + ID com inicial cortada!), **Lorent Epsome** (ciano + alertas censurados em vermelho), ***Através do Moghra'yi, Vol. I: Os Sunderlies***, ***A Prece dos Murmúrios*** (moldura ASCII + `vós`), **Cronologia** (`Você leu Corpus Choliys.`, `Você leu Através do Moghra'yi...`, `Você leu A Prece dos Murmúrios.`), ***História de Resheph*** (datas em `AR`, prosa completa).
  - ❌→🔧 **Motor (`PortugueseConversationPatches.cs` — `DisableConvertAtoAnPatch`):** no print da *História de Resheph*, `Grammar.ConvertAtoAn` trocava `"a"` português antes de vogal por `"an"` (`convenceu an ajudá-lo`, `Resheph an excomungou`). Patch desativa `ConvertAtoAn` quando PT-BR está ativo (protege todos os Evangelhos, histórias de sultões e Etapa 6!).
  - ❌→🔧 **Etapa 5 / Motor (`PortugueseConversationPatches.cs` — `CorpusCholiysCureLiquidPatch`):** no print do *Corpus Choliys*, `=MC1=` saía como ID cru em inglês (`"um dracma de ink sem adulteração"`). Postfix nos 5 replacers (`GR1`, `GR2`, `GR3`, `IS1`, `MC1`) traduz via `LiquidVolume.GetLiquid(id).GetName(null)` sem tags de cor (`tinta`, `mel`, `sangue`, `sidra`, etc.) — funciona inclusive em saves existentes!
  - ❌→🔧 **Etapa 2/4 / Motor (`PortugueseConversationPatches.cs` — `BitLockerNoBitsPatch`):** no print de Artefataria, `BitLocker.GetBitsString()` devolvia hardcoded `"no bits"` → traduzido para `"nenhum bit"`.
- ❌→🔧 **Etapa 4 (`Strings.Fixas.Manual.xml` — print `Aloysius critically acerta você (x1) com um feixe de energia...`):** `MissileWeapon.cs:1996` inseria `" critically"` antes de `hit` em acertos críticos à distância, caindo no curinga genérico `* [hit] *`. Adicionadas as variantes específicas com `critically` (`acerta ... em cheio`, alinhado aos críticos corpo a corpo).
- ✅ **Rodada 5 — Hubs Avançados, Pronomes Neutros, *Corpus Choliys* e `Player.log` (2026-12-22, 8 prints) — ✅ 8/8 prints 100% aprovados!**
  - **Q Girl:** `Quetzal! Quem é você, forasteire?` + Ritual da Água perfeitos.
  - **Vivira (Mopango):** `*BIP* *estalido* / Pela Luz Dela, amigue.`, `minhes amiges`, `outres mopango`, `Adeus, Cospe-Luz.` e tela Olhar (`Neutre, Impossível`, `Perfeite`, **`Contém fiação que permite seu funcionamento como parte de uma rede elétrica, consumindo carga elétrica.`** — confirmando `PowerTransmissionBehaviorPatch`!).
  - **Tikva:** `*o sino ressoa outra vez* / Ilo se chama Tikva, humilde e pequeni.` (`i/ilo/i` impecável!).
  - **Santalalotze:** `'Parasita', tão negativo. É tipo... ah... simbiose econômica? Chavvah me sustenta, e nós somos, eu não sou... elus.`
  - ***Corpus Choliys* (`Sobre a Monocromia`):** **`o paciente deve ingerir um dracma de tinta sem adulteração`** — confirmando `CorpusCholiysCureLiquidPatch` (`ink` → `tinta`)!
  - **O Golem:** log `...concluiu a missão O Golem! / ...ganha 12660 de XP!` em PT-BR.
  - 🔧 **Bônus da inspeção do `Player.log` (`Strings.Etapa4.Parte10.xml`):** 0 `patch ... ignorado` e 0 exceções C#; corrigido `=subject.gen=` → `=player.gen=` em `Faction Holy Place Text` (eliminava 36 `KeyNotFoundException: =Faction.gen=`) e adicionadas 16 strings de `Reputation Modify*`/`SetFactionRank`, `Castas`/`Vocações` e `CrungleGaze`/`StoneGaze`/`UrchinBelcher`.
