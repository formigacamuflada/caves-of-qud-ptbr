# HANDOFF — Contexto para o próximo agente

> Leia isto primeiro. Depois leia `README.md` e `docs/GLOSSARIO.md` (terminologia obrigatória).
> Este arquivo é a fonte única do estado do projeto: substitui o antigo plano/varredura do Antigravity (no histórico do Git).
> Mantenha este arquivo atualizado ao terminar cada sessão de trabalho.

## 0. ▶ Próxima sessão — por onde começar (atualizado 2027-01-01)

0. **`v1.0.2` publicada na Oficina da Steam e no GitHub — repositório agora PÚBLICO (2027-01-01):** reúne todas as correções de 2026-12-24 (Claude) e 2026-12-25..31 (Antigravity; ver seção 5). Publicada no item `3861474014` via `tools/publish_steam.ps1` com `-ComDescricao` (`Committing update...Success.`), Releases `v1.0.1` e `v1.0.2` (`Latest`) criadas no GitHub via `gh`, histórico Git reescrito para o e-mail `noreply` (`75371809+formigacamuflada@users.noreply.github.com`) e repositório aberto como `PUBLIC`. Para próximas versões (`v1.0.3+`), usar `tools/publish_steam.ps1 -Usuario jhdplays -ArquivoNota <arquivo_utf8_bbcode.txt> -ComDescricao` (suporta acentos, quebras de linha e BBCode `[b]`/`[list][*]`, em linguagem amigável ao jogador) e criar a GitHub Release via `gh release create`. A etiqueta `manifest_version` só muda no envio pelo jogo.
1. **RELEASE `v1.0.0` PRONTO! TODAS AS 6 ETAPAS (Base `2.0.213.26` + *Diaspora* + *Pets of Harvest Dawn*) 100% CONCLUÍDAS, TESTADAS IN-GAME, VALIDADAS (`0` erros), COMPILADAS (`0` erros e `0` avisos) E INSTALADAS (`143` arquivos sincronizados)!**
   - **100% de cobertura em `2.0.213.26`:** `Strings.example.xml` (**6.244/6.244**), `Strings.Conversations.example.xml` (**4.572/4.572**), `Strings.appendix.example.xml` (**14/14**), `Books` (**53/53** + **21** *PetsPack1* + *Heranças de Qud*), `Quests` (**28/28**), `Manual` (**12/12**), `Tutorial` (**148/148**), `Factions` (**73/73**), `ChiliadFactions` (**77/77**), `SparkingBaetyls` (**8/8**), `Relics` (**102** mapeamentos sincronizados com `spice.itemTypes`), `Naming` (**364** templates/valores; sílabas alienígenas originais preservadas), `HistorySpice.jsonc` Base (**5.804** strings em 3 JSONs com `=`) + *Diaspora* (`PlantStarch`/`PlantLignin`), e **Corpus de Markov PT-BR** (`Base/LibraryCorpus.pt-BR.json`, **35.357 palavras** = 51 livros traduzidos de Qud + *Os Sertões: A Terra III–V* + *A Filosofia da Natureza dos Naturalistas* de Antero de Quental).
   - **Acabamento de lançamento `v1.0.0` (2026-12-23):** zerados todos os 4 avisos `CS0618` de compilação C# (`PortugueseConversationPatches.cs:909` migrado para `GetDisplayName`, `PortugueseTokenPatches.cs` migrado para `PortugueseVerbs.ForObject`), removido atributo obsoleto `Load="Merge"` em `DLC_Diaspora/EmbarkModules.xml` (eliminando `MODWARN` do `Player.log`), habilitada seleção de gênero e pronomes (`Gender.EnableSelection` / `PronounSet.EnableSelection`) automaticamente quando `pt-BR` está ativo (`PortuguesePronounLabels.cs` + `Base/PronounSets.xml`), traduzidos os 6 rótulos fixos da tela de Mods (`Versão:`, `Tamanho:`, `Local:`, `Voltar`, `Salvar e Recarregar`, `Desfazer`), `manifest.json` atualizado para **`1.0.0`** com capa ilustrada **`preview.png`** (`512×512`, estilo Moebius/Qud com bandeira do Brasil), `README.md` e `docs/PROMPT_PROXIMA_SESSAO.md` atualizados para 100%, apresentação `docs/APRESENTACAO_CAVES_OF_QUD_PTBR.pdf` atualizada para **13 páginas** (bandeira do Brasil em destaque na capa, página 12 dedicada à Etapa 6 e vitrine da capa `preview.png` na página 13), script `tools/package_release.ps1` + pacote `dist/TraducaoPTBR-v1.0.0.zip` gerados, e tag **`v1.0.0`** + Release publicadas no GitHub.
   - **Validação & deploy:** `validate_mod.py` `[SUCESSO]` (`6 JSONs`, `112 XMLs`, `13.052 <string>`, `0` erros), `verify_compile.ps1` `[OK]` (`0` erros, `0` avisos), `deploy_mod.ps1` `[OK]` (`143` arquivos sincronizados).
2. **Links oficiais publicados (`v1.0.0`) & próximos passos:**
   - **Oficina da Steam (`WorkshopId: 3861474014`, `mod/TraducaoPTBR/workshop.json` versionado):** https://steamcommunity.com/sharedfiles/filedetails/?id=3861474014
   - **GitHub Release (`v1.0.0`):** https://github.com/formigacamuflada/caves-of-qud-ptbr/releases/tag/v1.0.0
   - **Manutenção:** polimento contínuo com eventuais novos prints de jogabilidade longa ou adaptação para futuras atualizações do *Caves of Qud* (ao lançar nova versão, `deploy_mod.ps1` agora preserva `workshop.json` automaticamente para atualizar a mesma página da Oficina).
3. **Outras pendências menores / decisões registradas:**
   - **Unidade de peso (`lb` vs `kg`):** o usuário decidiu **deixar em `lb` por enquanto** (2026-12-22).
   - Aguardando confirmação de crédito da 1ª pessoa consultada no parecer de linguagem neutra (`README.md`).
   - Conferir de passagem no jogo: `saliência escarpada`, membro decepado novo em combate e implante cibernético (e reteste opcional de `reshephgospel` sem `"an"`, `nenhum bit`, `chip de perícia`). *(Já confirmados nos prints de 2026-12-23: `Histórias de Sultões > Resheph` e `-conhecido pelos aldeões de Joppa`.)*
