# Etapa 3 — Lote F: Flora, fungos e comida — PROPOSTA DE TERMOS (**APROVADA em 2026-12-14**)

> **Status: APROVADA pelo usuário em 2026-12-14** (termos registrados em `GLOSSARIO.md` seção 7; todas as 10 decisões aprovadas conforme recomendado, com alinhamentos: `psychal gland` → **glândula psical**, `bop sponge / bop cheek` → **esponja balofa / bochecha balofa**, `glowpad` → **nenúfar-luzente**, `breathbeards` e `escorpioque` conforme Lote D). Pronta para tradução.

* **Volume:** 182 objetos / ~473 textos (`.decomp/etapa3_lotes/F_comida.tsv`).
* **Origem:** `Foods` (138 objetos: açougue, colheitas, conservas, charque, pastas de breathbeard, crescidos no corpo,
  tônicos coagulados), `Creatures` seções *Base plants* e *Base fungi* (10 objetos-base com fragmentos de texto),
  `Items` (34: cadáveres base/genéricos/únicos + 4 peças de açougue em "Shields, Tier 8").
* **Destino no mod:** `Base/Foods.xml`, `Base/Creatures.Flora.xml`, `Base/Items.Cadaveres.xml`.
* **Dono de vocabulário:** este lote fixa os **nomes de espécies de plantas e fungos** (também usados nos lotes D, E, H,
  I e nas receitas) e o **padrão "X corpse"**. Animais: **ver lote D** (formas abaixo são provisórias).
* ⚠️ = termo pesquisado na wiki (tabela de lore na seção 9). Gênero: do substantivo-núcleo em PT (M, F, MP, FP).

## 1. Padrões de montagem (valem para este e outros lotes)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| X corpse | **cadáver de X** | M | carcaça de X (F) | Gênero sempre de "cadáver": "um cadáver de cabra ensanguentado". Ver decisão 1 |
| *adj.* X corpse (charred goatfolk corpse) | **cadáver de X *adj.*** | M | cadáver *adj.* de X | Adjetivo no fim, igual ao motor: "cadáver de goatfolk carbonizado" |
| human corpse | **cadáver humano** | M | cadáver de humano | Única exceção: "humano" vira adjetivo |
| corpse of Slog | cadáver de Slog | M | — | Já está na ordem portuguesa |
| raw X meat | **carne crua de X** | F | — | Incontável (massNoun) |
| X jerky | **charque de X** | M | carne-seca de X (F) | Ver decisão 2 |
| X gland / elder X gland | **glândula de X** / glândula de X ancião | F | — | "elder X" = forma do lote D |
| X gland paste / concentrated … | **pasta de glândula de X** / **pasta concentrada de glândula de X** | F | — | |
| X jam (Preserves) | **geleia de X** | F | doce de X | |
| fermented / dried / sliced / crushed X | X **fermentado / seco / fatiado / triturado** (concorda com X) | — | — | Adjetivo depois; forma fixa no nome |
| congealed X (tônico) | **X coagulado(a)** | do tônico | X coalhado | Nome do tônico: ver lote C |
| X heart / haunch / tail / legs | **coração / pernil / cauda / patas de X** | M / M / F / FP | — | "legs" de caranguejo = **patas** |
| X pelt / shell / mandible | **pele / carapaça / mandíbula de X** | F | pelego (pele) | |
| X seed / stem / tuber / petals | **semente / talo / tubérculo / pétalas de X** | F / M / M / FP | caule (stem) | |
| clump / bundle / hunk / drop of X | **tufo / feixe / naco / gota de X** | M / M / M / F | maço (bundle) | |

