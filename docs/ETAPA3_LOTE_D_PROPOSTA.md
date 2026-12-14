# Etapa 3 — Lote D (Criaturas: espécies) — termos propostos (**APROVADA em 2026-12-14**)

> **Status: APROVADA pelo usuário em 2026-12-14** (termos registrados em `GLOSSARIO.md` seção 7; todas as 10 decisões aprovadas conforme recomendado, incluindo `goatfolk` mantido). Pronta para tradução.

* **Volume:** 759 objetos / ~1.418 textos (718 nomes, 256 descrições, ~440 textos curtos: falas, ruídos, verbos,
  mensagens de comida, fragmentos para a Etapa 6).
* **Origem:** `Creatures.xml` (seções genéricas: bases, animais, objetos animados, snapjaws e trogloditas, girshlings,
  goatfolk, breathbeards, trolls, mopango, svardym, mecha templário, torretas, weeps, sopas, querubins, nefilim,
  golens e armas naturais). Lista: `.decomp/etapa3_lotes/D_especies.tsv`; texto: `ExampleLanguage/Creatures.example.xml`.
* **Arquivo do mod:** `Base/Creatures.Especies.xml`.
* **Atenção:** os títulos de seção do XML não batem com o conteúdo (a seção "Snapjaws" traz as criaturas do nível 1, a
  "Trolls" as do nível 4 etc.). O lote também contém **plantas** (vocabulário do lote F) e **NPCs de papel** (lote E):
  ficam listados no fim da seção 2 só com "ver lote X".
* Já decididos e só reaproveitados (glossário seções 2 e 4): snapjaw, svardym, galgal, mopango, unimax, dreamcrungle,
  nefal/Nephilim Girsh e nomes dos Girsh, reis trolls, querubim, kraken do sal (*saltwurm*), kraken estelar, pirâmide de
  cromo, espreitador escarnecedor, mecha do templo Mk II, arquidervixe da Senda sem Vista, Grão-Novopai, geleia-zero,
  mariposa-gama, malhado astral, lampreia duplicadora, casco-estelar n-dimensional, símio da alvorada, vantaflor,
  espectro do Giro. Mutações citadas (Olhar Crunglante, Arroto de Ouriços, Forma de Onda, Descarbonizador...) seguem a seção 5.

Legenda de gênero: **M**, **F**, **MP**, **FP** = gênero da palavra-núcleo em português (vai para `<xtagGrammar Gender>`).
⚠️ = termo com pesquisa de lore na seção 3.

---

## 1. Critério proposto para nomes inventados (resumo da decisão 1)

| Tipo de nome | Regra proposta | Exemplos |
| :--- | :--- | :--- |
| Raiz inventada ou estrangeira (não é palavra do dicionário inglês) | **manter** como nome próprio, em minúsculas | girshling, svardym, cragmensch, rimewyk, hyrkhound, ixlthyxl, adiyy, agolzvuv, esh, unimax |
| Neologismo greco-latino que soa natural em português | **adaptar a grafia** | electrofuge → eletrófugo, plastronoid → plastronoide, psyberneticist → psiberneticista, scorpiock → escorpioque, monad → mônada |
| Composto descritivo de palavras inglesas reais | **traduzir**, preservando trocadilho quando der | salthopper → gafanhoto-do-sal, glowcrow → corvo-luzente, slumberling → dorminhoco, beetlebum → besouro-vagabundo |
| Nome de povo já usado no mod | manter | goatfolk ("vila de goatfolk" já está nas Strings), slynth, dromad |

Ordem: **espécie primeiro + qualificador** em toda variante ("snapjaw caçador", "goatfolk xamã", "svardym ancião",
"girshling plasmático", "querubim babuíno", "golem urso"). Assim o núcleo fica igual em toda a família e o motor
põe os adjetivos dinâmicos depois ("o snapjaw caçador ensanguentado").

---

## 2. Termos principais

### 2.1 Classes-base de animais (aparecem em querubins, golens, descrições e facções)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :---: | :--- | :--- |
| ape | símio | M | macaco | glossário: Símio Mutante, Deus Símio |
| baboon | babuíno | M | — | |
| bat | morcego | M | — | |
| bear | urso | M | — | "talking bear" → urso falante |
| bird | ave | F | pássaro (M) | glossário: Ave Mutante |
| cat | gato | M | — | |
| clam | marisco | M | molusco-gigante | "giant clam" → marisco gigante |
| crab | caranguejo | M | — | |
| dog | cão | M | cachorro | glossário: Cão Mutante |
| fish | peixe | M | — | |
| insect | inseto | M | — | |
| ooze (classe/facção) | lodo | M | geleia | coerente com o líquido "lodo negro"; *jelly* → geleia |
| reptile | réptil | M | — | |
| frog | sapo | M | rã | glossário: Sapo Mutante |
| spider / arachnid | aranha / aracnídeo | F / M | — | |
| tortoise | tartaruga | F | jabuti | |
| urchin | ouriço | M | — | glossário: Arroto de Ouriços |
| worm | verme | M | minhoca (F) | |
| goat | cabra | F | bode (M) | |
| pig / swine | porco / suíno | M | — | "swine cherub" → querubim suíno |
| boar | javali | M | — | blueprint fixo masculino |
| antelope | antílope | M | — | |
| equine | equino | M | — | glossário: Equino Mutante |
| mollusk / snail / slug | molusco / caracol / lesma | M / M / F | — | |
| robot | robô | M | — | |
| cannibal | canibal | M | — | comum de dois (o/a canibal) |
| hermit | eremita | M | — | comum de dois; facção já "eremitas" no mod |
| stranger | forasteiro | M | estranho | querubim dos "Strangers" |
| pottery | cerâmica | F | — | "pottery cherub" (Newly Sentient Beings) |
| mushroom / fungus | cogumelo / fungo | M | — | |
| flower / root / vine / tree / bush / succulent | flor / raiz / trepadeira / árvore / arbusto / suculenta | F/F/F/F/M/F | — | glossário seção 3 |
| fractus | fractus | M | — | ver lote F/J (planta do Diaspora) |
| lichen | líquen | M | — | |

