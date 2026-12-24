# Caves of Qud — Tradução Português Brasileiro (PT-BR) + DLCs

Mod completo e modular de localização (**100% traduzido na v2.0.213.26**) de **Caves of Qud** — incluindo suporte condicional automático aos DLCs **Diaspora** e **Pets of Harvest Dawn** (*PetsPack1*) — para **Português (Brasil)** (`pt-BR`).

> *"Viva e beba, amigo."*

---

## ✨ Destaques da Arquitetura

* **Integração Nativa com o Seletor de Idiomas (`XRL.Language`)**: Registra oficialmente **`Português (Brasil)`** (`pt-BR`) no Menu Principal do jogo (`Languages.xml`), sem modificar nenhum arquivo original da Steam e mantendo o inglês intacto quando desativado.
* **Motor Gramatical em C# (`24` módulos / `8.670+` linhas via `TranslatorPortuguese` + `0Harmony`)**:
  * Provedor nativo `[LanguageProvider("pt-BR")]` herdando de `TranslatorBase` para controle de artigos definidos/indefinidos (`o/a/os/as/ê/ês/i`, `um/uma/uns/umas/ume/umi`), conjunções de listas (`e`/`ou`), numerais cardinais/ordinais em português e formatação cultural `pt-BR`.
  * Concordância nominal/verbal dinâmica (`=x.gen:...=`, conjugador verbal `DidX` e `GetVerb`), contrações obrigatórias (`de + o → do`, `em + a → na`, `por + os → pelos`, `a + a → à`), anatomia dinâmica (`Bodies.xml`), direções em parasangas, tela de Perícias, armas à distância e facções/sultões procedurais.
  * **Sistema Elu completo**: suporte integral aos gêneros e pronomes do jogo (`he/him`, `she/her`, `they/them`, `hartind`, `elverson/Mopango`, `xe/xem`, `sie/hir`, `ze/zir`, `neuterperson`, `plural/collective`).
* **Corpus Literário de Markov em PT-BR (`LibraryCorpus.pt-BR.json`)**:
  * Cadeia de Markov de ordem 2 (`35.357` palavras) treinada sobre os 51 livros traduzidos de Qud + excertos em domínio público de *Os Sertões* (Euclides da Cunha) e *A Filosofia da Natureza dos Naturalistas* (Antero de Quental), gerando livros procedurais, grafites e as 46 pistas da *Ruína da Casa Isner* integralmente em português (ativo apenas quando `pt-BR` está selecionado).
* **Suporte Condicional a DLCs (`ModDirectory`)**:
  * `Core/`: Registro do idioma e motor C#/Harmony (`0` erros e `0` avisos de compilação).
  * `Base/`: Tabelas `<strings Lang="pt-BR">`, XMLs localizados, `HistorySpice` (`5.820` entradas) e corpus de Markov do jogo base.
  * `DLC_Diaspora/`: Carregado automaticamente **apenas** quando o DLC *Diaspora* está ativo (`"Dependency": "Diaspora"`).
  * `DLC_PetsPack1/`: Carregado automaticamente **apenas** quando o DLC *Pets of Harvest Dawn* está ativo (`"Dependency": "FreeholdGames_DLC_PetsPack1"`).

---

## 📊 Números da Tradução (v1.0.1 — Jogo v2.0.213.26)

| Métrica | Cobertura |
| :--- | :--- |
| Tabelas de strings (`<string>`) | **13.134** entradas (**6.244/6.244** `Strings.example.xml` + **4.572/4.572** diálogos base + *Pets* + *Diaspora* + frases fixas) |
| Catálogo do mundo material | **3.652** objetos (criaturas, itens, armas, armaduras, líquidos, móveis, terreno, anatomia) |
| Livros canônicos e de mascotes | **74** livros completos (**53** base + **21** *Pets of Harvest Dawn* + *Heranças de Qud*) |
| Missões, Tutorial e Manual | **28** missões, **148** blocos de Tutorial e **12** tópicos completos do Manual |
| Procedural (`HistorySpice`, `Factions`, `Naming`, `Relics`) | **5.820** entradas `HistorySpice` + **150** facções + **364** templates de heróis + **102** relíquias + **8** bétilos |
| Corpus Markov PT-BR | **35.357** palavras (**28.447** estados, **0** becos sem saída) |
| Código e arquivos do mod | **112** XMLs (`46.474` linhas), **7** JSONs, **25** scripts C# (`10.350+` linhas) — **0 erros e 0 avisos** |

---

## 📂 Estrutura do Repositório

```text
caves-of-qud-ptbr/
├── docs/
│   ├── HANDOFF.md                             # Estado atual, histórico de sessões e decisões técnicas
│   ├── GLOSSARIO.md                           # Glossário oficial (seções 1–10) e diretrizes de estilo
│   ├── APRESENTACAO_CAVES_OF_QUD_PTBR.pdf     # Apresentação visual do projeto (12+ páginas com prints reais)
│   ├── BATERIA_DE_TESTES.md                   # Roteiro de verificação em jogo
│   └── ETAPA{3,5,6}_PLANO_LOTES.md            # Planejamento e registro dos lotes traduzidos
├── mod/
│   └── TraducaoPTBR/                          # Código-fonte do Mod (pronto para deploy na pasta Mods)
│       ├── manifest.json                      # Metadados do mod (v1.0.1) e suporte condicional a DLCs
│       ├── preview.png                        # Capa 512×512 para o Gerenciador de Mods / Oficina Steam
│       ├── Core/                              # Languages.xml + 25 scripts C# (TranslatorPortuguese & Harmony)
│       ├── Base/                              # Traduções XML/Strings, HistorySpice e Corpus Markov do Jogo Base
│       ├── DLC_Diaspora/                      # Traduções exclusivas do DLC Diaspora
│       └── DLC_PetsPack1/                     # Traduções exclusivas do DLC Pets of Harvest Dawn
└── tools/
    ├── deploy_mod.ps1                         # Instala/atualiza o mod em AppData\LocalLow\...\Mods
    ├── publish_steam.ps1                      # Atualiza o item da Oficina da Steam via SteamCMD
    ├── validate_mod.py                        # Validador de sintaxe XML/JSON, UTF-8, tags {{cor|...}} e =tokens=
    └── verify_compile.ps1                     # Compila os 25 scripts C# contra as DLLs do jogo via dotnet
```