4. Fluxo de trabalho: o usuário testa e manda prints/`Player.log` → classificar etapa + corrigir → `python -I -X utf8 tools\validate_mod.py` (+ `tools\verify_compile.ps1` se mexer em C#) → `tools\deploy_mod.ps1` → registrar em `docs/BATERIA_DE_TESTES.md` → commit + push **só quando o usuário pedir**. O jogo só carrega o mod ao ABRIR.

## 1. Estado atual

| Etapa | Situação |
| :--- | :--- |
| 1 — Fundação, motor C#, menu e criação de personagem | Concluída e testada (+ atualização *Diaspora* `2.0.213.26` e Sistema Elu `ê/ês`, `ile`, `ilo`) |
| 2 — Mutações, perícias, habilidades, cibernética e interface | Concluída e **testada no jogo** (+ `Fangs`/`Envenom` da `2.0.213.26`) |
| 3 — Mundo material (itens, criaturas, terreno) | Concluída e **testada no jogo** (+ Partes do Corpo `Bodies.xml` + `PortugueseBodyPartPatches.cs` aprovadas) |
| 4 — Conjugação verbal e logs de combate | Concluída e **testada no jogo** + motores de mensagens fixas, efeitos, textos flutuantes, morte |
| 5 — Diálogos, missões, livros, manual e DLC *PetsPack1* | **Concluída (10/10 lotes, 100% cobertura) e testada no jogo (Rodadas 1–5 + `Player.log` limpo); enviada para `origin/main` (`0c1a64f`)** |
| 6 — História procedural, nomes, facções, Markov | **Concluída (7/7 lotes, 100% cobertura), testada in-game (24 prints + `Player.log` limpo), validada, compilada, instalada (`142` arquivos) e enviada para `origin/main`** |

### Escopo de cada etapa (arquivos do jogo e volume)

Fontes em `...\StreamingAssets\Base\ExampleLanguage\` (salvo indicação). Linhas aproximadas.

| Etapa | Arquivos | Volume |
| :--- | :--- | :--- |
| 3 — Mundo material | `Items` (4.051), `Creatures` (4.377), `Furniture` (1.886), `HiddenObjects` (1.301), `Walls` (679), `Foods` (626), `ZoneTerrain` (496), `Data` (481), `Liquids` (370), `WorldTerrain` (271), `Mods` (69), `Widgets` (61), `Biomes` (59) + *Diaspora* `Objects/` (Items, Creatures, Terrain, Data) + *PetsPack1* (18 pastas, 57 XMLs; pasta condicional a criar com o ID de dependência `FreeholdGames_DLC_PetsPack1`) + `Worlds` (nomes de zona) | ~16.000 (≈7.400 textos; lotes em `docs/ETAPA3_PLANO_LOTES.md`) |
| 4 — Verbos e mensagens | `Strings.example.xml`, contextos que não são das Etapas 5/6 (3.689 strings) → `Base/Strings.Etapa4.Parte1..6.xml` | feito |
| 5 — Campanha | `Strings.Conversations` (15.992), `Books` (1.860), `Manual` (565), `Quests` (345) + strings com contexto Quest/Conversation/Book/Journal/Tutorial (~280) | ~19.000 |
| 6 — Procedural | `HistorySpice.jsonc` (Base) + `HistorySpice.jsonc` do *Diaspora*, `Naming` (4.453), `Factions` (108), `ChiliadFactions` (181), `Relics` (75), `SparkingBaetyls`, `Corpus/` (livros de Markov), `Genders.xml` (pronomes de NPC) + strings com contexto HistoricEvent/Naming/Faction/Cooking/Gospel/KithAndKin (~1.230) | ~10.000 + corpus |

Já feitos fora da etapa "natural": `Items.Cybernetics.xml` e `Items.MutationEquipment.xml` (excluir na Etapa 3);
`PhysicalPhenomena.xml` (gases, Etapa 2).

### Pronomes e gêneros de NPCs (lembrete do usuário, 2026-12-11)

O jogo tem dois sistemas, e ambos aparecem em mensagens, descrições e diálogos via tokens (`=x.they=`, `=x.its=`, `=x.himself=`, `=x.personTerm=`...):
- `Base/PronounSets.xml` (5 conjuntos): jogador, jogador plural e neopronomes sie/hir, xe/xem, ze/zir.
  **Já traduzido** (Etapa 1, `Base/PronounSets.xml`: você/vocês; elu/delu, ilu/dilu).
- `Base/Genders.xml` (13 gêneros) — **NÃO está no `ExampleLanguage`** e as palavras não estão na tabela de strings:
  neuter (it), nonspecific (they singular, *PseudoPlural*), neuterperson, male, female, plural, collective, males, females,
  **hindren male/female, hartind** (3º gênero dos hindren, they), **elverson** (ey/em/eir). Cada gênero traz também
  termos de tratamento usados em diálogos: PersonTerm (man/woman/person), ImmaturePersonTerm (boy/girl/faun),
  FormalAddressTerm (friend, "my doe", buck), OffspringTerm, SiblingTerm (sib), ParentTerm (progenitor).
- Wiki: página "Gender and Pronouns" (https://wiki.cavesofqud.com/wiki/Nonspecific). O deus símio Oboroqoru usa it/its fora desses arquivos.

**Implementado (2026-12-11), decisões no GLOSSARIO.md seção 6:**
- `Core/CSharp/PortuguesePronounPatches.cs`: patch nos tokens de pronome (=x.they/them/its/theirs/itself=) e de termos
  (=x.personTerm/siblingTerm/formalAddressTerm/...=). Só atua no que vem do `Genders.xml`; o que vem do `PronounSets.xml`
  (jogador, neopronomes) é traduzido pelo XML. Coisas "it" recebem ele/ela pelo gênero da palavra.
- `PronounSets.xml`: ze/zir → el/del (sie → elu, xe → ilu, mantidos).
- `Core/CSharp/PortugueseConcordReplacer.cs`: token de concordância `=x.gen:o:a:e=` (ferido/ferida/feride; plural automático
  ou `=x.gen:o:a:e:os:as=`; formas irregulares `=x.gen:bom:boa:boe=`). `player` é alvo global (funciona sem token de sujeito).
  **Aplicado em 2026-12-11** (~114 ocorrências): Etapa 4 (Partes 1-6), DamageTypes, Tutorial, ActivatedAbilities.
  Regras: em descrições de habilidade o token vai dentro de `<gametext>`; neutro estranho → reescrever ("morto" → "abatido",
  "vítima fatal"); grupo misto → masculino plural genérico.
  **Ficou no masculino (sem alvo garantido):** rótulos de efeito/status ("{{K|cego}}", "*estonteado*", níveis de ferimento),
  `EffectsDetails.xml` (não confirmado que `<p>` processa tokens), `BehaviorDescription` de implantes (reescrito sem gênero),
  e descrições exibidas na criação de personagem (Skills, Mutations, HiddenMutations, Subtypes): lá o jogador ainda não
  existe e `=player.gen=` pode sair cru. Testar no jogo antes de estender.

**Levantamento de NPCs (2026-12-11, `Creatures.xml` + PetsPack1):** pronomes fixos ou sorteados por tag
`Gender` / `PronounSet` / `RandomGender` / `RandomPronounSet`. Decisão do usuário (implementada em
`PortuguesePronounPatches.cs`, `PortugueseGender.KindOf/Formas`): conjuntos que não vêm do Genders.xml são identificados
pelo pronome inglês — xe → ilu, ze → el, sie → elu, **qe/qem/qyr e os gerados ("generate") → elu**,
**"He" com maiúscula (divino, Oboroqoru) → Ele/Dele/Si Mesmo** com maiúscula. Os já traduzidos pelo XML ficam intactos.
Roteiro de teste com os NPCs acessíveis cedo: `docs/BATERIA_DE_TESTES.md`, seção 5.

**Pesquisa (2026-12-11) — linguagem neutra em PT-BR, para decidir os pronomes:**
- Não há norma oficial. O **sistema elu** (elu/delu/nelu; artigo le/ume; possessivo sue; terminação -e: amigue, cansade) é o mais
  difundido na escrita e foi o usado na localização oficial PT-BR de **Baldur's Gate 3** (Altagram). O segundo mais comum é o
  **sistema ile** (ile/dile, mesmas terminações -e). Formas com "x"/"@" são desaconselhadas (leitores de tela).
- Prática de BG3: um sistema só, aplicado com coerência; "todes" só quando todos são não binários; vocativo de grupo no
  masculino plural; artigos omitidos quando possível para fluidez.
- Não existem equivalentes padronizados para os neopronomes ingleses (xe, ze, sie, ey): qualquer mapeamento é escolha do projeto.
- No jogo, `Genders.xml` e `PronounSets.xml` vêm com `EnableGeneration="false"`: NPCs comuns recebem os gêneros padrão; os
  neopronomes aparecem quando o jogador os escolhe ou por opção/mod. O impacto maior está em "they" singular, hindren e elverson.
- Fontes: altagram.com (localização inclusiva de BG3 em PT-BR); uwm.edu (guia de Cristiane Soares, Harvard, 2021);
  simple.wikipedia.org "Elu (Portuguese pronoun)"; manual de linguagem neutra da USP (edisciplinas.usp.br).

### Tokens próprios do mod e substituição de tokens do jogo (descoberto em 2026-12-11)

`VariableReplacers.LoadReplacers` percorre `ModManager.ActiveTypes`: o mod pode criar tokens com
`[HasVariableReplacer(Lang = "pt-BR")]` + `[VariableReplacer("chave")]` em métodos `public static string X(VariableContext, GameObject)`
(namespace `XRL.World.Text.Delegates`). Com `Lang`, o token só existe em pt-BR. Com `[HasVariableReplacer(Lang = "pt-BR", Override = true)]`
o mod **substitui um token do jogo** só em português. Caminho recomendado para eliminar os tokens que hoje geram inglês
(`=x.is=`, `=x.its=`, `=x.name's=`, `=x.indicativeDistal=`, `=x.this=`, `=x.it.does=`, direções...), em vez de reescrever
texto a texto. Chave duplicada sem Override só gera aviso no log (não quebra).

### Ferramentas de depuração do jogo
`Options.xml` do jogo tem `OptionDebugTranslations` e `OptionDebugStringTableMisses`: ligadas, gravam no `Player.log`
(`%USERPROFILE%\AppData\LocalLow\Freehold Games\CavesOfQud\Player.log`) cada string exibida que não está na tabela.
É o melhor jeito de achar o que falta depois de cada etapa.

### Código do jogo (consulta)
Código descompilado do jogo em `.decomp/` (fora do Git, nunca publicar). **Desde 2026-12-11 o agente pode rodar o
`ilspycmd`** (autorizado pelo usuário). Instalado como ferramenta global do dotnet (`dotnet tool install -g ilspycmd`,
v11.2, roda no .NET 10): `& "$env:USERPROFILE\.dotnet\tools\ilspycmd.cmd"` (é `.cmd`, não `.exe`).
**O jogo inteiro já está descompilado em `.decomp/full/`** (um arquivo por tipo, pastas por namespace; ex.:
`.decomp/full/XRL.World.Parts/Pettable.cs`) — use `grep` ali antes de descompilar algo. Se o jogo atualizar, regenere:
`ilspycmd -p -o .decomp\full -r <Managed> <Managed>\Assembly-CSharp.dll` (Managed = `...\Caves of Qud\CoQ_Data\Managed`).

### Mensagens montadas com verbo inglês (DidX) — implementado em 2026-12-11
`Messaging.XDidY / XDidYToZ / WDidXToYWithZ` (chamadas por `DidX`, `DidXToY`, `XDidYToZ`...) montam ~500 mensagens no
código com verbo/preposição/complemento em inglês ("You pet X.", "X dies!", "X is stunned!"). Não passam pela tabela de
strings. `Core/CSharp/PortugueseDidXPatches.cs` intercepta os três métodos em pt-BR, procura a frase na tabela
`Base/Strings.DidX.xml` (contexto `DidX`; ID = frase inglesa sem sujeito, `[obj]`/`[iobj]` no lugar dos objetos, `*`
coringa) e monta a frase com os tokens do motor. Sem entrada → sai o inglês e o `Player.log` registra
`Context="DidX" ID="..."` (com a opção de strings ausentes ligada). Regras completas no comentário do XML.
Verbos vindos de dados (tags `DeathVerb`, `CustomDeathVerb`, `passByVerb`, `SpawnVerb`, `ActivateVerb` de power switches)
entram como chave do mesmo jeito: traduza-os nessa tabela ao fazer a Etapa 3.

Histórico de quem fez o quê: `git log`. Roteiro de teste no jogo: `docs/BATERIA_DE_TESTES.md`. O usuário testa no jogo e manda prints; os problemas vistos
nos prints são a principal fonte de correções.

## 2. Como trabalhar

- **Fontes do jogo** (Steam v2.0.213.26):
  `C:\Program Files (x86)\Steam\steamapps\common\Caves of Qud\CoQ_Data\StreamingAssets\`
  - `Base\ExampleLanguage\*.example.xml`: modelos oficiais de localização. O prefixo `▶` marca cada texto a traduzir.
    A tradução copia a estrutura, com raiz `Lang="pt-BR" Encoding="utf-8"` e sem nenhum `▶`.
  - `DLC\Diaspora\...`: arquivos crus, sem `.example`. Gere a tradução no esquema do `.example` equivalente do jogo
    base e copie só os atributos exibíveis (DisplayName, Description, Short, BearerDescription...), nunca os dados de jogo.
- **Pastas do mod:** `mod\TraducaoPTBR\Base` (jogo base), `DLC_Diaspora` (carregada só com o DLC), `Core` (Languages.xml + C#).
  O jogo carrega os XMLs pela tag raiz, então um conteúdo pode ser dividido em vários arquivos
  (ex.: `ActivatedAbilities.xml` + `ActivatedAbilities.Part2.xml`).
- **Antes de cada commit:** `python -I -X utf8 tools\validate_mod.py` deve dar [SUCESSO].
- **Instalar no jogo:** `powershell -ExecutionPolicy Bypass -File .\tools\deploy_mod.ps1`. O jogo não lê o repositório,
  só a pasta `AppData\LocalLow\Freehold Games\CavesOfQud\Mods\TraducaoPTBR`; reinstale após cada mudança.
- **Código C#:** `tools\verify_compile.ps1` compila contra as DLLs do jogo.
- **Strings em falta:** com a opção `OptionDebugStringTableMisses` ligada no jogo, o `Player.log` lista o que falta traduzir.
- **Contexto e lore:** antes de fixar um termo delicado, pesquise na wiki oficial (wiki.cavesofqud.com) e registre a
  justificativa no glossário. O usuário valoriza escolhas que respeitam o lore (ex.: Nerve Poppy era "Analgesia" →
  "Papoula dos Nervos"; as Rondures de Iber são "Redomas", logo domecast → "astrolábio de redoma").
- **Decisões de termo:** quem decide é o usuário. Proponha opções e registre a escolha no glossário.

## 3. Armadilhas técnicas já descobertas

1. **Listas duplicam:** elementos filhos repetidos (`<line>`, `<extra>`, `<p>` de `opening`) são ACRESCENTADOS ao original,
   a menos que o elemento pai tenha `Load="Replace"`. Ver `Base/Origins.xml` e `DLC_Diaspora/Locomotions.xml`.
2. **Nomes que não vêm do arquivo "óbvio":**
   - Mutações com variante (Chifres, Bico, Ferrão, Garras Escavadoras) mostram o DisplayName/`VariantName` de objetos
     do bloco "Mutation equipment" do `Items` → `Base/Items.MutationEquipment.xml`.
   - Gerações de gás usam a tag `GasGenerationName` do gás → `Base/PhysicalPhenomena.xml`.
   - No Diaspora, cada genótipo redeclara suas vocações (`<subtypes>` com ícone próprio) e o jogo preenche o nome com o
     identificador inglês ("Apostle") ou com um nome próprio ("Prophet", "Wallflower"). **Não declare `<subtypes>` em
     arquivos de idioma**: eles são lidos como dado e criam blocos de vocação duplicados, sem ícone (quebrou a criação de
     Animal/Planta Mutante até 2026-12-11). A tradução é feita por `Core/CSharp/PortugueseChargenPatches.cs` depois da
     carga: nome da vocação base traduzida ou tabela `DLC_Diaspora/Strings.DiasporaChargen.xml`
     (contextos `Chargen Subtype Override` "Genótipo:Vocação", `Chargen Subtype Selection Title`, `Chargen Subtype Class`).
3. **`DisplayName` implícito:** o gerador do `.example` cria `DisplayName` a partir do `Name` (ex.: todo `<statline>`).
   Nos arquivos crus do Diaspora, inclua `DisplayName` traduzido mesmo quando a origem não o tem.
4. **Tokens `=...=`:** a chave (antes do primeiro `:`) não muda; o argumento depois do `:` é texto exibível e DEVE ser
   traduzido (`=number.pluralize:square=` → `=number.pluralize:quadrado=`). O validador compara só a chave.
5. **Verbos (Etapa 4):** nos tokens, escreva o verbo em português na 3ª pessoa do singular: `=subject.Does:sofre=`,
   `=object.verb:cai=`, `=x.verb:ganha:perde=`. O motor (`Core/CSharp/PortugueseVerbPatches.cs`) gera o plural quando o sujeito
   é plural. O "singular they" fica no singular. Verbos em inglês (textos não traduzidos) seguem a regra original do jogo.
   Tokens do jogo **redefinidos em português** pelo motor (`PortugueseTokenPatches.cs`, `PortuguesePronounPatches.cs`) e que
   portanto PODEM ser usados nos textos: `=x.is=` (→ está/estão), `=x.itis=`/`=x.ithas=` (→ ele está / ela tem),
   `=x.it.does:verbo=` (→ ele/você + verbo PT), pronomes (`=x.they/them/itself=`), `=x.its.item#obj=` (→ sua espada / seus espinhos),
   demonstrativos (`=x.this=`/`=x.that=` → este/esta/estu, aquele/aquela/aquelu), `=x.one.of.those=` (→ um desses),
   todas as direções (`=x.to.the.direction=`, `=dir.direction.expanded=`... → ao norte, do norte dela, para cima, L/O/C/B).
   Para "ser" (identidade) use `=x.verb:é=`; `=x.is=` dá "está".
   **Continuam proibidos:** `=x.name's=` / `=x.the.name's=` (possessivo inglês "X's"; reescreva "de =x.the.name="),
   `=x.its=` solto antes de substantivo (dá "seu" sem concordar; prefira `=x.its.item#obj=` ou "seu/sua" escrito).
   **Contrações:** escreva "de =x.the.name="; o motor contrai na tela (`PortugueseMessagePatches.cs`).
6. **Unidades:** escreva-as no singular (`Unit="rodada"`); o motor pluraliza via `PortugueseGrammarPatches.cs`.
7. **Cores:** `{{rules|Aumento de <stat .../>}}` é válido; a cor envolve o elemento filho.
8. **Ordinais:** o motor gera `23º`. A fonte do jogo desenha o `º` parecido com `°`, mas está certo.
9. **Títulos de origem:** a barra de navegação da criação de personagem mostra só a 1ª linha do `<title>`.
   Decisão do usuário: a palavra que distingue vem em destaque na 1ª linha (`{{G|colinas}}&#xA;ermos`), como no original.
10. **Contexto das strings:** uma `<string Context="X" ID="Y">` só vale para aquele contexto. O mesmo texto pode ser
    pedido por outro código com outro Context (ex.: "Bask" de plantas do Diaspora) e cair no inglês. Para nomes curtos
    e inequívocos, crie também uma entrada sem `Context`.

## 4. Pendências conhecidas

- **Etapa 3 (iniciada em 2026-12-12):**
  - **Motor de nomes feito:** `Core/CSharp/PortugueseDescriptionBuilder.cs` (via `TranslatorPortuguese.CreateDescriptionBuilder`,
    o mecanismo oficial do jogo): adjetivo DEPOIS do nome (peso 300, entre o nome e as cláusulas), honoríficos antes,
    `{g:o:a:e}` resolvido pelo gênero do objeto. ~47 adjetivos já traduzidos (Mod*, aceso, profundo...) receberam `{g:o:a:e}`.
    Pool do `GetDisplayNameEvent` trocado no Reset. **Ainda não testado no jogo.**
  - **Líquidos feitos (2026-12-12):** `Base/Liquids.xml` (27 líquidos, termos aprovados — GLOSSARIO seção 7) +
    `PortugueseLiquidPatches.cs` (misturas: nome + adjetivos, concordando com o líquido principal; mapa de gênero por
    slug) + modelos da tabela reordenados ("Get compound name", "Smeared liquid") + `{g:o:a:e}` em coberto/manchado.
    O construtor de nomes usa a palavra principal (PrimaryBase) para o gênero de coisas e os pronomes para criaturas.
    **Ainda não testado no jogo.** Próximo: testar ("água salgada", "babuíno molhado", "poça profunda") e planejar os
    lotes de itens/criaturas.
  - Ao traduzir `Items.example.xml`, exclua os objetos já feitos em `Base/Items.Cybernetics.xml` e `Base/Items.MutationEquipment.xml`.
  - Defina o gênero (`<xtagGrammar>`) dos itens.
  - Resolva a ordem "implante de X" (hoje o motor pode montar "X implante" por causa de `adjunctNounPost`).
  - Traduza os nomes de zona ("Hills, surface"), criaturas ("goat") e terreno ("marl").
  - **Adjetivo antes do nome e sem concordância** (visto no jogo em 2026-12-11): "um **profundo poça** de brackish water"
    (deveria ser "uma poça profunda"), "acesa torch", "emplumado gravado electric snail shell". Os adjetivos entram por
    `AddAdjective` (ex.: `Strings.Etapa4.Parte3.xml`, contexto `Liquid Volume - Pool swimming depth adjective` "deep" →
    "profundo", fixo no masculino) e o jogo os põe ANTES do nome (ordem inglesa). Resolver na Etapa 3 com patch na
    montagem do nome (adjetivo depois do substantivo) + concordância pelo gênero da palavra final (`=subject.gen=` ou
    `{g:o:a:e}`). Ligado à pendência "ordem adjetivo+nome" (`=adjectives.join=`) da Etapa 4.
- **Etapa 4 (testar no jogo e ajustar):**
  - Conferir no registro de mensagens: conjugação no plural ("Os girshlings sofrem"), contrações ("do snapjaw"), "Você ..." no início.
  - Partes do corpo (`=part.ordinalName=`) não têm token com artigo: as frases usam parênteses/dois-pontos. Um patch C#
    que gere "o braço esquerdo" permitiria reescrevê-las.
  - Gênero desconhecido: particípios/adjetivos ficaram no masculino (estonteado, congelado, quebrado...). Resolve-se na
    Etapa 3 com `<xtagGrammar Gender>` + algum token de concordância.
  - Contrações só ocorrem no registro e em janelas (`Popup.Show*`); em outras telas, "de o" pode aparecer.
  - Tokens que ainda geram inglês e ficaram por falta de alternativa: direções (`=x.direction.expanded=`, `from.its.direction`),
    `=x.An=`, `=number.all.these=`, `=adjectives.join=` (ordem adjetivo+nome), `=effect.being.effected#definite=`.
  - O mesmo `=verb=` às vezes é usado conjugado e "cru" (salto, açougue, implantar): os textos usam a 3ª pessoa nos dois casos.
  - Verbos definidos em objetos (Etapa 3: `fabricateVerb`, verbos de granada/implantação) devem vir na 3ª pessoa do singular.
  - Palavras que o jogador digita para confirmar: APOSENTAR, DESISTO, SAIR, ABRIR ARCA, ENCERRAR JOGO, DECOLAR.
  - **Mensagens fixas no código (3ª categoria) — motor implementado em 2026-12-11:** `AddPlayerMessage("You don't
    penetrate " + Defender.poss("armor") + ...)` etc. não passam pela tabela nem pelo DidX.
    `Core/CSharp/PortugueseFixedMessages.cs` (chamado no prefixo de `AddPlayerMessage`/`Popup.Show*`, antes das
    contrações) compara a mensagem com padrões da tabela `Base/Strings.Fixas.*.xml` (contexto `Mensagem Fixa`):
    `*` → `{1}..{n}`; `[hit]` = verbo inglês conjugado pelo jogo → `{v:acerta}` no valor (o motor conjuga no plural e
    usa "Você"). Sem concordância de gênero (não há objeto sujeito) e sem tokens `=...=`. Mensagem inglesa sem padrão
    vai ao `Player.log` como `Context="Mensagem Fixa"`. Levantamento automático (~533 padrões) gerado do `.decomp/full`
    por script; casos que ele não pega (`Does(` sem objeto, `Poss(`, TextBuilder) ficam em `Strings.Fixas.Manual.xml`.
    Fora do alcance (não são mensagens): barra de mira "Fire Missile Weapon" (`PickTargetWindow.currentText`),
    "Engagement style:" (`Brain.cs`, sufixo da descrição) — precisam de patch próprio.
  - **DidX (`Strings.DidX.xml`):** ~56 chamadas com complemento calculado ficaram em inglês (ver `Player.log`).
    As de combate dependem das **partes do corpo** ("chop off the snapjaw's left arm"): os nomes vêm de `Bodies.xml`,
    que, como o `Genders.xml`, não está no `ExampleLanguage` — precisa de patch C# (nomes + artigo) antes.
  - **Títulos fixos do layout das telas** (texto gravado no componente, ex.: "SECONDARY ATTRIBUTES", "RESISTANCES"):
    `PortugueseScreenLabelPatch` (prefixo em `UITextSkin.Apply`) + tabela `Rótulo de Tela` em `Strings.Efeitos.xml`.
    Para outro título fixo, basta acrescentar uma linha com o texto exato.
  - **⚠️ Decisão pendente — jogador com conjunto de pronomes PLURAL** (visto em 2026-12-12): sai misturado, "Vocês
    vadeia" (token `=subject.Subjective=` → "vocês", de `PronounSets.xml` plural/player) e "Você passa" (milhares de
    textos com "Você" escrito + motor de mensagens fixas). Não quebra o jogo, só fica incoerente. Opção recomendada:
    tratar o jogador SEMPRE como "você" singular (plural/player → você/seu/si mesmo; desfazer o plural do jogador em
    `GameObjectGetVerbPatch`, que hoje conjuga "Vocês acariciam"). Alternativa ("vocês" em tudo) inviável. Aguardando
    o usuário.
  - **Recipiente "in" → "dentro" (corrigido em 2026-12-14, testar no jogo):** `ContainerPickerTitlePatch` em
    `Core/CSharp/PortugueseStage3Patches.cs` troca `"Examinando "` → `"Abrindo "` em `PickItem.ShowPicker` quando
    `Container.Preposition == "dentro"`; `Strings.Etapa4.Parte1.xml` ajustado para `"Não há nada =preposition= disso."`.
  - Habilidade "Expose Berries" (Diaspora) sem tradução — conferir com as habilidades do Diaspora.
  - Rótulos de fome/sede: **resolvido** ("Satisfeite Saciade" conferido no jogo em 2026-12-11).
  - **Nomes de efeito e textos flutuantes (2026-12-11):** ~120 efeitos têm o nome fixo no código ("{{G|defensive
    stance}}") e ParticleText("*stunned*") idem. `Core/CSharp/PortugueseEffectPatches.cs` faz postfix em
    `Effect.GetDescription/GetStateDescription` (e em todas as sobrescritas) e prefixo em `ParticleText` (GameObject e
    Cell), usando o motor de padrões das mensagens fixas (`TabelaDePadroes` em `PortugueseFixedMessages.cs`) com as
    tabelas `Efeito` e `Texto Flutuante` de `Base/Strings.Efeitos.xml`. Novidade do motor: `{g:o:a:e}` concorda com o
    "dono" (quem sofre o efeito; nas mensagens fixas, o jogador). Pendentes: nomes de tônicos (Etapa 3).
  - **Strings da tabela esquecidas pelo filtro da Etapa 4 (2026-12-11):** o filtro por contexto excluiu por engano
    contextos com "Cooking"/"Faction"/"Naming" no meio (ex.: `Cloning - Renaming a proper name`, toda a fogueira
    `Campfire`, descrições de efeitos de refeição). 464 traduzidas em `Strings.Etapa4.Parte7..10.xml` (fogueira,
    refeições A/B, diversos). `=x.a.number=` ("a 15"/"an 8") agora sai só o número em pt-BR
    (`PortugueseNumberWithArticlePatch`, em `PortugueseTokenPatches.cs`). O que ficou de
    fora de propósito (Etapas 5/6): HistoricEvent, Sultan*, Village*, Relic*, RandomAltarBaetyl, Faction Secret/Gossip,
    Hero Naming, Golem Quest, Journal*, GameSummary, Resheph Gospel, CookingRecipe (nomes procedurais), Cookbook.
