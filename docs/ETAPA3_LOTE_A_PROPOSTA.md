# Etapa 3 — Lote A: Armas e materiais — PROPOSTA DE TERMOS

> **Status: APROVADA pelo usuário em 2026-12-14** (termos registrados em `GLOSSARIO.md` seção 7; alteração na decisão 2: `Hand-E-Nuke` → **Atômica-de-Bolso**; demais 9 decisões aprovadas conforme recomendado). Pronta para tradução.

- **Volume:** 414 objetos / ~860 textos (lista em `.decomp/etapa3_lotes/A_armas.tsv`).
- **Origem:** `Items.example.xml` (do começo até "End thrown weapons": clavas, adagas, machados, chicotes, lâminas longas,
  únicas corpo a corpo, fuzis, arcos, armas pesadas, pistolas, espingardas, únicas à distância, pedras, granadas,
  projéteis), `Data.example.xml` (nomes de item não identificado, bits, categorias de ingrediente, asteriscos) e
  `Mods.example.xml` (59 textos de modificações).
- **Destino:** `Base/Items.Armas.xml`, `Base/Data.xml`, `Base/Mods.xml`.
- **Dono de vocabulário:** este lote é dono dos **materiais** e dos **nomes de tipos de arma e munição**. Espécies → lote D;
  plantas → lote F; lugares → lote H; peças de armadura → lote B; grupos/NPCs → lote E.

## 1. Regra de montagem dos nomes (proposta)

**Núcleo + tipo + "de duas mãos" + "de MATERIAL"** — o material fica sempre no fim, como "de X"; o motor põe os
adjetivos dinâmicos (mods, "ensanguentado") depois do nome inteiro.

| EN | PT montado |
| :--- | :--- |
| `{{w|bronze}} mace` | `maça de {{w|bronze}}` |
| `{{Y|steel}} war hammer` | `martelo de guerra de {{Y|aço}}` |
| `two-handed {{Y|steel}} war hammer` | `martelo de guerra de duas mãos de {{Y|aço}}` |
| `{{w|bronze}} two-handed sword` | `espada de duas mãos de {{w|bronze}}` |
| `{{K|fullerite}} two-handed axe` | `machado de duas mãos de {{K|fulerita}}` |
| `{{B|folded carbide}} wristblade` | `lâmina de pulso de {{B|carboneto dobrado}}` |
| `{{K|flawless {{crysteel|crysteel}} great sword}}` | `{{K|montante de {{crysteel|cristaço}} impecável}}` |
| `{{zetachrome|zetachrome}} halberd` | `alabarda de {{zetachrome|zetacromo}}` |
| `{{R|thermal}} grenade mk II` | `granada {{R|térmica}} mk II` |
| `{{W|high-voltage}} arc winder` | `manivela de arco {{W|de alta tensão}}` |
| sharp + masterwork + `{{Y|steel}} dagger` (motor) | `adaga de {{Y|aço}} afiada primorosa` |

## 2. Termos principais

### 2.1 Materiais (dono: lote A)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| bronze / bell bronze | **bronze** / bronze de sino | M | — | "bell bronze" só nas descrições |
| iron / wrought iron / cast iron | **ferro** / ferro forjado / ferro fundido | M | — | |
| steel / carbon steel | **aço** / aço-carbono | M | — | |
| lead | **chumbo** | M | — | "lead slug" → bala de chumbo |
| leather | **couro** | M | — | |
| wooden / wood | **de madeira** | F | — | "wooden arrow" → flecha de madeira |
| obsidian | **obsidiana** | F | — | |
| carbide | **carboneto** | M | carbeto | ⚠️ já usado: "Chef de Carboneto", ossos de carboneto (Cybernetics). Metal azul ("azure metal") |
| folded carbide | **carboneto dobrado** | M | carboneto forjado em dobras | ⚠️ carbono "dobrado na forja" (como aço damasco) |
| carbide-folding (hammer) | **de dobrar carboneto** | — | dobra-carboneto | ⚠️ o martelo que dobra o carboneto |
| fullerite | **fulerita** | F | fullerita | ⚠️ já usado em Cybernetics; existe em PT (forma do fulereno) |
| crysteel | **cristaço** | M | aço-cristal | ⚠️ já usado em Cybernetics; cristal + aço |
| flawless crysteel | **cristaço impecável** | M | cristaço perfeito | "flawless" = **impecável** também nos bits ("cristal impecável") |
| zetachrome | **zetacromo** | M | zetachrome (manter) | ⚠️ zeta + cromo; tom roxo, fim de jogo |
| chrome | **cromo** / cromado (adj.) | M | — | coerente com "pirâmide de cromo" |
| azzurum | **azzurum** | M | azurro | ⚠️ só na descrição do vibrokhopesh; metal inventado (azzurro = azul) |
| plastifer | **plastifer** | M | plastiferro | ⚠️ plástico inventado (vibroadaga, chicote atordoante) |
| amber / opal | **âmbar** / **opala** | M / F | — | "amber-tipped", "opal-pommeled" |