## 2. Espécies de plantas (dono: lote F)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| watervine / gnawed watervine | **vinha-d'água** / vinha-d'água roída | F | — | Já decidido (glossário §2) |
| brinestalk | **talo-salino** | M | — | Já decidido |
| ⚠️ dogthorn tree | **espinheiro-cão** | M | árvore-espinho-de-cão | Eco de *hawthorn* (espinheiro) |
| ⚠️ witchwood tree / witchwood bark | **pau-de-bruxa** / casca de pau-de-bruxa | M / F | lenho-de-bruxa | Molde "pau-brasil, pau-ferro". Decisão 4 |
| ⚠️ glitchwood tree | **pau-de-falha** | M | lenho-glitch | Trocadilho *witch→glitch*. Decisão 4 |
| ⚠️ starapple tree | **macieira-estrela** | F | — | Fruto: maçã-estrela |
| banana tree | **bananeira** | F | — | |
| swarmshade tree | **sombra-de-enxame** | F | árvore-enxame | "shade" como nome de árvore, igual a *moon-and-sun shade* (lote I: sombra-de-lua-e-sol) |
| diacalyptus tree | **diacalipto** | M | — | Molde "eucalipto"; Mayor Haddas é um deles |
| shimscale mangrove tree | **mangue-de-escama-cintilante** | M | mangue-cintilante | *shim(mer)* + *scale* |
| ziv bough | **galho-de-ziv** | M | ramo-de-ziv | *ziv* = "esplendor" (hebraico), mantido |
| star palm | **palmeira-estrela** | F | — | |
| nimbus beam | **viga-nimbo** | F | trave-nimbo | "beam" = viga de madeira (minarete) |
| nachash tree | **árvore-nachash** | F | — | *nachash* = serpente (hebraico); mantido |
| ⚠️ n-ary tree | **árvore n-ária** | F | — | Termo real de computação em PT |
| ⚠️ icosahedar | **icosacedro** | M | icosaedar | icosaedro + cedro (trocadilho preservado) |
| sunflower | **girassol** | M | — | |
| fractus (pl. fracti) ⚠️ | **fractus** (pl. **fracti**) | M | fractacto | fractal + cactus; decisão 7 |
| ⚠️ dreadroot | **raiz-do-pavor** | F | raiz-medonha | Mesma planta que o lah (lore) |
| ⚠️ lah / lahbloom / feral lah | **lah** / **flor-de-lah** / **lah selvagem** | F | lahflor | "Lah" dá nome a Bey Lah: mantido |
| ⚠️ yuckwheat | **trigo-eca** | M | trigo-amargo / trigo-careta | *buckwheat* + *yuck*; decisão 3 |
| ⚠️ yonderbrush | **moita-de-acolá** | F | moita-do-além | "yonder" arcaico = "acolá"; decisão 5 |
| ⚠️ lagroot | **raiz-lag** | F | raiz-lerda | Pisar nela põe habilidades em recarga ("lag"); decisão 8 |
| ⚠️ urberry bush | **urbagueira** | F | arbusto de urbaga | Molde "goiabeira" |
| ⚠️ noisegrass | **capim-ruído** | M | capim-chiado | Decisão 9 |
| scumgrass | **capim-escuma** | M | capim-limo | Absorve líquidos |
| ⚠️ grave moss | **musgo-de-sepultura** | M | musgo-tumular | Tumba dos Devoradores |
| stillvine | **vinha-quieta** | F | trepadeira-quieta | Mesmo molde de vinha-d'água |
| vantabloom / vantabud | **vantaflor** / **vantabotão** | F / M | — | vantaflor já decidido |
| ⚠️ arsplice hyphae | **hifas de arsplice** | FP | arsemenda | "arsplice" mantido |
| ⚠️ bop sponge / tunnel sponge | **esponja-bop** / esponja-de-túnel | F | — | |
| yempuris phi | **yempuris phi** | M | — | Nome científico inventado |

**Plantas-criatura** (objetos nos lotes D/E; o nome da espécie é deste lote):

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| ⚠️ qudzu / qudzu frond | **qudzu** / fronde | M / F | — | Trocadilho com kudzu; Q de Qud |
| ⚠️ jilted lover / lover's blossom | **amante rejeitado** / **flor-do-amante** | M / F | amante desprezado | |
| ⚠️ livid creeper | **trepadeira lívida** | F | — | "lívido" = roxo de hematoma **e** furioso, igual ao inglês |
| prickler | **picão** | M | espinhenta (F) | Nome popular de planta espinhenta |
| glowpad | **nenúfar-lume** | M | folha-lume | Folha flutuante luminosa |
| thirst thistle | **cardo-da-sede** | M | — | thistle = cardo |
| seed-spitting vine / spitting plant | **trepadeira cuspidora de sementes** / **planta cuspidora** | F | — | Glossário: *Seed Spitter* = Cuspidor de Sementes |
| young / holographic ivory | **marfim jovem** / marfim holográfico | M | broto de marfim | |
| lurking / holographic beth | **beth à espreita** / beth holográfica | F | — | "beth" mantido |
| irritable palm | **palmeira irritadiça** | F | — | |
| ⚠️ red death dacca | **dacca-morte-rubra** | F | dacca da Morte Rubra | dacca = banana vermelha; "unbananas" → "desbananas" |
| tumbling pod | **vagem rolante** | F | — | Filhote explosivo do lah selvagem |
| sprouting orb | **orbe germinante** | M | — | |
| asphodelyte | **asfodelita** | M | — | asfódelo (flor); Asphodel: ver lote E |
| liquidlichen | **líquen-líquido** | M | — | |
| tongue tyrant / dreamcrungle | tirano-língua / dreamcrungle | M | — | Já no glossário §4 |

