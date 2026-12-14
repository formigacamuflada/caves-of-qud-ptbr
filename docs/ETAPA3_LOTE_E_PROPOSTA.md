# Etapa 3 — Lote E: Criaturas — povoados e NPCs — PROPOSTA DE TERMOS

> **Status: APROVADA pelo usuário em 2026-12-14** (termos registrados em `GLOSSARIO.md` seção 7; todas as 10 decisões aprovadas conforme recomendado + alinhamentos: `Holy Rhombus` → **Losango Sagrado**, `Kasaphescence` → **Kasafescência**, Anexo de espécies alinhado com D/F/A incluindo `rinox`, `voider`, `crocodilo-sultão`, `minadora Mk III`, `focinho-de-bala de duas cabeças`). Pronta para tradução.

- **Volume:** 347 objetos / ~803 textos (lista em `.decomp/etapa3_lotes/E_povoados.tsv`).
- **Origem:** `Creatures.example.xml`, seções Hindren, Naphtaali, Urshiib, Dromads, Apothecaries, Tinkers, Specialty
  merchants, Joppa, Salt marsh, Six Day Stilt, Grit Gate, Bey Lah, Kyakukya, Jungle, Golgotha, Bethesda Susa, Omonporch,
  Ezra, Rainbow Wood, Asphalt Mines, Tomb of the Eaters, Tomb cultists, Tomb children, Brightsheol, Yd Freehold, Hydropon,
  Chavvah, Tzimtzlum + três seções "POINTER" (Mecanimistas, Templários, nível 4). Gênero/pronomes conferidos em
  `ObjectBlueprints/Creatures.xml`.
- **Destino:** `Base/Creatures.Povoados.xml`.
- **Dono de vocabulário:** este lote é dono dos **papéis/títulos de NPC** e dos **nomes de grupos** (reaproveitados na
  Etapa 6, facções). Lugares → lote H; espécies → lote D; plantas → lote F; armas/materiais → lote A.
- ⚠️ **Atenção:** cerca de 120 objetos do arquivo são **espécies comuns** que caíram aqui pelas seções "POINTER" e
  "Naphtaali"/"Tomb cultists" (barkbiter, rhinox, stat saps...). Estão no **Anexo** com sugestões; ver decisão 10.

---

## 1. Termos principais

Legenda de gênero: **M/F/MP/FP** = gênero da palavra; **pron.** = criatura cujo artigo e concordância seguem os
pronomes do blueprint (GLOSSARIO seção 6). Gênero sorteado (`RandomGender`) = o nome leva `{g:...}` (ver seção 3).

### 1.1 Grupos e povos (dono: lote E; reaproveitar na Etapa 6)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| Mechanimist(s) | **mecanimista(s)** / os **Mecanimistas** | epiceno | Mecanicistas | religião do cromo; adjetivo em minúscula dentro do nome ("zelote mecanimista") |
| Mechanimist convert | **convertid{g:o:a:e} mecanimista** | pron. | — | sorteado (male/female) |
| Putus Templar / Templar | **Templários de Putus** / **templário** | MP / M | — | decidido (seção 2); "Sons and Daughters" → "Filhos e Filhas" |
| Barathrumite(s) | **barathrumita(s)** / os **Barathrumitas** | epiceno | — | `FactionAdjective`; já usado no lote C ("ficha barathrumita") |
| Naphtaali (tribe) | **Naphtaali** (invariável) / **tribo Naphtaali** | pron. | naftalitas | nome próprio hebraico, mantido como aposto: "coletor Naphtaali" |
| minyan | **minyan** | M | — | grupo de woodsprogs (termo hebraico, só em descrições) |
| hindren / faundren | **hindren** / **faundren** (invariáveis) | pron. | — | povo cervo-centauro; faundren = filhotes (já no GLOSSARIO seção 6) |
| hartind | **hartind** | — | — | 3º gênero dos hindren (GLOSSARIO seção 6) |
| urshiib | **urshiib** (invariável) | pron. | — | ursos mutantes albinos; `NonFactionAdjective` |
| dromad(s) | **dromad(s)** | pron. | dromade | povo-camelo; confirmar com lote D (espécie) |
| Issachari (tribe) / raider | **tribo Issachari** / **salteador{g::a:e} issachari** | pron. | assaltante | "raider" ≠ Marauder (Saqueador, vocação) |
| slynth | **slynth** (invariável) | pron. | — | seres recém-sencientes do Hydropon |
| Wardens / Fellowship of Wardens | **Guardiões** / **Sociedade dos Guardiões** | MP / F | Irmandade dos Guardiões | "Fellowship" como em *Sociedade do Anel* |
| Cult of the Coiled Lamb | **Culto do Cordeiro Enrodilhado** | M | Cordeiro Enroscado / Espiralado | seita de Resheph (decisão 9) |
| Daughters of Exile | **Filhas do Exílio** | FP | — | freiras-artífices de Yla Haj |
| Children of Mamon | **Filhos de Mamon** | MP | — | seguidores de Mamon |
| Seekers of the Sightless Way | **Buscadores da Senda sem Vista** | MP | — | decidido |
| Merchants' Guild | **Guilda dos Mercadores** | F | — | facção dos mercadores |
| Pariahs | **Párias** | MP | — | facção |
| Hermits / Newly Sentient Beings | **Eremitas** / **Seres Recém-Sencientes** | MP | — | facções citadas |
| Girsh | **Girsh** | — | — | mantido (seção 4: Nephilim Girsh) |

