# Etapa 3 — Lote H: Terreno e lugares — PROPOSTA DE TERMOS (**APROVADA em 2026-12-14**)

> **Status: APROVADA pelo usuário em 2026-12-14** (termos registrados em `GLOSSARIO.md` seção 7; todas as 10 decisões aprovadas conforme recomendado, incluindo manter grafia do jogo nos nomes bíblicos, `Breu-de-Baixo`, `Rio Opala` e incluir `Worlds.xml` no lote). Pronta para tradução.

Volume: **336 objetos / ~785 textos** (`.decomp/etapa3_lotes/H_terreno.tsv`) + `Biomes.example.xml` (4 biomas, 22 textos).
Origem: `Walls.example.xml` (paredes, gemas de parede, cercas, paredes holográficas, armadilhas, campos de força, Palafita,
Tumba, muros e murais de sultão, golem, nefilins, placas, mainframe), `ZoneTerrain.example.xml` (árvores e plantas, corais,
esponjas, cristais, Chavvah, estalagmites, pisos, escadas, poços), `WorldTerrain.example.xml` (mapa-múndi), `Widgets.example.xml`
(marcos de vila), `Biomes.example.xml`. Arquivos do mod: `Base/Walls.xml`, `Base/ZoneTerrain.xml`, `Base/WorldTerrain.xml`,
`Base/Widgets.xml`, `Base/Biomes.xml`.

O lote H é o **dono dos nomes de lugares de todo o jogo** e dos nomes de rocha/mineral de terreno. Metais e materiais
trabalhados (cromo, cristaço/crysteel, paládio, carbide...) → **ver lote A**; gemas → **ver lote C**; plantas e fungos
(inclusive as árvores e plantas de `ZoneTerrain`) → **ver lote F**; criaturas → **ver lote D**; NPCs e grupos → **ver lote E**.

Gênero: M, F, MP, FP = gênero do núcleo em PT (`<xtagGrammar Gender="...">`). ⚠️ = termo de lore (ver "Pesquisa de lore").

## 1. Termos principais

### 1.1 Rochas e minerais de parede (`massNoun`: sem artigo indefinido)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| shale | **xisto** | M | folhelho | Geologicamente "shale" é *folhelho*, mas no Brasil "xisto" é o nome popular (xisto betuminoso). Decisão 6. |
| black shale | xisto negro | M | folhelho negro | |
| sandstone | arenito | M | | |
| limestone | calcário | M | | |
| marl | marga | F | | |
| rock salt (Halite) | **sal-gema** | M | halita | Nome português exato de "rock salt". |
| gypsum | gipsita | F | gesso | "gesso" lembra o material de construção; a descrição fala de cristais. |
| coral rag | calcário coralino | M | cascalho de coral | Rocha de recife fóssil. |
| oolite | oólito | M | | |
| serpentinite | serpentinito | M | | A descrição brinca com "world-serpent" (serpente-do-mundo). |
| slate | ardósia | F | | |
| quartzite | quartzito | M | | |
| marble / marble wall | mármore / parede de mármore | M / F | | |
| star orchid marble wall | parede de mármore orquídea-estelar | F | mármore de orquídea estelar | "star orchid" = cor magenta do jogo; usar sempre **orquídea-estelar**. |
| black marble / polished ~ | mármore negro / mármore negro polido | M | | |
| granite / basalt | granito / basalto | M | | |
| tangled mudroot | raiz-de-lama emaranhada | F | | |
| mushroom flesh | carne de cogumelo | F | polpa de cogumelo | Mesma palavra da `stag HardMaterial` "flesh". |
| plant matter | matéria vegetal | F | | |
| burnished azzurum ⚠️ | azzurum polido | M | azuro polido | Material inventado (azure + aurum); manter. |
| fulcrete ⚠️ / ebon fulcrete | **fulcreto** / fulcreto de ébano | M | | Fulereno + concreto → fuler(eno) + (con)creto: preserva a montagem. |
| foamcrete | **espumacreto** | M | concreto-espuma | Mesmo padrão do fulcreto. Decisão 9. |
| fulcrete with square wave | fulcreto com onda quadrada | M | | Muro de Yd. |
| rubble | entulho | M | escombros (MP) | `massNoun`. |
| large hexagonal crystal / hexagonal crystal | cristal hexagonal grande / cristal hexagonal | M | grande cristal hexagonal | |
| wax block | bloco de cera | M | | |

