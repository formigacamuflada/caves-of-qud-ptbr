# Glossário Oficial e Guia de Estilo — Caves of Qud PT-BR

## 1. Diretrizes Gerais de Estilo

* **Tratamento / Pessoa Verbal:** **3ª pessoa ("você")** em toda a interface, narração e saudações padrão (*"Viva e beba."*, *"Você ataca..."*, *"Sua sede é minha, minha água é sua."*).
* **Siglas Técnicas na UI:** Manter as siglas curtas consolidadas de 2 letras na interface (**`HP`**, **`AV`**, **`DV`**, **`MA`**, **`PV`**, **`QN`**, **`MS`**, **`XP`**, **`SP`**, **`MP`**, **`AP`**) para evitar colisão entre *Pontos de Vida* e *Penetration Value* (`PV`) e preservar o layout das caixas de UI. Nos textos explicativos e tooltips, traduzir por extenso seguido da sigla:
  * `Armor Value (AV)` → **Valor de Armadura (AV)**
  * `Dodge Value (DV)` → **Valor de Esquiva (DV)**
  * `Mental Armor (MA)` → **Armadura Mental (MA)**
  * `Penetration Value (PV)` → **Valor de Penetração (PV)**
  * `Quickness (QN)` → **Rapidez (QN)**
  * `Move Speed (MS)` → **Velocidade de Movimento (MS)**
  * `Hit Points (HP)` → **Pontos de Vida (HP)**
* **Atributos Primários (Traduzidos com siglas de 3 letras):**
  * `Strength (STR)` → **Força (`FOR`)**
  * `Agility (AGI)` → **Agilidade (`AGI`)**
  * `Toughness (TOU)` → **Vigor (`VIG`)**
  * `Intelligence (INT)` → **Inteligência (`INT`)**
  * `Willpower (WIL)` → **Vontade (`VON`)**
  * `Ego (EGO)` → **Ego (`EGO`)**
* **Tags de Formatação e Variáveis:** Preservar **intactas** todas as tags de shader/cor (`{{W|texto}}`, `&y`, `{{emote|...}}`) e variáveis dinâmicas (`=subject.T=`, `=verb:grab=`, `=pronouns.possessive=`, `=commandKey:...=`). Apenas o texto exibível interno às tags de cor deve ser traduzido (`{{W|Strength}}` → `{{W|Força}}`), nunca o nome do shader (`{{green|Joppa}}` mantém `green`).

---

## 2. Termos Fundamentais do Universo

| Original (EN) | Tradução Oficial (PT-BR) | Notas |
| :--- | :--- | :--- |
| **Live and drink.** | **Viva e beba.** | Saudação tradicional do Ritual da Água. |
| **Mutated Human** | **Humano Mutante** | Genótipo base. |
| **True Kin** | **Sangue-Puro** *(pl. Sangues-Puros)* | Aristocracia humana das arcologias. |
| **Mutated Animal / Mutated Plant** | **Animal Mutante / Planta Mutante** | Categorias de genótipo do DLC *Diaspora*. |
| **Calling / Caste** | **Vocação / Casta** | Subtipos de mutantes e Sangues-Puros. |
| **Tinker / Tinkering** | **Artífice / Artefataria** | Vocação, perícia e fabricação de artefatos. |
| **Eaters** | **Devoradores** | Civilização ancestral (*Os Devoradores da Terra*). |
| **The Spindle** | **O Fuso** | Elevador espacial colossal. |
| **Dram (of fresh water)** | **Dracma (de água fresca)** | Unidade de medida líquida e moeda de troca. |
| **Watervine / Brinestalk** | **Vinha-d'água / Talo-salino** | Flora típica dos pântanos salgados e Joppa. |
| **Snapjaw** | **Snapjaw** *(pl. snapjaws)* | Mantido como nome próprio da espécie humanoide-hiena. |
| **Moghra'yi, the Great Salt Desert** | **Moghra'yi, o Grande Deserto de Sal** | Região desértica ocidental. |
| **Putus Templar** | **Templários de Putus** | Facção antagonista dos mutantes. |
| **Consortium of Phyta** | **Consórcio de Phyta** | Facção botânica sapiente. |

---

## 3. Criação de Personagem (Etapa 1 — Base + DLC *Diaspora*)

### Arcologias e Castas (*Sangues-Puros*)
* **Ekuemekiyye** — *Os Arboretos Tóxicos de Ekuemekiyye, a Cidade Sagrada*:
  * `Horticulturist` → **Horticultor** | `Priest of All Suns` → **Sacerdote de Todos os Sóis** | `Priest of All Moons` → **Sacerdote de Todas as Luas** | `Syzygyrior` → **Sizigirior**
* **Ibul** — *A Arcologia Revestida de Gelo de Ibul*:
  * `Artifex` → **Artífex** | `Consul` → **Cônsul** | `Praetorian` → **Pretoriano** | `Eunuch` → **Eunuco**
* **Yawningmoon** — *Os Morteiros Crustais de Yawningmoon* *(nome próprio Yawningmoon mantido)*:
  * `Child of the Hearth` → **Filho da Fornalha** | `Child of the Wheel` → **Filho da Roda** | `Child of the Deep` → **Filho das Profundezas** | `Fuming God-Child` → **Filho-Deus Fumegante**
* **Iber (*DLC Diaspora*)** — *As Grandes Redomas no Oceano de Iber*:
  * `Propeller` → **Propulsor** | `Starsteer` → **Timoneiro Estelar** | `Man of Kelp` → **Homem-Alga** | `Delphine` → **Delfino**

### Vocações (*Mutantes*)
* **Humanoides (Base):**
  * `Apostle` → **Apóstolo** *(em animais do Diaspora: `Priest` → **Sacerdote**)*
  * `Arconaut` → **Arconauta** | `Greybeard` → **Barba-Cinza** | `Gunslinger` → **Pistoleiro**
  * `Marauder` → **Saqueador** | `Pilgrim` → **Peregrino** | `Nomad` → **Nômade**
  * `Scholar` → **Erudito** | `Tinker` → **Artífice** | `Warden` → **Guardião**
  * `Water Merchant` → **Mercador de Água** | `Watervine Farmer` → **Lavrador de Vinha-d'água**
* **Animais e Plantas (*DLC Diaspora*):**
  * `Escaped Pet` → **Mascote Fugitivo** | `Wild Animal` → **Animal Selvagem**
  * `Escaped Houseplant` → **Planta de Vaso Fugitiva** | `Wild Plant` → **Planta Selvagem**

### Novos Genótipos e Locomoções (*DLC Diaspora*)
* **Animais Mutantes (`Animal Stock` → Linhagem Animal):**
  * `Mutated Ape` (**Símio Mutante**), `Mutated Bear` (**Urso Mutante**), `Mutated Beetle` (**Besouro Mutante**), `Mutated Bird` (**Ave Mutante**), `Mutated Cat` (**Gato Mutante**), `Mutated Chameleon` (**Camaleão Mutante**), `Mutated Crab` (**Caranguejo Mutante**), `Mutated Dog` (**Cão Mutante**), `Mutated Equine` (**Equino Mutante**), `Mutated Frog` (**Sapo Mutante**).
* **Plantas Mutantes (`Plant Stock` → Linhagem Vegetal):**
  * `Mutated Bush` (**Arbusto Mutante**), `Mutated Flower` (**Flor Mutante**), `Mutated Tree` (**Árvore Mutante**), `Mutated Vine` (**Trepadeira Mutante**).
* **Modos de Locomoção Vegetal:**
  * `Gas Bags` → **Bolsas de Gás** | `Motile Roots` → **Raízes Móveis** | `Wheeled Pot` → **Vaso com Rodas**

---

## 4. Bestiário End-Game (Tier 7–8 & Chefes)

