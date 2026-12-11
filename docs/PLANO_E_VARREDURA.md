# Diagnóstico Técnico & Plano de Arquitetura — Tradução PT-BR (*Caves of Qud* + DLC *Diaspora*)

> [!IMPORTANT]
> **Grande descoberta na instalação da Steam (`v2.0.213.19`):** Diferente de builds antigas, a versão atual do jogo introduziu uma **arquitetura oficial de localização (`XRL.Language`)** com seletor de idioma no Menu Principal, extração de strings hardcoded em XML ([ExampleLanguage](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage)) e suporte a plugins gramaticais em C# via `[LanguageProvider("pt-BR")]`. Unindo esse sistema oficial com **patches cirúrgicos em Harmony** para os geradores procedurais, conseguiremos traduzir **100% do jogo base e dos DLCs**.

---

## 1. Inventário Completo da Varredura (Steam `v2.0.213.19`)

| Escopo | Arquivos Principais | Volume Aproximado | Mecanismo de Tradução |
| :--- | :--- | :--- | :--- |
| **Código C# & UI Extraída** | [Strings.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Strings.example.xml), [Strings.appendix.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Strings.appendix.example.xml) | ~6.150 linhas (~1,1 MB) | Tabela nativa `<strings Lang="pt-BR">` com suporte a `Context` e `OrderAdjust` |
| **Diálogos (Jogo Base)** | [Strings.Conversations.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Strings.Conversations.example.xml) | ~15.990 linhas (~1,16 MB) | Tabela nativa `<strings Lang="pt-BR">` mapeada por nó de diálogo |
| **Criação de Personagem & Mecânicas (Base)** | [Mutations.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Mutations.example.xml), [Skills.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Skills.example.xml), [ActivatedAbilities.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/ActivatedAbilities.example.xml), [Genotypes.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Genotypes.example.xml), [Subtypes.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Subtypes.example.xml), [Origins.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Origins.example.xml), [Options.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Options.example.xml) | ~4.200 linhas | XMLs localizáveis nativos (`Lang="pt-BR"`) |
| **Mundo, Itens e Criaturas (Base)** | [Creatures.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Creatures.example.xml), [Items.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Items.example.xml), [Furniture.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Furniture.example.xml), [Foods.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Foods.example.xml), [Walls.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Walls.example.xml), [Liquids.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Liquids.example.xml) + 22 XMLs menores | ~17.500 linhas | `Load="Merge"` com `Lang="pt-BR"` + metadados de gênero/plural em `<xtagGrammar>` |
| **Livros Fixos, Quests e Manual** | [Books.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Books.example.xml), [Quests.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Quests.example.xml), [Manual.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Manual.example.xml) | ~2.250 linhas | XMLs localizáveis nativos (`Lang="pt-BR"`) |
| **DLC *Diaspora* (Novo!)** | 48 arquivos em [DLC/Diaspora](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/DLC/Diaspora): 14 novos Genótipos animais/vegetais ( ex.: [MutatedApe.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/DLC/Diaspora/Genotypes/MutatedApe.xml)), `AnimalMutations.xml`, `PlantMutations.xml`, [Wilds.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/DLC/Diaspora/Origins/Wilds.xml), novos itens/criaturas/skills | ~4.600 linhas | Subpasta condicional no mod (`"Dependency": "Diaspora"`, `"Lang": "pt-BR"`) |
| **DLC *PetsPack1*** | 57 mini-XMLs de mascotes em [DLC/PetsPack1](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/DLC/PetsPack1) | ~1.500 linhas | Subpasta condicional no mod (`"Dependency": "PetsPack1"`, `"Lang": "pt-BR"`) |
| **Sistemas Procedurais (História, Nomes, Markov)** | [HistorySpice.json](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/HistorySpice.json), [Naming.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Naming.example.xml), [Relics.example.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/ExampleLanguage/Relics.example.xml), [Genders.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/Genders.xml), [Corpus/](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/Corpus) | ~8.900 linhas | `HistorySpice` PT-BR + Motor C# (`TranslatorPortuguese` + Patches `0Harmony`) |