Gemas de parede (`shale wall with {{B|sapphire}} deposits`): **parede de xisto com depósitos de {{B|safira}}**; "meteorite
wall" → **parede de meteorito**. Nomes das gemas: ágata, topázio, jaspe, ametista, safira, esmeralda, peridoto (**ver lote C**).

### 1.2 Paredes construídas, cercas, armadilhas, campos

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| metal wall / rusted ~ | parede de metal / parede de metal enferrujada | F | | |
| crysteel plate shear wall | parede de cisalhamento com placas de cristaço | F | | "crysteel" → ver lote A (proposta: cristaço). |
| tarnished chrome (Verdigris) | **cromo azinhavrado** | M | cromo manchado | O nome interno é Verdigris = *azinhavre*; a descrição fala do "musgo água-venenosa". Repete-se nas armadilhas. |
| concrete wall | parede de concreto | F | | |
| pigskin wall | parede de couro de porco | F | | |
| brinestalk wall / petal-strewn ~ | parede de talo-salino / ~ coberta de pétalas | F | | Glossário: Brinestalk → talo-salino. |
| charred wood | madeira carbonizada | F | | |
| canvas | lona | F | | |
| thatched wall | parede de palha | F | parede de sapê | |
| weathered wood (with hanging mask) | madeira desgastada (com máscara pendurada) | F | | `iArticle=some`. |
| brick | tijolo | M | alvenaria | |
| tetraxenonoglass wall | parede de vidro tetraxenônico | F | parede de tetraxenonovidro | |
| machine wall | parede de maquinário | F | | |
| glass / tinted / scintillating glass wall | parede de vidro / de vidro **fumê** / de vidro cintilante | F | | |
| brinestalk stakes | estacas de talo-salino | FP | | |
| arrowslit | **seteira** | F | | |
| wooden / wrought iron / brinestalk fence | cerca de madeira / de ferro forjado / de talo-salino | F | | |
| holographic shale / sandstone / thatched wall | xisto holográfico / arenito holográfico / parede de palha holográfica | M/M/F | | |
| low wall / low aquamarine wall | **mureta** / mureta de água-marinha | F | parede baixa | |
| vents (armadilhas) | **respiradouros** | MP | aberturas, grelhas | Decisão 8. |
| steaming / fuming / sparking vents | respiradouros fumegantes / fumacentos / faiscantes | MP | | Mantém o nome críptico (não revela a armadilha). |
| scratched / ticking vents | respiradouros arranhados / tiquetaqueantes | MP | ~ com tique-taque | |
| vents with hexagonal residue / moss / mold particulate | respiradouros com resíduo hexagonal / com partículas de musgo / de mofo | MP | | |
| frosted pillar | pilar gelado | M | pilar coberto de geada | Câmara criogênica. |
| forcefield / force barrier / stasis field | campo de força / barreira de força / campo de estase | M/F/M | | |
| fluted marble column | coluna de mármore canelada | F | | "canelada" = termo de arquitetura para *fluted*. |
| marble relief of the Sacred Joining ⚠️ | relevo em mármore da **Sagrada União** | M | da União Sagrada | Lore mecanimista. |
| marble relief of the Edification ⚠️ | relevo em mármore da **Edificação** | M | | Duplo sentido (construir / edificar a alma) funciona em PT. |
| compacted bone | osso compactado | M | | Catacumbas. |
| ornately carved / filigreed marble | mármore ricamente entalhado / ricamente filigranado | M | | |
| carved stone from the sultanate of =sultan:N= | pedra entalhada do sultanato de =sultan:N= | F | | Resheph mantido. |
| gilded marble from the sultanate of ... | mármore dourado do sultanato de ... | M | | |
| mural endcap / mural median | arremate de mural / centro de mural | M | | |
| electrofired clay, metal plating, and tissue | argila eletrocozida, chapeamento metálico e tecido | F | | Interior do golem. |
| interior / inventory hatch | interior / escotilha de inventário | M / F | compartimento de carga | |
| nephilim wall / layer of resin extruded by X | parede nefilim / camada de resina extrudada por X | F | | Nomes dos nefilins: glossário §4. |
| crystalline trunk / taproot | tronco cristalino / raiz-mestra cristalina | M / F | raiz pivotante | Chavvah. |
| chrome plaque | placa de cromo | F | | `Says`: CÂMARA DESOCUPADA: AGUARDANDO ESPÉCIME; ESPÉCIME: ARANHA DE FASE; ESPÉCIME: SAAD AMUS, O URSO-CELESTE, CAMPEÃO DE SALUM. |
| vacuum column tape drive | unidade de fita com coluna de vácuo | F | | |
| mainframe status panel / monitor / control panel | painel de status do mainframe / monitor do mainframe / painel de controle do mainframe | M | | "mainframe" mantido (uso corrente em PT-BR). |
| machine press | prensa mecânica | F | | Tumba. |

