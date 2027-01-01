#!/usr/bin/env python3
"""
Validador técnico do mod TraducaoPTBR (Caves of Qud + DLC Diaspora).
Verifica:
  1. Codificação UTF-8 válida e ausência de marcadores residuais '▶' do ExampleLanguage;
  2. Sintaxe XML e JSON bem-formada;
  3. Balanceamento de tags de shader/cor {{...|...}};
  4. Preservação de tokens dinâmicos (=variavel=) entre ID original e tradução em tabelas <strings>.
"""

import json
import re
import sys
import xml.etree.ElementTree as ET
from pathlib import Path

# Captura a chave do token (antes do primeiro ':'); o argumento após ':' é texto exibível
# e pode ser traduzido (ex.: =number.pluralize:square= -> =number.pluralize:quadrado=).
TOKEN_RE = re.compile(r"=([A-Za-z][A-Za-z0-9_.!|\-\[\]]*)(?::[^=<>\n]*)?=")


# Tokens de verbo são intercambiáveis na tradução: =x.is= / =x.has= / =x.it.does= etc. devem virar
# =x.verb:é= ou =x.Does:sofre= (o motor PT-BR conjuga só verbos em português).
VERB_TOKEN_RE = re.compile(r"^(?:(.*?)\.)?(is|are|has|have|it\.does|it\.is|itis|ithas|verb|does|did|doesly|doesly\.if|didly)$", re.IGNORECASE)


# Pronomes ingleses (its/his/her/their/it/they...): em português o possessivo concorda com o objeto possuído
# e o sujeito costuma ser omitido, então a tradução pode dispensar esses tokens.
OPTIONAL_TOKEN_RE = re.compile(
    r"(^|\.)(its|his|her|their|it|they|he|she|them|him|itself|themselves|himself|herself|"
    r"possessive|possessiveAdjective|possessiveTerm|subjective|objective|reflexive|theirs|substantivePossessive|poss|"
    r"indicativeDistal|indicativeProximal|that|this|one\.of\.those|"
    r"descriptiveCategory|thisCreature|this\.category|pluralize\.word)$",
    re.IGNORECASE,
)


def normalize_token(key: str) -> str:
    m = VERB_TOKEN_RE.match(key)
    if m:
        return (m.group(1) or "").lower() + "<verbo>"
    # =x.name=, =x.the.name=, =x.a.name= são o mesmo nome com artigo diferente: trocar o artigo é tradução legítima.
    # |possessive pode ser removido ("de =x=") e |article pode migrar do adjetivo para o substantivo em PT-BR.
    # .makeAndList e .getFormattedName são bugs do jogo base 2.0.213.26 (LibrarianGiveBook / SpindleNegotiation);
    # a tradução corrige para .andList e .formattedName.
    # |artigo e |prep:xx são pós-processadores do próprio mod (PortugueseLairPatches.cs).
    key = re.sub(r"\|(possessive|article)\b", "", key.lower())
    key = re.sub(r"\|(artigo|prep)\b(:(de|em|a|por)\b)?", "", key)
    key = re.sub(r"\.makeandlist\b", ".andlist", key)
    key = re.sub(r"\.getformattedname\b", ".formattedname", key)
    return re.sub(r"\.(the|a|an)\.name\b", ".name", key)


def check_shader_balance(text: str) -> str | None:
    depth = 0
    i = 0
    n = len(text)
    while i < n - 1:
        two = text[i : i + 2]
        if two == "{{":
            depth += 1
            i += 2
            continue
        if two == "}}":
            depth -= 1
            if depth < 0:
                return "Fechamento '}}' sem abertura '{{' correspondente"
            i += 2
            continue
        i += 1
    if depth != 0:
        return f"Tags '{{{{...|...}}}}' desbalanceadas (saldo={depth})"
    return None