### 2.2 Espécies (animais e monstros)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :---: | :--- | :--- |
| hulking / shrewd baboon | babuíno corpulento / astuto | M | — | |
| quartz baboon | babuíno de quartzo | M | — | |
| cyclopean gibbon | gibão ciclópico | M | — | |
| two-headed boar | javali de duas cabeças | M | javali bicéfalo | |
| cave spider | aranha-das-cavernas | F | — | |
| phase spider | aranha de fase | F | — | glossário: Faseamento, canhão de fase |
| ray cat ⚠️ | gato-raio | M | gato-de-raios | pelo que curva a luz das estrelas |
| croc | crocodilo | M | croco | "raw croc meat" → carne crua de crocodilo |
| feral dog / guard dog | cão selvagem / cão de guarda | M | — | |
| electrofuge ⚠️ | eletrófugo | M | electrofuge | aranha elétrica |
| scorpiock ⚠️ | escorpioque | M | scorpiock | |
| giant amoeba | ameba gigante | F | — | |
| giant beetle / clockwork beetle | besouro gigante / besouro de corda | M | besouro mecânico | "de corda" = brinquedo de corda (tique-taque) |
| beetlebum ⚠️ | besouro-vagabundo | M | besouro-bundudo | come o lixo do chão; trocadilho *bum* |
| giant centipede (nest) | centopeia gigante (ninho de centopeia gigante) | F (M) | — | |
| giant dragonfly | libélula gigante | F | — | |
| glowcrow ⚠️ | corvo-luzente | M | corvo-lume | família *glow-* → "-luzente" |
| glowfish ⚠️ | peixe-luzente | M | peixe-lume | |
| glowmoth ⚠️ | mariposa-luzente | F | mariposa-lume | cf. mariposa-gama |
| horned chameleon | camaleão-chifrudo | M | camaleão chifrudo | |
| irritable tortoise | tartaruga irritadiça | F | — | |
| salamander | salamandra | F | — | |
| salthopper ⚠️ | gafanhoto-do-sal | M | saltador-do-sal | |
| leech / bloated leech | sanguessuga / sanguessuga inchada | F | — | |
| chute crab ⚠️ | caranguejo-de-duto | M | caranguejo-de-calha | |
| eyeless crab / eyeless king crab | caranguejo-cego / caranguejo-rei cego | M | — | *king crab* = caranguejo-rei |
| great magma crab | grande caranguejo de magma | M | — | "grande" antes, como "grande dorso-salino" |
| honey skunk | gambá-de-mel | M | cangambá-de-mel | |
| knollworm / plated knollworm ⚠️ | verme-de-outeiro / verme-de-outeiro blindado | M | verme-do-cômoro | *knoll* = outeiro |
| seedsprout worm | verme-broto | M | verme-de-broto | |
| segmented mirthworm ⚠️ | verme-risonho segmentado | M | minhoca-da-alegria segmentada | |
| worm of the earth | verme da terra | M | — | cadáver: "earthworm corpse" → cadáver de verme da terra |
| waveform worm | verme de forma de onda | M | verme ondulatório | glossário: Forma de Onda |
| slugsnout ⚠️ | focinho-de-bala | M | slugsnout | porco que atira "balas" de ranho |
| girshling ⚠️ | girshling | M | — | **mantido** (lore do Giro) |
| defanged / rank / plasmatic / polarized / cryptic / burrowing girshling | girshling desdentado / fétido / plasmático / polarizado / críptico / escavador | M | — | *rank* = fétido (lodo de morte, doença) |
| conjoined girshlings | girshlings siameses | MP | — | blueprint "collective" |
| girshling cresh ⚠️ | creche de girshlings | F | ninhada de girshlings | ovos em resina |
| goatfolk ⚠️ | goatfolk | M | povo-bode | invariável (o/a goatfolk, os goatfolk) |
| goatfolk bully / hornblower / sower | goatfolk valentão / corneteiro / semeador | M | brigão / tocador de chifre | |
| goatfolk yurtwarden / shaman / thrall | goatfolk guardião da iurta / xamã / servo | M | — / — / lacaio | Warden = Guardião; *yurt* = iurta |
| snapjaw scavenger / hunter / shotgunner | snapjaw catador / caçador / escopeteiro | M | — | |
| snapjaw brute / warrior / warlord | snapjaw brutamontes / guerreiro / senhor da guerra | M | — / — / caudilho | |
| snapjaw troglodyte | snapjaw troglodita | M | — | |
| snapjaw feeder / spearfiend / trapper / howler | snapjaw devorador / lanceiro-fera / armadilheiro / uivador | M | — / demônio da lança / — / — | |
| breathbeard ⚠️ | barba-de-sopro | F | barbudo-de-sopro (M) | lagartos com papo de gás |
| flamebeard / sleetbeard / tartbeard / nullbeard | barba-de-chama / barba-de-geada / barba-azeda / barba-nula | F | — | sopros de Fogo, Gelo, Corrosivo, Normalidade |
| gallbeard / dreambeard / stillbeard / mazebeard | barba-de-fel / barba-de-sonho / barba-de-pasmo / barba-de-labirinto | F | — / — / barba-imóvel / — | Venenoso, Sonífero, Atordoante, Desnorteante |
| elder X (breathbeards) | X ancião/anciã → "barba-de-chama anciã" | F | — | |
| cragmensch ⚠️ | cragmensch | M | — | mantido, como *glittermensch* |
| cragmensch brainer / boulderer / luminary | cragmensch quebra-cucas / lança-pedras / luminar | M | rachador / arremessa-pedras / — | |
| drowsing / addling urchin | ouriço sonolento / ouriço desnorteante | M | — | |
| electric snail | caracol elétrico | M | — | |
| spitting slug | lesma cuspideira | F | — | |
| ickslug ⚠️ | lesma-eca | F | ickslug | *ick* = "eca" |
| snailmother | mãe-caracol | F | caracol-mãe | blueprint feminino; "snail egg" → ovo de caracol |
| fire ant queen | rainha formiga-de-fogo | F | rainha das formigas-de-fogo | blueprint feminino |
| black / blue / brown / green jell | geleia negra / azul / marrom / verde | F | — | coerente com geleia-zero |
| gelatinous frustum / prism ⚠️ | frusto gelatinoso / prisma gelatinoso | M | tronco gelatinoso | *frustum* = frusto (geometria) |
| humor / gyrohumor ⚠️ | humor / giro-humor | M | — | humores = "pedaços erodidos da terra" (os quatro humores) |
| soupy sludge ⚠️ | lama caldosa | F | lodaçal caldoso | adjetivos do Liquids.xml aprovado |
| hyrkhound ⚠️ | hyrkhound | M | cão-hyrk | mastim de ácido dos Mecanimistas |
| ixlthyxl ⚠️ | ixlthyxl | M | — | peixe dos frisos |
| juice sap ⚠️ | chupa-carga | M | suga-energia | morcego que rouba energia das células |
| mimic | mímico | M | — | |
| molting basilisk (husk) ⚠️ | basilisco em muda / casca de basilisco em muda | M / F | — | a criatura **exibe** "husk": gênero F enquanto disfarçada |
| rimewyk ⚠️ | rimewyk | M | iguana-geada (F) | |
| slumberling ⚠️ | dorminhoco | M | sonequinha | urso que volta a dormir |
| urchin belcher | arrotador de ouriços | M | — | glossário: Arroto de Ouriços |
| white esh ⚠️ | esh branco | M | — | ave pernalta "de penas brancas como chama" |
| bloated pearlfrog | sapo-pérola inchado | M | — | |
| adiyy / agolzvuv ⚠️ | adiyy / agolzvuv | M | — | mantidos |
| monad ⚠️ | mônada | F | — | ser altamente entrópico |
| svardym hatchling / scrounge / jut / eld ⚠️ | svardym filhote / fuçador / lasca / ancião | M | — / catador / saliente / velho | Scrounge = Fuçar (glossário) |
| svardym egg sac | bolsa de ovos de svardym | F | — | |
| mopango charioteer / pilgrim / tombdweller / watcher | mopango auriga / peregrine / tumbícola / vigia | M | — / — / morador da tumba / — | pronomes *ey/em* → **ile/dile, le/ume**: preferir palavras invariáveis |
| gyre wight apotheote | espectro do Giro apoteota | M | — | |
| gyre wight of Bethsaida / of Shug'ruith | espectro do Giro de Bethsaida / de Shug'ruith | M | — | |
| baetyl / sparking baetyl ⚠️ | bétilo / bétilo faiscante | M | baetyl | palavra real em português |
| nephal | nefal (pl. Nephilim → nefilim) | M | — | glossário seção 4; honorífico "Girsh" mantido |
| troll / troll king / troll foal | troll / rei troll / filhote de troll | M | — / — / troll-potro | |
| sated dreamcrungle | dreamcrungle saciado | M | — | |
| giant heap of chrome scrap | pilha gigante de sucata de cromo | F | — | |

