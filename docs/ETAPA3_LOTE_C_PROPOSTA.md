# Etapa 3 — Lote C (Artefatos e utensílios): proposta de termos — **APROVADA em 2026-12-14**

> **Status: APROVADA pelo usuário em 2026-12-14** (termos registrados em `GLOSSARIO.md` seção 7; todas as 10 decisões aprovadas conforme recomendado). Pronta para tradução.

- **Volume:** 330 objetos / 522 textos (228 `DisplayName`, 238 `Short`, 14 `RulesDescription Text` + 10 `GenotypeAlt`
  dos tônicos, e o resto em mensagens, `adjunctNoun`, `massNoun`, artigos e `NameForStatus`).
- **Origem:** `Base/ExampleLanguage/Items.example.xml` (o que sobra de `Items` depois das armas, armaduras, cadáveres e
  implantes) + blueprints `Base/ObjectBlueprints/Items.xml`. Lista: `.decomp/etapa3_lotes/C_artefatos.tsv`.
- **Arquivo do mod:** `Base/Items.Artefatos.xml`.
- **Fora deste lote** (só "ver lote X"): materiais e armas (carbide, fullerite, crysteel, bronze, flecha) → **A**;
  peças de armadura (bracer, hauberk, sabatons...) → **B**; espécies (waydroid, madpole, great saltback) → **D**;
  NPCs e grupos (Q Girl, Argyve, Barathrum, Quantivistas, Mecanimistas) → **E**; plantas (witchwood, yuckwheat, lah,
  hoarshroom) e comidas de tônico ("congealed blaze") → **F**; lugares (Joppa, Grit Gate, Golgotha, Moon Stair,
  Brightsheol, Sunderlies, Athenreach, Gamma Rock) → **H**.
- Observação: as **relíquias-base** (`BaseRelic*`, `BaseTier*`, `RelicBook`, `RelicTonic`) não têm nome: o nome vem do
  gerador de relíquias (Etapa 6). Aqui só entram as descrições.

Legenda de gênero: M, F, MP, FP = gênero/número do substantivo-núcleo em português (vai para
`<xtagGrammar Gender="...">`). ⚠️ = termo com pesquisa de lore (tabela da seção 2).

---

## 1. Termos principais

### 1.1 Tônicos e injetores

Padrão: "X injector" → **injetor de X** (M). O efeito no código ("X tonic", "under the effects of X tonic") vira
**tônico de X** / "sob efeito do tônico de X" — mesma palavra, para o jogador ligar o item ao efeito (pendência
"nomes de tônicos" de `Strings.Efeitos.xml`). A cor acompanha a palavra traduzida.

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| tonic | **tônico** | M | — | já usado (categoria "Tônicos", Etapa 2/4) |
| injector | **injetor** | M | — | já usado ("injetor de unguento", `Strings.Etapa4.Parte9`) |
| empty injector / used injector | **injetor vazio** / **injetor usado** | M | — | `{{K|empty}} injector` → `injetor {{K|vazio}}` |
| ⚠️ salve | **unguento** | M | bálsamo | já usado no mod ("tônico de unguento", Mutations.xml) |
| ⚠️ ubernostrum | **ubernostrum** (mantido) | M | superpanaceia | über + *nostrum* (remédio milagroso); já usado no mod |
| ⚠️ blaze | **labareda** | F | chama, brasa | "injetor de {{blaze\|labareda}}" |
| ⚠️ hulk honey | **mel de brutamontes** | M | mel-monstro (aliteração m-m) / mel hulk | ver decisão 2 |
| ⚠️ rubbergum | **borrachiclete** | M | goma-borracha | rubber + gum = borracha + chiclete; plural "borrachicletes" (GenotypeAlt) |
| ⚠️ shade oil | **óleo de sombra** | M | óleo umbrátil | "injetor de óleo de sombra" |
| ⚠️ skulk | **espreita** | F | esgueira / furtividade | "injetor de espreita" |
| ⚠️ sphynx salt | **sal de esfinge** | M | sal de esfynge (mantém o "y") | esfinge = glossário seção 4 |
| ⚠️ love | **amor** → "injetor **do** amor" | M | injetor de amor | "tônico do amor" já usado (Fixas.Parte3); eco de "poção do amor" |
| ⚠️ Eaters' nectar | **néctar dos Devoradores** | M | — | Devoradores = glossário seção 2 |