- **Etapa 5:** concluída (10/10 lotes, 100% cobertura em `2.0.213.26`) e testada em jogo (Rodadas 1–5 + `Player.log` em `docs/BATERIA_DE_TESTES.md` §8); alterações das Rodadas 3–5 + PDF enviadas ao remoto em 2026-12-22.
- **Etapa 6:** concluída (7/7 lotes em `docs/ETAPA6_PLANO_LOTES.md`), testada in-game (24 prints + `Player.log`), corrigida nos 12 ajustes finos, validada (`0` erros), compilada (`0` erros), instalada (`142` arquivos) e enviada para `origin/main` (2026-12-22).

## 5. Registro de sessões

- **2027-01-01 — Antigravity (lançamento `v1.0.2`, Releases no GitHub, privacidade e melhoria no `publish_steam.ps1`):** atualizados `mod/TraducaoPTBR/manifest.json` (`Version: "1.0.2"`) e `mod/TraducaoPTBR/workshop.json` (`v1.0.2`, 28 módulos Harmony, terminal da Ereshkigal, querubins, `Mãos Psiônicas`, missão dinâmica de Pax Klanq); compilado (`0` erros, `0` avisos), validado (`[SUCESSO]`, `13.295 <string>`) e sincronizado localmente (`deploy_mod.ps1`). Publicado pelo usuário na Oficina da Steam (`3861474014`) via `tools/publish_steam.ps1 -ComDescricao` (`Success.`). Criadas as GitHub Releases `v1.0.1` e `v1.0.2` (`Latest`) com `.zip` via `gh`; histórico Git reescrito (51 commits + 3 tags) para trocar o e-mail pessoal pelo `noreply` oficial do GitHub e repositório tornado **público**. Atualizado `tools/publish_steam.ps1` para aceitar `-ArquivoNota` (UTF-8 com acentos, quebras de linha e BBCode da Steam) e exibir prévia antes da confirmação.

