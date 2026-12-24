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
| **Dram (of fresh water)** | **Dracma (de água fresca)** *(M: um dracma)* | Unidade de medida líquida e moeda de troca. |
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
  * `Mutated Ape` (**Símio Mutante**), `Mutated Bear` (**Urso Mutante**), `Mutated Beetle` (**Besouro Mutante**), `Mutated Bird` (**Ave Mutante**), `Mutated Cat` (**Gato Mutante**), `Mutated Chameleon` (**Camaleão Mutante**), `Mutated Crab` (**Caranguejo Mutante**), `Mutated Dog` (**Cão Mutante**), `Mutated Equine` (**Equino Mutante**), `Mutated Frog` (**Sapo Mutante**), `Mutated Spider` (**Aranha Mutante**).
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
* **Diaspora:** `Muzzle` **Focinho** | `Fangs` **Presas** (habilidade `Envenom` **Envenenar**) | `Broad Paws / Fists` **Patas / Punhos Largos** | `Giant Claw` **Pinça Gigante** | `Hooves` **Cascos** | `Prehensile Tail` **Cauda Preênsil** | `Cloning` **Clonagem** | `Explosive Berries` **Bagas Explosivas** | `Intoxicating Fragrance` **Fragrância Inebriante** | `Seed Spitter` **Cuspidor de Sementes** | `Digestive Juices` **Sucos Digestivos**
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

## 6. Pronomes, Artigos e Gêneros (atualizado 2026-12-17 após consulta à comunidade NB)

Referência principal: **Guia para Linguagem Neutra (PT-BR) de Ophelia Cassiano** (**Sistema Elu**), alinhado ao feedback da consulta com pessoas não binárias (ver `docs/PARECER_PRONOMES_E_LINGUAGEM_NEUTRA.md`). Nos menus e na documentação, adotamos o formato português **`artigo / pronome / final`** (em vez de `ele/dele`, calcado no inglês `he/him`).

| Original (EN) | Quem usa | Conjunto PT-BR (`artigo / pronome / final`) | Contrações (`de` / `em`) | Reflexivo |
| :--- | :--- | :--- | :--- | :--- |
| you | jogador (singular / plural) | **você** (ou **vocês** quando `plural/player`) | — | si mesmo(a/e/i/es) |
| he / she | NPCs masculinos e femininos, hindren | **o / ele / o**, **a / ela / a** | dele / nele, dela / nela | si mesmo / si mesma |
| they (singular, *nonspecific*) | NPCs não binários (`não especificade`) | **ê / elu / e** | delu / nelu | si mesme |
| they (*hartind*) | 3º gênero dos hindren | **ê / elu / e** | delu / nelu | si mesme |
| ey / em / eir (*elverson*) | elversons | **ê / ile / e** | dile / nile | si mesme |
| it / its (*neuterperson*) | pessoas/seres sencientes que usam *it/its* (`neutro pessoal`) | **i / ilo / i** | dilo / nilo | si mesmi |
| it (*neuter*) | coisas, robôs sem gênero, animais | **o/a / ele/ela conforme o gênero da palavra** | dele/dela / nele/nela | si mesmo / si mesma |
| they (plural, *plural/collective*) | grupos e coletivos neutros | **ês / elus / es** | delus / nelus | si mesmes |
| males / females | grupos masculinos e femininos | **os / eles / os**, **as / elas / as** | deles/neles, delas/nelas | si mesmos / si mesmas |
| sie / hir | neopronome (criação de personagem) | **le / elu / e** | delu / nelu | si mesme |
| xe / xem / xyr | neopronome (Asphodel, Sixshrew, jogador) | **ê / ilu / e** | dilu / nilu | si mesme |
| ze / zir | neopronome (criação de personagem; `el/del` removido) | **ê / ile / e** | dile / nile | si mesme |
| qe / qem / qyr e **gerados** | Ehalcodon e NPCs com pronome sorteado ("generate") | **ê / elu / e** | delu / nelu | si mesme |
| He / Him / His (divino) | Oboroqoru | **o / Ele / o** (sempre com maiúscula) | Dele / Nele | Si Mesmo |

* **Possessivos vs. contrações (rigor gramatical):** em português, `dele/dela/delu/dile/dilu/dilo/deles/delas/delus` e `nele/nela/nelu/nile/nilu/nilo/neles/nelas/nelus` são **contrações** (`de`/`em` + pronome pessoal), **não** pronomes possessivos — embora as contrações com `de` assumam função de posse/referência quando evitam ambiguidade. Os possessivos propriamente ditos (`seu/sua`, `meu/minha`, `teu/tua`) concordam com o **referente** (*"sua espada"*, *"seu escudo"*); diante de substantivos/termos neutros em `-e`, usar **`sue / sues`**, **`minhe / minhes`** e **`tue / tues`** (ex.: *"sue água-irmane"*, *"minhe amigue"*); para `i/ilo/i`, **`sui`**.
* **Artigos e contrações com `ê/ês` e `i/is`:** o artigo de uma pessoa ou criatura **segue os pronomes**, não o gênero. Quando a frase em português fluir naturalmente sem artigo, preferir a omissão; quando necessário:
  * Neutro (`ê/elu/e`, `ê/ile/e`, `ê/ilu/e`, `ês/elus/es`): definido **`ê / ês`** (com circunflexo para distinguir da conjunção *e* e auxiliar leitura), indefinido **`ume / umes`**. Contrações (Ophelia Cassiano): `de + ê → de`, `de + ês → des`, `em + ê → ne`, `em + ês → nes`, `por + ê → pele`, `por + ês → peles`, `a + ê → ae`, `a + ês → aes`.
  * Conjunto `i/ilo/i` (*neuterperson*): definido **`i / is`**, indefinido **`umi / umis`**. Contrações (sensíveis a maiúsculas para não afetar algarismo romano `I`): `di/dis`, `ni/nis`, `peli/pelis`, `ai/ais`.
  * Demonstrativos neutros: `estu / estus`, `aquelu / aquelus` (e contrações `destu`, `dessu`, `daquelu`, `nestu`, `nessu`, `naquelu`); para `i/ilo/i`, `isto` / `aquilo` (raiz neutra latina).
  * Implementado em `TranslatorPortuguese.GeneroPorPronomes`, `PortugueseGrammarHelper.MandatoryContractions` e `PortugueseTokenPatches.DemonstrativePatch`.
