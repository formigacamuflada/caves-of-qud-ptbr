using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using XRL.Language;
using XRL.World;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Provedor oficial de idioma Português (Brasil) para o framework XRL.Language do Caves of Qud.
    /// Carregado automaticamente por XRL.Language.LanguageLoader quando ActiveLanguage == "pt-BR".
    /// </summary>
    [LanguageProvider("pt-BR")]
    public class TranslatorPortuguese : TranslatorBase
    {
        /// Nomes de objetos com adjetivo depois do nome e concordância (PortugueseDescriptionBuilder.cs).
        public override XRL.World.DescriptionBuilder CreateDescriptionBuilder(int Cutoff = int.MaxValue, bool BaseOnly = false)
        {
            return new PortugueseDescriptionBuilder(int.MaxValue, BaseOnly);
        }

        private static readonly CultureInfo PtBrCulture = CultureInfo.GetCultureInfo("pt-BR");
        private static readonly StringComparer PtBrComparer = StringComparer.Create(PtBrCulture, ignoreCase: false);
        private static readonly StringComparer PtBrComparerIgnoreCase = StringComparer.Create(PtBrCulture, ignoreCase: true);

        private static readonly Regex ColorTagStripRegex = new Regex(@"\{\{[^|{}]+\|([^{}]*)\}\}", RegexOptions.Compiled);

        private static readonly string[] LeadingArticles = new string[]
        {
            "umas ", "uns ", "umes ", "umis ", "uma ", "um ", "ume ", "umi ",
            "as ", "os ", "ês ", "les ", "a ", "o ", "ê ", "le ",
            "some ", "the ", "an ", "a "
        };

        // Substantivos masculinos terminados em '-a' comuns no vocabulário de Qud
        private static readonly HashSet<string> MasculineEndingInA = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "mapa", "planeta", "fantasma", "plasma", "cisma", "sistema", "problema",
            "dilema", "prisma", "diagrama", "holograma", "dia", "sofá", "dracma",
            "monarca", "patriarca", "profeta", "eremita", "nômade", "guarda",
            "cometa", "idioma", "sintoma", "aroma", "axioma", "genoma", "bioma",
            "estrategista", "artífice", "sacerdote", "chá", "maná", "talismã", "nada"
        };

        // Substantivos femininos não terminados em '-a' frequentes
        private static readonly HashSet<string> FeminineExceptions = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "mão", "mãos", "flor", "flores", "árvore", "árvores", "semente", "sementes",
            "raiz", "raízes", "noite", "noites", "luz", "luzes", "voz", "vozes",
            "cruz", "cruzes", "paz", "vez", "vezes", "cor", "cores", "dor", "dores",
            "arte", "artes", "parte", "partes", "morte", "mortes", "sorte", "ponte",
            "pontes", "fonte", "fontes", "mente", "mentes", "serpente", "serpentes",
            "chave", "chaves", "nave", "naves", "ave", "aves", "febre", "pele", "peles",
            "carne", "carnes", "torre", "torres", "parede", "paredes", "rede", "redes",
            "sede", "nuvem", "nuvens", "ordem", "ordens", "origem", "origens",
            "viagem", "viagens", "imagem", "imagens", "miragem", "miragens",
            "ferrugem", "folhagem", "plumagem", "armadura", "adaga",
            "fronde", "frondes", "robomão", "robomãos",
            "gente", "hoste", "hostes", "progênie", "estirpe", "prole", "corte", "cortes", "falange", "falanges"
        };

        public override CultureInfo GetCultureInfo() => PtBrCulture;

        public override StringComparer GetStringComparer() => PtBrComparer;

        public override StringComparer GetStringComparerIgnoreCase() => PtBrComparerIgnoreCase;

        public override string MakeAndList(IReadOnlyList<string> List, MakeAndListParams Params)
        {
            return JoinPortugueseList(List, "e");
        }

        public override string MakeOrList(IReadOnlyList<string> List, MakeOrListParams Params)
        {
            return JoinPortugueseList(List, "ou");
        }

        private static string JoinPortugueseList(IReadOnlyList<string> list, string conjunction)
        {
            if (list == null || list.Count == 0)
            {
                return string.Empty;
            }
            if (list.Count == 1)
            {
                return list[0];
            }
            if (list.Count == 2)
            {
                return list[0] + " " + conjunction + " " + list[1];
            }

            var sb = new StringBuilder();
            for (int i = 0; i < list.Count - 1; i++)
            {
                if (i > 0)
                {
                    sb.Append(", ");
                }
                sb.Append(list[i]);
            }
            sb.Append(' ').Append(conjunction).Append(' ').Append(list[list.Count - 1]);
            return sb.ToString();
        }

        public override void ExtractArticle(ref string Name, out string Article)
        {
            Article = null;
            if (string.IsNullOrEmpty(Name))
            {
                return;
            }

            for (int i = 0; i < LeadingArticles.Length; i++)
            {
                string candidate = LeadingArticles[i];
                if (Name.Length > candidate.Length && Name.StartsWith(candidate, StringComparison.OrdinalIgnoreCase))
                {
                    Article = Name.Substring(0, candidate.Length - 1);
                    Name = Name.Substring(candidate.Length);
                    return;
                }
            }
        }

        [ThreadStatic]
        private static bool _ForcarSingular;

        public override string GameObjectDisplayName(GameObject GO, out bool AdjunctNounActive, GameObjectDisplayNameParams Params)
        {
            bool anterior = _ForcarSingular;
            _ForcarSingular = Params.Single;
            try
            {
                return base.GameObjectDisplayName(GO, out AdjunctNounActive, Params);
            }
            finally
            {
                _ForcarSingular = anterior;
            }
        }

        public override string DefiniteArticle(DefiniteArticleParams Params)
        {
            if (!Params.UsingAdjunctNoun && IsProperObject(Params.Object))
            {
                return Params.UseAsDefault ?? string.Empty;
            }

            if (Params.UsingAdjunctNoun)
            {
                ResolveGenderAndNumber(null, Params.Word, out bool adjFem, out bool adjPl);
                string adjArt = adjFem ? (adjPl ? "as" : "a") : (adjPl ? "os" : "o");
                return ApplyCapitalAndSpace(adjArt, Params.Capital);
            }

            string custom = GetBlueprintGrammarTag(Params.Object, "DefiniteArticle");
            if (!string.IsNullOrEmpty(custom))
            {
                return ApplyCapitalAndSpace(custom, Params.Capital);
            }

            if (Params.Object != null && Params.Object.Brain != null)
            {
                GeneroPT g = PortugueseGender.Classify(Params.Object);
                string artCriatura = g == GeneroPT.NeutroLe
                    ? "le"
                    : PortugueseGender.Pick(g, "o", "a", "ê", "ê", "i", "os", "as", "ês");
                return ApplyCapitalAndSpace(artCriatura, Params.Capital);
            }

            ResolveGenderAndNumber(Params.Object, Params.Word, out bool isFeminine, out bool isPlural);
            int pessoa = GeneroPorPronomes(Params.Object);
            if (pessoa == 4) return ApplyCapitalAndSpace(isPlural ? "les" : "le", Params.Capital);
            if (pessoa == 3) return ApplyCapitalAndSpace(isPlural ? "is" : "i", Params.Capital);
            if (pessoa == 2) return ApplyCapitalAndSpace(isPlural ? "ês" : "ê", Params.Capital);
            if (pessoa >= 0) isFeminine = pessoa == 1;
            string art = isFeminine
                ? (isPlural ? "as" : "a")
                : (isPlural ? "os" : "o");

            return ApplyCapitalAndSpace(art, Params.Capital);
        }

        public override string IndefiniteArticle(IndefiniteArticleParams Params)
        {
            // Sem artigo antes de números ("25% de chance", "3 feixes"), ao contrário do inglês "a 25%".
            if (!string.IsNullOrEmpty(Params.Word))
            {
                string w = Params.Word.TrimStart();
                int k = 0;
                while (k < w.Length && (w[k] == '{' || w[k] == '&' || w[k] == '^' || w[k] == '|' || char.IsLetter(w[k]) && k > 0 && w[k - 1] == '{')) k++;
                if (w.Length > 0 && (char.IsDigit(w[0]) || (k < w.Length && char.IsDigit(w[k])) || w[0] == '+' || w[0] == '-'))
                    return string.Empty;
            }
            if (!Params.UsingAdjunctNoun && IsProperObject(Params.Object))
            {
                return string.Empty;
            }

            if (Params.UsingAdjunctNoun)
            {
                ResolveGenderAndNumber(null, Params.Word, out bool adjFem, out bool adjPl);
                string adjArt = adjFem ? (adjPl ? "umas" : "uma") : (adjPl ? "uns" : "um");
                return ApplyCapitalAndSpace(adjArt, Params.Capital);
            }

            string custom = GetBlueprintGrammarTag(Params.Object, "IndefiniteArticle");
            if (!string.IsNullOrEmpty(custom))
            {
                return ApplyCapitalAndSpace(custom, Params.Capital);
            }

            if (Params.Object != null && Params.Object.Brain != null)
            {
                GeneroPT g = PortugueseGender.Classify(Params.Object);
                string artCriatura = PortugueseGender.Pick(g, "um", "uma", "ume", "ume", "umi", "uns", "umas", "umes");
                return ApplyCapitalAndSpace(artCriatura, Params.Capital);
            }

            ResolveGenderAndNumber(Params.Object, Params.Word, out bool isFeminine, out bool isPlural);
            int pessoa = GeneroPorPronomes(Params.Object);
            if (pessoa == 3) return ApplyCapitalAndSpace(isPlural ? "umis" : "umi", Params.Capital);
            if (pessoa == 2 || pessoa == 4) return ApplyCapitalAndSpace(isPlural ? "umes" : "ume", Params.Capital);
            if (pessoa >= 0) isFeminine = pessoa == 1;
            string art = isFeminine
                ? (isPlural ? "umas" : "uma")
                : (isPlural ? "uns" : "um");

            return ApplyCapitalAndSpace(art, Params.Capital);
        }

        /// <summary>
        /// Artigo de criaturas/pessoas pelos PRONOMES (GLOSSARIO.md seção 6):
        /// i/ilo/i (neuterperson / it pessoal) → 3 (i/is, umi/umis);
        /// neutros (elu, elus, ilu, ile, "they" singular, hartind, elverson, plural/collective, gerados) → 2 (ê/ês, ume/umes);
        /// conjunto de pronomes ele/ela escolhido (não vindo do Genders.xml) → 0/1, com prioridade sobre o gênero.
        /// Coisas e animais "it" (e gêneros comuns) → -1: segue a regra da palavra/gênero (ResolveGenderAndNumber).
        /// </summary>
        private static int GeneroPorPronomes(GameObject obj)
        {
            if (obj == null || obj.Brain == null) return -1;
            try
            {
                GeneroPT g = PortugueseGender.Classify(obj);
                if (g == GeneroPT.NeutroLe) return 4;
                if (g == GeneroPT.NeutroIlo) return 3;
                if (g == GeneroPT.Neutro || g == GeneroPT.NeutroIle || g == GeneroPT.PluralNeutro) return 2;
                IPronounProvider p = obj.GetPronounProvider(false, false);
                if (p != null && !(p is Gender))
                {
                    if (g == GeneroPT.Feminino || g == GeneroPT.PluralFeminino) return 1;
                    if (g == GeneroPT.Masculino || g == GeneroPT.PluralMasculino)
                    {
                        // "it" vindo de conjunto de pronomes segue a palavra; só "ele" escolhido força masculino
                        var kind = PortugueseGender.KindOf(p);
                        return kind == PortugueseGender.PronounKind.Coisa ? -1 : 0;
                    }
                }
            }
            catch (Exception) { }
            return -1;
        }

        public override string CardinalNo(long num)
        {
            return num == 0 ? "nenhum" : Cardinal(num);
        }

        public override string Cardinal(long num)
        {
            if (num == 0)
            {
                return "zero";
            }
            if (num < 0)
            {
                return "menos " + Cardinal(-num);
            }
            return ConvertNumberToPortuguese(num);
        }

        public override string OrdinalWithDigits(long num)
        {
            return num.ToString(PtBrCulture) + "º";
        }

        public override string Ordinal(long num)
        {
            switch (num)
            {
                case 1: return "primeiro";
                case 2: return "segundo";
                case 3: return "terceiro";
                case 4: return "quarto";
                case 5: return "quinto";
                case 6: return "sexto";
                case 7: return "sétimo";
                case 8: return "oitavo";
                case 9: return "nono";
                case 10: return "décimo";
                case 11: return "décimo primeiro";
                case 12: return "décimo segundo";
                case 13: return "décimo terceiro";
                case 14: return "décimo quarto";
                case 15: return "décimo quinto";
                case 16: return "décimo sexto";
                case 17: return "décimo sétimo";
                case 18: return "décimo oitavo";
                case 19: return "décimo nono";
                case 20: return "vigésimo";
                case 30: return "trigésimo";
                case 40: return "quadragésimo";
                case 50: return "quinquagésimo";
                case 100: return "centésimo";
                default: return OrdinalWithDigits(num);
            }
        }

        public override string Multiplicative(long num)
        {
            if (num <= 0) return "nenhuma vez";
            if (num == 1) return "uma vez";
            if (num == 2) return "duas vezes";
            return Cardinal(num) + " vezes";
        }

        private static bool IsProperObject(GameObject obj)
        {
            if (obj == null) return false;
            if (obj.HasProperName) return true;
            string properTag = GetBlueprintGrammarTag(obj, "Proper");
            return string.Equals(properTag, "true", StringComparison.OrdinalIgnoreCase);
        }

        private static string GetBlueprintGrammarTag(GameObject obj, string key)
        {
            if (obj == null) return null;
            var bp = obj.GetBlueprint();
            return bp?.GetxTag("Grammar", key);
        }

        private static string ApplyCapitalAndSpace(string article, bool capital)
        {
            if (string.IsNullOrEmpty(article))
            {
                return string.Empty;
            }
            string trimmed = article.Trim();
            if (capital && trimmed.Length > 0)
            {
                trimmed = char.ToUpper(trimmed[0], PtBrCulture) + trimmed.Substring(1);
            }
            return trimmed + " ";
        }

        /// <summary>
        /// Adjetivo de bioma depois do nome da zona e concordando com gênero/número
        /// (ex.: "pântano salgado gosmento", "dunas de sal gosmentas", "selva fechada enferrujada").
        /// </summary>
        public override void MutateZoneName(MutateZoneNameParams Params)
        {
            var buffer = Params.Buffer;
            if (buffer == null) return;
            string zoneNameSurface = ZoneNameSurface;
            if (buffer.Length == 0 || buffer.Equals(zoneNameSurface))
            {
                buffer.Rebase(Params.Noun);
                return;
            }
            if (string.IsNullOrEmpty(Params.Adjective))
            {
                base.MutateZoneName(Params);
                return;
            }

            string baseName = buffer.ToString();
            string clean = baseName;
            ExtractArticle(ref clean, out _);
            ResolveGenderAndNumber(null, clean, out bool fem, out bool plural);
            GeneroPT gen = plural
                ? (fem ? GeneroPT.PluralFeminino : GeneroPT.PluralMasculino)
                : (fem ? GeneroPT.Feminino : GeneroPT.Masculino);

            string adj = TabelaDePadroes.GeneroPorTipo(Params.Adjective, gen);
            buffer.Append(' ').Append(adj);
        }

        public static void ResolveGenderAndNumber(GameObject obj, string word, out bool isFeminine, out bool isPlural)
        {
            isFeminine = false;
            isPlural = false;

            bool usarObj = obj != null;
            if (usarObj && !string.IsNullOrEmpty(word))
            {
                try
                {
                    // Artefato não identificado exibe o nome desconhecido ("tubos estranhos", "bugiganga curiosa",
                    // "artefato esquisito"): usar o gênero da palavra exibida em vez do gênero secreto do item real.
                    if (!obj.Understood()) usarObj = false;
                }
                catch (Exception) { }
            }

            if (usarObj)
            {
                string xGender = obj.GetStringProperty("PTBR_Gender");
                if (string.IsNullOrEmpty(xGender))
                {
                    xGender = GetBlueprintGrammarTag(obj, "Gender");
                }
                if (!string.IsNullOrEmpty(xGender))
                {
                    isFeminine = xGender.StartsWith("F", StringComparison.OrdinalIgnoreCase);
                    // Se o XML define gênero explícito singular (ex.: Cloth Overalls -> macacão M),
                    // só fica plural se o próprio tag indicar P ou se houver pilha (Count > 1) e não for Single: true.
                    isPlural = xGender.IndexOf("P", StringComparison.OrdinalIgnoreCase) >= 0 || (!_ForcarSingular && obj.Count > 1);
                    return;
                }

                if (obj.IsPlural)
                {
                    isPlural = true;
                }

                var gender = obj.GetGender();
                if (gender != null)
                {
                    if (gender.Plural)
                    {
                        isPlural = true;
                    }
                    if (string.Equals(gender.Name, "female", StringComparison.OrdinalIgnoreCase))
                    {
                        isFeminine = true;
                        return;
                    }
                    if (string.Equals(gender.Name, "male", StringComparison.OrdinalIgnoreCase))
                    {
                        isFeminine = false;
                        return;
                    }
                }
            }

            string head = ExtractHeadWord(word ?? obj?.BaseDisplayName);
            if (string.IsNullOrEmpty(head))
            {
                return;
            }

            if (!isPlural && head.Length > 3 && head.EndsWith("s", StringComparison.OrdinalIgnoreCase) &&
                !head.EndsWith("lápis", StringComparison.OrdinalIgnoreCase) &&
                !head.EndsWith("atlas", StringComparison.OrdinalIgnoreCase) &&
                !head.EndsWith("vírus", StringComparison.OrdinalIgnoreCase) &&
                !head.EndsWith("simples", StringComparison.OrdinalIgnoreCase))
            {
                isPlural = true;
            }

            string singularGuess = isPlural && head.EndsWith("s", StringComparison.OrdinalIgnoreCase)
                ? head.Substring(0, head.Length - 1)
                : head;

            isFeminine = GuessFeminineWord(head) || GuessFeminineWord(singularGuess);
        }

        public static string StripFormatting(string input)
        {
            if (string.IsNullOrEmpty(input)) return string.Empty;
            string prev;
            string curr = input;
            int guard = 0;
            do
            {
                prev = curr;
                curr = ColorTagStripRegex.Replace(prev, "$1");
                guard++;
            } while (curr != prev && guard < 6);

            // Remover códigos legados &X ou ^X
            var sb = new StringBuilder(curr.Length);
            for (int i = 0; i < curr.Length; i++)
            {
                if ((curr[i] == '&' || curr[i] == '^') && i + 1 < curr.Length)
                {
                    i++;
                    continue;
                }
                sb.Append(curr[i]);
            }
            return sb.ToString().Trim();
        }

        private static string ExtractHeadWord(string phrase)
        {
            string clean = StripFormatting(phrase);
            if (string.IsNullOrEmpty(clean)) return string.Empty;

            // Em português, o núcleo nominal normalmente é a primeira palavra antes de "de/do/da" ou adjetivos
            int bracketIdx = clean.IndexOf('[');
            if (bracketIdx > 0) clean = clean.Substring(0, bracketIdx).Trim();

            string[] parts = clean.Split(new char[] { ' ', '\t' }, StringSplitOptions.RemoveEmptyEntries);
            if (parts.Length == 0) return string.Empty;
            return parts[0].Trim(',', '.', ':', ';', '!', '?');
        }

        private static bool GuessFeminineWord(string word)
        {
            if (string.IsNullOrEmpty(word)) return false;
            if (MasculineEndingInA.Contains(word)) return false;
            if (FeminineExceptions.Contains(word)) return true;

            string lower = word.ToLower(PtBrCulture);
            if (lower.EndsWith("ção") || lower.EndsWith("ções") ||
                lower.EndsWith("são") || lower.EndsWith("sões") ||
                lower.EndsWith("dade") || lower.EndsWith("dades") ||
                lower.EndsWith("ude") || lower.EndsWith("udes") ||
                lower.EndsWith("gem") || lower.EndsWith("gens") ||
                lower.EndsWith("triz") || lower.EndsWith("trizes"))
            {
                return true;
            }

            if (lower.EndsWith("a") && !lower.EndsWith("ista"))
            {
                return true;
            }

            return false;
        }

        private static string ConvertNumberToPortuguese(long n)
        {
            string[] units = { "", "um", "dois", "três", "quatro", "cinco", "seis", "sete", "oito", "nove",
                               "dez", "onze", "doze", "treze", "quatorze", "quinze", "dezesseis", "dezessete", "dezoito", "dezenove" };
            string[] tens = { "", "", "vinte", "trinta", "quarenta", "cinquenta", "sessenta", "setenta", "oitenta", "noventa" };
            string[] hundreds = { "", "cento", "duzentos", "trezentos", "quatrocentos", "quinhentos", "seiscentos", "setecentos", "oitocentos", "novecentos" };

            if (n < 20) return units[n];
            if (n < 100)
            {
                long t = n / 10;
                long r = n % 10;
                return r == 0 ? tens[t] : tens[t] + " e " + units[r];
            }
            if (n == 100) return "cem";
            if (n < 1000)
            {
                long h = n / 100;
                long r = n % 100;
                return r == 0 ? hundreds[h] : hundreds[h] + " e " + ConvertNumberToPortuguese(r);
            }
            if (n < 1_000_000)
            {
                long th = n / 1000;
                long r = n % 1000;
                string prefix = th == 1 ? "mil" : ConvertNumberToPortuguese(th) + " mil";
                if (r == 0) return prefix;
                string sep = (r < 100 || r % 100 == 0) ? " e " : " ";
                return prefix + sep + ConvertNumberToPortuguese(r);
            }
            if (n < 1_000_000_000)
            {
                long mil = n / 1_000_000;
                long r = n % 1_000_000;
                string prefix = mil == 1 ? "um milhão" : ConvertNumberToPortuguese(mil) + " milhões";
                if (r == 0) return prefix;
                string sep = (r < 100 || r % 100 == 0) ? " e " : " ";
                return prefix + sep + ConvertNumberToPortuguese(r);
            }
            return n.ToString(PtBrCulture);
        }
    }
}
