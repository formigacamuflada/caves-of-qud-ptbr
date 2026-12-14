# Etapa 3 — Lote I: Objetos ocultos (fim de jogo) — PROPOSTA DE TERMOS

> **Status: APROVADA pelo usuário em 2026-12-14** (termos registrados em `GLOSSARIO.md` seção 7; todas as 8 decisões aprovadas conforme recomendado, incluindo `Mover` → **andor**, `Arrivarium` → **Chegadouro**, `Northwise moors` → **ancoradouros rumo-norte**, `orquídea-estelar` com hífen e `anéis esmagadores`). Pronta para tradução.

- **Volume:** 310 objetos / ~657 textos (lista em `.decomp/etapa3_lotes/I_ocultos.tsv`).
- **Origem:** `Base/ExampleLanguage/HiddenObjects.example.xml` (texto com ▶) e `Base/ObjectBlueprints/HiddenObjects.xml`
  (blueprints crus). Seções: Ehalcodon, Fuso (Spindle) e mapa do North Sheva, estação espacial, Muralha Negra e Portão
  da Terra, Ponto de Tifaret, movedor (Mover), Cais dos Viajantes Estelares, cargueiro estelar, carrossel estelar, Arca do
  Norte, Espaço Entalhado em Madeira, Templo da Orquídea Estelar, mobília e criaturas da Coda (epílogo), slynth de
  Chiliad, Vigias Enterrados, figurinhas "If, Then, Else", objetos dos nefilim.
- **Destino:** `Base/HiddenObjects.xml`.
- **Fora deste lote** (só "ver lote X"): materiais (crysteel → cristaço, zetachrome → zetacromo, chrome → cromo,
  bronze) → **A**; espécies (girshling, cresh, kudu, moa, babuíno, bétilo, chime de Chavvah, sawhander...) → **D**;
  grupos e papéis (Mecanimista, Templário, Issachari, Naphtaali, Filhas do Exílio, eremita, mercador, guardião) → **E**;
  mobília-base herdada (baú, garrafa, vaso, forno, poste de tocha, placa, estátua) → **G**; nomes de zona (Muralha Negra),
  entulho → **H**; "estatueta" e títulos de livro → **C**.

## 1. Termos principais

### 1.1 Nomes próprios e termos estrangeiros (manter ou traduzir?)

O fim de jogo usa muito hebraico (vocabulário da Cabala e da menorá) e nomes inventados. A proposta é **manter**
esses termos como no jogo e traduzir só o que é inglês comum.

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| ⚠️ North Sheva / Sheva / Shevas | **Sheva do Norte** / sheva / shevas | M | manter "North Sheva" (já usado em 2 strings da Etapa 4) | *sheva* = "sete" em hebraico; ver decisão 2 |
| ⚠️ shesh qanim / shesh dacha / sheva dacha | **shesh qanim** / **dacha shesh** / **dacha sheva** | — / F / F | — | *shesh qanim* = "seis hastes" (os braços da menorá); manter |
| dacha | **dacha** | F | casa de campo | palavra russa já usada em PT |
| ⚠️ Gjaus | **Gjaus** | M | — | nome próprio do Fuso/elevador ("a fita de Gjaus"); "bending gjaus" é planta |
| ⚠️ Tifaret / sinnorot / Blue Shul | **Tifaret** / **sinnorot** / **Shul Azul** | — | — | *Tiferet* = sefirá central; *tzinorot* = canais; *shul* = sinagoga |
| ⚠️ Great Siach | **Grande Siach** | M | Grande Diálogo | *siach* = "conversa/discurso"; sala do núcleo da Arca |
| Samech / etz / Jy / Qv / Qor | **Samech** / **etz** / **Jy** / **Qv** / **Qor** | — | — | letra hebraica / "árvore" / nomes alienígenas |
| Covenate / Coven | **Covenato** / **Coven** | M | — | "Coven" já mantido nas strings da Etapa 4 |
| chibur / chiber | **chibur** | M | — | forma ritual dos Devoradores; manter |
| gimeleth | **gimeleth** | M | — | *gimel* (3ª letra hebraica) + *bat'leth* de Star Trek |
| sheyd / shedim | **sheyd** / **shedim** | M | — | demônio da tradição judaica; plural hebraico mantido |
| urshiib / Starshiib | **urshiib** / **starshiib** | M | — | espécie de Barathrum; manter (lote E usa o mesmo) |
| slynth | **slynth** (pl. **slynth**) | M | — | já usado invariável nas strings da Etapa 4 ("os slynth") |
| Resheph / Rebekah / Barathrum | **Resheph** / **Rebekah** / **Barathrum** | — | — | nomes próprios |
| Resheph, the Above | **Resheph, o do Alto** | M | Resheph, o Acima / o Altíssimo | ver decisão 3 |
| Ehalcodon / Starformed | **Ehalcodon** / **Astriforme** | — | Nascide das Estrelas | honorífico antes do nome; "astriforme" é invariável (bom para elu); ver decisão 5 |
| ⚠️ Spoken Ionic Within Covalency Heart | **Iônico Falado Dentro do Coração de Covalência** | M | manter em inglês | nome-poema do ser-árvore alienígena; ver decisão 4 |
| chiliad | **quilíade** | F | milênio | palavra dicionarizada (= mil anos); a Coda se passa 1.000 anos depois |
| Eaters / marble eaters | **Devoradores** / devoradores de mármore | M | — | glossário seção 2 |