* **Mantidos como nomes próprios (com epítetos traduzidos):** `Nephilim Girsh` (*sing. nefal*: `Agolgot`, `Bethsaida`, `Rermadon`, `Qas`, `Qon`, `Ehalcodon`, `Shug'ruith, o Escavador`), `galgal`, `0lam`, `mopango`, `svardym`, `unimax`, `glittermensch`, `dreamcrungle`, `Oboroqoru`, `Pax Klanq`, `Saad Amus, o Urso-Celeste`, `Aoyg-Não-Mais`, `Slog da Cloaca`, `Jotun, Quem Parte Membros`, `Fjorn-Kosef, Quem Tece a Treliça Gélida`, `Haggabah, Quem Trilha a Vereda Umbral`.
* **Traduzidos:** `pirâmide de cromo` (*Chrome Pyramid*), `espreitador escarnecedor` (*Leering Stalker*), `mecha do templo Mk II` (*Temple Mecha Mk II*), `kraken estelar` (*Star Kraken*), `kraken do sal` (*Salt Kraken*), `querubim / querubins` (*Cherub / Cherubim*), `arquidervixe da Senda sem Vista` (*Arch Dervish of the Sightless Way*), `Grão-Novopai` (*Grand Newfather*), `esfinge lunar / da selva / do mar / da neve / do deserto` (*Sphinxes — DLC Diaspora*), `geleia-zero` (*Zero Jell*), `mariposa-gama` (*Gamma Moth*), `malhado astral` (*Astral Tabby*), `inseto-espelho` (*Mirror Bug*), `devorador de memórias` (*Memory Eater*), `lampreia duplicadora / triplicadora` (*Twinning / Trining Lamprey*), `caleidolesma` (*Kaleidoslug*), `caracol-enigma` (*Enigma Snail*), `casco-estelar n-dimensional` (*n-Dimensional Starshell*), `tirano-língua` (*Tongue Tyrant*), `grande dorso-salino` (*Great Saltback*), `símio da alvorada` (*Dawning Ape*), `corruíra-dos-sonhos` (*Dream Wren*), `litofex` (*Lithofex*), `vantaflor` (*Vantabloom*), `espectro do Giro` (*Gyre Wight*).


---

## 5. Mutações, Perícias, Habilidades e Cibernética (Etapa 2)

### Mutações e Conceitos Psíquicos
* `Morphotypes` → **Morfotipos**: `Chimera` (**Quimera**), `Esper` (**Esper**), `Unstable Genome` (**Genoma Instável**)
* `Physical Mutations / Physical Defects` → **Mutações Físicas / Defeitos Físicos**
* `Mental Mutations / Mental Defects` → **Mutações Mentais / Defeitos Mentais**
* `Psychic Glimmer` → **Cintilação Psíquica**
* **Mutações Icônicas:**
  * `Sunder Mind` → **Dilacerar Mente**
  * `Beguiling` → **Encantamento**
  * `Burgeoning` → **Desabrochar**
  * `Light Manipulation` → **Manipulação de Luz** (`Lase` → **Disparar Laser**)
  * `Temporal Fugue` → **Fuga Temporal** | `Time Dilation` → **Dilatação Temporal**
  * `Precognition` → **Precognição** | `Clairvoyance` → **Clarividência**
  * `Syphon Vim` → **Sifonar Vitalidade** | `Disintegration` → **Desintegração**
  * `Pyrokinesis / Cryokinesis` → **Pirocinese / Criocinese**
  * `Electrical Generation` → **Geração Elétrica** | `Freezing Ray / Flaming Ray` → **Raio Congelante / Raio Flamejante**
  * `Carapace` → **Carapaça** | `Quills` → **Espinhos** | `Thick Bark` → **Casca Espessa**
  * `Photosynthesis` → **Fotossíntese** | `Regeneration` → **Regeneração**

### Árvores de Perícias (*Skills*)
* `Acrobatics` → **Acrobacia** (`Jump` **Saltar**, `Tumble` **Cambalhota**, `Spry` **Ligeiro**, `Swift Reflexes` **Reflexos Velozes**)
* `Axe` → **Machado** (`Cleave` **Fender**, `Dismember` **Desmembrar**, `Hook and Drag` **Fisgar e Arrastar**, `Decapitate` **Decapitar**, `Berserk!` **Berserk!**)
* `Bow and Rifle` → **Arco e Fuzil** (`Draw a Bead` **Mirar Alvo**, `Suppressive Fire` **Fogo de Supressão**, `Flattening Fire` **Fogo Arrasador**, `Wounding Fire` **Fogo Dilacerante**, `Disorienting Fire` **Fogo Desorientador**, `Sure Fire` **Tiro Certeiro**, `Beacon Fire` **Fogo Sinalizador**, `Ultra Fire` **Ultrafogo**)
* `Cooking and Gathering` → **Culinária e Coleta** (`Meal Preparation` **Preparo de Refeições**, `Harvestry` **Colheita**, `Butchery` **Açougue**, `Spicer` **Temperador**, `Carbide Chef` **Chef de Carboneto**)
* `Cudgel` → **Clava** (`Bludgeon` **Espancar**, `Conk` **Pancada**, `Backswing` **Golpe de Retorno**, `Slam` **Esmagar**, `Demolish` **Demolir**)
* `Customs and Folklore` → **Costumes e Folclore** (`Tactful` **Tato Diplomático**, `Trash Divining` **Adivinhação no Lixo**)
* `Endurance` → **Resistência** (`Shake It Off` **Sacudir a Poeira**, `Swimming` **Natação**, `Poison Tolerance` **Tolerância a Veneno**, `Weathered` **Calejado pelo Clima**, `Juicer` **Tolerância a Tônicos**, `Calloused` **Pele Calosa**, `Longstrider` **Passada Longa**)
* `Heavy Weapon` → **Arma Pesada** (`Strapping Shoulders` **Ombros Robustos**, `Tank` **Tanque**, `Sweep` **Rajada em Arco**)
* `Long Blade` → **Lâmina Longa** (`Lunge` **Estocada**, `Swipe` **Varredura**, `Aggressive / Defensive / Dueling Stance` **Postura Agressiva / Defensiva / de Duelo**, `En Garde!` **En Garde!**)
* `Multiweapon Fighting` → **Combate com Múltiplas Armas** (`Flurry` **Rajada de Golpes**)
* `Single Weapon Fighting` → **Combate com Arma Única** (`Opportune Attacks` **Ataques Oportunos**, `Penetrating Strikes` **Golpes Penetrantes**)
* `Persuasion` → **Persuasão** (`Menacing Stare` **Olhar Ameaçador**, `Intimidate` **Intimidar**, `Berate` **Repreender**, `Snake Oiler` **Lábia de Mercador**, `Proselytize` **Proselitizar**, `Inspiring Presence` **Presença Inspiradora**)
* `Physic` → **Arte Médica** (`Staunch Wounds` **Estancar Ferimentos**, `Nostrums` **Panaceias**, `Amputate Limb` **Amputar Membro**, `Apothecary` **Boticário**)
* `Pistol` → **Pistola** (`Steady Hand` **Mão Firme**, `Akimbo` **Akimbo**, `Weak Spotter` **Olho Clínico**, `Sling and Run` **Sacar Correndo**, `Disarming Shot` **Tiro Desarmante**, `Dead Shot` **Tiro Mortal**, `Empty the Clips` **Esvaziar os Pentes**, `Fastest Gun in the Rust` **O Gatilho Mais Rápido da Ferrugem**)
* `Self-discipline` → **Autodisciplina** (`Meditate` **Meditar**, `Fasting Way` **Senda do Jejum**, `Iron Mind` **Mente de Ferro**, `Lionheart` **Coração de Leão**, `Conatus` **Conatus**, `Mind over Body` **Mente sobre o Corpo**)
* `Shield` → **Escudo** (`Block` **Bloquear**, `Shield Slam` **Golpe de Escudo**, `Deft Blocking` **Bloqueio Hábil**, `Swift Blocking` **Bloqueio Veloz**, `Staggering Block` **Bloqueio Atordoante**, `Shield Wall` **Parede de Escudos**)
* `Short Blade` → **Lâmina Curta** (`Bloodletter` **Sangria**, `Jab` **Golpe Rápido**, `Hobble` **Jarretar**, `Pointed Circle` **Círculo Afiado**, `Rejoinder` **Réplica**, `Shank` **Estocar**)
* `Tactics` → **Táticas** (`Hurdle` **Transpor**, `Deft Throwing` **Arremesso Hábil**, `Charge` **Investida**, `Kickback` **Coice de Recuo**, `Juke` **Finta**)
* `Tinkering` → **Artefataria** (`Bits` mantido como **Bits** / **bits**; `Gadget Inspector` **Inspetor de Engenhocas**, `Disassemble` **Desmontar**, `Reverse Engineer` **Engenharia Reversa**, `Scavenger` **Sucateiro**, `Repair` **Reparar**, `Deploy Turret` **Implantar Torreta**, `Lay Mine / Set Bomb` **Armar Mina / Bomba**, `Tinker I / II / III` **Artífice I / II / III**)
* `Wayfaring` → **Peregrinação** (`Make Camp` **Acampar**, `Mind's Compass` **Bússola Mental**, `Wilderness Lore` **Conhecimento dos Ermos**)
* **Novas Perícias do DLC *Diaspora*:**
  * `Spear` → **Lança** (`Phalanx` **Falange**, `Impale` **Empalar**, `Brace` **Firmar Lança**, `Repel` **Repelir**, `Skewer` **Espetar**)
  * `Polearm` → **Arma de Haste**
  * `Pounce` → **Bote**
  * `Scrounge` → **Fuçar**