### 2.3 Robôs, torretas e humanoides genéricos

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :---: | :--- | :--- |
| miner Mk I / Mk II | minadora Mk I / Mk II | F | mineradora | blueprint **feminino**; ela põe minas (minador = quem arma minas) |
| turret tinker | artífice de torretas | M | — | Tinker = Artífice; "chaingun/laser/low-light laser turret tinker", "phase cannon tinker" combinam com o lote A |
| chromeling ⚠️ | cromelinho | M | chromeling | |
| cloneling ⚠️ | clonelinho | M | clonador | |
| scrap shoveler ⚠️ | escavador de sucata | M | removedor de sucata | "reprogrammed scrap shoveler" → escavador de sucata reprogramado |
| waydroid ⚠️ | droide de patrulha | M | waydroide | guarda de Grit Gate |
| plastronoid ⚠️ | plastronoide | M | — | |
| mercurial ⚠️ | mercurial | M | — | substantivado; o shader `{{mercurial\|...}}` fica |
| traipsing mortar | morteiro andarilho | M | — | |
| boosterbot ⚠️ | robô injetor | M | boosterbô | atira tônicos/injetores |
| diplomacy droid | droide diplomático | M | droide de diplomacia | |
| anomaly extinguisher ⚠️ | extintor de anomalias | M | — | |
| pulsed field magnet | ímã de campo pulsado | M | — | |
| decarbonizer | descarbonizador | M | — | glossário (mutação) |
| turret / microturret | torreta / microtorreta | F | — | glossário: Implantar Torreta |
| musket / rifle / chaingun / laser / rocket turret | torreta de mosquete / de fuzil / de metralhadora giratória / laser / de foguetes | F | — | nomes de arma: ver lote A |
| chain laser emplacement | posto de laser encadeado | M | bateria de laser encadeado | |
| temple mecha mk Ia / Ib | mecha do templo Mk Ia / Ib | M | — | glossário seção 4 |
| mecha power core | núcleo de energia do mecha | M | — | |
| cannibal / juicing cannibal | canibal / canibal dopado | M | canibal anabolizado | *juicing* = tomando "suco" (tônicos) |
| scrap-clad / hide-sheathed hermit | eremita de sucata / eremita de peles | M | eremita vestido de sucata | sem particípio = sem concordância |
| trash monk ⚠️ | monge do lixo | M | — | feminino: monja (ver seção 4) |
| psyberneticist | psiberneticista | M | — | comum de dois |
| Issachari raider / rifler | saqueador / fuzileiro issachari | M | — | gentílico: ver lote E; Marauder = Saqueador |
| novice / dervish / hunter of the Sightless Way | noviço / dervixe / caçador da Senda sem Vista | M | — | glossário (arquidervixe, Buscadores) |