## 3. Espécies de fungos (dono: lote F)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| fungus / mushroom / shroom | **fungo** / **cogumelo** | M | — | "-shroom" em compostos → "cogumelo-" |
| ⚠️ hoarshroom / luminous hoarshroom | **cogumelo-geada** / cogumelo-geada luminoso | M | geadumelo | hoar (geada) + shroom |
| brightshroom | **cogumelo-lume** | M | cogumelo-brilho | A wiki chama de *earthlamp* |
| ⚠️ elcatl / Godshroom cap "Eater's flesh" | **elcatl** / **carne de Devorador** | M / F | — | Eco de *teonanácatl* ("carne dos deuses") |
| ⚠️ spotted shagspook | **fantasma-felpudo pintado** | M | assombração-felpuda pintada (F) | shag (felpudo) + spook |
| ⚠️ dandy cap | **chapéu-janota** | M | chapéu-almofadinha | cap = chapéu do cogumelo |
| ⚠️ brooding puff (gold/azure/rose/jade) | **bufa taciturna** (bufa-dourada / -anil / -rosa / -jade taciturna) | F | baforeira taciturna | "bufa-de-lobo" é o nome popular do *puffball*; decisão 6 |
| yyffur (citado na torta) | **yyffur** | M | — | Nome inventado, mantido |
| plump / smoldered mushroom | **cogumelo rechonchudo** / **cogumelo abrasado** | M | cogumelo chamuscado | |
| Categorias (cherubs, golems, Mutated*) | árvore (F), arbusto (M), flor (F), trepadeira (F), suculenta (F), raiz (F), capim (M), fungo (M), líquen (M), musgo (M), cacto (M) | — | grama (F) para *grass* | Glossário §3 já tem Arbusto/Flor/Árvore/Trepadeira |

## 4. Frutos, colheitas e comidas

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| ⚠️ starapple / starapple jam | **maçã-estrela** / geleia de maçã-estrela | F | — | Não usar "caimito" (outra fruta real) |
| ⚠️ spine fruit / spine fruit jam | **fruta-espinho** / geleia de fruta-espinho | F | fruto-espinho (M) | Fruto do fractus |
| banana / sun-dried banana | **banana** / **banana-passa** | F | banana seca | "banana-passa" é o termo real |
| ⚠️ urberry | **urbaga** | F | protobaga | "ur-" = primordial; "Prototypically delicious" |
| ripe cucumber / pickles | **pepino maduro** / **picles** | M / MP | — | |
| ⚠️ rubber tree seed | **semente de seringueira** | F | — | rubber tree = seringueira (BR) |
| ⚠️ arsplice seed | **semente de arsplice** | F | — | |
| ⚠️ yondercane / fermented yondercane | **cana-de-acolá** / cana-de-acolá fermentada | F | cana-do-além | Teleporta quem come |
| ⚠️ vinewafer / vinewafer sheaf | **bolacha-de-vinha** / feixe de bolachas-de-vinha | F / M | pastilha-de-vinha | Folhas da vinha-d'água |
| dreadroot / lagroot tuber | **tubérculo de raiz-do-pavor** / **de raiz-lag** | M | — | |
| mashed lag | **purê de lag** | M | purê de raiz-lag | |
| yuckwheat stem (fermented) | **talo de trigo-eca** (fermentado) | M | — | |
| qudzu stem | **talo de qudzu** | M | — | |
| lah petals / dried lah petals | **pétalas de lah** / pétalas de lah secas | FP | — | |
| vanta petals / dried | **pétalas de vanta** / pétalas de vanta secas | FP | — | |
| clump of / crushed grave moss | **tufo de musgo-de-sepultura** / musgo-de-sepultura triturado | M | — | |
| bundle of noisegrass | **feixe de capim-ruído** | M | — | |
| witchwood bark (objeto no lote C) | **casca de pau-de-bruxa** | F | — | Nome definido aqui |
| ⚠️ crystal of Eve | **cristal de Eva** | M | — | |
| mirror shard / mirror dust | **caco de espelho** / **pó de espelho** | M | — | |
| ⚠️ bop cheek / sliced bop cheek | **bochecha de bop** / bochecha de bop fatiada | F | — | |
| pickled mushrooms | **cogumelos em conserva** | MP | — | |
| freeze-dried hoarshrooms | **cogumelos-geada liofilizados** | MP | — | |
| ⚠️ humble pie | **torta da humildade** | F | torta de engolir sapo | Expressão "eat humble pie" |
| ⚠️ taco suprema | **taco suprema** | M | taco supremo | Pseudo-espanhol do original, mantido |
| hunk of cheese | **naco de queijo** | M | — | |
| ⚠️ canned Have-It-All | **Tem-de-Tudo enlatado** | M | — | Marca: nome próprio com maiúsculas |
| ⚠️ crusty loaf | **pão crocante** | M | pão casqueiro / filão | |
| Ekuemekiyyen greens | **verduras de Ekuemekiyye** | FP | — | Arcologia do glossário §3 |
| ⚠️ food cube | **cubo alimentar** | M | cubo de comida | |
| wild rice | **arroz selvagem** | M | — | |
| dream smoke | **fumaça-de-sonho** | F | fumaça onírica | De um dreamcrungle |
| starch / lignin | **amido** / **lignina** | M / F | — | Crescidos no corpo (Pele Fotossintética) |

