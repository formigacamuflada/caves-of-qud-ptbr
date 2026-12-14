# Etapa 3 — Lote B: Armaduras e escudos (**APROVADA em 2026-12-14**)

> **Status: APROVADA pelo usuário em 2026-12-14** (termos registrados em `GLOSSARIO.md` seção 7; todas as 10 decisões aprovadas conforme recomendado, incluindo `adjunctNoun="par"` + armaduras contáveis, `rondure` → **orbe** para esferas / **Redomas** só para Iber, `Flume-Flier` → **Voa-Vapor**, `Great Machine` → **Grande Máquina**). Pronta para tradução.

- **Volume:** 239 objetos / ~622 textos (nome, descrição, textos de regra, verbos e mensagens).
- **Origem:** `Items.example.xml`, seções "Body" → "End Armor" (corpo, costas, cabeça, rosto, braço, mãos, pés,
  flutuando por perto, escudos, armaduras raras de membro, armaduras únicas, recompensas das crianças da Tumba,
  faces de sultão). Lista: `.decomp/etapa3_lotes/B_armaduras.tsv`. Blueprints: `ObjectBlueprints/Items.xml`.
- **Arquivo do mod:** `Base/Items.Armaduras.xml`.
- **Dono:** este lote define os **nomes de peças de armadura e vestuário** e os **materiais de vestuário** (couro,
  pele, tecidos, tramas). Metais e materiais gerais (bronze, carbide, fullerite, crysteel, zetachrome, cromo,
  paládio) são do **lote A**; nos exemplos abaixo uso formas provisórias já presentes no mod
  (`carboneto`, `fulerita`, `cristaço`) e `zetacromo`.
- Marcados com ⚠️: termos com lore, inventados ou trocadilhos (ver "Pesquisa de lore").

## 1. Termos principais

### 1.1 Corpo (Body)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| armor | **armadura** | F | — | "leather armor" → armadura de couro |
| plate mail / plate armor | **armadura de placas** | F | — | as duas formas EN viram a mesma em PT |
| chain mail | **cota de malha** | F | — | termo histórico consagrado |
| ring mail | **cota de anéis** | F | — | |
| flake armor | **armadura de lascas** | F | armadura de escamas | "fullerite flake armor" |
| shardmail | **cota de estilhaços** | F | cota de fragmentos | "crysteel shardmail" |
| studded leather | **couro batido** | M | couro tachonado | padrão do D&D em PT-BR ("armadura de couro batido") |
| robes (black / ash-stained) | **vestes** | FP | veste (F, sing.) | EN já é plural (`Gender=plural`) |
| cloth robe | **veste de pano** | F | túnica de pano | singular em EN |
| tunic | **túnica** | F | — | woven tunic → túnica tecida |
| toga | **toga** | F | — | crude → rústica; filthy → imunda |
| kilt | **kilt** | M | saiote escocês | "{{tartan\|kilt de lã}}" |
| apron | **avental** | M | — | |
| overalls | **macacão** | M | jardineira (F) | ⚠️ EN plural, PT **singular** (trocar o gênero para M) |
| smock | **bata** | F | guarda-pó | "sooty smock" → bata fuliginosa |
| frock | **hábito** | M | bata | "slate frock" → hábito cor de ardósia; "umber" → cor de úmbria |
| mantle (corpo e costas) | **manto** | M | mantelete | "slate mantle", "chrome mantle" |
| vest | **colete** | M | — | pocketed vest → colete de bolsos |
| flexivest | **flexicolete** | M | colete flexível | uma palavra, como o original |
| jerkin | **gibão** | M | — | |
| coat | **casaco** | M | — | patchwork coat → casaco de retalhos |
| skin suit | **traje colante** | M | macacão colante | elastyne skin suit |
| suit (rubber / recycling) | **traje** | M | — | traje de borracha; **traje reciclador** |
| bark armor | **armadura de casca** | F | — | |
| vine-weave tunic | **túnica de vinha trançada** | F | túnica de trama de vinha | |
| chem vest | **colete químico** | M | — | "plastifer chem vest" → colete {{G\|químico}} de plastifer |
| thermo cask ⚠️ | **barril térmico** | M | termobarril | armadura-barril ("keg-mail"); high-energy → de alta energia |
| gas tumbler | **tambor de gás** | M | — | tambor rotativo de botijões |
| enigma cone ⚠️ | **cone-enigma** | M | cone de enigma | concha do **caracol-enigma** (glossário seção 4) |
| lune ⚠️ | **lúnula** | F | luna | termo geométrico exato (lune); "zetachrome lune" |