### 1.3 Terreno de zona (corais, esponjas, cristais, pisos, escadas)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| swollen bulb / coral polyp / finger coral | bulbo inchado / pólipo de coral / coral-dedo | M | | |
| palladium strut (with coral growth) | escora de paládio (com crescimento de coral) | F | suporte de paládio | paládio → lote A (termo padrão). |
| arsplice hyphae | hifas de arsplice | FP | | "arsplice" → ver lote F. |
| tunnel sponge / bop sponge | esponja-túnel / **esponja balofa** | F | esponja-bope | "bop" = quica e balança ("it jiggles"); "balofa" mantém o *b* e o gingado. Combinar com "bop cheek" (lote F). |
| psychal rhythm rock ⚠️ | rocha de ritmo psical | F | rocha de ritmo psíquico | "psychal" é palavra inventada do jogo (≠ psychic). Decisão 9. |
| crystalline branch / root / young ~ root | galho cristalino / raiz cristalina / raiz cristalina jovem | M/F/F | | |
| dense / sparse crystal leaves | folhas de cristal densas / esparsas | FP | | |
| chiming rock | pedra sonante | F | pedra-carrilhão | |
| glowing soft (TauSoft) ⚠️ | maciez luminosa | F | soft luminoso | "soft" como substantivo (thoughtsoft, softstone) — possível trocadilho com *software*. Dúvida aberta. |
| stalagmite / ashy stalagmite | estalagmite / estalagmite cinzenta | F | | |
| packed dirt floor | **chão de terra batida** | M | | |
| dirt path / saltstone path / coral path | caminho de terra / de pedra-sal / de coral | M | trilha | |
| white / green / red tile | ladrilho branco / verde / vermelho | M | | |
| (black / marble / metal / brick) walkway | passarela (de mármore negro / de mármore / de metal / de tijolos) | F | | |
| bridge / woodfloor | ponte / assoalho | F / M | piso de madeira | |
| salt dune / marble steps | duna de sal / degraus de mármore | F / MP | | |
| primal grass / strange floor / foamcrete floor | grama primordial / piso estranho / piso de espumacreto | F/M/M | | |
| web / frosty web / phase web | teia / teia gélida / teia de fase | F | | "phase" como em "aranha de fase". |
| stairs / stairs up / stairs down | escada / escada para cima / escada para baixo | F | escada acima / abaixo | |
| stairs down to kitchen (Yd) | escada para baixo até a cozinha | F | escada que desce à cozinha | Destinos: cozinha, columbário, biblioteca, alojamentos, oficina, **ala de convalescença**, mercado, Muitos-Olhos (ver lote E), salão. |
| spiral stairs up / down | escada em espiral para cima / para baixo | F | | Chavvah; `iArticle=some`. |
| slimy shaft / deep shaft / elevator shaft | poço gosmento / poço profundo / poço de elevador | M | | `PullMessage`: "Você cai pelo poço gosmento!" |
| open air (Air, Pit) | ar livre | M | vão aberto | "Você cai!"; Pit: "Você desce aos tropeços por uma saliência escarpada." |
| coral pit / small crack | fosso de coral / fenda pequena | M / F | | |

Árvores e plantas de `ZoneTerrain` (shimscale mangrove, banana tree, dogthorn, fractus, starapple, witchwood, dreadroot,
sunflower, dicalyptus, lahbloom, yuckwheat, watervine, brinestalk, swarmshade, ziv bough, star palm, scumgrass, grave moss,
stillvine, nimbus beam, nachash, urberry, n-ary, glitchwood, icosahedar, noisegrass, yempuris phi, elcatl, brightshroom,
spotted shagspook, dandy cap) → **ver lote F**. Já decididos: vinha-d'água, talo-salino.

