# Parecer e Guia de Consulta — Pronomes e Linguagem Neutra na Tradução PT-BR de *Caves of Qud*

> **Objetivo deste documento:** apresentar de forma clara e transparente como a tradução não oficial em Português (Brasil) de *Caves of Qud* trata pronomes, gêneros, artigos, concordância e termos de tratamento — especialmente para personagens não binários, neopronomes e terceiros gêneros do universo do jogo — para colher feedback e revisão antes de iniciarmos a tradução dos ~16.000 diálogos da campanha (Etapa 5).

---

## 1. Contexto: por que gênero e pronomes são especiais em *Caves of Qud*

*Caves of Qud* dá destaque incomum à diversidade de gêneros e pronomes:
- Na criação de personagem, quem joga pode escolher **gênero** e **conjunto de pronomes** separadamente (incluindo *they/them* singular, neopronomes como *sie/hir*, *xe/xem*, *ze/zir*, pronomes plurais e até conjuntos personalizados).
- O mundo do jogo tem diversos NPCs importantes que usam *they/them* ou neopronomes (ex.: **Warden Une**, **Mayor Haddas**, **Pax Klanq**, **Ehalcodon**, **Moldfella**, **Asphodel**, **Sixshrew**), além de culturas com gêneros próprios no lore — como os **hindren** (que possuem um terceiro gênero chamado **hartind**, usando *they/them*) e os **mopango** (que usam **elverson** — *ey/em/eir*).
- O jogo monta frases dinamicamente em tempo real combinando pronomes, verbos, adjetivos, títulos e termos de tratamento (como *water-brother / water-sister / water-sib* no Ritual da Água).

**O desafio em Português (Brasil):**
Em inglês, adjetivos (*wounded, stunned, friendly, wet*), artigos (*the, a*) e quase todos os títulos (*Warden, Mayor*) são invariáveis em gênero. Em português, tudo isso flexiona — e **não há uma norma gramatical única consolidada** para linguagem neutra em PT-BR.