---

## 2. Arquitetura Técnica Descoberta em `Assembly-CSharp.dll`

A inspeção por reflexão em [Assembly-CSharp.dll](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/Managed/Assembly-CSharp.dll) revelou como todos os subsistemas se conectam:

```mermaid
flowchart TD
    MM["Menu Principal (ShowLanguagePicker)"] --> LL["XRL.Language.LanguageLoader (Languages.xml)"]
    LL -->|"Code = pt-BR"| TP["C#: TranslatorPortuguese : TranslatorBase"]
    LL -->|"Ativa pastas Lang=pt-BR"| MD["manifest.json (ModDirectory)"]
    
    MD --> B["Pasta Base_PTBR (Strings + XMLs Base)"]
    MD -->|"Se instalado"| D1["Pasta Diaspora_PTBR (Dependency: Diaspora)"]
    MD -->|"Se instalado"| D2["Pasta PetsPack1_PTBR (Dependency: PetsPack1)"]
    
    TP -->|"Artigos, Numerais, Ordem de Nomes"| DB["DescriptionBuilder + xtagGrammar (Gênero/Plural)"]
    
    H["Patches Harmony (0Harmony.dll)"] --> GR["XRL.Language.Grammar (Verbos =verb:...= e Plurais)"]
    H --> HS["HistoricStringExpander (Concordância e Contrações em HistorySpice)"]
    H --> MK["MarkovCorpus (Livros Brancos Procedurais em PT-BR)"]
```

### Como cada desafio do Português Brasileiro será resolvido:

1. **Acentuação e Cedilha (`á, à, â, ã, ç, é, ê, í, ó, ô, õ, ú`)**:
   * Em [TextConstants.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/TextConstants.xml), os desenvolvedores já migraram todos os antigos glifos CP437 que colidiam com acentos latinos (como `\u00e7` e `\u00e9`) para Unicode dedicado (`♦`, `○`, `→`, `♥`). Todos os arquivos usam `Encoding="utf-8"` nativamente.
2. **Ordem de Adjetivos e Modificadores nos Itens (`bronze long sword [sharp]` → `espada longa de bronze [afiada]`)**:
   * O `StringsLoader` suporta o atributo nativo `OrderAdjust` nas tags `<string>`, permitindo mover adjetivos para depois do substantivo base (`ORDER_BASE`) dentro do `DescriptionBuilder`.
   * Além disso, nossa classe `[LanguageProvider("pt-BR")] public class TranslatorPortuguese : TranslatorBase` recebe o objeto completo em `GameObjectDisplayName` e lê o gênero (`Gender="F"` ou `"M"`) que anotaremos em `<xtagGrammar>` nos blueprints para flexionar adjetivos variáveis (*afiado* vs. *afiada*, *pintado* vs. *pintada*).
3. **Artigos, Preposições e Contrações Procedurais (`HistorySpice.json` e Mensagens)**:
   * `TranslatorPortuguese` implementa `DefiniteArticle` (`o/a/os/as`) e `IndefiniteArticle` (`um/uma/uns/umas`).
   * Um pós-processador leve via **Harmony** em `HistoricStringExpander` e `MessageQueue` resolve contrações obrigatórias (`de + o → do`, `de + a → da`, `em + o → no`, `em + uma → numa`, `a + a → à`, `por + o → pelo`) e concordância nominal nos templates sorteados pelo `HistorySpice.json`.
4. **Verbos Dinâmicos (`=subject.T= =verb:grab=`)**:
   * Patch Harmony em `XRL.Language.Grammar` e nos *delegates* `=verb:...=` (quando `LanguageLoader.ActiveLanguage == "pt-BR"`) usando uma tabela de conjugação verbal PT-BR (presente/passado, 3ª pessoa singular/plural e tratamento do jogador).