### 1.2 Papéis e títulos genéricos (DisplayName)

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| merchant / trader | **mercador{g::a:e}** / **negociante** | pron. / epiceno | — | Water Merchant → Mercador de Água (decidido); "trader" = negociante (epiceno) |
| villager | **alde{g:ão:ã:ane}** | pron. | morador | hindren/faundren villager |
| scout (hindren) | **vigia** | epiceno | batedor{g::a:e} | descrição: "procura intrusos" |
| pariah | **pária** | epiceno | — | |
| afflicted (hindren) | **aflit{g:o:a:e}** | pron. | — | "hindren aflito" |
| guard / caravan guard | **guarda** / **guarda de caravana** | epiceno | — | |
| tinker / apothecary | **artífice** / **botic{g:ário:ária:árie}** | epiceno / pron. | — | decididos (Tinker, Apothecary) |
| arconaut | **arconauta** | epiceno | — | decidido (vocação) |
| watervine farmer / pig farmer | **lavrador{g::a:e} de vinha-d'água** / **criador{g::a:e} de porcos** | pron. | porqueiro | lavrador decidido |
| cannibal | **canibal** | epiceno | — | |
| alchemist | **alquimista** | epiceno | — | Bethesda Susa |
| graverobber | **ladr{g:ão:a:ão} de túmulos** | pron. | violador de túmulos | só male/female; evita colisão com Saqueador |
| trash abbot | **abad{g:e:essa:e} do lixo** | pron. | — | par de "trash monk" (monge do lixo, lote D) |
| reef hermit | **eremita do recife** | epiceno | — | |
| elder (Joppa) / Hindriarch | **Anci{g:ão:ã:ane}** / **Hindriarca** | pron. / epiceno | — | Irudad (M), Keh (F) |
| mayor | **Prefeit{g:o:a:e}** | pron. | Alcaide | Nuntu (M), Haddas (neutro → "Prefeite", decisão 2) |
| warden (honorífico) | **Guardi{g:ão:ã:ane}** | pron. | — | Warden → Guardião (decidido); Esther: "Wardens" → **Guardiãs** (FP) |
| high priest | **Sumo Sacerdote** | M | — | Eschelstadt II e Phinae Hoshaiah (ambos M) |
| earl | **Conde** | — | — | Asphodel (xe → ilu): "Conde" já termina em -e |
| ciderer (Erah) | **Sidreir{g:o:a:e}** | pron. | Mestre da Sidra | Erah é neutro → "Sidreire Erah" |

### 1.3 Mecanimistas e Templários

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| Mechanimist zealot | **zelote mecanimista** | epiceno | fanático | gênero sorteado (inclui neutro) |
| Mechanimist catechist | **catequista mecanimista** | epiceno | — | |
| Mechanimist choraler | **corista mecanimista** | epiceno | coralista | "choraler" é neologismo (choral + -er) |
| Mechanimist houndmaster | **mestre de cães mecanimista** | M (blueprint: male fixo) | adestrador | |
| Mechanimist priest / preacher | **sacerdot{g:e:isa:e} mecanimista** / **pregador{g::a:e} mecanimista** | pron. | — | Priest → Sacerdote (seção 3) |
| Mechanimist paladin | **paladin{g:o:a:e} mecanimista** | pron. | — | |
| warden of the Sanctum | **guardi{g:ão:ã:ane} do Santuário** | pron. | — | templo da Rocha (Bethesda Susa) |
| protector of the Stilt | **protetor{g::a:e} do Stilt** | pron. | — | "Stilt": ver lote H |
| zealot of the Six Day Stilt | **zelote do Six Day Stilt** | epiceno | — | nome de lugar: ver lote H |
| Knight Templar | **Cavaleir{g:o:a:e} Templári{g:o:a:e}** | pron. (male/female) | — | maiúsculas como no original (título formal) |
| Banner-Knight Templar | **Porta-Estandarte Templári{g:o:a:e}** | pron. | Cavaleiro-Porta-Estandarte | carrega o estandarte do Rombo Sagrado |
| Gunner-Knight Templar | **Cavaleir{g:o:a:e}-Artilheir{g:o:a:e} Templári{g:o:a:e}** | pron. | Cavaleiro-Atirador | |
| Knight Commander of the Holy Temple | **Cavaleir{g:o:a:e}-Comendador{g::a:e} do Templo Sagrado** | pron. | Cavaleiro-Comandante | "Comendador": posto histórico das ordens militares (Ordem de Cristo) |
| Wraith-Knight Templar of the Binary Honorum | **Cavaleir{g:o:a:e}-Fantasma Templári{g:o:a:e} do Honorum Binário** | pron. | Cavaleiro-Espectro | evita "espectro" (já é Gyre Wight); latim *Honorum* mantido |
| Templar squire / phylactery squire | **escudeir{g:o:a:e} templári{g:o:a:e}** / **escudeir{g:o:a:e} do filactério** | pron. | — | "filactério templário" já no lote C |
| newfather | **nov{g:opai:amãe:opai}** | pron. | **novopai** invariável | Grão-Novopai decidido; decisão 5 |
| infiltrator | **infiltrador** | M | — | robô templário |

### 1.4 Naphtaali, mercadores especializados e outros papéis