### 2.2 Armas corpo a corpo — tipos

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| club | **porrete** | M | cacete | "Cudgel" (perícia/classe) já é **Clava**; evita colisão |
| wrench | **chave inglesa** | F | — | |
| pestle | **mão de pilão** | F | pilão | "pilão" sozinho, no Brasil, costuma ser o recipiente |
| staff | **cajado** | M | bastão | |
| walking stick | **bengala** | F | bordão | feita de talo-salino |
| mace | **maça** | F | clava | |
| war hammer / warhammer | **martelo de guerra** | M | — | |
| hammer | **martelo** | M | — | |
| maul | **marreta** | F | malho | |
| shillelagh | **shillelagh** | M | porrete irlandês | ver decisão 4 |
| rod | **bastão** | M | vara | stun rod → bastão atordoante; prayer rod → bastão de prece |
| baton | **cassetete** | M | bastão | syphon baton → cassetete {{syphon|sifonador}} |
| dagger | **adaga** | F | punhal | |
| kris | **kris** | M | cris (forma dicionarizada) | desert kris → kris do deserto |
| kukri | **kukri** | M | — | |
| utility knife | **canivete** | M | faca utilitária | "dobra-se sobre si mesma" |
| potter's knife | **faca de oleiro** | F | — | |
| butcher knife | **faca de açougueiro** | F | cutelo | |
| wristblade | **lâmina de pulso** | F | — | |
| cleaver | **cutelo** | M | — | etched cleaver → cutelo gravado |
| chisel | **cinzel** | M | — | |
| flyssa | **flyssa** | F | flissa | espada cabila real |
| battle axe | **machado de batalha** | M | — | |
| hand axe | **machadinha** | F | machado de mão | |
| two-handed axe | **machado de duas mãos** | M | — | |
| halberd | **alabarda** | F | — | |
| vinereaper | **ceifa-vinha** | M | foice de vinha (F) | ⚠️ crescente para cortar vinha-d'água |
| whip | **chicote** | M | — | stun whip → chicote atordoante |
| long sword | **espada longa** | F | — | |
| two-handed sword | **espada de duas mãos** | F | — | |
| great sword | **montante** | M | espadão | ver decisão 3 |
| two-handed (prefixo) | **de duas mãos** | — | a duas mãos | vai antes do material |
| vibro dagger / vibro blade | **vibroadaga** / **vibrolâmina** | F / F | — | prefixo "vibro-" colado |
| khopesh / vibrokhopesh | **khopesh** / **vibrokhopesh** | M | — | ceremonial → cerimonial |
| polyp | **pólipo** | M | — | sharpened polyp → pólipo afiado |
| maghammer | **magmartelo** | M | martelo magnético | ⚠️ trocadilho mag + hammer |
| gaslight | **de luz de gás** | — | gaslight (manter) / lume a gás | ⚠️ ver decisão 6 |

