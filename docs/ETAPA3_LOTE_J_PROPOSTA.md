# Etapa 3 — Lote J: DLCs (*Diaspora* e *Pets of Harvest Dawn*) — PROPOSTA DE TERMOS

> **Status: proposta, aguardando aprovação do usuário** (preparada em 2026-12-12). Nada foi traduzido nos arquivos do mod.
> Depois de aprovada, os termos vão para `GLOSSARIO.md` seção 7 e o lote é traduzido.

- **Volume:**
  - *Diaspora* `Objects/`: `Items.xml` (54 objetos, ~90 textos; o astrolábio de redoma já está traduzido em
    `DLC_Diaspora/Items.Cybernetics.xml`), `Creatures.xml` (32 objetos, ~34 textos), `Data.xml` (2 objetos, 4 textos),
    `BodyObjects.xml` (15 rótulos `BodyDisplayName`), `Terrain.xml` (**sem texto**: só liga as esfinges aos biomas).
    `MutationEquipment.xml` já foi traduzido. `Mods/ItemMods.xml` está vazio; `PopulationTables.xml` não tem texto.
  - *PetsPack1* (`DLC/PetsPack1`, título oficial **"Pets of Harvest Dawn"**): **18 mascotes em 18 pastas, 57 XML**
    (não 57 pastas). Texto de objeto: ~85 textos (nome, descrição, armas naturais, respostas ao carinho, 1 mutação,
    1 opção).
- **Origem:** `StreamingAssets/DLC/Diaspora/Objects/*.xml` e `StreamingAssets/DLC/PetsPack1/Freehold_Pet_*/*.xml`
  (arquivos crus, sem ▶).
- **Destino:** `DLC_Diaspora/Items.xml`, `DLC_Diaspora/Creatures.xml`, `DLC_Diaspora/Data.xml`,
  `DLC_Diaspora/BodyObjects.xml`; pasta nova `DLC_PetsPack1/` (ver seção 6).
- **Fora deste lote** (só "ver lote X"): materiais (ferro, carboneto, fulerita, cristaço, zetacromo, bronze, aço) e a
  regra "núcleo + de MATERIAL" → **A**; base herdada (escudo de carboneto, traje de elastina, xale acolchoado) → **B**;
  espécies-base (gato, cão, sapo, besouro, rinox, glowcrow, sawhander) → **D**; "Wraith-Knight Templar" → **E**;
  lugares citados (Mar Pálido, Sunderlies, Irisveld, Hanging Hills, Delta de Homs, Svy, Nanru) → **H**;
  starapple → **F**; títulos de livro e todo o texto de livros e conversas → **Etapa 5**.

## 1. *Diaspora* — termos principais

### 1.1 Criaturas

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| ⚠️ weeater | **comilinho** | M | papa-terra / manter "weeater" | *wee* (pequenino) + *eater*: monte de pelo que é quase só cabeça e boca; ver decisão 3 |
| nutchuck weeater / nutchucker | **comilinho atira-nozes** / **atira-nozes** | M | — | arma natural à distância |
| chewed nut | **noz mastigada** | F | nozes mastigadas (FP) | o blueprint marca `Gender="plural"`; ver seção 3 |
| chomping weeater / snapping bite | **comilinho mordedor** / **mordida estalante** | M / F | — | |
| matron weeater | **comilinho matriarca** | M | mãe-comilinho | |
| burrow | **toca** | F | — | toca do comilinho |
| ⚠️ ingrown tugger / grapnels | **puxador encravado** / **arpéus** | M / MP | — | "encravado" como unha encravada: vive preso na parede e puxa presas por fendas do espaço-tempo |
| ⚠️ wink dog | **cão-piscadela** | M | cão piscante / cão-lampejo | "wink" = some e reaparece; o latido teletransporta coisas; ver decisão 4 |
| jolly walker | **andarilho-alegre** | M | caminhante jovial | raiz bifurcada em "pernas" |
| treasure grass / giant treasure grass | **capim-tesouro** / **capim-tesouro gigante** | M | — | guarda um "entulho brilhante" |
| blade of grass / giant blade of grass | **folha de capim** / **folha de capim gigante** | F | — | arma natural |
| desert / snow / sea / jungle / moon sphinx | **esfinge do deserto / da neve / do mar / da selva / lunar** | F | — | glossário seção 4 |
| perch (`LairName`) | **poleiro** | M | mirante | covil das esfinges |
| Axiothea | **Axiothea** | F | — | cã de Joppa (`Proper`); nome de discípula de Platão |
| `LairPulldownMessage` | "Um súbito morro talha um bisel escuro no horizonte. Deseja investigar?" | — | — | *butte* = morro-testemunho |