| EN | PT proposto | Gênero | Alternativa | Nota |
| :--- | :--- | :--- | :--- | :--- |
| Naphtaali forager | **coletor{g::a:e} Naphtaali** | pron. | — | perícia Coleta |
| Naphtaali tinker | **artífice Naphtaali** | epiceno | — | |
| Naphtaali nimrod | **Ninrode Naphtaali** | M (palavra) | caçador Naphtaali | trocadilho caçador bíblico + "idiota"; decisão 7 |
| Naphtaali jeer | **zombador{g::a:e} Naphtaali** | pron. | escarnecedor | usa Repreender (Berate) |
| Naphtaali sap | **sugador{g::a:e} Naphtaali** | pron. | otário Naphtaali | trocadilho "drena carga" + "bobo"; decisão 7 |
| unplanished / planished godhed | **deidade por polir** / **deidade polida** | F | godhed (mantido) | ⚠️ "godhead" arcaico; robô-ídolo do minyan |
| apple farmer | **produtor{g::a:e} de maçãs** | pron. | pomicultor | |
| bookbinder / scribe | **encadernador{g::a:e}** / **escriba** | pron. / epiceno | — | |
| beekeeper | **apicultor{g::a:e}** | pron. | — | |
| kipper | **merceeir{g:o:a:e}** | pron. | quitandeiro, vendeiro | vende ingredientes e livros de receita |
| vintner | **vinhateir{g:o:a:e}** | pron. | viticultor | |
| shoemaker / hatter / glover | **sapateir{g:o:a:e}** / **chapeleir{g:o:a:e}** / **luveir{g:o:a:e}** | pron. | — | |
| chef | **chef** | epiceno | cozinheiro | coerente com "Chef de Carboneto" |
| haberdasher | **alfaiate** | epiceno (uso) | armarinheiro, costureiro | vende capas e fios |
| armorer / gunsmith | **armadureir{g:o:a:e}** / **armeir{g:o:a:e}** | pron. | ferreiro de armaduras | decisão 8 |
| grenadier | **granadeir{g:o:a:e}** | pron. | — | vende granadas |
| ichor merchant | **mercador{g::a:e} de icor** | pron. | — | "icor" existe em português |
| jeweler / gemcutter | **joalheir{g:o:a:e}** / **lapidador{g::a:e}** | pron. | lapidário | |
| schematics drafter | **desenhista de esquemas** | epiceno | — | schematic → esquema (seção 5) |
| gutsmonger | **tripeir{g:o:a:e}** | pron. | mercador de vísceras | vende implantes; "-monger" como *fishmonger* |
| crab / leech / amoeba / snail / beetle farmer | **criador{g::a:e} de caranguejos / sanguessugas / amebas / caracóis / besouros** | pron. | — | |
| cat herder / goat herder | **pastor{g::a:e} de gatos** / **cabreir{g:o:a:e}** | pron. | pastor de cabras | "pastorear gatos" mantém a piada de *herding cats* |
| cyclopean merchant | **mercador ciclópico** | M | — | Hamilcrab ("it") |
| reprogrammed conservator | **conservador reprogramado** | M | zelador | 1-FF |
| crypt sitter / urn duster | **vigia de cripta** / **espanador de urnas** | M | guarda-cripta | robôs da Tumba |
| conservator | **conservador** | M | zelador, curador | robô colossal da Tumba |
| wild-eyed water merchant | **mercador de água de olhar desvairado** | M | — | male fixo |
| Urshiib Librarian / Urshiib Merchant | **bibliotecário urshiib** / **mercador urshiib** | M | — | cópias de Otho e Mafeo |
| clone of Saad Amus | **clone de Saad Amus** | M | — | |

### 1.5 Epítetos, honoríficos e títulos de NPC nomeado (nomes próprios mantidos)