### 1.2 Costas (Back)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| cloak | **capa** | F | manto | o mais comum do lote (leather, panther's, ape fur...) |
| cape | **capa** | F | pelerine | só "kaleidocera cape" e "scrap cape" |
| shawl | **xale** | M | — | quilted → acolchoado; scarlet → escarlate |
| burnoose | **albornoz** | M | — | palavra portuguesa para o manto árabe; worn → surrado |
| braid | **trança** | F | — | albino monkey braid → trança de macaco albino |
| banner | **estandarte** | M | bandeira | Issachari banner; banner of the Holy Rhombus |
| wings | **asas** | FP | — | mechanical wings → asas mecânicas |
| bodypack / backpack | **mochila** | F | — | nylon bodypack → mochila de náilon; gyrocopter → mochila-girocóptero |
| yurtmat | **esteira de iurta** | F | tapete de iurta | grassy → relvada |
| beehive | **colmeia** | F | — | portátil |
| netting ⚠️ | **rede** | F | — | "molly netting" → rede molly |
| tabard | **tabardo** | M | — | palladium mesh tabard → tabardo de malha de paládio |
| exoskeleton (powered) | **exoesqueleto energizado** | M | exoesqueleto motorizado | "energizado" = "powered" nos textos do mod |
| helping hands ⚠️ | **mãos amigas** | FP | mãos auxiliares | idioma "mão amiga"; cores nas iniciais |
| chassis plate | **placa de chassi** | F | — | "gigantic" vem do motor |
| Praetorian's cloak | **capa de pretoriano** | F | — | glossário: Pretoriano |

### 1.3 Cabeça e rosto (Head, Face)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| helmet | **capacete** | M | — | steel / miner's / psychodyne |
| helm | **elmo** | M | — | leafy helm, fork-horned helm (o mod já usa "elmos") |
| armet | **armete** | M | — | termo de armaria |
| coif | **coifa** | F | camal | chain coif → coifa de malha |
| hat | **chapéu** | M | — | wide-brimmed → de abas largas |
| cap | **gorro** | M | boné | leather cap; enigma cap → gorro-enigma |
| skull cap | **touca** | F | solidéu | elastyne skull cap |
| bonnet | **capuz** | M | touca | descrição diz "A hood of gas-caught foam" |
| hood | **capuz** | M | — | crimson → carmesim |
| square cap | **capelo** | M | barrete quadrado | o chapéu de formatura (mortarboard) |
| wreath | **grinalda** | F | coroa | witchwood wreath |
| coronet | **diadema** | M | coroa | crysteel coronet |
| halo | **halo** | M | auréola | crystalline halo |
| apex | **ápice** | M | — | zetachrome apex |
| skull | **crânio** | M | — | knollworm skull (espécie: ver lote D) |
| shell | **concha** | F | — | electric snail shell |
| headlamp | **lanterna de cabeça** | F | — | |
| teleprojector / aggregator / meridian | **teleprojetor ganglionar / agregador mental / meridiano psíquico** | M | — | |
| psychodyne helmet | **capacete psicodínico** | M | capacete psicodínamo | |
| veil | **véu** | M | — | Issachari sun veil → véu solar issachari |
| mask | **máscara** | F | — | gas mask, sun/moon masks |
| gentling (cone / mask) ⚠️ | **amansador / amansadora** | — | de amansar | cone amansador, máscara amansadora |
| goggles | **óculos de proteção** | MP | — | adjunctNoun "pair" (ver gramática) |
| night-vision goggles | **óculos de visão noturna** | MP | — | |
| mirrorshades | **óculos espelhados** | MP | — | |
| spectacles | **óculos de aro** | MP | óculos | precisa se distinguir de goggles |
| monocle | **monóculo** | M | — | telescópico |
| polyhedral rings | **anéis poliédricos** | MP | — | joia de rosto |
| rondure ⚠️ | **orbe** | M | redoma | silver rondure → orbe de prata; dream rondure → orbe onírico |
| visor | **viseira** | F | — | telemetric → telemétrica |
| VISAGE ⚠️ | **VISAGE** | M | — | sigla mantida; expansão traduzida |
| interpolators | **interpoladores** | MP | — | night-sight → de visão noturna |
| dazzle cheek ⚠️ | **bochecha ofuscante** | F | máscara ofuscante | camuflagem "dazzle" |