## 5. Açougue (partes e preparos)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| ⚠️ tongue twist / fermented tongue | **trava-língua** / **língua fermentada** | M / F | trança de línguas | Trocadilho *tongue twister*. Decisão 10 |
| fire ant gaster / … paste | **gáster de formiga-de-fogo** / pasta de gáster… | M | abdômen | "gáster" é o termo da entomologia |
| spark tick scutum / spark tick plasma | **escudo dorsal de carrapato-faísca** / **plasma de carrapato-faísca** | M | escuto | Evita só "escudo" (armas de defesa) |
| voider gland (paste) | **glândula de voider** | F | — | Animal: ver lote D |
| ⚠️ psychal gland (paste) | **glândula psíquica** | F | glândula psical | De devorador de memórias; decisão 10 |
| compacted bone matter / bone meal | **matéria óssea compactada** / **farinha de osso** | F | — | De verme-de-osso |
| salthopper chip / mandible | **lasca de X** / **mandíbula de X** | F | salgadinho de X | |
| phase silk | **seda de fase** | F | — | |
| albino / ogre ape pelt; eyeless crab shell | **pele de X** / **carapaça de X** | F | — | |
| cured dawnglider tail | **cauda curada de X** | F | — | |
| eyeless (king) crab legs | **patas de X** | FP | — | |

**Animais citados (ver lote D; forma provisória):** bear **urso**, pig **porco**, boar **javali**, barkbiter **morde-casca**,
beetle **besouro**, goat **cabra**, scorpiock **scorpiock**, frog **sapo** (glossário), fish **peixe**, worm **verme**,
croc **crocodilo**, crab **caranguejo**, dawnglider **planador-da-aurora**, albino / ogre ape **símio albino / símio-ogro**,
black puma **puma-negro**, eyeless (king) crab **caranguejo-cego / caranguejo-rei-cego**, fire ant **formiga-de-fogo**,
spark tick **carrapato-faísca**, voider **voider**, memory eater **devorador de memórias** (glossário), bone worm
**verme-de-osso**, salthopper **gafanhoto-do-sal**, phase spider **aranha de fase**. Breathbeards (glândulas e pastas daqui):
flame- / sleet- / tart- / null- / gall- / dream- / still- / mazebeard → **barba-de-chama / -de-granizo / -azeda / -nula /
-de-fel / -de-sonho / -quieta / -labirinto** (puro chute; o lote D decide).

## 6. Tônicos coagulados (nomes dos tônicos: ver lote C)

`congealed {{shade|shade oil}}` → `{{shade|óleo de sombra}} coagulado` — o adjetivo concorda com o tônico, então cada um
depende do gênero que o lote C fixar (blaze, salve, hulk honey, skulk, love, rubbergum). Próprios deste lote:
**soul curd → coalhada de alma** (F; de ubernostrum; alt. "coalho de alma") e **drop of nectar → gota de néctar** (F).

## 7. Cadáveres e restos

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| corpse (base) | **cadáver** | M | — | Categoria de inventário "Corpses" → Cadáveres |
| charred / mangled / fresh corpse | **cadáver carbonizado / mutilado / fresco** | M | — | |
| mummified corpse (Ancient Corpse) | **cadáver mumificado** | M | — | |
| moldering corpse | **cadáver mofado** | M | cadáver bolorento | Combina com "Tem gosto de mofo" |
| bones / ancient bones | **ossos** / **ossos antigos** | MP | — | |
| tar-encrusted bones | **ossos incrustados de piche** | MP | — | Glossário §7: piche |
| ashes | **cinzas** | FP | — | adjunctNoun "pile" → **monte** |
| human remains | **restos humanos** | MP | restos mortais | |
| ⚠️ flattened remains (Skref) | **restos achatados** | MP | — | |

## 8. Exemplos montados (não precisam de aprovação própria)