### 1.2 O Fuso e o mapa do North Sheva (lugares exclusivos do fim de jogo)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| graphene ribbon | **fita de grafeno** | F | — | a fita por onde se sobe o Fuso |
| tethering arm | **braço de amarração** | M | — | |
| Spindle tether | **amarra do Fuso** | F | cabo do Fuso | `Proper`, artigo "a" |
| ⚠️ Arrivarium | **Chegadouro** | M | Arrivário / manter | câmara de chegada; ver decisão 2 |
| Earth Gate | **Portão da Terra** | M | — | `Proper` |
| Point of Tifaret | **Ponto de Tifaret** | M | — | |
| Northern Ark | **Arca do Norte** | F | — | |
| Starfarer's Quay | **Cais dos Viajantes Estelares** | M | Cais do Viajante Estelar | fundado por Resheph para receber visitantes do cosmos |
| Star Orchid Temple | **Templo da Orquídea Estelar** | M | — | "lugar de portais" |
| temple to the Great Machine / shrine to the Great Machine | **templo da Grande Máquina** / **santuário da Grande Máquina** | M | — | |
| jeweled cosmos | **cosmo cravejado** | M | cosmo de joias | |
| ⚠️ blue marble world | **mundo bola de gude azul** | M | mundo de mármore azul | alusão à foto *Blue Marble*; ver decisão 7 |
| atmospheric halo / extrasolar fungi / solar ribbon | **halo atmosférico** / **fungos extrassolares** / **fita solar** | M / MP / F | — | |
| southwise bridge | **ponte rumo-sul** | F | ponte do sul | ver decisão 8 ("-wise") |
| surface stratum / superstratum / understratum / shattered stratum | **estrato de superfície** / **superestrato** / **subestrato** / **estrato estilhaçado** | M | — | "superestrato" já usado na Etapa 4 |
| underhorn / dish horn / scrying horn | **subcorneta** / **corneta parabólica** / **corneta de vidência** | F | antena | *horn antenna* = antena corneta |
| mover rail / mover stop / ruined mover stop | **trilho do andor** / **parada do andor** / **parada do andor arruinada** | M / F | — | segue a decisão 1 |
| dark matter mast | **mastro de matéria escura** | M | — | |
| starship moor | **ancoradouro de naves estelares** | M | — | *moor* = atracar (não "charneca"; ver seção 5) |
| observation lune | **lúnula de observação** | F | luneta | *lune* = forma de meia-lua; usar "lúnula" em todo o lote |
| kingdom of Qor / Qorish | **reino de Qor** / **de Qor** | M | qoriano | reino de fadas criado pelos Devoradores |
| moted forest / moted lamp | **floresta polvilhada** / **luminária polvilhada** | F | floresta de poeira estelar | "motes of stardust" |
| Lake Avalon / glass dome | **Lago Avalon** / **cúpula de vidro** | M / F | redoma de vidro | "redoma" já é Iber (Redomas); evitar confusão |
| seed vault | **Cofre de Sementes** | M | Banco de Sementes | `Proper` |
| Triangulum Consulate | **Consulado do Triângulo** | M | Consulado de Triangulum | Galáxia do Triângulo (M33) em PT |
| Jy egregore | **egrégora Jy** | F | — | "egrégora" já usado na Etapa 4 |
| terrarium / shattered terrarium / ultraviolet farming shelf | **terrário** / **terrário estilhaçado** / **patamar de cultivo ultravioleta** | M | — | |
| North Forum / low medina / high medina | **Fórum Norte** / **medina baixa** / **medina alta** | M / F | — | |
| bazaar of Samech / outworld vault | **bazar de Samech** / **cofre extramundano** | M | — | outworld → **extramundano** em todo o lote |
| forcecore | **núcleo de força** | M | — | |
| beldam district | **bairro das anciãs** | M | distrito das velhas | só em descrição |

