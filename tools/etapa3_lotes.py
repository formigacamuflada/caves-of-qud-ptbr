"""Divide os objetos da Etapa 3 em lotes: python -I -X utf8 tools\etapa3_lotes.py .decomp\etapa3_lotes (grava <lote>.tsv; fora do Git)."""
import re, sys, collections
from pathlib import Path
SA = Path(r"C:/Program Files (x86)/Steam/steamapps/common/Caves of Qud/CoQ_Data/StreamingAssets")
EX = SA / "Base/ExampleLanguage"
BP = SA / "Base/ObjectBlueprints"
REPO = Path(r"H:/IA/Antigravity/Projeto Traducao PTBR QUD")
OUT = Path(sys.argv[1]); OUT.mkdir(parents=True, exist_ok=True)

feitos = set()
for f in ["Base/Items.Cybernetics.xml", "Base/Items.MutationEquipment.xml", "Base/Liquids.xml", "Base/PhysicalPhenomena.xml"]:
    feitos |= set(re.findall(r'<object Name="([^"]+)"', (REPO / "mod/TraducaoPTBR" / f).read_text(encoding="utf-8-sig")))

def raw(path):
    res, sec = {}, ""
    for i, line in enumerate(path.read_text(encoding="utf-8-sig").splitlines(), 1):
        m = re.match(r"\s*<!--\s*([A-Z][^<>]{2,60}?)\s*-->\s*$", line)
        if m and not m.group(1).startswith("End"):
            sec = m.group(1).strip()
        m = re.search(r'<object\s+Name="([^"]+)"(?:[^>]*Inherits="([^"]+)")?', line)
        if m:
            res[m.group(1)] = (i, sec, m.group(2) or "")
    return res

def objs(path):
    txt = path.read_text(encoding="utf-8-sig")
    for m in re.finditer(r'<object Name="([^"]+)"[^>]*>(.*?)</object>', txt, re.S):
        body = m.group(2)
        dn = re.search(r'DisplayName="▶([^"]*)"', body)
        sh = re.search(r'Short="▶([^"]*)"', body)
        outros = [x for x in re.findall(r'(\w+)="▶([^"]*)"', body) if x[0] not in ("DisplayName", "Short")]
        yield m.group(1), (dn.group(1) if dn else ""), (sh.group(1)[:160] if sh else ""), outros, body.count("▶")

CRIATURAS_E = ("Naphtaali", "Specialty merchants", "POINTER", "Tomb cultists", "Grit Gate", "Chavvah", "Joppa",
               "Yd Freehold", "Bey Lah", "Ezra", "Six Day Stilt", "Kyakukya", "Hindren", "Tomb children",
               "Bethesda Susa", "Jungle", "Golgotha", "Urshiib", "Tomb of the Eaters", "Omonporch", "Asphalt Mines",
               "Salt marsh", "Brightsheol", "Rainbow Wood", "Hydropon", "Tzimtzlum", "Apothecaries", "Tinkers", "Dromads")

def lote(arq, linha, sec):
    if arq == "Items":
        if linha < 3863: return "A_armas"
        if linha < 4178: return "fora"          # equipamento de mutação (feito)
        if linha < 7645: return "B_armaduras"
        if 8601 <= linha < 9025: return "F_comida"   # cadáveres
        return "C_artefatos"
    if arq in ("Data",): return "A_armas"
    if arq == "Creatures":
        if sec in ("Base plants", "Base fungi"): return "F_comida"
        return "E_povoados" if sec.startswith(CRIATURAS_E) else "D_especies"
    if arq in ("Foods",): return "F_comida"
    if arq == "Furniture": return "G_mobilia"
    if arq in ("Walls", "ZoneTerrain", "WorldTerrain", "Widgets"): return "H_terreno"
    if arq == "HiddenObjects": return "I_ocultos"

tot = collections.Counter(); objn = collections.Counter()
linhas = collections.defaultdict(list)
for arq in ["Items", "Data", "Creatures", "Foods", "Furniture", "Walls", "ZoneTerrain", "WorldTerrain", "Widgets", "HiddenObjects"]:
    r = raw(BP / f"{arq}.xml")
    for name, dn, sh, outros, n in objs(EX / f"{arq}.example.xml"):
        if name in feitos: continue
        linha, sec, inh = r.get(name, (99999, "?", ""))
        L = lote(arq, linha, sec)
        if L == "fora": continue
        tot[L] += n; objn[L] += 1
        extra = "; ".join(f"{k}={v[:60]}" for k, v in outros)
        linhas[L].append("\t".join([arq, sec, inh, name, dn, sh, extra]))
for L, ls in linhas.items():
    (OUT / f"{L}.tsv").write_text("arquivo\tsecao\therda\tobjeto\tDisplayName\tShort(160)\toutros\n" + "\n".join(ls), encoding="utf-8")
for L in sorted(tot): print(L, objn[L], "objetos", tot[L], "textos")