### 1.4 Braço e mãos (Arm, Hands)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| bracelet | **bracelete** | M | pulseira (F) | o mod já usa "Kindrish, o bracelete ancestral dos hindren" |
| beaded bracelet | **bracelete de contas** | M | — | |
| compass bracelet | **bracelete-bússola** | M | bracelete com bússola | |
| bio-scanning / structural scanning | **de bioescaneamento / de escaneamento estrutural** | — | — | |
| hologram / tri-hologram | **bracelete de holograma / de tri-holograma** | M | holográfico | mantém o paralelo "tri-" |
| force / displacer bracelet | **bracelete de força / bracelete deslocador** | M | — | |
| neck-ring | **argola de pescoço** | F | gargantilha | vai no braço, apesar do nome |
| armlet | **braçadeira** | F | — | snakeskin armlet → braçadeira de pele de cobra |
| bracer | **braçal** | M | — | leather bracer → braçal de couro |
| cuffs | **punhos** | MP | braçadeiras | transkinetic cuffs → punhos transcinéticos |
| wrist fan | **ventilador de pulso** | M | — | |
| wrist calc | **calculadora de pulso** | F | — | |
| precinct navigator | **navegador distrital** | M | navegador de distritos | |
| wrist warmer | **munhequeira** | F | aquecedor de pulso | homoelectric → homoelétrica |
| slip ring ⚠️ | **anel escorregadio** | M | anel deslizante | |
| ontological anchor | **âncora ontológica** | F | — | |
| gloves | **luvas** | FP | — | |
| gauntlets | **manoplas** | FP | — | |
| muffs | **manguitos** | MP | regalos | kaleidocera muffs |
| fingers | **dedos** | MP | — | precision nanon fingers → dedos de nânon de precisão (nanon: ver lote A) |
| stimulators | **estimuladores ulnares** | MP | — | |
| puppeteers | **titereiros** | MP | — | leyline puppeteers → titereiros de linhas ley (glossário) |

### 1.5 Pés, flutuantes, escudos, membros raros

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| boots | **botas** | FP | — | magnetized → magnetizadas; bounding → saltitantes |
| greased steel boots | **botas de aço engraxadas** | FP | — | |
| moccasins | **mocassins** | MP | — | |
| croccasins ⚠️ | **crocassins** | MP | — | croc + mocassins, mesmo trocadilho |
| sandals | **sandálias** | FP | — | jeweled → cravejadas |
| slippers | **sapatilhas** | FP | pantufas | elastyne / yeshyrskin |
| sneakers | **tênis** | MP | — | invariável: "tênis de plastifer" |
| skates | **patins** | MP | — | rocket skates → patins-foguete |
| pumps | **escarpins** | MP | — | zetachrome pumps |
| krakows ⚠️ | **cracóvias** | FP | sapatos de bico | sapatos medievais de Cracóvia (poulaines) |
| step sowers ⚠️ | **semeia-passos** | MP | semeadores de passos | |
| 3D cobblers ⚠️ | **calceteiros 3D** | MP | sapateiros 3D | |
| ninefold boots ⚠️ | **botas de nove dobras** | FP | botas nônuplas / de nove léguas | |
| anti-gravity boots | **botas antigravidade** | FP | — | |
| sandals of the river-wives ⚠️ | **sandálias das esposas-do-rio** | FP | sandálias das ninfas-do-rio | |
| lens | **lente** | F | — | light-obfuscating → lente ofuscadora de luz |
| mote | **partícula** | F | cisco | luminous / quantum / black → luminosa / quântica / negra |
| firefly | **vaga-lume** | M | — | symbiotic → simbiótico |
| glowsphere | ver lote C | — | — | provisório: globo luminoso (flutuante) |
| point-defense drone | **drone de defesa pontual** | M | drone de defesa de ponto | |
| laser beam | **feixe de laser** | M | — | projétil do drone |
| chiral rings | **anéis quirais** | MP | — | adjunctNoun "set" → conjunto |
| circle of light in the chord of X ⚠️ | **círculo de luz no acorde de X** | M | — | nomes dos nefilim: glossário seção 4 |
| buckler | **broquel** | M | — | o mod já usa "broquéis" |
| shield | **escudo** | M | — | |
| aegis | **égide** | F | — | fullerite / crysteel aegis |
| clay pot | **vaso de barro** | M | — | |
| wheeled pot | **vaso com rodas** | M | — | glossário (locomoção do Diaspora) |
| tread guard | **protetor de esteira** | M | — | |

