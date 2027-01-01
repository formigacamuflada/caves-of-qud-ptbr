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

        private static readonly Regex DanoDeFonteRegex = new Regex(
            @"^(.+?) (takes?) (no|\d+) damage from (.+)$",
            RegexOptions.Compiled);

        // Todas as 25 fontes "from %t ..." de TakeDamage no código do jogo: (substantivo PT, "de+art", "de+poss").
        private static readonly Dictionary<string, (string Nome, string DeArt, string DeSeu)> FontesDeDano =
            new Dictionary<string, (string, string, string)>(StringComparer.OrdinalIgnoreCase)
            {
                { "adrenal stress!", ("estresse adrenal!", "do", "do seu") },
                { "attack.", ("ataque.", "do", "do seu") },
                { "charge!", ("investida!", "da", "da sua") },
                { "cryokinesis!", ("criocinese!", "da", "da sua") },
                { "damage reflection!", ("reflexão de dano!", "da", "da sua") },
                { "digestive enzymes!", ("enzimas digestivas!", "das", "das suas") },
                { "electrical discharge!", ("descarga elétrica!", "da", "da sua") },
                { "explosion!", ("explosão!", "da", "da sua") },
                { "failed assault on the structure of spacetime.", ("investida fracassada contra a estrutura do espaço-tempo.", "da", "da sua") },
                { "flames!", ("chamas!", "das", "das suas") },
                { "flaming weapon!", ("arma flamejante!", "da", "da sua") },
                { "freeze!", ("congelamento!", "do", "do seu") },
                { "freezing effect!", ("efeito congelante!", "do", "do seu") },
                { "freezing weapon!", ("arma congelante!", "da", "da sua") },
                { "impalement.", ("empalamento.", "do", "do seu") },
                { "passage!", ("passagem!", "da", "da sua") },
                { "projectile.", ("projétil.", "do", "do seu") },
                { "pummeling!", ("espancamento!", "do", "do seu") },
                { "pyrokinesis!", ("pirocinese!", "da", "da sua") },
                { "scalding steam!", ("vapor escaldante!", "do", "do seu") },
                { "spores!", ("esporos!", "dos", "dos seus") },
                { "stunning force!", ("força atordoante!", "da", "da sua") },
                { "thorns.", ("espinhos.", "dos", "dos seus") },
                { "tiny spines!", ("espinhos diminutos!", "dos", "dos seus") },
                { "{{g|poison}}!", ("{{g|veneno}}!", "do", "do seu") },
            };

        private static readonly Regex SlammedWallsRegex = new Regex(
            @"^being slammed into (a wall|.+? walls) by (.+?) charge!$",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        internal static bool TentarTraduzirDanoDeFonte(string s, out string traduzida)
        {
            traduzida = null;
            if (string.IsNullOrEmpty(s) || s.IndexOf(" damage from ", StringComparison.Ordinal) < 0)
                return false;

            var m = DanoDeFonteRegex.Match(s);
            if (!m.Success) return false;

            string sujRaw = m.Groups[1].Value;
            string verbEn = m.Groups[2].Value;
            string qtd = m.Groups[3].Value;
            string fonteRaw = m.Groups[4].Value;

            string complemento = null;
            var ms = SlammedWallsRegex.Match(fonteRaw);
            if (ms.Success)
            {
                string alvo = ms.Groups[1].Value;
                string paredes = string.Equals(alvo, "a wall", StringComparison.OrdinalIgnoreCase)
                    ? "uma parede"
                    : alvo.Substring(0, alvo.Length - " walls".Length) + " paredes";
                string autor = ms.Groups[2].Value.Trim();
                if (string.Equals(autor, "your", StringComparison.OrdinalIgnoreCase))
                {
                    complemento = "por bater contra " + paredes + " com sua investida!";
                }
                else
                {
                    if (autor.EndsWith("'s", StringComparison.Ordinal))
                        autor = autor.Substring(0, autor.Length - 2);
                    else if (autor.EndsWith("'", StringComparison.Ordinal))
                        autor = autor.Substring(0, autor.Length - 1);
                    complemento = "por bater contra " + paredes + " com a investida de " + autor + "!";
                }
            }
            else if (string.Equals(fonteRaw, "being crushed under the weight of a thousand suns.", StringComparison.OrdinalIgnoreCase))
            {
                complemento = "por esmagamento sob o peso de mil sóis.";
            }
            else if (FontesDeDano.TryGetValue(fonteRaw, out var bare))
            {
                complemento = bare.DeArt + " " + bare.Nome;
            }
            else if (fonteRaw.StartsWith("your ", StringComparison.OrdinalIgnoreCase) &&
                     FontesDeDano.TryGetValue(fonteRaw.Substring(5), out var seu))
            {
                complemento = seu.DeSeu + " " + seu.Nome;
            }
            else if (!fonteRaw.StartsWith("being ", StringComparison.OrdinalIgnoreCase))
            {
                int idx = fonteRaw.IndexOf("'s ", StringComparison.Ordinal);
                int sepLen = 3;
                if (idx < 0)
                {
                    idx = fonteRaw.IndexOf("' ", StringComparison.Ordinal);
                    sepLen = 2;
                }
                if (idx > 0 && FontesDeDano.TryGetValue(fonteRaw.Substring(idx + sepLen), out var deAlguem))
                {
                    string dono = fonteRaw.Substring(0, idx);
                    string nomeSemPont = deAlguem.Nome;
                    char pont = nomeSemPont[nomeSemPont.Length - 1];
                    string corpo = (pont == '!' || pont == '.') ? nomeSemPont.Substring(0, nomeSemPont.Length - 1) : nomeSemPont;
                    string fim = (pont == '!' || pont == '.') ? pont.ToString() : "";
                    complemento = deAlguem.DeArt + " " + corpo + " de " + dono + fim;
                }
            }

            if (complemento == null) return false;

            bool ehVoce = string.Equals(sujRaw, "You", StringComparison.OrdinalIgnoreCase) ||
                          string.Equals(sujRaw, "Você", StringComparison.OrdinalIgnoreCase);
            string sujeito = ehVoce ? "Você" : sujRaw;
            bool plural = !ehVoce && string.Equals(verbEn, "take", StringComparison.OrdinalIgnoreCase);

            if (string.Equals(qtd, "no", StringComparison.OrdinalIgnoreCase))
            {
                traduzida = sujeito + (plural ? " não sofrem dano " : " não sofre dano ") + complemento;
            }
            else
            {
                traduzida = sujeito + (plural ? " sofrem " : " sofre ") + qtd + " de dano " + complemento;
            }
            return true;
        }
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
                // "*'s " também casa possessivos ingleses de nomes terminados em 's' ("Suculentas' armor!")
                if (c == '\'' && i > 0 && id[i - 1] == '*' && i + 1 < id.Length && id[i + 1] == 's' &&
                    (i + 2 == id.Length || !char.IsLetter(id[i + 2])))
                {
                    sb.Append("(?:'s|')");
                    fixo += 2;
                    i += 2;
                    continue;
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
                string trimmed = c.Trim();
                var t = ContextStrings?.Invoke(null, new object[] { "Termo" }) as IDictionary<string, string>;
                if (t != null && !ReferenceEquals(t, FonteTermos)) { FonteTermos = t; Termos = t; }
                if (Termos != null && Termos.TryGetValue(trimmed, out string pt) && !string.IsNullOrEmpty(pt)) return pt;
                if (XRL.MutationFactory.TryGetMutationEntry(trimmed, out var mut) && mut != null)
                {
                    string dn = mut.GetDisplayName();
                    if (!string.IsNullOrEmpty(dn)) return dn;
                }
            }
            catch (Exception) { }
            return c;
        }

        private static readonly Regex VerboPT = new Regex(@"\{v:([^}]+)\}", RegexOptions.Compiled);

        private static readonly HashSet<string> DeterminantesPlurais = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "os", "as", "uns", "umas", "seus", "suas", "meus", "minhas", "nossos", "nossas",
            "estes", "estas", "esses", "essas", "aqueles", "aquelas", "ambos", "ambas",
            "todos", "todas", "vários", "várias", "alguns", "algumas", "dois", "duas",
            "eles", "elas", "elus", "iles", "ilos"
        };

        private static bool EhSujeitoPlural(string s)
        {
            if (string.IsNullOrEmpty(s)) return false;
            string limpo = ConsoleLib.Console.ColorUtility.StripFormatting(s)?.Trim();
            if (string.IsNullOrEmpty(limpo)) return false;
            int esp = limpo.IndexOf(' ');
            string primeira = esp > 0 ? limpo.Substring(0, esp) : limpo;
            return DeterminantesPlurais.Contains(primeira);
        }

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
                // verbo: forma "base" (1ª das formas) = plural ou "you";
                // modais invariáveis (formas.Length == 1, ex.: "cannot", "can't") checam o sujeito capturado.
                string baseForm = tipo.Substring(2);
                var formas = Formas(baseForm);
                bool formaBase = string.Equals(val, formas[0], StringComparison.OrdinalIgnoreCase) || val == "am";
                if (anterior != null && EhVoce(anterior)) voce = true;
                else if (formas.Length > 1)
                {
                    if (formaBase) plural = true;
                }
                else if (EhSujeitoPlural(anterior))
                {
                    plural = true;
                }
            }
            string r = p.Valor;
            for (int k = capturas.Count; k >= 1; k--)
            {
                string c = capturas[k - 1];
                if (EhVoce(c)) c = c.Trim() == "You" || c.Trim() == "Você" ? "Você" : "você";
                else if (c.StartsWith("Your ", StringComparison.Ordinal) || c.StartsWith("your ", StringComparison.Ordinal))
                {
                    string resto = c.Substring(5);
                    TranslatorPortuguese.ResolveGenderAndNumber(null, resto, out bool fem, out bool pl);
                    string pos = fem ? (pl ? "suas " : "sua ") : (pl ? "seus " : "seu ");
                    if (c[0] == 'Y') pos = PortugueseGender.Capitalize(pos);
                    c = pos + Termo(resto);
                }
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

        // "a {{r|bloody tortoise's}} armor" / "{{Y|...Suculentas'}} armor": o possessivo inglês fica dentro da cor;
        // passa para fora ("...}}'s" / "...}}'") para os padrões "*'s armor" casarem.
        private static readonly Regex PossDentroDaCor = new Regex(@"('s|')((?:\}\})+)(?=[\s.,!?:;]|$)", RegexOptions.Compiled);

        private bool TentarSemCache(string msg, GameObject dono, out string r)
        {
            r = msg;
            if (msg.IndexOf("'s}}", StringComparison.Ordinal) >= 0 || msg.IndexOf("'}}", StringComparison.Ordinal) >= 0)
                msg = PossDentroDaCor.Replace(msg, "$2$1");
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
            if (Contexto == PortugueseFixedMessages.Contexto)
            {
                const string sepAutoEquip = " You can't auto-equip ";
                int idxAe = s.IndexOf(sepAutoEquip, StringComparison.Ordinal);
                if (idxAe > 0)
                {
                    string parte1 = s.Substring(0, idxAe);
                    string parte2 = s.Substring(idxAe + 1);
                    string t1 = TraduzirCorpo(parte1, dono) ?? parte1;
                    string t2 = TraduzirCorpo(parte2, dono) ?? parte2;
                    if (t1 != parte1 || t2 != parte2)
                        return t1 + " " + t2;
                }
                if (PortugueseBodyParts.TentarTraduzirBrotamento(s, out string brot)) return brot;
                if (PortugueseFixedMessages.TentarTraduzirDanoDeFonte(s, out string dano)) return dano;
            }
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
