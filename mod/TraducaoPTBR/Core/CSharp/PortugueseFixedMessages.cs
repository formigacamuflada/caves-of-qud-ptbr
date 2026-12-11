using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using HarmonyLib;
using XRL.Language;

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

        private static readonly MethodInfo ContextStrings =
            AccessTools.Method(AccessTools.TypeByName("XRL.Language.StringsLoader"), "ContextStrings");

        private sealed class Padrao
        {
            public Regex Re;
            public string Valor;
            public int Fixo;
            public List<string> Ordem;   // "*" ou "v" na ordem dos grupos
        }

        private static object Fonte;
        private static int Qtd = -1;
        private static List<Padrao> Padroes;
        private static Dictionary<string, string> Exatas;
        private static readonly HashSet<string> Registradas = new HashSet<string>();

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

        private static void Carregar()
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
                catch (Exception ex) { MetricsManager.LogError("TraducaoPTBR Mensagem Fixa inválida: " + kv.Key + " — " + ex.Message); }
            }
            Padroes.Sort((a, b) => b.Fixo.CompareTo(a.Fixo));
            Fonte = t;
            Qtd = t.Count;
        }

        private static bool EhVoce(string s)
        {
            string x = s?.Trim();
            return x == "You" || x == "you" || x == "Você" || x == "você";
        }

        private static readonly Regex VerboPT = new Regex(@"\{v:([^}]+)\}", RegexOptions.Compiled);

        private static string Aplicar(Padrao p, Match m)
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
                r = r.Replace("{" + k + "}", c);
            }
            r = VerboPT.Replace(r, mv => voce ? mv.Groups[1].Value : PortugueseVerbs.Conjugate(mv.Groups[1].Value, plural));
            return r;
        }

        public static string Traduzir(string msg)
        {
            if (string.IsNullOrEmpty(msg) || msg.Length < 4) return msg;
            try
            {
                Carregar();
                string cor = null, corpo = msg;
                Match w = Wrapper.Match(msg);
                if (w.Success) { cor = w.Groups[1].Value; corpo = w.Groups[2].Value; }
                string r = TraduzirCorpo(corpo);
                if (r != null) return cor != null ? "{{" + cor + "|" + r + "}}" : r;
                if (cor != null && (r = TraduzirCorpo(msg)) != null) return r;
                RegistrarAusente(msg);
                return msg;
            }
            catch (Exception ex)
            {
                MetricsManager.LogException("TraducaoPTBR Mensagem Fixa", ex);
                return msg;
            }
        }

        private static string TraduzirCorpo(string s)
        {
            if (Exatas.TryGetValue(s, out string e)) return e;
            if (Padroes.Count == 0) return null;
            return TentarPadroes(s);
        }

        private static string TentarPadroes(string s)
        {
            foreach (var p in Padroes)
            {
                Match m = p.Re.Match(s);
                if (m.Success) return Aplicar(p, m);
            }
            return null;
        }

        private static void RegistrarAusente(string msg)
        {
            if (!Strings.DebugMisses || Registradas.Count > 2000 || !EnglishHint.IsMatch(msg) || !Registradas.Add(msg)) return;
            MetricsManager.LogError("String table miss - Lang pt-BR - Context=\"" + Contexto + "\" ID=\"" + msg.Replace("\"", "&quot;").Replace("\n", "\\n") + "\"");
        }
    }
}