### 1.2 Itens

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| ⚠️ maw (iron, carbide, fullerite, crysteel) | **bocarra de** + material | F | mandíbula | aumento para focinho; ver decisão 5 |
| ⚠️ cestus / cesti | **cesto de** + material | M | manopla de pata | luva de combate romana (*caestus*); ver decisão 5 |
| spear (bronze, iron, steel...) | **lança de** + material | F | — | glossário: Spear → Lança |
| folded carbide / flawless crysteel / zetachrome spear | **lança de carboneto dobrado / de cristaço impecável / de zetacromo** | F | — | materiais: lote A |
| fishing spear | **lança de pesca** | F | arpão / fisga | é lança (perícia Lança) |
| rear parasol | **sombrinha de cauda** | F | guarda-sol traseiro | |
| iron / carbide / fullerite / crysteel tail club | **porrete de cauda de** + material | M | clava de cauda | lote A: *club* → porrete |
| tail netting / tail fin | **rede de cauda** / **barbatana caudal** | F | — | |
| kite sail / electric kite sail | **vela-pipa** / **vela-pipa elétrica** | F | asa-delta | *kite* = pipa |
| vanity mirror | **espelho de penteadeira** | M | espelhinho de vaidade | `Verb="reflect"` → refletir |
| rubber sheath / lightning rod | **bainha de borracha** / **para-raios** | F / M | — | "para-raios" é invariável |
| oscillating tail fan | **ventilador de cauda oscilante** | M | — | `BehaviorDescription` "Provides cooling." → "Fornece resfriamento." |
| ⚠️ rondure garboard | **resbordo de redoma** | M | escudo de redoma / prancha de redoma | *garboard* = tábua do casco junto à quilha; ver decisão 6 |
| sea skin | **pele-do-mar** | F | pele marinha | traje dos delfinos |
| ⚠️ moon ebber | **vazante-da-lua** | F | água-viva lunar | luz-medusa que "floresce quando a maré baixa"; ver decisão 6 |
| algal hair tangle | **emaranhado de cabelo-de-alga** | M | — | cores letra a letra (seção 3) |
| smart bow / homing bow | **arco inteligente / arco teleguiado** | M | — | glossário seção 5 |
| shrink ray | **raio encolhedor** | M | — | projétil `Verb="hum"` → zumbir |
| drillpoint arrow / mapper bolt | **flecha de ponta-broca** / **virote mapeador** | F / M | flecha-broca | *bolt* = virote de besta |
| tail wrap / spear (nome desconhecido) | **envoltório de cauda** / **lança** | M / F | — | `Data.xml` |
| `[Great Rondures only]` | **[Somente nas Grandes Redomas]** | — | — | `SpecialArcologyText` |
| Starsteers / zaratan / delphine / Man of Kelp | **timoneiros estelares** / **zaratan** / **delfinos** / **Homem-Alga** | — | — | glossário seção 3; *zaratan* (tartaruga-ilha) mantido |

### 1.3 Rótulos de corpo (`BodyDisplayName`)

Humanoid **Humanoide**, Ape **Símio**, Bear **Urso**, Beetle **Besouro**, Bird **Ave**, Cat **Gato**, Chameleon
**Camaleão**, Crab **Caranguejo**, Dog **Cão**, Equine **Equino**, Frog **Sapo**, Bush **Arbusto**, Vine **Trepadeira**,
Tree **Árvore**, Flower **Flor** (iguais aos genótipos do glossário seção 3).