### 1.6 Materiais de vestuário (dono: lote B)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| leather / hide | **couro** | M | — | boar-skin gloves → luvas de couro de javali |
| fur / skin / pelt | **pele** | F | pelo, pelagem | ape fur → pele de símio; snakeskin → pele de cobra; yeshyrskin → pele de yeshyr |
| wool / flax / linen / silk | **lã / linho / linho / seda** | F/M/M/F | — | |
| cloth / fabric | **pano / tecido** | M | — | |
| burlap | **aniagem** | F | estopa | vinewood sap mask |
| nylon / rubber | **náilon / borracha** | M/F | — | |
| chitin | **quitina** | F | — | puma chitin → quitina de puma |
| bark | **casca** | F | — | |
| patchwork | **retalhos** | MP | — | |
| weave (sufixo) | **-trama** | F | — | nanoweave → **nanotrama**; ironweave → **ferrotrama** |
| rainboweave | **trama-íris** | F | trama arco-íris | "capa de trama-íris" |
| mesh | **malha** | F | — | palladium mesh → malha de paládio |
| elastyne ⚠️ | **elastina** | F | elastyne / elastano | gíria dos arconautas "black stretch" → "estica-preto" |
| plastifer ⚠️ | **plastifer** | M | plastífero | "espuma presa em gás" que endurece com a pressão |
| quartzfur ⚠️ | **pele de quartzo** | F | quartzopelo | pele do babuíno de quartzo (espécie: ver lote D) |
| kaleidocera ⚠️ | **caleidocera** | F | — | ceratas da **caleidolesma** (glossário) |
| ogre fur | **pele de ogro** | F | pele de símio-ogro | espécie: ver lote D |
| metais (steel, iron, carbide, fullerite, crysteel, zetachrome, chrome, palladium, nanon) | ver lote A | — | — | provisório: aço, ferro, carboneto, fulerita, cristaço, zetacromo, cromo, paládio, nânon |
| witchwood / vinewood | ver lote F | — | — | provisório: grinalda de pau-de-bruxa; máscara de seiva de videira |
| Issachari / Holy Rhombus / Praetorian | ver lote E | — | — | proposta abaixo (Losango Sagrado) |

### 1.7 Únicos e nomes próprios

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| Stopsvalinn ⚠️ | **Stopsvalinn** (mantido) | M | — | escudo da Casa Yish; o mod já usa "Ativar Stopsvalinn" |
| Kindrish | **Kindrish** (mantido) | M | — | já usado no mod |
| Flume-Flier of the Sky-Bear ⚠️ | **Voa-Vapor do Urso-Celeste** | M | manter "Flume-Flier" | glossário: Urso-Celeste; aliteração F-F → V-V |
| life loop | **laço vital** | M | elo da vida | |
| Slog's annunclus ⚠️ | **anúnculo de Slog** | M | anúnculo do Slog | glossário: Slog da Cloaca |
| murmur mask ⚠️ | **máscara do murmúrio** | F | máscara murmurante | |
| burnished fullerite shield | **escudo de fulerita polido** | M | brunido | |
| scrap cape | **capa de sucata** | F | — | |
| n-pointed asterisk | **asterisco de n pontas** | M | — | o gerador já está traduzido na Etapa 4 |
| amaranthine prism | **prisma amarantino** | M | — | as 6 variantes coloridas já estão traduzidas na Etapa 4 |
| still crystal chime ⚠️ | **sino de cristal silente** | M | carrilhão de cristal parado | de Tau |
| crystalline jile ⚠️ | **jile cristalino** | M | punhal cristalino | palavra inventada |
| Nacham's ribbon | **fita de Nacham** | F | — | crianças da Tumba: nomes mantidos |
| Va'am's lens | **lente de Va'am** | F | — | é um escudo |
| Dagasha's spur ⚠️ | **esporão de Dagasha** | M | espora de Dagasha | |
| Kah's loop | **laço de Kah** | M | — | |
| repulsive device | **dispositivo repulsivo** | M | — | "repulsivo" mantém os dois sentidos |
| Otherpearl ⚠️ | **Outrapérola** | F | Pérola-Outra | |
| Kesil / Shemesh / Earth / Levant / Olive / Null Face ⚠️ | **Face de Kesil / Face de Shemesh / Face da Terra / Face do Levante / Face das Oliveiras / Face Nula** | F | Face Kesil, Face Oliva... | "sultan mask" → máscara de sultão |
| flange / sail / gear / gauge from the Great Machine ⚠️ | **flange / vela / engrenagem / medidor da Grande Máquina** | M/F/F/M | rebordo (no lugar de flange) | |

