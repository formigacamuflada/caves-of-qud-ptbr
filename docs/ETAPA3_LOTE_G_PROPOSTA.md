# Etapa 3 — Lote G (Mobília): proposta de termos — **APROVADA em 2026-12-14**

> **Status: APROVADA pelo usuário em 2026-12-14** (termos registrados em `GLOSSARIO.md` seção 7; todas as decisões aprovadas conforme recomendado, `Smoke Lounge` → **Fumódromo**, e alinhamentos: `Kasafescência`, `Pais Argênteos`, `retransmissor de sinal dos cromelinhos`, `Muitos Olhos`, `donzela de ferro`). Pronta para tradução.

- **Volume:** 445 objetos, 966 textos (241 nomes distintos; o resto são descrições, falas de placa, tags).
- **Origem:** `Base/ExampleLanguage/Furniture.example.xml` (texto) + `Base/ObjectBlueprints/Furniture.xml` (herança).
  Lista do lote: `.decomp/etapa3_lotes/G_mobilia.tsv`. Arquivo do mod: `Base/Furniture.xml`.
- **Pesquisa:** wiki oficial (API MediaWiki, ~45 consultas em 2026-12-12), descrições do próprio jogo, `Books.xml` e o
  código descompilado (`.decomp/full`) para ver como as tags são usadas.
- Termos de **outros lotes** que aparecem aqui só são citados ("ver lote X"). Gênero = gênero do substantivo-núcleo em
  PT (vai em `<xtagGrammar Gender="...">`). ⚠️ = termo com lore/trocadilho, ver tabela de pesquisa.

## 1. Termos principais

### 1.1 Portas, portões e passagens

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| door / double door | porta / porta dupla | F | — | 13 variantes (windowed, striped, wavy...) só mudam a descrição |
| glass door / tinted glass door | porta de vidro / porta de vidro fumê | F | vidro escurecido | |
| security door | porta de segurança | F | — | "fused" → **porta de segurança fundida** |
| slumping metal door | porta de metal vergada | F | arriada / despencada | portas dos cofres do rei troll |
| ornately engraved marble door with plaque | porta de mármore ricamente gravada, com placa | F | porta de mármore entalhada com placa | portas das criptas da Tumba |
| archway | arco | M | arcada (F) | "portal aberto de pedra empilhada" |
| ⚠️ Death Gate / Life Gate | **Portão da Morte / Portão da Vida** | M | — | iArticle "the" → **o** |
| ⚠️ Gate to Brightsheol | **Portão de Brightsheol** | M | Portão para Brightsheol | Brightsheol já mantido no mod; zona "Garden at the Gate..." → lote H |
| ⚠️ gate (Ring Gate) / ruined gate | **portal / portal em ruínas** | M | portão | é teleporte ("Here becomes there"): portal ≠ portão |
| brinestalk gate / iron gate | portão de talo-salino / portão de ferro | M | — | talo-salino = glossário |
| switch / control switch | interruptor / interruptor de controle | M | painel de botões | |
| communications panel | painel de comunicação | M | — | NameForStatus Intercom → Interfone |
| power line / high-voltage power line | linha de energia / linha de alta tensão | F | — | |
| glass hydraulic pipe | cano hidráulico de vidro | M | tubulação (F) | |
| wooden machinery | maquinário de madeira | M | — | `massNoun` |

### 1.2 Camas e assentos (inclui a mobília viva)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| bed / four-poster bed / waterbed | cama / cama de dossel / cama d'água | F | — | |
| bedroll | colchonete | M | saco de dormir | "cama de lã de cabra presa com cordões" |
| crib / folding cot | berço / catre dobrável | M | — | |
| hammock | rede | F | rede de dormir | "rede" também é rede elétrica; contexto resolve |
| ⚠️ peptic bed / peptic chair | cama péptica / cadeira péptica | F | cama de digestão | "digestão ideal e harmonia dos humores" |
| ⚠️ hyperbiotic bed / chair | cama / cadeira hiperbiótica | F | — | |
| ⚠️ bedger | **camaxugo** | M | cama-texugo (F) | cama + texugo (bed + badger); viva |
| ⚠️ chairbear | **cadeirurso** | M | poltronurso / cadeira-urso (F) | cadeira + urso; viva, sangra gel |
| ⚠️ starmchair | **poltrona-do-mar** | F | estrelotrona | starfish + armchair → estrela-do-mar → poltrona-do-mar |
| ⚠️ scrapasan chair | **cadeira sucatasan** | F | papasan de sucata | scrap + papasan |
| ⚠️ carcass kneader | **sova-carcaças** | M | massageadora de carcaças (F) | cadeira de massagem; "sovar" = amassar massa |
| chair / armchair / throne | cadeira / poltrona / trono | F / F / M | — | |
| bench / ornate bench | banco / banco ornamentado | M | — | |
| stool | banqueta | F | banquinho (M) | |
| floor cushion | almofada de chão | F | almofadão | |
| ⚠️ kline | **kline** | F | leito de banquete | divã grego; a descrição usa o plural "klinai" |
| canvas folding chair | cadeira dobrável de lona | F | — | |
| rolling chair / ergo chair | cadeira de rodinhas / cadeira ergo | F | cadeira ergonômica | |
| {{K\|grav}} chair | cadeira {{K\|grav}} | F | — | cor muda de lugar |
| torture chair / ornate chair | cadeira de tortura / cadeira ornamentada | F | — | |
| sofa | sofá | M | — | |

