# Etapa 3 — Plano de lotes (2026-12-12)

Volume restante: ~7.400 textos (já excluídos `Liquids`, `Items.Cybernetics`, `Items.MutationEquipment`,
`PhysicalPhenomena`). A divisão é feita por `tools/etapa3_lotes.py`, que grava a lista de objetos de cada lote em
`.decomp/etapa3_lotes/<lote>.tsv` (fora do Git: contém o texto original do jogo).

Fluxo de cada lote: **(1)** levantar os termos principais e pesquisar o lore na wiki → `docs/ETAPA3_LOTE_<X>_PROPOSTA.md`;
**(2)** o usuário aprova → termos vão para `GLOSSARIO.md` seção 7; **(3)** traduzir (agentes em paralelo, um arquivo
por lote) com `<xtagGrammar Gender="M|F|MP|FP">` em cada objeto; **(4)** validar, instalar, testar no jogo.

| Lote | Conteúdo | Origem | Objetos / textos | Arquivo(s) do mod |
| :--- | :--- | :--- | :--- | :--- |
| **A — Armas e materiais** | armas corpo a corpo, à distância, arremesso, granadas, pedras, munição; materiais (bronze, carbide, fullerite...); nomes de item desconhecido; modificações de item | `Items` (até "End thrown weapons"), `Data`, `Mods` | 414 / ~860 | `Base/Items.Armas.xml`, `Base/Data.xml`, `Base/Mods.xml` |
| **B — Armaduras e escudos** | corpo, costas, cabeça, rosto, braço, mãos, pés, flutuantes, escudos, armaduras únicas e faces de sultão | `Items` (Body → End Armor) | 240 / 622 | `Base/Items.Armaduras.xml` |
| **C — Artefatos e utensílios** | tônicos, células de energia, luzes, remédios, sucata, ferramentas, bugigangas, gemas, figurinhas, cartões, recipientes, livros (títulos), relíquias-base | `Items` (resto) | 330 / 522 | `Base/Items.Artefatos.xml` |
| **D — Criaturas: espécies** | animais, robôs, objetos animados, snapjaws, trolls, svardym, weeps, querubins, golens, girshlings, nefilim, sopas, goatfolk, mecha templário... | `Creatures` (seções genéricas) | 759 / 1.418 | `Base/Creatures.Especies.xml` |
| **E — Criaturas: povoados e NPCs** | Joppa, Kyakukya, Bey Lah, Ezra, Grit Gate, Six Day Stilt, Naphtaali, mercadores, cultistas da Tumba, Mecanimistas, Templários, hindren, Bethesda Susa... | `Creatures` (seções de lugares) | 347 / 803 | `Base/Creatures.Povoados.xml` |
| **F — Flora, fungos e comida** | plantas e fungos (criaturas), colheitas, partes de açougue, pastas, charque, tônicos coagulados, cadáveres | `Foods`, `Creatures` (plantas/fungos), `Items` (cadáveres) | 182 / 473 | `Base/Foods.xml`, `Base/Creatures.Flora.xml`, `Base/Items.Cadaveres.xml` |
| **G — Mobília** | relicários, placas de mercador e de vila, mobília tecnológica, estátuas, sarcófagos, portões, portas | `Furniture` | 445 / 972 | `Base/Furniture.xml` |
| **H — Terreno e lugares** | paredes, gemas de parede, armadilhas, estalagmites, corais, mapa-múndi (biomas), **nomes de lugares**, widgets | `Walls`, `ZoneTerrain`, `WorldTerrain`, `Widgets`, `Biomes`, `Worlds` | 336 / ~785 | `Base/Walls.xml`, `Base/ZoneTerrain.xml`, `Base/WorldTerrain.xml`, `Base/Widgets.xml`, `Base/Biomes.xml` |
| **I — Objetos ocultos (fim de jogo)** | Fuso, criaturas da Coda, cargueiro estelar, Arca do Norte, estação espacial... (spoilers) | `HiddenObjects` | 310 / 657 | `Base/HiddenObjects.xml` |
| **J — DLCs** | objetos do *Diaspora* (itens, criaturas, terreno, dados) + 57 mascotes do *PetsPack1* (só nomes/descrições; diálogos e livros → Etapa 5) | `DLC/Diaspora/Objects`, `DLC/PetsPack1` | ~140 + 57 | `DLC_Diaspora/*.xml`, `DLC_PetsPack1/` (pasta nova, `Dependency`) |