* **Regra de contornos neutros (Etapa 5+):** quando optarmos por uma reescrita neutra/invariável em vez da flexão em `-e` (ex.: *"Sem ferimentos"*, *"Você morreu"*), aplicar **para todos os gêneros** (`ele`, `ela`, `elu`, `ilo`), nunca apenas para esconder a neolinguagem de personagens não binários.
* **Terceiros gêneros no plural:** evitar o masculino genérico (`os`) ao referir-se diretamente a terceiros gêneros do lore — usar **`ês hartind` / `pessoas hartind`** e **`ês elverson`**.
* **Jogador plural (`plural/player`):** preservar **`vocês`** sempre que o motor suportar (inclusive em `PortugueseTokens.Sujeito`), respeitando personagens com identidade plural/coletiva/sistemas.
* **"They" padrão de criaturas sem gênero (decisão do usuário, 2026-12-11):** o jogo dá `nonspecific` (*they*) a toda criatura com cérebro sem gênero no blueprint (plantas como *jilted lover* e *seed-spitting vine*, alguns monstros). Em português esses casos seguem o **gênero da palavra** — artigo, pronome e concordância (*"a trepadeira"*, *"ela"*, *"estonteada"*). Continuam neutros (`ê/elu/e`): quem tem `Gender`/`RandomGender` no blueprint ou em propriedade, nome próprio, o jogador, clones e aldeões nomeados. Implementado em `PortugueseGender.NaoEspecificoPadrao`.
* **Termos de tratamento (`Genders.xml` / `PronounSets.xml`):** man/woman/person → homem/mulher/pessoa; boy/girl/child → menino/menina/criança; friend → amigo/amiga/amigue *(ilo: amigui)*; son/daughter/child → filho/filha/filhe *(ilo: filhi)*; brother/sister/sibling/"sib" → irmão/irmã/irmane *(ilo: irmani; pl. irmanes)*; father/mother/parent/progenitor → pai/mãe/progenitore *(ilo: progenitori; alternativas afetivas para falas íntimas se surgirem na Etapa 5: `nãe` / `nan`)*; hindren: faun → filhote, buck → gamo, "my doe" → minha corça; *hartind* mantido como nome do gênero.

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
  * `mopango` (pronomes *ey/em* → ê/ile/e, ume): papéis invariáveis (`auriga`, `tumbícola`, `vigia`, `peregrine`)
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

---

## 9. Campanha, Diálogos, Missões e Livros (Etapa 5)

### Lote 1 — Joppa, Missões, UI de Diálogo e Diário (aprovado pelo usuário, 2026-12-15)

* **Títulos das 28 missões (`Quests.xml`):**
  * *What's Eating the Watervine?* → **O Que Está Comendo a Vinha-d'água?**
  * *Fetch Argyve a Knickknack* / *Fetch Argyve Another Knickknack* → **Traga uma Quinquilharia para Argyve** / **Traga Outra Quinquilharia para Argyve** (`knickknack` = quinquilharia; `trinket` = bugiganga)
  * *Weirdwire Conduit... Eureka!* → **Conduto de Fio-Estranho... Eureca!** (`Weirdwire Conduit` = Conduto de Fio-Estranho)
  * *A Canticle for Barathrum* → **Um Cântico para Barathrum** | *A Signal in the Noise* → **Um Sinal no Ruído**
  * *O Glorious Shekhinah!* → **Ó Glorioso Shekhinah!** | *More Than a Willing Spirit* → **Mais que um Espírito Pronto**
  * *Decoding the Signal* → **Decodificando o Sinal** | *The Earl of Omonporch* → **O Conde de Omonporch**
  * *Grave Thoughts* → **Pensamentos Fúnebres** | *A Call to Arms* → **Chamado às Armas** | *The Assessment* → **O Balanço**
  * *Pax Klanq, I Presume?* → **Pax Klanq, Presumo?** | *Raising Indrix* → **Resgatando Indrix**
  * *Petals on the Wind* → **Pétalas ao Vento** | *Find Eskhind* → **Encontre Eskhind** | *Love and Fear* → **Amor e Medo** | *Kith and Kin* → **Laços e Linhagem** *(também categoria do Diário)*
  * *The Buried Watchers* → **Os Vigias Enterrados** | *Fraying Favorites* → **Favoritos em Desgaste** | *Tomb of the Eaters* → **Tumba dos Devoradores**
  * *Landing Pads* → **Campos de Pouso** | *Return to the Hydropon* → **Retorno ao Hidropon**
  * *If, Then, Else* → **Se, Então, Senão** (`-elseing` → **ritual do -senão**)
  * *The Golem* → **O Golem** (`Atzmus` e `Hamsa` mantidos) | *We Are Starfreight* → **Somos Carga Estelar**
  * *Reclamation* → **Retomada** (passo `Beast Slouching` → **A Besta se Arrasta**)
* **Vocabulário recorrente de diálogos, Joppa e Mecanimismo:**
  * `water-sib` (`=liquid=-=siblingTerm=`) → **`=liquid=-=siblingTerm=`** (*água-irmão / água-irmã / água-irmane*, *sangue-irmão*, *mel-irmane*, etc. — decisão do usuário, 2026-12-17)
  * `parasang` → **parasanga** (F) | `prickly-boons` → **dádivas-picada** *(gíria para injetores de tônico)* | `coldcaps` → **chapéus-gelados** *(gíria para cogumelo-geada)*
  * `waterhand` → **mão-d'água** | `yonderling` → **gente-de-acolá** | `waterfreak` → **esquisito-d'água** | `solder-nail` → **prego de solda** | `saltstrider` → **anda-sal** | `pipe milk` → **leite de cano**
  * Mecanimismo: `Sacred Joining` **União Sagrada** | `Edification` **Edificação** | `Our Radiant Mother` **Nossa Mãe Radiante** | `lightseeker` **buscador da luz** | `chrome guilt` **culpa do cromo** | `abrade / scuff` (ofensa moral) → **desgastar / arranhar**.
* **Etiquetas de interface de diálogo, Missões e Diário:**
  * `{{K|[Fim]}}`, `{{g|[iniciar troca]}}`, `{{g|[encerrar o ritual da água]}}`, `{{g|[entregar artefato]}}`, `{{W|[Construir Golem]}}`, `{{M|[vitória menor]}}`, `{{g|[Compartilhar segredos da vida de Resheph]}}`.
  * `Quest Giver:` → **Ofertante:** | `{{B|quest:}}` → **{{B|missão:}}** | `[tomb engraving]` → **[inscrição tumular]** | `Optional` → **Opcional** | `Ingredients:` / `Effects:` → **Ingredientes:** / **Efeitos:** | `Page X of Y` → **Página X de Y**.
* **Direção de voz de Joppa:**
  * **Ancião Irudad:** ritmo lento, meditativo, preservando `-mm` / `mmm` e frases poéticas cortadas.
  * **Mehmet e lavradores:** coloquial rural natural e leve, sem caricatura pesada.
  * **Guardiã Yrame:** seca, direta, gíria contida de fronteira (*"hem?"*, *"não tô aqui pra papo"*).
  * **Argyve:** artífice rabugento, teatral e verborrágico, misturando jargão técnico com broncas.
  * **Tam:** cortês, formal e sintaxe levemente exótica (*"Saudações a nós!"*).
  * **Nima Ruda:** calma, direta e prática.
  * **Convertidos / Pregadores mecanimistas:** tom fervoroso e litúrgico, mantendo metáforas de metalurgia e cromo.

### Lote 2 — Palafita dos Seis Dias, Mercadores e Ermos (aprovado pelo usuário, 2026-12-16)

* **Termos da Palafita, Mercadores e Tribos:**
  * `stiltseekers` **buscadores da Palafita** | `chrome stewards` **zeladores do cromo** | `eremites / scriptorium` **eremitas / scriptorium** | `Live and learn` **Viva e aprenda** *(Sheba Hagadias)*
  * `Kitchen Heptagon` **Heptágono da Cozinha** | `beejuice` **suco de abelha** | `slugspitters` **cospe-balas** | `hand-coats` **casacos-de-mão** | `vittle(s)` **mantimentos** | `Aristocrat` **Aristocrata**
  * `lack-salt` **sem-sal** | `red-and-white` **vermelho-e-branco** *(Issachari)*
  * `tallfolk / broadfinger / lonelyfolk` **gente-alta / dedo-largo / gente-só** | `Be sodder-handed` **Tenha mãos de solda** | `Godhed / planish` **Deidade / polir** | `Sower's eye pass over you` **Que o olho do Semeador passe longe de você**
  * `mangoat` **homem-bode** | `not-bear` **não-urso** | `scuttlefriend` **amigo-de-pinças** | `aqua=formalAddressTerm=` **aqua=formalAddressTerm=** | `nonsense bird` **ave do disparate** | `heterotroph / metazoon` **heterótrofo / metazoário**
  * Ditado dos vinhateiros (alinhado com Etapa 3): *"Uma rosa é bela, mas cinco são a morte."*