### 2.3 Armas à distância — tipos

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| rifle | **fuzil** | M | rifle | coerente com "Arco e Fuzil" |
| carbine | **carabina** | F | — | |
| sniper rifle | **fuzil de precisão** | M | fuzil de franco-atirador | |
| musket | **mosquete** | M | — | |
| laser rifle / laser pistol | **fuzil laser** / **pistola laser** | M / F | — | |
| chain (laser/pistol) | **de rajada** | — | em cadeia | atira vários projéteis por disparo; ver decisão 5 |
| chaingun | **metralhadora** | F | metralhadora giratória | |
| eigenrifle / eigenpistol | **eigenfuzil** / **eigenpistola** | M / F | autofuzil / autopistola | ⚠️ "eigen" (autovetor); ver decisão 7 |
| freeze ray | **raio congelante** | M | — | igual à mutação (Raio Congelante) |
| hypertractor | **hipertrator** | M | — | ⚠️ "raio trator"; "here ray" na descrição |
| light rail / hand rail | **trilho de luz** / **trilho de mão** | M | corrimão (trocadilho) | ⚠️ ver decisão 8 |
| spaser | **spaser** | — | — | ⚠️ sigla de física real; fuzil spaser, pistola spaser |
| phase cannon | **canhão de fase** | M | — | |
| bow / short bow / compound bow | **arco** / **arco curto** / **arco composto** | M | — | |
| dart gun | **lança-dardos** | M | zarabatana | é um arco com trilho |
| electrobow | **eletroarco** | M | — | `{{W|eletro}}{{c|arco}}` |
| turbow | **turboarco** | M | — | ⚠️ trocadilho turbo + bow |
| grenade launcher / missile launcher | **lança-granadas** / **lança-mísseis** | M | — | |
| flamethrower | **lança-chamas** | M | — | |
| pump (defoliant/fungicide/normality) | **pulverizador** | M | borrifador | "bomba" confundiria com explosivo |
| mortar tube | **tubo de morteiro** | M | morteiro | |
| arc cannon / linear cannon / blast cannon | **canhão de arco** / **canhão linear** / **canhão de impacto** | M | canhão de explosão | |
| swarm rack | **lançador de enxame** | M | colmeia de foguetes | ⚠️ arma da pirâmide de cromo |
| pistol / semi-automatic pistol | **pistola** / **pistola semiautomática** | F | — | |
| revolver / chrome revolver | **revólver** / **revólver cromado** | M | revólver de cromo | |
| grappling gun / longreach | **lança-arpéu** / **de longo alcance** | M | pistola de gancho | |
| arc winder | **manivela de arco** | F | bobinadora de arco | ⚠️ manivela em espiral que fecha um circuito |
| nullray pistol | **pistola de raio nulo** | F | — | |
| di-thermo beam | **feixe ditérmico** | M | — | HeatName/ColdName: `feixe {{R|ditérmico}}` |
| blood-gradient hand vacuum | **aspirador de mão de gradiente sanguíneo** | M | vácuo manual de gradiente sanguíneo | ⚠️ |
| space inverter | **inversor espacial** | M | — | troca de lugar com o alvo |
| psychal fleshgun | **pistola de carne psical** | F | arma de carne psíquica | ⚠️ ver decisão 9 |
| shotgun / pump / combat | **espingarda** / **espingarda pump** / **espingarda de combate** | F | espingarda de repetição | |

### 2.4 Munição e projéteis (nomes que aparecem no registro: "Uma bala de chumbo passa zunindo...")

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| projectile | **projétil** | M | — | |
| lead slug / slug | **bala de chumbo** / **bala** | F | — | "1D slug" → bala 1D |
| shotgun shell / blast of shot | **cartucho de espingarda** / **rajada de chumbo** | M / F | — | |
| arrow | **flecha** | F | seta | boomrose arrow → flecha de {{R|rosa-explosiva}} (planta: ver lote F) |
| missile / HE missile | **míssil** / **míssil AE** | M | míssil HE | AE = alto-explosivo |
| rocket | **foguete** | M | — | |
| mortar shell | **granada de morteiro** | F | — | |
| grapnel | **arpéu** | M | gancho | |
| laser beam / energy beam / heat beam / cold beam | **feixe de laser / de energia / de calor / de frio** | M | — | |
| energy bolt | **descarga de energia** | F | raio de energia | |
| dot vector | **vetor pontual** | M | vetor-ponto | ⚠️ projétil do eigenfuzil |
| long photon | **fóton longo** | M | — | |
| plasmon | **plásmon** | M | — | |
| stream of flame / of gas | **jato de chamas** / **jato de gás** | M | — | |
| electrical arc | **arco elétrico** | M | — | |
| ion packet | **pacote de íons** | M | — | |
| pressurized energy | **energia pressurizada** | F | — | massNoun |
| nothing (nullray) | **nada** | M | — | ⚠️ nome próprio de piada: "Nada passa por você!" |
| blood plasma vacuum | **vácuo de plasma sanguíneo** | M | — | |
| psychic throb | **pulsação psíquica** | F | — | |
| mine | **mina** | F | — | |