* `{{r|raw bear meat}}` → `{{r|carne crua de urso}}` · `{{W|barkbiter jerky}}` → `{{W|charque de morde-casca}}`
* `{{R|concentrated flamebeard gland paste}}` → `{{R|pasta concentrada de glândula de barba-de-chama}}`
* `{{K|black puma}} haunch` → `pernil de {{K|puma-negro}}` (a cor acompanha a palavra que mudou de lugar)
* `{{C|luminous}} hoarshroom` → `cogumelo-geada {{C|luminoso}}` · `{{m-M-m-M sequence|wild}} rice` → `arroz {{m-M-m-M sequence|selvagem}}`
* `dried {{lah|lah petals}}` → `{{lah|pétalas de lah}} secas` · `clump of {{C|grave moss}}` → `tufo de {{C|musgo-de-sepultura}}`
* `{{C-C-c-m-m-c-C-C sequence|arsplice}} seed` → `semente de {{C-C-c-m-m-c-C-C sequence|arsplice}}`
* `congealed {{G|hulk}} {{w|honey}}` → `{{w|mel}} {{G|hulk}} coagulado` (se o lote C mantiver "hulk")
* Motor: croc corpse + sangue → "um cadáver de crocodilo ensanguentado"; starapple tree molhada → "uma macieira-estrela molhada".

## 9. Pesquisa de lore (wiki.cavesofqud.com, consultas de 2026-12-12; descrições do jogo também usadas)

| EN | O que é no jogo (wiki) | Proposta | Alternativa | Página da wiki |
| :--- | :--- | :--- | :--- | :--- |
| dogthorn tree | Árvore comum de cânions e campos de flores; casca em espinhos, folhas fedidas | espinheiro-cão | árvore-espinho-de-cão | `/wiki/Dogthorn_tree` |
| witchwood tree / bark | Casca vermelha (madura, 1:75) cura 21–24 PV, mas pode **confundir**; vendida por boticários | pau-de-bruxa | lenho-de-bruxa | `/wiki/Witchwood_tree`, `/wiki/Witchwood_bark` |
| starapple | Fruto vermelho de árvores de selva/colinas; fazendeiros de maçã vendem; caroço em quincunce | maçã-estrela | — | `/wiki/Starapple`, `/wiki/Starapple_tree` |
| yuckwheat stem | Gosto horrível, mas cura confusão e veneno e ajuda contra glotrot; crianças choram ao provar | trigo-eca | trigo-amargo | `/wiki/Yuckwheat_stem` |
| qudzu | Planta de parede que **enferruja** metal; zonas com "rust" no nome | qudzu | — | `/wiki/Qudzu` |
| lahbloom / dreadroot / feral lah | Segundo Agate Severance Star, raiz-do-pavor e lah são **a mesma planta** (sem pétalas); lah selvagem tem aura de medo e solta vagens explosivas | flor-de-lah / raiz-do-pavor / lah selvagem | — | `/wiki/Lahbloom`, `/wiki/Dreadroot`, `/wiki/Feral_lah` |
| urberry | Cura 100 PV na hora e enche o estômago; "ur-buds" no arbusto | urbaga | protobaga | `/wiki/Urberry` |
| yondercane / yonderbrush | A moita teleporta quem pisa; a cana teleporta quem come ("It tastes like far away") | cana-/moita-de-acolá | -do-além | `/wiki/Yondercane`, `/wiki/Yonderbrush` |
| lagroot | Escondida; pisar nela põe todas as habilidades em recarga por 10 turnos | raiz-lag | raiz-lerda | `/wiki/Lagroot` |
| vinewafer | Colhida da vinha-d'água; hidrata (+500), não sacia | bolacha-de-vinha | pastilha-de-vinha | `/wiki/Vinewafer` |
| fractus / spine fruit | Planta espinhenta das Stiltgrounds ("prickly peano patch": curva de Peano = fractal); fere quem pisa | fractus / fruta-espinho | fractacto | `/wiki/Fractus`, `/wiki/Spine_fruit` |
| luminous hoarshroom | Fungo de Bethesda Susa (gelo); ao comer dá luz, resistência ao frio e imunidade a veneno | cogumelo-geada luminoso | — | `/wiki/Luminous_hoarshroom` |
| elcatl / Eater's flesh | Cogumelo no centro da Rainbow Wood; comer faz **cintilar**, passo da missão de Pax Klanq. "Is this the flesh of gods?" | elcatl / carne de Devorador | — | `/wiki/Elcatl`, `/wiki/Eater%27s_flesh` |
| grave moss | Musgo das catacumbas da Tumba dos Devoradores; com sangue fica perigoso; queimado solta cinza óssea | musgo-de-sepultura | musgo-tumular | `/wiki/Grave_moss` |
| arsplice seed | Raríssima, do Recife de Paládio; cura total + recuperação; usada no injetor de néctar | semente de arsplice | — | `/wiki/Arsplice_seed` |
| bop cheek | Colhida da esponja-bop; comer faz **pular** duas vezes; conta como carne | bochecha de bop | — | `/wiki/Bop_cheek` |
| noisegrass | Capim da Moon Stair; "quantiza" potencial; "It tastes of fuzz" | capim-ruído | capim-chiado | `/wiki/Noisegrass` |
| humble pie | Reduz Ego em 1 para sempre; útil a espers; idioma inglês "eat humble pie" | torta da humildade | torta de engolir sapo | `/wiki/Humble_pie` |
| tongue twist | Três línguas trançadas (de tirano-língua); comer dispara uma Língua Pegajosa | trava-língua | trança de línguas | `/wiki/Tongue_twist` |
| psychal gland | De devoradores de memórias; comer dá 1–3 segredos | glândula psíquica | glândula psical | `/wiki/Psychal_gland` |
| rubber tree seed | A wiki nota que não existe seringueira no jogo; ingrediente do injetor de borrachiclete | semente de seringueira | — | `/wiki/Rubber_tree_seed` |
| crystal of Eve | Zera recargas mentais; colhido de raiz cristalina jovem na Moon Stair | cristal de Eva | — | `/wiki/Crystal_of_Eve` |
| canned Have-It-All / food cube | Ingredientes de efeito aleatório; cubo é ração dos Sangues-Puros de Ibul | Tem-de-Tudo enlatado / cubo alimentar | — | `/wiki/Canned_Have-It-All`, `/wiki/Food_cube` |
| taco suprema | Comida de luxo sem peso; antes dizia "Usted ama el tacos!" | taco suprema | taco supremo | `/wiki/Taco_suprema` |
| red death dacca | Árvore dos bananais que engole presas; "red hands" | dacca-morte-rubra | — | `/wiki/Red_death_dacca` |
| jilted lover / livid creeper | Trepadeiras que agarram; 2% soltam lover's blossom (injetores de amor e ubernostrum) | amante rejeitado / trepadeira lívida | — | `/wiki/Jilted_lover`, `/wiki/Lover%27s_blossom` |
| brooding puffs | Fungos infecciosos de quatro cores que "respiram" e soltam esporos | bufa-X taciturna | baforeira | `/wiki/Brooding_puff` |
| spotted shagspook / dandy cap | Fungos-árvore dos biomas fúngicos, coloridos pelos weeps vizinhos | fantasma-felpudo pintado / chapéu-janota | — | `/wiki/Spotted_shagspook`, `/wiki/Dandy_cap` |
| flattened remains | Corpo de Skref no pântano salgado com asas mecânicas quebradas (Ícaro: "vainglorious") | restos achatados | — | `/wiki/Flattened_remains` |
| icosahedar / n-ary tree | Sem descrição na wiki; descrições do jogo: "algebraic tubers", "platonic dew"; galhos que se bifurcam | icosacedro / árvore n-ária | — | `/wiki/Icosahedar`, `/wiki/N-ary_tree` |