### Cibernética (*Sangues-Puros*) e Habilidades Gerais
* `Becoming Nook` → **Nicho da Ascensão** | `Recoming Nook` → **Nicho da Reascensão** | `Recoming Reliquary` → **Relicário da Reascensão**
* `Credit Wedge` → **Cunha de Crédito** | `License Tier / License Points` → **Nível de Licença / Pontos de Licença**
* `Sprint` → **Disparada** | `Rebuke Robot` → **Repreender Robô**

### Mutações (lista completa — Base, Ocultas e *Diaspora*)
* **Físicas:** `Adrenal Control` **Controle Adrenal** | `Beak` **Bico** | `Burrowing Claws` **Garras Escavadoras** | `Corrosive Gas Generation` **Geração de Gás Corrosivo** | `Double-muscled` **Musculatura Dupla** | `Electromagnetic Pulse` **Pulso Eletromagnético** | `Heightened Hearing` **Audição Aguçada** | `Heightened Quickness` **Rapidez Elevada** | `Horns` **Chifres** | `Metamorphosis` **Metamorfose** | `Multiple Arms / Legs` **Braços Múltiplos / Pernas Múltiplas** | `Phasing` **Faseamento** (habilidade `Phase` **Defasar**) | `Photosynthetic Skin` **Pele Fotossintética** | `Sleep Gas Generation` **Geração de Gás Sonífero** | `Slime Glands` **Glândulas de Gosma** | `Spinnerets` **Fiandeiras** | `Stinger` **Ferrão** (habilidade `Sting` **Ferroar**) | `Triple-jointed` **Articulações Triplas** | `Two-headed` **Duas Cabeças** | `Two-hearted` **Dois Corações**
* **Defeitos Físicos:** `Albino` **Albino** | `Brittle Bones` **Ossos Frágeis** | `Nerve Poppy` **Papoula dos Nervos** *(antiga "Analgesia": papoula = anestesia, não "nervosa")* | `Carnivorous` **Carnívoro** | `Cold-Blooded` **Sangue-Frio** | `Electromagnetic Impulse` **Impulso Eletromagnético** | `Hooks for Feet` **Pés de Gancho** | `Irritable Genome` **Genoma Irritável** | `Myopic` **Míope** | `Spontaneous Combustion` **Combustão Espontânea** | `Tonic Allergy` **Alergia a Tônicos**
* **Mentais:** `Confusion` **Confusão** | `Domination` **Dominação** | `Ego Projection` **Projeção do Ego** | `Force Bubble` **Bolha de Força** | `Force Wall` **Muralha de Força** | `Kindle` **Atear Fogo** | `Mass Mind` **Mente Coletiva** | `Mental Mirror` **Espelho Mental** | `Psionic Hand` **Mão Psiônica** | `Psychometry` **Psicometria** | `Sense Psychic` **Sentir Psíquicos** | `Spacetime Vortex` **Vórtice Espaço-Temporal** | `Stunning Force` **Força Atordoante** | `Telepathy` **Telepatia** | `Teleportation` **Teletransporte** | `Teleport Other` **Teletransportar Outro** *(≠ `Teleport Others` do Diaspora: **Teletransportar Outros**)*
* **Defeitos Mentais:** `Amnesia` **Amnésia** | `Blinking Tic` **Tique de Teletransporte** *("blink" = teletransporte curto)* | `Dystechnia` **Distecnia** | `Evil Twin` **Gêmeo Maligno** | `Narcolepsy` **Narcolepsia** | `Psionic Migraines` **Enxaquecas Psiônicas** | `Quantum Jitters` **Tremores Quânticos** | `Socially Repugnant` **Socialmente Repugnante**
* **Ocultas (criaturas):** `Dark Vision` **Visão no Escuro** | `Heightened Smell` **Olfato Aguçado** | `Gills` **Guelras** | `Heat Absorption` **Absorção de Calor** | `Wall Climber` **Escalador de Paredes** | `Spider / Frost Webs` **Teias de Aranha / de Gelo** | `Sticky Tongue` **Língua Pegajosa** | `Spore Puff` **Baforada de Esporos** | `Magnetic Pulse` **Pulso Magnético** | `Urchin Belching` **Arroto de Ouriços** | `Waveform` **Forma de Onda** | `Decarbonizer` **Descarbonizador** | `Lithifying Gaze` **Olhar Petrificante** | `Crungling Gaze` **Olhar Crunglante** *(do dreamcrungle)* | `Irisdual Beam` **Raio Irisdual** *(dos Girsh)* | `Bilge Sphincter` **Esfíncter de Sentina** *(da Cloaca Surprise / Slog)* | `Ley Shifting` **Deslocamento Ley** *(assinatura de 0lam)* | `Quantum Fugue` **Fuga Quântica** | `Fear Aura` **Aura de Medo** | `Burrowing` **Escavação** | `Freezing Ultraray` **Ultrarraio Congelante** | `Defensive Chromatophores` **Cromatóforos Defensivos** | `X Breath` **Sopro de X** (Fogo, Gelo, Normalidade, Corrosivo, Desnorteante, Atordoante, Venenoso, Sonífero) | `Glitter Dust` **Pó Cintilante** | `Sea Breath` **Hálito Marinho**
* **Diaspora:** `Muzzle` **Focinho** | `Broad Paws / Fists` **Patas / Punhos Largos** | `Giant Claw` **Pinça Gigante** | `Hooves` **Cascos** | `Prehensile Tail` **Cauda Preênsil** | `Cloning` **Clonagem** | `Explosive Berries` **Bagas Explosivas** | `Intoxicating Fragrance` **Fragrância Inebriante** | `Seed Spitter` **Cuspidor de Sementes** | `Digestive Juices` **Sucos Digestivos**
* **Grupos citados:** `Seekers of the Sightless Way` **Buscadores da Senda sem Vista** | `Esper hunters` **caçadores de espers**

### Perícias do *Diaspora* (complemento)
* `Spear Proficiency` **Proficiência com Lança** | `Pole Vault` **Salto com Vara** | `Improved Repel` **Repelir Aprimorado** | `Joust` **Justa** | `The Hedgehog` **O Ouriço** | `Long Reach` **Alcance Longo** | `Swipe` (Lança) **Varredura**

### Rótulos de Regras (statlines) e Unidades
* `Cooldown` **Recarga** | `Duration` **Duração** | `Range` **Alcance** | `Area` **Área** | `Radius` **Raio** | `Damage` **Dano** | `Damage increment` **Incremento de dano** | `Cone length / angle` **Comprimento / Ângulo do cone** | `X save` **Teste contra X** | `warmup` **preparação**
* Unidades (sempre no singular no XML; o motor pluraliza): `round` **rodada** | `turn` **turno** | `square / tile / space` **quadrado** | `degree` **grau** | `day` **dia** | `serving` **porção** | `rank` **nível**