* **Trocadilhos e onomatopeias:**
  * Tripeiro (`gutsmonger`): *becoming* → **ascendente / ascendendo** (ecoando *Nicho da Ascensão*); *"Got guts?"* → **"Tem estômago? Ou tripas sobrando?"**.
  * Sapateiro (`shoemaker`): *'shoe' you around* → **dar uma 'sola' de atenção**; *ask 'a boot'* → **tirar alguma dúvida 'no salto'**.
  * Snapjaws: deformações de *"Viva e beba"* (`vivaebeba`, `vivabeba`, `bibabeba`, `viba beba`, `vibm beba... bibum beba!`).
  * Onomatopeias: `*CRÁÁ*`, `*QUÁÁ*`, `*méé*`, `*coaxa*`, `*beep boop*` mantido.
* **Direção de voz:** Guardiãs Esther (calmas, calorosas, feminino para a Palafita, despedida no plural *guardiãs*), Sheba Hagadias (erudita e bem-humorada), Tszappur (sereno e reverente), temperamentos distintos nos 22 mercadores e fazendeiros, tribos/criaturas com suas cadências próprias.

### Lote 3 — Portão do Pedrisco, Barathrumitas e Bethesda Susa (aprovado pelo usuário, 2026-12-16)

* **Termos do Portão do Pedrisco, Golem e Bethesda Susa:**
  * `Steward Otho` **Intendente Otho** | `meyvn` **meyvn** *(mantido)* | `Ereshkigal` **Ereshkigal** *(mantido, F)* | `cryobarrios` **criobairros**
  * `Quetzal!` **Quetzal!** *(mantido, inclusive adj. "tão quetzal!")* | `wavelathe` **torno de ondas** | `Teach` **Mestre** | `cub` *(Hortensa)* **filhote**
  * Álbuns de Jacobo & Sheba: **"Fiado no Tear Cósmico"** (*Spun on the Cosmic Loom*), **"Cromo Imaculado"** (*Immaculate Chrome*), **"De Fora para Dentro"** (*Outside In*)
  * `herefriend, my nowfriend` *(Shem -1)* **amigo-do-aqui, meu amigo-do-agora** | `bone babka` *(Dardi)* **babka de osso** | `imago / peel` *(Barathrum)* **imago / descascar**
  * Componentes de *O Golem*: `body` **corpo**, `catalyst` **catalisador**, `atzmus` **atzmus**, `armament` **armamento**, `incantation` **encantamento**, `hamsa` **hamsa**, `ascension power source` **fonte de energia de ascensão**
* **Trocadilhos:** Q Girl `Shakesprig` → **Shakesbroto**; Neek `'jidding'` → **'brinqueando'**, *not mush room* → **não há muito es-poro**, `RECTANGLE HAIR!` → **CABELO RETÂNGULO!**.
* **Direção de voz e pronomes:** Barathrum (sábio, melancólico, grandioso e poético), Otho (formal, metódico e leal), Q Girl (energética e veloz), Hortensa (matriarca calorosa), Sparafucile (mudo, só `{{emote|...}}` e desenhos), Iseppa (sonhadora e provocadora), Dardi (chef-cientista apaixonado), Aloysius (ranzinza e hiperprotetor), Jacobo (erudito e musical), Shem -1 (inocente e filosófico, `elu/delu`), Neek (caótico, tagarela, quebrando a 4ª parede, `elu/delu`), Mafeo (teatral e espirituoso), Alquimista de Susa (minimalista, `elu/delu`), Asphodel (`ilu/dilu`).

### Lote 4 — Bey Lah e *Laços e Linhagem* (*Kith and Kin*, aprovado pelo usuário, 2026-12-16)

* **Termos culturais dos Hindren e de Bey Lah:**
  * `Hindriarch` **Hindriarca** (*Hindriarca Keh / Esk*) | `Grand-Doe` **Grã-Corça** | `kendren` **kendren** *(mantido)* | `Kindrish` **Kindrish** *(mantido)* | `Ayvah!` **Ayvah!** *(mantido)* | `handspan` **palmo** | `auntie Eskhind` **tia Eskhind** | `grandhind` **avó-corça** *(avó de Angohind)*
* **Trocadilhos botânico-literários (Angohind) e Poesia:**
  * `Willow Shakesprig` **Salgueiro Shakesbroto** (`Shakespriggan sonnet` **soneto shakesbrotiano**) | `Great Plant Detective, Hemlock Cones` **Grande Detetive Vegetal, Cicuta Cones** (`Professor Cones` **Professor Cones**) | `tragedy of Gimlet` **tragédia de Gimlet**.
  * **Soneto dinâmico (`EskhindSonnetBook`):** esquema `ABAB CDCD EFEF GG`, rimando cada par sorteável (`a1/a2`, `b1/b2`, ..., `g1/g2`) para que toda combinação gerada no jogo rime naturalmente em PT-BR. Citações do Professor Cones nos diálogos de Angohind em **dísticos rimados**.
* **Direção de voz e pronomes:** Hindriarca Keh (*ela*, altiva e autoritária), Guardiã Neelahind (*ela*, angustiada entre dever e afeto), Eskhind (*ela*, orgulhosa e apaixonada), Meyehind / Isahind / Liihart (*ela*; Liihart lacônica, preservando o subtexto da transição), Kesehind (*ele*, brusco e barulhento), Lulihart (*hartind* → **`elu/delu`**, poético e melancólico), Angohind (*ele*, estudioso empolgado), faundren curiosos e batedores vigilantes.

### Lote 5 — Kyakukya, Omonporch, Ezra e Terra Franca de Yd (aprovado pelo usuário, 2026-12-21)

* **Termos, títulos e expressões:**
  * `Moon and Sun` **Lua e Sol** *(saudação do Recife de Paládio / Yd / Hidropon)* | `Spindlegrounds` **Arraial do Fuso** | `Star-Tree / Blue Mother / Gjaus` **Árvore-Estrela / Mãe Azul / Gjaus** *(Haddas)* | `First Council of Omonporch` **Primeiro Concílio de Omonporch** | `Maqqom Yd` **Maqqom Yd** *(mantido, "o Lugar fora de Si Mesmo")*.
  * `Earl of Omonporch` **Conde de Omonporch** (`earldom` **condado**; `viceroy` **vice-regente**; `asphodelyte` **asfodelita**) | `Tinker-nuns` **freiras-artífices** | `Rebekah the Exile` **Rebekah, a Exilada** | `Zothom the Penitent` **Zothom, o Penitente** | `credo` *(mopango)* **credo** | `Covenate` **Covenato**.
  * `musa` **musa** *(bananas locais; `banana ranchers` **criadores de banana**, `musa-herders` **pastores de musa**)* | `mulled mushroom cider` **sidra quente de cogumelo** | `gentleplant` *(Yurl)* **planta de fino trato** | `glow-hats` *(Goek → slynth)* **chapéus-luzentes** | `lilypad friends` **amigos vitórias-régias** | `seedling` *(Haddas)* **muda** | `prickles` *(Pax Klanq → Barathrum)* **espinhoso** (`Purple prickles` **espinhoso roxo**) | `jalopy` *(Klanq)* **calhambeque** | `Creature` *(o Golem)* **Criatura**.