### 2.5 Arremesso, pedras e granadas

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| grenade / `[Grenade]` | **granada** / `[Granada]` | F | — | "mk I/II/III" mantido |
| sleep / poison / stun gas | **de gás sonífero / venenoso / atordoante** | — | — | glossário (gases) |
| acid gas | **de gás ácido** | — | — | ≠ gás corrosivo da mutação |
| flashbang | **de luz e som** | — | atordoante luminosa / flashbang | ver decisão 10 |
| thermal / freeze | **térmica** / **congelante** | F | — | adjetivos depois de "granada" |
| high explosive | **de alto explosivo** | — | alto-explosiva | |
| EMP | **PEM** | — | EMP | ver decisão 10 (coerente com "Pulso Eletromagnético") |
| normality gas / stasis / resonance / plasma / gravity | **de gás de normalidade / de estase / de ressonância / de plasma / de gravidade** | — | — | |
| defoliant / fungicide | **desfolhante** / **fungicida** | — | — | adjetivos invariáveis em gênero |
| spring-turret | **de torreta-mola** | — | de torreta de mola | glossário: Implantar Torreta |
| time dilation / glitter / phase shift | **de dilatação temporal / cintilante / de mudança de fase** | — | — | glossário: Pó Cintilante |
| Hand-E-Nuke | **Nuke-à-Mão** | F | Hand-E-Nuke (manter) / Atômica-de-Bolso | ⚠️ ver decisão 2 |
| geomagnetic disc | **disco geomagnético** | M | — | |
| throwing axe | **machado de arremesso** | M | — | |
| cast net | **tarrafa** | F | rede de arremesso | rede de pescador de arremesso |
| stone / boulder | **pedra** / **rocha** | F / F | pedregulho (M) | small/medium/large → pequen{g:o:a:e}/médi{g:o:a:e}/grande |
| berry / plump berry / pedicels | **baga** / **baga rechonchuda** / **pedicelos** | F / F / MP | — | da mutação Bagas Explosivas |

### 2.6 Armas únicas e nomes próprios

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| Shayna / Ari / Yal | **manter** | M | — | machados hindren (nomes próprios); gênero do núcleo "machado" |
| Caslainard / Polluxus | **manter** | M | — | Castor e Pólux; a wiki usa "his" |
| La Jeunesse | **manter** | F | A Juventude | francês; "La" já é artigo feminino |
| Fist of the Ape God | **Punho do Deus Símio** | M | Punho do Deus-Macaco | epíteto de Oboroqoru (confirmar com lote D/E) |
| Ruin of House Isner | **Ruína da Casa Isner** | F | — | pistola lendária; Isner mantido |
| billowing conch of the Aji | **concha fumegante dos Aji** | F | concha esfumaçante dos Aji | Aji mantido |
| grandfather horn | **berrante-avô** | M | chifre-avô / trompa ancestral | ⚠️ ver decisão 1 |
| Issachar rifle | **fuzil de Issachar** | M | fuzil issacarita | tribo Issachari → ver lote E |
| etched cleaver (Difucila) | **cutelo gravado** | M | — | Difucila e Sparafucile mantidos |
| rhinox-skull maul | **marreta de crânio de rhinox** | F | — | rhinox → ver lote D |
| amber-tipped staff | **cajado com ponta de âmbar** | M | — | |
| opal-pommeled steel battle axe | **machado de batalha de aço com pomo de opala** | M | — | |
| Aji, Isner, Sparafucile, Difucila, Saad | **manter** | — | — | nomes próprios |
| Moghra'yi, Fuming God Sea, Icepyres, Bowl of Iris, Pale Sea | ver lote H | — | — | só nas descrições |
| brinestalk, watervine, witchwood, nutwood, kingswood, boomrose | ver lote F | — | — | glossário já tem talo-salino, vinha-d'água |
| salthopper, mangoat, rhinox | ver lote D | — | — | |

### 2.7 `Data.xml` — item não identificado, bits, ingredientes

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| weird artifact | **artefato esquisito** | M | artefato estranho | mantém "weird" ≠ "strange" |
| odd trinket | **bugiganga curiosa** | F | bugiganga esquisita | |
| strange tubes / tube | **tubos estranhos** / **tubo** | MP / M | — | só plural |
| strange furniture | **mobília estranha** | F | — | massNoun; adjunctNoun "example" → **peça** |
| bizarre contraption | **engenhoca bizarra** | F | — | |
| strange piece of meat / strange plant | **pedaço de carne estranho** / **planta estranha** | M / F | — | |
| pistol, rifle, cannon, bow, grenade | **pistola, fuzil, canhão, arco, granada** | | | |
| club, knife, sword, axe | **porrete, faca, espada, machado** | | | |
| shield, armor, helmet, mask, cloak, boots, gloves, goggles | **escudo, armadura, elmo, máscara, manto, botas, luvas, óculos** | | | confirmar com lote B; armor = massNoun |
| jewelry / backpack / bottle / data disk / tool | **joia / mochila / garrafa / disco de dados / ferramenta** | F/F/F/M/F | — | adjunctNoun "piece" → peça |
| milky / smokey / rosey / turquoise / cobalt | **leitoso / enfumaçado / rosado / turquesa / cobalto** | (tubo: M) | — | adjetivo depois: `tubo {{Y|leitoso}}` |
| mossy / gold-flecked / muddy / violet / platinum | **musgoso / salpicado de ouro / lamacento / violeta / platinado** | | — | |
| scrap power systems / crystal / metal / electronics | **sucata de sistemas de energia / de cristal / de metal / eletrônica** | F | — | bits A–D |
| phasic power systems / flawless crystal / pure alloy / pristine electronics | **sistemas de energia fásicos / cristal impecável / liga pura / eletrônicos imaculados** | | — | bits 1–4 |
| nanomaterials / photonics / AI microcontrollers / metacrystal | **nanomateriais / fotônica / microcontroladores de IA / metacristal** | | — | bits 5–8 |
| cooking "X-based" (64 valores) | **"de X"**, concordando com "efeitos" (MP) | | — | entra em "Adiciona efeitos =orList= às refeições": "de artefatos", "simples de plantas", "poderosos de sopro de fogo", "aleatórios, geralmente poderosos" |
| Data_Asterisk_* (Joppa, Grit Gate...) | ver lote H | | | nomes de lugar; só a frase "Postfix" é deste lote |