### 1.3 Estação, Portão da Terra, Tifaret e o andor (Mover)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| ⚠️ mover | **andor** | M | movedor / transportador (já usado na Etapa 4) | palanquim ritual sobre trilhos; ver decisão 1 |
| exit portal / pilot baetyl | **portal de saída** / **bétilo piloto** | M | — | "bétilo" já usado no mod |
| star bronze / star bronze scales | **bronze estelar** / **escamas de bronze estelar** | M / FP | — | |
| X in suspense (globe, brazier, vessel, hookah) | **X em suspenso** | — | em suspensão | flutuam; "em suspenso" guarda o duplo sentido; ver decisão 7 |
| force barrier / fluent lock / phasic screw | **barreira de força** / **trava fluente** / **parafuso fásico** | F / F / M | — | |
| circumcestral monument / sacred truss | **monumento circuncestral** / **treliça sagrada** | M / F | — | "circum-" + "ancestral" |
| chrome chibur / ornamental pipe / station wall | **chibur de cromo** / **cano ornamental** / **parede da estação** | M / M / F | — | |
| vacuum of space / vacuum edge glass / light rail | **vácuo do espaço** / **vidro de borda do vácuo** / **trilho de luz** | M | — | `iArticle="the"` → "o" |
| from shunter / off ray | **desviador de origem** / **raio desligador** | M | desvia-de / raio-de-sumir | ⚠️ trocadilho fraco em PT; o raio "desencarna" (*discorporate*) |
| bending gjaus / moon-and-sun shade | **gjaus vergado** / **sombra-de-lua-e-sol** | M / F | — | plantas; "shade" = árvore de sombra e tom de cor |
| singing bell (ação *chime*) | **sino cantante** (ação **tocar**) | M | — | |
| blueshifted chrome / force rail / mover ecliptic | **cromo desviado para o azul** / **trilho de força** / **eclíptica do andor** | M / M / F | — | desvio para o azul (física) |
| wide chair / sofa / golden thurible / ritual chimes | **cadeira larga** / **sofá** / **turíbulo dourado** / **carrilhão ritual** | F / M / M / M | — | |

### 1.4 Cais, cargueiro estelar e carrossel estelar

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| starship / starship freighter / star carousel | **nave estelar** / **cargueiro estelar** / **carrossel estelar** | F / M / M | — | "nave estelar" já usado na Etapa 4 |
| bay door / starship platform / crysteel bay plates | **porta do hangar** / **plataforma de naves** / **chapas de hangar de cristaço** | F / F / FP | — | `iArticle="some"` → "algumas" |
| eel grass / wheel of Qv | **capim-enguia** / **roda de Qv** | M / F | zostera | `adjunctNoun="clump"` → **touceira** |
| geometric bulkhead / interior | **antepara geométrica** / **interior** | F / M | — | antepara = parede de navio |
| sleep hollow / built-in bookshelf | **nicho de dormir** / **estante embutida** | M / F | — | |
| oaken table / oak chair | **mesa de carvalho** / **cadeira de carvalho** | F | — | |
| pilot / copilot / passenger console | **console de piloto / de copiloto / de passageiro** | M | — | |
| pilot / copilot / passenger seat | **assento de piloto / de copiloto / de passageiro** | M | — | |
| exit hatch | **escotilha de saída** | F | — | |
| Triangulum tree sculpture | **escultura de árvore do Triângulo** | F | — | |
| power hedron / status panel | **hedro de energia** / **painel de status** | M | — | *hedron* = poliedro |
| freight crate / pilaster / communication ribbons | **caixote de carga** / **pilastra** / **fitas de comunicação** | M / F / FP | — | |
| crysfoil gills / infested crysfoil gills | **guelras de cristafolha** / **guelras de cristafolha infestadas** | FP | — | crys- segue "cristaço" (lote A) |
| stratum caryatid / fractal cabinet | **cariátide de estrato** / **gabinete fractal** | F / M | — | "gabinete de curiosidades" |
| strangefluid core | **núcleo de fluido estranho** | M | — | "matéria estranha" (física) |
| moisture bong / decorative moss pod / warm peeker | **bong de umidade** / **cápsula de musgo decorativa** / **espiador morno** | M / F / M | — | |
| holographic star chart | **carta estelar holográfica** | F | — | |