5. **Ferramentas de Depuração Oficial Embutidas**:
   * Em [Options.xml](file:///c:/Program%20Files%20(x86)/Steam/steamapps/common/Caves%20of%20Qud/CoQ_Data/StreamingAssets/Base/Options.xml#L259-L274), o próprio jogo já traz `OptionDebugTranslations` e `OptionDebugStringTableMisses`, que grava no `Player.log` qualquer string que apareça na tela e ainda falte na nossa tabela!

---

## 3. Roteiro do Projeto em 6 Etapas Incrementais

> [!TIP]
> Todo o desenvolvimento ficará organizado na nossa pasta `H:\IA\Antigravity\Projeto Traducao PTBR QUD` (com ferramentas Python/PowerShell de extração, validação de tags `{{cor|...}}` / `=variavel=` e script de deploy automático para `AppData\LocalLow\Freehold Games\CavesOfQud\Mods\TraducaoPTBR`).

### ✅ Etapa 1 (Concluída) — Fundação do Mod, Motor `TranslatorPortuguese` + Menu & Criação de Personagem (Base + *Diaspora*)
* Repositório Git estruturado em `H:\IA\Antigravity\Projeto Traducao PTBR QUD` e publicado como privado em https://github.com/formigacamuflada/caves-of-qud-ptbr.
* **`Português (Brasil)`** (`Code="pt-BR"`) registrado em `Languages.xml` no seletor oficial do Menu Principal.
* Motor C# `TranslatorPortuguese : TranslatorBase` (`[LanguageProvider("pt-BR")]`) + patches Harmony (`PortugueseGrammarPatches.cs`) compilados e validados (`0 erros`, `0 avisos`).
* Menu Principal, Gerenciador de Mods, Opções, Tutorial completo e 100% da Criação de Personagem (Jogo Base + 14 novos Genótipos, Locomoções, Castas de Iber e Origens Selvagens do DLC *Diaspora*) traduzidos, validados (16 XMLs, 545 strings) e instalados na pasta `Mods`.

### Etapa 2 — Mutações, Habilidades, Cibernética e Interface Geral (`Strings.xml`)
* Traduzir todas as mutações físicas/mentais (Base + `AnimalMutations` e `PlantMutations` do *Diaspora*), árvores de `Skills` (incluindo *Polearm/Spear/Pounce/Scrounge* do *Diaspora*), `ActivatedAbilities`, `Statistics`, `DamageTypes`, `EffectsDetails` e as strings de interface/combate de `Strings.xml`.

### Etapa 3 — O Mundo Material: Itens, Criaturas, Líquidos e Flexão de Nomes
* Traduzir `Items`, `Foods`, `Furniture`, `Walls`, `Liquids`, `Widgets`, `ZoneTerrain`, `WorldTerrain` e `Creatures` (Base + *Diaspora* + *PetsPack1*), anotando `<xtagGrammar Gender="M/F" Plural="..." />` e calibrando o `OrderAdjust` dos modificadores de itens.

### Etapa 4 — Conjugação Verbal Completa e Logs de Combate/Física
* Completar o dicionário verbal PT-BR para todos os tokens `=verb:...=` usados em descrições, combate e eventos, garantindo zero frases quebradas no log de mensagens.

### Etapa 5 — Campanha, Diálogos, Missões e Livros Fixos
* Traduzir `Quests`, `Books`, `Manual` e os ~16.000 versos de `Strings.Conversations` com auxílio de scripts de consistência de glossário e validação automática de variáveis.

### Etapa 6 — História Procedural (`HistorySpice.json`), Epítetos/Relíquias e Livros de Markov
* Adaptar `HistorySpice.json`, `Naming.xml`, `Relics.xml`, `Factions.xml` e `ChiliadFactions.xml` com suporte total do nosso motor de concordância em Harmony, além de traduzir `Corpus/` e regenerar os livros procedurais de Markov em português.

---

## 4. Diretrizes de Estilo & Glossário-Base

* **Pessoa verbal definida:** **3ª pessoa ("você")** — ex.: *"Viva e beba."*, *"Você ataca..."*, *"Sua sede é minha, minha água é sua."*

| Termo Original | Tradução Oficial Definida | Status |
| :--- | :--- | :--- |
| **"Live and drink."** | **"Viva e beba."** | ✅ Aprovado |
| **Mutated Human / True Kin** | **Humano Mutante / Sangue-Puro** *(pl. Sangues-Puros)* | ✅ Aprovado |
| **Mutated Animal / Mutated Plant** (*Diaspora*) | **Animal Mutante / Planta Mutante** | ✅ Aprovado |
| **Calling / Caste** | **Vocação / Casta** | ✅ Aprovado |
| **Tinker / Tinkering** | **Artífice / Artefataria** | ✅ Aprovado |
| **Eaters** | **Devoradores** | ✅ Aprovado |
| **Dram (of fresh water)** | **Dracma (de água fresca)** | ✅ Aprovado |
| **Watervine / Brinestalk** | **Vinha-d'água / Talo-salino** | 🔹 Proposto |
| **The Spindle** | **O Fuso** | 🔹 Proposto |
| **Snapjaw** | **Snapjaw** *(pl. snapjaws — mantido como nome de espécie)* | ✅ Aprovado |

---

## 5. Bestiário End-Game Aprovado (Tier 7–8 & Chefes)

* **Entidades Místicas / Nomes Próprios Mantidos (com epítetos traduzidos):**
  * **Nephilim Girsh** *(sing. nefal)*: `Agolgot`, `Bethsaida`, `Rermadon`, `Qas`, `Qon`, `Ehalcodon` e `Shug'ruith, o Escavador`.
  * **Nomes cabalísticos e povos:** `galgal`, `0lam`, `mopango`, `svardym`, `unimax`, `glittermensch`.
  * **Lendas nomeadas:** `Oboroqoru`, `Pax Klanq`, `Saad Amus, o Urso-Celeste`, `Aoyg-Não-Mais`, `Slog da Cloaca`, `Jotun, Quem Parte Membros`, `Fjorn-Kosef, Quem Tece a Treliça Gélida`, `Haggabah, Quem Trilha a Vereda Umbral`.
* **Colossos e Criaturas Surreais Traduzidas:**
  * `Chrome Pyramid` → **pirâmide de cromo** | `Leering Stalker` → **espreitador escarnecedor** | `Temple Mecha Mk II` → **mecha do templo Mk II**
  * `Star Kraken` / `Salt Kraken` → **kraken estelar** / **kraken do sal** | `Cherubim` → **querubins** *(sing. querubim)*
  * `Arch Dervish of the Sightless Way` → **arquidervixe da Senda sem Vista** | `Grand Newfather` → **Grão-Novopai**
  * `Moon Sphinx` (*DLC Diaspora*) → **esfinge lunar** *(+ esfinges do deserto, da neve, do mar e da selva)*
  * `Zero Jell` → **geleia-zero** | `Gamma Moth` → **mariposa-gama** | `Astral Tabby` → **malhado astral** | `Mirror Bug` → **inseto-espelho**
  * `Memory Eater` → **devorador de memórias** | `Twinning / Trining Lamprey` → **lampreia duplicadora / triplicadora**
  * `Kaleidoslug` → **caleidolesma** | `Enigma Snail` → **caracol-enigma** | `n-Dimensional Starshell` → **casco-estelar n-dimensional**
  * `Tongue Tyrant` → **tirano-língua** | `Great Saltback` → **grande dorso-salino** | `Dawning Ape` → **símio da alvorada** | `Dream Wren` → **corruíra-dos-sonhos**
  * `Lithofex` → **litofex** | `Vantabloom` → **vantaflor** | `Dreamcrungle` → **dreamcrungle** | `Gyre Wight` → **espectro do Giro**