### 1.2 Energia, luz e remédios

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| cell (energy cell) | **célula** | F | — | categoria "Células de Energia" já usada |
| chem cell | **célula química** | F | — | |
| ⚠️ fidget cell | **célula irrequieta** | F | célula de mexer / célula cinética | carrega com o movimento de quem a usa; `NameForStatus` KineticConvertor → **Conversor Cinético** |
| solar / nuclear cell | **célula solar / nuclear** | F | — | |
| antimatter cell | **célula de antimatéria** | F | — | |
| lead-acid / combustion cell | **célula de chumbo-ácido / de combustão** | F | — | |
| thermoelectric / biodynamic cell | **célula termelétrica / biodinâmica** | F | — | |
| torch | **tocha** | F | — | já usado (opções, mensagens) |
| ⚠️ glowsphere | **esfera luminosa** | F | globo-luz | opala fosforescente |
| bandage | **atadura** | F | bandagem | verbo já usado: "enfaixar" |
| witchwood bark | **casca de** + árvore | F | — | nome da árvore: ver lote F; `adjunctNoun` portion → **porção**; massNoun |

### 1.3 Ferramentas, aplicadores e bugigangas

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| toolkit (basic / advanced) | **kit de ferramentas básico / avançado** | M | maleta de ferramentas | |
| pickaxe | **picareta** | F | — | |
| nanopneumatic jackhammer | **britadeira nanopneumática** | F | — | |
| hoversled | **aerotrenó** | M | trenó flutuante | |
| portable wall | **parede portátil** | F | — | |
| spiral borer | **perfuratriz espiral** | F | broca espiral | |
| tattoo gun | **máquina de tatuagem** | F | pistola de tatuagem | `NameForStatus` já traduzido ("Injetor Intradérmico") |
| Templar phylactery | **filactério templário** | M | filactério dos Templários | "filactério de X" já usado (Etapa 4) |
| ⚠️ nano-neuro animator | **animador nanoneural** | M | animador nano-neuro | |
| droid scrambler | **embaralhador de droides** | M | bloqueador de droides | |
| ⚠️ recoiler | **retornador** | M | — | **já usado** (implante "retornador embutido", Etapa 4); "Joppa recoiler" → **retornador de Joppa** |
| random-point / (re)programmable recoiler | **retornador de ponto aleatório / programável / reprogramável** | M | — | |
| spray bottle | **borrifador** | M | frasco de spray | |
| ⚠️ Fix-It spray foam | **espuma Conserta-Tudo** | F | espuma em spray Fix-It | marca; ver decisão 6 |
| desalination pellet | **pastilha dessalinizadora** | F | — | |
| metamorphic polygel | **poligel metamórfico** | M | — | massNoun; `adjunctNoun` tube → **tubo** |
| ⚠️ Spray-a-Brain | **Cérebro-em-Spray** | M | manter "Spray-a-Brain" | marca; ver decisão 6 |
| high-powered magnet | **ímã de alta potência** | M | — | |
| bronze ingot | **lingote de bronze** | M | — | bronze: lote A |
| ⚠️ grave goods | **oferendas funerárias** | FP | bens funerários (MP) | termo de arqueologia; massNoun no EN |
| nugget (copper / silver / gold) | **pepita de cobre / prata / ouro** | F | — | |
| trinket | **bugiganga** | F | — | categoria "Bugigangas" já usada |
| box of crayons | **caixa de gizes de cera** | F | caixa de lápis de cera | cor em sequência só em "gizes de cera" |
| salt mill | **moedor de sal** | M | — | |
| ⚠️ gyre iron | **ferro do Giro** | M | modelador de cachos | trocadilho curling iron + Gyre (Giro, glossário) — decisão 4 |
| bubble level | **nível de bolha** | M | — | |
| metal folding chair | **cadeira dobrável de metal** | F | — | |
| plastic tree | **árvore de plástico** | F | — | |
| small sphere of negative weight | **pequena esfera de peso negativo** | F | — | |
| ⚠️ timecube | **cubo do tempo** | M | timecube (mantido) | paródia do site "Time Cube" — decisão 5 |
| figurine | **estatueta** | F | figura | ver decisão 3 |
| hurdy-gurdy | **viela de roda** | F | realejo / sanfona | nome técnico do instrumento |
| wire strand | **fio elétrico** | M | fio de cobre | `DeployNoun` wiring → **fiação**; sufixo "' of wire" → **' de fio** |
| ⚠️ force knife | **faca de força** | F | faca de energia | `NameForStatus` PlanckEdge → **Gume de Planck** |
| carbide / fullerite / crysteel fist | **punho de** + material | M | — | materiais: ver lote A |
| cathedra (base) | **cátedra** | F | — | já usado ("cátedra com rendilhado de...") |
| projectile (objeto `Key`) | **projétil** | M | — | |