### 1.5 Arca do Norte e Siach

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| crysteel braid / hyperconductive labyrinthite / red etz trellis | **trança de cristaço** / **labirintita hipercondutora** / **treliça de etz vermelho** | F | — | |
| vacuum flux processor / memory torus | **processador de fluxo de vácuo** / **toro de memória** | M | — | |
| mainframe status panel / mainframe monitor | **painel de status do mainframe** / **monitor do mainframe** | M | — | "mainframe" é termo usado no Brasil |
| photon drive / normality vent / true random sampler | **unidade fotônica** / **respiradouro de normalidade** / **amostrador aleatório verdadeiro** | F / M / M | — | *drive* de disco, não motor |
| hologram projector / light stage / hologram | **projetor de hologramas** / **palco de luz** / **holograma** | M | — | |
| hologram of archon mainframe | **holograma do mainframe arconte** | M | — | |
| nondeterministic core | **núcleo não determinístico** | M | — | |
| {{K|diamond}} claw | **garra de {{K|diamante}}** | F | — | |

### 1.6 Qor (Espaço Entalhado em Madeira) e Templo da Orquídea Estelar

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| wood-carved bookshelf / bed / chair / table | **estante / cama / cadeira / mesa entalhada em madeira** | F | — | |
| wood-carved clothespress | **guarda-roupa entalhado em madeira** | M | roupeiro | |
| Qorish sorceress veil / gown | **véu / vestido de feiticeira de Qor** | M | — | Rebekah era feiticeira de Qor |
| star orchid lime | **calcário de orquídea estelar** | M | — | `massNoun`; ver "star orchid marble" no lote H |
| starship nozzle / temple dedication plaque | **bocal de nave estelar** / **placa de dedicação do templo** | M / F | — | |
| temple projector / temple gate | **projetor do templo** / **portão do templo** | M | — | |
| engine crabs / star orchid lily | **caranguejos-de-motor** / **lírio de orquídea estelar** | MP / M | nenúfar | |
| nails of Jy / ring of moss | **unhas de Jy** / **anel de musgo** | FP / M | — | brotos como unhas de uma "luva" |
| Exhaustiers' Guild | **Guilda dos Exaustores** | F | manter | ver seção 5 (Etapa 4 manteve em inglês) |