Não encontrados na wiki: **Beetle Moon** (citada nas façanhas de comer: proposta "Lua-Besouro") e **yyffur** (mantido).

## 10. Notas de gramática

* **`{g:o:a:e}`**: os nomes fixos do lote usam a forma concreta (o gênero é conhecido). Precisam do marcador os textos
  aplicados a plantas e fungos de qualquer gênero: títulos de herói `HeroNameTitleWiseDescriptor`
  (Wise, Sage, Erudite, Sensible, Sophic, Leafy, Verduous, Flowery, Old, Ripe / Frilled, Pallid, Fecund, Sporulous →
  Sábi{g:o:a:e}, Sapiente, Erudit{g:o:a:e}, Sensat{g:o:a:e}, Sófic{g:o:a:e}, Frondos{g:o:a:e}, Verdejante, Florid{g:o:a:e},
  Velh{g:o:a:e}, Madur{g:o:a:e} / Franjad{g:o:a:e}, Pálid{g:o:a:e}, Fecund{g:o:a:e}, Esporulent{g:o:a:e}) e a atividade
  "being crawled over by insects" → "sendo percorrid{g:o:a:e} por insetos". "mayor-plant / elder-plant" → **planta-prefeita /
  planta-anciã**; "mayor-fungus / elder-fungus" → **fungo-prefeito / fungo-ancião**; sultan, monarch → sultão, monarca.
* **Incontáveis (massNoun=true):** carne crua (base Raw Meat), pétalas de lah e de vanta (e secas), bochecha de bop, matéria
  óssea compactada, torta da humildade, cogumelos em conserva, cogumelos-geada liofilizados, picles, verduras de
  Ekuemekiyye, cinzas. Os `massNoun=false` (feixe de bolachas, lasca, pão crocante, cubo alimentar) continuam contáveis.
  Base **Preservable**: `iArticle="some"` → **"um pouco de"**; `adjunctNoun="portion"` → **"porção"**; contador
  `[=number= =number.pluralize:serving=]` → "porção" (glossário: serving = porção).