- **2026-12-27 — Antigravity (Gemini, rumo à `v1.0.2`, 2 prints do usuário):** compilado (`0` erros e `0` avisos), validado (`[SUCESSO]`, `13.271 <string>`) e instalado (`deploy_mod.ps1`: `148` arquivos sincronizados; sem commit).
  - **`Core/CSharp/PortugueseItemRulesPatches.cs` (BUG CRÍTICO DE RESOLUÇÃO DE TIPO):** `typeof(Extensions)` em `PortugueseItemRulesPatch.TargetMethods()` resolvia para `global::Extensions` em vez de `XRL.Extensions`, fazendo o patch inteiro ser ignorado no `Player.log` (`patch PortugueseItemRulesPatch ignorado — nenhum alvo encontrado`) e deixando **todas** as ~50 entradas da tabela `Regra de Item` em inglês (`Compute power on the local lattice reduces this item's cooldown.`, `AV and DV modifiers are being averaged...`, `Hypervelocity`, `Enclosing`, querubins, etc.). Corrigido para `typeof(XRL.Extensions)`.
  - **`Core/CSharp/PortugueseFactionPatches.cs`:** substituído `s.Capitalize()` (obsoleto `CS0618`) por `PortugueseGender.Capitalize(s)` em `RankName` e `RankTerm`, zerando novamente os avisos de compilação e `MODWARN` no `Player.log`.
  - **`Base/Strings.Etapa6.HistoriaEVilas.xml`:** ajustado `=person.possessive=s colegas` em `FoundAsBabe Gospel (profession)` (santuários novos passam a gerar `"Ele e seus colegas geólogos"`).
  - **`Core/CSharp/PortugueseHardcodedNames.cs`:** adicionados os 4 nomes que `MultiHorns.ChangeLevel` sobrescreve diretamente em `Render.DisplayName` (`"horn"` → `"chifre"`, `"little horn"` → `"chifre pequeno"`, `"horns"` → `"chifres"`, `"antlers"` → `"galhada"`), corrigindo `Traços Físicos: horn, horn, horn` no rinox (inclusive em saves já existentes).
  - **`Base/Creatures.Especies.Parte1.xml`:** refeita a quadra de A. E. Housman na descrição do `Bear` com rima AABB fiel ao original (`gigante`/`infante`, `percurso`/`urso`, mantendo `=pronouns.Subjective= =verb:devorou:afterpronoun=`).
  - **`Core/CSharp/PortugueseChargenPatches.cs` e `Base/Mutations.xml`:** adicionados `QudSubtypeSelectionDescriptionPatch` (`"Choose from vocações humanoides."` → `"Escolha entre as vocações humanoides."`), `QudMutationCompatibilityMessagesPatch` (todas as 10 mensagens hardcoded de pré-requisito anatômico na criação de personagem: `"Must have at least 2 Floating Nearby slots."` → `"É preciso ter pelo menos 2 espaços Flutuando por Perto."`, `body`/`face`/`head`/`arm`/`feet`/`hand or foot`/`Tail rank 2`) e a mutação `Psionic Hands` → **`Mãos Psiônicas`** em `Base/Mutations.xml`.
  - **`Core/CSharp/PortugueseUiTextPatches.cs`:** adicionado `FilterBarCategoryTooltipPatch` (`Qud.UI.FilterBarCategoryButton.SetCategory`) traduzindo o rótulo acima dos ícones de filtro no inventário, comércio, baú, diário e artefataria (`Melee Weapons` → `Armas Corpo a Corpo`, todas as categorias de `Physics (Inventory) Category`, seções do Diário e modificações) sem alterar o ID interno do filtro.
  - **`Base/Creatures.Povoados.xml` e `Base/Quests.xml` (2026-12-28):** alinhada a alcunha e o texto da missão de Asphodel (`xe/xem` → `ê/ilu/e`, `GLOSSARIO.md` §6): `o Encantador` → **`ê Adorável`** (*the Lovely*), `Protetor` → `Protetore` e `o administrador corrupto ... ministro` → `a autoridade corrupta ... ministre`.
  - **`Base/Strings.Etapa4.Parte5.xml` e `tools/validate_mod.py` (2026-12-28):** corrigido o bug do jogo base `2.0.213.26` em `SpindleNegotiation Chaos Spiel` (`=faction2.getFormattedName|color:C=` → `=faction2.formattedName|color:C=` na tradução PT-BR, zerando `No variable replacer by key 'getFormattedName' found`, mais fechamento das aspas finais).
  - **`Core/CSharp/PortugueseConversationPatches.cs` e `Base/Strings.Fixas.Manual.xml` (2026-12-30):** traduzido todo o terminal de **Ereshkigal** no Portão do Pedrisco (todas as 8 telas `GritGateTerminalScreen*`: acesso aos sensores/varredura, controle de Rodanis Y, overclock dos cromelinhos, postos de laser de rajada, projetores de força, acesso básico, Mundo Tênue/Mundo Espesso, conhecimento e erro de energia), rodapé `GritGateTerminalFooterPatch` (`Energia disponível: X amperes` + `GritGateAmperageImposter.display`) e os 4 popups em `Strings.Fixas.Manual.xml`.
  - **`Core/CSharp/PortugueseVerbPatches.cs` e `Core/CSharp/PortugueseDidXPatches.cs` (2026-12-30):** removidos os 4 verbos homógrafos PT-BR/EN (`assume`, `emerge`, `explode`, `remove`) de `EnglishVerbs` e adicionado `PortugueseVerbs.ForcePortuguese` (`[ThreadStatic]`) ao redor de `PortugueseDidX.Montar` (imunizando todos os verbos de `Strings.DidX.xml`, inclusive `implode`, contra flexão inglesa `+s`: corrigiu `"assumes a postura defensiva/agressiva"` → `"assume a postura defensiva/agressiva"` e mais 14 ocorrências de `assume`/`emerge`/`explode`/`implode`/`remove`).
  - **`Core/CSharp/PortugueseFixedMessages.cs` (2026-12-30):** modais invariáveis em inglês (`formas.Length == 1`, como `[cannot]` e `[can't]`) agora checam o sujeito capturado (`EhSujeitoPlural`) em vez de sempre marcar `plural = true`, corrigindo `"O posto de laser de rajada não podem sair do lugar."` → `"O posto de laser de rajada não pode sair do lugar."` (e `"não conseguem ouvir você!"`).
  - **`Core/CSharp/PortugueseHardcodedNames.cs` (2026-12-30):** adicionados `PowerSwitchMessagesPatch` (`AccessCheck`, `TryPowerSwitchOn`, `TryPowerSwitchOff`), `RemotePowerSwitchMessagesPatch` (`HandleEvent(InventoryActionEvent)`) e `ForceProjectorAccessPatch` (`AccessCheck`) usando swap temporário em `Prefix`/`Finalizer` (compatível com saves existentes, sem sujar `SameAs`), traduzindo `"recognize your cartão de acesso de cromo"` → `"reconhece seu cartão de acesso de cromo"`, `"starts up with a hum"` → `"liga com um zumbido"`, `"shuts down with a whir"` → `"desliga com um zunido"`, psicometria e falha de acesso.
  - **`Base/Strings.Fixas.Manual.xml` (2026-12-30):** adicionadas as 6 mensagens fixas de `CyberneticsButcherableCybernetic.AttemptButcher` (`You butcher * from *.`, `* [butcher] * from *.`, `You rip * out of *, but destroy it/them in the process.` e variantes de NPC) e as 4 mensagens de `GameObject.Heal` (`* [heal] for * hit points/point.` → `"{1} {v:recupera} {2} pontos/ponto de vida."` e `* [lose] * hit points/point.`).
  - **`Base/Strings.Etapa4.Parte2.xml`, `Core/CSharp/TranslatorPortuguese.cs` e `Core/CSharp/PortugueseHardcodedNames.cs` (2026-12-30):** trocado `com as =hands.name=` → `com =hands.name|artigo=` nas 3 mensagens de combate a fogo (`Firefighting`, corrigindo `"com as pseudópodes"` → `"com os pseudópodes"` mantendo `"com as mãos"`, mais `fronde`/`robomão` em `FeminineExceptions`); adicionada tradução de `SoupSludge.CatalyzeName` (`monosludge`..`icosasludge`, `polysludge` → `monolama`, `dilama`, `trilama`... `polilama`, compatível com saves já existentes).
  - **`Core/CSharp/PortugueseQuestLoaderPatch.cs` (2026-12-30):** traduzida toda a missão dinâmica `SpreadPax` (`"Espalhe Klanq por Qud de 4 Formas à Sua Escolha"`, todas as 4 categorias de etapas — profundidade, facção, item e lugar — `Accomplishment`, `Hagiograph` e `Finish()`), tanto no popup de início (`XRLGame.StartQuest`) quanto retroativamente em saves já iniciados (`QuestsStatusScreen.UpdateViewFromData` + `SpreadPax.Check`), **e corrigido bug crítico em `SpreadPax.Check()`** onde etapas `Place:` não completavam em PT-BR por comparar `ZoneDisplayName` traduzido contra os nomes em inglês (`Portão do Pedrisco`, `Palafita dos Seis Dias`, `Arraial da Palafita`, `Rocha Vermelha`, `arco enferrujado`, `Poço/Poços de Ferrugem`, `Minas de Asfalto`).
  - **`Core/CSharp/PortugueseHardcodedNames.cs`, `Core/CSharp/PortugueseConversationPatches.cs` e `Base/Strings.Fixas.Manual.xml` (2026-12-30):** traduzido o epíteto hardcoded de `TombCultistTemplate` (`" and death pilgrim of the ..."` → `" e peregrin{g:o:a:e} da morte do/da ..."` com concordância tanto com a criatura quanto com o culto, retroativo em saves existentes) e sua fala anexada (`"Tread in peace at the tomb of "` → `"Caminhe em paz na tumba de "`); adicionados o aviso de autocaminho sobre líquido perigoso (`"Your path would take you into *. Are you sure you want to do this?"`) e a imunidade de robôs a tônicos (`"* [are] robotic and cannot be affected by *."` → `"{1} {v:tem} corpo robótico e não {v:sofre} efeito de {2}."`).
  - **`Core/CSharp/PortugueseFixedMessages.cs` e `Core/CSharp/TranslatorPortuguese.cs` (2026-12-31):** tratado `from being slammed into a wall / N walls by ... charge!` (`MultiHorns.cs`: `"Você sofre 134 de dano por bater contra 8 paredes com a investida do rinox..."`) e `from being crushed under the weight of a thousand suns.` em `TentarTraduzirDanoDeFonte`, além de bloquear o split genérico em `'s ` quando a fonte começa com `"being "` (evitando o erro `"da investida de being slammed into 8 walls by..."`); adicionados `gente`, `hoste`, `progênie`, `estirpe`, `prole`, `corte` e `falange` a `FeminineExceptions` (`"do Gente"` → `"da Gente"`).
  - **`Core/CSharp/PortugueseHardcodedNames.cs` e `Base/Strings.DidX.xml` (2026-12-31):** corrigido todo o efeito `LatchedOnto` (`LatchedOntoWhatHeldByPatch` eliminando `'s` inglês em `"a mordida feroz do furão-de-cripta ensanguentado"`, `LatchedOntoExpiredPatch` traduzindo `"releases"` → `"solta"`, `LatchedOntoDetailsPatch` para o tooltip do efeito, e `are held in place by *` em `Strings.DidX.xml` → `"=verb:fica= pres=subject.gen:o:a:e= por {1}"`).
  - **`Core/CSharp/PortugueseFactionPatches.cs`, `Base/Strings.Etapa6.HistoriaEVilas.xml` e `Core/CSharp/PortugueseStatusPatches.cs` (2026-12-31):** traduzidos `"-learned from "` → `"-aprendido com "` e `"-shared with "` → `"-compartilhado com "` no Diário (tanto na gravação em `IBaseJournalEntry.AppendHistory` quanto retroativamente em saves existentes via `JournalLine.setData`); removido `|article` duplicado em `sob um céu =spice:commonPhrases.strange.!random=` (`HistoricEvent UnderWeirdSky Gospel` e `OpeningStory Gospel`, com limpeza retroativa de `"sob um céu um "` no Diário); adicionado `PlayerStatusBarZoneWrapPatch` desativando `useBlockWrap` e habilitando `enableAutoSizing` (`11..16`) em `ZoneText`, `TimeText` e `FoodStatusText` do HUD superior (evitando corte vertical em 3 linhas).
  - **`Core/CSharp/PortugueseFixedMessages.cs` e `Core/CSharp/TranslatorPortuguese.cs` (2026-12-31):** todos os 60 padrões `*'s` em `TabelaDePadroes.Compilar` (e `PossDentroDaCor`) agora casam também o possessivo inglês sem `s` de nomes terminados em `s` (`(?:'s|')`, ex.: `Suculentas' armor!`); capturas que começam com `"Your "`/`"your "` agora traduzem para `"Seu/Sua/Seus/Suas "` com concordância de gênero (e `"nada"` entrou em `MasculineEndingInA`), corrigindo `"Your nada fails to penetrate ... de Suculentas' armor!"` → `"Seu nada não consegue penetrar a armadura do ... de Suculentas!"`.
  - **`Base/Strings.Fixas.Manual.xml` (2026-12-31):** adicionada a mensagem hardcoded de `BrainBrineOnDrink.Drank` (`"It tastes salty. Your mind starts to swim."` → `"Tem gosto salgado. Sua mente começa a girar."`).
  - **`Base/historyspice.pt-BR.base.json` e `Base/Strings.Etapa6.HistoriaEVilas.xml` (2026-12-31):** `commonPhrases.remember=` (`lembrai`/`recordai`) e `commonPhrases.celebrate=` (`celebrai`/`lembrai`/`observai`/`exaltai`/`regozijai-vos com`) passados do infinitivo para o imperativo solene das inscrições de túmulo (`"Recordar o Ano..."` → `"Recordai o Ano..."`), e `CorruptAdministrator` gospel/tombInscription ajustado de `"foi forçado a fugir"` → `"teve de fugir"` (neutro em gênero para sultões femininos/NB).
  - **`Core/CSharp/PortugueseFixedMessages.cs` (2026-12-31):** `TabelaDePadroes.Termo` agora consulta `MutationFactory.TryGetMutationEntry` como fallback, traduzindo nomes de mutação em regras `MutationOnEquip` (ex.: Face de Kesil: `"Concede a você Telepathy."` → `"Concede a você Telepatia."` e demais relíquias/artefatos com mutações).
  - **`Base/Strings.Fixas.Manual.xml` (2026-12-31):** adicionadas todas as 6 variantes do popup de confirmação da treliça de normalidade (`RealityStabilized.OptionToContest`: região local, região distante e ambas, com `"about a"` e `"less than a"`).
  - **`Core/CSharp/PortugueseHardcodedNames.cs` e `Core/CSharp/TranslatorPortuguese.cs` (2026-12-31):** adicionado `CherubimDescriptionPatch` (`Description.GetShortDescription`, com swap temporário retroativo para saves existentes) traduzindo por completo `CherubimSpawner.BaseDescription` (orgânicos/hexaquerubins) e `BaseMechanicalDescription` (mecânicos) com concordância em pele, espécie (`vase` → `vaso`, `grazer` → `pastador`) e atributos poéticos (`the ` → `o/a/os/as `), mais `HexacherubimNamePatch` (`querubim` → `hexaquerubim`) e sufixo `-ude/-udes` em `GuessFeminineWord` (`a quietude gentil`).

- **2026-12-25 — Antigravity (Gemini, rumo à `v1.0.2`, print de missão dinâmica de aldeia):** compilado (`0` erros), validado (`[SUCESSO]`, `13.266 <string>`) e instalado (`deploy_mod.ps1`: `148` arquivos sincronizados; sem commit).
  - **`Core/CSharp/PortugueseConversationPatches.cs` e `Base/Strings.Fixas.Manual.xml`:** adicionados `ConversationDisplayTextContractionsPatch` (Postfix em `IConversationElement.GetDisplayText(bool)`: aplica `ApplyContractions`, elimina `a os` → `aos`, `de o covil` → `do covil`, marcadores `{g:...}` soltos, títulos lendários femininos e traduz os tokens de **Bey Lah / Kith and Kin**: `illness`/`trade`/`craft`/`violence` → `doença`/`troca`/`artesanato`/`violência`, `"and"` → `"e"`, `"a kendren"` → `"um kendren"`), `EskhindRoadDirectionPatch` (`"north"/"south"/"east"/"west"` → `"norte"/"sul"/"leste"/"oeste"`), e as 5 mensagens fixas da recompensa final de `KithAndKinFinale.Reward()` (`Choose an item`, `In return for your service, you receive:` e sucatas `Scrap 1/2/3`).
  - **`Core/CSharp/PortugueseGrammarPatches.cs` e `Core/CSharp/PortugueseDescriptionBuilder.cs`:** adicionados `ResolverMarcadoresGeneroSoltos` (resolve `{g:...}` que vazava de `DisplayName` de blueprint em histórias de vila, ex.: `"os colonos fuzileir{g:o:a:e} issachari"` → `"os colonos fuzileiros issachari"`, além de suporte em `PluralizeSingleWord`) e `CorrigirGeneroLendario` (concorda `"=creatureType= lendário/renomado"` com o gênero gramatical da espécie: `"Yaxonal, salamandra lendário"` → `"Yaxonal, salamandra lendária"`, também em `PortugueseDescriptionBuilder.ToString()`).
  - **`Base/historyspice.pt-BR.base.json`, `Base/historyspice.pt-BR.lore.json`, `Base/Naming.xml` e `Base/Strings.Etapa6.HistoriaEVilas.xml`:** `commonPhrases.services=` padronizado para masculino plural (`serviços`, `esforços`, `auxílios`, `trabalhos`, `labores`, corrigindo `"seus assistência"` nos 7 usos); direções de missão dinâmica ajustadas com `"a =direction.expandedDirection="` + `=landmark.text|initLowerIfArticle=`; `Tortoise Hero Title` e `Arachnid Hero Title` corrigidos para o feminino em `Naming.xml`; ajustado `=person.possessive=s colegas` em `FoundAsBabe Gospel (profession)`.