### 1.7 Coda (epílogo, 1.000 anos depois), slynth, Vigias Enterrados e nefilim

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| player statue | **estátua do jogador** | F | estátua do herói | |
| stone ankh / glassy orb | **ankh de pedra** / **orbe vítreo** | M | cruz ansata | |
| slynth irrigator / scout / piper | **slynth irrigante** / **slynth sentinela** / **slynth flautista** | M | irrigador / batedor | formas epicenas; ver decisão 6 |
| slynth wrenchmonk / cidermouth / cantor | **slynth asceta-da-chave** / **slynth boca-de-sidra** / **slynth salmista** | M | monge-chave / cantor | Grit Gate / Kyakukya / Mecanimistas |
| slynth exile / friend / villager / crystal slynth | **slynth no exílio** / **slynth camarada** / **slynth da aldeia** / **slynth de cristal** | M | exilado / amigo / aldeão | Ezra / mopango / aldeia / Chavvah |
| Nacham's loom / Kah's conveyor | **tear de Nacham** / **esteira de Kah** | M / F | — | Vigias Enterrados = os quatro biomecânicos da Tumba |
| Va'am's blower / Dagasha's crucifix | **soprador de Va'am** / **crucifixo de Dagasha** | M | — | |
| Buried Watchers | **Vigias Enterrados** | MP | — | nome da missão é Etapa 5; manter coerente |
| sapphire figurine of the Crystal Woe | **estatueta da Desgraça de Cristal em {{B|safira}}** | F | Aflição Cristalina | padrão do lote C; ver decisão 5 |
| … of the Wandering Jewel / of the Dreamshatter | **… da Joia Errante** / **… do Estilhaça-Sonhos** | F / M | Quebra-Sonhos | destinos de Tau (Tau-Não-Mais, pária, morta) |
| Girsh godling | **semideus Girsh** | M | deusinho Girsh | ver decisão 5 |
| fool of the Gyre | **bobo do Giro** | M | — | coerente com "espectro do Giro"; "fool's privilege" → privilégio do bobo |
| prism girshling / prism cresh | **girshling prismático** / **creche prismática** | M / F | — | lote D: girshling mantido; cresh → "creche de girshlings" |
| starprint hoof | **casco de pegada estelar** | M | casco estelar | arma natural de Ehalcodon |
| circle of light in the chord of Ehalcodon | **círculo de luz no acorde de {{ehalcodon|Ehalcodon}}** | M | — | |
| ursine locket / hologram of outworlder | **medalhão ursino** / **holograma de extramundano** | M | — | |
| {{r|amaranthine dust}} | **{{r|pó amarantino}}** | M | — | seguir "prisma amarantino" |
| A Tale of Love / of Fear in Bey Lah | **{{W|Um Conto de Amor / de Medo em Bey Lah}}** | M | — | títulos (regra do lote C) |
| Coda: "=creatureRegionAdjective= kudu" | **"cudu =creatureRegionAdjective="** | — | — | ~50 criaturas; espécie (lote D) + região; ver seção 3 |
| entropic / mysterious / blooming / spiny / shading / machine =noun= | **=noun= entrópico / misterioso / florido / espinhoso / sombreador / máquina** | M | — | |
| =noun= of the Gyre / of the Sightless Way | **=noun= do Giro** / **=noun= da Senda sem Vista** | — | — | |
| =noun= and pariah to =subject.possessive= people | **=noun= e pária entre os seus** | — | — | |
| armas naturais: hoof, fangs, claw, spade, peck | **casco, presas, garra, pá, bicada** | M, FP, F, F, F | — | glossário seção 5 |
| prism point, pistil, nodule, horns, muscular foot | **ponta prismática, pistilo, nódulo, chifres, pé muscular** | F, M, M, MP, M | — | |
| pseudopod, stranglehold, spines, bark, crushing bands | **pseudópode, estrangulamento, espinhos, casca, faixas esmagadoras** | M, M, MP, F, FP | — | |

### 1.8 `NameForStatus` (nome do subsistema no escaneamento técnico)

Padrão já usado nos lotes A/C: palavras separadas e capitalizadas (SpatialTransposer → Transpositor Espacial).

| EN | PT | EN | PT |
| :--- | :--- | :--- | :--- |
| OrbitalStabilization | **Estabilização Orbital** | HyperdimensionalRotary | **Rotor Hiperdimensional** |
| StarflightControl / StarflightMonitoring | **Controle / Monitoramento de Voo Estelar** | ErgonomicSystems | **Sistemas Ergonômicos** |
| HedronStatusDiodes | **Diodos de Status do Hedro** | VoiceProjection | **Projeção de Voz** |
| SpiralCareening | **Guinada em Espiral** | ExoticMoistureManifold | **Coletor de Umidade Exótica** |
| ChromodynamicFlowering | **Floração Cromodinâmica** | PhenomenologicalSorting | **Ordenação Fenomenológica** |
| QualiaObservation | **Observação de Qualia** | GestaltEpiphenomena | **Epifenômenos Gestálticos** |
| BackgroundRadiationPalimpsest | **Palimpsesto de Radiação de Fundo** | OrthogonalizedThroughput | **Vazão Ortogonalizada** |
| WorldGen/WorldDestruct | **GeraMundo/DestróiMundo** | Amateriality | **Amaterialidade** |
| ParticulateRepulsion | **Repulsão Particulada** | PrimeMover | **Motor Primário** (já no mod) |

