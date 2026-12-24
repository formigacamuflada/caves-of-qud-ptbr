# Texto para abrir a próxima sessão (copie e cole — serve para Claude Code ou Antigravity)

Projeto: tradução PT-BR do Caves of Qud (+ DLCs Diaspora e Pets of Harvest Dawn) na pasta H:\IA\Antigravity\Projeto Traducao PTBR QUD.

Leia, nesta ordem, antes de tudo:
1. AGENTS.md
2. docs/HANDOFF.md (comece pela seção "0. Próxima sessão")
3. docs/GLOSSARIO.md (terminologia obrigatória, seções 1–10)

Situação atual:
- TODAS as 6 etapas (Base v2.0.213.26 + Diaspora + Pets of Harvest Dawn) estão 100% concluídas, validadas (`0` erros), compiladas (`0` erros, `0` avisos), instaladas e sincronizadas no GitHub (`v1.0.1`).
- O código descompilado do jogo está em `.decomp/full/` (fora do Git; ver HANDOFF).

Objetivo desta sessão: [descreva aqui: polimento com prints / revisão de Player.log / adaptação para nova atualização do Caves of Qud / publicação na Oficina da Steam].

Regras do fluxo:
- Sempre validar com: python -I -X utf8 tools\validate_mod.py
- Se mexer em C#, compilar com: powershell -ExecutionPolicy Bypass -File .\tools\verify_compile.ps1
- Instalar no jogo com: powershell -ExecutionPolicy Bypass -File .\tools\deploy_mod.ps1
- Registrar ajustes e testes em docs/HANDOFF.md (e docs/GLOSSARIO.md se houver novos termos aprovados).
- Fazer commit + push SOMENTE quando eu pedir.