| EN | PT proposto | Gênero (blueprint) | Nota |
| :--- | :--- | :--- | :--- |
| Elder Irudad | **Ancião Irudad** | M | |
| Warden Yrame / Neelahind / Indrix / 1-FF / Une | **Guardiã Yrame**, **Guardiã Neelahind**, **Guardião Indrix**, **Guardião 1-FF**, **Guardiane Une** | F, F, M, "it", neutro | Une: decisão 2 |
| Wardens Esther | **Guardiãs Esther** | FP (Gender "females") | mantém o plural da piada (5 Esthers) |
| Eschelstadt II, High Priest of the Stilt | **Eschelstadt II, Sumo Sacerdote do Stilt** | M | Stilt: lote H |
| Phinae Hoshaiah, High Priest of the Rock | **Phinae Hoshaiah, Sumo Sacerdote da Rocha** | M | "a Rocha" = o bétilo |
| Barathrum the Old | **Barathrum, o Velho** | M | alt. "o Antigo" |
| Slog of the Cloaca / Saad Amus the Sky-Bear | **Slog da Cloaca** / **Saad Amus, o Urso-Celeste** | — / M | decididos (seção 4) |
| Oboroqoru, Ape God | **Oboroqoru, Deus Símio** | M (He divino) | "Ape" → Símio (seção 3) |
| Zothom the Penitent | **Zothom, o Penitente** | M | |
| Asphodel, Earl of Omonporch | **Asphodel, Conde de Omonporch** | ilu | o apelido "the Lovely" só aparece na descrição (fase 3) |
| Mayor Nuntu / Mayor Haddas | **Prefeito Nuntu** / **Prefeite Haddas** | M / neutro | decisão 2 |
| Hindriarch Keh / Keh-hind | **Hindriarca Keh** / **Keh-hind** | F | |
| Ciderer Erah | **Sidreire Erah** | neutro | decisão 2 |
| Tszappur, disciple of the Coiled Lamb | **Tszappur, discípulo do Cordeiro Enrodilhado** | M | |
| Aoyg-No-Longer, servant of Ptoh in the Cosmic Wood | **Aoyg-Não-Mais, a serviço de Ptoh no Bosque Cósmico** | neutro | "a serviço de" evita servo/serva/serve; Bosque Cósmico: lote H |
| Tau-No-Longer / Wandering Tau | **Tau-Não-Mais** / **Tau Errante** | F | coerente com Aoyg-Não-Mais |
| Lulihart, hindren pariah / Tam, dromad merchant | **Lulihart, pária hindren** / **Tam, mercador dromad** | hartind / M | |
| Hamilcrab, cyclopean merchant | **Hamilcrab, mercador ciclópico** | "it" | trocadilho Amílcar + crab; manter |
| Rainwater Shomer | **Rainwater Shomer** (ou **Água-de-Chuva**, decisão 6) | neutro | *shomer* = "guardião" em hebraico, mantido |
| Mamon Souldrinker | **Mamon Bebe-Almas** | M | alt. "Sorve-Almas"; decisão 6 |
| Many Eyes / Thicksalt / Crowsong | **Muitos Olhos** / **Sal-Grosso** / **Canto-de-Corvo** | it / M / neutro | nomes descritivos; decisão 6 |
| Q Girl / Euclid / Sixshrew | **Q Girl** / **Euclides** / **Sixshrew** | F / neutro / ilu | decisão 6 |
| Demais nomes próprios | **mantidos**: Nima Ruda, Argyve, Ctesiphus, Mehmet, Otho, Shem -1, Rodanis Y, Sparafucile, Jacobo, Dardi, Hortensa, Iseppa, Neek, Mafeo, Aloysius, Eskhind, Meyehind, Liihart, Isahind, Kesehind, Angohind, Indrix, Yurl, Pax Klanq, k-Goninon, Herododicus, Nacham, Va'am, Dagasha, Kah, Mak, Goek, Geeub, Bep, Krka, Tillifergaewicz, Rokhas, Thah, Dyvvrach, Miryam, Tzedech, Tikva, Tammuz, Santalalotze, Yla Haj, 0lam | conforme blueprint | |

### 1.6 Termos de lore que aparecem nas descrições deste lote

| EN | PT proposto | Gênero | Nota |
| :--- | :--- | :--- | :--- |
| Canticles Chromaic | **Cânticos Cromaicos** | MP | igual ao lote C |
| Kasaphescence | **Kasafescência** | F | deusa-metal dos Mecanimistas |
| Argent Fathers / Shekhinah | **Pais Argênteos** / **Shekhinah** | MP / — | |
| Onias | **Onias** | M | título hebraico do sumo sacerdote (descrição de Eschelstadt) |
| baetyl | **bétilo** | M | palavra portuguesa para pedra sagrada |
| Holy Rhombus | **Rombo Sagrado** | M | estandarte templário (confirmar com lote B/C) |
| gematria | **gematria** | F | numerologia hebraica (choraler, houndmaster) |
| Sanctum / Holy Temple | **Santuário** / **Templo Sagrado** | M | |

### 1.7 Exemplos montados

| EN | PT |
| :--- | :--- |
| a Mechanimist zealot (female / neutro) | **uma zelote mecanimista** / **ume zelote mecanimista** |
| a bloody Mechanimist preacher (female) | **uma pregadora mecanimista ensanguentada** |
| Knight Templar (female) | **a Cavaleira Templária** |
| watervine farmer and Mechanimist convert | **lavrador de vinha-d'água e convertido mecanimista** |
| hindren scout (hartind) | **le vigia hindren** |
| Naphtaali forager (female) | **uma coletora Naphtaali** |
| a planished godhed | **uma deidade polida** |
| Barathrumite tinker | **artífice barathrumita** (adjetivo da facção depois, pelo motor) |
| the workshop of Argyve | **a oficina de Argyve** |
| Wardens Esther / Warden Une | **Guardiãs Esther** / **Guardiane Une** |

---

## 2. Pesquisa de lore (wiki.cavesofqud.com, consultada em 2026-12-12)