### 1.3 Mesas, guarda-volumes e suportes

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| table / octagonal / ornate table | mesa / mesa octogonal / mesa ornamentada | F | — | |
| ⚠️ low mensa | **mensa baixa** | F | mesa baixa | "mensa" (latim) existe em PT: mesa do altar |
| workbench / metal workbench | bancada / bancada de metal | F | — | |
| desk / dresser | escrivaninha / cômoda | F | — | |
| book table / alchemist's table | mesa de livros / mesa de alquimista | F | — | |
| chest / metal chest | baú / baú de metal | M | arca | |
| locker / medical locker | armário / armário médico | M | — | |
| {{r\|rust}}-chewed locker | armário roído pela {{r\|ferrugem}} | M | — | cor muda de lugar |
| scrapable deposit box | caixa de depósito sucateável | F | — | |
| weapon / gun / armor rack | suporte de armas / de armas de fogo / de armaduras | M | cavalete | |
| cybernetics rack | suporte de cibernéticos | M | — | |
| credit lockbox | cofre de crédito | M | caixa-forte de crédito | Credit Wedge = Cunha de Crédito |
| wooden bookshelf | estante de madeira | F | — | 9 variantes |
| sliding drawer cabinet | gaveteiro | M | armário de gavetas corrediças | |
| woven basket | cesto trançado | M | — | |
| fossilized remains | restos fossilizados | MP | — | |

### 1.4 Luz, recipientes e cozinha

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| bronze brazier | braseiro de bronze | M | — | |
| torch sconce / arc sconce | arandela de tocha / arandela de arco | F | suporte de tocha | arc = lâmpada de arco |
| full-spectrum bright sconce | arandela de espectro total | F | — | |
| candelabra | candelabro | M | — | |
| vase / glass bottle / wide glass bottle | vaso / garrafa de vidro / garrafa larga de vidro | M / F / F | — | |
| clay pitcher | jarro de barro | M | — | |
| ewer | jarra | F | gomil / aguamanil (M) | "para levar a água da vida" |
| clay jug | cântaro de barro | M | moringa (F) | |
| vessel / cracked decorative vessel | vasilha / vasilha decorativa rachada | F | — | |
| ⚠️ vessel of the First Sip | **cântaro do Primeiro Gole** | M | vasilha do Primeiro Gole | pictogramas "vida" e "beba" |
| campfire / campfire remains | fogueira / restos de fogueira | F / MP | — | "fogueira" já usado na Etapa 4 |
| oven: clay / mud / bone / stone | forno de barro / de lama / de osso / de pedra | M | forno de taipa (mud) | fornos de vila |
| electric / crystal oven | forno elétrico / forno de cristal | M | — | |
| forge / stone anvil | forja / bigorna de pedra | F | — | |

### 1.5 Arte, música e objetos de ofício

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| globe / telescope | globo / telescópio | M | — | "powered telescope" → telescópio motorizado |
| armillary sphere | esfera armilar | F | — | "powered" → esfera armilar motorizada |
| ⚠️ Barathrum clock | relógio de Barathrum | M | — | |
| ⚠️ brass foaminator | **espumador de latão** | M | espumificador | |
| chrome bust of X | busto de cromo de X | M | — | K4K5, Mehmet I |
| plant in ornate pot | planta em vaso ornamentado | F | — | |
| chalkboard | lousa | F | quadro-negro (M) | |
| display breadboard | protoboard de demonstração | F | placa de ensaio | |
| sewing machine | máquina de costura | F | — | |
| mannequin / gigantic mannequin | manequim / manequim gigantesco | M | — | "gigantic" → ver lote A (modificador) |
| light / brain / unfinished sculpture | escultura de luz / de cérebro / inacabada | F | — | |
| painted column / painting | coluna pintada / pintura | F | quadro (M) | |
| mushroom case | terrário de cogumelos | M | vitrine de cogumelos | "subterrário" na descrição |
| harp / rectangular bells | harpa / sinos retangulares | F / MP | — | |
| ⚠️ hammered dulcimer | **saltério** | M | dulcimer de martelos | nome PT do instrumento |
| iron maiden | donzela de ferro | F | — | termo histórico em PT |
| hookah | narguilé | M | cachimbo d'água | |
| cage | gaiola | F | — | |

