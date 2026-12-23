# Etapa 6 — Levantamento e plano de lotes (aprovado em 2026-12-22)

> Fluxo de cada lote (idêntico à Etapa 5): **(1)** propor termos, nomes próprios e regras de estilo → **(2)** aprovação do usuário → **(3)** registrar no `docs/GLOSSARIO.md` (seção 10) → **(4)** traduzir XML/JSON (e eventuais micro-patches C#) → **(5)** validar (`tools/validate_mod.py`), compilar (`tools/verify_compile.ps1` se mexer em C#), instalar (`tools/deploy_mod.ps1`) e testar no jogo.

## 1. Inventário real em `2.0.213.26`

### Arquivos `.example.xml`
| Arquivo | Linhas | Itens `▶` | Observação |
| :--- | ---: | ---: | :--- |
| `Factions.example.xml` | 109 | 73 | Nomes de facções, interesses e patentes dos Barathrumitas |
| `ChiliadFactions.example.xml` | 182 | 77 | Facções da Coda (1.000 anos depois) + interesses |
| `Relics.example.xml` | 76 | 57 | **Acoplado** a `HistorySpice` (`spice.itemTypes`) |
| `SparkingBaetyls.example.xml` | 23 | 8 | Descrições de recompensa dos bétilos cintilantes |
| `Naming.example.xml` | 4.454 | 3.428 | Apenas **117 `<template>` + 247 `<value>`** são texto traduzível; **3.074** são sílabas alienígenas (`prefix`/`infix`/`postfix`) que podem ser omitidas para herdar do original |
| `Strings.appendix.example.xml` | 23 | 14 | **0 descobertas** (já 100% coberto) |
| `Strings.Conversations.example.xml` | — | — | **0 descobertas** (já 100% coberto) |

### `Strings.example.xml` — 735 strings descobertas (`5.509/6.244` cobertas)
| Grupo | Strings | Contextos | Caracteres |
| :--- | ---: | ---: | ---: |
| História / Sultões / Relíquias (`HistoricEvent*`, `HistoricEntity*`, `QudHistory*`, `sultan dungeon`) | 301 | 185 | 41.371 |
| Outros (inclui `RelicGenerator*`, `History Worship*`, `Reputation Modify*`, `DimensionManager*`, `LibrarianGiveBook*` e **strings novas da `2.0.213.26`** como `Fangs`, `SlogGlands`, `MultiHorns`, `MenacingStare`, `equipment sets`, `ThrownWeapon`) | 177 | 172 | 15.668 |
| Facções e segredos (`FactionInterest`, `Faction Secret Description*`) | 98 | 7 | 4.611 |
| Nomes / Heróis / Extradimensional (`* Hero Naming`, `PsychicHunterSystem`) | 73 | 14 | 1.054 |
| Culinária procedural (`Cooking*`, `Cookbook*`, `CookingRecipe*`, `Campfire Inspired`) | 32 | 31 | 2.565 |
| Bétilos cintilantes (`RandomAltarBaetyl*`) | 27 | 12 | 1.629 |
| Vilas (`Village*`) | 22 | 20 | 1.831 |
| Ritual da Água (`WaterRitual BecauseVerb fragment`) | 5 | 1 | 30 |
| **Total** | **735** | **442** | **68.759** |

### `HistorySpice.jsonc` e *Diaspora*
- **Base (`Base/HistorySpice.jsonc`):** `2.490` linhas, **5.856 strings** (~`114.713` chars). Maiores blocos: `cooking` (1.785 str / 24,5k), `commonPhrases` (996 / 8,4k), `elements` (577 / 16,3k), `instancesOf` (519 / 7,6k), `history` (431 / 14,5k), `professions` (212 / 3,7k), `tombstones` (186 / 8,2k), `extradimensional` (134 / 1,9k), `quests` (106 / 7,3k), `villages` (92 / 5,5k), `items`/`itemTypes` (153 / 0,8k).
- ***Diaspora* (`DLC/Diaspora/Mutations/HistorySpice.jsonc`):** apenas 2 ingredientes novos (`PlantStarch`, `PlantLignin`, ~20 linhas).
- ***Diaspora* (`Names.FlaunaGenotypes.xml`):** mapeia genótipos para `namestyle` do base + estilo `Iberian` (somente sílabas fonéticas, sem texto em inglês).
- ***PetsPack1*:** sem arquivos de Etapa 6.
- **`Genders.xml`:** já totalmente coberto por `Core/CSharp/PortuguesePronounPatches.cs` (Glossário §6).

### Corpus de Markov (`LibraryCorpus.json` e `Base/Corpus/`)
- `Base/Corpus/*.txt`: 3 trechos em domínio público (`Machinery-of-the-Universe`, `Meteorology-Weather-Explained`, `Thought-Forms`), total **20.371 palavras** (~117k chars).
- `Base/LibraryCorpus.json`: `2,4 MB`, gerado a partir dos textos (chaves `order`, `OpeningWords`, `keys`, `values`).

## 2. Achados técnicos verificados no código descompilado

1. **Mesclagem de `HistorySpice` (`HistoryKit/HistoricSpice.cs:58-74, 242-274`):**
   - O jogo carrega automaticamente qualquer JSON do mod cujo nome comece por `historyspice.` (case-insensitive) e tenha **`"lang": "pt-BR"`** (nunca omitir `"lang"`, senão pode falhar).
   - **CRÍTICO — Arrays anexam por padrão!** Em `MergeModJson`, uma chave `"adj": [...]` **adiciona** os itens portugueses aos ingleses. Para **substituir** a lista/objeto inteiro, a chave **precisa terminar com `=`** (`"adj=": [...]`).
   - É possível dividir em vários arquivos `historyspice.<lote>.pt-BR.json` ou manter um arquivo limpo por pasta (`Base/` e `DLC_Diaspora/`).
2. **Acoplamento `Relics.xml` ↔ `HistorySpice` (`XRL.World/RelicGenerator.cs:67`):**
   - `RelicGenerator` lê `Name` de `<relictypemapping>` comparando com os tipos gerados de `spice.itemTypes`. Portanto, os nomes em `Base/Relics.xml` devem ser **exatamente idênticos** aos de `spice.itemTypes` em PT-BR.
3. **Acoplamento `Naming.xml` ↔ `Strings.example.xml`:**
   - Os arquivos `Baboon/Crab/Goatfolk/Snapjaw/Troll Hero Naming` usam `Strings._S(...)` para detectar palavras no título gerado por `Naming.xml` e conceder atributos/perícias/clãs ao herói. As palavras traduzidas em `Base/Naming.xml` e em `Strings.Etapa6.Nomes.xml` precisam ser **100% idênticas**.
4. **Sílabas de `Naming.xml`:**
   - Segundo o comentário oficial de `Naming.example.xml`, idiomas que usam alfabeto latino e não precisam alterar sílabas devem **omitir** os nós `<prefixes>`, `<infixes>` e `<postfixes>` inteiros.
5. **Bug de `MarkovBook.cs`:**
   - `EnsureCorpusLoaded` usa `DataManager.FilePathFromBasePreferModFile(Corpus)` (que não filtra por idioma!). Para não trocar o inglês caso o usuário mude o idioma, é melhor usar um micro-patch C# em `EnsureCorpusLoaded` carregando `LibraryCorpus.pt-BR.json` só quando `ActiveLanguage == "pt-BR"`.
   - `MarkovBook.cs:193-194` tem um bug do jogo base: faz `Title = _T("... =title=: Unabridged")` e logo depois executa `Title += ": Unabridged";` (duplicando). Vale corrigir junto no L7.
6. **`Factions.xml` e `ChiliadFactions.xml`:**
   - `HandleInterestNode` casa entradas via `SameAs` (Tags/WillBuy/WillSell/MatchAny/Inverse) e atualiza apenas `Description` — seguro para `Lang="pt-BR"`. **Atenção:** em `ChiliadFactions.example.xml`, `Mushrooms` tem duas `<interest>` com `Tags="dead" WillBuy="true" WillSell="false"` (linhas 97 e 98); testar/verificar no carregamento se a 2ª não sobrescreve a 1ª.

## 3. Divisão proposta em 7 lotes

| Lote | Foco / Conteúdo | Volume aprox. | Arquivos do mod | Situação |
| :--- | :--- | :--- | :--- | :--- |
| **L1 — Facções, Segredos da Reputação e Bétilos** | `Factions.xml`, `ChiliadFactions.xml`, `SparkingBaetyls.xml`; `FactionInterest` (68), `Faction Secret Description*` (24), `Faction*` (~10), `WaterRitual BecauseVerb` (5), `RandomAltarBaetyl*` (27) + remanescentes UI/`2.0.213.26` (`Fangs`, `SlogGlands`, `MultiHorns`, `MenacingStare`, `equipment sets`, `LibrarianGiveBook`, `ThrownWeapon`) | 3 XMLs (158 `▶`) + 179 strings | `Base/Factions.xml`, `Base/ChiliadFactions.xml`, `Base/SparkingBaetyls.xml`, `Base/Strings.Etapa6.FaccoesEBatilos.xml`, `Base/Strings.Etapa6.RemanescentesUI.xml`, `Core/CSharp/PortugueseFactionPatches.cs` | Concluído e instalado (2026-12-22) |
| **L2 — Nomes, Títulos de Heróis e Dimensões** | `Naming.xml` (apenas `117 <template>` + `247 <value>`, sem sílabas alienígenas), `* Hero Naming.xml Context` (57), `PsychicHunterSystem*` (9), `DimensionManager*` (6), `ItemNaming`/`CookingRecipe Naming` | 364 itens XML + 79 strings | `Base/Naming.xml`, `Base/Strings.Etapa6.NomesEHerois.xml` | Concluído e instalado (2026-12-22) |
| **L3 — `HistorySpice`: Base, Profissões e Frases** | `elements` (577), `professions` (212), adjetivos/substantivos/formas/cores/ordinais/anatomia/metais/vilas/números (~420), `commonPhrases` (996), `instancesOf` (519), `itemTypes` (73), `items` (80) | ~2.880 strings (~44k ch) | `Base/historyspice.pt-BR.base.json` (com `=` em todas as listas) | Concluído e instalado (2026-12-22) |
| **L4 — `HistorySpice`: História, Túmulos, Vilas e `Relics.xml`** | `history` (431), `tombstones` (186), `villages` (92), `quests` (106), `gossip` (32), `proverbs*` (38), `extradimensional` (134), demais pequenos (~190) + `Relics.xml` (57 base + 45 `spice.itemTypes` = 102 mapeamentos, `compêndio` p/ `omnibus`) | 1.193 strings (~46,6k ch) + 102 itens XML | `Base/historyspice.pt-BR.lore.json`, `Base/Relics.xml` | Concluído e instalado (2026-12-22) |
| **L5 — `HistorySpice`: Culinária Procedural + *Diaspora*** | `cooking` (1.785 strings: `recipeNames`, `terrain`, `cookbooks`, `cookTemplate`, `ingredient`, `pinchOf`, `ate`), *Diaspora* `PlantStarch`/`PlantLignin`, + 32 strings `Cooking*`/`Cookbook*`/`CookingRecipe*` | 1.819 strings (~27k ch) | `Base/historyspice.pt-BR.culinaria.json`, `DLC_Diaspora/historyspice.pt-BR.diaspora.json`, `Base/Strings.Etapa6.Culinaria.xml` | Concluído e instalado (2026-12-22) |
| **L6 — `Strings.example.xml`: História dos Sultões, Vilas e Fecho 100%** | Todas as **445 strings** restantes de `Strings.example.xml` (`HistoricEvent*`, `HistoricEntity*`, `QudHistory*`, `Villages`, `RelicGenerator*`, `History Worship*`, `Reputation Modify*`, `Cloning`, `Glotrot`, etc.) — **6.244/6.244 (100%!)** | 445 strings (~56k ch) | `Base/Strings.Etapa6.HistoriaEVilas.xml` | Concluído e instalado (2026-12-22) |
| **L7 — Corpus de Markov (`LibraryCorpus`) e Micro-patches** | Opção (2): **51 livros de Qud traduzidos (~22,8k pal.) + *Os Sertões: A Terra III–V* (~6,5k pal., Euclides da Cunha, domínio público) + *A Filosofia da Natureza dos Naturalistas* (~6,5k pal., Antero de Quental, Gutenberg #26776)** = **35.357 palavras** (`28.447` estados, `0` dead-ends, `776 KB`) + `PortugueseMarkovPatch.cs` (`EnsureCorpusLoaded` só em `pt-BR`, fix `: Unabridged`, `GenerateSeedFromWord` sem loop infinito e `RuinOfHouseIsnerLore` em PT-BR) | 35.357 palavras + 4 patches C# | `Base/LibraryCorpus.pt-BR.json`, `Core/CSharp/PortugueseMarkovPatch.cs` | Concluído e instalado (2026-12-22) |

## 4. Decisões aprovadas pelo usuário (2026-12-22)

1. **Divisão em 7 lotes (L1–L7):** aprovada.
2. **Nomes procedurais de `Naming.xml`:** manter sílabas alienígenas originais (omitindo `<prefixes>`, `<infixes>`, `<postfixes>`) e traduzir apenas os 364 `<template>`/`<value>` (títulos, epítetos, clãs e locais).
3. **Strings novas da `2.0.213.26` descobertas em `Strings.example.xml`** (`Fangs`, `SlogGlands`, `MultiHorns`, `MenacingStare`, `equipment sets`, `LibrarianGiveBook`, `ThrownWeapon`): incluídas já no **L1** para fechar **6.244/6.244 (100%)** ao fim da Etapa 6.
4. **Corpus de Markov (`LibraryCorpus`, L7):** **opção (A)** — gerar `LibraryCorpus.pt-BR.json` com 3–4 trechos de domínio público em português (~20k–25k palavras no total, misturando ciência/natureza + paisagem/filosofia/misticismo) + hook C# ativo só em `pt-BR` + correção do bug `: Unabridged` duplicado em `MarkovBook.cs:194`.
5. **Próximo passo:** aprovar termos/nomes de facções do **L1** antes de gravar no `docs/GLOSSARIO.md` §10 e traduzir.