| EN | O que é no jogo (wiki) | Proposta | Alternativa | Página da wiki |
| :--- | :--- | :--- | :--- | :--- |
| Mechanimists | Religião do cromo; centro no Six Day Stilt; adoram os seis Pais Argênteos, sobretudo Shekhinah; três ramos (Stilt, Rocha de Bethesda Susa, Jacobo). | **Mecanimistas** | Mecanicistas | Mechanimists |
| Kasaphescence | Divindade feminina, origem do metal; os Pais Argênteos a moldaram em máquinas. | **Kasafescência** | Kasaphescência | Kasaphescence |
| Putus Templar | Ordem de cavaleiros "Sons and Daughters"; cruzada contra "a ameaça mutante"; sociedade hierárquica com casta escrava. | **Templários de Putus** (decidido) | — | Putus_Templar |
| Newfather | Templário que leva dois "domesticados" (escravos) chamados *newchildren*; pode ser homem ou mulher. | **novopai / novamãe** | novopai invariável | Newfather |
| Knight Commander of the Holy Temple | Templário de alto nível; sempre leva cunha de crédito; 60% de chance de implantes. | **Cavaleiro-Comendador do Templo Sagrado** | Cavaleiro-Comandante | Knight_Commander_of_the_Holy_Temple |
| Wraith-Knight Templar | Cavaleiro lendário **holográfico**, convocado pelo filactério templário; atravessa paredes, invulnerável. | **Cavaleiro-Fantasma** | Cavaleiro-Espectro | Wraith-Knight_Templar |
| Banner-Knight Templar | Templário que carrega o estandarte do Rombo Sagrado (bônus aos aliados). | **Porta-Estandarte Templário** | Cavaleiro-Porta-Estandarte | Banner-Knight_Templar |
| Phylactery squire | Escudeiro sem combate que segura o filactério; matá-lo desfaz o Cavaleiro-Fantasma. | **escudeiro do filactério** | — | Phylactery_squire |
| Naphtaali tribe | Facção religiosa de woodsprogs e dos robôs *godheds* que constroem; grupos chamados *minyans*. | **tribo Naphtaali**, **minyan** | — | Naphtaali_tribe |
| Naphtaali nimrod | Wiki: "Nimrod", caçador bíblico **e** insulto ("idiota"); tem FOR/AGI altas e INT baixa. | **Ninrode** (forma bíblica em PT) | caçador | Naphtaali_nimrod |
| Naphtaali sap | Tem Geração Elétrica: **drena** carga de células (sap = drenar; também "bobo"). | **sugador** | otário (perde o "drenar") | Naphtaali_sap |
| Naphtaali jeer | Usa Repreender (Berate): envergonha o alvo. | **zombador** | escarnecedor | Naphtaali_jeer |
| godhed (un/planished) | "Ovo" de metal pescado do *chromefall*, centro espiritual do minyan; o "polido" (*planished*) lidera e é lendário. | **deidade por polir / polida** | godhed | Unplanished_godhed |
| Hindren / hartind | Cervitauros; três gêneros: fêmea, macho e *hartind* ("ambos ou nenhum"). | **hindren**, **hartind** | — | Hindren |
| Hindriarch | Líder de Bey Lah (Keh); se exilada, vira **Keh-hind**. | **Hindriarca** | — | Hindriarch_Keh, Keh-hind |
| Wardens Esther | Guardiãs do Stilt; uma mulher que se multiplica (Fuga Temporal); "uma rosa é bela; cinco é a morte". Blueprint: "females". | **Guardiãs Esther** | Guardiã Esther | Wardens_Esther |
| Fellowship of Wardens | Facção dos guardiões das aldeias (Yrame, Indrix, Une, Esther). | **Sociedade dos Guardiões** | Irmandade dos Guardiões | Fellowship_of_Wardens |
| Une | Guarda do Yd Freehold (pronome neutro), ex-membro dos Templários, "Murmur" (máscara, capa de sucata, viela de roda); os Templários odeiam Une por "kinslaying and treason". | **Guardiane Une**; razão: **fratricídio e traição** | — | Une |
| Cult of the Coiled Lamb | Sub-seita mecanimista que venera Resheph acima dos outros Pais; Tszappur é médico. | **Culto do Cordeiro Enrodilhado** | Enroscado / Espiralado | Cult_of_the_Coiled_Lamb |
| Daughters of Exile | Ordem de "freiras-artífices" seguidoras de Rebekah (Yla Haj). | **Filhas do Exílio** | — | Daughters_of_Exile |
| Gutsmonger | Mercador de **implantes cibernéticos**; avental com "tripas de máquina e de gente". | **tripeiro** | mercador de vísceras | Gutsmonger |
| Kipper | Mercador de **ingredientes e livros de receita** do Stiltgrounds. | **merceeiro** | quitandeiro | Kipper |
| Haberdasher | Vende **capas** (armadura de costas) e fios de arame. | **alfaiate** | armarinheiro | Haberdasher |
| Ichor merchant | Vende líquidos, recipientes e pastilhas de dessalinização; admira o alquimista de Bethesda Susa. | **mercador de icor** | — | Ichor_merchant |
| Rainwater Shomer | *Shomer* = "guardião/vigia" em hebraico; veste talit e hoiche; personagem de Brightsheol (spoiler). | **Shomer** mantido | — | Rainwater_Shomer |
| Mamon Souldrinker | Líder lendário goatfolk, enlouquecido pelo prisma amarantino; promete a cidade de Amaranto. | **Mamon Bebe-Almas** | Sorve-Almas | Mamon_Souldrinker |
| Issachari tribe | Bandidos e salteadores humanos de Moghra'yi; chamam os outros de "lack-salt". | **tribo Issachari**, **salteador issachari** | invasor | Issachari_tribe |
| Conservator / Crypt sitter | Robôs guardiões da Tumba dos Devoradores ("dead-sitter colossus"; olho em três pernas). | **conservador** / **vigia de cripta** | zelador / guarda-cripta | Conservator, Crypt_sitter |
| Stat sap | Morcego cuja mordida **drena** um atributo; o nome mostra qual. | **sugador de X** | — | Stat_sap |
| Many Eyes | Galgal ancião, um dos fundadores do Yd Freehold; fala cifrada. | **Muitos Olhos** | Many Eyes | Many_Eyes |
| Asphodel | Flor sapiente (xe/xem), autoproclamado "Earl" de Omonporch. | **Conde de Omonporch** | — | Asphodel |

---

## 3. Notas de gramática

