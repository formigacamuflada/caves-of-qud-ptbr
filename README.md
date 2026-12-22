# Caves of Qud — Tradução Português Brasileiro (PT-BR) + DLC *Diaspora*

Mod completo e modular de localização do jogo **Caves of Qud** (incluindo suporte condicional ao DLC **Diaspora** e **PetsPack1**) para **Português (Brasil)** (`pt-BR`).

> *"Viva e beba, amigo."*

---

## ✨ Destaques da Arquitetura

* **Integração Nativa com o Seletor de Idiomas (`XRL.Language`)**: Registra oficialmente **`Português (Brasil)`** (`pt-BR`) no Menu Principal do jogo (`Languages.xml`), sem modificar nenhum arquivo original da Steam e mantendo o inglês intacto quando desativado.
* **Motor Gramatical em C# (`TranslatorPortuguese` + `0Harmony`)**:
  * Provedor nativo `[LanguageProvider("pt-BR")]` herdando de `TranslatorBase` para controle de artigos definidos/indefinidos (`o/a/os/as`, `um/uma/uns/umas`), conjunções de listas (`e`/`ou`), numerais cardinais/ordinais em português e formatação cultural `pt-BR`.
  * Pós-processamento e patches cirúrgicos via **Harmony** para contrações obrigatórias da língua portuguesa (`de + o → do`, `em + a → na`, `por + os → pelos`, `a + a → à`), concordância nominal/verbal e textos procedurais.
* **Suporte Condicional a DLCs (`ModDirectory`)**:
  * `Core/`: Registro do idioma e motor C#/Harmony.
  * `Base/`: Tabelas `<strings Lang="pt-BR">` e XMLs localizados do jogo base.
  * `DLC_Diaspora/`: Carregado automaticamente **apenas** quando o jogador possui o DLC *Diaspora* habilitado (`"Dependency": "Diaspora"`).

---

## 📂 Estrutura do Repositório

```text
caves-of-qud-ptbr/
├── docs/
│   ├── HANDOFF.md             # Contexto para o próximo agente (estado, armadilhas, pendências) — leia primeiro
│   └── GLOSSARIO.md           # Glossário oficial e diretrizes de estilo da tradução
├── mod/
│   └── TraducaoPTBR/          # Código-fonte do Mod (pronto para deploy na pasta Mods)
│       ├── manifest.json
│       ├── Core/              # Languages.xml + scripts C# (TranslatorPortuguese & Harmony)
│       ├── Base/              # Traduções XML/Strings do Jogo Base
│       └── DLC_Diaspora/      # Traduções XML/Strings exclusivas do DLC Diaspora
└── tools/
    ├── deploy_mod.ps1         # Instala/atualiza o mod em AppData\LocalLow\...\Mods
    ├── validate_mod.py        # Validador de sintaxe XML, UTF-8, tags {{cor|...}} e =tokens=
    └── verify_compile.ps1     # Testa a compilação C# contra as DLLs do jogo via dotnet
```

---

## 🚀 Como Instalar e Testar Localmente

1. Execute o validador e o script de instalação via PowerShell na raiz do projeto:
   ```powershell
   python .\tools\validate_mod.py
   powershell -ExecutionPolicy Bypass -File .\tools\deploy_mod.ps1
   ```
2. Abra o **Caves of Qud** pela Steam.
3. No Menu Principal, acesse **Mods**, habilite **Tradução Português (Brasil)** e confirme a atualização/reinício.
4. No Menu Principal (coluna da direita), clique em **Language (en)** → selecione **Português (Brasil)** e reinicie o jogo.

---

## 🗺️ Progresso das Etapas

- [x] **Etapa 1**: Fundação do Mod, Seletor de Idioma `pt-BR`, Motor `TranslatorPortuguese` + Harmony inicial, Menu Principal, Opções e Criação de Personagem completa (Jogo Base + DLC *Diaspora*).
- [x] **Etapa 2**: Mutações (Base, Ocultas + *Diaspora*), Árvores de Perícias (*Skills*, Base + *Diaspora*), Habilidades Ativáveis (Base + *Diaspora*), Implantes Cibernéticos, Efeitos, Tipos de Dano, Ações de Inventário e Interface (ficha, gerenciador de habilidades, artefataria, cibernética). *Pendências*: tokens de verbo (`=verb:...=`, `=subject.is=`) seguem para a Etapa 4; os implantes ficam em `Items.Cybernetics.xml` e devem ser excluídos ao traduzir `Items` na Etapa 3.
- [x] **Etapa 3**: Mundo Material (`Items`, `Creatures`, `Foods`, `Furniture`, `Liquids`, `Terrain` + *PetsPack1*) com metadados `<xtagGrammar>`.
- [x] **Etapa 4**: Conjugação Verbal (motor C# PT-BR) e Logs de Combate/Física (3.689 mensagens). *Em teste no jogo.*
- [ ] **Etapa 5**: Diálogos (`Strings.Conversations`), Missões (`Quests`), Livros Canônicos (`Books`) e Manual.
- [ ] **Etapa 6**: História Procedural (`HistorySpice.json`), Epítetos/Relíquias (`Naming`, `Relics`) e Livros de Markov (`Corpus`).

---

## 🤝 Agradecimentos e Consultoria

* **Consultoria de pronomes e linguagem neutra:** Eloi Aguiar Soares (Ele/Ela) *(e demais pessoas consultadas da comunidade não binária — aguardando confirmação de crédito da 1ª pessoa consultada)*.
* **Referência linguística:** *Guia para Linguagem Neutra (PT-BR)*, de Ophelia Cassiano (Sistema Elu).