### Interface, Artefataria e Cibernética
* `Activated Abilities` **Habilidades Ativáveis** | `Maneuvers / Stances / Onboard Systems / Tonics` **Manobras / Posturas / Sistemas Embarcados / Tônicos** | `Toggled on/off` **Ligada / Desligada**
* `Missile Weapon(s)` **Arma(s) à Distância** *(decisão do usuário, 2026-12-11: substitui "arma de longo alcance", "arma de projétil" e "Armas de Disparo"; categoria de inventário "Armas à Distância", "Arma à Distância Natural")*
* `Equipment Set (loadout)` **Conjunto de Equipamento** | `schematic` **esquema** | `Bit Locker` **Cofre de Bits** | `Compute Power (CP)` **Poder de Computação (CP)** | `Grand Unification` **Grande Unificação**
* `domecast astrolabe` **astrolábio de redoma** *(coerente com as Redomas de Iber)* | `Holographic Decoy` **Chamariz Holográfico** | `Social Coprocessor` **Coprocessador Social** | `smart / homing bow` **arco inteligente / teleguiado**
* **Mantidos como nomes próprios (provisório, rever na Etapa 3):** `Stopsvalinn`, `Flume-Flier` (*do Urso-Celeste*)

### Variantes de Mutação e Gases (nomes vindos de objetos)
* **Chifres:** `horns / horn` **chifres / chifre** | `casque` **elmo ósseo** | `antlers` **galhada** | `spiral horn` **chifre espiral**
* **Bico:** `beak` **bico** | `bill` **bico chato** | `rostrum` **rostro** | `frill` **penacho** | `proboscis` **probóscide**
* **Outros:** `hooks` **ganchos** | `claw` **garra** | `crystalline point` **ponta cristalina** | `quill` **espinho** (`Quill Fling` **Arremessar Espinhos**) | `talon` **garra de rapina** | `hoof` **casco** | `tactile pad` **almofada tátil**
* **Gases:** `poison gas` **gás venenoso** | `confusion gas` **gás de confusão** | `sleep gas` **gás sonífero** | `stun gas` **gás atordoante** | `steam / scalding steam` **vapor / vapor escaldante** | `cryogenic mist` **névoa criogênica** | `osseous ash` **cinza óssea** | `miasma` **miasma** | `fungal spores` **esporos fúngicos**
* **Fenômenos:** `ghostly flames` **chamas fantasmagóricas** | `icy vapor` **vapor gélido** | `normality field` **campo de normalidade** | `ley lines` **linhas ley**


---

## 6. Pronomes e Gêneros (decisão do usuário, 2026-12-11)