* **Trocadilhos, dialetos e cantigas:**
  * **Geeub:** trocadilho `Founder` (*fundadora / afundar*) → *"'Fundadora' é a questão. 'Afundar' é fazer água, não é? Romper o casco e ir a pique."*
  * **Sixshrew:** `"Living the dreen"` → **"Vivendo o sanho"**.
  * **Tillifergaewicz ("Tilli"):** `"Tilli will do, but what will Tilli do... for you?"` → **"Tilli serve, mas o que Tilli pode servir... para você?"**; `"made do"` → **"dei um jeito"**.
  * **Pax Klanq:** fala telegráfica em 3ª pessoa sem artigos (*"Klanq sopra em você?"*, *"Klanq distribui! Não dá pra matar Klanq de um jeito que importe."*).
  * **Goek:** usa **`rrk`** como pronome (*"rrk vem à Yd..."*, *"rrk mesmo"*), *"seguro e livre como fumaça de lenha"*, *"Ajuda alegre!"*.
  * **Krka:** fala quebrada fofa com itens do Glossário (*"Vardy!"*, *"Géntil?"*, *"Bot'cária!"*, *"Cura-frida, a-tadúra. Pau-buxa, gume-geada, jetor!"*).
  * **Bep:** tudo em **minúsculas** sem maiúscula inicial (*"bep vê bugiganga?"*, *"varrrdym"*, *"rrcuito estala"*).
  * **Muitos Olhos (`Many Eyes`):** **CAIXA ALTA** em português arcaizante/corrompido (*`NON MOLOCH`*, *`MAQQOM YD`*, *`GALGALLIM`*, *`STEL-CRISTAL`*).
  * **Criadores de banana (`BananaRancher`):** cantigas de trabalho adaptadas com ritmo e rima (*"Ei, ô-lá..."*).
* **Direção de voz e pronomes (alinhados à §6 — Sistema Elu):**
  * **Kyakukya:** Prefeito Nuntu (*ele*, filósofo caloroso e prolixo), Guardião Indrix (*ele*, solene e explosivo), Canto-de-Corvo (*`ê/elu/e`*, místico e críptico), Yurl (*`ê/elu/e`*, sarcástico e seco; chama Asphodel por **`ilu/dilu`**), Sidreire Erah (*`ê/elu/e`*, melancólico e lacônico, `"a-ye?"` → `"né?"`).
  * **Omonporch & Ezra:** Conde Asphodel (*`ê/ilu/e`*, pomposo e teatral), Prefeite Haddas (*`ê/elu/e`*, ancestral milenar com `"HA....... HA HA HA."`), Sixshrew (*`ê/ilu/e`*, passivo-agressivo e rabugento), 1-FF (só `{{emote|...}}`), Yla Haj (*ela*, seca e filosófica), Zothom (*ele*, contrito; refere-se a mopango/Vivira como **`ê/ile/e`**).
  * **Terra Franca de Yd & Hidropon:** Goek (*ele*, otimista), Mak (*ele*, ranzinza e mordaz), Geeub (*ela*, irônica, plural majestático `"nós"` + `"Hoh hoh hoh"`), Krka (*ela*, tímida), Bep (*ele*, caótico), Guardiane Une (*`ê/elu/e`*, enigmátique, cortês e sombrie), Tilli (*ela*, empolgada), Rokhas (*ele*, caipira seco, `"Ayuh."` → `"Uhum."`), Thah (estudioso e hesitante com `"ah,"`) + Slynth (recém-sencientes, frases curtas).

### Lote 6 — Tumba dos Devoradores, Mopango, Chavvah e Escadaria da Lua (aprovado pelo usuário, 2026-12-21)

* **Mopango e os Quatro Filhos:**
  * **Registro:** 2ª pessoa clássica (`tu` no singular / `vós` no plural) dentro de `=ifplayerplural:<vós>:<tu>=`, com léxico sóbrio, arcaizante e legível.
  * **Pronomes e neutralização (decisão do usuário, 2026-12-21):** todos os mopango e Vivira usam **`ê / ile / e`** (`dile`, `nile`, `si mesme`), evitando masculino genérico ao falar de si e de outres mopango (*`ês mopango`*, *`outres`*). Na fala metalinguística de Agyra (`Agyra.AgyraGender`): *"...em ile mesme."* → *"Ile mesme?"* → **"Sim. Ê, ile, dile, nile, si mesme. É assim que chamamos a nós e umes aes outres."**
  * **Termos da Tumba:** `Folk Catacombs` **Catacumbas do Povo** | `Crematory and Columbarium` **Crematório e Columbário** | `Two Crypts` **Duas Criptas** | `Six Tombs of Qud's Sultans` **Seis Tumbas dos Sultões de Qud** | `Mark of Death` **Marca da Morte** | `repulsive device` **dispositivo repulsivo** | `coterie` **círculo** | `By Her Light` **Pela Luz Dela** *(Kasafescência)* | `k-Goninon` mantido (`gelatinous cupola` **cúpula gelatinosa**) | Quatro Filhos (`Nacham`, `Dagasha`, `Va'am`, `Kah`) tratados sem gênero fixo.
  * **Credos:** *"Somente a malícia mancha a santidade do perguntar."* (Agyra) | *"A forma não precisa seguir a função."* (Vivira) | *"Se o Giro te engolir, canta até o fim."* (Lebah) | *"O sofrimento procria em águas paradas."* (Doyoba) | *"Aquieta-te e sabe."* (Dadogom) | *"Reconciliação sem entendimento é cataplasma de sal."* (Gyamyo) | *"Qualquer ume pode golpear um dorminhoco uma vez."* (Yona).
* **Brightsheol e Biógrafo Imperial:**
  * **Rainwater Shomer** (*`ê/elu/e`*): português litúrgico cadenciado em versos com `tu` e inversões poéticas leves; mantidos `Saad`, `Salum`, `shomrim`, `Gjaus`, `Serafim`, `Brightsheol`; `Thick World` → **Mundo Espesso**.
  * **Herododicus (`ImperialBiographer`):** neurótico e hesitante (`.....oh... oh?`), `Moloch` mantido, `House of the Coiled Lamb` **Casa do Cordeiro Enrodilhado** (`galopam na Casa`), `ptychoscan` **pticovarredura**, `decretum of Sagittar` **decreto de Sagittar**, `forever braid of life` **trança eterna da vida**, `Garden Behind the High Gate` **Jardim Atrás do Alto Portão**.