* **Só no plural:** pétalas, picles, cogumelos, verduras, cinzas, ossos, restos, patas, hifas, fracti → `Gender="FP"/"MP"`.
* **Cores que mudam de posição:** `{{K|black puma}} haunch`, `{{C|luminous}} hoarshroom`, `{{m-M-m-M sequence|wild}} rice`,
  `dried {{lah|lah petals}}`, `clump of {{C|grave moss}}`, `{{…sequence|arsplice}} seed`, `congealed {{X|tônico}}`
  (todos os 9 tônicos), `congealed {{G|hulk}} {{w|honey}}`, `hunk of {{W|cheese}}`, `drop of {{nectar|nectar}}`.
* **Texto de regras** do cogumelo-geada (`Hoarshroom` Text): "Duração: 180-220 rodadas / Você emite luz em raio 2 / Nas 5
  primeiras rodadas após ingerir, você ganha 0,6 pontos de vida por nível (mínimo 3) a cada rodada / +20 de resistência ao
  frio / Você não pode ser envenenado". Torta: "-1 Ego permanently" → "-1 de Ego permanentemente".
* **Façanha de comer** (`GenericFace/PlantFace/FungusFace`): "You ate =this.an=." → "Você comeu =this.an=."; Hagiograph
  "Woe to the vanquished!…" → "**Ai dos vencidos!** =name= banqueteou-se com =this.an= à luz da Lua-Besouro."; Gospel →
  "No dia =day= de =month=, numa taverna perto de =landmark.nearest=, =name= encontrou um grupo de kippers (ver lote E) e,
  divinamente inspirad{g} por …, cozinhou e se banqueteou com =this.refname=." (concordância com =name= = Etapa 6).
* **Fragmentos das plantas/fungos-base** (alimentam a Etapa 6): Skin cuticle/stipe → **cutícula/estipe**; Plank plank/strip →
  tábua/tira; HardMaterial wood/stem/flesh → madeira/caule/carne; PoeticFeatures: pés trançados, quietude serena, porte
  verdejante, sede de água, espinhos em quincunce, caules canelados, pelos macios, pétalas etéreas, geometria simples,
  beleza sem idade, labirinto de dedos, sensualidade, enormidade, espírito comunitário, labirinto de lâminas (lâmina =
  folha de capim e de espada), espírito afiado; fungos: lamelas ofegantes, turgidez, fome de coisas mortas. Ruído: \*balança\*
  / \*chof\*. Conversa: "{{emote|\*A planta não dá sinal de entender\*.}}"; carinho: "=subject.T= balança suavemente." /
  "=subject.T= faz chof." SacredThing/ArableLand/ValuedOre: o dióxido de carbono, o sol, a água, lançar raízes, beber água
  do solo, todos os tons de verde / luz do sol abundante / água, dióxido de carbono, luz do sol; fungos: a biomassa
  necrótica / cadáveres maduros / matéria orgânica.

**Mensagens ao comer (`Food Message`) — propostas:**

