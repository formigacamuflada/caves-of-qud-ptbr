using System;
using System.Collections.Generic;
using System.Text.RegularExpressions;
using HarmonyLib;
using HistoryKit;
using XRL.Language;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Patches Harmony complementares para regras morfológicas e sintáticas do Português Brasileiro
    /// (pluralização nominal, contrações obrigatórias em textos procedurais do HistorySpice e logs).
    /// Todos os patches verificam se ActiveLanguage == "pt-BR" antes de atuar.
    /// </summary>
    public static class PortugueseGrammarHelper
    {
        public static bool IsPortugueseActive =>
            string.Equals(LanguageLoader.ActiveLanguage, "pt-BR", StringComparison.OrdinalIgnoreCase);

        private static readonly Dictionary<string, string> IrregularPlurals = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "mão", "mãos" },
            { "cão", "cães" },
            { "pão", "pães" },
            { "alemão", "alemães" },
            { "charlatão", "charlatães" },
            { "capitão", "capitães" },
            { "guardião", "guardiões" },
            { "cidadão", "cidadãos" },
            { "cristão", "cristãos" },
            { "irmão", "irmãos" },
            { "órfão", "órfãos" },
            { "órgão", "órgãos" },
            { "sótão", "sótãos" },
            { "bênção", "bênçãos" },
            { "grão", "grãos" },
            { "mal", "males" },
            { "cônsul", "cônsules" },
            { "mel", "méis" },
            { "fel", "féis" },
            { "cal", "cais" },
            { "aval", "avais" },
            { "fóssil", "fósseis" },
            { "réptil", "répteis" },
            { "projétil", "projéteis" },
            { "míssil", "mísseis" },
            { "fuzil", "fuzis" },
            { "barril", "barris" },
            { "funil", "funis" },
            { "sangue-puro", "sangues-puros" },
            { "querubim", "querubins" },
            { "nefal", "nefilim" },
            { "galgal", "galgalim" },
            { "snapjaw", "snapjaws" },
            { "lápis", "lápis" },
            { "atlas", "atlas" },
            { "vírus", "vírus" },
            { "oásis", "oásis" },
            { "cais", "cais" },
            { "simples", "simples" }
        };

        // Contrações obrigatórias de preposição + artigo na língua portuguesa
        private static readonly (Regex Pattern, string Replacement)[] MandatoryContractions = new (Regex, string)[]
        {
            (new Regex(@"\bde os\b", RegexOptions.Compiled), "dos"),
            (new Regex(@"\bde as\b", RegexOptions.Compiled), "das"),
            (new Regex(@"\bde o\b", RegexOptions.Compiled), "do"),
            (new Regex(@"\bde a\b", RegexOptions.Compiled), "da"),
            (new Regex(@"\bDe os\b", RegexOptions.Compiled), "Dos"),
            (new Regex(@"\bDe as\b", RegexOptions.Compiled), "Das"),
            (new Regex(@"\bDe o\b", RegexOptions.Compiled), "Do"),
            (new Regex(@"\bDe a\b", RegexOptions.Compiled), "Da"),

            (new Regex(@"\bem os\b", RegexOptions.Compiled), "nos"),
            (new Regex(@"\bem as\b", RegexOptions.Compiled), "nas"),
            (new Regex(@"\bem o\b", RegexOptions.Compiled), "no"),
            (new Regex(@"\bem a\b", RegexOptions.Compiled), "na"),
            (new Regex(@"\bEm os\b", RegexOptions.Compiled), "Nos"),
            (new Regex(@"\bEm as\b", RegexOptions.Compiled), "Nas"),
            (new Regex(@"\bEm o\b", RegexOptions.Compiled), "No"),
            (new Regex(@"\bEm a\b", RegexOptions.Compiled), "Na"),

            (new Regex(@"\bpor os\b", RegexOptions.Compiled), "pelos"),
            (new Regex(@"\bpor as\b", RegexOptions.Compiled), "pelas"),
            (new Regex(@"\bpor o\b", RegexOptions.Compiled), "pelo"),
            (new Regex(@"\bpor a\b", RegexOptions.Compiled), "pela"),
            (new Regex(@"\bPor os\b", RegexOptions.Compiled), "Pelos"),
            (new Regex(@"\bPor as\b", RegexOptions.Compiled), "Pelas"),
            (new Regex(@"\bPor o\b", RegexOptions.Compiled), "Pelo"),
            (new Regex(@"\bPor a\b", RegexOptions.Compiled), "Pela"),

            (new Regex(@"\ba os\b", RegexOptions.Compiled), "aos"),
            (new Regex(@"\ba as\b", RegexOptions.Compiled), "às"),
            (new Regex(@"\ba o\b", RegexOptions.Compiled), "ao"),
            (new Regex(@"\ba a\b", RegexOptions.Compiled), "à"),
            (new Regex(@"\bA os\b", RegexOptions.Compiled), "Aos"),
            (new Regex(@"\bA as\b", RegexOptions.Compiled), "Às"),
            (new Regex(@"\bA o\b", RegexOptions.Compiled), "Ao"),
            (new Regex(@"\bA a\b", RegexOptions.Compiled), "À"),

            // Contrações com artigo neutro ê/ês (Guia de Ophelia Cassiano — Sistema Elu)
            (new Regex(@"\bde ês\b", RegexOptions.Compiled), "des"),
            (new Regex(@"\bde ê\b", RegexOptions.Compiled), "de"),
            (new Regex(@"\bDe ês\b", RegexOptions.Compiled), "Des"),
            (new Regex(@"\bDe ê\b", RegexOptions.Compiled), "De"),

            (new Regex(@"\bem ês\b", RegexOptions.Compiled), "nes"),
            (new Regex(@"\bem ê\b", RegexOptions.Compiled), "ne"),
            (new Regex(@"\bEm ês\b", RegexOptions.Compiled), "Nes"),
            (new Regex(@"\bEm ê\b", RegexOptions.Compiled), "Ne"),

            (new Regex(@"\bpor ês\b", RegexOptions.Compiled), "peles"),
            (new Regex(@"\bpor ê\b", RegexOptions.Compiled), "pele"),
            (new Regex(@"\bPor ês\b", RegexOptions.Compiled), "Peles"),
            (new Regex(@"\bPor ê\b", RegexOptions.Compiled), "Pele"),

            (new Regex(@"\ba ês\b", RegexOptions.Compiled), "aes"),
            (new Regex(@"\ba ê\b", RegexOptions.Compiled), "ae"),
            (new Regex(@"\bA ês\b", RegexOptions.Compiled), "Aes"),
            (new Regex(@"\bA ê\b", RegexOptions.Compiled), "Ae"),

            // Contrações com artigo i/is (conjunto i/ilo/i — sensível a maiúsculas para não afetar algarismo romano "I")
            (new Regex(@"\bde is\b", RegexOptions.Compiled), "dis"),
            (new Regex(@"\bde i\b", RegexOptions.Compiled), "di"),
            (new Regex(@"\bDe is\b", RegexOptions.Compiled), "Dis"),
            (new Regex(@"\bDe i\b", RegexOptions.Compiled), "Di"),

            (new Regex(@"\bem is\b", RegexOptions.Compiled), "nis"),
            (new Regex(@"\bem i\b", RegexOptions.Compiled), "ni"),
            (new Regex(@"\bEm is\b", RegexOptions.Compiled), "Nis"),
            (new Regex(@"\bEm i\b", RegexOptions.Compiled), "Ni"),

            (new Regex(@"\bpor is\b", RegexOptions.Compiled), "pelis"),
            (new Regex(@"\bpor i\b", RegexOptions.Compiled), "peli"),
            (new Regex(@"\bPor is\b", RegexOptions.Compiled), "Pelis"),
            (new Regex(@"\bPor i\b", RegexOptions.Compiled), "Peli"),

            (new Regex(@"\ba is\b", RegexOptions.Compiled), "ais"),
            (new Regex(@"\ba i\b", RegexOptions.Compiled), "ai"),
            (new Regex(@"\bA is\b", RegexOptions.Compiled), "Ais"),
            (new Regex(@"\bA i\b", RegexOptions.Compiled), "Ai"),

            // Contrações de preposição + pronome pessoal (de/em + pronome)
            (new Regex(@"\bem eles\b", RegexOptions.Compiled), "neles"),
            (new Regex(@"\bem elas\b", RegexOptions.Compiled), "nelas"),
            (new Regex(@"\bem elus\b", RegexOptions.Compiled), "nelus"),
            (new Regex(@"\bem ele\b", RegexOptions.Compiled), "nele"),
            (new Regex(@"\bem ela\b", RegexOptions.Compiled), "nela"),
            (new Regex(@"\bem elu\b", RegexOptions.Compiled), "nelu"),
            (new Regex(@"\bem ile\b", RegexOptions.Compiled), "nile"),
            (new Regex(@"\bem ilu\b", RegexOptions.Compiled), "nilu"),
            (new Regex(@"\bem ilo\b", RegexOptions.Compiled), "nilo"),
            (new Regex(@"\bEm eles\b", RegexOptions.Compiled), "Neles"),
            (new Regex(@"\bEm elas\b", RegexOptions.Compiled), "Nelas"),
            (new Regex(@"\bEm elus\b", RegexOptions.Compiled), "Nelus"),
            (new Regex(@"\bEm ele\b", RegexOptions.Compiled), "Nele"),
            (new Regex(@"\bEm ela\b", RegexOptions.Compiled), "Nela"),
            (new Regex(@"\bEm elu\b", RegexOptions.Compiled), "Nelu"),
            (new Regex(@"\bEm ile\b", RegexOptions.Compiled), "Nile"),
            (new Regex(@"\bEm ilu\b", RegexOptions.Compiled), "Nilu"),
            (new Regex(@"\bEm ilo\b", RegexOptions.Compiled), "Nilo"),

            (new Regex(@"\bde elus\b", RegexOptions.Compiled), "delus"),
            (new Regex(@"\bde elu\b", RegexOptions.Compiled), "delu"),
            (new Regex(@"\bde ile\b", RegexOptions.Compiled), "dile"),
            (new Regex(@"\bde ilu\b", RegexOptions.Compiled), "dilu"),
            (new Regex(@"\bde ilo\b", RegexOptions.Compiled), "dilo"),
            (new Regex(@"\bDe elus\b", RegexOptions.Compiled), "Delus"),
            (new Regex(@"\bDe elu\b", RegexOptions.Compiled), "Delu"),
            (new Regex(@"\bDe ile\b", RegexOptions.Compiled), "Dile"),
            (new Regex(@"\bDe ilu\b", RegexOptions.Compiled), "Dilu"),
            (new Regex(@"\bDe ilo\b", RegexOptions.Compiled), "Dilo")
        };

        public static string ApplyContractions(string text)
        {
            if (string.IsNullOrEmpty(text) || text.Length < 4)
            {
                return text;
            }

            string result = PortugueseLairNames.Corrigir(text);
            for (int i = 0; i < MandatoryContractions.Length; i++)
            {
                result = MandatoryContractions[i].Pattern.Replace(result, MandatoryContractions[i].Replacement);
            }
            result = PossessivoDeVoce(result);
            result = ResolverMarcadoresGeneroSoltos(result);
            return CorrigirGeneroLendario(result);
        }

        private static readonly Regex RxGeneroSolto = new Regex(@"\{g:[^}]+\}", RegexOptions.Compiled);

        private static readonly HashSet<string> PistasPluralMasc = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "os", "uns", "dos", "nos", "pelos", "aos", "seus", "meus", "nossos", "estes", "esses", "aqueles",
            "colonos", "aldeões", "guardas", "soldados", "guerreiros", "caçadores", "peregrinos", "convertidos"
        };

        private static readonly HashSet<string> PistasPluralFem = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "as", "umas", "das", "nas", "pelas", "às", "suas", "minhas", "nossas", "estas", "essas", "aquelas",
            "colonas", "aldeãs", "guerreiras", "caçadoras", "peregrinas", "convertidas"
        };

        private static readonly HashSet<string> PistasSingFem = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "a", "uma", "da", "na", "pela", "à", "sua", "minha", "nossa", "esta", "essa", "aquela"
        };

        /// <summary>
        /// Rede de segurança para marcadores {g:...} que vazam fora do DescriptionBuilder
        /// (ex.: DisplayName de blueprint usado direto em história de vila: "os colonos fuzileir{g:o:a:e} issachari").
        /// Infere gênero/número pelas 1–2 palavras anteriores; padrão: masculino singular.
        /// </summary>
        public static string ResolverMarcadoresGeneroSoltos(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf("{g:", StringComparison.Ordinal) < 0)
                return text;

            return RxGeneroSolto.Replace(text, m =>
            {
                GeneroPT g = GeneroPT.Masculino;
                int inicio = m.Index;
                // Recua até o início da palavra que contém {g:...}
                while (inicio > 0 && (char.IsLetter(text[inicio - 1]) || text[inicio - 1] == '-'))
                    inicio--;
                string antes = TranslatorPortuguese.StripFormatting(text.Substring(0, inicio)).TrimEnd();
                if (!string.IsNullOrEmpty(antes))
                {
                    string[] palavras = antes.Split(new[] { ' ', '\t', '\n', '\r' }, StringSplitOptions.RemoveEmptyEntries);
                    int verificar = Math.Min(2, palavras.Length);
                    for (int k = 1; k <= verificar; k++)
                    {
                        string p = palavras[palavras.Length - k].Trim(',', '.', ';', ':', '!', '?', '"', '\'', '(', ')');
                        if (PistasPluralFem.Contains(p)) { g = GeneroPT.PluralFeminino; break; }
                        if (PistasPluralMasc.Contains(p)) { g = GeneroPT.PluralMasculino; break; }
                        if (PistasSingFem.Contains(p)) { g = GeneroPT.Feminino; break; }
                    }
                }
                return TabelaDePadroes.GeneroPorTipo(m.Value, g);
            });
        }

        private static readonly Regex RxLendario = new Regex(
            @"(?<=(?:^|,\s*|\|\s*))(\{\{[^|{}]+\|)?([\p{L}\-']+(?:\s+[\p{L}\-']+)?)(\}\})?\s+(lendário|renomado)\b",
            RegexOptions.IgnoreCase | RegexOptions.Compiled);

        private static readonly HashSet<string> NaoSubstantivoAntesLendario = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "o", "a", "os", "as", "um", "uma", "uns", "umas", "de", "do", "da", "dos", "das",
            "em", "no", "na", "nos", "nas", "por", "pelo", "pela", "ao", "à", "aos", "às",
            "e", "ou", "com", "sem", "como", "que", "seu", "sua", "meu", "minha", "este", "esta", "esse", "essa"
        };

        /// <summary>
        /// Concorda títulos gerados por Naming.xml ("=creatureType= lendário" / "=creatureType= renomado")
        /// com o gênero gramatical do substantivo da espécie ("salamandra lendário" → "salamandra lendária",
        /// "aranha gigante lendário" → "aranha gigante lendária"), inclusive em saves já existentes.
        /// </summary>
        public static string CorrigirGeneroLendario(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            if (text.IndexOf("lendário", StringComparison.OrdinalIgnoreCase) < 0 &&
                text.IndexOf("renomado", StringComparison.OrdinalIgnoreCase) < 0)
                return text;

            return RxLendario.Replace(text, m =>
            {
                string abreCor = m.Groups[1].Value;
                string especie = m.Groups[2].Value;
                string fechaCor = m.Groups[3].Value;
                string adj = m.Groups[4].Value;
                string primeira = especie.Split(' ')[0];
                if (NaoSubstantivoAntesLendario.Contains(primeira))
                    return m.Value;

                TranslatorPortuguese.ResolveGenderAndNumber(null, primeira, out bool fem, out bool plural);
                if (!fem && !plural)
                    return m.Value;

                string baseAdj = adj.Substring(0, adj.Length - 1); // "lendári" ou "renomad"
                string sufixo = fem ? (plural ? "as" : "a") : "os";
                return abreCor + especie + fechaCor + " " + baseAdj + sufixo;
            });
        }

        // "nos espinhos de você" → "nos seus espinhos"; "do feixe de laser de você" → "do seu feixe de laser".
        // Nasce de textos "... de =object.the.name=" quando o dono é o jogador. O artigo (simples ou contraído) diz
        // gênero e número; a coisa possuída tem 1 palavra ou "palavra de palavra".
        // Palavras que não fazem parte do nome da coisa possuída (artigos, preposições): "a armadura do escudo de você"
        // vira "a armadura do seu escudo", não "a sua armadura do escudo".
        private const string Parada = "(?:de|do|da|dos|das|em|no|na|nos|nas|com|por|pelo|pela|para|e|ou|o|a|os|as|um|uma|que|se)";

        // Palavra simples ou colorida ("{{w|bronze}}", "{{W|{{W|sappy}} snapjaw}}" não: só um nível de cor).
        private const string Palavra = @"(?:\{\{[^|{}]+\|[^{}]+\}\}|[\p{L}\-]+)";

        private static readonly Regex DeVoce = new Regex(
            @"\b(o|a|os|as|do|da|dos|das|no|na|nos|nas|ao|à|aos|às|pelo|pela|pelos|pelas|O|A|Os|As|Do|Da|No|Na) " +
            @"((?!" + Parada + @"\b)" + Palavra + @"(?: (?!" + Parada + @"\b)" + Palavra + @"){0,3}(?: de " + Palavra + @")?) de você\b",
            RegexOptions.Compiled);

        public static string PossessivoDeVoce(string text)
        {
            if (string.IsNullOrEmpty(text) || text.IndexOf("de você", StringComparison.Ordinal) < 0) return text;
            return DeVoce.Replace(text, m =>
            {
                string art = m.Groups[1].Value;
                string a = art.ToLowerInvariant();
                bool plural = a.EndsWith("s");
                string nucleo = plural ? a.Substring(0, a.Length - 1) : a;
                bool fem = nucleo.EndsWith("a") || nucleo.EndsWith("à");
                string poss = fem ? (plural ? "suas" : "sua") : (plural ? "seus" : "seu");
                return art + " " + poss + " " + m.Groups[2].Value;
            });
        }

        public static string PluralizePortuguese(string word)
        {
            if (string.IsNullOrEmpty(word))
            {
                return word;
            }

            // Preservar tags de cor externas ex: {{W|espada}} -> {{W|espadas}}
            if (word.StartsWith("{{") && word.EndsWith("}}"))
            {
                int pipe = word.IndexOf('|');
                if (pipe > 2 && pipe < word.Length - 2)
                {
                    string prefix = word.Substring(0, pipe + 1);
                    string inner = word.Substring(pipe + 1, word.Length - pipe - 3);
                    if (!inner.Contains("{{"))
                    {
                        return prefix + PluralizePortuguese(inner) + "}}";
                    }
                }
            }

            // Se for sintagma nominal com preposição ("espada de bronze", "lavrador de vinha-d'água"), pluralizar só o núcleo antes de " de/do/da "
            string[] prepSplits = new string[] { " de ", " do ", " da ", " dos ", " das ", " com ", " sem " };
            for (int i = 0; i < prepSplits.Length; i++)
            {
                int idx = word.IndexOf(prepSplits[i], StringComparison.OrdinalIgnoreCase);
                if (idx > 0)
                {
                    string head = word.Substring(0, idx);
                    string tail = word.Substring(idx);
                    return PluralizePortuguesePhrase(head) + tail;
                }
            }

            return PluralizePortuguesePhrase(word);
        }

        private static string PluralizePortuguesePhrase(string phrase)
        {
            if (IrregularPlurals.TryGetValue(phrase, out string irregularPhrase))
            {
                return MatchInitialCase(phrase, irregularPhrase);
            }

            if (phrase.Contains(" "))
            {
                string[] parts = phrase.Split(' ');
                for (int i = 0; i < parts.Length; i++)
                {
                    parts[i] = PluralizeSingleWord(parts[i]);
                }
                return string.Join(" ", parts);
            }

            return PluralizeSingleWord(phrase);
        }

        private static string PluralizeSingleWord(string w)
        {
            if (string.IsNullOrEmpty(w) || w.Length <= 1)
            {
                return w;
            }

            if (w.IndexOf("{g:", StringComparison.Ordinal) >= 0)
            {
                return TabelaDePadroes.GeneroPorTipo(w, GeneroPT.PluralMasculino);
            }

            if (IrregularPlurals.TryGetValue(w, out string irr))
            {
                return MatchInitialCase(w, irr);
            }

            string lower = w.ToLowerInvariant();

            if (lower.EndsWith("ão"))
            {
                return w.Substring(0, w.Length - 2) + "ões";
            }
            if (lower.EndsWith("r") || lower.EndsWith("z"))
            {
                return w + "es";
            }
            if (lower.EndsWith("m"))
            {
                return w.Substring(0, w.Length - 1) + "ns";
            }
            if (lower.EndsWith("l") && lower.Length >= 3)
            {
                // Plural de -al/-el/-il/-ol/-ul. Paroxítonas já têm acento antes do final (nível, fácil, móvel).
                string stem = w.Substring(0, w.Length - 2);
                bool paroxytone = stem.IndexOfAny("áéíóúâêôãõ".ToCharArray()) >= 0;
                char v = lower[lower.Length - 2];
                switch (v)
                {
                    case 'a': return stem + "ais";                              // animal → animais
                    case 'u': return stem + "uis";                              // azul → azuis
                    case 'e': return stem + (paroxytone ? "eis" : "éis");       // nível → níveis; papel → papéis
                    case 'o': return stem + (paroxytone ? "ois" : "óis");       // farol → faróis
                    case 'i': return paroxytone ? stem + "eis" : stem + "is";   // fácil → fáceis; funil → funis
                }
            }
            if (lower.EndsWith("ês"))
            {
                return w.Substring(0, w.Length - 2) + "eses";
            }
            if (lower.EndsWith("s") || lower.EndsWith("x"))
            {
                return w;
            }

            return w + "s";
        }

        private static string MatchInitialCase(string source, string target)
        {
            if (string.IsNullOrEmpty(source) || string.IsNullOrEmpty(target))
            {
                return target;
            }
            if (char.IsUpper(source[0]))
            {
                return char.ToUpperInvariant(target[0]) + target.Substring(1);
            }
            return target;
        }
    }

    [HarmonyPatch(typeof(Grammar), nameof(Grammar.Pluralize))]
    public static class GrammarPluralizePatch
    {
        public static bool Prefix(string word, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive)
            {
                return true;
            }

            __result = PortugueseGrammarHelper.PluralizePortuguese(word);
            return false;
        }
    }

    [HarmonyPatch(
        typeof(HistoricStringExpander),
        nameof(HistoricStringExpander.ExpandString),
        new Type[]
        {
            typeof(string),
            typeof(HistoricEntitySnapshot),
            typeof(History),
            typeof(Dictionary<string, string>),
            typeof(Random)
        })]
    public static class HistoricStringExpanderContractionPatch
    {
        public static void Postfix(ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
            {
                return;
            }

            __result = PortugueseGrammarHelper.ApplyContractions(__result);
        }
    }

    /// <summary>
    /// Reconhece artigos, preposições e conjunções portuguesas em Grammar.IsLowerCapWord
    /// para que Grammar.MakeTitleCase / =|title= não capitalizem "De", "E", "Em", "Com", "Sobre", etc.
    /// (ex.: "Mingau sobre Goma e Fagulhas de Luz").
    /// </summary>
    [HarmonyPatch(typeof(Grammar), nameof(Grammar.IsLowerCapWord))]
    public static class GrammarIsLowerCapWordPatch
    {
        private static readonly HashSet<string> PortugueseMinorWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "o", "a", "os", "as", "um", "uma", "uns", "umas", "ê", "ês", "ume", "umes",
            "de", "do", "da", "dos", "das",
            "em", "no", "na", "nos", "nas",
            "por", "pelo", "pela", "pelos", "pelas",
            "para", "com", "sem", "sob", "sobre",
            "ao", "à", "aos", "às",
            "até", "entre", "ante", "após", "desde", "contra", "perante",
            "e", "ou", "nem", "mas", "que", "se", "como"
        };

        public static void Postfix(string Word, ref bool __result)
        {
            if (__result || !PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(Word))
                return;

            if (PortugueseMinorWords.Contains(Word))
                __result = true;
        }
    }

    /// <summary>
    /// Grammar.InitialCap capitaliza todos os segmentos após hífen com Length &gt; 1
    /// ("Áugures-Dos-Ventos", "Cana-De-Acolá"). Mantém preposições/artigos internos em minúsculas
    /// ("Áugures-dos-Ventos", "Cana-de-Acolá").
    /// </summary>
    [HarmonyPatch(typeof(Grammar), nameof(Grammar.InitialCap))]
    public static class GrammarInitialCapHyphenPatch
    {
        private static readonly HashSet<string> PortugueseHyphenMinorWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "o", "a", "os", "as", "de", "do", "da", "dos", "das",
            "em", "no", "na", "nos", "nas", "por", "pelo", "pela", "pelos", "pelas",
            "para", "com", "sem", "sob", "sobre", "ao", "à", "aos", "às", "e", "ou"
        };

        public static void Postfix(ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
                return;
            if (__result.IndexOf('-') < 0)
                return;

            string[] parts = __result.Split('-');
            if (parts.Length < 3)
                return;

            bool changed = false;
            for (int i = 1; i < parts.Length - 1; i++)
            {
                if (parts[i].Length > 0 && PortugueseHyphenMinorWords.Contains(parts[i]))
                {
                    string lower = parts[i].ToLowerInvariant();
                    if (!string.Equals(parts[i], lower, StringComparison.Ordinal))
                    {
                        parts[i] = lower;
                        changed = true;
                    }
                }
            }
            if (changed)
                __result = string.Join("-", parts);
        }
    }

    /// <summary>
    /// Impede que títulos procedurais de livros (Markov: Grammar.RemoveBadTitleEndingWords / StartingWords)
    /// terminem com artigos/preposições/conjunções soltas ("... o Livre os") ou comecem com clíticos ("Se Identificou...").
    /// </summary>
    [HarmonyPatch(typeof(Grammar), nameof(Grammar.IsSupportingWord))]
    public static class GrammarIsSupportingWordPatch
    {
        private static readonly HashSet<string> PortugueseEndingStopWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "o", "a", "os", "as", "um", "uma", "uns", "umas", "ê", "ês", "ume", "umes",
            "de", "do", "da", "dos", "das", "em", "no", "na", "nos", "nas",
            "por", "pelo", "pela", "pelos", "pelas", "para", "com", "sem", "sob", "sobre",
            "ao", "à", "aos", "às", "até", "entre", "ante", "após", "desde", "contra", "perante",
            "e", "ou", "nem", "mas", "porém", "contudo", "todavia", "pois", "porque", "que", "se", "como",
            "quando", "onde", "cujo", "cuja", "cujos", "cujas", "qual", "quais",
            "seu", "sua", "seus", "suas", "meu", "minha", "meus", "minhas", "nosso", "nossa", "nossos", "nossas",
            "este", "esta", "estes", "estas", "esse", "essa", "esses", "essas", "aquele", "aquela", "aqueles", "aquelas",
            "lhe", "lhes", "me", "te", "vos", "não", "já", "mais", "muito", "tão", "ainda", "apenas", "só", "então"
        };

        public static void Postfix(string Word, ref bool __result)
        {
            if (__result || !PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(Word))
                return;

            if (PortugueseEndingStopWords.Contains(Word))
                __result = true;
        }
    }

    [HarmonyPatch(typeof(Grammar), nameof(Grammar.IsBadTitleStartingWord))]
    public static class GrammarIsBadTitleStartingWordPatch
    {
        private static readonly HashSet<string> PortugueseBadStartWords = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "se", "lhe", "lhes", "me", "te", "vos",
            "e", "ou", "nem", "mas", "porém", "contudo", "todavia", "pois", "porque", "que",
            "cujo", "cuja", "cujos", "cujas", "então",
            "de", "do", "da", "dos", "das", "por", "pelo", "pela", "pelos", "pelas", "ao", "à", "aos", "às"
        };

        public static void Postfix(string Word, ref bool __result)
        {
            if (__result || !PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(Word))
                return;

            if (PortugueseBadStartWords.Contains(Word))
                __result = true;
        }
    }

    [HarmonyPatch(typeof(Grammar), nameof(Grammar.MakeTitleCaseWithArticle))]
    public static class GrammarMakeTitleCaseWithArticlePatch
    {
        private static readonly string[] LeadingArticles =
            { "o ", "a ", "os ", "as ", "um ", "uma ", "uns ", "umas ", "ê ", "ês ", "ume ", "umes " };

        public static void Postfix(string phrase, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(phrase) || string.IsNullOrEmpty(__result))
                return;

            for (int i = 0; i < LeadingArticles.Length; i++)
            {
                if (phrase.StartsWith(LeadingArticles[i], StringComparison.OrdinalIgnoreCase))
                {
                    if (__result.Length > 0 && char.IsUpper(__result[0]))
                        __result = char.ToLower(__result[0]) + __result.Substring(1);
                    return;
                }
            }
        }
    }