---

## 🚀 Como Instalar

> **⚠️ Requisito (enquanto a v2.0.213+ estiver em beta):** na Steam, clique com o botão direito em *Caves of Qud* → **Propriedades → Betas** → selecione **`lang-experimental`** ou **`diaspora`** (que incluem o seletor nativo de idiomas `XRL.Language`). Dentro do jogo, ative **Permitir mods com scripts** (*Allow scripting mods*) quando solicitado.

### Via Oficina da Steam (Recomendado — 1 clique)
1. Inscreva-se no mod oficial na Oficina da Steam: **[Tradução Português (Brasil) — PT-BR (100% + DLCs)](https://steamcommunity.com/sharedfiles/filedetails/?id=3861474014)**.
2. Abra o **Caves of Qud**, acesse **Mods**, habilite **Tradução Português (Brasil)** e confirme para reiniciar.
3. No Menu Principal (coluna da direita), clique em **Language (en)** → **Português (Brasil)** e reinicie o jogo.

### Via Pacote de Release (`.zip`)
1. Baixe `TraducaoPTBR-v1.0.1.zip` na página de **[Releases do GitHub](https://github.com/formigacamuflada/caves-of-qud-ptbr/releases/tag/v1.0.1)**.
2. Extraia a pasta `TraducaoPTBR` dentro da pasta de mods do jogo:
   * **Windows:** `%USERPROFILE%\AppData\LocalLow\Freehold Games\CavesOfQud\Mods\TraducaoPTBR`
   * **Linux:** `~/.config/unity3d/Freehold Games/CavesOfQud/Mods/TraducaoPTBR`
   * **macOS:** `~/Library/Application Support/Freehold Games/CavesOfQud/Mods/TraducaoPTBR`
3. Abra o **Caves of Qud**, acesse **Mods**, habilite **Tradução Português (Brasil)** e reinicie.
4. No Menu Principal (coluna da direita), clique em **Language (en)** → **Português (Brasil)** e reinicie o jogo.

### Via Repositório (Desenvolvimento / Testes Locais)
1. Execute o validador, o compilador e o instalador via PowerShell na raiz do projeto:
   ```powershell
   python -I -X utf8 .\tools\validate_mod.py
   powershell -ExecutionPolicy Bypass -File .\tools\verify_compile.ps1
   powershell -ExecutionPolicy Bypass -File .\tools\deploy_mod.ps1
   ```
2. Abra o **Caves of Qud** pela Steam, habilite o mod em **Mods** e selecione **Português (Brasil)** em **Language**.

---

## 🗺️ Progresso das Etapas

- [x] **Etapa 1**: Fundação do Mod, Seletor de Idioma `pt-BR`, Motor `TranslatorPortuguese` + Harmony, Menu Principal, Opções, Criação de Personagem completa (Base + *Diaspora*) e Sistema Elu.
- [x] **Etapa 2**: Mutações (Base, Ocultas + *Diaspora*), Árvores de Perícias (*Skills*, Base + *Diaspora*), Habilidades Ativáveis, Implantes Cibernéticos, Efeitos, Tipos de Dano, Ações de Inventário e Interface completa.
- [x] **Etapa 3**: Mundo Material completo (`Items`, `Creatures`, `Foods`, `Furniture`, `Liquids`, `Terrain`, `Bodies.xml` + *Diaspora* + *PetsPack1*) com metadados `<xtagGrammar>`.
- [x] **Etapa 4**: Conjugação Verbal (motor C# PT-BR), `DidX`, mensagens fixas, efeitos, textos flutuantes, mortes e logs de combate/física (`3.689+` mensagens).
- [x] **Etapa 5**: Campanha completa — Diálogos (`4.572` base + *Pets*), `28` Missões, `74` Livros canônicos e de mascotes (incluindo *Heranças de Qud* via Harmony), Tutorial (`148` blocos) e Manual (`12` tópicos).
- [x] **Etapa 6**: Camada Procedural e Lore — Facções (`Factions` + `ChiliadFactions`), Bétilos Faiscantes, Nomes e Heróis (`Naming.xml`), Relíquias (`Relics.xml`), `HistorySpice` Base + *Diaspora* (`5.820` entradas), `100%` de `Strings.example.xml` (`6.244/6.244`) e Corpus de Markov PT-BR (`LibraryCorpus.pt-BR.json`).

---

## 🤝 Agradecimentos e Consultoria

* **Consultoria de pronomes e linguagem neutra:** Eloi Aguiar Soares (Ele/Ela) *(e demais pessoas consultadas da comunidade não binária — aguardando confirmação de crédito da 1ª pessoa consultada)*.
* **Referência linguística:** *Guia para Linguagem Neutra (PT-BR)*, de Ophelia Cassiano (Sistema Elu).