### 1.8 Exemplos montados (só combinação de termos aprovados)

- `{{Y|steel plate mail}}` → `{{Y|armadura de placas de aço}}`
- `{{b|carbide}} gauntlets` → `manoplas de {{b|carboneto}}`
- `{{K|flawless {{crysteel|crysteel}} boots}}` → `{{K|botas de {{crysteel|cristaço}} impecável}}` (o "flawless" depende do lote A)
- `{{Y|ape fur}} hat` → `chapéu de {{Y|pele de símio}}`
- `{{plastifer|plastifer}} sneakers` → `tênis de {{plastifer|plastifer}}`
- `{{kaleidoslug|kaleidocera}} krakows` → `cracóvias de {{kaleidoslug|caleidocera}}`
- `{{W|luminous}} {{W-Y-y-K sequence|mote}}` → `{{W-Y-y-K sequence|partícula}} {{W|luminosa}}`
- `{{telemetric|telemetric}} {{C|visor}}` → `{{C|viseira}} {{telemetric|telemétrica}}`
- `iron buckler` → `broquel de ferro`; `wooden buckler` → `broquel de madeira`
- `{{issachari|Issachari}} {{r-R-W sequence|sun}} veil` → `véu {{r-R-W sequence|solar}} {{issachari|issachari}}`

### 1.9 Verbos de dados do lote (3ª pessoa do singular)

`VerbOnBoot*`: whirl **gira**, whir **zune**, pop **estala**, sputter **engasga**, cough **tosse**, whine **chia**,
hum **zumbe**, thunk **faz "tunc"**, fwoosh **faz "fuuush"**, vibrate **vibra**, chime **tilinta**, still **silencia**.
Outros: `Verb=reflect` (óculos espelhados) **reflete**; `PassByVerb=streak` (feixe de laser) **risca**;
`HarvestVerb=break down` (grinalda) **desmanchar**. `NameForStatus` segue o padrão já usado em `Items.Cybernetics.xml`
(CamelCase em PT, ex.: `SistemasDeFlutuação`).

## 2. Pesquisa de lore (wiki.cavesofqud.com, consultada em 2026-12-12)