### 1.4 Sucata (scrap) — substantivos-base

"scrap" → **sucata** (F, categoria já usada). Nomes: núcleo + adjetivo fixo, já concordando.

| EN | PT proposto | Gênero | Nota |
| :--- | :--- | :--- | :--- |
| sheet / lens / microchip / capacitor | **chapa / lente / microchip / capacitor** | F / F / M / M | "bent metal sheet" → chapa de metal amassada |
| circuit board / energy relay | **placa de circuito / relé de energia** | F / M | |
| processing core / implant core | **núcleo de processamento / de implante** | M | |
| robotics housing / microcontroller array | **carcaça robótica / matriz de microcontroladores** | F / F | |
| monomatter assembly | **conjunto de monomatéria** | M | |
| antimatter microreactor | **microrreator de antimatéria** | M | |
| AI master unit | **unidade-mestra de IA** | F | |
| metamorphic core | **núcleo metamórfico** | M | |
| scalpel / magnifying glass / surgical stent | **bisturi / lupa / stent cirúrgico** | M / F / M | |
| metamuscle | **metamúsculo** | M | |
| replacement valve / replacement head | **válvula de reposição / cabeça de reposição** | F | |
| cybernetics controller | **controlador cibernético** | M | |
| crysbone | **cristosso** | M | segue crysteel (lote A); se A escolher outro, acompanhar |
| nanohulls | **nanocascos** | MP | "powdered nanohulls" → nanocascos pulverizados |
| stem-generator | **gerador-tronco** | M | alt. "gerador de células-tronco" |
| cortical regenerator / cellular detelomerator | **regenerador cortical / destelomerizador celular** | M | |

### 1.5 Gemas, chaves, cartões, fichas

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| rough / smooth gemstone | **gema bruta / gema polida** | F | pedra preciosa bruta | genéricos |
| agate / topaz / jasper | **ágata / topázio / jaspe** | F / M / M | — | |
| amethyst / sapphire / emerald / peridot | **ametista / safira / esmeralda / peridoto** | F / F / F / M | — | |
| key (bronze / silver / gold / chrome / crystal) | **chave de bronze / prata / ouro / cromo / cristal** | F | — | chaves dos reis trolls e de Barathrum |
| security card | **cartão de acesso** | M | cartão de segurança | decisão 7 |
| laborer / maintenance / emergency-services | **de operário / de manutenção / de serviços de emergência** | — | — | |
| law-enforcement / military | **policial / militar** | — | das forças da lei | |
| token | **ficha** | F | medalha / moeda-símbolo | são moedas furadas/cunhadas |
| farmer's / merchant's / minstrel's token | **ficha de lavrador / de mercador / de menestrel** | F | — | "lavrador" segue o glossário (Watervine Farmer) |
| Barathrumite token | **ficha barathrumita** | F | — | nome do grupo: ver lote E |

### 1.6 Recipientes de líquido

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| waterskin | **odre** | M | odre de água | |
| oilskin | **odre de óleo** | M | — | bexiga de cabra para óleo (não é o tecido impermeável) |
| camel bladder | **bexiga de camelo** | F | — | |
| canteen | **cantil** | M | — | |
| phial | **frasco** | M | ampola | não usar "redoma" (reservado a Iber) |
| storage tank | **tanque de armazenamento** | M | — | |
| gourd | **cabaça** | F | — | |
| ⚠️ entropy cyst | **cisto de entropia** | M | — | cai da geleia-zero; contém estática morna |
| magnetic bottle | **garrafa magnética** | F | — | guarda fluxo de nêutrons |

