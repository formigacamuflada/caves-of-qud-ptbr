# Texto para abrir a próxima sessão (copie e cole — serve para Claude Code ou Antigravity)

Projeto: tradução PT-BR do Caves of Qud (pasta H:\IA\Antigravity\Projeto Traducao PTBR QUD).
Leia, nesta ordem, antes de tudo: AGENTS.md, docs/HANDOFF.md (comece pela seção "0. Próxima sessão"),
docs/GLOSSARIO.md e docs/ETAPA3_PLANO_LOTES.md (lotes da Etapa 3, conflitos entre lotes e achados técnicos).

Situação: Etapas 1, 2 e 4 testadas no jogo. Etapa 3: motor de nomes e Liquids.xml prontos; o resto foi dividido em
10 lotes (A–J) e cada lote tem uma proposta de termos com lore e gênero em docs/ETAPA3_LOTE_<X>_PROPOSTA.md,
AGUARDANDO MINHA APROVAÇÃO. Nada desses lotes foi traduzido ainda.

Hoje: vamos aprovar os lotes, começando por A (materiais), H (lugares) e D (espécies). Para cada lote, me mostre as
"Decisões para o usuário" da proposta e os conflitos listados no plano; depois de eu decidir, registre os termos no
GLOSSARIO.md seção 7 e só então traduza o lote (um arquivo do mod por lote, com <xtagGrammar Gender="M|F|MP|FP"> em
cada objeto). A lista de objetos de cada lote é gerada por: python -I -X utf8 tools\etapa3_lotes.py .decomp\etapa3_lotes

Vou testar no jogo e mandar prints. Para cada um: diga a qual etapa pertence cada texto em inglês, corrija o que for
das Etapas 1/2/3/4 ou do motor, registre no docs/BATERIA_DE_TESTES.md, valide com python -I -X utf8
tools\validate_mod.py, reinstale com tools\deploy_mod.ps1 e faça commit + push quando eu pedir. Primeiro teste
pendente: abrir um baú cheio e um vazio (suspeita de bug "Examinando"/"Não há nada dentro.", ver HANDOFF seção 4).
O código descompilado do jogo está em .decomp/full/ (fora do Git; ver HANDOFF).