| EN | O que é no jogo (wiki) | Proposta | Alternativa | Página da wiki |
| :--- | :--- | :--- | :--- | :--- |
| silver / dream rondure | Esfera de prata usada no rosto "em veneração isomórfica à Kasaphescence" (+50 reputação com Mecanimistas). "Rondure" = esfera; os Mecanimistas tatuam "gears and rondures". | **orbe** (de prata, onírico) | redoma (coerência com as Redomas de Iber) | Silver_rondure |
| Kasaphescence (descrição) | Deusa mecanimista, origem do metal e musa de tudo que é ordenado. | **Kasafescência** | manter Kasaphescence | Kasaphescence (dono: lote E) |
| dazzle cheek | Máscara de alto nível; +3 DV, −1 MA ("DazzleCamouflageSystem"). Trocadilho com *dazzle camouflage* + *cheek* (face/atrevimento). | **bochecha ofuscante** | máscara ofuscante | Dazzle_cheek |
| step sowers | Botas: com energia, deixam uma parede de matéria vegetal a cada passo. O "e" verde do nome é só cor. | **semeia-passos** (cor no "e" de "s{{g\|e}}meia") | semeadores de passos | Step_sowers |
| 3D cobblers | Botas: deixam um trecho de parede a cada passo. *Cobble* = montar às pressas / calçar com pedras; *cobbler* = sapateiro. | **calceteiros 3D** (calceteiro faz calçada; calçado = sapato) | sapateiros 3D | 3D_cobblers |
| ninefold boots | Teletransportam 9 quadrados após 3 passos na mesma direção; inscrição "The path is contracted" (dobrar o espaço). | **botas de nove dobras** | botas nônuplas; botas de nove léguas (alusão às "botas de sete léguas") | Ninefold_boots |
| gentling cone / mask | Usados pelos seguidores "domesticados" de um Novopai; não podem ser removidos; marca do Losango Sagrado. *Gentle* = amansar. | **cone amansador / máscara amansadora** | cone / máscara de amansar | Gentling_cone, Gentling_mask |
| molly netting | Rede de alças nas costas (+16% de carga). Trocadilho com MOLLE (sistema militar de alças). | **rede molly** | rede MOLLE | Molly_netting |
| quartzfur | Pele cravejada de prismas de um "macaco" morto (−100 reputação com babuínos: babuíno de quartzo). | **pele de quartzo** | quartzopelo | Quartzfur_cloak |
| Slog's annunclus | Bracelete tirado do cadáver de Slog; −50% de dano de veneno. *Annulus* (anel) + *-unculus* (diminutivo). | **anúnculo de Slog** | anelúnculo | Slog's_annunclus |
| Flume-Flier of the Sky-Bear | Mochila a jato de Saad Amus, o Urso-Celeste; habilidade de investida ("dashing"). A "Canção do Urso-Celeste" é em inglês médio. | **Voa-Vapor do Urso-Celeste** | manter Flume-Flier (hoje "Ativar Flume-Flier") | Flume-Flier_of_the_Sky-Bear |
| murmur mask | Única, presa ao rosto da Guardiã Une; ligada ao "Festival dos Murmúrios" dos Templários de Putus (escudeiros humilhados fantasiados de mutantes). | **máscara do murmúrio** | máscara murmurante | Murmur_mask |
| Stopsvalinn | Broquel lendário da Casa Yish, carregado por um snapjaw; cria uma parede de força. *Svalinn* (escudo nórdico) + *stop*. | **Stopsvalinn** (mantido) | — | Stopsvalinn |
| still crystal chime / crystalline halo / jile | O sino fica no topo de Chavvah e vai para **Tau** na missão "If, Then, Else"; ela dá o halo; matá-la transforma o halo no **jile** (adaga), descrito como "promessa partida" (talvez trocadilho com *jilt*, abandonar). | **sino de cristal silente / halo cristalino / jile cristalino** | carrilhão; auréola; punhal cristalino | Still_crystal_chime, Crystalline_halo, Crystalline_jile, Tau |
| Nacham / Va'am / Dagasha / Kah | Recompensas da missão "Fraying Favorites" por libertar cada um; o "repulsive device" é a moeda de troca. A espora de Dagasha é "coroa de espinhos de cristais" que marca "um ponto no mar psíquico". | **fita / lente / esporão / laço** + nome mantido | espora (Dagasha) | Nacham's_ribbon, Dagasha's_spur, Kah's_loop, Va'am's_lens, Repulsive_device |
| Kesil Face (e as outras 5) | Seis máscaras dos sultões na Tumba dos Devoradores. Os nomes encolhem com o território: Kesil = Órion em hebraico, Shemesh = Sol, Earth = Terra, Levant = Levante, Olive = monte das Oliveiras (a descrição das sandálias cita "the olive mount"), Null = o sultanato quebrado. | **Face de Kesil, de Shemesh, da Terra, do Levante, das Oliveiras, Nula** | Face Kesil, Face Oliva | Kesil_Face, Sultan_masks |
| Otherpearl | Vendida por 0lam; +40 de cintilação psíquica; itens extradimensionais 5× mais comuns. | **Outrapérola** | Pérola-Outra | Otherpearl |
| n-pointed asterisk | Relíquia de Thah ("Landing Pads"); n = 3 a 10 conforme os povoados que acolhem os slynth. | **asterisco de n pontas** (já traduzido) | — | N-pointed_asterisk |
| circle of light in the chord of X | Deixado por cada nefal Girsh morto ou pacificado; "burns bright in the chord of": acorde de luz. | **círculo de luz no acorde de X** | no tom de X | Girsh_Nephilim, Circle_of_light_in_the_chord_of_Agolgot |
| helping hands | Dois braços robóticos extras (como Braços Múltiplos). EN colore os dois "h". | **mãos amigas** (cor no "m" e no "a") | mãos auxiliares | Helping_hands |
| life loop | Item que leva NPCs essenciais ao Estudo de Barathrum ao chegar a 0 HP. | **laço vital** | elo da vida | Life_loop |
| Kindrish | Bracelete ancestral dos hindren de Bey Lah. | **Kindrish** (mantido) | — | Kindrish |
| enigma cone / cap | Concha do caracol-enigma (as páginas não têm descrição). | **cone-enigma / gorro-enigma** | calota-enigma (o gorro é a ponta cortada da concha) | Enigma_cone |
| kaleidocera (cape, muffs, krakows) | Conjunto com as maiores resistências; *cerata* (apêndices de nudibrânquio) da caleidolesma. | **caleidocera** | — | Kaleidocera_cape |
| elastyne / plastifer | Os dois só têm páginas de itens, sem verbete do material. Elastyne = tecido elástico que os arconautas chamam de "black stretch"; plastifer = espuma que endurece com a pressão. | **elastina / plastifer** | elastyne, elastano / plastífero | Elastyne_skin_suit, Plastifer_jerkin |
| Holy Rhombus | Símbolo dos Templários de Putus (losango vermelho); aparece no cone amansador e na égide de fulerita. | **Losango Sagrado** | Rombo Sagrado (soa como "buraco") | Gentling_cone (dono: lote E) |