### 2.4 Armas naturais e projéteis

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :---: | :--- | :--- |
| fist / metal fist | punho / punho de metal | M | — | |
| bite / vicious bite | mordida / mordida feroz | F | — | |
| fangs | presas | FP | — | |
| claw / claws | garra / garras | F / FP | — | glossário |
| crab claw / monstrous claw / red-hot claw | pinça de caranguejo / pinça monstruosa / pinça em brasa | F | — | garra de crustáceo = **pinça** (glossário: Pinça Gigante) |
| pincer | pinça | F | — | Burrowing Pincers → Pinças Escavadoras |
| hoof / kick | casco / coice (animal), chute (mecha) | M | — | Burrowing Hooves → Cascos Escavadores |
| manipulator | manipulador | M | — | |
| knob / stud / blunt end | protuberância / cravo / ponta romba | F / M / F | — | golens de objetos |
| peck / hooked beak | bicada / bico em gancho | F / M | — | |
| curved horns / curly horns | chifres curvos / chifres encaracolados | MP | — | |
| thorns / frond | espinhos / fronde | MP / F | — | |
| large / rending mandibles | mandíbulas grandes / dilacerantes | FP | — | |
| crab-crushing / gnashing beak | bico quebra-caranguejo / bico rangente | M | — | |
| crushing bands | anéis esmagadores | MP | — | vermes e kraken do sal |
| tusks | presas | FP | colmilhos | igual a *fangs* em PT |
| gaze / mutating gaze | olhar / olhar mutagênico | M | — | |
| flash of neon / flash of light | lampejo de neon / lampejo de luz | M | — | |
| slugsnout slug / slug (projétil) ⚠️ | bala de ranho / bala | F | bala de focinho | descrição: "scood" seco vira "snoutshot" |
| scrap saw / scrap shovel | serra de sucata / pá de sucata | F | — | |
| shockrod | bastão de choque | M | — | |
| scalpel | bisturi | M | — | |
| gimbal | cardã | M | — | arma do plastronoide |
| launch assembly | conjunto de lançamento | M | — | |
| hoary fist | punho encanecido | M | punho grisalho | |
| oozing / luminous / sludgy / gooey / giant / slimy pseudopod | pseudópode lodoso / luminoso / lamacento / melecado / gigante / gosmento | M | — | adjetivos = Liquids.xml aprovado |
| entropic pseudopod | pseudópode entrópico | M | — | |
| electric-snail flail | mangual de caracol elétrico | M | — | |
| acid-wet fangs / gore-brushed fangs | presas encharcadas de ácido / presas sujas de sangue | FP | — | |
| psychic / achromous / stony / adumbral bite | mordida psíquica / acromática / pétrea / umbral | F | — | Haggabah: "Vereda Umbral" |
| icy jaws / tricuspid teeth | mandíbulas gélidas / dentes tricúspides | FP / MP | — | |
| ice-encrusted fist / adumbral hand / red hand / helpful hand | punho incrustado de gelo / mão umbral / mão vermelha / mão prestativa | M / F | — | |
| barbed foreleg / midleg | pata dianteira farpada / pata média farpada | F | — | |
| booster gun | pistola injetora | F | — | |
| point-defense laser / mallet | laser de defesa pontual / marreta | M / F | — | |
| glinted nail claw / filed fangs | garra de unhas reluzentes / presas limadas | F / FP | — | |
| pneumatic piston / cyclopean arm | pistão pneumático / braço ciclópico | M | — | |
| distortion field / naser cannon / naser beam | campo de distorção / canhão naser / feixe naser | M | — | "naser" mantido |
| molecular cannon beam / proton beam / targetting beam | feixe de canhão molecular / de prótons / de mira | M | — | |
| machined edge / machine hull / shoulder-mounted light cannon / vertical launcher | gume usinado / casco de máquina / canhão de luz de ombro / lançador vertical | M | — | |
| spotted claw / fractal talon / finned tail / corded tail | garra malhada / garra de rapina fractal / cauda com barbatanas / cauda encordoada | F | — | talon = garra de rapina (glossário) |
| shunting kick / shave flaps | chute desviante / abas raspadoras | M / FP | — | Qas / Qon |
| webbed foot / mouth of crushed polyps / wad of ort | pé palmado / boca de pólipos esmagados / bolota de restos | M / F / F | — | svardym (*ort* = restos de comida) |
| sower's seed / seed / thistle | semente do semeador / semente / cardo | F / F / M | — | |
| cherubic bite / claw / fist / foot / kick / talons | mordida / garra / punho / pé / coice / garras de rapina querúbica(o)(s) | conforme núcleo | — | "querúbico" concorda: mordida querúbica, punho querúbico |
| cherubic pistil / nodule / handle / stranglehold / spines / bark / spade / bands / pseudopod | pistilo / nódulo / asa / gravata / espinhos / casca / pá / anéis / pseudópode querúbico(a)(s) | conforme núcleo | aperto estrangulador | *handle* do querubim de cerâmica = **asa** (de jarro) |
| mechanical cherubic X | X querúbico mecânico | — | — | "{{c\|mordida querúbica mecânica}}" |

**Armas de metacromo dos golens:** `metachrome` → ver lote A (material; proposta natural "metacromo"). Partes:
mitt **manopla**, spade **pá**, blade **lâmina**, point **ponta**, molars **molares**, trines **trinas** (alt. tridentes),
tusks **presas**, fangs **presas**, bulb **bulbo**, ridge(s) **crista(s)**, prow **proa**, horn **chifre**, corm **cormo**,
discs **discos**, scales **escamas**, thorns **espinhos**, bands **anéis**, tail **cauda**; ridged/bladed/pointed **estriado/
com lâminas/pontiagudo**; weapon/cudgel/axe/long blade/dagger **arma/clava/machado/lâmina longa/adaga** (ver lote A).

### 2.5 Querubins e golens (padrão, sem listar as 68 + 67 variantes)

* **Querubim + classe** (aposição, M): "baboon cherub" → **querubim babuíno**; "mechanical X cherub" → **querubim X
  mecânico**. Casos especiais: grazing → **querubim pastador**; pottery → **querubim de cerâmica**; stranger →
  **querubim forasteiro**; fractus → **querubim fractus**; mushroom → **querubim cogumelo**; ooze → **querubim lodo**;
  baetyl → **querubim bétilo**; bat (*Winged Mammals*) → **querubim morcego**.
* **Golem + espécie** (aposição) para seres; **golem de + X** para objetos e materiais: "bear golem" → **golem urso**;
  "bed/chair/door/table/wall/nest golem" → **golem de cama / cadeira / porta / mesa / parede / ninho**; crystal → **golem
  de cristal**; infrastructure → **golem de infraestrutura**; iron maiden → **golem de dama de ferro** (ver lote G);
  hover → **golem flutuante**; "bipedal/tripedal/quadrupedal/hexapodal/wheeled/humanoid robot golem" → **golem robô
  bípede / trípode / quadrúpede / hexápode / com rodas / humanoide**; "golem oddity" → **golem esquisito**.
  Espécies de outros lotes (dromad, hindren, slynth, urshiib, dawnglider): ver lote E.

### 2.6 Exemplos montados (só combinação de termos acima)