## 2. *Pets of Harvest Dawn* (PetsPack1) — termos principais

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| E-Ros / {{R|love}} {{c|cudgel}} | **E-Ros** / **{{c|clava}} do {{R|amor}}** | — / F | porrete do amor | robô que ama o jogador (Eros); ver decisão 8 |
| Teleport To Leader / "teleporters" | **Teletransportar até o Líder** / **teletransportadores** | — | — | mutação oculta (`Mutations.xml`) |
| Ebenshabat | **Ebenshabat** | M | — | robô de chapéu; ensina receitas |
| ⚠️ either / or (either, or) | **um / outro** | — | isto / aquilo / manter | dois "você" de outras linhas do tempo; ver decisão 1 |
| Ercolano / crowfeather pillow | **Ercolano** / **travesseiro de {{m|penas de corvo}}** | — / M | almofada | cadeira de balanço animada (Herculano); `nonspecific` → elu; penas de corvo-luzente (lote D) |
| Esbear | **Esbear** | M | Espurso | *esper* + *bear*; ver decisão 2 |
| Frondzie / slap stick | **Frondzie** / **bastão-pastelão** | — / M | vara de tapa | piadista (Fonzie); *slapstick* = comédia pastelão; pronomes xe → ilu |
| ⚠️ Gloaming | **Lusco-Fusco** | M | manter "Gloaming" | *gloaming* = crepúsculo; coruja em fase nula; ver decisão 2 |
| Herman | **Herman** | — | — | "definitivamente um humano"; `nonspecific` → elu |
| Hylaeus | **Hylaeus** | M | — | cão que busca itens |
| ⚠️ important fish / metal struts | **peixe importante** / **escoras de metal** | M / FP | — | `{{M|...}}` sem `Proper`; livro "An Important Fish" |
| Iopinax the Younger / rock-scarred hoof | **Iopinax, o Jovem** / **casco marcado por pedras** | M | Iopinax, o Moço | bode de três cabeças de Athenreach |
| Lorent Epsome, Wraith-Knight Errant | **Lorent Epsome, Cavaleiro-Fantasma Errante** | M | Cavaleiro-Espectro | *Lorem ipsum*; segue o lote E (Wraith-Knight → Cavaleiro-Fantasma) |
| Lorent Epsome, Aberrant Wraith-Knight | **Lorent Epsome, Cavaleiro-Fantasma Aberrante** | M | — | invocador (widget) |
| {{r|broken}} phylactery | **filactério {{r|quebrado}}** | M | — | |
| Lyy | **Lyy** | M | — | sapo nascido de uma tatuagem |
| ⚠️ Man Opener / man openers | **Abre-Homens** / **abre-homens** | F / MP | manter | trocadilho com *can opener* = **abre-latas**; ver decisão 2 |
| Moldfella / {{g|moldy}} knob | **Moldfella** / **calombo {{g|mofado}}** | — / M | Mofinho | fungo (*mold* + *fella*); ver decisão 2 |
| NaN-N/A / whining disc | **NaN-N/A** / **disco zunidor** | — / M | — | "NaN" e "N/A" funcionam em PT; disco com cor por sílaba |
| Snakelite | **Snakelite** | — | — | marca de produto (lanterna-minhoca) |
| Saf-T Coat Articulated Chassis / Saf-T Lens | **Chassi Articulado com Revestimento Saf-T** / **Lente Saf-T** | M / F | Segur-T | ver decisão 7 |
| Uthabatafah / little hoof | **Uthabatafah** / **casquinho** | M | — | rinox encolhido; livro "Little Hoof" |
| Option (`OptionDLC1IncludeEitherRandomly`) | "Incluir um / outro nos encontros dinâmicos, mesmo quando não forem seu mascote inicial (requer reinício)" | — | — | `Options.xml` |

### 2.1 Exemplos montados (*Diaspora* e mascotes)