## 3. Notas de gramática

1. **Gênero no XML** (`<xtagGrammar Gender>`): cada objeto recebe o gênero do **núcleo em PT**. Muda em relação ao EN:
   - EN plural → PT **singular**: `Cloth Overalls` → macacão (**M**).
   - EN singular → PT **plural**: nenhum caso relevante. "Robes" e "furs" continuam plurais (vestes, peles: FP).
   - Plurais em PT: luvas, manoplas, botas, sandálias, sapatilhas, cracóvias, asas, mãos amigas, vestes, peles (**FP**);
     óculos (todos), anéis, mocassins, crocassins, tênis, patins, escarpins, punhos, dedos, manguitos, estimuladores,
     titereiros, interpoladores, calceteiros, semeia-passos (**MP**). Os blueprints-base `BaseGlove`, `BaseGauntlet`,
     `BaseBoot` já têm `Gender=plural`; os filhos herdam. Conferir os que não herdam (Jeweled Sandals, Chiral Rings,
     Leyline Puppeteers, Transkinetic Cuffs).
   - "tênis" e "patins" são invariáveis: o motor não pode pluralizar duas vezes.
2. **massNoun / adjunctNoun:** em EN, as armaduras são incontáveis ("some leather armor", "a suit of leather armor").
   Em PT "armadura", "cota" e "traje" são contáveis ("uma armadura de couro", "duas cotas de malha"). Proposta:
   `massNoun="false"` e `adjunctNoun=""` nas 9 de "suit" e nas 2 de "set" (ring/chain mail). Para "pair" (óculos,
   luvas, botas, `BaseGlove/BaseGauntlet/BaseBoot`): ver decisão 1. "set" dos anéis quirais → **conjunto**.
3. **Adjetivos fixos no nome** já concordam no próprio texto (cada objeto tem gênero fixo), então não precisam de
   `{g:o:a:e}`: capa mercurial, botas magnetizadas, vestes manchadas de cinzas, colete frondoso, elmo frondoso.
   Precisam de `{g:o:a:e}` só os adjetivos que o **motor** acrescenta a objetos de gêneros diferentes: "gigantic"
   (placa de chassi), adjetivos de mod e de estado, e o "flawless" do cristaço se o lote A o tratar como adjetivo.