* **Chavvah, os Sinos, Tau e Santalalotze:**
  * **Metafísica:** `Chavvah, the Tree of Life` **Chavvah, a Árvore da Vida** | `dyvvrach` / `keter` / `sefirots` mantidos | `Taproot` **Raiz Principal** | `Soft` **Macio** (`softthing` **ser-macio**) | `Twofirm` **Bifirme** | `-then / -else` **`-então` / `-senão`** (`-elser` **agente do -senão**, `Elsefolder` **dobradore do -senão**, `Elseing hand` **mão do -senão**) | `chimeling` **sino-rebento** | `Gyredream` **Girosonho** | `starclimb` **escalada estelar** | `transit-psyche / transit-body` **psique / corpo de trânsito** | `verve frequency` **frequência de verve** | `One-selves` **Eus-únicos** | `glowfolk` **povo-luzente** | `kriah / Shiva` mantidos.
  * **Vozes e pronomes (§6):** Dyvvrach/Chavvah (solene e polifônico), Miryam (*ela*, enlutada), Tzedech (*`ê/elu/e`*, inflamade e imperativo), Tikva (*`i / ilo / i`*, fala de si em 3ª pessoa com **`ilo`**), `_` / Dreamer (*`i / ilo / i`*, apenas visões em `{{emote|...}}`), Sal-Grosso (`Thicksalt`, *ele*, compostos táteis: `pisa-macio`, `casca-fria/quente`, `todo-rumo`, `toda-forma`, `sem-toque/com-toque`, `palavra-tijolo`, `vista-salva`, `sal-lágrima`), Tammuz (*`ê/elu/e`*, gaguejante), Tau (*ela*, **Tau-Não-Mais** / **Tau Errante**, `", sim?"`, `escala-raízes`, `matéria-corpo`, `porto-mente`), Companheiro de Tau (*utensílio*, `apaga-estrelas`, `rizoma do destino`, `variedade-deus`), Santalalotze / Sant (*`ê/ilu/e`*, disperso, `haustório`, `matéria-vida`).
* **Espectros do Giro (`GyreWight*`):** tom extático, profético e macabro (`terafins`, `banho estelar`, `Mente Aterrada / Mente nas Alturas`, `Cabeça-de-Peixe`, `leite de cano`).

### Lote 7 — Fim de Jogo (`HiddenConversations` + Evangelhos de Resheph, aprovado pelo usuário, 2026-12-21)

* **Resheph e Hologramas:**
  * **Voz de Resheph:** **CAIXA ALTA** solene e arcaizante em 2ª pessoa (`tu`), preservando o contraste entre frieza de arconte e a *"voz dissidente"* comovida (`LIVE AND QUAFF.` → **`VIVA E SORVA.`**). **`*READOUT*`** mantido intacto em `Resheph` e `ArchonHologram` (`PostProcessors.cs`).
  * **Cosmologia:** `Great Siach` **Grande Siach** | `Northern Sheva` **Sheva do Norte** | `Coven` **Coven** *(≠ `Covenate` = Covenato)* | `World-Archon / Seraph Caste` **Arconte-Mundo / Casta dos Serafins** | `world-child` **cria do mundo** | `egregore / one-wise` **egrégora / ser-uno** | `Automata Sophia` / `Gemara Sophia` mantidos (`hermenêutica da Gemara`) | `THE {{R|EXIT}}` **`A {{R|SAÍDA}}`** | `72-Fold Peace` **Paz das 72 Dobras** | `Computed Will` **Vontade Computada** | `Folk Clock` **Relógio do Povo** | `Great Machine Across the Light of God` **Grande Máquina Através da Luz de Deus** | `noosphere / nootropic currents` **noosfera / correntes nootrópicas** | `prior field` **campo anterior** | `sidereal eon` **éon sideral** | `peripoliticon / periapsis` **peripolíticon / periapse** | `telic currents` **correntes télicas** | `earth-wise marshalling` **reagrupamento rumo-terra** | `tillage of the noosphere` **lavra da noosfera** | `mythomold` **mitomolde** | `Ninhursag` / `Tzevaot` / `Mirach` mantidos (`High Eridanus` **Alto Erídano**) | `sun-chill / sun-warmth of a Covenless / Coven be-ing` **frio solar de um ser-sem-Coven / calor solar de um ser-em-Coven**.
  * **Hologramas:** `BarathrumHologram` (confuso tomando coerência); `RebekahHologram` (`cristal-irmanes`, `Avalon`, `Rei da Lua`).
* **Iônico Falado (`SpokenIonic`):** `{{zetachrome|Iônico Falado Pelo Coração de Covalência}}`; voz alienígena calorosa e sintaxe deslocada (`meus adornos falam`, `um fio para você`, `povo do Códice`, `poder interestatal`, `{{M|Templo da Orquídea-Estelar}}`, `cavaleiros de cauda`, `minha esteira é pequena`).
* **A Coda (1.000 anos depois — `Fool`, `InheritorGodling`, `PartialGodling`):**
  * **Bobo do Giro (`Fool`):** versos curtos e musicais de jogral macabro (`tra la`; final das geleias: *"Blup, blorp. (Prossiga.)"* / *"Glub. (Devo recusar.)"*).
  * **Semideuses (`InheritorGodling`, `PartialGodling`):** crônica épica milenar (`Hie, pather` **Salve, caminhante**; `liquid mind` **mente líquida**; `nowaday` **hoje-em-dia**; `hollowers` **esvaziadores**).
  * **Termos da Coda:** `Reshephate` **Reshefato** | `Limen / Knights Liminal` **Límen / Cavaleiros Liminares** | `Freeholds / Freeholders` **Terras Francas / Moradores das Terras Francas** | `Quetzal Council` **Conselho Quetzal** | `Nervous Ones` **Seres Nervosos** | `Spirechild / Nephiling / Deep Progeny / Spawn of Nephil` **Filho-do-Fuso / Nefalinho / Progênie das Profundezas / Cria de Nefal** | `moss piglet` **porquinho-do-musgo**.
  * **Gênero de `=name=` na Coda:** construções neutras e **`ê/elu/e`** (`delu`, `elu`) conforme §6.
* **Evangelhos de Resheph e Retomada:** eras `=year= BR` → **`=year= AR`** *(Antes de Resheph)* e `=year= AR` → **`=year= DR`** *(Depois de Resheph)*; `Ghost-in-Cerulean` **Fantasma em Cerúleo**; `the Coiled Lamb of Baetyls` **o Cordeiro Enrodilhado dos Bétilos**.

### Lote 8 — Livros Parte 1 (Campanha, Tratados, Ciência & Miscelânea — aprovado pelo usuário, 2026-12-21)

* **Títulos novos (além dos já fechados na Etapa 3 em `Items.Artefatos.xml`):** `Song of the Sky-Bear` **Canção do Urso-Celeste** | `A Tale of Love in Bey Lah` **Um Conto de Amor em Bey Lah** | `A Tale of Fear in Bey Lah` **Um Conto de Medo em Bey Lah**.
* **Termos médicos, científicos e de lore:**
  * `Corpus Choliys`: `ironshank` **perna-de-ferro** | `monochrome` **monocromia** | `Moon King Fever` **Febre do Rei da Lua** | `glotrot` **língua-podre** | `Flaming Ick` **Eca Flamejante** *(preservar tokens `=IS1=`, `=MC1=`, `=GR1=`, `=GR2=`, `=GR3=`, `=FCL=`, `=FCC=`)*.
  * `DarkCalculus`: `Long Before` **Longo Antes** | `penumbra calculus` **cálculo da penumbra** | `Cupola` **Cúpula** | `spacefolder Ptoh` **dobrador do espaço Ptoh** | `pointed regularism / abyssalism` **regularismo pontual / abissalismo**.
  * **Ensaios de Q Girl:** preservar **quetzal!**, `Red Sky` **Céu Vermelho**, `Ipsis` e `Ut yara Ux` mantidos, `morphoscope` **morfoscópio**.
  * `AlchemistMutterings`: `Qo-Caco condensates` **condensados de Qo-Caco**, `Loopfluids` **fluidos-laço**, `String-net liquids` **líquidos de rede-de-cordas**.
  * `CyberIntro`: `cybernetics learning nook` **nicho de aprendizado cibernético**, `credit wedge` **cunha de crédito**, `Aristocrat` **Aristocrata**, `Grand Unification` **Grande Unificação**.
  * `Sheaf1` / `AphorismsAboutBirds` / `MimicandMadpole` / `Bey Lah`: `togs` **togs** *(mantido)* | `Ol' Uri` **Velho Uri** | `tongueless kagu` **cagu sem língua** | `musker` **castor-almiscarado** | `Wine Cypresses` **Ciprestes-de-Vinho** | `Heartsmith` **Forja-Corações** *(neutro; `=name=` em `ê/elu/e`)* | `Way Back Then and Back Then` **Antigamente de Tudo e Antigamente** | `corpse copse` **bosque-cadáver**.