- **2026-12-24 — Claude (rumo à `v1.0.2`, 2 prints do usuário):** compilado contra as DLLs do jogo (`0` erros, `0` avisos), validado (`0` erros) e instalado por cópia dos arquivos alterados. **Ainda não testado no jogo; sem commit.**
  - **"anúncio de o oficina de Narem" (`Core/CSharp/PortugueseLairPatches.cs`, novo):** o modelo de nome de covil usava sempre "o", errado para `oficina`, `cozinha` e `destilaria`. Dois pós-processadores próprios: `|artigo` (artigo definido pela primeira palavra) e `|prep:de|em|a|por` (preposição já contraída), usados no nome do covil, no anúncio de mercador, nas notas de localização e nos passos de missões dinâmicas. `PortugueseLairNames.Corrigir` conserta nomes já gravados em saves (via `ApplyContractions`, notas do diário e nome/texto do anúncio). `validate_mod.py` reconhece os dois pós-processadores.
  - **Prato favorito em inglês no Ritual da Água (`Core/CSharp/PortugueseRecipePatches.cs`, novo):** tabela `Receita de Assinatura` em `Base/Strings.Fixas.Manual.xml` com os 10 nomes de receita fixos em C# e os pedidos `RecipeText` de `Factions.xml` (Kyakukya, Ezra, mopango, Barathrumitas, Yd, Chavvah) e das criaturas. Vale em saves existentes; o ícone e a identidade da receita não mudam.
  - **"Deactivate Óculos de Visão Noturna" (`PortugueseStatusPatches.cs`):** `PowerSwitch` monta o nome com "Activate/Deactivate" fixo e só o renomeia depois de criado. `PortugueseAbilityNames.Traduzir` agora vale ao criar, ao renomear e ao ler saves; cobre também "Clone [n left]", "Tinker Turret [n remaining]" e "Recoil to ...". Tabela `Habilidade` com 17 nomes que ainda saíam em inglês (cibernéticos, Telecinese, Mergulhar...).
  - **"amaranthine prism" (`Core/CSharp/PortugueseHardcodedNames.cs`, novo):** `CyclopeanPrism.ResetPrism` regrava o nome em inglês ao desequipar. Nomes gravados assim pelo código são traduzidos em `PortugueseDescriptionBuilder.AddBase` (vale para saves): prisma, basilisco em muda (com a descrição), castas de querubins, "mechanical ...", "clone of ...", "mural of ..." e Hindriarca Esk.
  - **Castas de querubins e facções do final do jogo:** regras de `CherubimSpawner.BestowElement` traduzidas linha a linha (contexto "Regra de Item" em `Strings.Fixas.Manual.xml`). Nomes que `EndGame`/`VillageCoda` gravam em inglês na facção são traduzidos na leitura (`FactionDisplayNamePatch` e `PortugueseFactionEndgameNames`, em `PortugueseFactionPatches.cs`), sem alterar o save; o artigo segue o nome novo ("a Igreja Cromaica"). **Não testado no jogo.**
  - **Entrega de item e títulos de janela (prints "Guardião Indrix takes o..." e "Choose a reward"):** `TakeItem`, `WaterRitualJoinParty` e `AscensionSystem` ganharam entradas "Mensagem Fixa". O título de `Popup.PickOption` agora passa pelo motor de mensagens fixas (`PortuguesePopupTitlePatch`), e `Popup.AskNumber` também. Opções fixas (modos de tiro, distância, "Until ...", "world map") em `PauseMenuOptionsPatch`. **Não testado no jogo.**
  - **Verbos ingleses sem "s" ("Guardiã Yrame join you!"):** `PortugueseVerbs.EnglishVerbs` não tinha 34 verbos que o jogo usa em `Does()`/`GetVerb()`; o patch os tratava como português, tirava o "s" e o motor de mensagens conjugava no plural. Lista completada. Verbo novo em `Does("...")` precisa estar nela. **Não testado no jogo.**
  - **DidX com verbo em variável (print "Eschelstadt II reflects o feixe de laser!"):** a varredura antiga só via verbos literais. Entradas novas no fim de `Strings.DidX.xml`: reflect, projéteis que passam rente (`* past [obj]`), botão de energia, guardar item em recipiente, conversores e criaturas que geram outras. **Não testado no jogo.**
  - **Tela de descrição (prints da Yrame e do Oo-Kama):** "deactivated" e outros adjetivos/etiquetas fixos no código passam por `PortugueseHardcodedNames.TraduzirAdjetivo/TraduzirEtiqueta`; "Amado pela/Admirado pelos" agora concorda (a regra só via "por" sem contração). O "[" vermelho antes de um item é a marca de artífice do jogador (`MakersMark`), não é erro. **Não testado no jogo.**
  - **Posto na facção (prints do Otho):** (1) `|capitalize.if#capitalize=` nunca funciona quando existe um argumento chamado `capitalize` (o jogo lê "capitalize." como argumento e procura "if"); a frase da promoção deixou de usar o token. Só essa entrada tinha o problema (`initCap.if` serve se for preciso). (2) `Faction.GetDisplayRank()` sem posto devolve a palavra "rank" (erro do jogo), por isso "Ótimo, rank."; `PortugueseFactionRankReplacers` substitui `=factionaddress=`, `=factionrank=`, `=faction.rank=` e `=faction.rankTerm=` ("posto"). Vale para Barathrumitas e mopango (sem posto: "escavador"/"escalador" no gênero do jogador). **Não testado no jogo.**
  - **"is utterly sem resposta":** padrões novos em `Strings.Fixas.Parte3.xml` (paralisia, estase, IA e interruptor desligados, atordoamento). **Não testado no jogo.**
  - **Shem -1:** "amigue" é proposital (gênero `nonspecific`, elu/delu); só o possessivo foi alinhado ao glossário ("sue amigue"). "cromelinho" é substantivo do glossário e não flexiona.
  - **Atenção:** `.decomp/full` é de 11/12 e o jogo atualizou em 17/12; várias chamadas já usam `_T`. Regenerar antes de confiar nele (`ilspycmd`, ver acima).

- **2026-12-24 — Claude (3 prints do usuário):** compilado contra as DLLs do jogo (`0` erros, `0` avisos) e validado (`0` erros); instalado por cópia dos arquivos alterados. **Ainda não testado no jogo.** Entrou na `v1.0.1`.
  - **`Core/CSharp/PortugueseItemRulesPatches.cs` (novo), três patches:**
    - `PortugueseItemRulesPatch`: prefixo em `Extensions.AppendRules(texto)` + tabela `Regra de Item` (`Base/Strings.Fixas.Manual.xml`) para linhas de regra fixas no código (`"This item's AV and DV modifiers are being averaged..."`, veículos/`Enclosing`, `MutationOnEquip`, livros de treino, implantes, hipervelocidade...).
    - `PortuguesePlainStringGenderPatch`: `Strings._S` não processa tokens, então `=player.gen:...=` saía cru quando o original não tem token (`"Você é transportad=player.gen:o:a:e=!"`). Resolvido na saída de `_S`; cobre também Fisgado, Teleporte, esfera, autoataque confuso, resumo de fim de jogo e tutorial.
    - `PortuguesePseudopodNamePatch`: pseudópodes de `ElementalJelly`/`Panhumor` (flamejante, gélido, ácido, faiscante), com suporte a saves existentes em `PortugueseDescriptionBuilder`. `hoary` → "gélido".
  - `PitMaterialPatch` + `Base/ZoneTerrain.xml`: `"open air"` → `"céu aberto"` (antes `"ar livre"` no XML e inglês fixo no código).
  - Novo `tools/publish_steam.ps1`: publicou a `v1.0.1` na Oficina em 2026-12-24. Opção `-ComDescricao` acrescentada depois, ainda não usada em envio real (o SteamCMD não aceita `\"` no VDF; o script troca aspas retas por curvas).