| EN | PT |
| :--- | :--- |
| giant honey weep | lágrima de {{w\|mel}} gigante |
| elder sleetbeard corpse | cadáver de barba-de-geada anciã |
| mechanical tortoise cherub | querubim tartaruga mecânico |
| snapjaw warlord | snapjaw senhor da guerra |
| plated knollworm corpse | cadáver de verme-de-outeiro blindado |
| rank girshling cresh | creche de girshlings fétidos |
| mopango charioteer golem | golem mopango auriga |
| pointed metachrome tail | cauda de {{metachrome\|metacromo}} pontiaguda |
| reprogrammed scrap shoveler | {{c\|escavador de sucata}} reprogramado |
| chaingun turret tinker | artífice de torretas de metralhadora giratória |

### 2.7 Weeps e sopas

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :---: | :--- | :--- |
| liquidlichen | líquen líquido | M | — | objeto-base |
| weep ⚠️ | lágrima | F | minadouro (M) | fungo parado sobre uma poça do seu líquido |
| giant X weep | lágrima de X gigante | F | — | X = nome do líquido aprovado (mel, cera derretida, tinta, seiva, lava, ácido, vinho, gosma, sidra, água, gel, asfalto, sal, óleo) |
| "A giant X weep" / "You spot a giant X weep." | "Uma lágrima de X gigante" / "Você avista uma lágrima de X gigante." | — | — | "An {{K\|ink}} weep" → "Uma lágrima de {{K\|tinta}}" |
| X pseudopod (sopas) | pseudópode + adjetivo do líquido | M | — | ácido, magmático, adocicado, açucarado, ceroso, betuminoso, aquoso, salgado, gosmento, untuoso, manchado de tinta, oleoso, ensanguentado, inebriante, condimentado, lamacento, melecado, pútrido, lodoso, luminoso, neutrônico, homogeneizado, nervoso, algáceo, radiante |

### 2.8 Outros lotes (só referência)

* **Ver lote F (flora/fungos)** — criaturas-planta deste arquivo: glowpad, jilted lover (thorns), prickler, qudzu (frond),
  seed-spitting vine / seed spitter / spitting plant, young / holographic ivory, feral lah (flabby leaf) e tumbling pod,
  aloe porta / pyra / fugues, asphodelyte, sprouting orb, thirst thistle / thistle pitcher, livid creeper, luminous
  hoarshroom, lurking beth, brooding puff / goldpuff / azurepuff / rosepuff / jadepuff, irritable palm, lagroot, red death
  dacca (red hand); materiais `Plank` (stave, mass, thatch). Weeps são fungos, mas ficam aqui (ver decisão 9).