## 3. Pesquisa de lore (wiki.cavesofqud.com, consultada em 2026-12-12)

A wiki não tem páginas próprias dos materiais; para eles a fonte de lore são as descrições do jogo.

| EN | O que é no jogo | Proposta | Alternativa | Página da wiki |
| :--- | :--- | :--- | :--- | :--- |
| carbide | Metal "azul" de tier médio; ossos cibernéticos de "carboneto azul". | carboneto | carbeto | *Carbide dagger* (+ descrições) |
| folded carbide | "Listras de azul mostram onde a lâmina foi dobrada a carbono na forja"; o martelo "dobra-carboneto" bate o carboneto mais mole. | carboneto dobrado | carboneto forjado | *Folded carbide dagger* (sem texto) |
| fullerite | Metal "escuro, denso, fosco e sem estrelas", "como um meteorito". | fulerita | — | *Fullerite dagger* (sem texto) |
| crysteel / flawless | Carbono aquecido a temperaturas solares em moldes hexagonais; o vanádio das pinças de esmeralda dá o brilho verde e "imperfeiçoa" o metal (daí o "flawless"). | cristaço / cristaço impecável | aço-cristal | *Crysteel dagger* (sem texto) |
| zetachrome | Plasma de quarks e glúons preso em dobras 6D do espaço-tempo, extraído por seres e reaquecido em fornalhas estelares. | zetacromo | zetachrome | *Zetachrome dagger* |
| Gaslight (kris, flyssa, chisel) | Armas energizadas que dão luz e têm PV alto sem depender de Força; "feixe de luz pálida" sai do cabo. | kris / flyssa / cinzel de luz de gás | gaslight | *Gaslight*, *Gaslight kris* |
| maghammer | Clava de duas mãos com toros de magnetita que "grudam" em metal por 8–12 rodadas. | magmartelo | martelo magnético | *Maghammer* |
| grandfather horn | Chifre de "mangoat" com borlas, soprado pelos goatfolk (tocadores de chifre) para causar medo num raio de 10. | berrante-avô | chifre-avô | *Grandfather horn* |
| shillelagh | Porrete único do Tam em Joppa (ou do mercador dromad); "arte estrangeira" (irlandesa). | shillelagh | porrete irlandês | *Shillelagh* |
| billowing conch of the Aji | Concha de caracol fuliginosa, cheira a enxofre; solta gás aleatório; equipamento inicial do Filho-Deus Fumegante. | concha fumegante dos Aji | — | *Billowing conch of the Aji* |
| Fist of the Ape God | Clava de Oboroqoru, Ape God; sem limite de Força, +4 Ego. | Punho do Deus Símio | Deus-Macaco | *Fist of the Ape God* |
| La Jeunesse | Montante de cristaço de Zothom, o Penitente; francês "A Juventude" (sempre "se tornando algo novo"). | La Jeunesse (manter) | A Juventude | *La Jeunesse* |
| Ruin of House Isner | Pistola lendária do sultão-pistoleiro, escondida; conquista "The Spirit of Vengeance". | Ruína da Casa Isner | — | *Ruin of House Isner* |
| Caslainard / Polluxus | Espadas gêmeas do Crowsong (Kyakukya), de Castor e Pólux; conquista "Gemini". | manter | — | *Caslainard*, *Polluxus* |
| Shayna / Ari / Yal | Três machados ancestrais hindren (Bey Lah); Yal é "meio machado, meio ceifa-vinha". | manter | — | *Shayna*, *Ari* |
| etched cleaver / Difucila | Lâmina curta única do Dardi; feita por Sparafucile, "artesão do dano" de Grit Gate. | cutelo gravado | — | *Etched cleaver*, *Sparafucile* |
| ceremonial vibrokhopesh | Lâmina longa tier 7, PV = AV do alvo, alimentada por coletor de energia de ponto zero. | vibrokhopesh cerimonial | — | *Ceremonial vibrokhopesh* |
| iron vinereaper | Machado fraco de tier 2; crescente para ceifar o couro da vinha-d'água. | ceifa-vinha de ferro | foice de vinha | *Iron vinereaper* |
| desert kris | Lâmina curta inicial do Nômade; inspirada no crysknife de *Duna*. | kris do deserto | cris do deserto | *Desert kris* |
| Issachar rifle | Fuzil inicial dos fuzileiros issacaritas das dunas de sal. | fuzil de Issachar | — | *Issachar rifle* |
| eigenrifle / dot vector | Fuzil de alto tier cujos tiros atravessam todos os alvos da linha. | eigenfuzil / vetor pontual | autofuzil | *Eigenrifle* |
| hypertractor | "Raio trator" que puxa criaturas e objetos até quem atira. | hipertrator | — | *Hypertractor* |
| light rail / hand rail | Fuzil/pistola de luz (laser) com seis condutores e "armadura de fótons" (railgun de luz). | trilho de luz / trilho de mão | corrimão | *Light rail* |
| spaser | Cria nuvem de plasma no alvo; precisa esfriar 1 rodada. | spaser (manter) | — | *Spaser rifle* |
| psychal fleshgun | Pistola de carne movida a sangue; tiros psíquicos que atravessam paredes, contra a MA. | pistola de carne psical | arma de carne psíquica | *Psychal fleshgun*, *Psychal gland* |
| blood-gradient hand vacuum | Pistola que gera munição do sangue e cura quem atira. | aspirador de mão de gradiente sanguíneo | — | *Blood-gradient hand vacuum* |
| space inverter | Troca de lugar o atirador e o alvo. | inversor espacial | — | *Space inverter* |
| arc winder | Pistola sem PV; o projétil gera um arco elétrico que salta entre inimigos. | manivela de arco | bobinadora de arco | *Arc winder* |
| nullray pistol | Não causa dano; só anula gás e campos de normalidade. | pistola de raio nulo | — | *Nullray pistol* |
| chain laser / chaingun / chain pistol | Disparam vários projéteis por tiro (o laser, 3 de uma vez). | laser / pistola de rajada; metralhadora | em cadeia | *Chain laser*, *Chaingun*, *Chain pistol* |
| swarm rack | Arma principal da pirâmide de cromo; dispara barragem de foguetes. | lançador de enxame | colmeia de foguetes | *Swarm rack* |
| turbow | Arco que exige célula de energia; turbina de ar aumenta o PV das flechas. | turboarco | — | *Turbow* |
| boomrose arrow | Explode ao impacto (dano que não se esquiva nem bloqueia). | flecha de rosa-explosiva | — | *Boomrose arrow* |
| resonance grenade | Dano em área maior a estruturas, como a mutação Desintegração. | granada de ressonância | — | *Resonance grenade* |
| spring-turret grenade | Ao detonar, solta 1–3 microtorretas aliadas. | granada de torreta-mola | — | *Spring-turret grenade* |
| Hand-E-Nuke | Explosivo mais forte do jogo (10 milhões de força); trocadilho "handy nuke". | Nuke-à-Mão | Hand-E-Nuke | *Hand-E-Nuke* |
| rhinox-skull maul | Tirada do cadáver de rhinox; igual a martelo de guerra de cristaço, não é metal. | marreta de crânio de rhinox | — | *Rhinox-skull maul* |
| geomagnetic disc | Arma de arremesso energizada; sem energia vira arma fraca. | disco geomagnético | — | *Geomagnetic disc* |

