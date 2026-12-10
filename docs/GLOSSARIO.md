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