- **2026-12-23 (manhã) — Antigravity (Gemini):** **Polimento pós-`v1.0.0` (Diaspora, lápides, santuários, `GenderedNounReplacers` e práticas no infinitivo):**
  - `DLC_Diaspora/Strings.DiasporaChargen.xml`: adicionadas as 2 `<extrainfo>` ausentes dos 15 genótipos do *Diaspora*: `"Can roar to knock adjacent enemies prone."` → `"Pode rugir para derrubar inimigos adjacentes."` (`MutatedBear.xml`) e `"+10 move speed"` → `"+10 velocidade de movimento"` (`MutatedDog.xml`).
  - `Core/CSharp/PortugueseFactionPatches.cs`: adicionados `TombstoneGetInscriptionContractionsPatch` + `TombstoneShortDescriptionContractionsPatch` (`"por os aldeões"` → `"pelos aldeões"` antes do enquadramento ASCII), `SultanShrineNamePatch` + `SultanShrinePoiNamePatch` + `VillageCodaStatueNamePatch` (`"shrine to <sultão>"` → `"santuário de <sultão>"`), e corrigida a assinatura de `SkillPurchaseConfirmNamePatch` para os 5 parâmetros reais de `Popup.ShowYesNo` (incluindo `Action<DialogResult>`), que vinha sendo ignorado no `Player.log` e deixava `Wilderness Lore: Flower Fields` em inglês no popup de compra.
  - `Core/CSharp/PortugueseChargenPatches.cs`: `PortugueseChargenNames.Buscar` migrado para `TabelaDePadroes.TentarSilencioso`, zerando o `MODERROR String table miss` espúrio de `"Vocações Humanoides"` no `Player.log`.
  - `Core/CSharp/PortuguesePronounPatches.cs`: adicionados `ClassifyProvider`, `FormasForProvider` e **`PortugueseGenderedNounReplacerPatch`** cobrindo todos os tokens de `GenderedNounReplacers` (`=person.Subjective=`, `objective`, `possessive`, `substantivePossessive`, `reflexive`, termos, demonstrativos, `is`/`itis`, `t`/`an`/`a.name`/`a`), eliminando `"He proibiu..."` em `CorruptAdministrator`, `BecomesKnownFor` e `FoundAsBabe`.
  - `Base/Strings.Etapa6.HistoriaEVilas.xml`, `Base/historyspice.pt-BR.base.json` e `tools/validate_mod.py`: `CorruptAdministrator` (6 strings) ajustado para `"uma autoridade corrupta ... ministério de =region="`; `BattleItem gospel` corrigido de `"mercenário sultão"` → `"sultão mercenário"` e de `"=itemAdjective|article= =spice:items.weapons.!random="` (`"um gélido espada"`) → `"=spice:items.weapons.!random|article= =itemAdjective="`; `ForgeItem gospel` idem (`=itemDescriptionNoun|article= =itemDescriptionAdjective=`); `commonPhrases.scion=` harmonizado para termos masculinos/comuns (`filhote`, `ramo`, `sucessor`, `descendente` em vez de `cria`, `semente`, `herdeira`, `progênie`, eliminando `"o Herdeira Invernal"`); `validate_mod.py` atualizado para aceitar migração de `|article` entre adjetivo e substantivo.
  - `Core/CSharp/PortugueseGrammarPatches.cs`: adicionados `GrammarIsLowerCapWordPatch`, `GrammarMakeTitleCaseWithArticlePatch`, `GrammarIsSupportingWordPatch`, `GrammarIsBadTitleStartingWordPatch`, `GrammarInitLowerIfArticlePatch` e `GrammarLowerArticlesPatch` para que `Grammar.MakeTitleCase` / `=|title=` não capitalizem preposições/artigos/conjunções em português (`Mingau sobre Goma e Fagulhas de Luz`), títulos Markov não terminem com artigos soltos nem comecem com clíticos, e `=|initLowerIfArticle=` / `=|lowerArticles=` reconheçam artigos portugueses (`"de Uma caravana de dromad"` → `"de uma caravana de dromad"`).
  - `Core/CSharp/PortugueseBodyPartPatches.cs` e `Core/CSharp/PortugueseFixedMessages.cs`: adicionado `PortugueseBodyParts.TentarTraduzirBrotamento` (membros quiméricos, ex.: `"An arm grows out of your mão superior esquerda!"` → `"Um braço brota em você (mão superior esquerda)!"`), `PortugueseFixedMessages.TentarTraduzirDanoDeFonte` cobrindo todas as **25 fontes** `"from %t ..."` de `TakeDamage` no código do jogo (`scalding steam!`, `pyrokinesis!`, `cryokinesis!`, `stunning force!`, `spores!`, `tiny spines!`, `flaming/freezing weapon!`, `{{g|poison}}!`, etc.) e decomposição automática de mensagens compostas com `" You can't auto-equip "` em `TraduzirCorpo` (junto com os padrões de `Rusted.cs:129` em `Strings.Fixas.Manual.xml`: `"You can't equip *, ela está badly rusted!"`).
  - `Base/Items.Armaduras.xml` e `Base/Items.MutationEquipment.xml`: corrigidos os 4 últimos atributos `*Verb=` que estavam no infinitivo em todo o mod (`HarvestVerb="desmanchar"` → `"desmancha"`, `PassByVerb="zunir"` → `"zune"` [2x] e `PassByVerb="lampejar"` → `"lampeja"`).
  - `Base/ZoneTerrain.xml`: adicionado `adjunctNoun="lance"` em `Stairs` (`"um conjunto de escada para baixo"` → `"um lance de escada para baixo"`).
  - `Base/Creatures.Especies.Parte1.xml` e `Parte2.xml`: adicionada concordância `{g:...}` em todos os papéis variáveis de `snapjaw`, `goatfolk` e `svardym` (`"A snapjaw catador"` → `"A snapjaw catadora"`, `"A snapjaw guerreira"`, `"A goatfolk guardiã da iurta"`, etc.).
  - `Base/` (11 XMLs: `Liquids.xml`, `Strings.Conversations.RegioesLeste.xml`, `Strings.Etapa4.Parte1/3/4/5/6/8/9/10.xml`, `Strings.Fixas.Parte3.xml`): todas as 16 ocorrências femininas de `dracma` (`uma dracma`, `quantas dracmas`, `tantas dracmas`) padronizadas para o masculino (`um dracma`, `quantos dracmas`, `tantos dracmas`), alinhadas ao `MasculineEndingInA` de `TranslatorPortuguese.cs` e registrado no `GLOSSARIO.md`.
  - `Base/historyspice.pt-BR.base.json` e `Base/historyspice.pt-BR.culinaria.json`: todas as 43 entradas de `elements.*.practices=` convertidas de gerúndio para **infinitivo** (`"a prática de esculpindo gelo"` → `"a prática de esculpir gelo"`), e os 12 templates de sonho/dia ajustados (`"sonhou em ..."` e `"dedicou o dia a ..."`); corrigidos todos os verbos/gerúndios/plurais infiltrados em `spice.adjectives=` (criadas listas adjetivas dedicadas `crownedAdj`, `liberatedAdj`, `travelingAdj`, `betrothedAdj`; `blessed` no singular + `|pluralize` no provérbio; `bygone`: `"outrora"` → `"pretérito"`; `anatomicalLocation`: `"antevertido"`/`"retrovertido"`; `"de =spice:metals.!random="`), eliminando `"um declarou folha de nenúfar-luzente"` e `"tórax de libélula coroou"`; invertida a ordem adjetivo-antes-do-substantivo em `cooking.ingredient=` (3 linhas) e em `"em cada mão"`/`"cravejou"` (12 linhas); preposições culinárias `"dentro de"`/`"em cima de"` refinadas para `"em"`/`"sobre"`/`"sob"`.
  - `Core/CSharp/PortugueseStatusPatches.cs` e `Core/CSharp/TranslatorPortuguese.cs`: `AbilityNamePatch` agora traduz `"Fly"` / `"Fly (...)"` → `"Voar (...)"` (e qualquer habilidade `"Base (Detalhe)"` com base na tabela), e `ResolveGenderAndNumber` usa o gênero da palavra exibida quando `!obj.Understood()` (corrigindo `"as tubos estranhos"` → `"os tubos estranhos"` em artefatos não identificados sem vazar o gênero do item real).
  - `Core/CSharp/PortugueseMessagePatches.cs`, `Core/CSharp/PortugueseStage3Patches.cs` e `Base/Strings.Fixas.Manual.xml`: traduzido todo o fluxo hardcoded de **nomeação de itens** (`ItemNaming.cs`), **renomeação de si mesmo/companheiros** e **habilidades de companheiros** (`GameObject.cs`): adicionados `Popup.AskString`/`AskStringAsync` em `PortugueseMessageContractionPatch`, `Popup.ShowColorPicker` + títulos (`Renomear a si mesmo`, `Renomear companheiro`, `Você sente uma onda de inspiração para batizar um item.`) em `PortuguesePopupTitlePatch`, tradução das opções (`Digitar um nome.`, `Dar um nome com base em suas qualidades.`, `Escolher um nome aleatório da sua própria cultura.`, `Escolher um nome aleatório da cultura do ...`, `nada`, `[ligada]`/`[desligada]`/`[permitida]`/`[proibida]`), feitos no Diário (`Você batizou ...` / `Você passou a chamar ...`), `NavigationBonusDescriptionPatch` (`Chance of becoming lost reduced by 10%.` → `Chance de se perder reduzida em 10%.` + encontros/velocidade no mapa-múndi), `* You can't auto-equip *.`, `You recognize the area and stop being lost!` (`Lost.cs:121`) e `Poço Argênteo` no zelote mecanimista.
  - `Core/CSharp/PortugueseConversationPatches.cs`: adicionados `BondedCompanionDisplayPatch` (`IBondedCompanion`: `"hired guard"` → `"guarda contratad{o/a/e}"`, `"psychic thrall"` → `"serv{o/a/e} psíquic{o/a/e}"`, `"domesticated"` → `"domesticad{o/a/e}"` posposto como adjetivo), `TitlesHardcodedDisplayPatch` (`Titles`: `"librarian of the Stilt"` → `"bibliotecári{o/a/e} da Palafita"`) e `ShebaDescriptionPatch` (descrição curta hardcoded de Sheba Hagadias em `MechanimistLibrarian.cs`, funcionando inclusive em saves já existentes).
  - `Base/Items.Armas.xml`, `Core/CSharp/PortugueseStage3Patches.cs` e `Core/CSharp/PortugueseDescriptionBuilder.cs`: traduzidos todos os 9 `<tag Name="TurretName">` de armas em `Items.Armas.xml` (`low-light laser turret` → `torreta de laser de baixa luz`, etc.), adicionados `IntegratedWeaponHostsTurretNamePatch` (`"torreta de <arma>"`), `TurretTinkerReferenceNamePatch` e `TurretTinkerCollectStatsPatch` (`"An"` → `"uma"`), e adicionado `CookbookGeneratePatch` + `PortugueseCookbookHelper` para traduzir IDs de líquidos em inglês nos títulos focais de livros de receitas (`Guisar com Cider` → `Guisar com Sidra`, cobrindo todos os 25 líquidos não idênticos de `LiquidID` via `Liquids.xml`) — ambos com suporte retroativo em `PortugueseDescriptionBuilder.ToString()` para saves já existentes.
  - `Base/Strings.Etapa4.Parte9.xml` e `Core/CSharp/PortugueseStage3Patches.cs`: removido o `"de"` duplicado em `PreparedCookingIngredient Description Postfix` e `Liquid Volume - Cooking effects description appendix` (`"Adiciona efeitos de =...="` → `"Adiciona efeitos =...="`, pois todas as 64 tags `ProceduralCookingIngredient_*` em `Data.xml` já trazem `"de ..."` / `"poderosos de ..."` / `"simples de ..."` / `"aleatórios"`), mais `PreparedCookingIngredientDescriptionFixPatch` para corrigir retroativamente ingredientes já gravados em saves existentes (`Adiciona efeitos de poderosos de plantas` → `Adiciona efeitos poderosos de plantas`).
  - `Base/Strings.Etapa6.RemanescentesUI.xml`, `tools/validate_mod.py`, `Base/Strings.Etapa4.Parte4.xml`, `Base/Strings.Fixas.Parte3.xml` e `Base/Strings.Fixas.Manual.xml`: corrigido o bug do jogo base `2.0.213.26` em `LibrarianGiveBook Popup` (`=listed.makeAndList=` → `=listed.andList=` na tradução PT-BR, zerando `No variable replacer by key 'makeAndList' found`), e zerados todos os 4 `String table miss` encontrados no `Player.log`: `Physics (Inventory) Category` `"*All"` → `"Tudo"`, `* [fail] to penetrate your armor!` / `*'s armor!` (sem texto extra antes de `!`), os 4 `SpawnMessage` de ninhos (`A giant beetle/centipede crawls out of the nest.`, etc.) e todas as 16 linhas das 8 receitas culinárias de assinatura hardcoded (`AppleMatz` `"You thirst at half rate."`, `BoneBabka`, `GoatAndSweetLeaf`, `HotandSpiny`, `MahLahSoup`, `MushroomCider`, `ThePorridge`, `TongueAndCheek`).
  - `Base/LibraryCorpus.pt-BR.json` e `Core/CSharp/PortugueseGrammarPatches.cs`: limpos todos os 27 estados com lacunas/pontuação solta no corpus de Markov PT-BR (6 trechos de `Books.Parte1/2.xml` cujos tokens `=FCL=`/`=FCC=`/`=IS1=`/`=MC1=`/`=GR1..3=`/`=SEEKERENEMY=`/`=name=` tinham sido removidos, deixando `"com gel (gosma dessalinizada) e ."`, além de 20 vírgulas/pontos soltos de parênteses removidos em *Os Sertões*; `28.432` estados, `0` pontuação solta, `0` dead-ends) e adicionado `GrammarInitialCapHyphenPatch` para manter preposições internas em minúsculas após hífen (`Áugures-Dos-Ventos` → `Áugures-dos-Ventos`).
  - Compilado (`verify_compile.ps1`: `[OK]`, `0` erros e `0` avisos), validado (`validate_mod.py`: `[SUCESSO]`, `0` erros, `13.093 <string>`) e instalado (`deploy_mod.ps1`: `[OK]`, `144` arquivos sincronizados).

- **2026-12-23 (madrugada, parte 2) — Antigravity (Gemini):** **Preparação de lançamento `v1.0.0` (0 erros e 0 avisos, `preview.png`, `README`, PDF v1.0.0 de 13 páginas e empacotamento `.zip`).**
  - **Limpeza de avisos (`0` erros, `0` avisos):** substituído `creatureObject.an(...)` por `GetDisplayName(..., WithIndefiniteArticle: true)` em `Core/CSharp/PortugueseConversationPatches.cs:909`; criado `PortugueseVerbs.ForObject(...)` em `Core/CSharp/PortugueseVerbPatches.cs` e migradas as 3 chamadas obsoletas de `GameObject.GetVerb` em `Core/CSharp/PortugueseTokenPatches.cs`; removido `Load="Merge"` não utilizado de `DLC_Diaspora/EmbarkModules.xml` (zerando `MODWARN` do nosso mod no `Player.log`).
  - **Metadados e capa:** atualizado `mod/TraducaoPTBR/manifest.json` para `Version: "1.0.0"`, descrição completa (Base + *Diaspora* + *Pets of Harvest Dawn*) e `"PreviewImage": "preview.png"`; criada capa ilustrada `mod/TraducaoPTBR/preview.png` (`512×512`, estilo Moebius/Qud com bandeira do Brasil e `TRADUÇÃO PT-BR`).
  - **Documentação e apresentação:** atualizados `README.md` (6/6 etapas marcadas, tabela de métricas finais, `DLC_PetsPack1/`, instruções via `.zip` e via git), `docs/PROMPT_PROXIMA_SESSAO.md` e `docs/APRESENTACAO_CAVES_OF_QUD_PTBR.pdf` (13 páginas A4, 100% concluído, bandeira brasileira em destaque na capa, nova página 12 dedicada à Etapa 6 com prints reais do Bétilo Faiscante e Livro Procedural de Markov PT-BR, e vitrine da capa `preview.png` na página 13).
  - **Empacotamento & tag:** criado `tools/package_release.ps1` (valida, compila e gera `dist/TraducaoPTBR-v1.0.0.zip`), adicionado `dist/` ao `.gitignore`, reinstalado o mod via `tools/deploy_mod.ps1` (`143` arquivos sincronizados), e feito commit + push + tag `v1.0.0` em `origin/main`.

- **2026-12-23 (madrugada) — Antigravity (Gemini):** **Polimento pós-Etapa 6 (17 prints extras: relíquias, vila aleatória, nível 5 e tela de Perícias — commit e push em `origin/main`).**
  - **`Core/CSharp/PortugueseFactionPatches.cs`:** adicionados `HistoricStringExpanderPronounPatch` (`subjectPronoun`/`objectPronoun`/`possessivePronoun` de sultões em PT-BR sem afetar `BornAsHeir`), `MissileWeaponDetailedStatsPatch` (`Classe da Arma`, `Precisão`, `Disparo em leque`, `-25 de Velocidade de Movimento`, penetração), `SkillReplacerBaseSkillNamePatch` (`Você aprende Amputar Membro!`), `MinerDisplayNamePatch` (`minadora/bombardeira Mk`), `ConfirmUseImportantVerbPatch` (`use+up` → `consumir`, etc.), `PowerEntryRequirementRenderPatch` (atributos em PT-BR), `SPNodeModernUITextPatch` (pré-requisitos com `GetDisplayName()`) e `SkillPurchaseConfirmNamePatch` (popup de compra com `GetDisplayName()`, ex.: `Açougue`).
  - **XML/JSON:** `Base/Strings.Etapa6.HistoriaEVilas.xml` (`=subject.verb:Está=`), `Base/historyspice.pt-BR.lore.json` (`professions.@random.singular|title`), `Base/Strings.Fixas.Manual.xml` (Néctar dos Devoradores e popups de avanço rápido de mutação `Mutations.cs:1354/1376`).
  - **Validação & deploy:** `validate_mod.py` `[SUCESSO]` (`6 JSONs`, `112 XMLs`, `13.052 <string>`, `0` erros), `verify_compile.ps1` `[OK]` (`0` erros), `deploy_mod.ps1` `[OK]` (`142` arquivos sincronizados).

- **2026-12-22 (noite) — Antigravity (Gemini):** **Commit + push das Rodadas 3–5/PDF (`0c1a64f`) e ETAPA 6 (Procedural e Lore) 100% concluída (7/7 lotes), validada, compilada e instalada!**
  - **Commit/push prévio:** `0c1a64f` enviado para `origin/main` (22 arquivos das Rodadas 3–5 + `docs/APRESENTACAO_CAVES_OF_QUD_PTBR.pdf`).
  - **Planejamento e aprovação:** `docs/ETAPA6_PLANO_LOTES.md` (7 lotes L1–L7) e todas as decisões registradas em `docs/GLOSSARIO.md` §10.
  - **L1 — Facções, Segredos, Bétilos e Remanescentes `2.0.213.26`:** `Base/Factions.xml`, `Base/ChiliadFactions.xml`, `Base/SparkingBaetyls.xml` (sem gênero), `Base/Strings.Etapa6.FaccoesEBatilos.xml`, `Base/Strings.Etapa6.RemanescentesUI.xml`, `Core/CSharp/PortugueseFactionPatches.cs` (artigos `o/a/os/as/ês` por facção, `GetFormattedGroupName`, `faction.the.name#color`) e suporte a remoção de `|possessive` em `tools/validate_mod.py`.
  - **L2 — Nomes, Heróis e Dimensões:** `Base/Naming.xml` (364 templates/valores; sílabas alienígenas originais preservadas) + `Base/Strings.Etapa6.NomesEHerois.xml` (79 strings 100% sincronizadas com `Naming.xml`).
  - **L3 — `HistorySpice` Base:** `Base/historyspice.pt-BR.base.json` (`2.825` strings, 0 arrays sem `=`, `compêndio` para `omnibus`).
  - **L4 — `HistorySpice` Lore & Relíquias:** `Base/historyspice.pt-BR.lore.json` (`1.194` strings, `spice.pronouns` em `ele/ela/elu` e `seu/sua/sue`) + `Base/Relics.xml` (`102` mapeamentos acoplados a `spice.itemTypes`).
  - **L5 — `HistorySpice` Culinária & *Diaspora*:** `Base/historyspice.pt-BR.culinaria.json` (`1.785` strings), `DLC_Diaspora/historyspice.pt-BR.diaspora.json` (`amido`/`lignina`) e `Base/Strings.Etapa6.Culinaria.xml` (`32` strings).
  - **L6 — Fecho 100% de `Strings.example.xml`:** `Base/Strings.Etapa6.HistoriaEVilas.xml` (`445` strings → **`6.244/6.244` = `100%`**!).
  - **L7 — Corpus de Markov & Micro-patches:** `Base/LibraryCorpus.pt-BR.json` (`776 KB`, **35.357 palavras** = 51 livros de Qud + *Os Sertões: A Terra III–V* + *A Filosofia da Natureza dos Naturalistas* de Antero de Quental; `28.447` estados, `0` dead-ends) + `Core/CSharp/PortugueseMarkovPatch.cs` (`EnsureCorpusLoaded` só em `pt-BR`, fix `: Unabridged`, `GenerateSeedFromWord` sem loop infinito e `LoreGenerator.RuinOfHouseIsnerLore` em PT-BR).
  - **Testes in-game da Etapa 6 (24 prints + `Player.log`) e 12 ajustes finos:** aprovados bétilo faiscante sem gênero, livros de Markov PT-BR (`LibraryCorpus.pt-BR.json` carregado sem erros), livros de receitas, heróis lendários (`Naming.xml`), Reputação (Clássico/Errante), santuário de Resheph e log de combate; corrigidos `Factions.HandleFactionNode` (`Parent` preservado), `=sultanTerm=` override oficial (`sultão`/`sultões`), artigos femininos em cultos procedurais (`A Linhagem de...`), `PostProcessorArticlePortuguesePatch` (`|article=` → `um/uma/uns/umas`), `embraced=` em particípio (`abraçado/aceito/adotado/esquecido`), `GivesRepContractionsPatch` (contrações inclusive com tags de cor), `JournalScreenGetSultansDisplayNamePatch` (`Histórias de Sultões`), `JournalLineSetDataContractionsPatch` (`-conhecido pelos aldeões de Joppa`), `You learn to cook *!`, `Value=", "` em receitas e `BaseBaboon` em `AnimalEpiceno`.
  - **Validação final & push:** `validate_mod.py` `[SUCESSO]` (`6 JSONs`, `112 XMLs`, `13.030 <string>`, `0` erros), `verify_compile.ps1` `[OK]` (`0` erros), `deploy_mod.ps1` `[OK]` (`142` arquivos sincronizados); commit e push enviados para `origin/main`.