### 1.6 Máquinas (com e sem rede elétrica)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| {{w\|wooden}} wind turbine / water wheel | turbina eólica de {{w\|madeira}} / roda-d'água de {{w\|madeira}} | F | — | cor muda de lugar |
| millstone | pedra de moinho | F | mó | |
| kiln | forno de olaria | M | fornalha (F) | |
| electric generator / gas burner | gerador elétrico / queimador a gás | M | — | |
| induction / universal charging station | estação de recarga por indução / universal | F | — | |
| {{B\|hydraulic}} irrigator / turbine | irrigador {{B\|hidráulico}} / turbina {{B\|hidráulica}} | M / F | — | |
| hydraulic press | prensa hidráulica | F | — | |
| rock tumbler / lathe | tambor de polir pedras / torno | M | polidora de pedras | |
| {{W\|solar}} power station | usina {{W\|solar}} | F | estação de energia solar | |
| {{W\|solar}} {{c\|pumping station}} | {{c\|estação de bombeamento}} {{W\|solar}} | F | — | ordem e cores invertidas |
| {{C\|fusion}} power / pumping station | usina de {{C\|fusão}} / estação de bombeamento a {{C\|fusão}} | F | — | |
| broadcast power station | usina de transmissão de energia | F | — | coerente com "energia transmitida via rádio" (Etapa 4) |
| food processor | processador de alimentos | M | — | |
| force projector | projetor de força | M | — | Bolha/Muralha de Força |
| ⚠️ flux gauge | medidor de fluxo | M | — | |
| ⚠️ electrodicus | **eletrodicus** | M | electrodicus (mantido) | pseudolatim; "escada de Jacó" elétrica |
| unicomputer / liquid-cooled | unicomputador / unicomputador refrigerado a líquido | M | — | |
| loudspeaker / industrial fan | alto-falante / ventilador industrial | M | — | |
| glass furnace / glass printer | fornalha de vidreiro / impressora de vidro | F | forno de vidro | evita "forno feito de vidro" |
| wire extruder | extrusora de fios | F | — | |
| regeneration tank | tanque de regeneração | M | — | |
| ⚠️ psionic sarcophagus | sarcófago psiônico | M | — | |
| becoming nook | nicho da ascensão | M | — | glossário (minúsculas no nome do objeto) |
| ⚠️ reshaping nook / reshaping pad | nicho de remodelagem / plataforma de remodelagem | M / F | nicho da remodelagem | |
| ⚠️ full-scale recompositer | recompositor em escala real | M | recompositor completo | |
| ⚠️ overgrown foam pad | plataforma de espuma tomada pelo mato | F | plataforma de espuma verdejante | |
| stairwell teleporter | teletransportador da escadaria | M | — | |
| ⚠️ quantum rippler | ondulador quântico | M | — | |
| ⚠️ norm core mk I/II/III | **núcleo de normalidade mk I** | M | norm core (mantido) | "mk" como no glossário (Mk II) |
| conveyor drive unit / conveyor belt | motor da esteira / esteira transportadora | M / F | unidade de tração | |
| rubber curtains | cortinas de borracha | FP | — | `massNoun` |
| rotating / locking machine arm | braço mecânico giratório / de trava | M | — | |
| catch basin / air well | bacia de captação / poço de ar | F / M | — | |
| solar still / solar condenser | destilador solar / condensador solar | M | — | |
| ⚠️ reclamation cist | **cista de reaproveitamento** | F | cista de recuperação | "cista" = caixão de pedra (arqueologia) |
| ⚠️ chromeling signal relay | retransmissor de sinal dos chromelings | M | — | "chromeling" → ver lote D |