4. **Cores que mudam de posição** (o shader acompanha a palavra traduzida): adjetivo antes → depois
   (`{{R|scarlet}} shawl` → `xale {{R|escarlate}}`; `{{Y|albino}} monkey braid` → `trança de macaco {{Y|albino}}`;
   `{{r|crimson}} hood`, `{{leafy|leafy}} vest/helm`, `{{mercurial|...}} cloak`, `{{displacer|...}} bracelet`,
   `{{transkinetic|...}} cuffs`, `{{K|black}} mote`, `{{W|luminous}} mote`, `{{starry|light-obfuscating}} lens`,
   `{{thermo|thermo}} cask`, `{{olive|Olive}} Face`, `{{K|Null}} Face`); nomes com **dois shaders** que trocam de
   ordem (quilted shawl, powered exoskeleton, telemetric visor, rocket skates, structural scanning bracelet,
   Issachari sun veil, Nacham's ribbon, Va'am's lens, Dagasha's spur, Kah's loop, Flume-Flier of the Sky-Bear);
   material como "de X" com o shader só no material (`{{Y|steel}} helmet` → `capacete de {{Y|aço}}`). Iniciais
   coloridas: `{{R|h}}elping {{R|h}}ands` → `{{R|m}}ãos {{R|a}}migas`; `step sow{{g|e}}rs` → `s{{g|e}}meia-passos`.
   Shaders "sequence" pintam letra a letra: palavras de outro tamanho mudam um pouco o desenho, o que é aceitável.
5. **Nomes próprios com núcleo comum** (`Proper="true"`: crianças da Tumba, faces de sultão, peças da Grande Máquina,
   Flume-Flier): em PT pedem artigo definido ("a fita de Nacham", "a Face da Terra"). Proposta: `Proper="false"` e
   artigo definido (`iArticle`/`Value=the`, como no asterisco) para que saia "você equipa a fita de Nacham".
   Stopsvalinn, Kindrish e Outrapérola continuam `Proper="true"` sem artigo.
6. **Gentílico em minúscula:** "Issachari" (EN maiúsculo) → **issachari** em PT (estandarte issachari).
7. Fora deste lote: os nomes de item não identificado ("weird artifact", "boots", "mask") ficam no lote A
   (`Data`); o texto fixo `"{{K|amaranthine}} prism"` em `CyclopeanPrism.cs` (linha 203, sem tabela) fica em
   inglês até haver um patch.

## 4. Decisões para o usuário

1. **"pair" (óculos, luvas, botas):** (a) manter `adjunctNoun="par"` → "um par de botas de couro"; (b) apagar →
   "botas de couro" / "umas botas de couro". O artigo de "par" (M) num objeto FP precisa ser testado no motor.
   **Recomendo (a)**, se o teste mostrar "um par de botas"; senão (b). Para as armaduras: tirar massNoun/"suit"/"set" (nota 3.2).
2. **Roupas soltas:** robes → **vestes** (FP); frock → **hábito**; smock → **bata**; overalls → **macacão** (M);
   cloak e cape → **capa**; mantle → **manto**. Alternativas: robe = túnica/manto, overalls = jardineira.
   **Recomendo a proposta.**
3. **rondure:** **orbe** (é uma esfera: "orbe de prata", "orbe de luz") ou **redoma** (coerente com as Redomas de Iber,
   mas redoma é cúpula). Afeta também os lotes D, E e H. **Recomendo "orbe"** e manter "Redomas" só para Iber.
4. **Flume-Flier of the Sky-Bear:** **"Voa-Vapor do Urso-Celeste"** (recria a aliteração) ou manter "Flume-Flier"
   (o glossário marcou como provisório). Stopsvalinn e Kindrish: manter. **Recomendo "Voa-Vapor"** (e trocar
   "Ativar Flume-Flier" → "Ativar Voa-Vapor").
5. **Faces de sultão:** "Face de Kesil / de Shemesh / da Terra / do Levante / **das Oliveiras** / Nula" (com artigo:
   "a Face da Terra"). Alternativa: aposição ("Face Kesil", "Face Oliva"). **Recomendo a proposta.**
6. **Materiais inventados:** elastyne → **elastina** (alt.: manter "elastyne"); plastifer → **plastifer** (alt.:
   "plastífero"); quartzfur → **pele de quartzo**; kaleidocera → **caleidocera**. **Recomendo a proposta.**
7. **Trocadilhos dos calçados:** 3D cobblers → **calceteiros 3D**; step sowers → **semeia-passos**; ninefold boots →
   **botas de nove dobras** (alt.: "de nove léguas"); croccasins → **crocassins**; krakows → **cracóvias**.
   **Recomendo a proposta.**
8. **bracelet → bracelete (M)** em todo o lote (alt.: "pulseira", F); goggles → **óculos de proteção**, spectacles →
   **óculos de aro**. **Recomendo a proposta** (o mod já usa "bracelete" para o Kindrish).
9. **Holy Rhombus → "Losango Sagrado"** (alt.: "Rombo Sagrado"); **Great Machine → "Grande Máquina"**. Os dois são
   de outros lotes (E e I): basta aprovar aqui e os lotes E e I reutilizam. **Recomendo "Losango Sagrado".**
10. **Únicos menores:** dazzle cheek → **bochecha ofuscante**; crystalline jile → **jile cristalino** (palavra
    inventada mantida); Slog's annunclus → **anúnculo de Slog**; helping hands → **mãos amigas**; life loop →
    **laço vital**; Otherpearl → **Outrapérola**. **Recomendo a proposta.**