* **Poemas e `EndCredits`:** `Skybear` em **dísticos rimados (AABB...)** épico-arcaizantes; `Sonnet` em soneto rimado **ABAB CDCD EFEF GG** coerente com o Lote 4; `ModuloMoonStair` em verso livre filosófico-matemático (`promessa abeliana`, `compressão com perdas`, `Colossos pontuais`, `espaço nulo`, `Nadas`); `EndCredits` traduzindo apenas cabeçalhos e cargos, mantendo nomes próprios e recuos `~`/`~NBSP` intactos.

### Lote 9 — Livros Parte 2 (Lore Literário, Viagens & Crônicas — aprovado pelo usuário, 2026-12-21)

* **Títulos novos (além dos 13 já fechados na Etapa 3):** `Ruin of House Isner` **Ruína da Casa Isner** | `From "The Peerage of Qud and Genealogy of the Noble Families"` **De "O Pariato de Qud e Genealogia das Famílias Nobres"** | `The Black Glass` **O Vidro Negro** | `The Girl in the Sky` **A Menina no Céu** | `Va'am / Kah / Nacham / Dagasha Remembers` **Va'am / Kah / Nacham / Dagasha se Lembra** | `The Recitation of the Drowning of Eudoxia` **A Recitação do Afogamento de Eudóxia**.
* **Autores, datas e termos recorrentes:**
  * **Teixoarca Baccata (`Lives1`, `Across1–3`):** `Baccata Yewtarch` **Teixoarca Baccata** | datas `PP` (*Pre-Publication*) → **`AP`** *(Antes da Publicação)* | `The Scattered Age` **A Era Dispersa** | `True Folk` **Povo Verdadeiro** | `Eustace-Sutta` mantido (`eustace-suttano`) | prefácio de `Across1–3` idêntico nos 3 volumes.
  * **Kaylenn Concha-de-Areia (`FaunsoftheMeadow`, `MurmursPrayer`, `InMaqqomYd`):** `Kaylenn Sand-Shell` **Kaylenn Concha-de-Areia** *(ela)*, nota do editor do **Mosteiro do Ilustre Coração de Cromo** idêntica nos 3 livros | `Carthax the Athlete` **Carthax, o Atleta** | `Murmurs` **Murmúrios** *(preservar moldura ASCII em `MurmursPrayer`)*.
  * **Diário do Buscador (`Diary`):** preservar `=SEEKERENEMY=` | `Shore of Songs` **Costa das Canções** | `Pale Sea` **Mar Pálido** | `Black Stair` **Escadaria Negra** | `The Ides of Shwut Ux` **Os Idos de Shwut Ux**.
  * **Outros livros:** `Canticles3` (8 hinos litúrgicos, nomes `Ang`, `Beth`, `Ben-Charonium`, `Crestasia`, `Ignatium`, `Gedonai`, `Eshurium`, `Hebronze` mantidos); `CouncilAtGammaRock` (**566ª Assembleia dos Guardiões**, **Bancada Quetzal**); `TheRecitation` (**bruxas da Fornalha Lunar**, **Plano da Tristeza**, **Eudóxia**); `TheArtlessBeauty` (**feira de sucata em Taggamrod**, **Labirinto de Xisto**); `EtaandtheEarthling1` (**geonautas**, **povo-búzio**); memórias dos Quatro Filhos em 1ª pessoa alinhadas ao Lote 6.

### Lote 10 — Manual, Tutorial e DLC *Pets of Harvest Dawn* (aprovado pelo usuário, 2026-12-21)

* **Manual (`Base/Manual.xml`, raiz `<help>`):** `Quickstart` **Guia Rápido** | `Attributes` **Atributos** | `Skills` **Perícias** | `Mutations and Defects` **Mutações e Defeitos** | `Artifacts` **Artefatos** | `Tonics` **Tônicos** | `Weapons and Armor` **Armas e Armaduras** | `Combat` **Combate** | `Saving Throws` **Testes de Resistência** | `Action Costs` **Custos de Ação** | `Credits` **Créditos** *(cargos/seções em PT-BR; nomes intactos)* | `Open Source Licenses` **Licenças de Código Aberto** *(cabeçalhos localizados; texto jurídico MIT preservado em inglês)*. Preservar todos os atalhos `~Cmd...` e condicionais `{{?KB|...}}` / `{{?Gamepad|...}}`.
* **Tutorial (`Base/TutorialStaging.xml` + `Base/Strings.Tutorial.xml`):** `clockwork beetle and pariah to its people` → **besouro mecânico e pária de seu povo**; modos de jogo **Clássico**, **Interpretação** e **Errante**.
* **DLC *Pets of Harvest Dawn* — Livros de história (`DLC_PetsPack1/Books.xml`):**
  * `I Love You` **Eu Te Amo** *(E-Ros)* | `The Juice Is Inside` **O Suco Está Lá Dentro** *(Ebenshabat)* | `Nenuphars` **Nenúfares** *(um / outro, rimado)* | `The Semiotics of Furniture` **A Semiótica da Mobília** *(Ercolano)* | `Espers, Starapples, and Honey` **Espers, Maçãs-Estrela e Mel** *(Esbear)* | `Feeling Vine` **Novo em Folha** *(Frondzie)* | `The Owls Are Not What They Seem` **As Corujas Não São o Que Parecem** *(Lusco-Fusco, rimado)* | `Apology Letter` **Carta de Desculpas** *(Herman)* | `Courage and Sense` **Coragem e Bom Senso** *(Hylaeus)* | `An Important Fish` **Um Peixe Importante** *(peixe importante)* | `Iopinax the Younger` **Iopinax, o Jovem** *(Iopinax)* | `An Uplifting Substitution` **Uma Substituição Elevadora** *(Lorent Epsome)* | `The Treachery of Frogs` **A Traição das Rãs** *(Lyy)* | `Good Things Don't Last` **Tudo Que É Bom Dura Pouco** *(Abre-Homens, F)* | `Ballad of Fleshy` **Balada do Carnudo** *(Moldfella; `Fleshy` = **Carnudo**)* | `For Want of a Lune-Up` **Por Falta de um Alunamento** *(NaN-N/A)* | `Promotional Materials` **Material Promocional** *(Snakelite)* | `Little Hoof` **Casquinho** *(Uthabatafah)*.