| EN | PT montado |
| :--- | :--- |
| `{{y|iron}} maw` | `bocarra de {{y|ferro}}` |
| `{{K|{{crysteel|crysteel}} cestus}}` | `{{K|cesto de {{crysteel|cristaço}}}}` |
| `{{K|flawless {{crysteel|crysteel}} spear}}` | `{{K|lança de {{crysteel|cristaço}} impecável}}` |
| `fullerite tail club` (+ "ensanguentado" do motor) | `porrete de cauda de fulerita ensanguentado` |
| `{{moon|moon}} ebber` | `vazante-da-{{moon|lua}}` (o shader segue a palavra "lua") |
| `{{c|drillpoint}} arrow` | `flecha de {{c|ponta-broca}}` |
| `{{shrinkray|shrink ray}}` | `{{shrinkray|raio encolhedor}}` |
| `nutchuck weeater` | `comilinho atira-nozes` |
| `{{M|Iopinax the Younger}}` | `{{M|Iopinax, o Jovem}}` |
| PetResponse Esbear | `acaricia você de volta`, `cantarola`, `espirra`, `boceja`... (o jogo põe o sujeito antes) |

## 3. Notas de gramática

- **Montagem:** núcleo + "de MATERIAL" no fim (regra do lote A): "lança de {{y|ferro}}", "bocarra de {{b|carboneto}}".
  Adjetivos dinâmicos (mods, "ensanguentado") vão depois do nome inteiro.
- **Cores letra a letra:** `algal hair tangle` (cada letra com uma cor), `whining disc` (`{{W|wh}}{{w|in}}...`) e
  `{{g|m}}apper bolt` precisam ser **recoloridos** no texto PT, mantendo a sequência de shaders: ex.
  `{{g|e}}{{G|m}}{{W|a}}...` para "emaranhado de cabelo-de-alga"; `{{W|di}}{{w|sc}}{{K|o }}{{w|zu}}{{W|ni}}{{w|dor}}`;
  `{{g|v}}irote mapeador`.
- **Gênero gramatical das coisas:** "chewed nut" tem `Gender="plural"` (o jogo trata o projétil como "eles"); em PT
  usar **"noz mastigada" + `Gender="F"`** ou, se quiser manter o plural, **"nozes mastigadas" + `FP`**. "grapnels",
  "man openers", "metal struts" são plurais de verdade (MP/FP).
- **Mascotes:** os nomes com `{{M|...}}` e `Proper="true"` ficam sem artigo. Pronomes (glossário seção 6): Esbear,
  Hylaeus, Iopinax, Lyy, Uthabatafah → ele; Man Opener → ela; Frondzie (xe) → **ilu**; Ercolano, Gloaming, Herman
  (`nonspecific` no blueprint) → **elu**; Snakelite (`RandomGender genericsingular`) → neutro; Lorent Epsome e o peixe
  importante (`neuter` = "it") → gênero da palavra (cavaleiro, peixe → M); E-Ros/Ebenshabat herdam de robô.
- **`PetResponse` / `SpecialPetResponse`:** listas separadas por **vírgula** (nenhum item pode ter vírgula); o jogo
  prefixa o sujeito: "plays a jaunty little tune" → "toca uma musiquinha animada". `SpecialPetResponse` é frase inteira:
  "{{M|Frondzie}} diz: 'Uau! Esse foi o carinho do mês!'".
- **Mensagens:** `Fetches FetchMessage` termina com **espaço** (o nome do item é colado depois): "=subject.The==subject.name=
  =verb:disparar= para pegar ". `CustomDeathVerb` "winks out of existence" → "some da existência num piscar".
  `CannotBeInfluenced` "=verb:are= insensible to your blandishments" → "=verb:é= insensível aos seus afagos".
- **Não traduzir** valores internos: `TinkerCategory="melee weapons"`, `Value="*noinherit"`, nomes de população.

## 4. Pesquisa de lore (wiki.cavesofqud.com, consultada em 2026-12-12)

O *Diaspora* saiu em acesso antecipado em 9/12/2026; a wiki ainda **não tem páginas** dos itens e criaturas do DLC
(weeater, wink dog, maw, cestus, moon ebber... buscas vazias). Para esses, a fonte de lore são as descrições do jogo.