**Dono de cada vocabulário compartilhado** (para os lotes não divergirem): materiais e nomes de arma → A; peças de
armadura → B; espécies de animais/monstros → D; espécies de plantas e fungos → F; papéis/títulos de NPC e nomes de
grupos (Mecanimista, Templário...) → E; **nomes de lugares** → H. Um lote que use termo de outro escreve "ver lote X".

## Situação das propostas (atualizado 2026-12-14)

**TODAS AS 10 PROPOSTAS (A–J) APROVADAS PELO USUÁRIO em 2026-12-14** e termos consolidados em `docs/GLOSSARIO.md` seção 7! Todos os conflitos abaixo foram resolvidos. Pronto para a fase de tradução dos lotes.

**Conflitos entre lotes a resolver na aprovação:**
- ~~`psychal` (palavra inventada): "psical" (A, H) × "psíquica" (F, "psychal gland").~~ **Resolvido (2026-12-14, Lote A): `psical` em todo o projeto.**
- ~~`rondure`: o glossário já fixou **Redomas** (Iber) e o J segue ("resbordo de redoma"); o B propõe "orbe" para
  silver/dream rondure (esfera usada no rosto). Decidir se o objeto esférico vira "orbe" ou "redoma".~~ **Resolvido (2026-12-14, Lote B): `orbe` para objetos esféricos; `Redomas` exclusivo para Iber (e J).**
- ~~120 espécies comuns caíram no lote E (seções "POINTER"/"Naphtaali" do blueprint): o E pôs sugestões em anexo; o D
  é o dono — conferir que os nomes batem antes de traduzir.~~ **Resolvido (2026-12-14, Lote E): Anexo aprovado e alinhado com D/F/A (`rinox`, `voider`, `crocodilo-sultão`, `minadora Mk III`, `focinho-de-bala de duas cabeças`).**
- ~~Holy Rhombus / Great Machine (B, E, I) e Wraith-Knight, cresh (E, I, D): já alinhados entre si, conferir.~~ **Resolvido (2026-12-14): `Holy Rhombus` → Losango Sagrado; `Great Machine` → Grande Máquina; `Wraith-Knight` → Cavaleiro-Fantasma; `cresh` → creche.**

**Achados técnicos (para a fase de tradução):**
- **Bug da Etapa 4 (confirmado no código, não testado):** `Strings.Etapa4.Parte1.xml` traduz a preposição padrão do
  recipiente "in" → "dentro"; `Container.cs` compara `Preposition == "in"` para o título "Abrindo/Examinando", então
  todo baú sai "Examinando". A frase "Não há nada =preposition=." também ficou sem complemento.
- `Worlds.xml` (~411 nomes de zona) não estava em nenhum lote → entra no **H**.
- Patches C# necessários: adjetivo de bioma entra antes do nome da zona; marcos de vila com "the"/"a" fixos no código;
  texto fixo em `CyclopeanPrism.cs`.
- **Gênero de criaturas com sexo sorteado** (mamíferos, aves, snapjaws, goatfolk...): artigo vem da palavra e
  pronome do sexo ("a salamandra... ele"). Decisão no lote D. O motor de nomes resolve `{g:...}` no nome inteiro
  (`PortugueseDescriptionBuilder.ToString`); falta testar caminhos que mostram o nome cru (facções, covis).
- PetsPack1: 18 pastas; ID de dependência real **`FreeholdGames_DLC_PetsPack1`** (não "PetsPack1").
- Textos já traduzidos a acertar quando os termos forem aprovados: "teletransportador reativo" → recoiler aprovado
  (`Strings.Fixas.Parte4.xml`); "tônico {{blaze|blaze}}" (`Strings.Etapa4.Parte1.xml`); "charnecas" (starship moor);
  "Exhaustiers' Guild" em inglês; "Six Day Stilt" em inglês num texto da Etapa 4.
- O `.example` do jogo agora é da versão **2.0.213.22** (o HANDOFF registrava 213.19/213.20): conferir strings novas.

Também entram na Etapa 3 (vistos nos objetos): verbos de dados (`PassByVerb`, `DeathVerb`...) → `Strings.DidX.xml`;
`Says`/`Chat` curtos de criaturas; tags `HeroNameTitle*`, `SacredThing`, `WorshippedAs` (alimentam a Etapa 6: traduzir
com a forma que o gerador vai usar). Livros: aqui só o título do objeto; o texto é Etapa 5.