def validate() -> int:
    repo_root = Path(__file__).resolve().parent.parent
    mod_dir = repo_root / "mod" / "TraducaoPTBR"
    if not mod_dir.exists():
        print(f"[ERRO] Diretório do mod não encontrado: {mod_dir}")
        return 1

    errors: list[str] = []
    warnings: list[str] = []
    xml_count = 0
    json_count = 0
    string_entries = 0

    for path in sorted(mod_dir.rglob("*")):
        if not path.is_file():
            continue
        if path.suffix.lower() in {".png", ".jpg", ".jpeg", ".webp", ".ico"}:
            continue
        rel = path.relative_to(mod_dir)
        try:
            raw_text = path.read_text(encoding="utf-8")
        except UnicodeDecodeError as exc:
            errors.append(f"{rel}: Erro de codificação UTF-8 ({exc})")
            continue

        if "▶" in raw_text:
            errors.append(f"{rel}: Contém marcador residual '▶' de ExampleLanguage!")

        if path.suffix.lower() == ".json":
            json_count += 1
            try:
                json.loads(raw_text)
            except json.JSONDecodeError as exc:
                errors.append(f"{rel}: JSON inválido ({exc})")

        elif path.suffix.lower() == ".xml":
            xml_count += 1
            try:
                tree = ET.fromstring(raw_text)
            except ET.ParseError as exc:
                errors.append(f"{rel}: XML malformado ({exc})")
                continue

            # Verificar nós de texto e atributos
            for elem in tree.iter():
                texts_to_check: list[str] = []
                # Texto completo do elemento (incluindo filhos e textos após eles), para aceitar
                # padrões do jogo como {{rules|Aumento de <stat Name="X" />}}.
                full_text = "".join(elem.itertext())
                if full_text.strip():
                    texts_to_check.append(full_text)
                for attr_name, attr_val in elem.attrib.items():
                    if attr_name != "ID" and attr_val:
                        texts_to_check.append(attr_val)

                for txt in texts_to_check:
                    bal_err = check_shader_balance(txt)
                    if bal_err:
                        errors.append(f"{rel} (<{elem.tag}>): {bal_err} em: {txt[:80]!r}")

                if elem.tag == "string":
                    string_entries += 1
                    orig_id = elem.attrib.get("ID", "")
                    trans_val = elem.attrib.get("Value")
                    if trans_val is None:
                        trans_val = elem.text or ""
                    if elem.attrib.get("Context") == "DidX":
                        # Mensagens DidX (PortugueseDidXPatches.cs): o ID é a frase inglesa sem tokens.
                        for ph in ("[obj]", "[iobj]"):
                            base = ph[:-1]
                            if base in orig_id and ph not in trans_val:
                                errors.append(f"{rel}: DidX sem {ph} na tradução de ID={orig_id[:60]!r}")
                        if "=verb:" not in trans_val and "[subj]" not in trans_val:
                            warnings.append(f"{rel}: DidX sem =verb:...= (não conjuga no plural) em ID={orig_id[:60]!r}")
                        stars = orig_id.count("*")
                        for i in range(1, 10):
                            if f"{{{i}}}" in trans_val and i > stars:
                                errors.append(f"{rel}: DidX usa {{{i}}} mas o ID só tem {stars} '*' em ID={orig_id[:60]!r}")
                        continue
                    if elem.attrib.get("Context") == "Mensagem Fixa":
                        # Mensagens montadas no código (PortugueseFixedMessages.cs): * → {n}, [verbo] → {v:...}.
                        stars = orig_id.count("*")
                        for i in range(1, 30):
                            if f"{{{i}}}" in trans_val and i > stars:
                                errors.append(f"{rel}: Mensagem Fixa usa {{{i}}} mas o ID só tem {stars} '*' em ID={orig_id[:60]!r}")
                        if "{v:" in trans_val and not re.search(r"\[[a-z' ]+\]", orig_id):
                            errors.append(f"{rel}: Mensagem Fixa com {{v:...}} sem [verbo] no ID={orig_id[:60]!r}")
                        if re.search(r"=[A-Za-z][\w.]*(:[^=]*)?=", trans_val):
                            errors.append(f"{rel}: Mensagem Fixa não processa tokens =...= em ID={orig_id[:60]!r}")
                        for i in range(1, stars + 1):
                            if f"{{{i}}}" not in trans_val:
                                warnings.append(f"{rel}: Mensagem Fixa sem {{{i}}} em ID={orig_id[:60]!r}")
                        continue
                    orig_tokens = {normalize_token(t) for t in TOKEN_RE.findall(orig_id)}
                    trans_tokens = {normalize_token(t) for t in TOKEN_RE.findall(trans_val)}
                    missing = {t for t in orig_tokens - trans_tokens if not OPTIONAL_TOKEN_RE.search(t.split('|')[0])}
                    extra = trans_tokens - orig_tokens
                    if missing:
                        errors.append(
                            f"{rel}: Tokens ausentes {sorted(missing)} na tradução de ID={orig_id[:60]!r}"
                        )
                    if extra:
                        warnings.append(
                            f"{rel}: Tokens extras {sorted(extra)} na tradução de ID={orig_id[:60]!r}"
                        )

    print(
        f"[VALIDAÇÃO] {json_count} JSON(s), {xml_count} XML(s), {string_entries} entradas <string> verificadas."
    )
    for w in warnings:
        print(f"  [AVISO] {w}")
    if errors:
        for e in errors:
            print(f"  [ERRO]  {e}")
        print(f"[FALHA] {len(errors)} erro(s) encontrado(s).")
        return 1

    print("[SUCESSO] Todos os arquivos do mod passaram na validação sem erros!")
    return 0


if __name__ == "__main__":
    sys.exit(validate())