### 1.9 Exemplos montados

| EN | PT montado |
| :--- | :--- |
| `globe in suspense` | `globo em suspenso` |
| `ruined mover stop` | `parada do andor arruinada` |
| `{{B|sapphire}} figurine of the Wandering Jewel` | `estatueta da Joia Errante em {{B|safira}}` |
| `hologram of Resheph, the Above` | `holograma de Resheph, o do Alto` |
| `=creatureRegionAdjective= kudu` (marsh) | `cudu do pântano` (adjetivo vindo da Etapa 6) |
| `baboon =creatureRegionNoun=` (marshdweller) | `babuíno morador-do-pântano` |
| `blooming =creatureRegionNoun=` | `=creatureRegionNoun= florido` |
| `infested crysfoil gills` | `guelras de cristafolha infestadas` |
| Sign: `Eastwise to movers at the Point of Tifaret` | `Rumo-leste aos andores no Ponto de Tifaret` |
| `{{M|Starformed}}` + Ehalcodon | `{{M|Astriforme}} Ehalcodon` |

## 2. Pesquisa de lore (wiki.cavesofqud.com, consultada em 2026-12-12)

| EN | O que é no jogo (wiki) | Proposta | Alternativa | Página da wiki |
| :--- | :--- | :--- | :--- | :--- |
| Spindle / graphene ribbon | Elevador dos Devoradores até a "abóbada do céu"; sobe-se pela fita com o golem. Ao chegar, a fita para de funcionar. | Fuso / fita de grafeno | — | *Spindle*, *Endgame:North Sheva* |
| North Sheva | Estação espacial em órbita geoestacionária no alto do Fuso; mapa próprio percorrido de andor (Mover). | Sheva do Norte | North Sheva | *Endgame:North Sheva* |
| Minor locations | Lugares só observáveis no mapa: Qor, Lago Avalon, corneta parabólica, cofre de sementes, dachas, Chegadouro, egrégora Jy, amarra do Fuso. | ver 1.2 | — | *Endgame:North Sheva/Minor Locations* |
| Point of Tifaret | Primeira parada do andor; "os sinnorot se cruzam num ponto do meio" (Tiferet é a sefirá central). | Ponto de Tifaret | — | *Endgame:North Sheva* |
| Starfarer's Quay | Porto fundado por Resheph com "estranhos misteriosos" para receber visitantes do cosmo; dali parte o Êxodo (final Launch). | Cais dos Viajantes Estelares | Cais do Viajante Estelar | *Resheph*, *Endgame:Ending* |
| Northern Ark / Great Siach | "Templo quântico"; ali se fala com o holograma de Resheph ou se abre o núcleo não determinístico. | Arca do Norte / Grande Siach | — | *Endgame:North Sheva*, *Endgame:Ending* |
| Resheph, the Above | Último sultão; também "Ghost-in-Cerulean", "Coiled Lamb of Baetyls"; aboliu o sultanato; venerado como curador. | Resheph, o do Alto | o Acima / o Altíssimo | *Resheph* |
| Qor / Qorish | Reino de fadas criado pelos Devoradores dentro de uma cúpula de vidro; Rebekah foi feiticeira de Qor. | reino de Qor / de Qor | qoriano | *Endgame:Qor* |
| Mover | Veículo do North Sheva (sem descrição na wiki); o jogo o chama de "palanquim" do "ritual da partida", com sinos e fumaça. | andor | movedor / transportador | *Endgame:Mover* |
| sheyd / shedim | Criatura dócil única na Arca; as máscaras dos sultões foram tingidas com "íris ordenhadas de shedim". | sheyd / shedim | — | *Endgame:Sheyd* |
| Ehalcodon / Starformed | 7º nefal; surge na Reclamação se os outros seis foram mortos ou pacificados; pronomes qe/qem/qyr. | Astriforme Ehalcodon | Nascide das Estrelas | *Ehalcodon*, *Girsh Nephilim* |
| Girsh godling / fool of the Gyre | No epílogo: o bobo aparece se todos os nefilim foram mortos; o semideus (parcial ou verdadeiro) se foram pacificados. | semideus Girsh / bobo do Giro | deusinho Girsh | *Endgame:Fool of the Gyre* |
| Tau / figurinhas | Chime de Chavvah; na missão *If, Then, Else* vira Tau-Não-Mais (Buscadores), Tau Errante (pária) ou morre. As estatuetas de safira são exclusivas do epílogo. | Desgraça de Cristal / Joia Errante / Estilhaça-Sonhos | Aflição Cristalina / Quebra-Sonhos | *Tau*, *Endgame:Sapphire figurine of the Crystal Woe* |
| slynth | Seres recém-sencientes liderados por Thah (hidropônico, missão Landing Pads). | slynth (invariável) | — | *Slynth* |
| Buried Watchers (Nacham...) | Nacham, Kah, Va'am e Dagasha: biomecânicos únicos da Tumba dos Devoradores, guardados por mopangos (missão Fraying Favorites). | Vigias Enterrados | — | *Nacham* |
| Epilogue / chiliad | Vila em Qud **mil anos depois**; criaturas, mobília e facções mudam conforme o final. | quilíade | milênio | *Endgame:Ending#Epilogue* |
| gimeleth | Arma de três mãos da Arca; nome = *gimel* + *bat'leth*. | gimeleth | — | *Endgame:Gimeleth* |
| Spoken Ionic... | Ser-árvore do Templo da Orquídea Estelar; a conversa usa "Through" em vez de "Within". | Iônico Falado Dentro do Coração de Covalência | manter | *Spoken Ionic Within Covalency Heart/Conversations* |