### 1.7 Tumba, sultões, santuários e estátuas

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| ⚠️ reliquary / melted reliquary | relicário / relicário derretido | M | — | |
| recoming reliquary | relicário da reascensão | M | — | glossário |
| sarcophagus / imperial sarcophagus | sarcófago / sarcófago imperial | M | — | |
| imperial sarcophagus of =sultan:1= | sarcófago imperial de =sultan:1= | M | — | token intacto (nome vem da Etapa 6) |
| crypt / tombstone / funerary urn | cripta / lápide / urna funerária | F | — | "lápide" já usado (Etapa 4) |
| ⚠️ Bell of Rest | **Sino do Repouso** | M | — | já usado nas mensagens fixas |
| shrine / ruined shrine | santuário / santuário em ruínas | M | — | "profanar um santuário" já usado |
| shrine to Girsh Agolgot (…Qon) | santuário de Girsh Agolgot | M | santuário a Girsh… | nomes Girsh = glossário seção 4 |
| shrine to Shug'ruith the Burrower | santuário de Shug'ruith, o Escavador | M | — | glossário |
| nephilim shrine | santuário nefilim | M | santuário dos nefilim | "nephilim" → ver lote D |
| ⚠️ shrine to Resheph + Epithet ", the Last Sultan" | santuário de Resheph + ", o Último Sultão" | M | — | |
| stone / marble statue | estátua de pedra / de mármore | F | — | |
| statue of (implanted) Eater | estátua de Devorador (implantado) | F | — | Devoradores = glossário |
| statue of Oboroqoru / of a deer | estátua de Oboroqoru / de um cervo | F | — | cervo = Keresh (Bey Lah) |
| ⚠️ statue of Nisroch, Bel, Shekhinah, Dagon, Carthax, Resheph | estátua de Nisroch… | F | — | Pais Argênteos: nomes mantidos |
| hologram of Eater / of Shekhinah / historic | holograma de Devorador / de Shekhinah / histórico | M | — | |
| ⚠️ sacred well | poço sagrado | M | — | Six Day Stilt (oferendas) |
| marble dais / chrome platform | estrado de mármore / plataforma de cromo | M / F | tablado | cromo → ver lote A |
| stone obelisk / stele / monolith | obelisco / estela / monólito de pedra | M / F / M | — | monumentos de vila |
| ceramic amphora / carved diptych | ânfora de cerâmica / díptico entalhado | F / M | — | |
| ⚠️ stone columbary | columbário de pedra | M | pombal de pedra | casinha de pássaros; = placa "Columbarium" de Yd |
| chrome sculpture / colossal orb | escultura de cromo / orbe colossal | F / M | — | |
| sign | placa | F | tabuleta | textos na seção 3 |

### 1.8 Missão do golem

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| ⚠️ mound of scrap and clay | monte de sucata e barro | M | monte de sucata e argila | onde Pax Klanq cria o golem |
| support beam / exit hatch | viga de sustentação / escotilha de saída | F | — | exit hatch tem iArticle "" (manter vazio) |
| pilot seat / passenger seat / pilot console | assento do piloto / do passageiro / console do piloto | M | — | |
| VehicleTerm "golem" | golem | M | — | ver lote D |

### 1.9 Exemplos montados (com o motor de nomes)

- "uma porta de segurança fundida quebrada" (porta F → *quebrada*).
- "o Portão da Morte"; "um portal em ruínas"; "uma cadeira {{K|grav}}".
- "um cadeirurso ensanguentado" / "uma poltrona-do-mar molhada".
- "uma {{c|estação de bombeamento}} {{W|solar}}"; "uma usina de {{C|fusão}}".
- "um relógio de Barathrum com {{Y|pêndulo}} de {{M|Q Girl}}" (EN: "Barathrum clock with {{M|Q Girl}} {{Y|pendulum}}").
- "um espumador hidráulico de latão"; "o sarcófago imperial de Resheph".
- "cortinas de borracha" (sem artigo indefinido, `massNoun`); "restos fossilizados".

### 1.10 Termos de outros lotes usados aqui

Materiais (cromo, latão, bronze, mármore, ferro, aço, madeira, vidro, fulerita) e "gigantic" → **lote A**; chromeling,
golem, nephilim, glowcrow → **lote D**; Barathrum, Q Girl, Mehmet, K4K5, Pax Klanq, Barathrumitas, Mecanimistas,
Many Eyes, Goek/Mak/Geeub, Nuntu, dromads → **lote E**; maçã-estrela (starapple), lah, matz, vinha-d'água → **lote F**;
Grit Gate, Six Day Stilt, Omonporch, Yd Freehold, Kyakukya, Ezra, Joppa, Rio Svy, Mar do Deus Fumegante → **lote H**.

## 2. Pesquisa de lore (wiki.cavesofqud.com, 2026-12-12)