- **2026-12-22 — Antigravity (Gemini):** **Bateria de testes completa da Etapa 5 (Rodadas 3–5, ~70 prints + `Player.log`), ~20 patches de motor/UI e PDF temático de apresentação (commit e push em `origin/main`).**
  - **Correções de motor C# (`Core/CSharp/`):**
    - `PortuguesePronounPatches.cs` + `TranslatorPortuguese.cs`: corrigido `AnimalEpiceno` (ignorando 19 `ConversationID` genéricas de animais/robôs), criado `NeutroPessoalNaoHumanoide` (monstros/plantas/robôs `neuterperson` seguem `FromWord`, preservando `i/ilo/i` para jogador/humanoides/NPCs nomeados como Tikva) e corrigidos objetos inanimados no plural (`obj.Brain == null` usa `FromWord`, `umas dunas de sal`).
    - `PortugueseDidXPatches.cs`: corrigido `=object.a=`/`=subject.A=` → `=object.an=`/`=subject.An=` (restaurava o nome em `"Você é engolfada por ..."`).
    - `PortugueseDeathReasonPatches.cs` + `PortugueseMessagePatches.cs`: `TraduzirTerceiraPessoa` para morte de companheiros (`died in the explosion of *`), remoção do `"\nYou are now {{|}} and {{|}}."` vazio do jogo base (`Food.cs:209`), tradução do **Menu de Pausa** (`PauseMenuOptionsPatch`) e do **menu de ações de comércio** (`TradeUI`: `selecione uma ação`, `Olhar`, `Adicionar à troca`, `Identificar`, `Reparar`, `Recarregar`, `Ler`).
    - `PortugueseStage3Patches.cs`: `You read X.` → `Você leu X.` e desestabilização de genoma em `JournalAccomplishmentPatch`.
    - `PortugueseConversationPatches.cs`: adicionados `LandmarkDirectionsPatch` (parasangas/cardeais/10 marcos no Diário), `HeirloomsBookTitlePatch`/`ContentsPatch` (*Heranças de Qud*), `SocialRolesDisplayPatch` + `ConversationAppendPatch`, **`ManualDisplayTopicPatch` + `HelpSidebarTopicPatch`** (corrigindo 2 bugs do jogo base no Manual e índice lateral!), `LayMineDisplayNamePatch`, `SkillOrPowerDisplayNamePatch` + `CyberneticsChip*` (bug de `SkillFactory.GetSkillOrPowerName` + `chip de perícia/esquemas`), `RandomStatuePatch`, **`PowerTransmissionBehaviorPatch`/`ReadoutPatch`** (4 redes: elétrica, hidráulica, mecânica, biomecânica), **`CyberneticsTerminalFooterPatch`/`ContentPatch`** (todas as 13 telas do Nicho da Ascensão), `ChatShortDescriptionPatch` (`Nela se lê:`), `DromadCaravanMapNotePatch`, **`DisableConvertAtoAnPatch`** (impede `Grammar.ConvertAtoAn` de virar `"a"` português em `"an"` nos Evangelhos de Resheph), **`CorpusCholiysCureLiquidPatch`** (traduz `=GR1..3=`, `=IS1=`, `=MC1=` via nome localizado do líquido) e `BitLockerNoBitsPatch` (`nenhum bit`).
  - **Correções XML (`Base/`):** `Strings.Efeitos.xml` (`apagar`, `AJUDA`, `MAPEAMENTO DE CONTROLES`, `Este Item`, `Item Equipado`, `Poço Argênteo`), `Strings.Etapa4.Parte10.xml` (corrigido `=subject.gen=` → `=player.gen=` em `Faction Holy Place Text`, eliminando 36 `KeyNotFoundException: =Faction.gen=` do `Player.log`, + 16 strings de `Reputation Modify*`/`SetFactionRank`, `Castas`/`Vocações` e `CrungleGaze`/`StoneGaze`/`UrchinBelcher`), unificação de `lbs.` → `lb` (usuário optou por manter `lb`), `Strings.Fixas.Manual.xml` (refeição, possessivos `*'`, `strikes`, `dromad caravan`, críticos à distância `critically [hit]`), `Strings.Etapa5.UIeDiario.xml` (`algumas ruínas esquecidas`), `tools/validate_mod.py` (`possessiveTerm`).
  - **Apresentação em PDF:** gerado `docs/APRESENTACAO_CAVES_OF_QUD_PTBR.pdf` (12 páginas A4, tema escuro terminal/códice de Qud, arte oficial Steam + 15 prints reais PT-BR em largura cheia ~185 mm, revisado página a página).
  - **Validação & status:** `validate_mod.py` `[SUCESSO]` (0 erros, 1 JSON, 102 XMLs, 12.288 `<string>`), `verify_compile.ps1` `[OK]` (0 erros), `deploy_mod.ps1` `[OK]` (125 arquivos sincronizados), `Player.log` com 0 `patch ... ignorado` e 0 exceções C#/XML. Alterações commitadas e enviadas para `origin/main`; levantamento da Etapa 6 iniciado nesta sessão.