## 3. Notas de gramática

- **Gêneros fixos:** quase todos os nomes do lote são de mobília e lugar, com gênero fixo; usar `<xtagGrammar Gender="...">`
  conforme as tabelas. `{g:o:a:e}` só onde o gênero varia: **slynth** têm `RandomGender` (male, female, nonspecific);
  por isso a proposta usa papéis **epicenos** (irrigante, sentinela, flautista, salmista, camarada, asceta-da-chave). Se a
  decisão 6 for por formas flexionadas ("irrigad{g:or:ora:ore}"), confirmar antes que o motor resolve `{g:}` no
  `DisplayName` (hoje está documentado para descrições e efeitos).
- **Criaturas da Coda:** `=creatureRegionAdjective=` e `=creatureRegionNoun=` vêm do `HistorySpice.jsonc` (Etapa 6).
  Ordem PT: espécie primeiro, região depois (`cudu =creatureRegionAdjective=`). Pedir à Etapa 6 que traduza os
  "adjetivos" como locuções invariáveis ("do pântano", "de salmoura", "do cânion") e os "nomes" como substantivos
  **masculinos** ("morador-do-pântano", "comedor-de-calcário"), para que "florido/entrópico/misterioso" concordem.
  O sufixo "Time in =locale= has altered..." é string do C# (Etapa 4). `PoeticFeatures` são listas separadas por vírgula.
- **Artigos e flags:** `Proper="true"` sem artigo; tags `IndefiniteArticle`/`DefiniteArticle` "the" → **o/a** pelo
  gênero ("a Arca do Norte", "o Chegadouro"); `iArticle="some"` → **algumas/alguns**; `adjunctNoun="clump"` →
  **touceira**; `massNoun` mantém o valor.
- **Não traduzir** o valor `qe/qem/qyr` da tag `PronounSet` (o código identifica o conjunto pelo pronome inglês e
  aplica elu/delu).
- **Cores:** manter shaders e traduzir só o interior: `{{B|sapphire}}` → `{{B|safira}}`, `{{K|diamond}}` →
  `{{K|diamante}}`, `{{zetachrome|Spoken Ionic...}}`, `{{o|off ray}}`, `{{Y|prism point}}`, `{{r|amaranthine dust}}`,
  `{{ehalcodon|Ehalcodon}}`, `{{M|Starformed}}`, `{{W|título}}`.
