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