#pragma warning disable CS0618 // Métodos marcados obsoletos em Grammar, mas ainda chamados por PostProcessors (=|initLowerIfArticle= / =|lowerArticles=)
    /// <summary>
    /// Faz =|initLowerIfArticle= reconhecer artigos portugueses ("Uma ", "Um ", "O ", "A ", "Os ", "As ", "Algumas "...),
    /// corrigindo notas do Diário como "de Uma caravana de dromad" -> "de uma caravana de dromad".
    /// </summary>
    [HarmonyPatch(typeof(Grammar), nameof(Grammar.InitLowerIfArticle))]
    public static class GrammarInitLowerIfArticlePatch
    {
        private static readonly string[] PortugueseArticles =
        {
            "O ", "A ", "Os ", "As ", "Um ", "Uma ", "Uns ", "Umas ",
            "Algum ", "Alguma ", "Alguns ", "Algumas ",
            "Ê ", "Ês ", "Ume ", "Umes "
        };

        public static void Postfix(string Word, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
                return;

            for (int i = 0; i < PortugueseArticles.Length; i++)
            {
                if (ConsoleLib.Console.ColorUtility.BeginsWithExceptFormatting(__result, PortugueseArticles[i]))
                {
                    __result = Grammar.InitLower(__result);
                    return;
                }
            }
        }
    }

    [HarmonyPatch(typeof(Grammar), nameof(Grammar.LowerArticles))]
    public static class GrammarLowerArticlesPatch
    {
        private static readonly Regex PtArticlesRe = new Regex(
            @"\b(O|A|Os|As|Um|Uma|Uns|Umas|Algum|Alguma|Alguns|Algumas)(?=\s)",
            RegexOptions.Compiled);

        public static void Postfix(ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
                return;

            __result = PtArticlesRe.Replace(__result, m => m.Value.ToLowerInvariant());
        }
    }
#pragma warning restore CS0618
}