- **2026-12-15 a 2026-12-21 — Antigravity (Gemini):** **Etapa 5 (Campanha) 100% concluída (Lotes 1–10) + atualização *Diaspora* `2.0.213.26`!**
  Planejamento aprovado em `docs/ETAPA5_PLANO_LOTES.md` e todas as decisões de terminologia, títulos e direção de voz aprovadas pelo usuário lote a lote e registradas em `docs/GLOSSARIO.md` §9:
  - **L1 — Joppa, Missões, UI de Diálogo e Diário:** `Base/Strings.Conversations.Joppa.xml`, `Base/Quests.xml` (28 missões) + **`Core/CSharp/PortugueseQuestLoaderPatch.cs`** (corrigindo bug do `QuestLoader.HandleQuest` que apagava `StepsByID`/XP ao carregar idioma), `Base/Strings.Etapa5.UIeDiario.xml`, `Base/Books.Joppa.xml` (7 livros). **1ª rodada de testes em Joppa (8 prints + `Player.log`):** validado ganho de XP de missão; criado **`Core/CSharp/PortugueseConversationPatches.cs`** (tags `[begin water ritual]`, `[-50 reputation]`, bloco de reputação do Ritual da Água e `SpeciesTokenPatch` para 99 espécies), corrigidos `Poço Sagrado`, `Locais >`, popup de etapa concluída e `lb`.
  - **L2 — Palafita dos Seis Dias, Mercadores e Ermos:** `Base/Strings.Conversations.PalafitaEErmos.xml` (79 grupos, 551 falas).
  - **L3 — Portão do Pedrisco, Barathrumitas e Bethesda Susa:** `Base/Strings.Conversations.PortaoDoPedrisco.xml` (18 grupos, 984 falas incluindo 4 linhas novas da `2.0.213.26` no Barathrum) + `Base/Strings.Etapa5.GolemECallToArms.xml` (26 strings).
  - **L4 — Bey Lah e *Laços e Linhagem*:** `Base/Strings.Conversations.BeyLah.xml` (16 grupos, 722 falas, trocadilhos de *Salgueiro Shakesbroto* e *Professor Cicuta Cones*) + `Base/Strings.Etapa5.KithAndKin.xml` (153 strings, soneto dinâmico rimado ABAB CDCD EFEF GG de Eskhind).
  - **Atualização *Diaspora* `2.0.213.26` (2026-12-18):** traduzidos `Mutated Spider` (**Aranha Mutante**), `Fangs` (**Presas**), `Envenom` (**Envenenar** + 3 venenos), `Digging Maw/Claw`, `&&` em `Categories.xml` e 6 personagens prontos (`DLC_Diaspora/EmbarkModules.xml`).
  - **L5 — Kyakukya, Omonporch, Ezra e Terra Franca de Yd:** `Base/Strings.Conversations.RegioesLeste.xml` (33 grupos, 688 falas; `*READOUT*` preservado em `ManyEyes`) + 3 strings `SpindleNegotiation` em `Strings.Etapa4.Parte5.xml`.
  - **L6 — Tumba dos Devoradores, Mopango, Chavvah e Escadaria da Lua:** `Base/Strings.Conversations.TumbaEChavvah.xml` (34 grupos, 874 falas; Mopango/Vivira em `ê/ile/e` totalmente neutralizado, Tikva em `i/ilo/i`, Shomer arcaico `vós/tu`) + 3 strings em `Strings.Etapa5.UIeDiario.xml`.
  - **L7 — Fim de Jogo (`HiddenConversations`) e Evangelhos de Resheph:** `Base/Strings.Conversations.FimDeJogo.xml` (8 grupos, 427 falas; `*READOUT*` preservado em `Resheph`/`ArchonHologram`, Coda em `ê/elu/e`) + `Base/Strings.Etapa5.ReshephERetomada.xml` (21 strings: 16 Evangelhos de Resheph com eras `AR`/`DR`, Retomada e Herodódico). **100% de `Strings.Conversations.example.xml` (`4.572/4.572`).**
  - **L8 — Livros Parte 1:** `Base/Books.Parte1.xml` (23 livros, 44 páginas; `Corpus Choliys` com tokens `=IS1=`..`=FCC=`, `Skybear` em dísticos rimados, `Sonnet` rimado, `EndCredits`).
  - **L9 — Livros Parte 2:** `Base/Books.Parte2.xml` (22 livros, 62 páginas; trilogia *Através do Moghra'yi* e diários de *Kaylenn Concha-de-Areia* unificados, `=SEEKERENEMY=` preservado, moldura ASCII de `MurmursPrayer`). **100% de `Books.example.xml` (`53/53`).**
  - **L10 — Manual, Tutorial e DLC *Pets of Harvest Dawn*:** `Base/Manual.xml` (12 tópicos, raiz `<help>`), `Base/TutorialStaging.xml` + 4 strings pendentes em `Base/Strings.Tutorial.xml` (`148/148`), `DLC_PetsPack1/Books.xml` (21 livros, 58 páginas, incluindo *Por Falta de um Alunamento*, poemas rimados e 3 livros de falas de ambiente) e `DLC_PetsPack1/Strings.Conversations.xml` (16 conversas únicas, 358 strings com `Context`/`ID` exatos via `Unindent`, corrigindo na tradução o bug das 9 iniciais cortadas do *Moldfella*).
  - **Validação final:** `tools/validate_mod.py` `[SUCESSO]` (0 erros; 1 JSON, 102 XMLs, 12.239 `<string>`), `tools/verify_compile.ps1` `[OK]` (0 erros), `tools/deploy_mod.ps1` `[OK]` (125 arquivos sincronizados). Roteiro da bateria de testes da Etapa 5 adicionado em `docs/BATERIA_DE_TESTES.md` §8.

- **2026-12-17 — Antigravity (Gemini):** **Revisão de pronomes e linguagem neutra (consulta à comunidade NB, pré-Etapa 5).**
  Gerados parecer ilustrado em PDF (`docs/PARECER_PRONOMES_CAVES_OF_QUD_PTBR.pdf`, 9 páginas com imagens oficiais e 9 prints reais)
  e Google Forms ilustrado (`docs/CRIAR_GOOGLE_FORMS_PRONOMES.gs` + `docs/prints_parecer/`). Analisadas 2 respostas da comunidade
  (ambas recomendaram o *Guia para Linguagem Neutra (PT-BR)* de Ophelia Cassiano) e aplicadas todas as decisões aprovadas:
  - Artigo definido neutro padrão alterado de `le/les` para **`ê/ês`** (indefinido `ume/umes`), com contrações `de/des`, `ne/nes`,
    `pele/peles`, `ae/aes` e contrações de pronome **`nelu/nelus/nile/nilu/nilo/delu/delus/dile/dilu/dilo`** em `PortugueseGrammarPatches.cs`.
  - Coletivo/plural neutro (`plural`/`collective`) movido de `eles` para **`ês/elus/es`** (`GeneroPT.PluralNeutro`); `PortugueseTokens.Sujeito`
    agora preserva **`vocês`** para jogadores com `plural/player`.
  - `ze/zir` movido de `el/del` para **`ê/ile/e`** (`PronounSets.xml` + `PortuguesePronounPatches.cs`).
  - `neuterperson` (*it/its* pessoal) implementado como **`i/ilo/i`** (`GeneroPT.NeutroIlo`, artigos `i/is`/`umi/umis`, demonstrativos
    `isto`/`aquilo`, termos `amigui/filhi/irmani/progenitori`, derivação `ParaI` em `PortugueseGender.Pick` e `PortugueseConcordReplacer`).
  - `PortuguesePronounLabels.cs`: rótulos no formato **`artigo/pronome/final`**, `nonspecific` → **`não especificade (ê/elu/e)`**,
    `neuterperson` → **`neutro pessoal (i/ilo/i)`**, e correção da repetição visual `elu/elu/delu/delu`.
  - `water-sib` atualizado para **`=liquid=-=siblingTerm=`** (**água-irmão / água-irmã / água-irmane**) em `Strings.Conversations.Joppa.xml`,
    `Strings.Conversations.PortaoDoPedrisco.xml`, `Strings.Etapa4.Parte3.xml` e `GLOSSARIO.md`.
  - Bug `ancorado astralmente` / `sobrecarregado astralmente` corrigido com `{g:o:a:e}` em `Strings.Etapa4.Parte5.xml`.
  - Atualizados `docs/GLOSSARIO.md` §6 (rigor gramatical de contrações vs. possessivos, `minhe/tue/sue`, demonstrativos, regra de
    contornos neutros para todos os gêneros, `ês hartind`/`ês elverson`) e `README.md` (crédito a **Eloi Aguiar Soares (Ele/Ela)**;
    aguardando confirmação de crédito da 1ª pessoa consultada).

- **2026-12-14 — Antigravity (Gemini):** **Etapa 3 completa!** Aprovação interativa de todas as 10 propostas (lotes A–J)
  com o usuário, resolução de todos os conflitos entre lotes (`psychal` → psical; `rondure` → orbe para esferas / Redomas
  para Iber; `Holy Rhombus` → Losango Sagrado; `Great Machine` → Grande Máquina; `bop sponge/cheek` → esponja/bochecha
  balofa; `glowpad` → nenúfar-luzente; `Arrivarium` → Chegadouro; `Northwise moors` → ancoradouros rumo-norte; `Hand-E-Nuke`
  → Atômica-de-Bolso; `Smoke Lounge` → Fumódromo; `goatfolk` mantido; nomes bíblicos na grafia do jogo) e registro
  integral em `GLOSSARIO.md` seção 7. Tradução paralela dos 10 lotes (3.500 objetos em `Base/` sem duplicatas, `Mods.xml`,
  `Biomes.xml`, `Worlds.xml`, `DLC_Diaspora/*`, `DLC_PetsPack1/*` + entrada em `manifest.json`) com `<xtagGrammar Gender>`.
  Ajustes no motor C#: `Params.UsingAdjunctNoun`, `ResolveGenderAndNumber` priorizando `xtagGrammar Gender` singular
  sobre `IsPlural` quando `Count <= 1`, `MutateZoneName` (adjetivo de bioma depois do nome com `{g:o:a:e}`),
  `AnimalEpiceno` em `PortuguesePronounPatches.cs`, `PortugueseStage3Patches.cs` (`ContainerPickerTitlePatch` e
  `ZoneLandmarkAppendPatch`). Alinhamentos em `Strings.Etapa2UI.xml`, `Strings.Etapa4.Parte1..6.xml`, `Strings.Fixas.*`,
  `Strings.Efeitos.xml` (15 efeitos de tônicos). `validate_mod.py` [SUCESSO] (0 erros, 81 XMLs), `verify_compile.ps1` [OK]
  (0 erros) e instalado via `deploy_mod.ps1`. **1ª rodada de testes (15 prints em Joppa):** corrigidos artigo de
  criaturas (`O lavradora` → `A lavradora` via `PortugueseGender.Classify` em `TranslatorPortuguese`), `[pendurado]` →
  `[pendurad{g:o:a:e}]`, `* yells, '*'`, `*'s glow dims until it's extinguished.`, tela `Active Effects` / `[lying on ...]`
  / detalhes de `Prone` (`BookUIShowBookPatch` + `PortugueseDescriptionBuilder`), `JournalAccomplishmentPatch` (ritual
  da água na Cronologia) e as 7 abas do Diário em `Rótulo de Tela`. **2ª rodada de testes (12 prints + `Player.log`):**
  baú cheio/vazio, lavradora, Diário, loja, Rocha Vermelha, zonas e combate aprovados; zero patches ignorados no log;
  corrigidos cabeçalhos de categoria de inventário em `TradeLine`/`PickGameObjectLine` (`PortugueseScreenLabelPatch`),
  `craggy ledge` (`PitMaterialPatch` → `saliência escarpada`), `BuyRandomMutation Gain Mutation` (v2.0.213.23),
  `begin/stop/damage from sangrando/vazando/escorrendo/fluindo`, `AnimalEpiceno` (`A crocodilo` → `O crocodilo`),
  `Garbage` (`but you find nothing.`), `Your attack passes through`, nomeação de item inspirado e reputação insuficiente.
  **3ª rodada + Partes do Corpo (commit pós-`1124f7e`):** Etapa 3 aprovada nos prints (loja do Tam e Equipamento 100% PT-BR);
  implementado **Partes do Corpo** (`Base/Strings.PartesDoCorpo.xml` com 178 entradas `M/F/MP/FP` + `GLOSSARIO.md` seção 8 +
  `Core/CSharp/PortugueseBodyPartPatches.cs` cobrindo `BodyPart`, lateralidade posposta com concordância, prefixos curtos
  `No/Na/Nos/Nas`, `BodyPartReplacers`, `Body.Dismember` e `CyberneticsBaseItem`, testado e aprovado no jogo na anatomia de
  Caranguejo Mutante do *Diaspora* + Braços Múltiplos); adicionada busca silenciosa `TabelaDePadroes.TentarSilencioso`
  (elimina spam de `String table miss` no `Player.log`), `GameObjectDisplayName` respeitando `Params.Single` (`as bolacha-de-vinha`
  → `a bolacha-de-vinha`), `PTBR_Gender` dinâmico, tags hardcoded de efeitos em `PortugueseDescriptionBuilder` (`[vadeando]`,
  `[nadando]`, `[encerrado em ...]`, `[engolfado por ...]`, `[preso]`, `[enferrujado]`, `[rachado]`), `TonicDescriptionPatch`,
  `EnergyStorageStatusPatch` (7 estilos de carga), `EquipChargeDescriptionPatch` e strings de comer/zelote/etapa de missão/empale.
  Validado (`validate_mod.py`, 0 erros, 82 XMLs, 6.835 entradas), compilado (`verify_compile.ps1`, 0 erros) e reinstalado (`deploy_mod.ps1`, 103 arquivos).

- **2026-12-09/10 — Antigravity (Gemini):** Etapa 1 completa; início da Etapa 2 (Skills, DamageTypes, EffectsDetails,
  InventoryActions, PropertyDescriptions). Os tokens acabaram quando começava as Mutações.
- **2026-12-11 — Claude Code (testes no jogo, em andamento):** motor de pronomes (elu/ile/el, gerados → elu, divinos → Ele),
  token `=x.gen=` aplicado (~114), tokens do jogo redefinidos em PT (`PortugueseTokenPatches.cs`). Teste guiado por
  `docs/BATERIA_DE_TESTES.md`: passos 0 e 1 feitos e corrigidos (Templates.xml, Chifres, "Escolher variante", genótipos do
  Diaspora); 2ª rodada: motor DidX (`PortugueseDidXPatches.cs` + `Strings.DidX.xml`, ~300 frases) a partir do
  "You pet"; jogo inteiro descompilado em `.decomp/full/`. **Próximo: reteste (acariciar mascote, matar algo) com o
  mini-mod `tools/mod_teste_pronomes` ligado e passos 2 a 6.** 3ª–4ª rodadas: criação do Diaspora consertada
  (`PortugueseChargenPatches.cs`), rótulos de gênero/pronomes, concordância de status/ferimento/atitude/reputação,
  motor de **mensagens fixas** (`PortugueseFixedMessages.cs` + `Strings.Fixas.*.xml`, ~575 padrões, traduzidos em 4
  lotes paralelos) e textos de UI (`PortugueseUiTextPatches.cs`). Passo 1 aprovado; passo 2 quase todo; **próximo:
  passo 3 (combate) para testar as mensagens fixas.** Termos pendentes listados no roteiro (seção do motor).
  5ª rodada (fim da sessão): um patch com alvo ambíguo (`GivesRep.AppendReputationDescription`) fez o Harmony parar e
  desligou a conjugação ("se banhas", "acertas") → corrigido + `PortuguesePatchGuard.cs` (todo patch por reflexão tem
  `Prepare()`: se falhar, só ele é pulado e o log mostra "TraducaoPTBR: patch X ignorado"). Golpes corpo a corpo/
  bloqueio nas mensagens fixas; 27 nomes de habilidade fixos no código (`Strings.Etapa4.SemContexto.xml`);
  "missile weapon" → "arma à distância" (decisão do usuário). **Decisão do usuário: artigo de quem tem pronomes
  neutros = le/les, ume/umes (sistema elu), seguindo os pronomes** — implementado em
  `TranslatorPortuguese.GeneroPorPronomes`, compilado, **ainda não instalado nem testado e falta registrar no
  GLOSSARIO.md seção 6**. **Próxima sessão:** instalar, reiniciar o jogo e retestar a seção "▶ Próxima rodada" do roteiro
  (verbos de volta, "Satisfeite", golpes, "Le clone"); conferir no `Player.log` se há "patch ... ignorado".
  Pendências anotadas no roteiro: inglês nas telas OPTIONS/Mods ("Version", "Size", "Back", "Save and Reload", "Undo"),
  `GetVerb` obsoleto (3 avisos), jogo atualizado para 2.0.213.20 (reconferir strings novas).
- **2026-12-12 — Claude Code (bateria concluída + início da Etapa 3):** bateria de testes das Etapas 1, 2 e 4
  concluída no jogo (passos 0–6; Neek "Neutre"/elu via desejo Ctrl+W). Correções: rótulos de efeito com concordância
  (~30), lápide/resumo do jogo, dano com origem, "de você" → possessivo (nomes longos e coloridos), falas do zelote,
  títulos fixos de tela (`UITextSkin.Apply` + tabela "Rótulo de Tela"), rótulos de escolha de direção, painel e
  motivos de nível de mutação, `DisplayType` das categorias, tabela "Termo" (nomes de atributo). **Etapa 3:** motor de
  nomes (`PortugueseDescriptionBuilder`), `Liquids.xml` (termos aprovados após pesquisa de lore), misturas de líquidos.
  Último commit da sessão: `859d377`. Decisões: Disparada não causa exaustão (item do roteiro corrigido); dois
  "cobertos" juntos ficam sem "e" (usuário aprovou como está).
- **2026-12-12 (2ª sessão) — Claude Code (planejamento da Etapa 3):** objetos divididos em 10 lotes por
  `tools/etapa3_lotes.py` (listas em `.decomp/etapa3_lotes/`, fora do Git); propostas de termos dos 10 lotes escritas
  por agentes paralelos com pesquisa na wiki (API MediaWiki via curl). Nada traduzido ainda. Achados no plano
  (bug da preposição do baú na Etapa 4, `Worlds.xml`, versão 2.0.213.22 do jogo).
- **2026-12-11 (noite) — Claude Code (reteste):** artigo le/ume instalado e conferido ("le clone"); verbos de volta.
  Decisões do usuário: artigo segue os pronomes; **"they" padrão de criaturas sem gênero (plantas) segue o gênero da
  palavra** (`PortugueseGender.NaoEspecificoPadrao`) — ambas no GLOSSARIO seção 6. Motor de nomes de efeito e textos
  flutuantes; "clone de"; agarrade/presa (DidX); motivos de interrupção ("algo está atirando em você"); 464 strings
  esquecidas pelo filtro da Etapa 4 (fogueira, refeições, armas, reputação). Commits 66e6ead e c0fabcc.
  Depois: tela de morte (`PortugueseDeathReasonPatches.cs`, tabela `Motivo da Morte`), "de você" → possessivo
  (`PossessivoDeVoce`), `=x.a.number=` sem artigo, motor de padrões traduz mensagens de várias linhas linha a linha
  (janela de nível de mutação), diário (`JournalMapNote`, categorias), reputação e ritual da água, bônus de armadura
  (`PortugueseArmorBonusPatch`), marca do artesão. Conferido no jogo: efeitos ("postura defensiva"), textos flutuantes
  ("*presa*"), tela de Reputação. **Lembrete:** o jogo só carrega o mod ao ABRIR (fechar e abrir; não precisa de jogo
  novo). **Próximo:** reabrir e conferir diário, nível de mutação, reputação, ritual da água, bônus de armadura e marca
  do artesão; depois passos 3 a 6 do roteiro. Pendentes decididos: coluna de segredos da Reputação → Etapa 6; partes do
  corpo → depois; adjetivo antes do nome ("um profundo poça") → Etapa 3.
- **2026-12-10/11 — Claude Code (Etapa 4):** motor de verbos (`PortugueseVerbPatches.cs`), contrações nas mensagens
  (`PortugueseMessagePatches.cs`), correção do plural de -l (nível → níveis), sem artigo antes de número;
  3.689 mensagens traduzidas em 6 partes + `Strings.Etapa4.SemContexto.xml`; validador com regras de tokens de verbo/pronome.
- **2026-12-10 — Claude Code:** Etapa 2 concluída (mutações, habilidades, Diaspora, UI, cibernética). Validador melhorado.
  Glossário consolidado. Correções a partir dos prints do usuário (vocações do Diaspora, equipamento de mutação, gases,
  reputação nas origens).