1. **Gênero sorteado nos papéis.** Quase todo NPC genérico herda `RandomGender` (Humanoid: male/female; Mecanimistas,
   Seekers, alquimista e urshiib também neutro/gerado; hindren: fêmea/macho/hartind). Proposta: o DisplayName traz
   `{g:masc:fem:neutro}` — o motor (`GeneroPorTipo`) aceita sufixos inteiros: `mercador{g::a:e}`,
   `alde{g:ão:ã:ane}`, `sacerdot{g:e:isa:e}`, `nov{g:opai:amãe:opai}`. Onde houver palavra **epicena** natural, ela vence
   (negociante, vigia, guarda, pária, zelote, catequista, corista, escriba, alquimista, artífice, desenhista, arconauta).
2. **Neutro (-e):** segue a seção 6 (amigue, irmane, progenitore): mercadore, aldeane, guardiane, prefeite, sidreire.
3. **Riscos a testar no jogo:** (a) o `{g:}` só é resolvido no `DescriptionBuilder`; nomes usados por outro caminho
   (`refname` no `LairNameContext`, listas de facção, `Titles Ordinary`) podem mostrar o token cru — conferir;
   (b) plural de nome com token ("3 zelotes mecanimistas", "pregadoras"): usar `{g:o:a:e:os:as}` quando preciso.
4. **NPCs com gênero fixo** (Gender no blueprint) recebem a forma certa escrita direto ("Guardiã Yrame"), sem token.
   Esther tem `Gender="females"` (plural) → "Guardiãs". Robôs/objetos sem gênero ("it": 1-FF, Hamilcrab, Many Eyes) →
   gênero da palavra (M).
5. **Cores `{{X|...}}`:** a tag acompanha as mesmas palavras, que mudam de lugar: `{{K|Mechanimist choraler}}` →
   `{{K|corista mecanimista}}`; `{{Y|albino ape}} corpse` → `cadáver de {{Y|símio albino}}`;
   `{{R|amaranthine}} ashes` → `cinzas {{R|amarantinas}}`; `ray of {{W|jaundiced}} light` → `raio de luz {{W|ictérica}}`;
   `{{C|oddly-hued}} glowpad` → `glowpad {{C|de cor estranha}}`; `sultan {{g|croc}} corpse` → `cadáver de {{g|croco}}-sultão`.
6. **Adjetivo de facção** (`DisplayNameFactionAdjective`: "Barathrumite"/"urshiib") é posto depois pelo motor:
   "artífice barathrumita", "artífice urshiib". Em minúscula.
7. **Honorífico antes do nome, título depois** (motor: `AddHonorific` antes): "Guardiã Yrame", "Eschelstadt II, Sumo
   Sacerdote do Stilt". Neutros: "Guardiane Une", "Prefeite Haddas".

---

## 4. Falas, tags e verbos de dados (seção à parte)

**Tags de herói/aldeia dos hindren (`BaseHindren`; usadas pelos modelos de `Naming` na Etapa 6):**

| Tag | EN | PT proposto |
| :--- | :--- | :--- |
| HeroNameTitleWiseDescriptor | Prudent, Careful, Judicious, Protective, Fearless, Stalwart | **Prudente, Vigilante, Sagaz, Tutelar, Valente, Inabalável** (todos epicenos de propósito) |
| HeroNameTitleMayorSyn / Cap | elder, grand-doe, grand-deer, grand-hart | **ancião, grã-corça, grão-cervo, grão-gamo** (Cap: iniciais maiúsculas; "buck → gamo", seção 6; gênero fica para a Etapa 6) |
| YounglingNoise | \*bleat\* | **\*bale\*** |
| Activity / VillageActivity | keeping the lah tame / tending to our fields | **mantendo o lah domado** / **cuidando dos nossos campos** (lah: lote F) |
| SacredThing | the serenity of safety | **a serenidade da segurança** |
| PoeticFeatures (urshiib) | alabaster fur, jointed fingers, needle-point quills | **pelo de alabastro, dedos articulados, espinhos de ponta de agulha** |

**Razões de reputação** (`staticFactionN`, `StaticLike/HateReason`; o jogo põe "for ..." antes → em PT o modelo da
Etapa 6 põe "por", então o texto fica no **infinitivo**):

| EN | PT proposto |
| :--- | :--- |
| defending their village / defending the Freehold | **defender a aldeia deles** / **defender o Freehold** (lote H) |
| refusing them entrance to Grit Gate | **recusar-lhes a entrada em Grit Gate** |
| developing a quantum mechanical model / questioning the legitimacy of their hierarchies | **desenvolver um modelo de mecânica quântica** / **questionar a legitimidade das hierarquias deles** |
| =pronouns.possessive= queer appearance | **=pronouns.possessive= aparência queer** (mantém o duplo sentido do original) |
| inventing the Barathrum clock / the astrolabe | **inventar o relógio de Barathrum** / **o astrolábio** |
| serving as a counterexample to the tenets of their orthodoxy | **servir de contraexemplo aos dogmas da ortodoxia deles** |
| some reason =pronouns.subjective= won't share | **algum motivo que =pronouns.subjective= não revela** |
| kinslaying and treason | **fratricídio e traição** |
| crafting them artisan shoes / hats / gloves / cloaks / armor / an artisan gun | **fazer-lhes sapatos / chapéus / luvas / capas / armaduras artesanais / uma arma artesanal** |
| refusing to craft them artisan X | **recusar-se a fazer-lhes X artesanais** |
| illuminating their manuscripts / refusing to... | **iluminar os manuscritos deles** / **recusar-se a iluminar...** |
| cooking them a splendid meal / refusing to cook for them | **preparar-lhes um banquete esplêndido** / **recusar-se a cozinhar para eles** |
| distilling a rare liquid / stocking a rare implant / refusing to sell a rare implant | **destilar um líquido raro** / **oferecer um implante raro** / **recusar-se a vender um implante raro** |
| depicting them favorably / unfavorably in figurine form | **retratá-los com favor / sem favor em estatuetas** |