* **DLC *Pets of Harvest Dawn* — Direção de voz (`DLC_PetsPack1/Strings.Conversations.xml`):** alinhada aos nomes/gêneros de `DLC_PetsPack1/Objects.xml`; **E-Ros** e **Ebenshabat** em CAIXA ALTA; **Ercolano** zen (*O Intervalo é Periódico*); **Esbear** hesitante com pontuação quebrada; **Frondzie** com trocadilhos stand-up adaptados ao PT-BR; **Herman** com gorgolejos insistindo ser "um humano normal"; **Lorent Epsome** cortês em ciano com censuras vermelhas (*Honorário Binário*); **Moldfella** tratando o jogador como mascote (*Carnudo*, corrigindo no PT-BR o bug das 9 iniciais cortadas no XML original, mantendo o `ID` original intacto); **NaN-N/A** arcaico-medieval (`Saad`, `vós/vossa`, `doce Luna`, `arkhyvo corrompido`) alinhado ao Shomer do Lote 6; **Snakelite** em comercial retrô com travamentos (`É o Snakelite!`, `Revestimento Saf-T`, `Lente Saf-T`); tokens `=EitherOrWhisper=`, `=MARKOVSENTENCE|weirdify=` e `=MARKOVSENTENCE|fish=` preservados.

---

## 10. Procedural, Facções, Nomes e Lore (Etapa 6)

### Lote 1 — Facções, Segredos da Reputação, Bétilos Cintilantes e Remanescentes `2.0.213.26` (aprovado em 2026-12-22)

* **Facções Base (`Factions.xml`):**
  * `grazing hedonists` **hedonistas de pasto** | `winged mammals` **mamíferos alados** | `unshelled reptiles` **répteis sem casco** | `highly entropic beings` **seres altamente entrópicos** | `newly sentient beings` **seres recém-sencientes** | `mysterious strangers` **estranhos misteriosos** | `water barons` **barões da água**
  * `Merchants' Guild` **Guilda dos Mercadores** | `Farmers' Guild` **Guilda dos Lavradores** | `villagers of Joppa / Kyakukya / Ezra` **aldeões de Joppa / Kyakukya / Ezra** | `hindren of Bey Lah` **hindren de Bey Lah** | `denizens of the Yd Freehold` **habitantes da Terra Franca de Yd** | `dromad merchants` **mercadores dromad**
  * `swine` **suínos** | `oozes` **gosmas** | `succulents` **suculentas** | `urchins` **ouriços** | `domesticated` **domesticad{g:o:a:e}**
  * Postos Barathrumitas: `apprentice` **aprendiz** | `journeyfriend` **companheire de jornada** | `disciple` **discípulo** | `meyvn` **meyvn** *(mantido)*
  * Demais facções seguem §§2, 7 e 9 (`Templários de Putus`, `Consórcio de Phyta`, `Sociedade dos Guardiões`, `Culto do Cordeiro Enrodilhado`, `Filhas do Exílio`, `Filhos de Mamon`, `Mecanimistas`, `Barathrumitas`, `Buscadores da Senda sem Vista`, `espectros do Giro`, `Chavvah, a Árvore da Vida`, `tribo Naphtaali/Issachari`, `snapjaws`, `goatfolk`, `cragmensch`, `svardym`, `mopango`, `Girsh`).
  * **Artigos de facção:** tratados via `Core/CSharp/PortugueseFactionPatches.cs` (`o/a/os/as` conforme gênero/número real de cada facção com `FormatWithArticle="true"`, sem `"the "` em português).
* **Facções da Coda (`ChiliadFactions.xml`):**
  * `sludges` **lodos** | `soups` **caldos** | `jellies` **geleias** | `slimes` **limos** *(distinto de `Oozes` = gosmas)* | `gelatinous polyhedra` **poliedros gelatinosos**
  * `amoeba` **amebas** | `algae` **algas** | `cocci` **cocos** | `bacilli` **bacilos** | `spirilla` **espirilos** | `vibrios` **vibriões** | `spirochaetes` **espiroquetas** | `methanogens` **metanogênicos** | `thermoacidophiles` **termoacidófilos** | `halophiles` **halófilos**
  * `molds` **bolores** | `mushrooms` **cogumelos** | `rusts` **ferrugens** | `smuts` **carvões** | `mildews` **mofos** | `yeasts` **leveduras**
  * `splayed crystal-things that glint` **coisas-cristal abertas que reluzem** | `snailfolk` **povo-caracol** | `batfolk` **povo-morcego** | `walking ibes` **ibis andantes** | `elephantines` **elefantinos** | `foxen` **raposos** | `yanshufim` **yanshufim** *(mantido)* | `Grandchildren of Mamon` **Netos de Mamon**
* **Bétilos cintilantes (`SparkingBaetyls.xml` + `RandomAltarBaetyl`):**
  * **Direção de voz (decisão do usuário, 2026-12-22):** CAIXA ALTA solene/arcaica, **sem marcação de gênero** tanto para o bétilo quanto para o jogador (`MORTAL INSIGNIFICANTE!`, `MINHA FOME ESTÁ SACIADA, MORTAL. RETIRE-SE.`, `PROEZA APRIMORADA`, `PERÍCIA AGUÇADA`, `GRANDE RENOME`).
* **Remanescentes `2.0.213.26` e UI:**
  * `Spew` **Expelir** *(alinhado a `Strings.Etapa4.SemContexto.xml`)* | `Wrecking Charge` **Investida Demolidora** | `Envenom` **Envenenar** | `Equipment Sets` **Conjuntos de Equipamento** | `LibrarianGiveBook` **`{{g|[Doar Livros]}}`**.

### Lote 2 — Nomes, Títulos de Heróis e Dimensões (`Naming.xml`, aprovado em 2026-12-22)

* **Regra geral:** sílabas fonéticas alienígenas (`<prefixes>`, `<infixes>`, `<postfixes>`) mantidas intactas (nós omitidos em `Base/Naming.xml`). Apenas templates e valores de títulos/epítetos/clãs/locais são traduzidos.
* **Casamento exato (`Naming.xml` ↔ `Strings.Etapa6.NomesEHerois.xml`):**
  * **Babuínos:** `=rings=-ringed` **de =rings= anéis** | `King / Queen` **Rei / Rainha** | `Philanderer` **Galanteador** | `Riddler` **Enigmista** | `Hermit` **Eremita** | `Sophisticate` **Sofisticado** | `Demagogue` **Demagogo**
  * **Caranguejo-Rei Cego:** `many-legged` **de muitas patas** | `one-clawed` **de uma pinça** | `massive` **colossal** | `echoing` **ecoante** | `frenetic` **frenético** | `shell-cracked` **de casca rachada** | `Skuttler` **Correria** | `Ancient` **Ancião** | `Deepcrawler` **Rastejador das Profundezas** | `Goliath` **Golias** | `Lord` **Senhor** | `Patriarch` **Patriarca**
  * **Goatfolk e Clãs:** `Stargazer` **Contempla-Estrelas** | `Heartbiter` **Morde-Corações** | `Twicetalker` **Dupla-Fala** | `Souldrinker` **Bebe-Almas** | `Whitefinger` **Dedo-Branco** | `Clovenhorn` **Chifre-Fendido** | `Clan Hotur / Ibex / Sol / Whitetongue / Yr / Mnim` → **Clã Hotur / Íbex / Sol / Língua-Branca / Yr / Mnim**
  * **Snapjaw:** `fleet-footed` **de pés ligeiros** | `learned` **erudito** | `stalwart` **destemido** | `fearsome` **temível** | `nimble` **ágil** | `hulking` **corpulento** | `calloused` **calejado** | `Skullsplitter` **Parte-Crânios** | `Firesnarler` **Rosna-Fogo** | `Bear-baiter` **Atiça-Ursos** | `Tot-eater` **Papa-Crias** | `Gutspiller` **Entorna-Tripas** | `King` **Rei**
  * **Troll:** `frenetic` **frenético** | `everlasting` **eterno** | `bestial` **bestial** | `bloodthirsty` **sanguinário** | `rubberhide` **couro-de-borracha** | `two-headed` **de duas cabeças** | `twisted` **retorcido** | `Skull-collector` **Coleciona-Crânios** | `Heart-eater` **Come-Corações** | `Hunt-master` **Mestre de Caça** | `Man-eater` **Devorador de Homens** | `Caveking` **Rei das Cavernas**