## 4. Notas de gramática

**Gênero no objeto (`<xtagGrammar Gender>`):** pelo núcleo do nome — maça F, martelo M, marreta F, adaga F, espada F,
machado M, machadinha F, alabarda F, pistola F, fuzil M, carabina F, metralhadora F, espingarda F, flecha F, granada F,
bala F, mina F, pedra F, rocha F; nomes próprios de arma: M (machado/espada), exceto **La Jeunesse** e **Ruína da Casa
Isner** (F). Plurais só: **tubos estranhos** (MP), **pedicelos** (MP), **óculos** (MP), **luvas** (FP), **botas** (FP).

**Adjetivos fixos do lote que precisam de `{g:o:a:e}`** (entram como adjetivo do motor, não no DisplayName):
- tamanhos (`SizeAdjective`/`Adjective`): `pequen{g:o:a:e}`, `médi{g:o:a:e}`, `grande`, `gigantesc{g:o:a:e}`.
- `ChargedName`/`UnchargedName` e `HeatName`/`ColdName` são nomes completos (sem token).
- Os adjetivos de cor dentro do DisplayName ("tubo leitoso", "granada térmica") já vão escritos no gênero certo.

**Mods (`Mods.xml` + adjetivos já existentes em `Strings.Etapa4.Parte4.xml`):** a maioria dos adjetivos de modificação já
foi traduzida na Etapa 4 com `{g:o:a:e}`. O `TinkerDisplayName` (menu de Artefataria, fora de contexto) deve usar a
**mesma palavra no masculino**. Ajustes propostos nos já existentes:

| Mod (EN) | Hoje no mod | Proposta | Motivo |
| :--- | :--- | :--- | :--- |
| serrated | `{{Y|serri{{R|l}}hado}}` | `{{Y|serri{{R|l}}had{g:o:a:e}}}` | faltou concordância ("adaga serrilhada") |
| nulling | `anulador` | `anulador{g::a:e}` | "armadura anuladora" (o regex aceita forma vazia) |
| displacer | `deslocador` | `deslocador{g::a:e}` | "espada deslocadora" |
| recycling | `reciclador` | `reciclador{g::a:e}` | "armadura recicladora" |
| phase-conjugate | `conjugado de fase` | `conjugad{g:o:a:e} de fase` | "granada conjugada de fase" |
| airfoil | adj. `aerodinâmic{g:o:a:e}`, descrição "Aerofólio:" | descrição "Aerodinâmico:" | igualar rótulo e adjetivo |

`TinkerDisplayName` (59 textos, todos simples): lacquered **laqueado**, sturdy **robusto**, slender **esguio**, willowy
**esbelto**, fitted with suspensors **com suspensores**, jewel-encrusted **cravejado de joias**, drum-loaded **de tambor**,
scoped **com luneta**, liquid-cooled **refrigerado a líquido**, fitted with a beamsplitter **com divisor de feixe**,
nanon **nanon**, sharp **afiado**, masterwork **primoroso**, displacer **deslocador**, morphogenetic **morfogenético**,
serrated **serrilhado**, gigantic **gigantesco**, electrified **eletrificado**, freezing **congelante**, flaming
**flamejante**, counterweighted **contrapesado**, reinforced **reforçado**, flexiweaved **flexitramado**, recycling
**reciclador**, disguise **disfarce**, visored **com viseira**, padded **acolchoado**, lanterned **com lanterna**, fitted
with filters **com filtros**, two-faced **bifronte**, of terrifying/serene visage **de semblante aterrorizante/sereno**,
co-processor **coprocessador**, spiked **com espigões**, refractive **refrativo**, six-fingered **de seis dedos**,
gesticulating **gesticulante**, feathered **emplumado**, scaled **escamado**, wooly **lanudo**, snail-encrusted
**incrustado de caracóis**, spring-loaded **com molas**, fitted with cleats **com travas**, polarized **polarizado**, nav
**nav**, nulling **anulador**, high-capacity **de alta capacidade**, metered **com medidor**, radio-powered
**radioalimentado**, illuminated **iluminado**, extradimensional **extradimensional**, airfoil **aerodinâmico**,
phase-conjugate **conjugado de fase**, electromagnetically-shielded **com blindagem eletromagnética**, jacked
**conectável**, overloaded **sobrecarregado**, phase-harmonic **harmônico de fase**, engraved **gravado**, painted
**pintado**. Categorias (`TinkerCategory`): utility **utilidade**, rifles **fuzis**, melee weapons **armas corpo a corpo**,
armor **armadura**, ammo and energy cells **munição e células de energia**, grenades **granadas**.

**Incontáveis (massNoun):** energia pressurizada, mobília estranha, armadura (nome de item não identificado), plasma.
`adjunctNoun`: pair → **par**, piece → **peça**, example → **peça**.

**Cores que mudam de posição:** o termo dentro da tag vai junto com a palavra traduzida, mesmo que a ordem mude:
`{{Y|steel}} long sword` → `espada longa de {{Y|aço}}`; `{{R|thermal}} grenade` → `granada {{R|térmica}}`;
`{{Y|milky}} tube` → `tubo {{Y|leitoso}}`; `{{W|high-voltage}} arc winder` → `manivela de arco {{W|de alta tensão}}`;
`{{r|Fist}} of the {{Y|Ape God}}` → `{{r|Punho}} do {{Y|Deus Símio}}`. Quando a tag envolve o nome todo
(`{{K|{{crysteel|crysteel}} mace}}`, `{{c|stun whip}}`, `{{K|nullray pistol}}`) a estrutura é mantida e só o interior é
traduzido: `{{K|maça de {{crysteel|cristaço}}}}`. Shaders de sequência/alternância (`{{c-C-Y-W alternation|maghammer}}`)
recolorem letra a letra; nos nomes próprios mantidos não há mudança.

