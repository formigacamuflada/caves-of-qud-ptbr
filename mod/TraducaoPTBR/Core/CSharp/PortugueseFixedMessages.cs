using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using HarmonyLib;
using XRL.Language;
using XRL.World;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Mensagens que o código do jogo monta colando pedaços em inglês e manda direto ao registro ou a uma janela,
    /// sem tabela de strings e sem DidX (ex.: "You don't penetrate " + Defender.poss("armor") + ...).
    /// Chamado pelo prefixo de MessageQueue.AddPlayerMessage / Popup.Show* (PortugueseMessagePatches.cs), antes das
    /// contrações.
    ///
    /// Tabela: Base/Strings.Fixas.*.xml, contexto "Mensagem Fixa". Formato do ID (a mensagem inglesa):
    ///   *        qualquer trecho (nome, número, pronome...) → {1}, {2}... no valor, na ordem;
    ///   [hit]    verbo inglês conjugado pelo jogo (hit/hits; [are] = are/is/am; [have] = has/have...). Não conta na
    ///            numeração. O sujeito é o "*" imediatamente antes.
    /// Valor: tradução com {n} e {v:acerta} (verbo PT na 3ª pessoa do singular): o motor conjuga no plural quando o
    /// verbo inglês veio na forma plural, e troca o sujeito "You" por "Você".
    ///   ID="* [hit] * with * (x*) for * damage!"  →  "{1} {v:acerta} {2} com {3} (x{4}), causando {5} de dano!"
    /// Uma mensagem inglesa sem entrada vai para o Player.log (com a opção de strings ausentes) como Context="Mensagem Fixa".
    /// </summary>
    public static class PortugueseFixedMessages
    {
        public const string Contexto = "Mensagem Fixa";
        private static readonly TabelaDePadroes Tabela = new TabelaDePadroes(Contexto);

        /// Mensagens fixas falam com o jogador: {g:o:a:e} concorda com ele.
        public static string Traduzir(string msg) => Tabela.Traduzir(msg, XRL.The.Player);
    }

    /// <summary>
    /// Motor de padrões reaproveitável (Mensagem Fixa, Efeito, Texto Flutuante). Além de {n} e {v:verbo}, o valor
    /// aceita {g:o:a:e} (ou {g:o:a:e:os:as}): concordância com o "dono" (quem sofre o efeito / de quem sai o texto),
    /// quando o chamador o informa; sem dono, fica a 1ª forma (masculino).
    /// </summary>
    public sealed class TabelaDePadroes
    {
        public readonly string Contexto;
        public TabelaDePadroes(string contexto) { Contexto = contexto; }

        private static readonly MethodInfo ContextStrings =
            AccessTools.Method(AccessTools.TypeByName("XRL.Language.StringsLoader"), "ContextStrings");

        private sealed class Padrao
        {
            public Regex Re;
            public string Valor;
            public int Fixo;
            public List<string> Ordem;   // "*" ou "v" na ordem dos grupos
        }

        private object Fonte;
        private int Qtd = -1;
        private List<Padrao> Padroes;
        private Dictionary<string, string> Exatas;
        private readonly HashSet<string> Registradas = new HashSet<string>();

        private static readonly Dictionary<string, string[]> Irregulares = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "are", new[] { "are", "is", "am", "'re", "'s" } },
            { "be", new[] { "are", "is", "am" } },
            { "have", new[] { "have", "has", "'ve" } },
            { "do", new[] { "do", "does" } },
            { "don't", new[] { "don't", "doesn't" } },
            { "aren't", new[] { "aren't", "isn't" } },
            { "haven't", new[] { "haven't", "hasn't" } },
            { "were", new[] { "were", "was" } },
            { "go", new[] { "go", "goes" } },
            { "can't", new[] { "can't" } },
            { "cannot", new[] { "cannot" } },
        };

        private static readonly Regex EnglishHint = new Regex(
            @"\b(You|you|your|Your|the|The|with|is|are|has|have|don't|doesn't|can't|cannot|for|from|into|its|their)\b",
            RegexOptions.Compiled);

        private static readonly Regex Wrapper = new Regex(@"^\{\{([^|{}]+)\|(.*)\}\}$", RegexOptions.Singleline | RegexOptions.Compiled);

        private static string[] Formas(string verbo)
        {
            if (Irregulares.TryGetValue(verbo, out var f)) return f;
            var l = new List<string> { verbo };
            if (verbo.EndsWith("y") && verbo.Length > 2 && "aeiou".IndexOf(verbo[verbo.Length - 2]) < 0)
                l.Add(verbo.Substring(0, verbo.Length - 1) + "ies");
            else if (verbo.EndsWith("s") || verbo.EndsWith("x") || verbo.EndsWith("z") || verbo.EndsWith("ch") || verbo.EndsWith("sh") || verbo.EndsWith("o"))
                l.Add(verbo + "es");
            else
                l.Add(verbo + "s");
            return l.ToArray();
        }

        private static Padrao Compilar(string id, string valor)
        {
            var sb = new StringBuilder("^");
            var ordem = new List<string>();
            int fixo = 0, i = 0;
            while (i < id.Length)
            {
                char c = id[i];
                if (c == '*')
                {
                    sb.Append("(.+?)"); ordem.Add("*"); i++; continue;
                }
                if (c == '[')
                {
                    int f = id.IndexOf(']', i);
                    if (f > i + 1)
                    {
                        string v = id.Substring(i + 1, f - i - 1);
                        if (Regex.IsMatch(v, @"^[a-z' ]+$"))
                        {
                            var formas = Formas(v);
                            sb.Append("(");
                            for (int k = 0; k < formas.Length; k++) { if (k > 0) sb.Append('|'); sb.Append(Regex.Escape(formas[k])); }
                            sb.Append(")");
                            ordem.Add("v:" + v);
                            fixo += v.Length;
                            i = f + 1;
                            continue;
                        }
                    }
                }
                sb.Append(Regex.Escape(c.ToString()));
                fixo++;
                i++;
            }
            sb.Append("$");
            return new Padrao { Re = new Regex(sb.ToString(), RegexOptions.Singleline), Valor = valor, Fixo = fixo, Ordem = ordem };
        }

        private void Carregar()
        {
            IDictionary<string, string> t = null;
            try { t = ContextStrings?.Invoke(null, new object[] { Contexto }) as IDictionary<string, string>; } catch (Exception) { }
            if (t == null) { Padroes = new List<Padrao>(); Exatas = new Dictionary<string, string>(); return; }
            if (ReferenceEquals(Fonte, t) && Qtd == t.Count && Padroes != null) return;
            Padroes = new List<Padrao>();
            Exatas = new Dictionary<string, string>();
            foreach (var kv in t)
            {
                if (string.IsNullOrEmpty(kv.Value)) continue;
                if (kv.Key.IndexOf('*') < 0 && kv.Key.IndexOf('[') < 0) { Exatas[kv.Key] = kv.Value; continue; }
                try { Padroes.Add(Compilar(kv.Key, kv.Value)); }
                catch (Exception ex) { MetricsManager.LogError("TraducaoPTBR " + Contexto + " inválida: " + kv.Key + " — " + ex.Message); }
            }
            Padroes.Sort((a, b) => b.Fixo.CompareTo(a.Fixo));
            Fonte = t;
            Qtd = t.Count;
            Cache.Clear();
        }

        private static bool EhVoce(string s)
        {
            string x = s?.Trim();
            return x == "You" || x == "you" || x == "Você" || x == "você";
        }

        private static readonly Regex GeneroRe = new Regex(@"\{g:([^:{}]*):([^:{}]*):([^:{}]*)(?::([^:{}]*):([^:{}]*))?\}", RegexOptions.Compiled);

        internal static string Genero(string r, GameObject dono)
        {
            if (r.IndexOf("{g:", StringComparison.Ordinal) < 0) return r;
            return GeneroPorTipo(r, dono != null ? PortugueseGender.Classify(dono) : GeneroPT.Masculino);
        }

        /// Resolve {g:o:a:e} com um gênero já conhecido (ex.: líquido principal de uma mistura).
        internal static string GeneroPorTipo(string r, GeneroPT g)
        {
            if (string.IsNullOrEmpty(r) || r.IndexOf("{g:", StringComparison.Ordinal) < 0) return r;
            return GeneroRe.Replace(r, m =>
            {
                string o = m.Groups[1].Value, a = m.Groups[2].Value, e = m.Groups[3].Value;
                string os = m.Groups[4].Success ? m.Groups[4].Value : o + "s";
                string @as = m.Groups[5].Success ? m.Groups[5].Value : a + "s";
                return PortugueseGender.Pick(g, o, a, e, e, os, @as);
            });
        }

        // Termos soltos que o código encaixa nas frases (nome de atributo "Strength"...): tabela "Termo".
        private static object FonteTermos;
        private static IDictionary<string, string> Termos;

        /// <summary>
        /// Busca silenciosa em qualquer contexto da tabela de strings (via StringsLoader.ContextStrings),
        /// sem disparar log de "String table miss" quando a chave não existe.
        /// </summary>
        internal static bool TentarSilencioso(string contexto, string id, out string valor)
        {
            valor = null;
            if (string.IsNullOrEmpty(contexto) || string.IsNullOrEmpty(id)) return false;
            try
            {
                var t = ContextStrings?.Invoke(null, new object[] { contexto }) as IDictionary<string, string>;
                if (t != null && t.TryGetValue(id, out valor) && !string.IsNullOrEmpty(valor))
                    return true;
            }
            catch (Exception) { }
            valor = null;
            return false;
        }

        internal static string Termo(string c)
        {
            if (string.IsNullOrEmpty(c)) return c;
            try
            {
                var t = ContextStrings?.Invoke(null, new object[] { "Termo" }) as IDictionary<string, string>;
                if (t != null && !ReferenceEquals(t, FonteTermos)) { FonteTermos = t; Termos = t; }
                if (Termos != null && Termos.TryGetValue(c.Trim(), out string pt) && !string.IsNullOrEmpty(pt)) return pt;
            }
            catch (Exception) { }
            return c;
        }

        private static readonly Regex VerboPT = new Regex(@"\{v:([^}]+)\}", RegexOptions.Compiled);

        private static string Aplicar(Padrao p, Match m, GameObject dono)
        {
            var capturas = new List<string>();
            bool plural = false, voce = false;
            string anterior = null;
            for (int g = 1; g < m.Groups.Count && g - 1 < p.Ordem.Count; g++)
            {
                string tipo = p.Ordem[g - 1];
                string val = m.Groups[g].Value;
                if (tipo == "*") { capturas.Add(val); anterior = val; continue; }
                // verbo: forma "base" (1ª das formas) = plural ou "you"
                string baseForm = tipo.Substring(2);
                var formas = Formas(baseForm);
                bool formaBase = string.Equals(val, formas[0], StringComparison.OrdinalIgnoreCase) || val == "am";
                if (anterior != null && EhVoce(anterior)) voce = true;
                else if (formaBase) plural = true;
            }
            string r = p.Valor;
            for (int k = capturas.Count; k >= 1; k--)
            {
                string c = capturas[k - 1];
                if (EhVoce(c)) c = c.Trim() == "You" || c.Trim() == "Você" ? "Você" : "você";
                else c = Termo(c);
                r = r.Replace("{" + k + "}", c);
            }
            r = VerboPT.Replace(r, mv => voce ? mv.Groups[1].Value : PortugueseVerbs.Conjugate(mv.Groups[1].Value, plural));
            return Genero(r, dono);
        }

        public string Traduzir(string msg, GameObject dono)
        {
            if (string.IsNullOrEmpty(msg) || msg.Length < 4) return msg;
            if (TentarTraduzir(msg, dono, out string r)) return r;
            RegistrarAusente(msg);
            return msg;
        }

        private static readonly Regex CorInicial = new Regex(@"^((?:&[A-Za-z])+)(.+)$", RegexOptions.Singleline | RegexOptions.Compiled);

        /// Tenta traduzir sem registrar ausência. Aceita a mensagem inteira, o miolo de um {{cor|...}} externo ou o
        /// texto depois de códigos de cor "&W" iniciais.
        public bool TentarTraduzir(string msg, GameObject dono, out string r)
        {
            r = msg;
            if (string.IsNullOrEmpty(msg)) return false;
            try
            {
                // A interface (barra de efeitos) e o jogo rodam em threads diferentes.
                lock (Cache) return TentarComCache(msg, dono, out r);
            }
            catch (Exception ex)
            {
                MetricsManager.LogException("TraducaoPTBR " + Contexto, ex);
            }
            return false;
        }

        private bool TentarComCache(string msg, GameObject dono, out string r)
        {
            r = msg;
            {
                Carregar();
                string chave = msg + "\u0001" + (dono == null ? -1 : (int)PortugueseGender.Classify(dono));
                if (Cache.TryGetValue(chave, out string cached)) { r = cached ?? msg; return cached != null; }
                bool ok = TentarSemCache(msg, dono, out r);
                if (Cache.Count > 4000) Cache.Clear();
                Cache[chave] = ok ? r : null;
                return ok;
            }
        }

        private readonly Dictionary<string, string> Cache = new Dictionary<string, string>();

        // "a {{r|bloody tortoise's}} armor": o possessivo inglês fica dentro da cor; passa para fora ("...}}'s")
        // para os padrões "*'s armor" casarem.
        private static readonly Regex PossDentroDaCor = new Regex(@"'s((?:\}\})+)", RegexOptions.Compiled);

        private bool TentarSemCache(string msg, GameObject dono, out string r)
        {
            r = msg;
            if (msg.IndexOf("'s}}", StringComparison.Ordinal) >= 0) msg = PossDentroDaCor.Replace(msg, "$1's");
            {
                string t;
                Match w = Wrapper.Match(msg);
                if (w.Success && (t = TraduzirCorpo(w.Groups[2].Value, dono)) != null) { r = "{{" + w.Groups[1].Value + "|" + t + "}}"; return true; }
                if ((t = TraduzirCorpo(msg, dono)) != null) { r = t; return true; }
                Match c = CorInicial.Match(msg);
                if (c.Success && TentarSemCache(c.Groups[2].Value, dono, out t)) { r = c.Groups[1].Value + t; return true; }
                // Janelas montadas linha a linha (subir nível de mutação...): traduz cada linha; as que sobrarem
                // em inglês vão ao registro de ausentes uma a uma.
                if (msg.IndexOf('\n') >= 0)
                {
                    string[] linhas = msg.Split('\n');
                    bool algum = false;
                    for (int i = 0; i < linhas.Length; i++)
                    {
                        if (linhas[i].Length < 4) continue;
                        if (TentarSemCache(linhas[i], dono, out t)) { linhas[i] = t; algum = true; }
                        else if (RegistraLinhas) RegistrarAusente(linhas[i]);
                    }
                    if (algum) { r = string.Join("\n", linhas); return true; }
                }
            }
            return false;
        }

        private string TraduzirCorpo(string s, GameObject dono)
        {
            if (Exatas.TryGetValue(s, out string e)) return Genero(e, dono);
            if (Padroes.Count == 0) return null;
            return TentarPadroes(s, dono);
        }

        private string TentarPadroes(string s, GameObject dono)
        {
            foreach (var p in Padroes)
            {
                Match m = p.Re.Match(s);
                if (m.Success) return Aplicar(p, m, dono);
            }
            return null;
        }

        /// Pista de inglês para o registro de ausentes. Nomes de efeito e textos flutuantes são curtos ("stunned"):
        /// além das palavras comuns, conta qualquer palavra terminada em -ed/-ing (raras em português).
        public Regex Pista = EnglishHint;
        /// Registrar no log as linhas que sobraram em inglês numa mensagem de várias linhas (desligado para rótulos de tela).
        public bool RegistraLinhas = true;
        public static readonly Regex PistaCurta = new Regex(@"\b(\w+(ed|ing)|of|by|in|on|stance|tonic|the)\b", RegexOptions.Compiled);

        // Texto já em português (ex.: a mesma mensagem passando de novo pelo registro depois da janela) não é ausência.
        private static readonly Regex JaEmPortugues = new Regex(@"\b(Você|você|sua|seu|não|está|aumentou|caiu|reputação|ção|ões)\b|ção\b|ões\b", RegexOptions.Compiled);

        public void RegistrarAusente(string msg)
        {
            if (!Strings.DebugMisses || Registradas.Count > 2000 || !Pista.IsMatch(msg) || JaEmPortugues.IsMatch(msg) || !Registradas.Add(msg)) return;
            MetricsManager.LogError("String table miss - Lang pt-BR - Context=\"" + Contexto + "\" ID=\"" + msg.Replace("\"", "&quot;").Replace("\n", "\\n") + "\"");
        }
    }
}