Até aqui, implementamos uma primeira versão funcional (já testada no jogo nas Etapas 1 a 4 — menus, interface, itens, criaturas e logs de combate), baseada no **sistema elu** (referência adotada também na localização oficial PT-BR de *Baldur's Gate 3*). Agora, antes de entrar na **Etapa 5 (diálogos, missões e livros)**, queremos revisar essas escolhas com um olhar atento e especializado.

---

## 2. O que está implementado hoje no mod

### 2.1. Tabela de pronomes

| Original (EN) | Quem usa no jogo | Tradução atual (PT-BR) | Reflexivo |
| :--- | :--- | :--- | :--- |
| `you` | Jogador | **você / seu** | si mesmo / mesma / mesme |
| `he / him / his` | NPCs masculinos, machos hindren | **ele / dele** | si mesmo |
| `she / her / hers` | NPCs femininos, fêmeas hindren | **ela / dela** | si mesma |
| `they / them / their` *(singular, nonspecific)* | NPCs não binários (Haddas, Une, Moldfella, etc.) e jogador | **elu / delu** | si mesme |
| `they / them` *(hartind)* | 3º gênero dos hindren (ex.: Lulihart) | **elu / delu** | si mesme |
| `ey / em / eir` *(elverson)* | Mopango / elversons | **ile / dile** | si mesme |
| `sie / hir` | Neopronome (jogador / opção) | **elu / delu** | si mesme |
| `xe / xem / xyr` | Neopronome (Asphodel, Sixshrew, jogador) | **ilu / dilu** | si mesme |
| `ze / zir` | Neopronome (jogador / opção) | **el / del** | si mesme |
| `qe / qem / qyr` | Ehalcodon | **elu / delu** | si mesme |
| Neopronomes gerados proceduralmente | NPCs com pronome sorteado (`generate`) | **elu / delu** | si mesme |
| `it / its` *(neuter)* | Objetos, robôs sem gênero, animais | **ele / ela** (conforme o gênero gramatical da palavra) | si mesmo / mesma |
| `they / them` *(plural)* | Grupos, coletivos | **eles / elas / deles / delas** | si mesmos / mesmas |
| `He / Him / His` *(divino)* | Oboroqoru (o Deus Símio) | **Ele / Dele** (sempre com maiúscula) | Si Mesmo |

### 2.2. Artigos (definidos e indefinidos)
- **Regra atual:** o artigo de uma pessoa ou criatura **segue os pronomes**, não o gênero biológico/interno.
  - Pronomes masculinos → **o / os**, **um / uns**
  - Pronomes femininos → **a / as**, **uma / umas**
  - Pronomes neutros (`elu`, `ile`, `ilu`, `el`, *they* singular, *hartind*, *elverson*, gerados) → **le / les**, **ume / umes**
    - *Exemplos no jogo:* `"Le clone de Golisprig se banha ao sol."`, `"Le lavradore de vinha-d'água colhe uma bolacha-de-vinha."`, `"Você passa por ume viajante."`
- **Exceção para plantas, objetos e animais selvagens:** no código original do jogo, toda criatura com cérebro sem gênero declarado recebe `nonspecific` (*they*) por padrão (incluindo plantas como *trepadeira* e monstros), e animais selvagens sorteiam macho/fêmea aleatoriamente. Para não gerar frases estranhas como `"Le trepadeira"` ou `"A crocodilo"`, decidimos que **plantas, objetos e animais selvagens não falantes** seguem o **gênero gramatical da palavra** em português (*"a trepadeira"*, *"o crocodilo"*). Continuam usando linguagem neutra: **o jogador, clones, NPCs nomeados, NPCs com gênero neutro/sorteado no blueprint e humanoides/seres sapientes**.

### 2.3. Flexão de adjetivos, estados, títulos e profissões
Adjetivos, particípios, status e títulos honoríficos concordam dinamicamente com o gênero/pronomes usando a terminação **`-e`** para o neutro:

- **Status e efeitos:**
  - *Sated / Quenched:* `Satisfeito Saciado` / `Satisfeita Saciada` / **`Satisfeite Saciade`**
  - *Friendly / Average / Perfect:* `Amistoso, Mediano, Perfeito` / `Amistosa, Mediana, Perfeita` / **`Amistose, Mediane, Perfeite`**
  - *Combate e condições:* `feride`, `atordoade`, `confuse`, `molhade`, `ensanguentade`, `prese`, `caíde`, `deitade em uma cama`, `murchade` / `murche`, `empalade`, `desmembrade`, `decapitade`
  - *Reputação:* `Amade por...`, `Admirade por...`, `Favorecide por...`, `Malviste por...`, `Desprezade por...`
- **Títulos e papéis de NPCs neutros:**
  - `Warden Une` → **Guardiane Une**
  - `Mayor Haddas` → **Prefeite Haddas**
  - `Ciderer Erah` → **Sidreire Erah**
  - `watervine farmer` → **lavrador / lavradora / lavradore de vinha-d'água**
  - **Slynth** (espécie sem gênero binário no fim do jogo): optamos por usar **papéis epicenos** (invariáveis em gênero) sempre que possível — *irrigante, sentinela, flautista, asceta-da-chave, salmista, camarada*.
- **Regra de reescrita quando o neutro soa estranho:** em frases fixas onde a forma em `-e` fica muito artificial (ex.: *"morto"* → *"morte"* confunde com o substantivo *a morte*), o guia da tradução recomenda reescrever de forma neutra natural (*"abatide"* ou *"vítima fatal"*, *"você morreu"*).

### 2.4. Termos de tratamento e parentesco (`Genders.xml` / `PronounSets.xml`)
Usados em diálogos, descrições e no Ritual da Água:

| Original (EN) | Masculino | Feminino | Neutro (atual) |
| :--- | :--- | :--- | :--- |
| `man / woman / person (human)` | homem | mulher | **pessoa** |
| `boy / girl / child` | menino | menina | **criança** |
| `friend` | amigo | amiga | **amigue** |
| `son / daughter / child` *(offspring)* | filho | filha | **filhe** |
| `brother / sister / sib (sibling)` | irmão | irmã | **irmane** *(pl. irmanes)* |
| `water-brother / water-sister / water-sib` | água-irmão | água-irmã | **água-irmane** *(ou irmane de água)* |
| `father / mother / parent (progenitor)` | pai | mãe | **progenitore** *(pl. progenitores)* |
| *Hindren:* `buck / my doe / hartind` | gamo | minha corça | **hartind** *(mantido do lore)* |

### 2.5. Possessivos
- Em português, `seu / sua` concorda com a **coisa possuída** (*"sua espada"*, *"seu escudo"*), não com quem possui. Por isso, na maior parte das frases usamos `seu / sua` normalmente, e usamos **`delu / dile / dilu / del`** quando é preciso marcar quem possui (*"a espada delu"*).
- Quando o possessivo acompanha diretamente um termo neutro de pessoa (como em um mural do jogo: *`=player.gen:seu:sua:sue= =player.gen:irmão:irmã:irmane= de água`*), usamos **`sue`** (*"sue irmane de água"*).

### 2.6. Rótulos na criação de personagem
Na tela "Personalizar Personagem", o jogador vê atualmente:
- **Escolher Gênero:**
  - `masculino (ele)`
  - `feminino (ela)`
  - `não especificado (elu)` *(original: `nonspecific`)*
  - `pessoa neutra (ele/ela conforme o nome)` *(original: `neuterperson` — em inglês usa `it/its`)*
  - `hartind (elu)`
  - `elverson (ile)`
  - `neutro (coisa)` *(original: `neuter`)*
  - `plural (eles)`, `coletivo (eles)`, `masculino plural (eles)`, `feminino plural (elas)`, `macho hindren (ele)`, `fêmea hindren (ela)`
- **Escolher Conjunto de Pronomes:**
  - `elu/delu/si mesme/pessoa/criança/amigue/filhe/irmane/progenitore`
  - `ilu/dilu/si mesme/pessoa/criança/amigue/filhe/irmane/progenitore` *(para `xe/xem`)*
  - `el/del/si mesme/pessoa/criança/amigue/filhe/irmane/progenitore` *(para `ze/zir`)*
  - `ele ou ela (conforme o nome)/pessoa/criança/amigue/filhe/irmane/progenitore` *(para `it/its`)*

---

## 3. Pontos em que gostaríamos muito do seu parecer

Fique à vontade para comentar livremente tudo o que notar, mas estes **7 pontos** são os mais importantes para definirmos antes de traduzir os diálogos da Etapa 5:

1. **Escolha dos sistemas de pronomes (`elu`, `ile`, `ilu`, `el`):**
   - Usar **elu/delu** como padrão principal faz sentido?
   - Para diferenciar os neopronomes do jogo original (`ey/em` → **ile/dile**, `xe/xem` → **ilu/dilu**, `ze/zir` → **el/del**), essas opções parecem boas e naturais para a comunidade, ou alguma delas soa estranha/pouco usada (especialmente `el/del` ou `ilu/dilu`)?

2. **Uso dos artigos neutros (`le / les` e `ume / umes`):**
   - Frases como *"Le clone de..."*, *"Le lavradore de vinha-d'água se senta"* e *"Você passa por ume viajante"* soam bem e acolhedoras, ou prefere outra estratégia (por exemplo: omitir o artigo quando a frase permitir, ou usar `ê`/`el` em vez de `le`)?

3. **Flexão em `-e` em adjetivos, estados e títulos:**
   - Em rótulos de jogo como **`Amistose, Mediane, Perfeite`**, **`Satisfeite Saciade`**, **`Malviste por...`**, **`Guardiane Une`**, **`Prefeite Haddas`**, **`Sidreire Erah`**:
     - Você prefere **manter a flexão explícita em `-e`** (deixando a identidade neutra bem visível na interface e nos títulos)?
     - Ou em alguns casos específicos prefere **reescrita neutra sem flexão** (ex.: *"Sem ferimentos"* em vez de *"Perfeite"*, *"Guardião/Guardiã"* → *"Vigia"* ou *"Guarda"* em vez de *"Guardiane"*)?
     - Alguma palavra dessa lista soou estranha ou ambígua (ex.: `murche`, `malviste`, `sue`, `sidreire`)?

4. **Termos de tratamento e parentesco nos diálogos (Etapa 5):**
   - O que acha de **`amigue`**, **`filhe`**, **`irmane`**, **`água-irmane`** (*water-sib*) e **`progenitore`**?
   - Em especial sobre `progenitore` (em vez de `progenitor` ou `genitore`) e `água-irmane` (ou `irmane de água`): qual forma soa mais natural e respeitosa em diálogos literários de ficção científica/fantasia?

5. **Rótulos na tela de criação de personagem:**
   - `não especificado (elu)` é tradução literal de `nonspecific`. Seria melhor manter assim ou nomear como `não binário / não especificado (elu)` (ou só `não binário (elu)`)?
   - Sobre `neuterperson` (no original, pessoas que usam pronomes **`it/its`**): hoje está como `pessoa neutra (ele/ela conforme o nome)`. Em português não existe um equivalente direto de *it/its* para pessoas — essa solução faz sentido, ou seria melhor outra abordagem (como usar `elu`, `isso`, ou deixar uma explicação diferente no rótulo)?

6. **Pronome possessivo (`seu/sua` vs. `sue`):**
   - Concorda com a regra atual de usar `seu/sua` concordando com o *objeto* (*"sua espada"*, *"seu odre"*) + `delu/dile` quando marca o dono, usando `sue` só quando acompanha substantivo neutro de pessoa (*"sue irmane"*)? Ou prefere usar `sue` mais amplamente / evitar `sue`?

7. **Jogador com conjunto de pronomes plural (`plural/player` — "vocês"):**
   - No jogo original, quem escolhe pronome plural recebe `"You..."` (que em inglês é igual no singular e no plural). Em português, há milhares de mensagens fixas escritas com `"Você..."`, o que faz o jogo misturar *"Você passa por uma porta"* com *"Vocês acariciam Moldfella"*.
   - A solução técnica mais limpa seria padronizar a 2ª pessoa do jogador sempre como `"você"` singular (mantendo pronomes plurais em 3ª pessoa para NPCs/clones coletivos), ou vale preservar `"vocês"` mesmo com alguma mistura nos logs?

---

## 4. Roteiro de prints sugeridos para mostrar visualmente no jogo

Para a pessoa convidada ver **na prática** como tudo aparece hoje (em ~5 minutos no jogo):

1. **Tela de criação — "Escolher Gênero":** Novo Jogo → Mutante → última tela (*Personalizar*) → clique em **Gênero** e tire print da lista inteira.
2. **Tela de criação — "Escolher Conjunto de Pronomes":** na mesma tela, clique em **Pronomes** e tire print da lista de conjuntos (`elu/delu/...`, `ilu/dilu/...`, `el/del/...`).
3. **Personagem `elu` em Joppa (HUD + Olhar em si mesme):** crie um personagem rápido com gênero **`não especificado (elu)`** e **mascote `Moldfella`** → tire print da barra superior (`Satisfeite Saciade`) e aperte `L` (Olhar) em si mesme (`Amistose, Mediane`, `Perfeite`).
4. **Olhar no mascote `Moldfella`:** aperte `L` no Moldfella (que já nasce ao seu lado em Joppa!) — mostra descrição, atitude (`Amistose, Mediane`), `Perfeite`, e ações no log com `elu`/`delu`.
5. **NPCs neutros com título (usando *Wish* `Ctrl+W`, sem precisar viajar):**
   - Aperte `Ctrl+W` → digite `Une` (ou `spawn:Une`) e dê `L` (Olhar) em **Guardiane Une**.
   - Aperte `Ctrl+W` → digite `Haddas` e dê `L` em **Prefeite Haddas** (mostra título `Prefeite` e descrição com `Elu se ergue...`).
   - Aperte `Ctrl+W` → digite `Lulihart` e dê `L` em **Lulihart** (personagem *hartind*, 3º gênero dos hindren).
6. **Log de ação / Ritual da Água com personagem `elu`:** faça o Ritual da Água com Mehmet ou Argyve em Joppa e tire print da fala em que o NPC te chama de **`água-irmane`** (ou dê `Ctrl+W` → `cloning` / beber poção de clonagem para mostrar **`Le clone de ...`** no registro de mensagens!).
