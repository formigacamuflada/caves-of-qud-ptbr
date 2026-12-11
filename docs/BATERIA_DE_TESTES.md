# Bateria de testes no jogo — Etapas 1, 2 e 4 + motor (pronomes, concordância, tokens)

> Versão do mod: commit `9ecca28` ou posterior (já instalado na pasta Mods em 2026-12-11).
> Tempo estimado: 40–60 min. Marque `[x]` no que passar e anote o que falhar (print + passo).
> Ainda **é esperado** ver em inglês: nomes de itens, criaturas, líquidos, terrenos e zonas (Etapa 3), diálogos e missões
> (Etapa 5), nomes de facções e lugares lendários (Etapa 6). Não precisa anotar esses.

---

## 0. Preparação (5 min)

- [ ] Abrir o jogo pela Steam. **Se aparecer qualquer janela ou texto vermelho de erro ao carregar, tire print** (é o teste mais importante: o motor C# mudou bastante).
- [ ] Menu Principal → **Mods**: "Tradução Português (Brasil)" habilitado.
- [ ] Idioma: **Português (Brasil)** (coluna da direita do menu).
- [ ] Ligar o registro de textos sem tradução:
  1. **Opções → Aplicativo →** marcar **"Mostrar opções avançadas"**.
  2. **Opções → Depuração →** marcar **"Mostrar opções de Depuração (Tradução)"**.
  3. **Opções → Depuração (Tradução) →** marcar **"Registrar no Player.log strings ausentes na tradução"**.
- [ ] (Opcional, ajuda muito) **Opções → Depuração →** marcar **"Habilitar salvar e carregar manual"**, para recarregar e repetir testes.

---

## 1. Criação de personagem (10 min)

Comece **Novo Jogo → Mutante → Personalizar**.

- [ ] **Tela de mutações:** os nomes abaixo devem estar em português:
  - [ ] Chifres [V], Bico [V], Garras Escavadoras [V]
  - [ ] Ferrão (Veneno Desnorteante / Paralisante / Tóxico)
  - [ ] Geração de Gás Corrosivo, Geração de Gás Sonífero
  - [ ] Descrição de **Chifres**: "Chifres despontam da sua cabeça" e "Chifres são uma arma natural..." (sem "jut"/"are")
- [ ] Apertar **[V]** em Chifres: variantes em português (chifre, elmo ósseo, galhada, chifre espiral).
- [ ] **Escolha de gênero/pronomes** (se a tela de personalização mostrar "Gênero:" / "Conjunto de pronomes:"): escolher **feminino**.
  Se não houver essa opção, siga com o padrão e anote qual gênero o personagem recebeu.
- [ ] **Local inicial:** os cartões mostram **"colinas / vila"** (local em destaque na 1ª linha) e a barra de cima mostra "colinas", não "vila das".

**Com o DLC Diaspora** (opcional, mais 5 min): Novo Jogo → **Planta Mutante → Trepadeira Mutante**:
- [ ] Vocações humanoides em português (**Arconauta**, Pistoleiro, Saqueador... e "Alastradora"/"Traidora" para a trepadeira).
- [ ] Na origem "ermos": linha "**+200 de reputação com** ..." (o nome da facção ainda pode estar em inglês).
- [ ] Barra de habilidades no jogo: **Enraizar** e **Banhar-se ao Sol** (antes: "Take Root", "Bask").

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
  Se algum mostrar um pronome inventado (ex.: "fae", "vae"), **anote/print**: é um caso que ainda não traduzimos.
- [ ] **Grit Gate** (enclave dos Barathrumitas, a nordeste de Joppa; missão principal logo depois de Joppa):
  - [ ] **Neek** — *they* (**elu/delu**)
  - [ ] **Shem -1** — robô chromeling, *they* (**elu/delu**)
  - [ ] **Euclid** — planta na sala de estudos de Barathrum, *it* (**ele**)
  - [ ] Demais Barathrumitas: gênero sorteado (podem ter "they"/neopronome)
- [ ] **Pets** (se tiver o DLC *Pets of Harvest Dawn* ou códigos de pet; escolha o pet ao criar o personagem):
  - [ ] **Frondzie** — **xe/xem/xyr** (**ilu/dilu**): o melhor teste de neopronome
  - [ ] **Ercolano** (cadeira), **Moldfella** (fungo), **Herman** — *they* (**elu/delu**)

**Um pouco mais adiante (opcional, nível ~8–20)**
- [ ] **Bey Lah** (vila dos hindren, missão opcional *Kith and Kin*): hindren têm gênero sorteado entre fêmea, macho e
  **hartind** (**elu**); **Lulihart**, pária hindren, é *hartind*. Termos: "gamo", "minha corça", "filhote".
- [ ] **Mecanimistas** (Six Day Stilt) e **Buscadores da Senda sem Vista**: gênero/pronome sorteado, incluindo gerados.

**Só no meio/fim do jogo (não precisa testar agora):** mopango (*elverson* → **ile**), Asphodel, Sixshrew e Santalalotze
(*xe* → **ilu**), Haddas, Pax Klanq, Une, Rainwater (*they* → **elu**), Ehalcodon (*qe/qem/qyr* — ainda sem tradução),
Oboroqoru (pronomes divinos com maiúscula — ainda sem tradução).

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