| EN | O que é no jogo (wiki) | Proposta | Alternativa | Página da wiki |
| :--- | :--- | :--- | :--- | :--- |
| Bell of Rest | Na Tumba dos Devoradores, toca a cada 300 turnos e teletransporta quem tem a Marca da Morte para um "Place of Rest" | **Sino do Repouso** (já no mod) | Sino do Descanso | Bell of Rest; Tomb of the Eaters |
| Death Gate / Life Gate | "Twin Gates" de bronze em Omonporch, entradas trancadas da Tumba | **Portão da Morte / da Vida** | Porta da Morte | Death Gate; Life Gate; Omonporch |
| Gate to Brightsheol | Brightsheol (Bright + Sheol) fica no "Thin World"; entra-se pela tumba inacabada | **Portão de Brightsheol** (nome mantido, como no mod) | Portal de Brightsheol | Thin World |
| Ring Gate | Portal de teleporte com anéis helicoidais ("Here becomes there") | **portal** | portão | (descrição do jogo) |
| reliquary | Guarda heranças e bens funerários de um Devorador; o conteúdo depende da casta da família da cripta | **relicário** | — | Reliquary; Tomb of the Eaters |
| recoming nook / vessel of the First Sip | Em Gyl: recompositor + relicário da reascensão + cântaro; o jogador "reascende" depois de Brightsheol | **cântaro do Primeiro Gole** | vasilha do Primeiro Gole | Gyl; Vessel of the First Sip |
| chairbear / bedger | Móveis **vivos** em forma de urso e de texugo; sangram gel, deixam cadáver de urso, podem ser animados | **cadeirurso / camaxugo** | cadeira-urso / cama-texugo | Chairbear; Bedger |
| starmchair | Estrela-do-mar empalhada em forma de almofada; animável | **poltrona-do-mar** | estrelotrona | Starmchair |
| scrapasan chair | Cesto em tigela de retalhos ("papasan" de sucata) | **cadeira sucatasan** | papasan de sucata | Scrapasan chair |
| kline | Divã grego dos banquetes ("convivia", "klinai") no limiar entre Moghra'yi e o Fuso | **kline** | leito de banquete | Kline |
| carcass kneader | Cadeira de massagem com virabrequim que "sova" o traseiro | **sova-carcaças** | massageadora de carcaças | Carcass kneader |
| peptic / hyperbiotic | Peptic: plástico branco para digestão e humores. Hyperbiotic: microrreatores que curam quem descansa | **péptico / hiperbiótico** | — | Peptic bed; Hyperbiotic bed |
| Barathrum clock | Inventado por Barathrum (Grit Gate); barões da água o usavam para medir reservatórios; versão com pêndulo de Q Girl | **relógio de Barathrum** | — | Barathrum clock; Q Girl |
| brass foaminator | Máquina que "faria espuma"; o techscan mostra o sistema "FoamSystems" | **espumador de latão** | espumificador | Brass foaminator |
| electrodicus | Arco elétrico decorativo (escada de Jacó); só consome carga | **eletrodicus** | electrodicus | Electrodicus |
| quantum rippler | Estabiliza o espaço-tempo; implode com estabilização de realidade (explosão de fluxo de nêutrons) | **ondulador quântico** | — | Quantum rippler |
| norm core | Cristaliza o espaço-tempo nas linhas ley; "condensado de normalidade" (trocadilho com *normcore*) | **núcleo de normalidade** | norm core | Norm core mk I |
| reshaping nook | Nicho da ascensão "esvaziado" e reaproveitado para remodelar (fermentação de escória solar) | **nicho de remodelagem** | nicho da remodelagem | Reshaping nook |
| psionic sarcophagus | +10 níveis às mutações mentais de quem está dentro; pedra de um mundo de "estrela sombria" (ligado a Ptoh?) | **sarcófago psiônico** | — | Psionic sarcophagus |
| reclamation cist | Processa cadáveres/membros de Sangue-Puro em cubos de comida e retira cibernéticos | **cista de reaproveitamento** | cista de recuperação | Reclamation cist |
| chromeling signal relay | Transmite os "primitivos de comportamento" dos chromelings de Grit Gate | **retransmissor de sinal dos chromelings** | — | Chromeling signal relay; Chromeling |
| mound of scrap and clay | Onde Pax Klanq molda o Golem (companheiro e veículo, missão "The Golem") | **monte de sucata e barro** | …e argila | Mound of scrap and clay; Golem |
| sacred well | Centro do Six Day Stilt: oferenda de artefatos dá reputação com os Mecanimistas | **poço sagrado** | — | Sacred well |
| Shekhinah, Nisroch… (estátuas) | Os seis **Argent Fathers** do Mecanimismo; Resheph também é sultão | nomes mantidos; Argent Fathers → **Pais Argênteos** (Etapa 4 já usa "Pai Argênteo") | Pais de Prata | Argent Fathers; Shekhinah; Nisroch |
| Kasaphescence (descr. de Shekhinah) | Deusa mecanimista, origem do metal; "Edification" = quando os Pais a moldaram | **Kasaphescência**; Edification → **Edificação** | Kasaphescence (mantido) | Kasaphescence |
| Last Sultan (Resheph) | Último sultão de Qud; santuário em Joppa | **o Último Sultão** | — | (Reputation/Resheph; descr. do jogo) |
| Tongue and Cheek / Hot and Spiny | Pratos típicos do Yd Freehold e dos peregrinos do Stilt; nomes vêm do C# (`TongueAndCheek.cs`) | **Língua e Bochecha / Picante e Espinhento** | Ardido e Espinhudo | Tongue and Cheek; Hot and Spiny |
| Many Eyes | Galgal ancião fundador do Yd Freehold (placa da sala dele) | **Muitos Olhos** (se o lote E traduzir o nome) | Many Eyes | Many Eyes; Yd Freehold |
| K4K5 / Tungsten King | Rei-robô de Qud ("889 - 873 PP" no livro de reis), saído da caverna Siloam (`Books.xml`) | K4K5 mantido; **Rei de Tungstênio** | — | (sem página; livro de reis) |
| Keresh (estátua do cervo) | Estátua em Bey Lah, placa com "K R S H" | nome mantido; "statue of a deer" → **estátua de um cervo** | — | (sem página; `BeyLah.rpm`) |