* **Ver lote E (papéis e NPCs)** — apple farmer (e a filha), pig farmer, watervine farmer (glossário: Lavrador de
  Vinha-d'água), banana rancher, Mechanimist pilgrim / rummager, Templar / Templar squire, mysterious gunslinger
  (Pistoleiro), Daughter of Exile, Agate Severance Star (hindren), nomes dos mopango (Doyoba, Dadogom, Gyamyo, Yona,
  Vivira, Agyra, Lebah: **manter**), gentílico Issachari.
* **Ver lote A** — chaingun, low-light laser, phase cannon, musket, metachrome, poison-tipped spear, Issachar rifle.
* **Cadáveres** (padrão do lote F): "X corpse" → **cadáver de X** (M); "flayed / charred goatfolk corpse" → cadáver de
  goatfolk esfolado / carbonizado.

---

## 3. Pesquisa de lore (wiki.cavesofqud.com, API MediaWiki, 2026-12-12)

| EN | O que é no jogo (wiki + descrição) | Proposta | Alternativa | Página da wiki |
| :--- | :--- | :--- | :--- | :--- |
| girshling | Aranha de 8 patas da facção Girsh; uma das **sete pragas do Giro** ("girshlings devastaram o fruto e o trigo"); ainda come a vinha-d'água de Joppa | girshling (mantido) | girshlinho | Girshling, Gyre |
| girshling cresh | Nó de ovos em resina; "olhos espiam pela membrana" | creche de girshlings (*cresh* ≈ *crèche*) | ninhada | (sem página; descrição) |
| salthopper | Inseto de 6 patas "branco de sal-do-sol", salta; perigoso no início; mandíbula vira lâmina longa | gafanhoto-do-sal | saltador-do-sal (guarda o eco salt/saltar) | Salthopper |
| beetlebum | Besouro de abdômen-balão que **come itens largados no chão**; facção hedonistas pastadores | besouro-vagabundo (vaga-*bundo*: vagabundo + traseiro inchado) | besouro-bundudo | Beetlebum |
| slugsnout | Suíno; atira com o focinho um "slug"; o ranho ("scood") seca e vira "snoutshot" | focinho-de-bala; arma: bala de ranho | manter slugsnout | Slugsnout |
| juice sap | Morcego cujo ferrão **suga energia** de cada célula do alvo (biocapacitor) | chupa-carga (eco de chupa-cabra) | suga-energia | Juice_sap |
| weep | Fungos fixos (mutação Liquid Font) cercados por poça do seu líquido; gigantes = poça 5×5 | lágrima | minadouro | Honey_weep, Liquid_Font |
| breathbeard | Répteis de sopro; cada variedade tem um sopro e uma glândula (lote F) | barba-de-sopro (+ barba-de-chama etc.) | barbudo-de-sopro; manter | Breathbeard |
| glowcrow / glow- | Corvo de pele luminosa sob as penas; também peixe, mariposa, glowpad | "-luzente" para a família | "-lume" (como vaga-lume) | Glowcrow |
| white esh | Ave pernalta "de penas brancas como chama", bico de pescador (sem texto na wiki). *Esh* = "fogo" em hebraico | esh branco (mantido) | garça-esh | White_esh |
| baetyl | Pedra sagrada imóvel; explode em força neutrônica; os Mecanimistas a adoram. "Baetyl" = meteorito tido como divino | bétilo (termo real em PT) | manter baetyl | Baetyl |
| ixlthyxl | Peixe que aparece em frisos, margens e esculturas de luz; ver um vivo é um presságio | ixlthyxl (mantido) | — | Ixlthyxl |
| adiyy | Inseto semicego do bananal de Omonporch; o brilho do Fuso tirou sua cor; mordida acromática | adiyy (mantido) | — | Adiyy |
| agolzvuv | Mosca de Golgotha (asas grudadas por "leite de cano"); *zvuv* = mosca em hebraico (cf. Belzebu) | agolzvuv (mantido) | — | Agolzvuv |
| cragmensch | Gigantes de rocha de Bethesda Susa; alguns arrancam pedras de si para atirar | cragmensch (como glittermensch) | homem-penhasco | Cragmensch |
| humor / gyrohumor | "Pedaços erodidos da terra"; surge em uma de 4 formas (os quatro humores) | humor / giro-humor | — | Humor |
| monad | Ser altamente entrópico da Escada da Lua; termo de filosofia (Leibniz) e matemática | mônada | — | Monad |
| slumberling | Urso que dorme até ser atacado e tem 10% de chance por turno de voltar a dormir | dorminhoco | sonequinha | Slumberling |
| hyrkhound | Mastim de presas ácidas que acompanha os mestres de cães mecanimistas | hyrkhound (raiz *hyrk* inventada) | cão-hyrk | Hyrkhound |
| segmented mirthworm | Verme que se divide em dois e repete o processo | verme-risonho segmentado | minhoca-da-alegria | Segmented_mirthworm |
| knollworm | Verme de bico cuspidado que quebra xisto; cadáver entra na cura de fungos | verme-de-outeiro | verme-do-cômoro | Knollworm |
| chromeling | Robô dos Barathrumitas em Grit Gate, "meio chimpanzé, meio humano, meio criança" | cromelinho | manter chromeling | Chromeling |
| waydroid | Robôs construídos pelos Barathrumitas para guardar Grit Gate | droide de patrulha | waydroide | Waydroid |
| cloneling | Pirâmide flutuante com bisturis que clona criaturas com poção de clonagem | clonelinho | clonador | Cloneling |
| plastronoid | Robô de esferas de cromo em giroscópio; solta gás de normalidade ao morrer | plastronoide | — | Plastronoid |
| rimewyk | Iguana azul gigante com Ultrarraio Congelante, de Bethesda Susa | rimewyk (*wyk* inventado) | iguana-geada | Rimewyk |
| electrofuge | Aranha de pelos carregados de estática; ataque "Discharge" | eletrófugo | — | Electrofuge |
| goatfolk | Facção de cabras bípedes sapientes das selvas; mod já usa "vila de goatfolk" | goatfolk (mantido) | povo-bode | Goatfolk |
| svardym (fases) | Sapos bípedes do Recife de Paládio; *scrounge* junta bugigangas e cospe estilhaços de coral, *jut* talha uma lâmina de coral, *eld* é o raro que envelheceu | filhote / fuçador / lasca / ancião | catador / saliente / velho | Svardym, Svardym_scrounge, Svardym_eld |
| mopango | "Vigias da tumba"; anarquistas, contemplativos; **todos usam pronomes ey/em** | mopango + papéis invariáveis | — | Mopango |
| molting basilisk | Fica imóvel e aparece como "husk" (casca); a mordida petrifica | basilisco em muda / casca de basilisco em muda | — | Molting_basilisk |
| anomaly extinguisher | Robô cuja diretriz é "extinguir anomalias espaciais e temporais"; bomba de gás de normalidade | extintor de anomalias | — | Anomaly_extinguisher |
| gelatinous frustum | Matéria orgânica prensada em forma de prismatoide; engolfa a vítima | frusto gelatinoso | tronco gelatinoso | Gelatinous_frustum |
| soupy sludge | Lodo nascido da sopa primordial; absorve líquidos e ganha os ataques deles | lama caldosa | — | Soupy_sludge |
| scorpiock, chute crab, ickslug, mercurial, scrap shoveler, boosterbot | Sem lore além da mecânica (escorpião de sal; caranguejo dos dutos de Golgotha; filhotes da mãe-caracol; robô que se teleporta; robô de pá e serra; robô médico que atira tônicos) | escorpioque, caranguejo-de-duto, lesma-eca, mercurial, escavador de sucata, robô injetor | — | páginas homônimas |

---

## 4. Notas de gramática

1. **Gênero de cada grupo no blueprint (resolvido por herança):**
   * **"it" (*neuterperson*) → segue a palavra:** vermes, lesmas, caracóis, lampreia, kraken do sal; geleias, humores,
     amebas, frustos, lama caldosa; aranhas e girshlings; insetos (gafanhoto-do-sal, besouros, mariposas, adiyy);
     caranguejos; peixes; ouriços; marisco; estrelas (mônada, kraken estelar); torretas, artífices de torreta, mecha,
     descarbonizador, galgal, ímã; Shug'ruith.
   * **Sem gênero no blueprint ("they" padrão) → segue a palavra** (regra já implementada): robôs (cromelinho, droide,
     escavador de sucata, clonelinho, plastronoide...), ninhos, creches de girshlings, plantas.
   * **Sexo sorteado (*RandomGender male,female*, herdado de `Animal`/`Humanoid`):** mamíferos, aves, répteis, sapos,
     tartarugas, cabras, porcos, morcegos, ursos, gatos, cães, equinos, babuínos e símios, breathbeards, snapjaws,
     trolls, goatfolk, canibais, eremitas, monges do lixo. **Hoje** o artigo segue o `<xtagGrammar Gender>` (a palavra)
     e os pronomes seguem o sexo — ver decisão 3.
   * **Fixos:** minadora Mk I/II, rainha formiga-de-fogo, mãe-caracol, Qas, Qon (feminino); javali, reis trolls, Agolgot
     (masculino); girshlings siameses (*collective* → MP).
   * **Mopango (Vivira incluída): pronomes *elverson* (ey/em) → ile/dile, artigo le/ume** ("le mopango vigia"). Por isso
     os papéis devem ser invariáveis (vigia, auriga, tumbícola) ou levar `{g:o:a:e}` (peregrin{g:o:a:e} → "peregrine").
2. **Epicenos:** palavra feminina para criatura macho e vice-versa ("a salamandra", "a aranha", "a barba-de-chama",
   "o crocodilo", "a tartaruga", "o morcego") — artigo e adjetivos seguem a palavra (`xtagGrammar`).
3. **Papéis de humanoides com sexo sorteado** (snapjaw caçador, goatfolk valentão, canibal dopado, monge do lixo):
   o núcleo "snapjaw/goatfolk/canibal/eremita" é comum de dois, mas o qualificador varia. Usar `{g:o:a:e}` no nome
   (caçad{g:or:ora:ore}? → ver decisão 4) ou preferir invariáveis já escolhidos: **brutamontes, xamã, auriga, vigia,
   luminar, psiberneticista, eremita, canibal, troll**.
4. **Adjetivos que precisam de `{g:o:a:e}`** quando o núcleo varia ou quando o motor os aplica a outro nome: ancião/anciã
   (breathbeards: fixo "anciã" porque "barba" é F), desdentado, fétido, plasmático, polarizado, críptico, escavador(a),
   inchado, cego, blindado, segmentado, reprogramado, mecânico, querúbico, dopado, saciado, corpulento, astuto, sonolento,
   desnorteante (invariável), elétrico, gelatinoso, caldoso, luminoso, gigante (invariável).
5. **Só no plural:** girshlings siameses (MP); armas naturais com `Gender="plural"`: presas, garras, chifres, mandíbulas,
   anéis esmagadores, espinhos, dentes tricúspides, abas raspadoras, presas limadas, molares/trinas/presas/escamas/anéis de
   metacromo → `xtagGrammar` FP/MP.
6. **Cores `{{X|...}}` que mudam de posição:** a tag acompanha a palavra que ela pinta, na nova ordem:
   "{{c|soupy}} sludge" → "lama {{c|caldosa}}"; "{{g|rank}} fangs" → "presas {{g|fétidas}}"; "{{G|incandescent}} fangs" →
   "presas {{G|incandescentes}}"; "{{b|zigzag}} fangs" → "presas em {{b|zigue-zague}}"; "{{K|adumbral}} hand" →
   "mão {{K|umbral}}"; "{{G|acid-wet}} fangs" → "presas {{G|encharcadas de ácido}}"; "{{m|girshling}} corpse" →
   "cadáver de {{m|girshling}}"; "giant {{w|honey}} weep" → "lágrima de {{w|mel}} gigante"; "{{neutronic|neutronic}}
   pseudopod" → "pseudópode {{neutronic|neutrônico}}"; "ridged {{metachrome|metachrome}} bands" → "anéis de
   {{metachrome|metacromo}} estriados"; "giant heap of {{c|chrome}} scrap" → "pilha gigante de sucata de {{c|cromo}}".
7. **Nomes próprios** (`xtagGrammar Proper="true"`: reis trolls, nefilim, mopango nomeados, Agate Severance Star) não
   levam artigo — o motor já trata. Epítetos: ", Quem Parte Membros" etc. (glossário seção 4).
8. **Disfarce do basilisco:** o objeto vivo se chama "molting basilisk husk" → usar `Gender="F"` (casca) no basilisco
   também, para o artigo bater com o nome exibido.

---

## 5. Falas, ruídos e verbos (proposta)

### 5.1 Resposta a carinho (`PetResponse`, 3ª pessoa) e falas (`SimpleConversation`)

| Base | PetResponse EN → PT | Fala EN → PT |
| :--- | :--- | :--- |
| Creature (padrão) | stare at X blankly → **=subject.T= encara =object.t= sem expressão.** | — |
| Animal | growl softly → **rosna baixinho** | *soft growling* → *rosnado baixo* |
| Antelope | — | *idly grazes* → *pasta distraidamente* |
| Bat | — | *idly flaps wings* → *bate as asas à toa* |
| Bird | chirp → **pia** | — |
| Cat | meow → **mia** | — |
| Clam | shloop → **faz chlup** | *sitting open invitingly* → *aberto, convidativo* |
| Crab | croak → **coaxa** | *raucous croaking* → *coaxar estridente* |
| Dog | bark → **late** | — |
| Fish | gurgle → **gorgoleja** | *stares at you unblinking* → *encara você sem piscar* |
| Insect | buzz → **zumbe** | *sharp clicking* / *soft buzzing* → *estalidos agudos* / *zumbido suave* |
| Ooze | spurt → **esguicha** | *exudes loudly* / *soft gushing* → *exsuda ruidosamente* / *borbulhar suave* |
| Reptile | hiss → **sibila** | *soft hissing* → *silvo baixo* |
| Frog | croak → **coaxa** | *ribbits* → *coaxa* |
| Spider | — | *idly weaving* → *tece distraidamente* |
| Star | *xxxff* (mantido) | *inscrutably being* → *existe, inescrutável* |
| Tortoise | croak → **coaxa** | *sniffles and sneezes* → *funga e espirra* |
| Urchin / Worm | undulate → **ondula**; slither → **rasteja** | *idly undulating* → *ondula distraidamente* |
| Robot | beep and boop → **faz bip e bop** | *beep boop* (4 variações) → *bip bop* / *bop bip* / *bip bop bip* / *bop bip bop* |
| Ape | gibber → **tagarela** | *pounds chest* → *bate no peito* |
| Unimax | — | *soft nickering* → *relincho baixo* |
| Humanoid | — | "Moon and Sun. Wisdom and will." → **"Lua e Sol. Sabedoria e vontade."**; "May the earth yield for us this season." → **"Que a terra nos dê frutos nesta estação."**; "Peace, =player.formalAddressTerm=." → **"Paz, =player.formalAddressTerm=."** |

### 5.2 Ruídos de filhote (`YounglingNoise`)

*whine* → *ganido*; *growl* → *grrr*; *chirp* → *piu*; *mew*, *prrrup* → *miau*, *prrrup*; *shloop* → *chlup*;
*click*, *croak* → *clic*, *croac*; *blub* → *blub*; *bzzz* → *bzzz*; *squish*, *spurt* → *chlep*, *esguicho*;
*ssss* → *ssss*; *bthp* → *pfft*; *xxxff* (mantido); *undulate* → *ondula*; *slither* → *rasteja*; *beep*, *boop* →
*bip*, *bop*; *heh* / *heheh* / *heheheh* (snapjaw) → *rê* / *rerê* / *rererê*; *hoot* → *uh-uh*; *squeak* → *guincho*;
*rrrraaah* (goatfolk) mantidos; Creature padrão *heh* → *rê*.

### 5.3 Verbos de passagem de projétil (`PassByVerb`, 3ª pessoa; o padrão "whiz" já é **zune** no mod)

whiz **zune** · flicker **tremeluz** · zip **assobia** · spew **esguicha** · sizzle **chia** · flutter **esvoaça** ·
thrum **vibra** · crackle **crepita** · streak **risca o ar**. `TreatAsSolid`: "The darkness consumes =subject.t=!" →
**"A escuridão consome =subject.t=!"** (já existe no mod). Não há `DeathVerb` nem `Says` neste lote.

### 5.4 Outros textos curtos

* `HardMaterial`: bone **osso**, shell **concha** (marisco) / **casco** (tartaruga), chitin **quitina**, scale **escama**,
  membrane **membrana**, cocoon **casulo**, casing **carcaça**, spines **espinhos**.
* `BurrowingName`: Burrowing Claws **Garras Escavadoras** (glossário), Burrowing Pincers **Pinças Escavadoras**,
  Burrowing Hooves **Cascos Escavadores**.
* `NameForStatus` (exame tecnológico, como no mod): MunitionsFab **Fábrica de Munições**, ParticulateRepulsion **Repulsão
  de Partículas**, VibroTeeth **Vibrodentes**, TrackingDataProcessor **Processador de Dados de Rastreamento**,
  GammaLensing **Lente Gama**; FabricateVerb excavate **escava**; FabricateAlternateSource **escombros e sucata**.
* `RulesDescription`: "{{y|Reprogrammed by}} the Mechanimists" → "{{y|Reprogramado pelos}} Mecanimistas"; "This creature
  doesn't heal naturally and must be repaired." → "Esta criatura não se cura sozinha e precisa ser reparada."; chances
  de veneno/doença/ferrugem/confusão por golpe (padrão dos itens).
* Nefal: `StaticLikeReason` → **algum motivo de que ninguém se lembra**; `StaticHateReason` → **ter devorado um de seus
  filhotes**.
* `Food.Message` dos cadáveres (exemplos): "It tastes like rat meat." → "Tem gosto de carne de rato."; "It's shockingly
  delicious." → "É chocantemente delicioso." (trocadilho do eletrófugo preservado); "Delicious!" → "Delicioso!".
* `DescriptionPostfix` do besouro de corda: "There is sharp, persistent ticking emanating outward." → "Dele sai um
  tique-taque agudo e persistente."
* Fragmentos da Etapa 6 (`Skin`, `PoeticFeatures`, `Activity`, `SacredThing`, `HeroNameTitle*`...): traduzir na forma
  usada pelo gerador (Etapa 6); termos acima valem para eles (ex.: "spirit bear" → "urso-espírito", "clam god" → "deus
  marisco").

---

## 6. Decisões para o usuário

1. **Critério para nomes inventados** (seção 1). Opções: (a) manter tudo em inglês; (b) adaptar só a grafia;
   (c) **misto: manter raízes inventadas, adaptar neologismos latinos, traduzir compostos descritivos**. Recomendo **(c)**,
   que é o que o glossário já fez (dreamcrungle/glittermensch mantidos; caleidolesma, inseto-espelho, mariposa-gama
   traduzidos). Casos-limite para confirmar: **goatfolk** (manter, já usado no mod) × "povo-bode"; **hyrkhound** e
   **rimewyk** (manter) × "cão-hyrk"/"iguana-geada"; **slugsnout** → "focinho-de-bala" × manter.
2. **Família *glow-***: **corvo-luzente / peixe-luzente / mariposa-luzente** (recomendo) × "-lume" (corvo-lume) ×
   "-brilhante".
3. **Animais com sexo sorteado (decisão de motor):** (a) **epicenos: artigo, adjetivos e pronomes seguem a palavra**
   para animais não humanoides ("a salamandra... ela", "o urso... ele" mesmo se fêmea) — exige pequeno ajuste no patch de
   pronomes; (b) formas variáveis `urs{g:o:a}`, `gat{g:o:a}` para os mamíferos comuns, se o DisplayName aceitar `{g:}`;
   (c) deixar como está (artigo pela palavra, pronome pelo sexo). Recomendo **(a)**, com (b) só se o teste mostrar que
   `{g:}` funciona no nome.
4. **Papéis de humanoides com sexo sorteado** (caçador/caçadora): (a) `{g:or:ora:ore}` no nome (testar no motor);
   (b) **preferir palavras invariáveis** e, onde não der, masculino genérico; (c) só masculino. Recomendo **(b)** agora e
   (a) se o teste da decisão 3 confirmar suporte.
5. **Ordem nas variantes:** **espécie + qualificador** ("snapjaw caçador", "goatfolk xamã") × qualificador + espécie
   ("caçador snapjaw"). Recomendo a primeira (família agrupada, igual a querubim/golem).
6. **Breathbeards:** **barba-de-sopro / barba-de-chama / barba-de-geada / barba-azeda / barba-nula / barba-de-fel /
   barba-de-sonho / barba-de-pasmo / barba-de-labirinto** (F) × "barbudo-de-X" (M) × manter em inglês. Recomendo
   "barba-de-X" (eco de "Barba Negra"; o papo de gás é a "barba").
7. **Sufixo *-ling***: girshling **mantido** (lore); chromeling → **cromelinho**, cloneling → **clonelinho**, slumberling →
   **dorminhoco**. Alternativa: manter os três em inglês.
8. **Trocadilhos**: beetlebum → **besouro-vagabundo**; juice sap → **chupa-carga**; ickslug → **lesma-eca**; salthopper →
   **gafanhoto-do-sal** (claro) × **saltador-do-sal** (guarda o eco salt/saltar). Recomendo os três primeiros e
   "gafanhoto-do-sal".
9. **Weeps:** **lágrima de X** (F; recomendo — poético e curto) × "minadouro de X" × "líquen-choroso de X". Confirmar
   também que ficam neste lote (são fungos, mas a seção e o pedido os põem aqui).
10. **Golens e querubins:** aposição sem hífen ("golem urso", "querubim babuíno") e "golem de X" para objetos/materiais
    (recomendo) × hífen em tudo ("golem-urso", "querubim-babuíno") × "de" em tudo ("querubim de babuíno").

Dúvidas técnicas para o teste no jogo: se o `DisplayName` aceita `{g:...}` (decisões 3 e 4); se `NameForStatus`
aparece traduzido na tela de exame (o mod já traduz outros).
