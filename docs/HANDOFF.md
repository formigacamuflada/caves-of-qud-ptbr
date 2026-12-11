# HANDOFF — Contexto para o próximo agente

> Leia isto primeiro. Depois leia `README.md`, `docs/GLOSSARIO.md` (terminologia obrigatória)
> e `docs/PLANO_E_VARREDURA.md` (plano mestre das 6 etapas e a arquitetura descoberta no jogo).
> Mantenha este arquivo atualizado ao terminar cada sessão de trabalho.

## 1. Estado atual

| Etapa | Situação |
| :--- | :--- |
| 1 — Fundação, motor C#, menu e criação de personagem | Concluída (Antigravity) |
| 2 — Mutações, perícias, habilidades, cibernética e interface | Concluída (Antigravity + Claude Code); em teste no jogo |
| 3 — Mundo material (itens, criaturas, terreno) | Não iniciada |
| 4 — Conjugação verbal e logs de combate | Não iniciada |
| 5 — Diálogos, missões, livros, manual | Não iniciada |
| 6 — História procedural, nomes, facções, Markov | Não iniciada |

Histórico de quem fez o quê: `git log`. O usuário testa no jogo e manda prints; os problemas vistos
nos prints são a principal fonte de correções.

## 2. Como trabalhar

- **Fontes do jogo** (Steam v2.0.213.19):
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
   - No Diaspora, cada genótipo redeclara suas vocações sem DisplayName, e por isso a tradução do jogo base não chega a elas.
     `DLC_Diaspora/Genotypes.xml` lista todas as vocações de cada genótipo.
3. **`DisplayName` implícito:** o gerador do `.example` cria `DisplayName` a partir do `Name` (ex.: todo `<statline>`).
   Nos arquivos crus do Diaspora, inclua `DisplayName` traduzido mesmo quando a origem não o tem.
4. **Tokens `=...=`:** a chave (antes do primeiro `:`) não muda; o argumento depois do `:` é texto exibível e DEVE ser
   traduzido (`=number.pluralize:square=` → `=number.pluralize:quadrado=`). O validador compara só a chave.
5. **Verbos:** `=x.verb:...=`, `=subject.Does:...=`, `=subject.is=` ainda saem em inglês, porque o motor C# não conjuga.
   Quando der, contorne com `=obj.isPlural:plural:singular=` (ex.: Chifres em `Base/Mutations.xml`). O resto fica para a Etapa 4.
   `Base/DamageTypes.xml` usa `=target.Does:sofre=` e precisa ser revisto na Etapa 4.
6. **Unidades:** escreva-as no singular (`Unit="rodada"`); o motor pluraliza via `PortugueseGrammarPatches.cs`.
7. **Cores:** `{{rules|Aumento de <stat .../>}}` é válido; a cor envolve o elemento filho.
8. **Ordinais:** o motor gera `23º`. A fonte do jogo desenha o `º` parecido com `°`, mas está certo.
9. **Títulos de origem:** a barra de navegação da criação de personagem mostra só a 1ª linha do `<title>`.
   Decisão do usuário: a palavra que distingue vem em destaque na 1ª linha (`{{G|colinas}}&#xA;ermos`), como no original.
10. **Contexto das strings:** uma `<string Context="X" ID="Y">` só vale para aquele contexto. O mesmo texto pode ser
    pedido por outro código com outro Context (ex.: "Bask" de plantas do Diaspora) e cair no inglês. Para nomes curtos
    e inequívocos, crie também uma entrada sem `Context`.

## 4. Pendências conhecidas

- **Etapa 3:**
  - Ao traduzir `Items.example.xml`, exclua os objetos já feitos em `Base/Items.Cybernetics.xml` e `Base/Items.MutationEquipment.xml`.
  - Defina o gênero (`<xtagGrammar>`) dos itens.
  - Resolva a ordem "implante de X" (hoje o motor pode montar "X implante" por causa de `adjunctNounPost`).
  - Traduza os nomes de zona ("Hills, surface"), criaturas ("goat") e terreno ("marl").
- **Etapa 4:** conjugar os tokens de verbo (ver armadilha 5). Strings afetadas: `Strings.Etapa2UI.xml` (21 tokens),
  `DamageTypes.xml`, `=fabricateVerb=` em `ActivatedAbilities.xml`.
- **Etapa 5:** diálogos (ex.: "Let's trade. [begin trade]", "[End]").
- **Etapa 6:** nomes de facções ("antelopes", "goatfolk", "vines").

## 5. Registro de sessões

- **2026-12-09/10 — Antigravity (Gemini):** Etapa 1 completa; início da Etapa 2 (Skills, DamageTypes, EffectsDetails,
  InventoryActions, PropertyDescriptions). Os tokens acabaram quando começava as Mutações.
- **2026-12-10 — Claude Code:** Etapa 2 concluída (mutações, habilidades, Diaspora, UI, cibernética). Validador melhorado.
  Glossário consolidado. Correções a partir dos prints do usuário (vocações do Diaspora, equipamento de mutação, gases,
  reputação nas origens).