### 1.7 Infecções fúngicas

"infection" → **infecção** (F; categoria "Infecção Fúngica" já usada). Todas também viram parte do corpo.

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| ⚠️ glowcrust | **crosta-luzente** | F | crosta brilhante | |
| ⚠️ fickle gill | **lamela volúvel** | F | guelra volúvel | "gill" de cogumelo = lamela |
| ⚠️ mumble mouth | **boca balbuciante** | F | boca-resmungona | preserva a aliteração (m-m → b-b) |
| ⚠️ waxflab | **pelanca-de-cera** | F | banha-de-cera | |
| ⚠️ Klanq | **Klanq** (mantido) | M | — | vem de Pax Klanq (glossário seção 4) |

### 1.8 Escrituras, discos, Grit Gate e pistas dos hindren

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| ⚠️ Schrodinger page from the Annals of Qud | **página de Schrödinger dos {{K\|Anais de Qud}}** | F | (sem trema: Schrodinger) | "Anais de Qud" já usado no mod |
| data disk | **disco de dados** | M | — | categoria "Discos de Dados" já usada |
| stamped / scratched data disk | **disco de dados carimbado / arranhado** | M | — | |
| [with Q Girl's instructions encoded] | **[com as instruções de {{m\|Q Girl}} codificadas]** | — | — | Q Girl: lote E |
| blueprints for Q Girl's climber design | **planta do escalador projetado por {{m\|Q Girl}}** | F | projeto do escalador de Q Girl | |
| [with signal encoded] | **[com o {{C\|sinal}} codificado]** | — | — | |
| scrapped / dormant waydroid | **waydroid sucateado / inativo** | M | — | espécie: ver lote D |
| patch of fur / of watervine | **tufo de pelo / de vinha-d'água** | M | retalho de pele | |
| splintered haft | **cabo lascado** | M | haste lascada | |
| bulging waterskin | **odre estufado** | M | — | |
| gargantuan footprint | **pegada gigantesca** | F | — | great saltback: glossário seção 4 (grande dorso-salino) |
| severed tongue | **língua decepada** | F | — | |
| yuckwheat chaff | **palha de** + planta | F | — | yuckwheat: ver lote F |
| leather scraps | **retalhos de couro** | MP | — | massNoun no EN |
| leatherworking hammer / tools | **martelo de coureiro / ferramentas de coureiro** | M / FP | martelo de couraria | |
| ripped / worn leather bracer | bracer: ver lote B + **rasgada / gasta** | — | — | |
| village stores | **provisões da vila** | FP | estoque da vila | tags de artigo "the" → **as** (definido e indefinido) |

### 1.9 Livros (só o título do objeto; o texto é Etapa 5)

**Critério proposto (decisão 1):** traduzir os títulos de livros escritos *dentro* de Qud (o jogador lê "a edição
brasileira"); manter nomes próprios de pessoas, lugares e termos latinos; obras do mundo real usam o título consagrado
no Brasil. Lugares seguem o lote H.

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| book / cookbook | **livro / livro de receitas** | M | — | `adjunctNoun` copy → **exemplar** |
| sheaf of (bloodstained goatskin / tattered) parchment | **maço de pergaminho (de pele de cabra manchado de sangue / esfarrapado)** | M | — | |
| torn sheet of graph paper | **folha rasgada de papel quadriculado** | F | — | |
| crumpled sheet of paper | **folha de papel amassada** | F | — | |
| scroll bound by a strand of kelp | **rolo atado com um fio de alga** | M | pergaminho atado... | |
| *advertisement* | **\*anúncio\*** | M | — | |
| ⚠️ Corpus Choliys | **Corpus Choliys** (mantido) | M | — | título latinizado (corpo + cólera/bile) |
| Heirlooms of Qud | **Heranças de Qud** | FP | Relíquias de Família de Qud | "heirloom" = "relíquia da facção" no mod; "relíquia" também é Relic → evitar ambiguidade |
| Frivolous Lives, Vol. I | **Vidas Frívolas, Vol. I** | FP | — | da Baccata Yewtarch |
| Across Moghra'yi, Vol. I–III | **Através do Moghra'yi, Vol. I: …** | — | Cruzando o Moghra'yi | subtítulos = lugares (lote H); "Oth, the Free City" → **Oth, a Cidade Livre** |
| On the Origins and Nature of the Dark Calculus | **Sobre as Origens e a Natureza do Cálculo Sombrio** | — | — | |
| ⚠️ The Canticles Chromaic, Verses XVII-XXIV | **Os Cânticos Cromaicos, Versos XVII-XXIV** | MP | Cânticos Crômicos | hinário dos Mecanimistas; ordem invertida arcaica |
| The Mimic and the Madpole | **O Imitador e o** + madpole (lote D) | — | O Mímico e... | "mimic" aqui = impostor (ver Disquisition) |
| On Humanoid Mimicry of Animals and Plants | **Sobre a Imitação Humanoide de Animais e Plantas** | — | — | |
| From Entropy to Hierarchy (, 2nd Edition) | **Da Entropia à Hierarquia(, 2ª Edição)** | — | — | |
| ⚠️ Disquisition on the Malady of the Mimic | **Disquisição sobre o Mal do Imitador** | — | Tratado sobre a Doença do Imitador | de Q Girl; "malady of the mimic" = síndrome do impostor |
| Crime and Punishment | **Crime e Castigo** | — | — | título consagrado |
| Aphorisms about Birds | **Aforismos sobre Pássaros** | — | — | |
| Blood and Fear: On the Life Cycle of Lah | **Sangue e Medo: Sobre o Ciclo de Vida do** + lah (lote F) | — | — | |
| The Artless Beauty | **A Beleza sem Artifício** | — | A Beleza Ingênua | |
| ⚠️ Fauns of the Meadow | **Faunos do Prado** | — | — | diário sobre os hindren de Bey Lah; "faun" aqui é o termo literário, não o tratamento "filhote" (glossário seção 6) |
| The Murmurs' Prayer | **A Prece dos Murmúrios** | — | — | |
| In Maqqom Yd | **Em Maqqom Yd** | — | — | Maqqom Yd: lote H |
| ⚠️ Eta and the Earthling, Canto I | **Eta e o Terráqueo, Canto I** | — | — | |
| ⚠️ Council at Gamma Rock | **Conselho na** + Gamma Rock (lote H) | — | — | ata do 566º Encontro dos Guardiões |
| ⚠️ Modulo Moon Stair and the Tree of Life | **Módulo** + Moon Stair (lote H) **e a Árvore da Vida** | — | — | "modulo" matemático (= exceto); poema de Daughter Erinna |
| OPERATING MANUAL FOR LARGE CREATURE | **MANUAL DE OPERAÇÃO PARA CRIATURA DE GRANDE PORTE** | — | — | manter caixa-alta |
| History of Joppa, Vol. 1 / 2 | **História de Joppa, Vol. 1 / 2** | — | — | |

### 1.10 Vocabulário das descrições (relíquias-base e outros `Short`)

| EN | PT proposto | Alternativa | Nota |
| :--- | :--- | :--- | :--- |
| bell iron | **ferro de sino** | — | metal cerimonial das relíquias tier 1 |
| slag steel | **aço de escória** | — | coerente com "escória solar" (sunslag) |
| uuflax | **uuflax** (mantido) | — | fibra inventada, sem página na wiki |
| ur-filament | **urfilamento** | filamento primevo | cabelo dos primeiros Devoradores |
| talma / tam / pantofles | **talma / boina / pantufas** | — | "talma" existe em PT (capa curta) |
| perch fish leather | **couro de perca** | — | |
| Spindle | **Fuso** | — | glossário seção 2 |
| stonegut / kurna / Maqqom | ver lote B / mantidos / lote H | — | |
| Hegemonic Fruit | **Fruta Hegemônica** | manter | empresa fictícia (decisão 6) |
| Annals of Qud | **Anais de Qud** | — | já usado |

### 1.11 Exemplos montados (só combinação de termos acima)

- `{{G|hulk}} {{w|honey}} injector` → `injetor de {{w|mel}} de {{G|brutamontes}}`
- `{{sphynx|sphynx}} {{Y|salt}} injector` → `injetor de {{Y|sal}} de {{sphynx|esfinge}}`
- `{{eater|Eaters'}} {{nectar|nectar}} injector` → `injetor de {{nectar|néctar}} dos {{eater|Devoradores}}`
- `{{w|fidget}} {{c|cell}}` → `{{c|célula}} {{w|irrequieta}}`
- `{{c|Grit Gate}} recoiler` → `retornador de {{c|Grit Gate}}` (nome do lugar conforme lote H)
- `rough {{K|agate}} gemstone` → `{{K|ágata}} bruta`; `smooth {{W|topaz}} gemstone` → `{{W|topázio}} polido`
- `{{w|copper}} {{|=creature.name|strip=}} figurine` → `estatueta de {{|=creature.name|strip=}} em {{w|cobre}}`
- `{{w|bronze}} key` → `chave de {{w|bronze}}`; `{{M|military security card}}` → `{{M|cartão de acesso militar}}`
- `detuned antimatter microreactor` → `microrreator de antimatéria desregulado`
- `{{Y|stamped data disk}} [with {{C|signal}} encoded]` → `{{Y|disco de dados carimbado}} [com o {{C|sinal}} codificado]`

---

## 2. Pesquisa de lore (wiki.cavesofqud.com, consultas de 2026-12-12)

| EN | O que é no jogo (wiki / descrição do jogo) | Proposta | Alternativa | Página da wiki |
| :--- | :--- | :--- | :--- | :--- |
| salve | Tônico de cura por 5 rodadas; feito de bits + tubérculo de dreadroot. | unguento | bálsamo | Salve_injector |
| ubernostrum | Cura, remove efeitos biológicos e faz crescer um membro; über + *nostrum* (remédio de charlatão). | ubernostrum | superpanaceia | Ubernostrum_injector |
| blaze | Resistência a calor, +Rapidez, precisa se mexer para não entrar em combustão; feito de pasta de gáster de formiga-de-fogo. | labareda | chama | Blaze_injector |
| hulk honey | +Força, não sente dor nem medo; feito de coração de símio albino/ogro. "Hulk" = brutamontes (e o Hulk dos quadrinhos). | mel de brutamontes | mel-monstro | Hulk_honey_injector |
| rubbergum | Resistência elétrica, metade do dano de impacto e queda; feito de semente de seringueira. | borrachiclete | goma-borracha | Rubbergum_injector |
| shade oil | +DV e chance de "defasar" (sair da dimensão espacial); feito de glândula de voider. | óleo de sombra | óleo umbrátil | Shade_oil_injector |
| skulk | Visão no escuro, mais rápido à noite e no subsolo, garras escavadoras; feito de pernil de puma negro. "Skulk" = andar à espreita. | espreita | esgueira | Skulk_injector |
| sphynx salt | Imune a confusão; nos Sangues-Puros dá precognição; feito de Cristal de Eva. Grafia "sphynx" do original. | sal de esfinge | sal de esfynge | Sphynx_salt_injector |
| love | Apaixona quem recebe (vira seguidor); feito de flor de amante. | injetor do amor | injetor de amor | Love_injector |
| Eaters' nectar | +1 atributo ou ponto de mutação; garantido em lendários Templários/Mecanimistas. | néctar dos Devoradores | — | Eaters'_nectar_injector |
| (tônicos) | Injetores são artefatos de outra era, não identificados e com cor sorteada a cada partida. | — | — | Tonics |
| recoiler | Teletransporta para um local fixo com carga de célula; precisa não haver inimigos perto. Descrição: "amarra espaço-temporal". | retornador (já no mod) | — | Recoiler |
| fidget cell | Célula que recarrega sozinha quando usada no braço, mais rápido em combate. | célula irrequieta | célula cinética | Fidget_cell |
| glowsphere | Fonte de luz de raio 8, opala fosforescente com luz de auroras antigas. | esfera luminosa | globo-luz | Glowsphere |
| timecube | Dá 23–50 mil pontos de ação; mensagens imitam o site maluco "Time Cube" ("Cubic Form is Infinite", "evil educators"); conquista "Cubic and Wisest Human". | cubo do tempo | timecube | Timecube |
| gyre iron | Sem página; descrição: pinça quente que enrola cabelo "nas curvas do giro". Giro = Gyre (sete pragas). | ferro do Giro | modelador de cachos | Gyre_iron, Gyre |
| glowcrust | Infecção que forma crosta gelada luminosa (luz como tocha) e brota cogumelo. | crosta-luzente | crosta brilhante | Glowcrust |
| fickle gill | Infecção que solta esporos quando o portador leva dano (25%). | lamela volúvel | guelra volúvel | Fickle_gill |
| mumble mouth | Infecção "aparentemente senciente": bocas que murmuram segredos ao entrar em zona nova. | boca balbuciante | boca-resmungona | Mumble_mouth |
| waxflab | Infecção que vira cavidade cheia de cera derretida (pode beber/derramar). | pelanca-de-cera | banha-de-cera | Waxflab |
| Klanq | Infecção única dada por Pax Klanq na missão de espalhá-lo por Qud. | Klanq | — | Klanq |
| Spray-a-Brain / nano-neuro animator | Dão vida a móveis; o animador é reutilizável e o spray, descartável. | Cérebro-em-Spray / animador nanoneural | Spray-a-Brain | Spray-a-Brain, Nano-neuro_animator |
| Templar phylactery | Invoca um Cavaleiro-Espectro Templário holográfico; carregado por escudeiros. | filactério templário | — | Templar_phylactery |
| entropy cyst | Recipiente que cai da geleia-zero com 1 dracma de estática morna pura. | cisto de entropia | — | Entropy_cyst |
| grave goods | Mercadoria encontrada na Tumba dos Devoradores; oferendas para Brightsheol. | oferendas funerárias | bens funerários | Grave_goods |
| Schrodinger page | "Escritura" que dá +180–220 de reputação com uma facção; vendida por escribas. | página de Schrödinger | — | Schrodinger_page |
| Corpus Choliys | Livro que lista as infecções fúngicas e doenças e suas curas sorteadas. | mantido | — | Corpus_Choliys |
| Canticles Chromaic | Hinário dos Mecanimistas (Pais Argênteos, Kasaphescence). | Cânticos Cromaicos | Cânticos Crômicos | Canticles_Chromaic |
| Disquisition / Mimic | Texto de Q Girl sobre o "mal do imitador" (síndrome do impostor). | Mal do Imitador | Doença do Mímico | Disquisition_on_the_Malady_of_the_Mimic |
| Modulo Moon Stair... | Poema de Daughter Erinna; "modulo" no sentido matemático (= deixando de fora). | Módulo ... | Exceto ... | Modulo_Moon_Stair_and_the_Tree_of_Life |
| Council at Gamma Rock / Fauns of the Meadow / Eta and the Earthling | Ata do 566º Encontro dos Guardiões; diário sobre os hindren de Bey Lah; diálogos filosóficos de Eta. | ver seção 1.9 | — | (páginas homônimas) |

---

## 3. Notas de gramática

- **Concordância `{g:o:a:e}`:** os nomes deste lote têm adjetivos **fixos** (vazio, usado, carimbado, bruta, programável,
  desregulado...), escritos já concordando com o núcleo — não precisam de `{g:...}`. Os adjetivos dinâmicos (aceso,
  quebrado, molhado) vêm do motor. Atenção ao gênero das gemas: **ágata/ametista/safira/esmeralda bruta(polida)**,
  **topázio/jaspe/peridoto bruto(polido)**.
- **Incontáveis (`massNoun`)** e `adjunctNoun`: witchwood bark (porção), metamorphic polygel (tubo), trash → **lixo**
  (M; pile → **monte**), flowers → **flores** (FP; bunch → **ramo**), grave goods (FP), leather scraps (MP). Em PT
  "oferendas", "flores" e "retalhos" são plurais: marcar `Gender="FP"/"MP"` e conferir se o motor não diz "um flores".
- **Só no plural:** flores, flores de cristal, oferendas funerárias, retalhos de couro, ferramentas de coureiro,
  provisões da vila, nanocascos pulverizados, gizes de cera (dentro de "caixa de...", núcleo F singular).
- **Artigos fixos:** `Clue_VillageStores` tem `IndefiniteArticle`/`DefiniteArticle` = "the" → **as** nos dois.
- **Livros:** `Book` tem `Proper=true` (título sem artigo); os maços/folhas/anúncio têm `Proper=false` (levam artigo).
- **Cores que mudam de posição** (a cor acompanha a palavra traduzida, o nome do shader não muda):
  `{{G|hulk}} {{w|honey}}`, `{{sphynx|sphynx}} {{Y|salt}}`, `{{eater|Eaters'}} {{nectar|nectar}}`, todos os
  `{{x|adjetivo}} {{c|cell}}`, `{{K|empty}} injector`, `{{C|force}} knife`, as gemas e estatuetas, as chaves,
  `{{nanoneuro|nano-neuro}} {{Y|animator}}`.
- **Cores que recortam letras:** `{{R|mumbl}}{{M|e m}}{{R|outh}}` → `{{R|boc}}{{M|a b}}{{R|albuciante}}` (mesmo
  desenho: magenta em volta do espaço); `Spray{{r|-}}a{{r|-}}Brain` → `Cérebro{{r|-}}em{{r|-}}Spray`;
  sequências (`{{b-B-C-c-y-Y sequence|tattoo}}`, `{{R-W-G-B-M-C-Y sequence|crayons}}`) só na palavra correspondente
  ("tatuagem", "gizes de cera").
- **Estatueta de peridoto:** o original tem `=creature.name|strip=` sem as chaves `{{|...}}` (erro do jogo);
  manter igual ao das outras na tradução, conferindo no jogo.
- **Efeitos de tônico:** acrescentar em `Strings.Efeitos.xml` (tabela `Efeito`) "X tonic" e "under the effects of X
  tonic" com os nomes aprovados, e corrigir `Strings.Etapa4.Parte1` ("tônico {{blaze|blaze}}" → "tônico de
  {{blaze|labareda}}").
- **Inconsistência já existente:** `Strings.Fixas.Parte4.xml` diz "teletransportador reativo" para recoiler; trocar por
  **retornador** quando o termo for aprovado.

---

## 4. Decisões para o usuário

1. **Títulos de livros.** (a) traduzir títulos escritos em Qud, manter nomes próprios/latim e usar o título consagrado
   de obras reais ("Crime e Castigo"); (b) manter todos em inglês; (c) traduzir só os genéricos (maço, folha,
   anúncio). **Recomendo (a).**
2. **Tônicos com trocadilho.** hulk honey: **mel de brutamontes** / mel-monstro (aliteração) / mel hulk; rubbergum:
   **borrachiclete** / goma-borracha; skulk: **espreita** / esgueira; blaze: **labareda** / chama.
   **Recomendo os primeiros de cada.**
3. **Gemas e estatuetas.** Gemas: **"ágata bruta" (gênero de cada pedra)** ou "gema de ágata bruta" (sempre F)?
   Estatuetas: **"estatueta de snapjaw em cobre"** ou "estatueta de cobre de snapjaw"? **Recomendo os primeiros.**
4. **gyre iron:** **ferro do Giro** (guarda o trocadilho com o Giro das pragas) ou "modelador de cachos" (claro, perde
   o trocadilho)? **Recomendo "ferro do Giro".**
5. **timecube:** **cubo do tempo** ou manter "timecube" (a paródia do site "Time Cube" só é reconhecível em inglês)?
   **Recomendo "cubo do tempo".**
6. **Marcas comerciais:** traduzir (**Cérebro-em-Spray**, **espuma Conserta-Tudo**, **Fruta Hegemônica**) ou manter
   (Spray-a-Brain, Fix-It, Hegemonic Fruit)? O slogan "If these walls could talk..." vira "Se estas paredes
   falassem...". **Recomendo traduzir** (são piadas de produto).
7. **security card:** **cartão de acesso** (natural no Brasil) ou "cartão de segurança" (literal)? **Recomendo
   "cartão de acesso".**
8. **Infecções fúngicas:** crosta-luzente, lamela volúvel, **boca balbuciante** (aliteração) / boca-resmungona,
   **pelanca-de-cera** / banha-de-cera. **Recomendo os primeiros.**
9. **sphynx salt:** **sal de esfinge** (grafia normal, igual às esfinges do Diaspora) ou "sal de esfynge" (imita o "y"
   do original)? **Recomendo "sal de esfinge".**
10. **hurdy-gurdy / Heirlooms of Qud:** **viela de roda** (termo correto) ou "realejo" (mais conhecido, instrumento
    diferente)? **Heranças de Qud** ou "Relíquias de Família de Qud" ("relíquia" já é Relic)? **Recomendo os
    primeiros.**