| EN | PT |
| :--- | :--- |
| The meat is tough but the meal is filling. / The meat is tough. | A carne é dura, mas a refeição sustenta. / A carne é dura. |
| It tastes awful, but it meets the bare necessities. (urso) | O gosto é horrível, mas é **somente o necessário**. (eco de "The Bare Necessities" do Baloo, "Somente o Necessário" na versão brasileira) |
| It would taste better salted. | Ficaria melhor com sal. |
| The taste is bitter and salty. / The meat strips dissolve into salt and fat. | O gosto é amargo e salgado. / As tiras de carne se desfazem em sal e gordura. |
| It's tangy. / It's flaky and tasty. / Smokey and tasty. | Tem um sabor ácido. / Desfia fácil e é saboroso. / Defumado e saboroso. |
| It tastes of spiced char with a swelling heat. | Tem gosto de tostado temperado, com um calor que vai crescendo. |
| It's chewy and tastes of warm rust. | É borrachudo e tem gosto de ferrugem morna. |
| The taste is familiar on your tongue. | O gosto é familiar na sua língua. |
| It's a tough chew with red-hot spice. / It crackles on your taste buds. | É duro de mastigar e ardido como brasa. / Estala nas suas papilas gustativas. |
| It melts in your mouth. / There's a satisfying crunch. | Derrete na boca. / Tem uma crocância satisfatória. |
| The gland ruptures with a pop and fills your mouth with a cold fluid. Someone else's memories seep into your own. | A glândula estoura com um estalo e enche sua boca de um fluido frio. Memórias alheias se infiltram nas suas. |
| …fills your mouth with its foul fluid. (breathbeards) | …enche sua boca com seu fluido repugnante. |
| It tastes like far away. / It tastes of fuzz. | Tem gosto de longe. / Tem gosto de chiado. |
| Savory, but not particularly satisfying. / It crunches into flakes in your mouth. | Saboroso, mas não muito satisfatório. / Esfarela em lascas na sua boca. |
| It tastes disgustingly bitter. / It tastes bitter. Your {{Y\|Ego}} is reduced by {{C\|1}} | Tem um amargor nojento. / Tem gosto amargo. Seu {{Y\|Ego}} diminui em {{C\|1}} |
| They're freezing with the absence of heat and light. / Prototypically delicious. | Estão gélidas pela ausência de calor e luz. / Prototipicamente delicioso. |
| Beams of snug warmth sprout like fractals inside your body. | Raios de um calor aconchegante brotam como fractais dentro do seu corpo. |
| It's chewier than anything you've eaten before. / It's sharp and shimmering. | É mais borrachudo que tudo o que você já comeu. / É afiado e cintilante. |
| The bite is crisp, and then it bursts into water. / A divine crisp dissolves into salted manna. | A mordida é crocante, e então estoura em água. / Uma crocância divina se desfaz em maná salgado. |
| The crystal shatters and concentrated thoughtstuff swells in tide and soaks your mind. | O cristal se estilhaça e uma maré de matéria-pensamento concentrada sobe e encharca sua mente. |
| Crunching through the exoskeleton gives way to soft meat that dissolves on your tongue. | Depois de triturar o exoesqueleto, vem uma carne macia que se desfaz na língua. |
| Chewing through its scales is like biting rock. The meat is lean but filling. | Mastigar as escamas é como morder pedra. A carne é magra, mas sustenta. |
| Soft meat slips off the pin bones. / The meat is tender. / It chews and chews. | A carne macia se solta das espinhas. / A carne é macia. / É mastigar e mastigar. |
| You crunch the shell to pieces and your mouth fills with hot slime. | Você tritura a concha e sua boca se enche de gosma quente. |
| A disgusting meal of sinew. / It's charred. / It's putrid. | Uma refeição nojenta de tendões. / Está carbonizado. / Está pútrido. |
| It tastes like emptiness. / It tastes of mold. / It tastes soggy and morose. | Tem gosto de vazio. / Tem gosto de mofo. / Tem gosto encharcado e melancólico. |
| Far too gooey for your taste. / The delicate bone wafers crumble. / The meat pancake is tender. | Melequento demais para o seu gosto. / As delicadas lâminas de osso se esfarelam. / A panqueca de carne está macia. |

## 11. Decisões para o usuário

1. **Padrão dos cadáveres** (vale para todos os lotes): (a) **"cadáver de X"** sempre, adjetivos no fim, exceção "cadáver
   humano"; (b) "carcaça de X" para animais e "cadáver" para humanoides. **Recomendo (a)**: um só padrão, gênero M fixo e o
   jogo herda cadáveres entre tipos (animal/humanoide) sem distinguir.
2. **jerky**: **"charque de X"** (M, recomendo: curto e bem brasileiro) ou "carne-seca de X" (F).
3. **yuckwheat**: **"trigo-eca"** (recomendo: mantém o "yuck" do trocadilho com *buckwheat*), "trigo-amargo" (neutro) ou
   "trigo-careta" (as crianças fazem careta).
4. **witchwood / glitchwood**: **"pau-de-bruxa / pau-de-falha"** (recomendo: molde de pau-brasil, pau-ferro) ou
   "lenho-de-bruxa / lenho-glitch" (evita "pau", que tem duplo sentido em gíria).
5. **yonder**: **"cana-de-acolá / moita-de-acolá"** (recomendo: "acolá" é o par exato do arcaico *yonder*) ou "-do-além"
   (mais claro, mas sugere vida após a morte).
6. **brooding puffs**: **"bufa-dourada taciturna"** etc. ("bufa-de-lobo" é o nome popular do cogumelo *puffball*; recomendo,
   apesar de "bufa" também ser pum) ou "baforeira-dourada taciturna" (inventado, sem duplo sentido). "brooding" →
   "taciturna" (recomendo) ou "choca".
7. **fractus**: **manter "fractus / fracti"** (recomendo: já soa latino e o "fract-" se entende) ou "fractacto".
8. **lagroot / mashed lag**: **"raiz-lag / purê de lag"** (recomendo: "lag" é gíria corrente de jogador no Brasil e o efeito é
   travar as habilidades) ou "raiz-lerda / purê de lerda".
9. **Neologismos menores**: urberry **"urbaga"** (rec.) ou "protobaga"; noisegrass **"capim-ruído"** (rec.) ou "capim-chiado"
   (combina com "Tem gosto de chiado"); hoarshroom **"cogumelo-geada"** (rec.) ou "geadumelo".
10. **Trocadilhos do açougue**: tongue twist → **"trava-língua"** (rec., trocadilho perfeito) ou "trança de línguas"; psychal
    → **"psíquica"** (rec.) ou "psical" (preserva a palavra inventada, diferente de *psychic*).