**Covis (`LairName...`, Specialty merchants):** workshop **oficina** (F) | scriptorium **scriptorium** (M; alt. "sala dos
copistas") | kitchen **cozinha** | distillery **destilaria** | organ market **mercado de órgãos** (M).
"the workshop of =subject.refname...=" → **a oficina de =subject.refname...=**; "You discover a secluded workshop. Do you
want to investigate?" → **Você descobre uma oficina isolada. Deseja investigar?**; "You discover the workshop of X." →
**Você descobre a oficina de X.**

**Falas curtas e mensagens:**

| EN | PT proposto | Nota |
| :--- | :--- | :--- |
| The preacher says, {{W\|' | **O sermão ecoa: {{W\|'** | prefixo do Preacher; pregador tem gênero sorteado → frase neutra |
| The preacher mumbles inaudibly, encased in ice. | **Preso no gelo, o sermão vira um murmúrio inaudível.** | idem |
| Eschelstadt II, High Priest of the Stilt mumbles inaudibly, encased in ice. | **Eschelstadt II, Sumo Sacerdote do Stilt, murmura algo inaudível, envolto em gelo.** | M fixo |
| What a savory smell! Teach me to cook the favorite dish of the Stilt pilgrims. | **Que cheiro bom! Me ensine a cozinhar o prato favorito dos peregrinos do Stilt.** | `SharesRecipeText` (Esther) |
| You know why I'm here, Slog. | **Você sabe por que estou aqui, Slog.** | `SharesRecipeText` |
| Hamilcrab's shop / You now know the location of {{M\|Hamilcrab's shop}}. | **a loja de Hamilcrab** / **Agora você sabe onde fica {{M\|a loja de Hamilcrab}}.** | `SecretObjectTalk` |
| An {{C\|oddly-hued}} glowpad / ...location of an oddly-hued glowpad merchant. | **Um glowpad {{C\|de cor estranha}}** / **Agora você sabe onde fica o mercador glowpad {{C\|de cor estranha}}.** | glowpad: lote F |
| The darkness consumes =subject.t=! | **A escuridão consome =subject.t=!** | projéteis da Tumba |
| {{emote\|\*soft nickering\*}} | **{{emote\|\*relincho baixinho\*}}** | equimax |
| Eulogias do Memorial (8 Barathrumitas) | traduzir na fase 3; termos: "Her light" → "a luz Dela", "from home to heptagon" → "do lar ao heptágono" | textos curtos, sem termo novo |

**Verbos de dados (3ª pessoa do singular → `Strings.DidX.xml`/campo do objeto):** PassByVerb `hum` **zumbe**,
`crackle` **crepita**, `thrum` **ressoa**; FabricateVerb `excavate` **escava**. Outros campos: `HardMaterial chitin`
**quitina**; `Plank thatch` **palha**, `stave` **aduela** (lote F); `NameForStatus PowerUplink` **Enlace de Energia**
(lote A). Não há tags `Says`, `WorshippedAs` nem `HeroNameTitle*` além das de `BaseHindren` neste lote.

---

## 5. Decisões para o usuário

1. **Papéis com gênero sorteado:** (a) token `{g:...}` no nome ("mercador/mercadora/mercadore"), preferindo palavras
   epicenas quando naturais; (b) só masculino genérico; (c) só formas epicenas. **Recomendo (a).**
2. **Neutro nos títulos fixos** (Une, Haddas, Erah): (a) regra -e da seção 6: **Guardiane Une, Prefeite Haddas,
   Sidreire Erah**; (b) masculino (Guardião Une). **Recomendo (a)**, coerente com amigue/irmane.
3. **Maiúsculas:** (a) adjetivo de grupo em minúscula ("zelote mecanimista", "artífice barathrumita"), títulos templários
   com maiúscula como no original ("Cavaleiro Templário"), "Naphtaali" sempre com maiúscula; (b) tudo como no inglês
   ("zelote Mecanimista"). **Recomendo (a).**
4. **Postos templários:** Banner-Knight **Porta-Estandarte Templário** ou Cavaleiro-Porta-Estandarte; Wraith-Knight
   **Cavaleiro-Fantasma** ou Cavaleiro-Espectro; Knight Commander **Cavaleiro-Comendador** ou Cavaleiro-Comandante.
   **Recomendo as primeiras.**
5. **Newfather mulher:** (a) **novopai / novamãe** (token); (b) "novopai" invariável como no inglês (artigo "a novopai").
   **Recomendo (a)**; (b) soa como erro ao leitor.
6. **Nomes próprios com sentido em inglês:** traduzir **Muitos Olhos, Sal-Grosso, Canto-de-Corvo, Mamon Bebe-Almas,
   Euclides**, e manter **Q Girl, Sixshrew, Rainwater** (ou traduzir "Água-de-Chuva" e "Garota Q")? **Recomendo**
   traduzir os descritivos curtos e manter Q Girl, Sixshrew e Rainwater (nomes "de batismo").
7. **Trocadilhos Naphtaali:** nimrod **Ninrode** (bíblico; o "idiota" se perde) ou "caçador"; sap **sugador** ou
   "otário"; godhed **deidade por polir / polida** ou manter "godhed". **Recomendo** Ninrode, sugador, deidade.
8. **Mercadores:** kipper **merceeiro**; gutsmonger **tripeiro**; haberdasher **alfaiate**; armorer **armadureiro** ×
   gunsmith **armeiro** (alt. "ferreiro de armaduras"); cat herder **pastor de gatos**. **Recomendo** como proposto.
9. **Grupos:** Coiled Lamb **Enrodilhado** (literário, de cobra) / Enroscado / Espiralado; Fellowship of Wardens
   **Sociedade dos Guardiões** / Irmandade. **Recomendo** Enrodilhado e Sociedade.
10. **Espécies que caíram no arquivo E (Anexo, ~120 objetos):** (a) o lote D aprova os nomes e o lote E só aplica;
    (b) aprovar aqui as sugestões do Anexo. **Recomendo (a)**, com o Anexo como sugestão para o D. Inclui manter
    **woodsprog** e **dromad** como nomes de povo (como snapjaw).

---

## Anexo — espécies, armas naturais e plantas no arquivo E (vocabulário dos lotes D/A/F: só sugestões)

Já decididos (seção 4): dream wren **corruíra-dos-sonhos**, enigma snail **caracol-enigma**, kaleidoslug
**caleidolesma**, memory eater **devorador de memórias**, mirror bug **inseto-espelho**, trining lamprey **lampreia
triplicadora**, tongue tyrant **tirano-língua**, great saltback **grande dorso-salino**, lithofex, glittermensch, 0lam,
gyre wight **espectro do Giro** ("espectro do Giro de Agolgot/Rermadon/Qas/Qon"), arch dervish **arquidervixe**.

| EN | Sugestão | EN | Sugestão |
| :--- | :--- | :--- | :--- |
| woodsprog | woodsprog (mantido) | albino ape / ogre ape | símio albino / símio-ogro |
| barkbiter | morde-casca | chitinous puma | puma quitinoso |
| dawnglider | planador-da-aurora | drillbot | robô-broca |
| equimax | equimax | fire ant / worker ant | formiga-de-fogo (lava-pés) / formiga-operária |
| fire snout | focinho-de-fogo | fork-horned gnu | gnu de chifre bifurcado |
| gelatinous wedge / cupola / antiprism | cunha / cúpula / antiprisma gelatinosa | ghost perch / prism perch | perca-fantasma / perca-prisma |
| girshworm / agolfly / agolmaggot | verme girsh / mosca-agol / larva-agol | herding dog | cão pastor |
| ice frog | sapo-de-gelo | plated chromeling | cromelinho blindado (ver D: chromeling) |
| quillipede | espinhópode | rustacean | ferrugáceo (rust + crustáceo) |
| saw-hander | mão-de-serra | sewage eel | enguia-de-esgoto |
| spark tick | carrapato-faísca | two-headed slugsnout | focinho-de-lesma bicéfalo |
| voider / greater voider | anulador / grande anulador | bone worm | verme-de-osso |
| crypt ferret | furão-de-cripta | deep slumberling | dorminhoco das profundezas |
| fulcrete catapult | catapulta de fulcreto (material: A) | junk dollar | bolacha-de-sucata (como "bolacha-da-praia") |
| madpole | girino-louco | panhumor | pan-humor |
| purple / red jell | geleia roxa / vermelha | rhinox | rinox |
| strip fly | mosca-descarnadora | miner Mk III | minerador Mk III |
| X turret tinker | artífice de torreta de X (ver D) | interdictor | interditor |
| quatravolt glider | planador quatrivolt | plasma jelly | água-viva de plasma |
| quartziferous / shattered mirror | espelho quartzífero / espelho estilhaçado | sultan croc | croco-sultão |
| stat sap (strength/vigor/quick/smarts/ego/will/life) | sugador de atributo (de força/vigor/agilidade/juízo/ego/vontade/vida) | goatfolk qlippoth | qlippoth goatfolk |
| disciple / high dervish of the Sightless Way | discípul{g:o:a:e} / dervixe-mor da Senda sem Vista | slynth wanderer | slynth andarilho |
| armas naturais: mandibles, crushing bands, wailing drill, rust-pitted saw, chrome stilt, writhing spike/cable, glossy hull, prism point | mandíbulas, anéis constritores, broca uivante, serra corroída de ferrugem, perna de cromo, espigão / cabo serpenteante, casco lustroso, ponta de prisma | projéteis: jaundiced glow, fat photon, laser column, baleful gaze, rondure of light, lightlock | brilho ictérico, fóton gordo, coluna de laser, olhar funesto, redoma de luz (Rondure → Redoma, seção 3), trava-luz |
| plantas (lote F): aloe volta, yonderbrush, holographic beth, gorged growth, vantabud, elder lagroot | aloé-volta, arbusto-do-além, beth holográfica, crescimento empanturrado, vantabroto, lagroot ancião | amaranthine ashes / jumble of tongues / Eaters' crest | cinzas amarantinas / emaranhado de línguas / crista dos Devoradores |