| EN | O que é no jogo (wiki / descrição) | Proposta | Alternativa | Página da wiki |
| :--- | :--- | :--- | :--- | :--- |
| Diaspora | 1º DLC de expansão: "influxo de vida e cultura" em Qud; animais e plantas jogáveis. | — | — | *Diaspora* |
| Sunderlies / Pale Sea | Região de penhascos em favo a noroeste; a costa oeste dá no Mar Pálido (citados na vela-pipa e na sombrinha). | ver lote H | — | *Sunderlies* |
| weeater | (descrição) Monte de pelo movido a terra, quase só cabeça; "boca sem vergonha", dentes lascados de fósseis. | comilinho | papa-terra | — |
| wink dog | (descrição) Filhote que conjura poeira "do outro lado da sala"; ao latir, "o espaço-tempo gorgoleja". | cão-piscadela | cão piscante | — |
| E-Ros | Robô programado para amar o jogador; teletransporta-se para perto do líder em combate. | E-Ros | — | *E-Ros* |
| Esbear | Urso de ego extraordinário, mas **não** é do morfotipo Esper; usa Espelho Mental. | Esbear | Espurso | *Esbear* |
| Frondzie | Trepadeira piadista (pronomes xe); provoca alvos com zombarias. | Frondzie | — | *Frondzie* |
| Gloaming | Coruja em fase nula; revela segredos e às vezes assume forma de outra criatura. | Lusco-Fusco | Gloaming | *Gloaming* |
| Iopinax the Younger | Descendente do lendário bode de três cabeças de Athenreach. | Iopinax, o Jovem | o Moço | *Iopinax the Younger* |
| Moldfella | Fungo; o livro "Ballad of Fleshy" é escrito em fala quebrada. | Moldfella | Mofinho | *Moldfella* |
| important fish | Peixe-piloto de um mini-mecha-aquário pistoleiro; "relevância política". | peixe importante | — | *Important fish* |
| either / or | Dois "você" de outras linhas do tempo; falam em sussurros de Markov. | um / outro | isto / aquilo | *Either / or* |
| Ebenshabat | Robô de chapéu de aba larga; ensina receitas com geleia de starapple. | Ebenshabat | — | *Ebenshabat* |
| Lorent Epsome | Cavaleiro-fantasma templário (holográfico) com defeito; nome é paródia de *Lorem ipsum*. | Cavaleiro-Fantasma Errante | Cavaleiro-Espectro | *Lorent Epsome, Wraith-Knight Errant* |
| Man Opener | Besouro-de-fosso domesticado; "abridora de homens" (racha armadura). | Abre-Homens | manter | *Man Opener* |
| NaN-N/A | Robô serviçal de um "Rei da Lua" (livro "For Want of a Lune-Up"). | NaN-N/A | — | *NaN-N/A* |
| Snakelite / Uthabatafah | Minhoca-lanterna de marca comercial / rinox encolhido. | manter | — | *Snakelite*, *Uthabatafah* |

## 5. Decisões para o usuário

1. **either / or:** **um / outro** ("um também estende a mão... você jura que foi outro quem se mexeu primeiro"),
   **isto / aquilo** ou manter em inglês? ("ou / ou", como o *Ou-Ou* de Kierkegaard, deixaria os dois com o mesmo
   nome.) **Recomendo "um / outro".**
2. **Nomes de mascote com trocadilho em inglês:** traduzir **Man Opener → Abre-Homens** (eco de "abre-latas"),
   **important fish → peixe importante**, **Gloaming → Lusco-Fusco**, **slap stick → bastão-pastelão**; manter os nomes
   inventados (E-Ros, Esbear, Frondzie, Moldfella, Snakelite, NaN-N/A, Lorent Epsome, Ebenshabat...)? Alternativas:
   Esbear → "Espurso", Moldfella → "Mofinho". **Recomendo traduzir os quatro primeiros e manter o resto.**
3. **weeater:** **comilinho** (guarda o "pequeno comedor"), "papa-terra" ou manter "weeater"? A família vira
   comilinho atira-nozes / mordedor / matriarca. **Recomendo "comilinho".**
4. **Criaturas novas:** wink dog → **cão-piscadela** ou "cão piscante"; ingrown tugger → **puxador encravado**;
   jolly walker → **andarilho-alegre** ou "caminhante jovial". **Recomendo os primeiros.**
5. **Aumentos de animal:** maw → **bocarra** ou "mandíbula"; cestus → **cesto** (termo histórico, mas "cesto" também é
   cesta) ou "manopla de pata". **Recomendo "bocarra" e "cesto".**
