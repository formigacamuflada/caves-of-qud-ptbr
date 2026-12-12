# Etapa 3 — Termos de `Liquids.xml` (**aprovado pelo usuário em 2026-12-12**; aplicado em `Base/Liquids.xml`)

Escolhas finais: tarred → **coberto de piche**; sappy → **melado de seiva**; slime → **gosma**, green goo → **meleca verde**;
wine "lush" → **inebriante**; termos de lore conforme a tabela de pesquisa abaixo.

Campos de cada líquido: **nome** (`displayName`), **adjetivo de mistura** (`adjective`: "salty" em "salty water"),
**adjetivo de quem está coberto** (`smearedAdjective`: "wet", "bloody"), **nome de coberto** (`smearedName`),
**mancha** (`stainedName`), **ritual da água** (`waterRitualName`), **perda** (`circulatoryLossTerm/Noun`: sangrar/vazar).

Com o motor novo (2026-12-12): o adjetivo vai **depois** do nome e concorda (`{g:o:a:e}`):
"água salgada", "sal diluído", "um babuíno ensanguentado", "uma vinha-d'água molhada".
Mistura de líquidos: "salty water" → "água salgada"; "bloody salty water" → "água salgada ensanguentada".

Marcados com ⚠️: termos de lore a confirmar (pesquisar na wiki antes de fechar).

| Líquido (EN) | Nome PT | Adj. de mistura | Coberto de (adj.) | Observação |
| :--- | :--- | :--- | :--- | :--- |
| acid | ácido | ácid{o} | coberto de ácido / ácido | |
| asphalt / tar | asfalto (piche no ritual/mancha) | betuminoso | **piche**: "coberto de piche" | "tarred" → "empichado"? ou "coberto de piche" |
| algae | algas | algáceo / com algas | coberto de algas | |
| blood | sangue | ensanguentado | **ensanguentado** | "bloody" |
| brain brine | ⚠️ salmoura cerebral | nervoso | nervoso | |
| cider | sidra | condimentado | perfumado | "spiced" / "fragrant" |
| cloning draught | ⚠️ poção de clonagem | homogeneizado | homogeneizado | "draught" = poção/beberagem |
| convalessence | ⚠️ convalescença | luminoso | luminoso | líquido de cura |
| gel | gel | untuoso | untuoso | |
| green goo | gosma verde | pegajoso | pegajoso | "goo" vs "slime" (gosma) — ver abaixo |
| honey | mel | adocicado | grudento | "honeyed" / "sticky" |
| ink | tinta | tintado | manchado de tinta | |
| lava | lava | magmático | coberto de lava | |
| neutron flux | ⚠️ fluxo de nêutrons | neutrônico | neutrônico | "neutral" no smearedName (piada do jogo) |
| oil | óleo | oleoso | oleoso | |
| black ooze | lodo negro | lodoso / escorrendo | escorrendo | |
| primordial soup | sopa primordial | sopa? → "caldoso" | caldoso | |
| putrescence | putrescência | pútrido | pútrido | |
| salt | sal | **salgado** | **incrustado de sal** | "salty" / "salt-encrusted" |
| sap | **seiva** | açucarado | **seivoso** / "melado de seiva" | "sugary" / "sappy" |
| slime | **gosma** (glossário: Glândulas de Gosma) | gosmento | gosmento | |
| brown sludge | lama marrom | lamacento | lamacento | |
| sunslag | ⚠️ escória solar | radiante | radiante | |
| water | **água** | **diluído** | **molhado** | "dilute" / "wet" |
| molten wax | cera derretida | ceroso | ceroso | |
| wine | vinho | exuberante? → "vinoso" | vinoso | "lush" (bêbado/exuberante) |
| warm static | ⚠️ estática morna | entrópico | entrópico | |

**Perda (sangrar/vazar):** bleeding/bleed → sangrando/sangramento; leaking/leak → vazando/vazamento;
oozing/ooze → escorrendo/escorrimento; fluxing/fluxation → fluindo/fluxo. (Já usados no motor de efeitos.)

**Decisões para o usuário:**
1. "tarred" (coberto de piche): **"empichado"** ou **"coberto de piche"**?
2. "sappy" (coberto de seiva): **"seivoso"**, **"melado de seiva"** ou **"coberto de seiva"**?
3. "green goo" vs "slime": **gosma verde** / **gosma** (mesma palavra) ou "goo" = **meleca verde**?
4. "wine" adj. "lush": **vinoso**, **inebriante** ou **embriagado**?
5. Termos ⚠️ de lore — pesquisa na wiki oficial (2026-12-12), propostas abaixo.

## Pesquisa de lore (wiki.cavesofqud.com, páginas lidas em 2026-12-12)

| EN | O que é no jogo | Proposta | Alternativa |
| :--- | :--- | :--- | :--- |
| brain brine | Rara; ao beber confunde e sorteia bônus/defeitos mentais. Vem dos relicários da Tumba dos Devoradores. Ao beber: "It tastes salty. Your mind starts to swim." | **salmoura cerebral** (mantém cérebro + salmoura, e o gosto salgado) | salmoura de cérebro |
| cloning draught | Clona criatura orgânica coberta por ela ou que a beba; deixa "homogenized". | **poção de clonagem** ("draught" = dose para beber) | beberagem de clonagem / elixir de clonagem |
| convalessence | Cura 1 PV por turno na poça; usada nos tanques de regeneração; comum em Bethesda Susa. A wiki aponta trocadilho provável *convalescence* + *essence*. | **convalessência** (convalescença + essência, preserva o trocadilho) | convalescença |
| neutron flux | Extremamente volátil: quase tudo faz explodir (conquista "Starry Demise"). Termo de física. | **fluxo de nêutrons** (adj. neutrônico; smearedName "neutral" → **neutro**, mantém a piada) | — |
| sunslag | Ao beber dá +1 de **Rapidez** permanente (até +10). Recife de Paládio. Ao beber: "Brightness burns your mouth and inspirits you." Sun + slag. | **escória solar** | escória-do-sol |
| warm static | Impura (Moon Stair) dá efeito aleatório; pura dá perícias/mutações aleatórias e transmuta o que toca. Ritual da água dos seres altamente entrópicos. | **estática morna** (literal: morno + estática/ruído) | — |