## 5. Verbos de dados (3ª pessoa do singular; entram em `Strings.DidX.xml`)

`PassByVerb` aparece em "X passa zunindo por você ao norte!" (e "Y se esquiva quando X passa..."):

| EN | PT | Usado por |
| :--- | :--- | :--- |
| whiz | **passa zunindo** | bala de chumbo |
| streak | **passa riscando** | feixes de laser, trilhos, spaser pistola, eletroarco, canhão de fase |
| hum | **passa zumbindo** | vetor pontual, fóton longo, plásmon, feixe do hipertrator |
| crackle | **passa crepitando** | raio congelante |
| whistle | **passa assobiando** | flechas |
| whoosh | **passa sibilando** | foguetes, míssil, jato de chamas |
| flicker | **passa tremeluzindo** | jato de desfolhante |
| rush | **passa em jorro** | jatos de fungicida e de normalidade |
| hurtle | **passa voando** | granada de morteiro, arpéu |
| leap | **passa saltando** | arco elétrico |
| dart | **passa como um dardo** | bala 1D |
| thrum | **passa vibrando** | energia pressurizada |
| fly | **passa voando** | pacote de íons |
| pass | **passa** | nada (raio nulo) |
| screech | **passa guinchando** | vácuo de plasma sanguíneo |
| swirl | **passa rodopiando** | pulsação psíquica |
| zing | **passa silvando** | rajada de chumbo |

Outros verbos: `BootSequence` do vibrokhopesh — buzz **zune**, hum **zumbe**, clack **estala**; `ActivationVerb` —
detonate **detona**, deploy **se desdobra** (granada de torreta-mola).
`NameForStatus` (nome do subsistema no escaneamento técnico; precedente: SpatialTransposer → Transpositor Espacial): Edge
**Gume**, ServoAssist **Servoassistência**, ProjectileDock **Encaixe de Projétil**, LoadingMechanism **Mecanismo de Carga**,
LinearAccelerator **Acelerador Linear**, PowerUplink **Conexão de Energia**, VitalityTransferSystem **Sistema de
Transferência de Vitalidade**, ExsanguinationMicrotubules **Microtúbulos de Exsanguinação**, BiodynamicExtractor **Extrator
Biodinâmico**, BiodynamicPsychalProjector **Projetor Psical Biodinâmico**, CirculatoryGraft **Enxerto Circulatório**.

## 6. Decisões para o usuário

1. **grandfather horn** (chifre de mangoat que os goatfolk sopram para dar medo): **berrante-avô** (recomendo: é um
   berrante de verdade), **chifre-avô** ou **trompa ancestral**?
2. **Hand-E-Nuke** (trocadilho "handy nuke"): **Nuke-à-Mão** (recomendo), **Atômica-de-Bolso** ou manter **Hand-E-Nuke**?
3. **great sword** (versão de duas mãos do cristaço/cristaço impecável): **montante** (recomendo, termo clássico),
   **espadão** ou **espada grande**?
4. **shillelagh**: manter **shillelagh** (recomendo; a descrição fala da "arte estrangeira") ou **porrete irlandês**?
   E **club** = **porrete** (recomendo, porque "Clava" já é a perícia Cudgel) ou **clava**?
5. **chain** (vários projéteis por tiro): chain laser / chain pistol → **laser de rajada / pistola de rajada** (recomendo)
   ou **em cadeia**? chaingun → **metralhadora** (recomendo) ou **metralhadora giratória**?
6. **gaslight** (kris, flyssa, cinzel com lâmina de luz): **de luz de gás** (recomendo: "kris de luz de gás"),
   **lume a gás** ou manter **gaslight**?
7. **eigen-** (eigenfuzil, eigenpistola; "dot vector"): manter **eigen-** (recomendo; "autofuzil" soaria "fuzil
   automático") ou **auto-** (de "autovetor")?
8. **light rail / hand rail** (trocadilho com trilho/corrimão): **trilho de luz / trilho de mão** (recomendo) ou
   **trilho de luz / corrimão de luz** (preserva o "handrail", perde o sentido de arma)?
9. **psychal** (inventado; também "psychal gland" do lote F): **psical** (recomendo, mantém a estranheza) ou **psíquico**?
   E fleshgun → **pistola de carne** (recomendo) ou **carnarma**?
10. **Granadas:** EMP → **PEM** (recomendo, coerente com "Pulso Eletromagnético") ou **EMP**? flashbang → **de luz e som**
    (recomendo) ou **flashbang**? E "two-handed" sempre **de duas mãos** antes do material ("martelo de guerra de duas
    mãos de aço") — de acordo?