6. **Únicos de Iber:** rondure garboard → **resbordo de redoma** (termo náutico exato) ou "escudo de redoma" (claro);
   moon ebber → **vazante-da-lua** (guarda a maré) ou "água-viva lunar". **Recomendo os primeiros.**
7. **Marca do Snakelite:** manter **Saf-T** (como "Snakelite") e traduzir o resto ("Lente Saf-T") ou adaptar para
   "Segur-T"? **Recomendo manter Saf-T.**
8. **Armas de "cudgel":** "love cudgel" → **clava do amor** (casa com a perícia Clava) ou "porrete do amor"; "tail club"
   → **porrete de cauda** (lote A: club = porrete). **Recomendo os primeiros.**

## 6. PetsPack1: arquivos por etapa e carregamento

### 6.1 O que cada arquivo contém

| Arquivo (em cada `Freehold_Pet_*`) | Quantos | Conteúdo | Etapa |
| :--- | :--- | :--- | :--- |
| `ObjectBlueprints.xml` | 18 | nome, descrição, armas naturais, itens (travesseiro, filactério), `PetResponse`, mensagens | **3 (este lote)** |
| `Mutations.xml` | 1 (E-Ros) | mutação oculta "Teleport To Leader" (nome, `BearerDescription`, descrição) | **3** |
| `Options.xml` | 1 (EitherOr) | texto da opção `OptionDLC1IncludeEitherRandomly` | **3** (ou junto da Etapa 4) |
| `PopulationTables.xml` | 2 (Ercolano, Moldfella) | só tabelas de objetos, **sem texto** | — |
| `Books.xml` | 18 | história de cada mascote (título + páginas) e 3 livros de falas aleatórias (`ERosProclamations`, `ErcolanoSitSayings`, `LyyRibbits`) | **5** |
| `Conversations.xml` | 17 (todos menos Hylaeus) | diálogos (EitherOr e Gloaming só têm `...` e tokens) | **5** |

Mascotes: E-Ros, Ebenshabat, EitherOr, Ercolano, Esbear, Frondzie, Gloaming, Herman, Hylaeus, ImportantFish, Iopinax,
LorentEpsome, Lyy, ManOpener, Moldfella, Nanna (NaN-N/A), Snakelite, Uthabatafah.

### 6.2 Como o PetsPack1 é carregado (para a pasta condicional `DLC_PetsPack1`)

- O jogo registra cada pasta de `StreamingAssets/DLC` como mod embutido (`ModManager.RefreshModDirectory(DLCPath,
  ModSource.Embedded)`), com o **ID do `manifest.json`** do DLC. IDs: *Diaspora* → `"Diaspora"`; PetsPack1 →
  **`"FreeholdGames_DLC_PetsPack1"`** (campo `"id"` minúsculo; o mapa `ModManager.ModMap` diferencia maiúsculas).
- `ModInfo` só carrega um diretório com `Dependency` se o mod dependido existe, está **ativado** e tem ordem de carga
  **menor** que a do nosso mod. O `manifest.json` do nosso mod já tem `"LoadAfter": ["Diaspora",
  "FreeholdGames_DLC_PetsPack1"]`.
- Entrada a acrescentar em `mod/TraducaoPTBR/manifest.json` → `Directories`:

```json
{ "Path": "DLC_PetsPack1", "Lang": "pt-BR", "Dependency": "FreeholdGames_DLC_PetsPack1" }
```

- `Core/Languages.xml` **não muda** (só declara o idioma `pt-BR`; não há `Dependency` em `Languages.xml` no jogo nem no
  mod).
- ⚠️ O `HANDOFF.md` (linha da Etapa 3) cita `"Dependency": "PetsPack1"`: **está errado**, o ID é
  `FreeholdGames_DLC_PetsPack1`.
- Os arquivos da pasta seguem o padrão de `DLC_Diaspora`: `<objects Lang="pt-BR" Encoding="utf-8">` com
  `<object Name="..." Load="Merge">`; a mutação em `<mutations Lang="pt-BR">` como em `DLC_Diaspora/Mutations.xml`.