## 3. Notas de gramática, tags e textos

**Gênero e `{g:o:a:e}`.** Os nomes deste lote têm adjetivo fixo (fundida, ornamentado, em ruínas) e não precisam de
`{g}`: o gênero do núcleo vai em `<xtagGrammar Gender>`. Plurais: `restos fossilizados`, `restos de fogueira`,
`sinos retangulares` (MP), `cortinas de borracha` (FP, manter `massNoun="true"`). `iArticle="the"` → `"o"` (Portões da
Morte/Vida, portal); `iArticle=""` da escotilha fica vazio.

**Cores que mudam de posição:** `{{w|wooden}} X` → `X de {{w|madeira}}`; `{{W|solar}} {{c|pumping station}}` →
`{{c|estação de bombeamento}} {{W|solar}}`; `{{r|rust}}-chewed locker` → `armário roído pela {{r|ferrugem}}`;
`Barathrum clock with {{M|Q Girl}} {{Y|pendulum}}` → `relógio de Barathrum com {{Y|pêndulo}} de {{M|Q Girl}}`;
`{{K|grav}} chair` → `cadeira {{K|grav}}`; `{{B|hydraulic}} X` → `irrigador {{B|hidráulico}}` / `turbina {{B|hidráulica}}`
(concordância escrita no próprio nome).

**Tags que alimentam outros sistemas (traduzir agora no formato que o consumidor usa):**
- `NameForStatus` (aparece no techscan: "FoamSystems: operacional"): seguir o precedente de `Items.Cybernetics.xml`
  (Title Case com espaços): Intercom → Interfone, ServoMotors → Servomotores, FoamSystems → Sistemas de Espuma,
  Gearbox → Caixa de Engrenagens, ErgonomicAdaptations → Adaptações Ergonômicas, PsiAmp → Amplificador Psi,
  FluxCapacitor → Capacitor de Fluxo, PilotLight → Chama-Piloto…
- `Container Preposition="on"` → **"em cima"** (a frase da Etapa 4 é "Não há nada =preposition=."; o padrão "in" virou
  "dentro"). ⚠️ Achado: `Container.cs` testa `Preposition == "in"` para escolher "Abrindo"/"Examinando"; com "dentro"
  traduzido, todo recipiente mostra "Examinando" — corrigir depois com patch ou mantendo o teste no C#.
- `ZoneLandmarkObject Preposition="by"` → **"junto a"** (o nome entra depois; contração "junto ao" depende do motor).
- `QuestableVerb` (missões dinâmicas de vila: "Viaje até X e =verb= =item.the.basename=."): infinitivo + preposição:
  enter → entrar em; sit on → sentar em; sleep on/in → dormir em; put something on/in → colocar algo em;
  pray at,desecrate → rezar em,profanar; drink from → beber de; cook at → cozinhar em; smoke from → fumar de;
  open,close → abrir,fechar. "em a cadeira" precisa da contração na Etapa 5 (ver decisão 5).