Base: **sistema elu** (o mais difundido em PT-BR; usado na tradução oficial de *Baldur's Gate 3*). Neutros usam a terminação
**-e** em adjetivos/substantivos que concordam com a pessoa (cansade, amigue, feride). Pesquisa e fontes em `HANDOFF.md`.

| Original (EN) | Quem usa | PT-BR (sujeito / "de" / reflexivo) |
| :--- | :--- | :--- |
| you | jogador | **você / seu / si mesmo(a/e)** |
| he / she | NPCs masculinos e femininos, hindren | **ele / dele**, **ela / dela** |
| they (singular, *nonspecific*) | NPCs não binários | **elu / delu / si mesme** |
| they (*hartind*) | 3º gênero dos hindren | **elu / delu / si mesme** |
| ey / em / eir (*elverson*) | elversons | **ile / dile / si mesme** |
| it (*neuter*) | coisas, animais | **ele/ela conforme o gênero da palavra** |
| they (plural) | grupos | **eles / elas / si mesmos(as)** |
| sie / hir | neopronome (jogador/opção) | **elu / delu** |
| xe / xem / xyr | neopronome | **ilu / dilu / si mesme** |
| ze / zir | neopronome | **el / del** (distinto de sie) |
| qe / qem / qyr | Ehalcodon | **elu / delu** |
| neopronomes **gerados** pelo jogo | NPCs com pronome sorteado ("generate") | **elu / delu** |
| He / Him / His (divino) | Oboroqoru | **Ele / Dele / Si Mesmo** (masculino, sempre com maiúscula); termos: Deus, Senhor, Filho, Irmão, Pai |

* **Possessivos:** em português concordam com a coisa possuída ("sua espada"), então os tokens de possessivo viram "seu/sua"
  no texto; para marcar o dono use "de + pronome" (dele, dela, delu, dile).
* **Artigos (decisão do usuário, 2026-12-11):** o artigo de uma pessoa ou criatura **segue os pronomes**, não o gênero:
  pronomes neutros (elu, ilu, el, ile, "they" singular, *hartind*, *elverson*, gerados) → **le / les** e **ume / umes**
  ("Le clone", "ume viajante"); conjunto ele/ela escolhido → o/a, um/uma, mesmo que o gênero seja outro. Coisas e animais
  "it" seguem o gênero da palavra. Implementado em `TranslatorPortuguese.GeneroPorPronomes`.
* **"They" padrão de criaturas sem gênero (decisão do usuário, 2026-12-11):** o jogo dá "nonspecific" (they) a toda
  criatura com cérebro sem gênero no blueprint (plantas como jilted lover e seed-spitting vine, alguns monstros). Em
  português esses casos seguem o **gênero da palavra** — artigo, pronome e concordância ("a trepadeira", "ela",
  "estonteada"), não le/ume. Continuam neutros (elu, le/ume): quem tem `Gender`/`RandomGender` no blueprint ou em
  propriedade, nome próprio, o jogador, clones e aldeões nomeados. Implementado em `PortugueseGender.NaoEspecificoPadrao`.
* **Termos de tratamento (Genders.xml):** man/woman/person → homem/mulher/pessoa; boy/girl/child → menino/menina/criança;
  friend → amigo/amiga/amigue; son/daughter/child → filho/filha/filhe; brother/sister/sibling → irmão/irmã/irmane;
  father/mother/parent → pai/mãe/progenitore; "sib" (gíria do jogo) → irmane; hindren: faun → filhote, buck → gamo,
  "my doe" → minha corça; *hartind* mantido como nome do gênero.

---

## 7. Mundo material (Etapa 3)

### Regra de montagem dos nomes (motor, 2026-12-12)
Adjetivo **depois** do nome, concordando com ele: "uma tocha acesa", "uma poça profunda", "um babuíno ensanguentado".
Nos textos traduzidos, adjetivos variáveis levam `{g:o:a:e}` (ex.: `aces{g:o:a:e}`). Títulos (Warden) continuam antes.

### Líquidos (aprovado pelo usuário, 2026-12-12; pesquisa de lore em `docs/ETAPA3_LIQUIDOS_PROPOSTA.md`)
* `water` **água** (mistura: diluído; coberto: **molhado**) | `salt` **sal** (salgado; incrustado de sal) | `blood` **sangue** (ensanguentado)
* `sap` **seiva** (açucarado; coberto: **melado de seiva**) | `asphalt / tar` **asfalto / piche** (coberto: **coberto de piche**)
* `slime` **gosma** | `green goo` **meleca verde** | `wine` **vinho** (adj. **inebriante**) | `honey` **mel** (grudento)
* `brain brine` **salmoura cerebral** | `cloning draught` **poção de clonagem** | `convalessence` **convalessência**
  (trocadilho convalescença + essência) | `neutron flux` **fluxo de nêutrons** (coberto: "neutral" → **neutro**, piada do original)
  | `sunslag` **escória solar** | `warm static` **estática morna**
* Perda: bleeding/bleed **sangrando/sangramento**; leaking/leak **vazando/vazamento**; oozing/ooze **escorrendo/escorrimento**;
  fluxing/fluxation **fluindo/fluxo**.

### Lote A — Armas, munição e materiais (aprovado pelo usuário, 2026-12-14; detalhes em `docs/ETAPA3_LOTE_A_PROPOSTA.md`)
* **Regra de montagem:** Núcleo + tipo + "de duas mãos" + "de MATERIAL" (ex.: *martelo de guerra de duas mãos de aço*, *espada longa de bronze*). Adjetivos dinâmicos (mods, status) vêm depois do nome inteiro.
* **Materiais (dono: Lote A):** `bronze` **bronze** | `iron` **ferro** | `steel` **aço** | `lead` **chumbo** | `leather` **couro** | `wood(en)` **madeira** | `obsidian` **obsidiana** | `carbide` **carboneto** (`folded carbide` **carboneto dobrado**) | `fullerite` **fulerita** | `crysteel` **cristaço** (`flawless crysteel` **cristaço impecável**) | `zetachrome` **zetacromo** | `chrome` **cromo** (adj. cromado) | `azzurum` **azzurum** (mantido) | `plastifer` **plastifer** (mantido) | `amber` **âmbar** | `opal` **opala**.
* **Armas corpo a corpo:** `club` **porrete** (*Clava* fica para a perícia `Cudgel`) | `mace` **maça** | `maul` **marreta** | `great sword` **montante** | `two-handed X` **X de duas mãos** | `shillelagh` **shillelagh** (mantido) | `kris / kukri / flyssa / khopesh` mantidos (`vibrokhopesh`, `vibroadaga`, `vibrolâmina`) | `vinereaper` **ceifa-vinha** | `maghammer` **magmartelo** | `gaslight` **de luz de gás** (*kris/flyssa/cinzel de luz de gás*) | `grandfather horn` **berrante-avô** | `Fist of the Ape God` **Punho do Deus Símio** | `La Jeunesse`, `Caslainard`, `Polluxus`, `Shayna`, `Ari`, `Yal` mantidos.
* **Armas à distância e munição:** `rifle` **fuzil** | `carbine` **carabina** | `chaingun` **metralhadora** | `chain laser / chain pistol` **laser de rajada / pistola de rajada** | `eigenrifle / eigenpistol` **eigenfuzil / eigenpistola** (`dot vector` **vetor pontual**) | `hypertractor` **hipertrator** | `light rail / hand rail` **trilho de luz / trilho de mão** | `spaser` **spaser** (mantido) | `phase cannon` **canhão de fase** | `electrobow` **eletroarco** | `turbow` **turboarco** | `swarm rack` **lançador de enxame** | `arc winder` **manivela de arco** | `nullray pistol` **pistola de raio nulo** | `di-thermo beam` **feixe ditérmico** | `blood-gradient hand vacuum` **aspirador de mão de gradiente sanguíneo** | `space inverter` **inversor espacial** | `psychal fleshgun` **pistola de carne psical** (`psychal` → **psical** em todo o projeto, inclusive *glândula psical* no Lote F e *rocha de ritmo psical* no Lote H) | `Ruin of House Isner` **Ruína da Casa Isner** | `lead slug` **bala de chumbo**.
* **Granadas e arremesso:** `EMP` **PEM** | `flashbang` **granada de luz e som** | `Hand-E-Nuke` **Atômica-de-Bolso** (F) | `spring-turret grenade` **granada de torreta-mola** | `geomagnetic disc` **disco geomagnético** | `cast net` **tarrafa**.
* **Itens não identificados (`Data.xml`):** `weird artifact` **artefato esquisito** | `odd trinket` **bugiganga curiosa** | `strange tubes` **tubos estranhos** | `bizarre contraption` **engenhoca bizarra**.

### Lote H — Terreno e lugares (aprovado pelo usuário, 2026-12-14; detalhes em `docs/ETAPA3_LOTE_H_PROPOSTA.md`)
* **Critério para nomes de lugar (dono: Lote H):** manter nomes próprios inventados ou de outra língua (inclusive bíblicos, na grafia do jogo: `Joppa`, `Bethsaida`, `Golgotha`, `Bethesda Susa`, `Lago Hinnom`, `Eyn Rogel`, `Eyn Roj`, `Omonporch`, `Kyakukya`, `Bey Lah`, `Ezra`, `Chavvah`, `Brightsheol`, `Tzimtzlum`) e traduzir os nomes descritivos em inglês. Cidades/vilas/estrangeiros sem artigo (`Gender="F"` para adjetivo de bioma); descritivos com artigo. `Worlds.xml` incluído neste lote.
* **Lugares principais:** `The Spindle` **o Fuso** | `Tomb of the Eaters` **a Tumba dos Devoradores** | `Six Day Stilt` **a Palafita dos Seis Dias** | `The Stiltgrounds` **o Arraial da Palafita** | `Grit Gate` **o Portão do Pedrisco** | `Yd Freehold` **a Terra Franca de Yd** | `Red Rock` **a Rocha Vermelha** | `Rust Wells / Rustwell` **os Poços de Ferrugem / Poço de Ferrugem** | `Asphalt Mines` **as Minas de Asfalto** (`Darkunder` **Breu-de-Baixo**, `City of Bones` **Cidade dos Ossos**, `Tunnels of Ur` **Túneis de Ur**, `Swilling Vast` **Vastidão Marulhante**) | `Rainbow Wood` **o Bosque Arco-Íris** | `Moon Stair` **a Escadaria da Lua** | `Palladium Reef` **o Recife de Paládio** | `River Opal / Opal's Duskwaters` **o Rio Opala / as Águas Crepusculares do Opala** (`River Svy / Yonth` **Rio Svy / Yonth**) | `Hydropon` **o Hidropon** | `Bethesda Susa`: `healing pools` **tanques de cura**, `Temple of the Rock` **Templo da Rocha** | fim de jogo: `North Sheva` **Sheva do Norte**, `Northern Ark` **Arca do Norte**, `Thin World` **Mundo Tênue**, `Starfarer's Quay` **Cais dos Viajantes Estelares**, `Bridge of Eidolons` **Ponte dos Eidolons**, `Point of Tifaret` **Ponto de Tifaret**, `Great Siach` **Grande Siach**, `Arrivarium` **Chegadouro** *(alinhado com I)*, `Northwise moors` **ancoradouros rumo-norte** *(alinhado com I)*, `vqvtl 3` mantido.
* **Biomas:** `salt marsh` **pântano salgado** | `desert canyons` **cânions desérticos** | `salt dunes / salt desert` **dunas de sal / deserto de sal** | `flower fields` **campos floridos** | `jungle / deep jungle` **selva / selva fechada** | `banana grove` **bananal** | `ruins / baroque ruins` **ruínas / ruínas barrocas** | `fungus patch / grove / forest` **canteiro / bosque / floresta de fungos** | `slime / tar / rust` **gosma / piche / ferrugem**.
* **Rochas, paredes e terreno:** `shale` **xisto** | `sandstone` **arenito** | `limestone` **calcário** | `marl` **marga** | `rock salt` **sal-gema** | `gypsum` **gipsita** | `slate` **ardósia** | `fulcrete` **fulcreto** | `foamcrete` **espumacreto** | `tarnished chrome` **cromo azinhavrado** | `star orchid` **orquídea-estelar** | `low wall` **mureta** | `arrowslit` **seteira** | `vents` **respiradouros** | `bop sponge` **esponja balofa** | `psychal rhythm rock` **rocha de ritmo psical** | `glowing soft` **maciez luminosa** | `packed dirt floor` **chão de terra batida**.

### Lote D — Criaturas: espécies (aprovado pelo usuário, 2026-12-14; detalhes em `docs/ETAPA3_LOTE_D_PROPOSTA.md`)
* **Critério geral (dono: Lote D):** misto — manter raízes inventadas/estrangeiras (`girshling`, `svardym`, `cragmensch`, `goatfolk`, `hyrkhound`, `rimewyk`, `ixlthyxl`, `adiyy`, `agolzvuv`, `esh`, `unimax`, `dromad`, `slynth`), adaptar neologismos greco-latinos (`eletrófugo`, `plastronoide`, `psiberneticista`, `escorpioque`, `mônada`, `bétilo`), traduzir compostos descritivos. Ordem: **espécie + qualificador** (*snapjaw caçador*, *goatfolk xamã*, *svardym ancião*).
* **Gênero e concordância de animais/humanoides:** animais não humanoides com sexo sorteado funcionam como **epicenos** (artigo, adjetivos e pronomes seguem o gênero da palavra — ajuste no patch de pronomes); em papéis de humanoides com sexo sorteado, preferir palavras invariáveis e masculino genérico (ou `{g:...}` se confirmado no teste).
* **Famílias e termos icônicos:**
  * `glow-` → **-luzente** (`corvo-luzente`, `peixe-luzente`, `mariposa-luzente`)
  * `breathbeard` → **barba-de-sopro** (F): `barba-de-chama`, `barba-de-geada`, `barba-azeda`, `barba-nula`, `barba-de-fel`, `barba-de-sonho`, `barba-de-pasmo`, `barba-de-labirinto`
  * `-ling`: `girshling` **mantido** (`girshling cresh` **creche de girshlings**); `chromeling` **cromelinho**; `cloneling` **clonelinho**; `slumberling` **dorminhoco**
  * Trocadilhos e compostos: `slugsnout` **focinho-de-bala** (`bala de ranho`) | `beetlebum` **besouro-vagabundo** | `juice sap` **chupa-carga** | `ickslug` **lesma-eca** | `salthopper` **gafanhoto-do-sal** | `chute crab` **caranguejo-de-duto** | `knollworm` **verme-de-outeiro** | `segmented mirthworm` **verme-risonho segmentado** | `ray cat` **gato-raio** | `soupy sludge` **lama caldosa** | `gelatinous frustum` **frusto gelatinoso**
  * `weep` → **lágrima de X** (F, ex.: *lágrima de mel gigante*)
  * Robôs: `waydroid` **droide de patrulha** | `boosterbot` **robô injetor** | `scrap shoveler` **escavador de sucata** | `anomaly extinguisher` **extintor de anomalias** | `miner Mk I/II` **minadora Mk I/II** (F)
  * `svardym` fases: `hatchling / scrounge / jut / eld` → **filhote / fuçador / lasca / ancião**
  * `mopango` (pronomes *ey/em* → ile/dile, le/ume): papéis invariáveis (`auriga`, `tumbícola`, `vigia`, `peregrine`)
  * **Querubins e golens:** aposição sem hífen (**querubim babuíno**, **golem urso**) e **golem de X** para objetos/materiais (**golem de cama**, **golem de cristal**).

### Lote F — Flora, fungos e comida (aprovado pelo usuário, 2026-12-14; detalhes em `docs/ETAPA3_LOTE_F_PROPOSTA.md`)
* **Padrões gerais (dono: Lote F):** `X corpse` → **cadáver de X** (M, adjetivo no fim; exceção: *cadáver humano*) | `raw X meat` → **carne crua de X** (F, incontável) | `X jerky` → **charque de X** (M) | `X jam` → **geleia de X** (F) | `congealed X` → **X coagulado(a)** (concorda com o tônico).
* **Plantas e árvores:** `dogthorn tree` **espinheiro-cão** | `witchwood / glitchwood` **pau-de-bruxa / pau-de-falha** | `starapple` **maçã-estrela** (`macieira-estrela`) | `diacalyptus` **diacalipto** | `icosahedar` **icosacedro** | `n-ary tree` **árvore n-ária** | `fractus` **fractus** (pl. **fracti**; fruto: `fruta-espinho`) | `dreadroot` **raiz-do-pavor** | `lah / lahbloom` **lah / flor-de-lah** | `yuckwheat` **trigo-eca** | `yondercane / yonderbrush` **cana-de-acolá / moita-de-acolá** | `lagroot / mashed lag` **raiz-lag / purê de lag** | `urberry` **urbaga** (`urbagueira`) | `noisegrass` **capim-ruído** | `grave moss` **musgo-de-sepultura** | `vantabud` **vantabotão** | `qudzu` **qudzu** | `jilted lover` **amante rejeitado** | `livid creeper` **trepadeira lívida** | `glowpad` **nenúfar-luzente** *(alinhado com D)* | `red death dacca` **dacca-morte-rubra** | `bop sponge / bop cheek` **esponja balofa / bochecha balofa** *(alinhado com H)* | `arsplice` **arsplice** (mantido).
* **Fungos:** `hoarshroom` **cogumelo-geada** | `brightshroom` **cogumelo-lume** | `elcatl / Eater's flesh` **elcatl / carne de Devorador** | `spotted shagspook` **fantasma-felpudo pintado** | `dandy cap` **chapéu-janota** | `brooding puff` **bufa taciturna** (`bufa-dourada / -anil / -rosa / -jade taciturna`).
* **Comidas e açougue:** `vinewafer` **bolacha-de-vinha** | `humble pie` **torta da humildade** | `taco suprema` **taco suprema** (mantido) | `canned Have-It-All` **Tem-de-Tudo enlatado** | `food cube` **cubo alimentar** | `tongue twist` **trava-língua** | `psychal gland` **glândula psical** *(alinhado com A)* | `soul curd` **coalhada de alma**.

### Lote E — Criaturas: povoados e NPCs (aprovado pelo usuário, 2026-12-14; detalhes em `docs/ETAPA3_LOTE_E_PROPOSTA.md`)
* **Regras de gênero e maiúsculas (dono: Lote E):** papéis com gênero sorteado usam `{g:...}` (preferindo palavras epicenas quando naturais); títulos fixos de NPCs neutros seguem a regra `-e` (**Guardiane Une**, **Prefeite Haddas**, **Sidreire Erah**); adjetivo de grupo em minúscula (*zelote mecanimista*, *artífice barathrumita*), títulos templários com maiúscula (*Cavaleiro Templário*), `Naphtaali` sempre com maiúscula.
* **Grupos e facções:** `Mechanimists` **Mecanimistas** (`mecanimista`) | `Barathrumites` **Barathrumitas** (`barathrumita`) | `Naphtaali` **tribo Naphtaali** (`Naphtaali` invariável; `minyan` mantido) | `Issachari` **tribo Issachari** (`salteador issachari`) | `hindren / faundren / urshiib / dromad / slynth / woodsprog` mantidos | `Fellowship of Wardens` **Sociedade dos Guardiões** | `Cult of the Coiled Lamb` **Culto do Cordeiro Enrodilhado** | `Daughters of Exile` **Filhas do Exílio** | `Children of Mamon` **Filhos de Mamon** | `Kasaphescence` **Kasafescência** | `Holy Rhombus` **Losango Sagrado** *(alinhado B/E/I)* | `Canticles Chromaic` **Cânticos Cromaicos** | `Argent Fathers` **Pais Argênteos**.
* **Postos templários e Naphtaali:** `Knight Templar` **Cavaleir{g:o:a:e} Templári{g:o:a:e}** | `Banner-Knight` **Porta-Estandarte Templári{g:o:a:e}** | `Gunner-Knight` **Cavaleir{g:o:a:e}-Artilheir{g:o:a:e} Templári{g:o:a:e}** | `Knight Commander` **Cavaleir{g:o:a:e}-Comendador{g::a:e} do Templo Sagrado** | `Wraith-Knight` **Cavaleir{g:o:a:e}-Fantasma Templári{g:o:a:e} do Honorum Binário** | `newfather` **nov{g:opai:amãe:opai}** | `Naphtaali nimrod / sap / jeer` **Ninrode / sugador{g::a:e} / zombador{g::a:e} Naphtaali** | `unplanished / planished godhed` **deidade por polir / polida**.
* **Mercadores e nomes próprios:** `kipper` **merceeiro** | `gutsmonger` **tripeiro** | `haberdasher` **alfaiate** | `armorer / gunsmith` **armadureiro / armeiro** | `ichor merchant` **mercador de icor** | `cat herder` **pastor de gatos** | `Many Eyes` **Muitos Olhos** | `Thicksalt` **Sal-Grosso** | `Crowsong` **Canto-de-Corvo** | `Mamon Souldrinker` **Mamon Bebe-Almas** | `Euclid` **Euclides** | `Q Girl`, `Sixshrew`, `Rainwater Shomer` mantidos.
* **Espécies do Anexo E (alinhadas com D/F/A):** `barkbiter` **morde-casca** | `dawnglider` **planador-da-aurora** | `quillipede` **espinhópode** | `rustacean` **ferrugáceo** | `madpole` **girino-louco** | `junk dollar` **bolacha-de-sucata** | `rhinox` **rinox** | `voider` **voider** *(evita colisão com `nulling` = anulador)* | `sultan croc` **crocodilo-sultão** | `spark tick` **carrapato-faísca** | `bone worm` **verme-de-osso** | `stat sap` **sugador de [atributo]** | `miner Mk III` **minadora Mk III** | `two-headed slugsnout` **focinho-de-bala de duas cabeças** | `goatfolk qlippoth` **goatfolk qlippoth** | `equimax` mantido.

### Lote B — Armaduras e escudos (aprovado pelo usuário, 2026-12-14; detalhes em `docs/ETAPA3_LOTE_B_PROPOSTA.md`)
* **Contagem e pares (dono: Lote B):** armaduras e cotas perdem `massNoun` / `suit` / `set` (*uma armadura de couro*, *duas cotas de malha*); itens em pares (botas, luvas, manoplas, óculos) mantêm `adjunctNoun="par"` (*um par de botas de couro*; ajustar `TranslatorPortuguese.cs` para `Params.UsingAdjunctNoun`).
* **Peças e vestuário:** `plate mail/armor` **armadura de placas** | `chain mail` **cota de malha** | `ring mail` **cota de anéis** | `flake armor` **armadura de lascas** | `shardmail` **cota de estilhaços** | `studded leather` **couro batido** | `robes` **vestes** (FP) | `frock` **hábito** | `smock` **bata** | `overalls` **macacão** (M, sing.) | `cloak / cape` **capa** | `mantle` **manto** | `jerkin` **gibão** | `flexivest` **flexicolete** | `skin suit` **traje colante** | `thermo cask` **barril térmico** | `lune` **lúnula** | `burnoose` **albornoz** | `helmet / helm` **capacete / elmo** | `armet` **armete** | `coif` **coifa** | `coronet` **diadema** | `square cap` **capelo** | `bracelet` **bracelete** (M) | `armlet` **braçadeira** | `bracer` **braçal** | `goggles / spectacles` **óculos de proteção / óculos de aro** | `buckler` **broquel** | `aegis` **égide**.
* **Materiais de vestuário:** `elastyne` **elastina** | `plastifer` **plastifer** (mantido) | `quartzfur` **pele de quartzo** | `kaleidocera` **caleidocera** | `rainboweave` **trama-íris** | `-weave` **-trama** (`nanotrama`, `ferrotrama`).
* **Conflito `rondure` resolvido:** objetos esféricos (`silver rondure`, `dream rondure`, `rondure of light`) → **orbe** (*orbe de prata*, *orbe onírico*, *orbe de luz*); **Redomas** fica reservado às *Redomas de Iber* (Glossário §3 / Lote J).
* **Únicos e trocadilhos:** `Flume-Flier of the Sky-Bear` **Voa-Vapor do Urso-Celeste** *(atualizar habilidade "Ativar Voa-Vapor")* | `Stopsvalinn` e `Kindrish` mantidos | `Otherpearl` **Outrapérola** | `dazzle cheek` **bochecha ofuscante** | `crystalline jile` **jile cristalino** | `Slog's annunclus` **anúnculo de Slog** | `helping hands` **mãos amigas** | `life loop` **laço vital** | `3D cobblers` **calceteiros 3D** | `step sowers` **semeia-passos** | `ninefold boots` **botas de nove dobras** | `croccasins` **crocassins** | `krakows` **cracóvias** | `gentling cone/mask` **cone amansador / máscara amansadora** | `Faces de sultão`: **Face de Kesil / de Shemesh / da Terra / do Levante / das Oliveiras / Nula** *(com artigo)* | `Great Machine` **Grande Máquina** *(alinhado B/I)*.

### Lote C — Artefatos e utensílios (aprovado pelo usuário, 2026-12-14; detalhes em `docs/ETAPA3_LOTE_C_PROPOSTA.md`)
* **Tônicos e injetores (`injetor de X` / `tônico de X`):** `salve` **unguento** | `ubernostrum` **ubernostrum** (mantido) | `blaze` **labareda** *(atualizar `Strings.Etapa4.Parte1`)* | `hulk honey` **mel de brutamontes** | `rubbergum` **borrachiclete** | `shade oil` **óleo de sombra** | `skulk` **espreita** | `sphynx salt` **sal de esfinge** | `love` **injetor do amor** | `Eaters' nectar` **néctar dos Devoradores**.
* **Energia, luz, ferramentas e bugigangas:** `fidget cell` **célula irrequieta** | `glowsphere` **esfera luminosa** (F) | `bandage` **atadura** | `hoversled` **aerotrenó** | `spiral borer` **perfuratriz espiral** | `nano-neuro animator` **animador nanoneural** | `recoiler` **retornador** *(substitui "teletransportador reativo" em `Strings.Fixas.Parte4`)* | `metamorphic polygel` **poligel metamórfico** | `Fix-It spray foam` **espuma Conserta-Tudo** | `Spray-a-Brain` **Cérebro-em-Spray** | `Hegemonic Fruit` **Fruta Hegemônica** | `gyre iron` **ferro do Giro** | `timecube` **cubo do tempo** | `hurdy-gurdy` **viela de roda** | `grave goods` **oferendas funerárias** (FP) | `crysbone` **cristosso**.
* **Gemas, cartões, recipientes e estatuetas:** gemas no próprio gênero (**ágata bruta**, **topázio polido**; ágata, ametista, safira, esmeralda F; topázio, jaspe, peridoto M); estatuetas no padrão **"estatueta de X em [material]"**; `security card` **cartão de acesso**; `token` **ficha**; `waterskin / oilskin` **odre / odre de óleo**; `phial` **frasco**; `entropy cyst` **cisto de entropia**.
* **Infecções fúngicas:** `glowcrust` **crosta-luzente** | `fickle gill` **lamela volúvel** | `mumble mouth` **boca balbuciante** | `waxflab` **pelanca-de-cera** | `Klanq` **Klanq** (mantido).
* **Livros (títulos):** traduzir títulos de Qud, manter latim/nomes próprios (`Corpus Choliys`, `página de Schrödinger`), usar título consagrado para obra real (`Crime e Castigo`); `Heirlooms of Qud` **Heranças de Qud**; `The Mimic and the Madpole` **O Imitador e o Girino-Louco**; `Disquisition on the Malady of the Mimic` **Disquisição sobre o Mal do Imitador**.

### Lote G — Mobília (aprovado pelo usuário, 2026-12-14; detalhes em `docs/ETAPA3_LOTE_G_PROPOSTA.md`)
* **Mobília viva (trocadilhos):** `chairbear` **cadeirurso** | `bedger` **camaxugo** | `starmchair` **poltrona-do-mar** | `scrapasan chair` **cadeira sucatasan** | `carcass kneader` **sova-carcaças**.
* **Portões e portais:** `Death Gate / Life Gate / Gate to Brightsheol` **Portão da Morte / da Vida / de Brightsheol** (portas físicas) × `Ring Gate` **portal** (teleporte).
* **Materiais, máquinas e termos eruditos:** `clay / mud` **barro / lama** | `norm core` **núcleo de normalidade** | `electrodicus` **eletrodicus** | `brass foaminator` **espumador de latão** | `Bell of Rest` **Sino do Repouso** | `vessel of the First Sip` **cântaro do Primeiro Gole** | `reclamation cist` **cista de reaproveitamento** | `kline` **kline** (mantido) | `low mensa` **mensa baixa** | `hammered dulcimer` **saltério** | `iron maiden` **donzela de ferro** *(alinha `golem de donzela de ferro` no D)* | `ewer` **jarra** | `chromeling signal relay` **retransmissor de sinal dos cromelinhos** *(alinhado com D)*.
* **Placas e tags dinâmicas:** tom adaptado de feira mantendo piadas; `Smoke Lounge` **Fumódromo**; `QuestableVerb`: **rezar em** (contrações no diário ficam para Etapa 5); `HeroNameTitleDescriptor` com `{g:o:a:e}`; `HeroNameTitleClientele` já com preposição embutida (*dos Cansados*, *de moleiros*).

### Lote I — Objetos ocultos / fim de jogo (aprovado pelo usuário, 2026-12-14; detalhes em `docs/ETAPA3_LOTE_I_PROPOSTA.md`)
* **Estação, veículos e lugares:** `North Sheva` **Sheva do Norte** *(atualizar Etapa 4)* | `Mover` **andor** *(atualizar "transportador" na Etapa 4; "trilho/parada do andor")* | `Arrivarium` **Chegadouro** | `starship moor` **ancoradouro de naves estelares** *(corrige "charnecas" na Etapa 4 e `Northwise moors` → ancoradouros rumo-norte)* | `Star Orchid Temple` **Templo da Orquídea-Estelar** | `Exhaustiers' Guild` **Guilda dos Exaustores** *(atualizar Etapa 4)* | `outworld` **extramundano** | `observation lune` **lúnula de observação** | `chiliad` **quilíade**.
* **Dialeto, termos estrangeiros e nomes divinos:** manter hebraico e inventados (`Sheva`, `shesh qanim`, `dacha`, `Tifaret`, `sinnorot`, `Siach`, `Samech`, `etz`, `Gjaus`, `Jy`, `Qv`, `chibur`, `gimeleth`, `sheyd/shedim`, `urshiib`, `slynth`, `Coven/Covenato`); traduzir nome-poema `Spoken Ionic Within Covalency Heart` → **Iônico Falado Dentro do Coração de Covalência**; `Resheph, the Above` **Resheph, o do Alto**; `Starformed` **Astriforme**; `Girsh godling` **semideus Girsh**; `fool of the Gyre` **bobo do Giro**; estatuetas de Tau: **Desgraça de Cristal / Joia Errante / Estilhaça-Sonhos**; `Buried Watchers` **Vigias Enterrados**.
* **Slynth, imagens e direções:** slynth da Coda com papéis **epicenos** (*irrigante, sentinela, flautista, asceta-da-chave, boca-de-sidra, salmista, camarada, no exílio, da aldeia*); `blue marble world` **mundo bola de gude azul**; `in suspense` **em suspenso**; direções `-wise` → compostos **rumo-norte / rumo-sul / rumo-leste / rumo-oeste / rumo-sol** em nomes e placas.

### Lote J — DLCs *Diaspora* e *Pets of Harvest Dawn* (aprovado pelo usuário, 2026-12-14; detalhes em `docs/ETAPA3_LOTE_J_PROPOSTA.md`)
* **Diaspora (criaturas e itens):** `weeater` **comilinho** (`atira-nozes`, `mordedor`, `matriarca`) | `wink dog` **cão-piscadela** | `ingrown tugger` **puxador encravado** | `jolly walker` **andarilho-alegre** | `treasure grass` **capim-tesouro** | `maw` **bocarra de [material]** (F) | `cestus` **cesto de [material]** (M) | `tail club` **porrete de cauda de [material]** | `rondure garboard` **resbordo de redoma** *(mantém Redomas para Iber)* | `moon ebber` **vazante-da-lua** (F) | `sea skin` **pele-do-mar** | `kite sail` **vela-pipa** | `drillpoint arrow / mapper bolt` **flecha de ponta-broca / virote mapeador** | `shrink ray` **raio encolhedor**.
* **Pets of Harvest Dawn (`DLC_PetsPack1/`, dependência `FreeholdGames_DLC_PetsPack1`):** `either / or` **um / outro** | `Man Opener` **Abre-Homens** | `important fish` **peixe importante** | `Gloaming` **Lusco-Fusco** | `slap stick` **bastão-pastelão** | `love cudgel` **clava do amor** | `Saf-T` mantido (*Lente Saf-T*, *Chassi Articulado com Revestimento Saf-T*) | nomes próprios/inventados mantidos (`E-Ros`, `Esbear`, `Frondzie`, `Moldfella`, `Snakelite`, `NaN-N/A`, `Lorent Epsome`, `Ebenshabat`, `Ercolano`, `Herman`, `Hylaeus`, `Iopinax, o Jovem`, `Lyy`, `Uthabatafah`).

---

## 8. Partes do corpo e lateralidade (`Bodies.xml`, aprovado em 2026-12-14)

Implementação via tabela `Base/Strings.PartesDoCorpo.xml` (`Context="Parte do Corpo"`, formato `Tradução|Gênero`) e `Core/CSharp/PortugueseBodyPartPatches.cs` (sem alterar chaves internas de anatomia).

* **Prefixos de slot (`DescriptionPrefix`):** forma curta na tela de Equipamento — `Worn on` → **No / Na / Nos / Nas** (*Nas Costas*, *Nas Mãos*, *Nos Pés*, *Nas Pinças Superiores*, *Nas Pernas Dianteiras*); `Worn across` → **Sobre o / a / os / as** (*Sobre a Largura*); `Worn as` → **Como** (*Como Revestimento*); `Worn about` → **No / Na / Nos / Nas** (*No Chassi*).
* **Lateralidade (posposta em PT com concordância):** `Left / Right` **esquerdo / direito** | `Upper / Lower` **superior / inferior** | `Fore / Mid / Hind` **dianteiro / médio / traseiro** (`Mid-Fore / Mid-Hind` **médio-dianteiro / médio-traseiro**) | `Inner / Outer` **interno / externo** | `Inside / Outside` **de dentro / de fora**. Ordem: substantivo + dianteiro/médio/traseiro + superior/inferior + interno/externo + de dentro/de fora + esquerdo/direito.
* **Tipos base:** `Body` **Corpo** (M) | `Head` **Cabeça** (F) | `Face` **Rosto** (M) | `Back` **Costas** (FP) | `Arm` **Braço** (M) | `Hand / Hands` **Mão / Mãos** (F/FP) | `Foot / Feet` **Pé / Pés** (M/MP) | `Leg / Legs` **Perna / Pernas** (F/FP) | `Floating Nearby` **Flutuando por Perto** (M) | `Thrown Weapon` **Arma de Arremesso** (F) | `Missile Weapon` **Arma à Distância** (F) | `Fungal Outcrop / Icy Outcrop` **Afloramento Fúngico / Glacial** (M) | `Fin` **Barbatana** (F) | `Root System` (`Roots`) **Sistema Radicular** (M) / `roots` **raízes** (FP) | `Tail` **Cauda** (F) | `Tread` **Esteira** (F) | `Ammo` **Munição** (F) | `Peduncle` **Pedúnculo** (M).
* **Variantes botânicas, biológicas e mecânicas:** `Pincer` **Pinça** (F) | `Pinnule` **Pínula** (F) | `Frond` **Fronde** (F) | `Bine` **Sarmento** (M) | `Cheliped` **Quelípode** (M) | `Hypha / Lateral Hyphae / Support Hyphae` **Hifa / Hifas Laterais / Hifas de Suporte** (F/FP) | `Taproot / Fine Root` **Raiz Principal / Raiz Fina** (F) | `Pseudopod` **Pseudópode** (M) | `Hardpoint / Middle Hardpoint` **Suporte de Arma / Suporte Central** (M) | `Servo-Claw` **Servogarra** (F) | `Robo-Arm / Robo-Hand` **Robobraço / Robomão** | `Grafted Mirror Arm` **Braço-Espelho Enxertado** (M) | `Quincunx` **Quincôncio** (M) | `Splat` **Mancha** (F) | `Hands-Face` **Rosto de Mãos** (M) | `Sensory Nodule / Bud / Bulb / Frill / Ganglion` **Nódulo / Botão / Bulbo / Babado / Gânglio Sensorial** (M) | `Tactile Pad` **Almofada Tátil** (F) | `Oral Arm` **Braço Oral** (M) | `Muscular Foot` **Pé Muscular** (M).
* **Mobília viva / objetos animados:** `Top / Side / Bottom Rail` **Travessa Superior / Lateral / Inferior** (F) | `Rockers` **Balanços** (MP) | `Undercarriage` **Chassi Inferior** (M) | `Hinge` **Dobradiça** (F) | `Knocker` **Aldrava** (F) | `Easel` **Cavalete** (M) | `Drawer / Shelf` **Gaveta / Prateleira** (F) | `Pillow / Pillowcase` **Travesseiro / Fronha** | `Tablecloth / Blanket` **Toalha de Mesa / Cobertor** | `Molding` **Moldura** (F) | `Mulch` **Cobertura Morta** (F).
* **Membros decepados (`Body.Dismember`):** `<membro em minúsculas> de <criatura>` (ex.: *pé traseiro esquerdo de crocodilo*, *mão esquerda de Mehmet*), com `PTBR_Gender` e `OverrideIArticle` concordando com o gênero do membro em português.