* **Outros títulos e locais:** `Pipe Milker` **Ordenhador de Cano** | `Gyre-Twin` **Gêmeo do Giro** | `Deep` **Profundo** | `Gasbright` **Brilho-de-Gás** | `Bridesmaid of Qas / Qon` **Aia de Qas / Qon** | `Warmonger amongst the True` **Belicista entre os Puros** | `High Mecha` **Alto Mecha** | `=name=-No-Longer` **=name=-Não-Mais** | `Godhed` **Deidade** | `Tzimtzlum` mantido.

### Lote 3 — `HistorySpice` Base (`spice.itemTypes` ↔ `Relics.xml`, aprovado em 2026-12-22)

* **Regra técnica:** raiz `"lang": "pt-BR"`; todas as chaves de lista terminam em **`=`** (substituem as listas inglesas em `HistoricSpice.MergeModJson`); chaves internas (`glass`, `glassblower`, `Axe`, `@professions` etc.) nunca são traduzidas.
* **`spice.itemTypes` (acoplado a `Base/Relics.xml` no L4):**
  * `Axe`: **lâmina** (`edge`), **machadinha** (`hatchet`), **machado** (`fell`), **talhador** (`hew`)
  * `ShortBlade`: **adaga** (`dirk`), **ponta** (`point`), **estilete** (`shiv`), **faca** (`shank`), **kris** (`kris`)
  * `LongBlade`: **gume** (`edge`), **espada** (`brand`), **gládio** (`glaive`)
  * `Cudgel`: **maça** (`mace`), **bastão** (`rod`), **cajado** (`staff`), **porrete** (`cosh`)
  * `Rifle`: **fuzil** (`rifle`), **canhão** (`cannon`), **escopeta** (`boomstick`), **arma longa** (`long arm`)
  * `Pistol`: **pistola** (`pistol`), **arma** (`gun`), **arma curta** (`sidearm`)
  * `Head`: **elmo** (`helm`), **gorro** (`cap`), **capacete** (`lid`), **capuz** (`hood`)
  * `Face`: **véu** (`veil`), **semblante** (`guise`), **máscara** (`mask`)
  * `Body`: **couraça** (`breast`), **colete** (`vest`), **cota** (`mail`)
  * `Arm`: **corrente** (`chain`), **elo** (`link`), **braçadeira** (`band`)
  * `Feet`: **tamancos** (`clogs`), **coturnos** (`cleats`), **botas** (`sneaks`)
  * `Hands`: **mitenes** (`mitts`), **luvas grossas** (`muffs`), **luvas** (`gloves`)
  * `Floating`: **orbe** (`orb`), **esfera** (`sphere`)
  * `Artifact` / `Curio`: **adorno** (`frill`), **brinquedo** (`toy`), **quinquilharia** (`gaw`)
  * `Shield`: **resguardo** (`guard`), **égide** (`aegis`), **amparo** (`ward`), **escudo** (`shield`)
  * `Food`: **pão** (`bread`), **ração** (`feed`), **carne** (`meat`), **gororoba** (`chow`)
  * `Book`: **códice** (`codex`), **tomo** (`tome`), **volume** (`volume`), **atlas** (`atlas`), **léxico** (`lexicon`), **fólio** (`folio`), **compêndio** (`omnibus`), **opus** (`opus`)
  * `Implant`: **órgão** (`organ`), **cromo** (`chrome`), **engrenagem** (`gear`), **implante** (`ware`), **fio** (`wire`), **ascensão** (`becoming`), **aprimoramento** (`enhancement`).

### Lote 4 — `HistorySpice` Lore e `Relics.xml` (aprovado em 2026-12-22)

* **`spice.pronouns`:** `subject` **`['ele', 'ela', 'elu']`** | `object` **`['ele', 'ela', 'elu']`** | `possessive` **`['seu', 'sua', 'sue']`**.
* **Tom:** túmulos (`tombstones`) e provérbios (`proverbs`/`proverbsCoda`) em registro arcaico, poético e melancólico, preservando o humor ácido original.
* **`Base/Relics.xml`:** acoplado integralmente a `spice.itemTypes` (incluindo **`compêndio`** para `omnibus`, atualizado também no L3).

### Lote 5 — Culinária Procedural e *Diaspora* (aprovado em 2026-12-22)

* **`cookTemplate`:** *"Você joga =ingredients.andList= numa panela e mexe."*, *"Você reúne alguns acompanhamentos: ..."*.
* **`pinchOf`:** `uma pitada de`, `um pouco de`, `um toque de`, `um tiquinho de`, `uma polvilhada de`, `uma gota de`, `um dracma de`.
* **Livros de receitas e autoria:** `=spice:cooking.cookbooks.genericName.!random= de Chef =chefName=` (sem `'s`); receitas `=displayName= de Chef =chefName=`.
* **Ingredientes:** alinhados ao Glossário §7 (`bolacha-de-vinha`, `trigo-eca`, `cogumelo-geada`, `maçã-estrela`, `salmoura cerebral`, `estática morna`, `musa`, `charque de X`, `geleia de X`) + *Diaspora* `PlantStarch` **amido** e `PlantLignin` **lignina**.

### Lotes 6 e 7 — História dos Sultões (`100%` `Strings.example.xml`) e Corpus de Markov (concluídos em 2026-12-22)

* **`Base/Strings.Etapa6.HistoriaEVilas.xml` (`445` strings):** fechou **`6.244/6.244` (`100%`)** de `Strings.example.xml`, mantendo o registro mítico/arcaizante dos Evangelhos de Resheph, reordenando possessivos `|'s`/`'s` com `de =...=` e alinhando substring `ntropic` → `ntrópic` (`FakedDeath.cs:31`).
* **Corpus de Markov (`Base/LibraryCorpus.pt-BR.json` + `Core/CSharp/PortugueseMarkovPatch.cs`):** ordem 2 (`35.357` palavras, `28.447` estados, `776 KB`), combinando 51 livros traduzidos de Qud + trechos em domínio público de *Os Sertões: A Terra III–V* (Euclides da Cunha) e *A Filosofia da Natureza dos Naturalistas* (Antero de Quental, Gutenberg #26776), com ortografia modernizada. Carregado **exclusivamente em `pt-BR`**, com fix do sufixo duplicado `: Unabridged`, proteção contra loop infinito em `GenerateSeedFromWord` e pistas de *Ruína da Casa Isner* (`LoreGenerator.RuinOfHouseIsnerLore`) em PT-BR engatadas em `sobre a`, `para a`, `com a` e `em sua`.