- `HeroNameTitleDescriptor` / `HeroNameTitleClientele` (móvel animado vira herói: honorífico "=descriptor=", epíteto
  "the =descriptor=", título extra "friend to =clientele="; templates em `Naming.xml`, Etapa 6). ~45 listas; ex.:
  Lumpy → Encaroçad{g:o:a:e}; Healer → Curador / Curadora; the Weary → os Cansados; millers → moleiros (ver decisões 3–4).
- `xtagTextFragments Skin/PoeticFeatures` (descrições procedurais de vila/querubins): substantivos sem artigo
  ("estatura imponente, espinhos ameaçadores, clausura sufocante"; Skin "spikes" → "espinhos").
- `WorshippedAs` (Agolgot, Resheph, Shekhinah, Keresh…): nomes próprios, manter. `PresetMealMessage` dos fornos:
  "Comer o Mingau.", "Comer um pouco de Língua e Bochecha.", "Beber sidra quente de cogumelo." — o nome do prato tem de
  bater com o C# (`HotandSpiny.cs` etc.) e com o lote F.

**Entra agora × espera a Etapa 6:**
- Agora: todos os nomes (santuário, sarcófago imperial de =sultan:N=, lápide, porta da cripta, monumento), as descrições
  fixas (relicário do sultão, Shekhinah, estátuas), o epíteto "o Último Sultão" e os textos dos monumentos de Kyakukya e
  Yd ("Este objeto é um monumento a uma cena da história de {{M|Kyakukya}}…"; Beetle Moon → Lua do Besouro, the Gyre →
  o Giro, Ape Saad Oboroqoru → o Símio Saad Oboroqoru).
- Etapa 6: descrições vazias que o jogo gera (`SultanShrine`, `Village Monument`, `Tombstone`, placas de cripta com o nome
  da família), os nomes de sultão do token `=sultan:N=`, os templates que usam HeroNameTitle*. `Random Statue`:
  manter `*material*` e `*creature.a**creature*` (o artigo "a/an" inglês vem do código — anotar para a Etapa 6).

**Textos das placas (`Chat Says`) — tom proposto: letreiro curto de feira, natural, mantendo as piadas.**

| EN | PT | EN | PT |
| :--- | :--- | :--- | :--- |
| Starapples and Cider | Maçãs-estrela e Sidra | Spiced Cider | Sidra Temperada |
| Apples. Yum. | Maçãs. Hum! | Books / Wisdom and Knowledge | Livros / Sabedoria e Conhecimento |
| Inkblots | Borrões de Tinta | Sweet Honey / Sticky Honey | Mel Doce / Mel Grudento |
| Beejuice | Suco de Abelha | Boots Here! / Boot and Shoe | Botas Aqui! / Botas e Sapatos |
| Shoemaker | Sapateiro | Hats and Caps | Chapéus e Bonés |
| Cover Your Frail Heads | Proteja Sua Frágil Cabeça | Stylish Hats / Stylish Cloaks | Chapéus Elegantes / Mantos Elegantes |
| Gloves and Mittens | Luvas e Mitenes | Fingercoats | Casacos para Dedos |
| Wear Gloves Now | Use Luvas Já | Cloaks and Capes | Mantos e Capas |
| Shawls, Mantles, and More | Xales, Mantéus e Mais | Vests and Mail | Coletes e Cotas de Malha |
| All Sorts of Armor | Armaduras de Todo Tipo | Chestpieces | Peitorais |
| Guns and Ammo / Guns! | Armas e Munição / Armas! | Pistols, Rifles, and More | Pistolas, Fuzis e Mais |
| Data Disks / Schematics | Discos de Dados / Esquemas | Build Your Own Artifacts | Monte Seus Próprios Artefatos |
| Exotic Liquids | Líquidos Exóticos | Jewels and Jewelry | Gemas e Joias |
| Bejeweled Wares | Artigos Cravejados | Gemstones and Jewelry | Pedras Preciosas e Joias |
| Mint Smoke and Wine | Fumo de Menta e Vinho | Waterpipe and Rest | Narguilé e Descanso |
| Smoke Lounge | Salão de Fumo | Explosives / Grenades and More | Explosivos / Granadas e Mais |
| Boomspheres | Bum-esferas | Apothecary / Simples | Botica / Símplices |
| Herbs and Tonics | Ervas e Tônicos | Foodstuffs / Sweet and Savory | Mantimentos / Doces e Salgados |
| Spicy Foods | Comidas Apimentadas | Preserved Foods | Conservas |
| Foods and Spices | Comidas e Temperos | Cooking Preparation | Preparos Culinários |
| Wine / Winemaker | Vinho / Vinhateiro | Grapewitch Brew | Beberagem da Bruxa-da-Uva |
| Cybernetics / Chrome Guts | Cibernéticos / Tripas de Cromo | Organs for Machine and Folk | Órgãos para Máquinas e Gente |
| Go Away (Argyve) | Vá Embora | To graveyard and shrine | Ao cemitério e ao santuário |
| ← To Ezra | ← Para Ezra | Salt Sundries | Miudezas de Sal |
| Fine Wares from the Consortium of Phyta | Finos Artigos do Consórcio de Phyta | Omonporch Gadget Repair | Conserto de Engenhocas de Omonporch |
| Consortium Tradepost | Entreposto do Consórcio | Common Mill | Moinho Comunitário |
| Yd: Columbarium / Living Quarters / Convalescence | Columbário / Alojamentos / Convalescença | Yd: Kitchen / Library / Market / Workshop / Salon | Cozinha / Biblioteca / Mercado / Oficina / Salão |
| Many Eyes | Muitos Olhos (ver lote E) | [indistinct scribbling.] | [rabiscos ilegíveis.] |
| [Shekhinah turns toward you, His arms wide.] | [Shekhinah se volta para você, de braços abertos.] (Ele maiúsculo) | | |

