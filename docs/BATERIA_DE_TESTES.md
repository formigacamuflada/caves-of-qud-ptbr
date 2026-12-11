# Bateria de testes no jogo — Etapas 1, 2 e 4 + motor (pronomes, concordância, tokens)

> Versão do mod: commit `5409c56` (instalado em 2026-12-11). **Teste em andamento: 2026-12-11** — jogo build **2.0.213.20** (Diaspora Beta).
> Tempo estimado: 40–60 min. Marque `[x]` no que passar e anote o que falhar (print + passo).
> Ainda **é esperado** ver em inglês: nomes de itens, criaturas, líquidos, terrenos e zonas (Etapa 3), diálogos e missões
> (Etapa 5), nomes de facções e lugares lendários (Etapa 6). Não precisa anotar esses.

---

## 0. Preparação (5 min)

- [x] Abrir o jogo pela Steam. **Se aparecer qualquer janela ou texto vermelho de erro ao carregar, tire print** (é o teste mais importante: o motor C# mudou bastante).
- [x] Menu Principal → **Mods**: "Tradução Português (Brasil)" habilitado.
- [x] Idioma: **Português (Brasil)** (coluna da direita do menu).
- [x] Ligar o registro de textos sem tradução:
  1. **Opções → Aplicativo →** marcar **"Mostrar opções avançadas"**.
  2. **Opções → Depuração →** marcar **"Mostrar opções de Depuração (Tradução)"**.
  3. **Opções → Depuração (Tradução) →** marcar **"Registrar no Player.log strings ausentes na tradução"**.
- [x] (Opcional, ajuda muito) **Opções → Depuração →** marcar **"Habilitar salvar e carregar manual"**, para recarregar e repetir testes.
- [ ] **Ligar a escolha de gênero e pronomes** (o jogo vem com ela desligada; necessária para os passos 1, 4 e 5):
  1. Conferir que a pasta do mini-mod está em
     `%USERPROFILE%\AppData\LocalLow\Freehold Games\CavesOfQud\Mods\TesteEscolhaPronomes`.
     Se não estiver, copiar do projeto (PowerShell, na pasta do projeto):
     `Copy-Item -Recurse tools\mod_teste_pronomes\TesteEscolhaPronomes "$env:USERPROFILE\AppData\LocalLow\Freehold Games\CavesOfQud\Mods\"`
  2. Menu Principal → **Mods** → habilitar **"[Teste] Escolha de gênero e pronomes"** (deixar a tradução também habilitada).
  3. **Reiniciar o jogo** (o jogo lê `Genders.xml`/`PronounSets.xml` só ao iniciar).
  4. Onde aparece: na **última tela da criação de personagem** (a de **Nome:** e **Mascote:**) surgem as linhas
     **"Gênero:"** e **"Pronomes:"**. Selecione a linha e escolha na janela "Escolher Gênero" / "Escolher Conjunto de Pronomes".
     Os nomes dos gêneros podem aparecer em inglês (female, male, nonspecific...), pois o `Genders.xml` não é traduzível.
  5. Já no jogo, dá para trocar os pronomes na **ficha do personagem** (tecla **P** na tela de atributos).
  6. **Depois de terminar os testes, desabilite o mini-mod** em Mods.


**Resultado do passo 0 — ✅ aprovado**
- Sem tela de erro; mod com "# SCRIPTS" e "# PATCHES DO HARMONY". `Player.log`: tradutor carregado
  (`Loaded translator provider ... TranslatorPortuguese pt-BR`), nenhuma exceção.
- ⚠️ 3 avisos de compilação: `GameObject.GetVerb` obsoleto em `PortugueseTokenPatches.cs` (funciona; trocar pelo replacer
  `=object.verb:...=` numa próxima rodada).
- ⚠️ Jogo atualizado para **2.0.213.20** (a varredura foi na .19): conferir se há strings novas no `ExampleLanguage`.
- ❌ Inglês na interface (corrigir): título **"OPTIONS"** da tela de opções; tela de **Mods**: "Version", "Size",
  "Location", "Tags", **"[Esc] Back"**, **"[r] Save and Reload"**, **"[u] Undo"**.

---

## 1. Criação de personagem (10 min)

Comece **Novo Jogo → Mutante → Personalizar**.

- [ ] **Tela de mutações:** os nomes abaixo devem estar em português:
  - [ ] Chifres [V], Bico [V], Garras Escavadoras [V]
  - [ ] Ferrão (Veneno Desnorteante / Paralisante / Tóxico)
  - [ ] Geração de Gás Corrosivo, Geração de Gás Sonífero
  - [ ] Descrição de **Chifres**: "Chifres despontam da sua cabeça" e "Chifres são uma arma natural..." (sem "jut"/"are")
- [ ] Apertar **[V]** em Chifres: variantes em português (chifre, elmo ósseo, galhada, chifre espiral).
- [ ] **Escolha de gênero/pronomes** (com o mini-mod do passo 0 ligado; última tela, linhas "Gênero:" e "Pronomes:"):
  escolher gênero **female** e Pronomes `<do gênero>` → personagem feminina (usada no passo 4).
  Para o teste neutro: gênero **nonspecific** ("não especificado") ou Pronomes **elu/delu**.
  Se as linhas não aparecerem, o mini-mod não está ativo: refazer o passo 0 e reiniciar.
- [ ] **Local inicial:** os cartões mostram **"colinas / vila"** (local em destaque na 1ª linha) e a barra de cima mostra "colinas", não "vila das".

**Com o DLC Diaspora** (opcional, mais 5 min): Novo Jogo → **Planta Mutante → Trepadeira Mutante**:
- [ ] Vocações humanoides em português (**Arconauta**, Pistoleiro, Saqueador... e "Alastradora"/"Traidora" para a trepadeira).
- [ ] Na origem "ermos": linha "**+200 de reputação com** ..." (o nome da facção ainda pode estar em inglês).
- [ ] Barra de habilidades no jogo: **Enraizar** e **Banhar-se ao Sol** (antes: "Take Root", "Bask").


**Resultado do passo 1 (1ª rodada) — ⚠️ aprovado com correções**
- ✅ Nomes de mutações e variantes (Chifres/Chifre/Elmo Ósseo/Galhada/Chifre Espiral, Bico, Ferrões, Gerações de Gás,
  Garras/Garras Escavadoras, incompatibilidade "Garras é incompatível com Garras Escavadoras"), vocações (Arconauta,
  Pistoleiro...), barra de navegação e local de origem (Joppa). Chegada em Joppa e registro em português.
- ❌→🔧 Descrição dos Chifres mostrava `=horns.isPlural:...=` cru e "A/An chifre": na criação o chifre não é objeto ainda.
  Corrigido com `=horns.verb:desponta=`/`=horns.verb:é=` + patch de plural para esse caso (`GenderedNounVerbPatch`).
- ❌→🔧 "rounds" (Duração/Recarga): faltava `Templates.xml` (unidade padrão) → criado com "rodada".
- ❌→🔧 Janela "Choose variant" → patch de títulos de `Popup.PickOption` ("Escolher variante").
- ❌→🔧 Informações do genótipo redefinidas pelo Diaspora ("Mutations + 12 mutation points", "Balanced attribute
  progression", "Hands make it easy to wield guns" + 3) → traduzidas.
- ⏳ Nomes de facção (birds, antelopes, goatfolk, mysterious strangers) → Etapa 6. "chrome revolver" → Etapa 3.
- ℹ️ **Não há escolha de gênero/pronomes**: o jogo vem com `EnableSelection="false"`. Para testar, instalei o mini-mod
  **"[Teste] Escolha de gênero e pronomes"** (fonte em `tools/mod_teste_pronomes/`): habilite-o em **Mods** e reinicie;
  a opção aparece em **Personalizar**. Desligue-o depois dos testes.
- **Reteste** (após reiniciar o jogo): descrição de Chifres e variantes, "rodadas", título "Escolher variante",
  informações do genótipo, e criação com gênero **feminino**.

**Resultado do reteste do passo 1 / início do passo 2 (2ª rodada, print da chegada em Joppa) — ⚠️ correção no motor**
- ✅ Registro de chegada em português (Joppa, Alvorada da Colheita, "Você parte rumo às cavernas de Qud", introdução).
- ❌→🔧 **"You pet NaN-N/A."** — não está na tabela de strings: o jogo monta a frase com `XDidYToZ(ator, "pet", alvo)`.
  Essa família (`DidX`, `DidXToY`, `XDidY`, `XDidYToZ`, `WDidXToYWithZ`) gera ~500 mensagens com o verbo em inglês,
  inclusive a morte (`DidX("die")` → "X dies!"). Criado o motor `PortugueseDidXPatches.cs` + tabela
  `Base/Strings.DidX.xml` (contexto `DidX`, ~300 frases; 393 das 449 chamadas de texto fixo cobertas).
  Esperado agora: "**Você acaricia** NaN-N/A.", "**O snapjaw morre!**", "**Você pega** ...".
- ⏳ "NaN-N/A rattles in awe." → tag `PetResponse` do mascote (PetsPack1) → Etapa 3 (aceita tokens `=verb:...=`).
- ⏳ "watervine farmer and Mechanimist convert", "chrome revolver" → Etapa 3; "Six Day Stilt" → Etapa 6.
- ℹ️ "Satisfeito" (fome) segue no masculino: rótulo de status ainda sem concordância (ver HANDOFF, pendências).
- **Reteste:** acariciar o mascote (ação "Acariciar" no menu do mascote) e matar algo; no `Player.log`, procurar
  `Context="DidX"` para ver frases montadas que ainda faltam na tabela.

**Criação Diaspora (Animal/Planta Mutante) — ❌→🔧 quebrada pelo mod (2026-12-11)**
- Com o mod: vocações de planta repetidas (Planta de Vaso Fugitiva / Planta Selvagem duas vezes) com **quadrados brancos**
  no lugar do ícone; vocações humanoides misturadas na mesma tela com ícone de humano; "Humanoid Callings" em inglês.
- **Referência vanilla (mod desligado, prints do usuário):** a tela "escolha a vocação" mostra só **3 opções** com ícone da
  espécie — Mascote Fugitivo / Animal Selvagem (ou Planta de Vaso Fugitiva / Planta Selvagem) + **Vocações Humanoides**.
  Escolhendo Vocações Humanoides, abre a lista humanoide com ícones da espécie (gato, flor...) e, no fim, a opção de voltar
  (**Vocações Animais** / **Vocações Vegetais**). Plantas: em seguida vem a tela **Locomoção** (Bolsas de Gás, Raízes Móveis,
  Vaso com Rodas). Nomes próprios por espécie: Flor → Flor-de-Guarda (Wallflower), Mercador de Orvalho (Dew Merchant).
- Causa: `DLC_Diaspora/Genotypes.xml` declarava `<subtypes>` (arquivo de idioma é lido como dado e duplicava os blocos).
  Correção: blocos removidos + `PortugueseChargenPatches.cs` traduz os nomes depois da carga.
- **Reteste:** Novo Jogo → Animal Mutante → Gato e Planta Mutante → Flor: comparar com a referência acima (ícones, 3 opções,
  nomes em português, tela de Locomoção nas plantas).
- ✅ **Reteste aprovado (Trepadeira Mutante → Vocações Humanoides):** ícones de trepadeira, nomes próprios da espécie
  (**Alastradora**, **Traidora**), demais vocações traduzidas, opção de voltar **"Vocações Vegetais"** e etapa **Locomoção**
  na barra.
- ✅ **Reteste aprovado (Gato Mutante → Vocações Humanoides):** ícones de gato, vocações traduzidas e opção de voltar
  **"Vocações Animais"**. Criação do Diaspora corrigida.

---

## 2. Primeiros passos e registro de mensagens (10 min)

- [ ] **Autoexplorar** (tecla de explorar): mensagens "**Você passa por** ..." (o objeto ainda em inglês é esperado).
- [ ] Quando aparecer uma criatura: "**Você vê** ... **a leste/ao norte** ... e para de explorar" — direção em português.
- [ ] Ouvir/perceber algo à distância: "**do norte**", "**de cima**" etc. (nada de "to the north"/"from above").
- [ ] **Contrações:** em nenhuma mensagem deve aparecer "**de o**", "**em a**", "**a o**" — devem sair "do", "na", "ao", "à".
- [ ] Barra de status (topo): data "**23º de Kisu Ux**" (o "º" pode parecer "°" pela fonte — está certo).

---

## 3. Combate — verbos e plural (10 min)

Lute com um **grupo** (snapjaws perto de Joppa são ideais) e depois com uma criatura sozinha.

- [ ] Singular: "**O snapjaw sofre** X de dano..." (não "sofres").
- [ ] Plural/grupo ou "conjoined": "**Os ... sofrem** X de dano" (não "sofre").
- [ ] Você: "**Você sofre** X de dano..." (não "Você take").
- [ ] Morte de inimigo: "**... morre!**" / plural "**... morrem!**".
- [ ] Erros/esquivas: nenhuma frase com "misses", "dodges", "you" em inglês.
- [ ] **Subir de nível:** "**Você subiu de nível!** Agora você está no nível 2!" (ou equivalente) e "**Você ganha** 1 Ponto de Vida" (antes: "Você gain").
- [ ] "**níveis**" escrito corretamente onde houver plural (antes saía "nívéis").
- [ ] Chance em porcentagem: "**há 25% de chance**" (sem "um 25%").

---

## 4. Concordância de gênero — personagem feminina (10 min)

Com a personagem **feminina** do passo 1:

- [ ] Ficar com fome/sede (esperar/descansar bastante): "**Você está faminta**" (não "faminto").
- [ ] Usar **Disparada** (sprint) até cansar: "**exausta**".
- [ ] Ser congelada/presa (se acontecer): "**congelada**", "**presa**".
- [ ] Habilidade que mire em si mesma, se tiver (ex.: Proselitizar/Dominação em si): "**si mesma**".
- [ ] **Morrer** de propósito (fogo é bom: "cozida viva"): tela de morte e mensagem final no feminino.
- [ ] **Nenhum** texto deve mostrar algo cru como `=player.gen:o:a:e=` ou `=subject.gen...=`. **Se aparecer, print imediato** (indica um campo que o jogo não processa).

Opcional: repetir alguns itens com personagem de **pronome neutro** (se disponível) → esperar "faminte", "exauste", "si mesme".

---

## 5. Pronomes e NPCs (10–15 min)

Levantamento feito nos arquivos do jogo (`Creatures.xml`, pets do DLC) + wiki. Pronome esperado em português entre parênteses.

**Acessíveis logo no início**
- [ ] **Joppa — lavradores de vinha-d'água** (*watervine farmers*): o gênero deles é sorteado e pode incluir "they"
  ou **neopronomes gerados pelo jogo**. Olhe (**L**) vários e leia a descrição/mensagens. Esperado: ele/ela/**elu**.
  Pronomes inventados pelo jogo agora viram **elu/delu**; se aparecer algum pronome estranho em inglês (ex.: "fae", "vae"), **print**.
- [ ] **Grit Gate** (enclave dos Barathrumitas, a nordeste de Joppa; missão principal logo depois de Joppa):
  - [ ] **Neek** — *they* (**elu/delu**)
  - [ ] **Shem -1** — robô chromeling, *they* (**elu/delu**)
  - [ ] **Euclid** — planta na sala de estudos de Barathrum, *it* (**ele**)
  - [ ] Demais Barathrumitas: gênero sorteado (podem ter "they"/neopronome)
- [ ] **Mascotes** (DLC *Pets of Harvest Dawn*; escolha em "Escolher Mascote" na criação). Pronomes conforme os arquivos do jogo:

  | Pronome no jogo | Mascotes | Esperado em PT |
  | :--- | :--- | :--- |
  | xe/xem/xyr | **Frondzie** | ilu / dilu |
  | *they* | **Ercolano**, **Gloaming**, **Herman**, **Moldfella** | elu / delu |
  | *it* | important fish, Lorent Epsome | ele/ela (gênero da palavra) |
  | sorteado | Snakelite | varia |
  | masculino | Esbear, Hylaeus, Iopinax the Younger, Lyy, Uthabatafah | ele |
  | feminino | **Man Opener** | ela |
  | padrão da criatura | E-Ros, Ebenshabat, either / or, NaN-N/A | varia |

  Melhores para testar: **Frondzie**, **Ercolano** ou **Moldfella**, e **Man Opener**. Olhe o mascote (**L**) e veja as
  mensagens de ações dele ("ilu ataca", "elu segue você"...).

**Um pouco mais adiante (opcional, nível ~8–20)**
- [ ] **Bey Lah** (vila dos hindren, missão opcional *Kith and Kin*): hindren têm gênero sorteado entre fêmea, macho e
  **hartind** (**elu**); **Lulihart**, pária hindren, é *hartind*. Termos: "gamo", "minha corça", "filhote".
- [ ] **Mecanimistas** (Six Day Stilt) e **Buscadores da Senda sem Vista**: gênero/pronome sorteado, incluindo gerados.

**Só no meio/fim do jogo (não precisa testar agora):** mopango (*elverson* → **ile**), Asphodel, Sixshrew e Santalalotze
(*xe* → **ilu**), Haddas, Pax Klanq, Une, Rainwater (*they* → **elu**), Ehalcodon (*qe/qem/qyr* → **elu**),
Oboroqoru (divino → **Ele/Dele**, com maiúscula).

**O que observar:** descrição ao olhar (L), mensagens de combate/ações do NPC ("**elu** ataca", "**delu**"),
concordância ("ferid**e**") e termos de tratamento ("amigu**e**", "irman**e**") nos diálogos que já estiverem traduzidos.

---

## 6. Interface (5 min)

- [ ] **Inventário:** categorias em português (Armas Corpo a Corpo, Munição, Comida, Tônicos...).
- [ ] Ações de item: "**seu/sua** + item" concordando (ex.: "sua adaga", "seus espinhos").
- [ ] Ficha do personagem: abas e textos de habilidades/mutações em português.
- [ ] Gerenciador de habilidades: nomes e estados (Ligada/Desligada, recarga em "rodadas").
- [ ] Campo de busca: "**<buscar>**".
- [ ] Carregar zona nova: barra inferior "**Construindo zona...**".

---

## 7. O que me enviar depois

1. **Prints** de tudo que falhou, com o número do passo (ex.: "3 — plural").
2. O arquivo **Player.log** (ou as linhas com "string table" / "TraducaoPTBR" / "Exception"):
   `C:\Users\SEU_USUARIO\AppData\LocalLow\Freehold Games\CavesOfQud\Player.log`
   (copie o arquivo para a pasta do projeto ou cole as partes com erro aqui).
3. Qualquer frase em português que soou estranha, mesmo que "funcione".