**Palavras de material (`stag` Plank / Fiber / FiberMaterial / HardMaterial)**, usadas pelo gerador de vilas ("Planks of X
... bound with strips of Y bark"): plank **tábua**, strip **tira**, bark **casca**, fibre **fibra**, thatch **palha**, rope
**corda**, vine **cipó**, bundle **feixe**, cord **cordão**, twine **barbante**, mass **massa**, frond **fronde**, flesh
**carne**, colony **colônia**, polyp **pólipo**, limestone **calcário**, finger **dedo**, cluster **aglomerado**, ball
**bola**, sponge **esponja**, tunnel **túnel**, ring **anel**, cheek **bochecha**, prism **prisma**, shard **estilhaço**,
crystal **cristal**, blade **folha** (de capim). Tags de herói das paredes (Etapa 6, `NameStyle`): descritores Cracked
**Rachad{o}**, Crackless **Sem Rachaduras**, Once-/Twice-Cracked **Rachad{o} Uma Vez / Duas Vezes**, Painted **Pintad{o}**,
Still-Standing **Ainda de Pé**, Studded **Cravejad{o}**, Sturdy **Robust{o}**, Unpainted **Sem Pintura**, Unstudded **Sem
Cravos**; clientela (molde "friend to =clientele=" → "amig{o} d{os} =clientele=") Builders **Construtores**, Cowards
**Covardes**, Defenders **Defensores**, Roofs **Telhados**, the Assailed **Sitiados**, the Stalwart **Firmes**.
`PoeticFeatures`: natureza imponente, quietude serena, abrigo reconfortante; `Skin`: textura.

### 1.4 Mapa-múndi: biomas (`WorldTerrain`) e biomas de zona (`Biomes`)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| desert canyons (Worlds: desert canyon) | cânions desérticos (cânion desértico) | MP (M) | | Já usado em Skills ("Conhecimento dos Ermos: Cânions"). |
| salt marsh | **pântano salgado** | M | marisma, brejo salgado | Skills já usa "pântanos salgados". |
| salt dunes / salt desert | dunas de sal / deserto de sal | FP / M | | |
| flower fields | campos floridos | MP | | Já usado em Skills. |
| jungle / deep jungle | selva / **selva fechada** | F | selva profunda | "mata fechada" = idiomático para selva densa. |
| craters / hills / mountains | crateras / colinas / montanhas | FP | | |
| banana grove | **bananal** | M | | |
| water / mountain stream / salt river | água / riacho de montanha / rio salgado | F/M/M | | |
| ruins / baroque ruins | ruínas / ruínas barrocas | FP | | |
| subterranean X | X subterrâne{o} | — | | "subterranean caves" → cavernas subterrâneas. |
| sky above X / open sky | céu sobre X / céu aberto | M | céu acima de X | "sky above the Palladium Reef" → "céu sobre o Recife de Paládio". |
| outskirts / surface | arredores / superfície | MP / F | | "superfície" já está no mod. |
| fungus patch / grove / forest | canteiro de fungos / bosque de fungos / floresta de fungos | M/M/F | mancha de fungos | journalSecret: "uma floresta de {{m\|fungos}}". |
| slime patch / field / bog | mancha de gosma / campo de gosma / atoleiro de gosma | F/M/M | brejo de gosma | Adj.: slimy **gosment{o}**, slime-drenched **encharcad{o} de gosma**. |
| tar patch / pools / flaming tar pits | mancha de piche / poças de piche / fossos de piche em chamas | F/FP/MP | | Adj. tarry **betuminos{o}** (alt. coberto de piche). Journal: "alguns fossos de {{K\|piche}} {{fiery\|em chamas}}". |
| rust patch / field / bog | mancha de ferrugem / campo de ferrugem / brejo de ferrugem | F/M/M | | Adj.: rusty **enferrujad{o}**, rust-shrouded **envolt{o} em ferrugem**. |

### 1.5 Nomes de lugar (todo o jogo)

Critério proposto (Decisão 1): **nomes próprios inventados ou de outra língua ficam** (hebraico, árabe, inventados);
**nomes descritivos em inglês são traduzidos**. Art. = artigo usado em PT ("—" = sem artigo, como cidade).

| EN | PT proposto | Gênero / Art. | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| Qud / Moghra'yi, the Great Salt Desert | Qud / Moghra'yi, o Grande Deserto de Sal | M / — | | Glossário §2. |
| Joppa / Kyakukya / Bey Lah / Ezra | mantidos | F / — | | Joppa já decidido. |
| Omonporch ⚠️ | Omonporch | F / — | | Já usado ("Primeiro Concílio de Omonporch"). |
| Golgotha ⚠️ | Golgotha | M / — | **Gólgota** (o Gólgota) | Decisão 2. |
| Bethesda Susa ⚠️ | Bethesda Susa | F / — | Betesda Susa | Decisão 2. |
| Eyn Rogel / Eyn Roj ⚠️ | mantidos | F / — | En-Rogel | |
| Chavvah ⚠️ | Chavvah | F / — | | |
| Brightsheol ⚠️ / Tzimtzlum ⚠️ | mantidos | M / — | Sheol Luminoso | Brightsheol já usado no mod (resumo final). Decisão 7. |
| Ekuemekiyye, Ibul, Yawningmoon | mantidos | F / — | | Glossário §3. |
| Iber | as Redomas de Iber | FP / as | | Glossário §3. |
| Spindle | **o Fuso** | M / o | | Glossário. "Spindle Channel" → Canal do Fuso. |
| Tomb of the Eaters | **a Tumba dos Devoradores** | F / a | | "Tomb of =sultan:1=" → Tumba de =sultan:1=; "unfinished tomb" → tumba inacabada. |
| Six Day Stilt ⚠️ | **a Palafita dos Seis Dias** | F / a | Estaca dos Seis Dias; manter | Já usado em Books.Quotes (um texto da Etapa 4 ainda diz "Six Day Stilt"). Decisão 3. |
| The Stiltgrounds ⚠️ | **o Arraial da Palafita** | M / o | Terreiro da Palafita | Acampamento de peregrinos + bazar. |
| Grit Gate ⚠️ | **o Portão do Pedrisco** | M / o | manter "Grit Gate"; Portão de Cascalho | Decisão 4. |
| Red Rock | **a Rocha Vermelha** | F / a | Pedra Vermelha | |
| Rust Wells / Rustwell | **os Poços de Ferrugem** / Poço de Ferrugem | MP / os | | EN usa `iArticle=the`. |
| Asphalt Mines | **as Minas de Asfalto** | FP / as | | |
| rusted archway | arco enferrujado | M / um | | Nome comum (não próprio). |
| Rainbow Wood | **o Bosque Arco-Íris** | M / o | a Mata Arco-Íris | |
| Moon Stair | **a Escadaria da Lua** | F / a | a Escada Lunar | "the Stair purrs" → "a Escadaria ronrona". |
| Palladium Reef | **o Recife de Paládio** | M / o | | Já usado no mod. |
| Lake Hinnom ⚠️ | **o Lago Hinnom** | M / o | Lago Hinom | "caverns beneath Lake Hinnom" → cavernas sob o Lago Hinnom. |
| River Svy / River Yonth | o Rio Svy / o Rio Yonth | M / o | | |
| River Opal / Opal's Duskwaters | o Rio Opala / as Águas Crepusculares do Opala | M / FP | manter "Opal" | Opal é palavra inglesa (opala); traduzir mantém a imagem. |
| Yd Freehold ⚠️ | **a Terra Franca de Yd** | F / a | o Domínio Livre de Yd; manter | Decisão 5. |
| Hydropon ⚠️ | o Hidropon | M / o | | Hydroponics → hidropônico. |
| Bethesda Susa (estratos) | cais em ruínas, **tanques de cura**, ala abandonada, ala em ruínas, ala cibernética, criobairros, Templo da Rocha | | piscinas de cura | "tanques" ecoa o Tanque de Betesda (ver lore). |
| Asphalt Mines (estratos) | poços superiores / intermediários / profundos, Breu-de-Baixo (Darkunder), Cidade dos Ossos, Grande Mar, Túneis de Ur, Vastidão Marulhante (Swilling Vast) | | Darkunder mantido | |
| Golgotha / Grit Gate (estratos) | Cloaca; túneis inferiores, túnel alagado, passagem do rio, corredor de acesso | | | |
| Omonporch / Tumba | Corte dos Sultões, Arcada dos Portões Gêmeos, Grande Vestíbulo, Arco Protetor, Templo da Orquídea-Estelar, Crematório, Sala de Máquinas do Crematório, Catacumbas do Povo, Criptas Superiores: Sacerdotes e Famílias Reais, Criptas Inferiores: Guerreiros e Tutores, Columbário: Senhorios e Cambistas, Câmara da Ascensão | | | Spoilers; revisar junto com o lote I. |
| Fim de jogo (Worlds.xml) | Arca do Norte (Northern Ark), Sheva do Norte (North Sheva), Cais dos Viajantes Estelares (Starfarer's Quay), Baía da Amarra (Tether Bay), Ponto de Tifaret, Via Liminar, Muralha Negra, Escada Rasa (Shallow Stair), charnecas setentrionais (Northwise moors), Portão da Terra, Ponte dos Eidolons, Gabinete de Barathrum, Mundo Tênue (Thin World), Interior (Inside), Êxodo, Coda; mantidos: Great Siach → Grande Siach, vqvtl 3, Arrivarium | | | Spoilers; "Arca do Norte" já está no plano de lotes. |

Exemplos montados: "uma parede de xisto com depósitos de {{B|safira}}"; "respiradouros faiscantes"; "pedra entalhada do
sultanato de Resheph"; "relevo em mármore da Sagrada União"; "pântano salgado gosmento, superfície"; "Rocha Vermelha, 2
estratos abaixo"; "céu sobre o Recife de Paládio"; "escada para baixo até a biblioteca"; "camada de resina extrudada por
Agolgot"; "uma floresta de {{m|fungos}}"; "na oficina de Argyve" / "perto do moinho da vila" (marcos de Joppa: hut
**cabana**, workshop **oficina**, tent **tenda**, watervine patch **plantação de vinha-d'água**, village mill **moinho da vila**).

## 2. Pesquisa de lore (wiki.cavesofqud.com, consultada em 2026-12-12; "geral" = conhecimento geral, a wiki não comenta a origem do nome)

| EN | O que é no jogo (wiki) | Proposta | Alternativa | Página da wiki |
| :--- | :--- | :--- | :--- | :--- |
| Six Day Stilt | Templo-catedral mecanimista de vidro, centro espiritual da fé; estátuas dos seis Pais Argênteos; "ergue-se das dunas como o cadáver petrificado de um kraken". "Six Day" ecoa os seis dias da criação (geral). | a Palafita dos Seis Dias | Estaca dos Seis Dias | Six_Day_Stilt, Stilt |
| Stiltgrounds | Oito zonas ao redor da Palafita: acampamentos de peregrinos, bazar, sermões. | o Arraial da Palafita | Terreiro da Palafita | Stiltgrounds |
| Grit Gate | Enclave dos Barathrumitas sob a metade superior de um portão colossal com runas. "grit" = cascalho e também garra/coragem (geral). | o Portão do Pedrisco (P-P imita G-G) | manter; Portão de Cascalho | Grit_Gate |
| Golgotha | Masmorra inicial, "o cemitério do cromo", com a Cloaca no fundo. Gólgota = "lugar da caveira" (geral). | Golgotha | o Gólgota | Golgotha |
| Bethesda Susa | Masmorra gelada, covil de Bethsaida; estratos "healing pools". Betesda = tanque de cura do Evangelho de João; Susa = capital persa (geral). | Bethesda Susa; estrato "tanques de cura" | Betesda Susa | Bethesda_Susa |
| Rust Wells | Regiões de cânion enferrujado com um grande "poço" circular; fios da missão *Weirdwire Conduit*. | os Poços de Ferrugem | | Rust_Wells |
| Red Rock | Masmorra inicial, afloramento avermelhado ao norte de Joppa (missão da vinha-d'água). | a Rocha Vermelha | Pedra Vermelha | Red_Rock |
| Rainbow Wood | Área de selva fúngica onde o viajante sempre se perde; rios de sopa primordial. | o Bosque Arco-Íris | Mata Arco-Íris | Rainbow_Wood |
| Asphalt Mines | Minas no norte com piche e asfalto; estratos Darkunder, City of Bones, Great Sea, Tunnels of Ur, Swilling Vast. | as Minas de Asfalto | | Asphalt_Mines |
| Omonporch | Base do Fuso: Corte dos Sultões, Arcada dos Portões Gêmeos (Life Gate / Death Gate). Possível eco de "(Sol)omon's Porch", o Pórtico de Salomão (hipótese, geral). | Omonporch | | Omonporch |
| Tomb of the Eaters | Maior masmorra, construída em volta do Fuso; muro externo com a pedra dos cinco sultões anteriores a Resheph. | a Tumba dos Devoradores | | Tomb_of_the_Eaters |
| Palladium Reef | Arcologia abandonada, alagada e tomada por coral, cheia de escoras de paládio. | o Recife de Paládio | | Palladium_Reef |
| Lake Hinnom | Grande lago de água salgada (svardym, esh branco). Hinom = vale da Geena (geral). | o Lago Hinnom | Lago Hinom | Lake_Hinnom |
| Yd Freehold | Povoado no Recife; andar de baixo com columbário, ala de convalescença, cozinha, biblioteca, Muitos-Olhos, mercado, salão, oficina. "Freehold" = terra possuída livremente. | a Terra Franca de Yd ("franco" = livre, como "porto franco") | o Domínio Livre de Yd | Yd_Freehold |
| Chavvah / Eyn Roj | Eyn Roj = tronco da cidade-árvore Chavvah, a Árvore da Vida; raízes = biomas psíquicos. Chavvah = Eva em hebraico; Eyn = "fonte" (geral). | mantidos | | Chavvah, Eyn_Roj |
| Eyn Rogel | Sem página. En-Rogel = fonte bíblica perto de Jerusalém (geral). | Eyn Rogel | En-Rogel | Eyn_Rogel (sem conteúdo) |
| Brightsheol | O "Mundo Tênue", separado do mundo tangível; destino do fim de jogo. Bright + Sheol (o mundo dos mortos hebraico). | Brightsheol | Sheol Luminoso | Brightsheol |
| Moon Stair | Terreno do fim de jogo, labirinto de cristal e mármore negro, biomas psíquicos; os Girsh teriam nascido ali. | a Escadaria da Lua | Escada Lunar | Moon_Stair |
| Kyakukya / Bey Lah / Ezra | Vila da selva dos adoradores de Oboroqoru / vila escondida dos hindren / vila ao lado da Tumba. | mantidos | | Kyakukya, Bey_Lah, Ezra |
| Tzimtzlum | Dimensão de bolso infinitamente ladrilhada (0lam). *Tzimtzum* = "contração" da Cabala (geral). | Tzimtzlum | | Tzimtzlum |
| River Svy / Opal / Yonth | Cinco rios de Qud, mesma geração; descrições os tratam no feminino ("Her banks"). | o Rio Svy / o Rio Opala / o Rio Yonth | manter "Opal" | River_Svy, River_Opal, River_Yonth |
| Hydropon | Área de posição aleatória onde vivem os slynth, seres recém-sencientes. | o Hidropon | | Hydropon |
| Kasaphescence | Divindade mecanimista, origem do metal; os Pais Argênteos a moldaram (Sagrada União, Edificação). Hebraico *kesef* = prata (geral) → combina com "Argent". | a Kasaphescência | Kasafescência | Kasaphescence |
| Argent Fathers / Shekhinah | Figuras centrais do mecanimismo; Shekhinah é o Primeiro Pai. | os Pais Argênteos / Shekhinah, o Pai | Pais de Prata | Argent_Fathers, Shekhinah |
| Canticles Chromaic | A "torá mecanimista" (livro). "Chromaic" = cromo + -aico (como "mosaico"). | Cânticos Cromaicos | Cânticos Cromáticos | Canticles_Chromaic |
| Psychal rhythm rock | Rocha da Escadaria da Lua que marca bioma psíquico; sem efeito. | rocha de ritmo psical | ~ psíquico | Psychal_rhythm_rock |
| Moghra'yi | Dunas de sal ("Great Salt Desert"), todo o oeste do mapa. | já decidido | | Moghra'yi |
| Banana grove | Terreno de bananeiras (starapple, risco de emboscada). | o bananal | bosque de bananeiras | Banana_grove |
| Fulcrete | Página vazia; a descrição do jogo fala em cascalho de carbono e betume. | fulcreto | | Fulcrete |

Kasaphescência, Pais Argênteos e Cânticos Cromaicos aparecem aqui só nos relevos; o dono final é o lote E / Etapa 5.

## 3. Notas de gramática

1. **Artigo e contração com lugares.** Cidades, vilas e nomes estrangeiros **sem artigo** ("em Joppa", "de Kyakukya",
   "para Bethesda Susa"), com `Gender="F"` (a cidade) para concordar adjetivo de bioma ("Joppa enferrujada"). Nomes
   descritivos traduzidos **com artigo**: o Fuso, a Palafita dos Seis Dias, a Tumba dos Devoradores, o Portão do Pedrisco,
   a Rocha Vermelha, o Recife de Paládio, o Bosque Arco-Íris, a Escadaria da Lua, o Lago Hinnom, a Terra Franca de Yd, os
   Poços de Ferrugem, as Minas de Asfalto. Nos objetos, `IndefiniteArticle`/`DefiniteArticle` "the" → **o/a/os/as**
   (os dois iguais); onde hoje não há tag (Red Rock, Grit Gate, Lake Hinnom) é preciso **acrescentar** a tag com o artigo.
   Contrações (no/na/do/da) só saem no registro e em janelas (HANDOFF); nas demais telas pode aparecer "de o Fuso".
2. **Adjetivo de bioma.** `TranslatorBase.MutateZoneName` põe o adjetivo **antes** do nome da zona ("slimy salt marsh").
   Precisa de patch em `TranslatorPortuguese`: adjetivo depois e concordando com o gênero do núcleo da zona → os adjetivos
   de `Biomes.xml` levam `{g:o:a:e}`: `gosment{g:o:a:e}`, `enferrujad{g:o:a:e}`, `betuminos{g:o:a:e}`... ("pântano
   salgado gosmento", "dunas de sal gosmentas", "selva fechada enferrujada"). O gênero da zona vem do objeto de terreno
   (`xtagGrammar Gender`) — mas o nome da zona é texto de `Worlds.xml` (sem gênero): o patch terá de adivinhar pelo
   final da palavra ou por uma tabela.
3. **Marcos de vila.** `IZoneLandmark.Append` monta "in" + "the"/"a"/"Argyve's" + nome, com "the"/"a" fixos no código.
   Proposta: `Preposition` "em" / "perto de" e patch que gere "na oficina de Argyve", "perto do moinho da vila".
4. **Cores que mudam de lugar.** `a {{m|fungus}} forest` → `uma floresta de {{m|fungos}}`; `some {{fiery|flaming}}
   {{K|tar}} pits` → `alguns fossos de {{K|piche}} {{fiery|em chamas}}`; gemas: `com depósitos de {{B|safira}}`.
5. **Concordância nos nomes compostos.** Adjetivos dos nomes de objeto levam `{g:o:a:e}` quando o motor acrescentar
   adjetivos (ex.: "parede de metal enferrujada" já vem pronta, mas "respiradouros faiscantes" + "ensanguentados" depende
   de `Gender="MP"`). Rochas `massNoun` (xisto, sal-gema): sem artigo indefinido ("Você vê xisto").
6. **Estratos.** Já traduzidos na Etapa 4: "=name=, superfície" e "=name=, N estratos abaixo/acima". `Worlds.xml` usa o
   singular "desert canyon" → "cânion desértico".

## 4. Decisões para o usuário

1. **Critério para nomes de lugar (central).** (a) manter todos em inglês; (b) **manter os nomes próprios inventados ou de
   outra língua (Joppa, Kyakukya, Omonporch, Golgotha, Chavvah, Brightsheol...) e traduzir os descritivos (Fuso, Rocha
   Vermelha, Poços de Ferrugem, Bosque Arco-Íris, Recife de Paládio, Tumba dos Devoradores...)**; (c) traduzir tudo,
   inclusive aportuguesar os bíblicos. Recomendo **(b)**.
2. **Nomes bíblicos:** manter a grafia do jogo (Golgotha, Bethesda Susa, Hinnom, Eyn Rogel), coerente com Joppa e
   Bethsaida já decididos, ou aportuguesar (Gólgota, Betesda, Hinom, En-Rogel)? Recomendo **manter**; exceção possível:
   **Gólgota**, que todo leitor brasileiro reconhece.
3. **Six Day Stilt:** **a Palafita dos Seis Dias** (já usado no mod), a Estaca dos Seis Dias, ou manter? E Stiltgrounds →
   **o Arraial da Palafita** ou o Terreiro da Palafita? Recomendo Palafita + Arraial.
4. **Grit Gate:** **o Portão do Pedrisco** (aliteração), o Portão de Cascalho, ou manter "Grit Gate"? Recomendo Pedrisco.
5. **Yd Freehold:** **a Terra Franca de Yd**, o Domínio Livre de Yd, ou manter? Recomendo Terra Franca.
6. **shale:** **xisto** (popular) ou folhelho (técnico)? Recomendo xisto.
7. **Brightsheol e Tzimtzlum:** manter (recomendado; Brightsheol já está no resumo do fim de jogo) ou "Sheol Luminoso"?
8. **vents das armadilhas:** **respiradouros** (recomendado), aberturas ou grelhas?
9. **Palavras inventadas:** foamcrete → **espumacreto** (par de fulcreto) ou concreto-espuma; psychal → **psical** (nova
   palavra, como no original) ou psíquico; TauSoft "glowing soft" → **maciez luminosa** ou "soft luminoso"?
10. **`Worlds.xml` não está em nenhum lote do plano** (411 linhas: nomes de zona, estratos, céus, "the Tomb of the Eaters"
    ×58). Recomendo incluí-lo no lote H (aplicando esta tabela) ou numa etapa própria logo depois.