- **"-wise" (dialeto dos Devoradores):** northwise, southwise, westwise, sunwise, sidewise, outwise, earthwise...
  Proposta: compostos **rumo-norte, rumo-sul, rumo-sol, de-lado, para-fora** (ver decisão 8).
- **Mensagens:** `Interactable Action` (enter → **entrar**, chime → **tocar**), "=object.Does:are= much too old and
  rusted to enter." → "=object.T= está velh{g:o:a:e} e enferrujad{g:o:a:e} demais para entrar.", `PassByVerb`
  "discorporate" → **desencarnar**, `PetResponse` "=subject.T= =verb:chirr=." → "=subject.T= =verb:trila=.".

## 4. Decisões para o usuário

1. **Mover:** **andor** (palanquim de procissão: o jogo fala em "ritual da partida", sinos e fumaça), **movedor**
   (literal) ou **transportador** (já usado em 1 string da Etapa 4)? Afeta "trilho/parada do andor".
   **Recomendo "andor"** e corrigir a string da Etapa 4.
2. **Lugares da estação:** "North Sheva" → **Sheva do Norte** (combina com "Arca do Norte", "Fórum Norte") ou manter
   **North Sheva** (como nas 2 strings da Etapa 4)? "Arrivarium" → **Chegadouro** (como "ancoradouro"), **Arrivário**
   ou manter? **Recomendo "Sheva do Norte" e "Chegadouro".**
3. **Epíteto de Resheph, "the Above":** **o do Alto**, **o Acima** (literal) ou **o Altíssimo** (soa a Deus cristão)?
   Aparece também em estátua (lote G) e nas pregações mecanimistas (Etapa 5). **Recomendo "o do Alto".**
4. **Termos estrangeiros e nomes-poema:** manter hebraico e nomes inventados (Sheva, shesh qanim, Tifaret, sinnorot,
   Siach, Samech, etz, Gjaus, Jy, Qv, chibur, gimeleth, sheyd/shedim, urshiib, slynth) e **traduzir** o nome-poema
   "Spoken Ionic Within Covalency Heart" → **Iônico Falado Dentro do Coração de Covalência**? **Recomendo sim aos dois.**
5. **Nomes divinos:** Starformed → **Astriforme** (invariável) ou "Nascide das Estrelas"; godling → **semideus** ou
   "deusinho"; figurinhas de Tau → **Desgraça de Cristal / Joia Errante / Estilhaça-Sonhos** ou "Aflição Cristalina /
   Joia Errante / Quebra-Sonhos". **Recomendo os primeiros.**
6. **Slynth da Coda:** papéis **epicenos** (irrigante, sentinela, asceta-da-chave, salmista, camarada, no exílio, da
   aldeia) ou flexionados por `{g:}` (irrigador/irrigadora/irrigadore, batedor, monge, cantor, amigo, exilado, aldeão)?
   **Recomendo epicenos** (funcionam sem depender do motor no `DisplayName`; o lote E propõe `{g:}` no `DisplayName`
   de NPCs, então, se aquilo for testado e aprovado, as formas flexionadas também servem).
7. **Imagens com trocadilho:** "blue marble world" → **mundo bola de gude azul** (alusão à foto da Terra) ou
   "mundo de mármore azul" (literal, perde a alusão); "in suspense" → **em suspenso** (flutuando + pendente) ou "em
   suspensão"? **Recomendo os primeiros.**
8. **Direções "-wise":** compostos **rumo-norte / rumo-sul / rumo-sol** (guarda o dialeto) ou português comum
   ("para o norte", "ponte do sul")? Placas: "Rumo-oeste ao estilhaço". **Recomendo os compostos** nos nomes e
   placas; nas descrições, o que soar natural.

## 5. Ajustes em textos já traduzidos (Etapa 4) — aplicar junto com o lote

- `Strings.Etapa4.Parte4.xml`: "transportador" (mover) → seguir a decisão 1.
- "The moors rattle..." foi traduzido como **"As charnecas estremecem"**: *moor* aqui é **ancoradouro** de naves
  (starship moor), não charneca → "Os ancoradouros estremecem...".
- "Exhaustiers' Guild" ficou em inglês na placa do Templo da Orquídea Estelar → **Guilda dos Exaustores**.
- "no North Sheva" / "O superestrato de North Sheva" → seguir a decisão 2.