Descrições (`Short`): prosa rebuscada e poética no original; manter o registro (vocabulário erudito, frases longas),
sem modernizar. Pronomes divinos de Shekhinah com maiúscula (Ele/Seu), como Oboroqoru (glossário seção 6).

## 4. Decisões para o usuário

1. **Mobília viva (trocadilhos):** chairbear **cadeirurso** / poltronurso / cadeira-urso; bedger **camaxugo** /
   cama-texugo; starmchair **poltrona-do-mar** / estrelotrona; scrapasan **cadeira sucatasan** / papasan de sucata;
   carcass kneader **sova-carcaças** / massageadora de carcaças. *Recomendo as em negrito (preservam o jogo de palavras).*
2. **"Gate":** Portão da Morte/Vida e **Portão** de Brightsheol (portas físicas) × **portal** para o Ring Gate (teleporte).
   Alternativa: "portão" em todos. *Recomendo a distinção.*
3. **HeroNameTitleDescriptor (adjetivos do móvel herói):** (a) traduzir já com `{g:o:a:e}`/formas completas
   (Encaroçad{g:o:a:e}, Curador/Curadora) e testar na Etapa 6; (b) só masculino. *Recomendo (a).*
4. **HeroNameTitleClientele ("friend to =clientele="):** (a) valor sem preposição ("os Cansados", "moleiros") e o template
   da Etapa 6 resolve "amigo dos/de"; (b) embutir a preposição no valor ("dos Cansados", "de moleiros"). *Recomendo (b):
   não depende de contração no gerador de nomes.*
5. **QuestableVerb:** "rezar em" ou "orar em"? e a contração "em a cadeira" → "na cadeira" fica para a Etapa 5 (estender o
   motor de contrações ao diário). *Recomendo "rezar em" e a contração na Etapa 5.*
6. **Clay / mud:** clay → **barro** (jarro de barro, forno de barro, monte de sucata e barro) e mud → **lama**; ou clay →
   argila e mud → barro/taipa. *Recomendo barro/lama (mais natural no Brasil).*
7. **Placas:** tom adaptado com piadas (Casacos para Dedos, Bum-esferas, Símplices, Beberagem da Bruxa-da-Uva) ou literal.
   *Recomendo o adaptado da tabela.* "Smoke Lounge": Salão de Fumo ou **Fumódromo** (mais engraçado, mais moderno)?
8. **Termos mecanimistas nas descrições:** Argent Fathers → **Pais Argênteos**; Kasaphescence → **Kasaphescência** (como
   convalessência) ou manter; Edification → **Edificação**. (Dono provável: lote E / Etapa 5 — fixar aqui para todos.)
9. **norm core:** **núcleo de normalidade** (claro, coerente com "campo de normalidade") ou manter "norm core" (trocadilho).
10. **Palavras eruditas:** kline (manter), **mensa baixa**, **saltério**, **donzela de ferro**, jarra (ewer), cista — usar o
    termo erudito como o original ou trocar por "leito de banquete / mesa baixa / dulcimer / jarro / caixão"?
    *Recomendo o erudito (o texto do jogo é erudito de propósito), exceto ewer → "jarra".*
