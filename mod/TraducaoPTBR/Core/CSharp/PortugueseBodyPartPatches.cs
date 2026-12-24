using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using HarmonyLib;
using XRL.Language;
using XRL.World;
using XRL.World.Anatomy;
using XRL.World.Capabilities;
using XRL.World.Parts;
using XRL.World.Text;
using XRL.World.Text.Delegates;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Tradução de partes do corpo (Bodies.xml + variantes do C# + DLC Diaspora) somente na exibição:
    /// - Tela de Equipamento (diagrama e lista): BodyPart.GetCardinalDescription / GetOrdinalDescription;
    /// - Mensagens, combate, amputação e menus: BodyPart.GetCardinalName / GetOrdinalName e BodyPartReplacers;
    /// - Membros decepados no chão: Body.Dismember ("pé traseiro esquerdo de crocodilo", com gênero PT);
    /// - Lista de slots alvo em implantes cibernéticos: CyberneticsBaseItem.HandleEvent(GetShortDescriptionEvent).
    /// As chaves internas (Type, VariantType, Name, Description, UsesSlots) permanecem em inglês para não
    /// afetar mecânicas de equipamento, mutações, cibernéticos nem saves existentes.
    /// Tabela de termos: Base/Strings.PartesDoCorpo.xml (Context="Parte do Corpo", formato "Nome|M|F|MP|FP").
    /// </summary>
    public static class PortugueseBodyParts
    {
        public enum GeneroParte { M, F, MP, FP }

        private static readonly CultureInfo PtBr = CultureInfo.GetCultureInfo("pt-BR");

        // Cache insensível a maiúsculas para lookups rápidos (preenchido sob demanda a partir de XRL.Language.Strings).
        private static readonly Dictionary<string, Tuple<string, GeneroParte>> Cache =
            new Dictionary<string, Tuple<string, GeneroParte>>(StringComparer.OrdinalIgnoreCase);

        private static readonly HashSet<string> Misses = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        public static bool Buscar(string chave, out string nomeTitle, out GeneroParte genero)
        {
            nomeTitle = null;
            genero = GeneroParte.M;
            if (string.IsNullOrWhiteSpace(chave)) return false;

            string k = chave.Trim();
            if (Cache.TryGetValue(k, out var hit))
            {
                nomeTitle = hit.Item1;
                genero = hit.Item2;
                return true;
            }
            if (Misses.Contains(k)) return false;

            string raw = null;
            if (!TentarTabela(k, out raw))
            {
                string title = ParaTitleIngles(k);
                if (title != k) TentarTabela(title, out raw);
            }

            if (string.IsNullOrEmpty(raw))
            {
                Misses.Add(k);
                return false;
            }

            string nome = raw;
            GeneroParte g = GeneroParte.M;
            int bar = raw.LastIndexOf('|');
            if (bar > 0 && bar < raw.Length - 1)
            {
                nome = raw.Substring(0, bar);
                g = ParseGenero(raw.Substring(bar + 1));
            }

            Cache[k] = Tuple.Create(nome, g);
            nomeTitle = nome;
            genero = g;
            return true;
        }

        private static bool TentarTabela(string id, out string raw)
        {
            raw = null;
            if (!TabelaDePadroes.TentarSilencioso("Parte do Corpo", id, out string val)) return false;
            if (val == id || val.IndexOf('|') < 0) return false;
            raw = val;
            return true;
        }

        private static GeneroParte ParseGenero(string s)
        {
            switch (s.Trim().ToUpperInvariant())
            {
                case "F": return GeneroParte.F;
                case "MP": return GeneroParte.MP;
                case "FP": return GeneroParte.FP;
                default: return GeneroParte.M;
            }
        }

        private static string ParaTitleIngles(string s)
        {
            var sb = new StringBuilder(s.Length);
            bool inicio = true;
            for (int i = 0; i < s.Length; i++)
            {
                char c = s[i];
                if (inicio && char.IsLetter(c))
                {
                    sb.Append(char.ToUpperInvariant(c));
                    inicio = false;
                }
                else
                {
                    sb.Append(c);
                    inicio = (c == ' ' || c == '-');
                }
            }
            return sb.ToString();
        }

        public static string ParaMinusculas(string s) =>
            string.IsNullOrEmpty(s) ? s : s.ToLower(PtBr);

        public static string InicialMaiuscula(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            return char.ToUpper(s[0], PtBr) + (s.Length > 1 ? s.Substring(1) : "");
        }

        public static bool EhFeminino(GeneroParte g) => g == GeneroParte.F || g == GeneroParte.FP;
        public static bool EhPlural(GeneroParte g) => g == GeneroParte.MP || g == GeneroParte.FP;

        public static string CodigoGenero(GeneroParte g)
        {
            switch (g)
            {
                case GeneroParte.F: return "F";
                case GeneroParte.MP: return "MP";
                case GeneroParte.FP: return "FP";
                default: return "M";
            }
        }

        public static string ArtigoIndefinido(GeneroParte g)
        {
            switch (g)
            {
                case GeneroParte.F: return "uma";
                case GeneroParte.MP: return "uns";
                case GeneroParte.FP: return "umas";
                default: return "um";
            }
        }

        public static string Ordinal(int pos, GeneroParte g) =>
            pos.ToString(CultureInfo.InvariantCulture) + (EhFeminino(g) ? "ª" : "º");

        private static string Flex(string m, string f, string mp, string fp, GeneroParte g, bool titleCase)
        {
            string w;
            switch (g)
            {
                case GeneroParte.F: w = f; break;
                case GeneroParte.MP: w = mp; break;
                case GeneroParte.FP: w = fp; break;
                default: w = m; break;
            }
            if (!titleCase) return w;
            // Capitalizar partes separadas por hífen (ex.: "médio-dianteira" -> "Médio-Dianteira")
            int hy = w.IndexOf('-');
            if (hy > 0 && hy < w.Length - 1)
            {
                return InicialMaiuscula(w.Substring(0, hy)) + "-" + InicialMaiuscula(w.Substring(hy + 1));
            }
            return InicialMaiuscula(w);
        }

        /// <summary>
        /// Posposição dos adjetivos de lateralidade em português com concordância de gênero e número.
        /// Ordem natural anatômica: dianteiro/médio/traseiro + superior/inferior + interno/externo + de dentro/de fora + esquerdo/direito.
        /// </summary>
        public static string AplicarLateralidade(string basePt, int lat, GeneroParte g, bool titleCase)
        {
            if (lat <= 0 || lat == Laterality.ANY) return basePt;

            var sb = new StringBuilder(basePt);

            // Eixo longitudinal (Fore / Mid / Hind)
            if ((lat & Laterality.MID) != 0)
            {
                if ((lat & Laterality.FORE) != 0)
                    sb.Append(' ').Append(Flex("médio-dianteiro", "médio-dianteira", "médio-dianteiros", "médio-dianteiras", g, titleCase));
                else if ((lat & Laterality.HIND) != 0)
                    sb.Append(' ').Append(Flex("médio-traseiro", "médio-traseira", "médio-traseiros", "médio-traseiras", g, titleCase));
                else
                    sb.Append(' ').Append(Flex("médio", "média", "médios", "médias", g, titleCase));
            }
            else if ((lat & Laterality.FORE) != 0)
            {
                sb.Append(' ').Append(Flex("dianteiro", "dianteira", "dianteiros", "dianteiras", g, titleCase));
            }
            else if ((lat & Laterality.HIND) != 0)
            {
                sb.Append(' ').Append(Flex("traseiro", "traseira", "traseiros", "traseiras", g, titleCase));
            }

            // Eixo vertical (Upper / Lower)
            if ((lat & Laterality.UPPER) != 0)
                sb.Append(' ').Append(Flex("superior", "superior", "superiores", "superiores", g, titleCase));
            else if ((lat & Laterality.LOWER) != 0)
                sb.Append(' ').Append(Flex("inferior", "inferior", "inferiores", "inferiores", g, titleCase));

            // Eixo estratal (Inner / Outer)
            if ((lat & Laterality.INNER) != 0)
                sb.Append(' ').Append(Flex("interno", "interna", "internos", "internas", g, titleCase));
            else if ((lat & Laterality.OUTER) != 0)
                sb.Append(' ').Append(Flex("externo", "externa", "externos", "externas", g, titleCase));

            // Eixo superficial (Inside / Outside)
            if ((lat & Laterality.INSIDE) != 0)
                sb.Append(titleCase ? " de Dentro" : " de dentro");
            else if ((lat & Laterality.OUTSIDE) != 0)
                sb.Append(titleCase ? " de Fora" : " de fora");

            // Eixo lateral (Left / Right)
            if ((lat & Laterality.LEFT) != 0)
                sb.Append(' ').Append(Flex("esquerdo", "esquerda", "esquerdos", "esquerdas", g, titleCase));
            else if ((lat & Laterality.RIGHT) != 0)
                sb.Append(' ').Append(Flex("direito", "direita", "direitos", "direitas", g, titleCase));

            return sb.ToString();
        }

        public static string AplicarPrefixo(string prefixoEn, string descPt, GeneroParte g)
        {
            if (string.IsNullOrEmpty(prefixoEn)) return descPt;
            switch (prefixoEn.Trim())
            {
                case "Worn on":
                case "Worn about":
                    switch (g)
                    {
                        case GeneroParte.F: return "Na " + descPt;
                        case GeneroParte.MP: return "Nos " + descPt;
                        case GeneroParte.FP: return "Nas " + descPt;
                        default: return "No " + descPt;
                    }
                case "Worn across":
                    switch (g)
                    {
                        case GeneroParte.F: return "Sobre a " + descPt;
                        case GeneroParte.MP: return "Sobre os " + descPt;
                        case GeneroParte.FP: return "Sobre as " + descPt;
                        default: return "Sobre o " + descPt;
                    }
                case "Worn as":
                    return "Como " + descPt;
                default:
                    return prefixoEn + " " + descPt;
            }
        }

        public static string EnvolverCor(BodyPart part, string texto, bool respeitarAbstract = true)
        {
            if (part == null) return texto;
            string cor = (respeitarAbstract && part.Abstract) ? null : BodyPartCategory.GetColor(part.Category);
            return string.IsNullOrEmpty(cor) ? texto : "{{" + cor + "|" + texto + "}}";
        }

        /// <summary>
        /// Traduz a descrição (Title Case, sem prefixo "Worn on" e sem cor) ou nome (minúsculas) de uma BodyPart.
        /// </summary>
        public static bool TraduzirParte(BodyPart part, bool comoDescricao, out string resultado, out GeneroParte genero)
        {
            resultado = null;
            genero = GeneroParte.M;
            if (part == null) return false;

            string baseChave = null;
            int lat = part.Laterality;
            bool latValida = lat > 0 && lat != Laterality.ANY;

            try
            {
                BodyPartType modelo = part.VariantTypeModel();
                if (modelo != null && part.IsLateralityConsistent(modelo))
                {
                    baseChave = comoDescricao ? modelo.Description : modelo.Name;
                }
            }
            catch (Exception) { }

            if (string.IsNullOrEmpty(baseChave))
            {
                string bruto = comoDescricao ? part.Description : part.Name;
                if (!string.IsNullOrEmpty(bruto))
                {
                    if (latValida)
                    {
                        try
                        {
                            baseChave = Laterality.StripLateralityAdjective(bruto, lat, Capitalized: comoDescricao);
                        }
                        catch (Exception)
                        {
                            baseChave = bruto;
                            latValida = false;
                        }
                    }
                    else
                    {
                        baseChave = bruto;
                    }
                }
            }

            if (!Buscar(baseChave, out string nomeTitle, out genero))
            {
                // Fallback para VariantType ou Type se o texto base não estava na tabela
                if (!Buscar(part.VariantType, out nomeTitle, out genero) &&
                    !Buscar(part.Type, out nomeTitle, out genero))
                {
                    return false;
                }
            }

            string textoBase = comoDescricao ? nomeTitle : ParaMinusculas(nomeTitle);
            resultado = latValida ? AplicarLateralidade(textoBase, lat, genero, comoDescricao) : textoBase;
            return true;
        }

        private static readonly Regex BrotamentoRegex = new Regex(
            @"^(A set of |Some |An |A )(.+?) (grows out of|sprouts from) (your |.+?'s |.+?' )(.+?)!$",
            RegexOptions.Compiled);

        /// <summary>
        /// Traduz mensagens hardcoded de brotamento de membro quimérico (Mutations.AddChimericBodyPart):
        /// "An arm grows out of your mão superior esquerda!" → "Um braço brota em você (mão superior esquerda)!"
        /// </summary>
        public static bool TentarTraduzirBrotamento(string msg, out string traduzida)
        {
            traduzida = null;
            if (string.IsNullOrEmpty(msg) ||
                (msg.IndexOf("grows out of ", StringComparison.Ordinal) < 0 &&
                 msg.IndexOf("sprouts from ", StringComparison.Ordinal) < 0))
            {
                return false;
            }

            var m = BrotamentoRegex.Match(msg);
            if (!m.Success) return false;

            string prefix = m.Groups[1].Value;
            string partEn = m.Groups[2].Value.Trim();
            string ownerRaw = m.Groups[4].Value;
            string attachPt = m.Groups[5].Value.Trim();

            if (!Buscar(partEn, out string nomeTitle, out GeneroParte gen))
                return false;

            string nomePt = ParaMinusculas(nomeTitle);
            string sujeito;
            bool verboPlural = false;

            if (string.Equals(prefix, "A set of ", StringComparison.Ordinal))
            {
                sujeito = "Um conjunto de " + nomePt;
            }
            else if (string.Equals(prefix, "Some ", StringComparison.Ordinal))
            {
                switch (gen)
                {
                    case GeneroParte.FP: sujeito = "Algumas " + nomePt; verboPlural = true; break;
                    case GeneroParte.MP: sujeito = "Alguns " + nomePt; verboPlural = true; break;
                    default: sujeito = "Um pouco de " + nomePt; break;
                }
            }
            else
            {
                switch (gen)
                {
                    case GeneroParte.F: sujeito = "Uma " + nomePt; break;
                    case GeneroParte.FP: sujeito = "Umas " + nomePt; verboPlural = true; break;
                    case GeneroParte.MP: sujeito = "Uns " + nomePt; verboPlural = true; break;
                    default: sujeito = "Um " + nomePt; break;
                }
            }

            string verbo = verboPlural ? "brotam" : "brota";
            string alvo;
            if (string.Equals(ownerRaw, "your ", StringComparison.Ordinal))
            {
                alvo = "em você";
            }
            else
            {
                string dono = ownerRaw.TrimEnd();
                if (dono.EndsWith("'s", StringComparison.Ordinal)) dono = dono.Substring(0, dono.Length - 2);
                else if (dono.EndsWith("'", StringComparison.Ordinal)) dono = dono.Substring(0, dono.Length - 1);
                alvo = "em " + dono.Trim();
            }

            traduzida = sujeito + " " + verbo + " " + alvo + " (" + attachPt + ")!";
            return true;
        }
    }

    // -------------------------------------------------------------------------
    // 1. BodyPart.GetCardinalDescription / GetOrdinalDescription / GetCardinalName / GetOrdinalName
    // -------------------------------------------------------------------------

    [HarmonyPatch(typeof(BodyPart), nameof(BodyPart.GetCardinalDescription))]
    public static class BodyPartCardinalDescriptionPatch
    {
        public static void Postfix(BodyPart __instance, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null) return;
            try
            {
                if (!PortugueseBodyParts.TraduzirParte(__instance, comoDescricao: true, out string descPt, out var gen))
                    return;

                string texto = PortugueseBodyParts.AplicarPrefixo(__instance.DescriptionPrefix, descPt, gen);
                if (!__instance.IgnorePosition)
                {
                    int pos = __instance.GetDescriptionPosition();
                    if (pos != 1) texto += " (" + pos + ")";
                }
                __result = PortugueseBodyParts.EnvolverCor(__instance, texto, respeitarAbstract: true);
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch(typeof(BodyPart), nameof(BodyPart.GetOrdinalDescription))]
    public static class BodyPartOrdinalDescriptionPatch
    {
        public static void Postfix(BodyPart __instance, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null) return;
            try
            {
                if (!PortugueseBodyParts.TraduzirParte(__instance, comoDescricao: true, out string descPt, out var gen))
                    return;

                bool numerar = !__instance.IgnorePosition && __instance.GetPartDescriptionCount(__instance.Description) != 1;
                string texto;
                if (numerar)
                {
                    int pos = __instance.GetDescriptionPosition();
                    if (string.IsNullOrEmpty(__instance.DescriptionPrefix))
                        texto = PortugueseBodyParts.Ordinal(pos, gen) + " " + descPt;
                    else
                        texto = PortugueseBodyParts.AplicarPrefixo(__instance.DescriptionPrefix, descPt, gen) + " (" + pos + ")";
                }
                else
                {
                    texto = PortugueseBodyParts.AplicarPrefixo(__instance.DescriptionPrefix, descPt, gen);
                }

                __result = PortugueseBodyParts.EnvolverCor(__instance, texto, respeitarAbstract: true);
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch(typeof(BodyPart), nameof(BodyPart.GetCardinalName))]
    public static class BodyPartCardinalNamePatch
    {
        public static void Postfix(BodyPart __instance, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null) return;
            try
            {
                if (!PortugueseBodyParts.TraduzirParte(__instance, comoDescricao: false, out string nomePt, out _))
                    return;

                if (!__instance.IgnorePosition)
                {
                    int pos = __instance.GetNamePosition();
                    if (pos != 1) nomePt += " (" + pos + ")";
                }
                __result = nomePt;
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch(typeof(BodyPart), nameof(BodyPart.GetOrdinalName))]
    public static class BodyPartOrdinalNamePatch
    {
        public static void Postfix(BodyPart __instance, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null) return;
            try
            {
                if (!PortugueseBodyParts.TraduzirParte(__instance, comoDescricao: false, out string nomePt, out var gen))
                    return;

                string texto;
                if (__instance.IgnorePosition || __instance.GetPartNameCount(__instance.Name) == 1)
                    texto = nomePt;
                else
                    texto = PortugueseBodyParts.Ordinal(__instance.GetNamePosition(), gen) + " " + nomePt;

                __result = PortugueseBodyParts.EnvolverCor(__instance, texto, respeitarAbstract: true);
            }
            catch (Exception) { }
        }
    }

    // -------------------------------------------------------------------------
    // 2. BodyPartReplacers (=limb.name=, =limb.type.name=, =limb.a.name=, etc.)
    // -------------------------------------------------------------------------

    [HarmonyPatch]
    public static class BodyPartReplacerNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(BodyPartReplacers), nameof(BodyPartReplacers.Name), new[] { typeof(VariableContext), typeof(BodyPart) });

        public static void Postfix(VariableContext Context, BodyPart Part)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Context == null || Part == null) return;
            try
            {
                if (!PortugueseBodyParts.TraduzirParte(Part, comoDescricao: false, out string pt, out _)) return;
                if (Context.Capitalize) pt = PortugueseBodyParts.InicialMaiuscula(pt);
                Context.Value.Clear();
                Context.Value.Append(pt);
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class BodyPartReplacerPartTypeNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(BodyPartReplacers), nameof(BodyPartReplacers.Name), new[] { typeof(VariableContext), typeof(BodyPartType) });

        public static void Postfix(VariableContext Context, BodyPartType PartType)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Context == null || PartType == null) return;
            try
            {
                if (!PortugueseBodyParts.Buscar(PartType.Name, out string title, out _) &&
                    !PortugueseBodyParts.Buscar(PartType.Type, out title, out _))
                    return;
                string pt = PortugueseBodyParts.ParaMinusculas(title);
                if (Context.Capitalize) pt = PortugueseBodyParts.InicialMaiuscula(pt);
                Context.Value.Clear();
                Context.Value.Append(pt);
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class BodyPartReplacerTypeNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(BodyPartReplacers), nameof(BodyPartReplacers.TypeName), new[] { typeof(VariableContext), typeof(BodyPart) });

        public static void Postfix(VariableContext Context, BodyPart Part)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Context == null || Part == null) return;
            try
            {
                BodyPartType model = Part.TypeModel();
                if (model == null) return;
                if (!PortugueseBodyParts.Buscar(model.Name, out string title, out _) &&
                    !PortugueseBodyParts.Buscar(model.Type, out title, out _))
                    return;
                string pt = PortugueseBodyParts.ParaMinusculas(title);
                if (Context.Capitalize) pt = PortugueseBodyParts.InicialMaiuscula(pt);
                Context.Value.Clear();
                Context.Value.Append(pt);
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class BodyPartReplacerVariantTypeNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(BodyPartReplacers), nameof(BodyPartReplacers.VariantTypeName), new[] { typeof(VariableContext), typeof(BodyPart) });

        public static void Postfix(VariableContext Context, BodyPart Part)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Context == null || Part == null) return;
            try
            {
                BodyPartType model = Part.VariantTypeModel();
                if (model == null) return;
                if (!PortugueseBodyParts.Buscar(model.Name, out string title, out _) &&
                    !PortugueseBodyParts.Buscar(model.Type, out title, out _))
                    return;
                string pt = PortugueseBodyParts.ParaMinusculas(title);
                if (Context.Capitalize) pt = PortugueseBodyParts.InicialMaiuscula(pt);
                Context.Value.Clear();
                Context.Value.Append(pt);
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class BodyPartReplacerTypePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(BodyPartReplacers), nameof(BodyPartReplacers.Type), new[] { typeof(VariableContext), typeof(BodyPartType) });

        public static void Postfix(VariableContext Context, BodyPartType Type, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Context == null || Type == null) return;
            try
            {
                if (!PortugueseBodyParts.Buscar(Type.Type, out string title, out _)) return;
                __result = Context.Capitalize ? title : PortugueseBodyParts.ParaMinusculas(title);
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class BodyPartReplacerWithArticlePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(BodyPartReplacers), nameof(BodyPartReplacers.WithIndefiniteArticle), new[] { typeof(VariableContext), typeof(BodyPart) });

        public static void Postfix(VariableContext Context, BodyPart Part, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Context == null || Part == null) return;
            try
            {
                if (!PortugueseBodyParts.TraduzirParte(Part, comoDescricao: false, out string nomePt, out var gen))
                    return;
                string res = PortugueseBodyParts.ArtigoIndefinido(gen) + " " + nomePt;
                __result = Context.Capitalize ? PortugueseBodyParts.InicialMaiuscula(res) : res;
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class BodyPartReplacerForcePluralPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(BodyPartReplacers), nameof(BodyPartReplacers.ForcePlural), new[] { typeof(VariableContext), typeof(BodyPart) });

        public static void Postfix(VariableContext Context, BodyPart Part, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Context == null || Part == null) return;
            try
            {
                if (!PortugueseBodyParts.TraduzirParte(Part, comoDescricao: false, out string nomePt, out var gen))
                    return;
                string res = PortugueseBodyParts.EhPlural(gen) ? nomePt : PortugueseGrammarHelper.PluralizePortuguese(nomePt);
                __result = Context.Capitalize ? PortugueseBodyParts.InicialMaiuscula(res) : res;
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class BodyPartReplacerCountableNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(BodyPartReplacers), nameof(BodyPartReplacers.CountableName), new[] { typeof(VariableContext), typeof(BodyPart), typeof(int) });

        public static void Postfix(VariableContext Context, BodyPart Part, int Number, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Context == null || Part == null) return;
            try
            {
                if (!PortugueseBodyParts.TraduzirParte(Part, comoDescricao: false, out string nomePt, out var gen))
                    return;
                bool plural = Context.HasParameter("plural") || Number > 1;
                if (PortugueseBodyParts.EhPlural(gen))
                {
                    __result = (plural ? "conjuntos de " : "conjunto de ") + nomePt;
                }
                else
                {
                    __result = plural ? PortugueseGrammarHelper.PluralizePortuguese(nomePt) : nomePt;
                }
            }
            catch (Exception) { }
        }
    }

    // -------------------------------------------------------------------------
    // 3. Membros decepados: Body.Dismember ("crocodilo's left hindfoot" -> "pé traseiro esquerdo de crocodilo")
    // -------------------------------------------------------------------------

    [HarmonyPatch]
    public static class BodyDismemberDisplayNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(Body), nameof(Body.Dismember));

        public static void Postfix(Body __instance, BodyPart Part, GameObject __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null || Part == null || __result == null) return;
            try
            {
                if (__result.HasPropertyOrTag("SeveredLimbKeepAppearance")) return;
                GameObject dono = __instance.ParentObject;
                if (dono == null || __result.Render == null) return;

                if (!PortugueseBodyParts.TraduzirParte(Part, comoDescricao: false, out string membroPt, out var gen))
                    return;

                string membroComCor = PortugueseBodyParts.EnvolverCor(Part, membroPt, respeitarAbstract: false);
                string nomeDono = dono.GetDisplayName(
                    int.MaxValue, null, null,
                    AsIfKnown: true, Single: false, NoConfusion: true, NoColor: false,
                    Stripped: true, ColorOnly: false, Visible: true, WithoutTitles: true,
                    ForSort: false, Short: false, BaseOnly: true);

                __result.Render.DisplayName = membroComCor + " de " + nomeDono;
                // Em português, mesmo quando o dono tem nome próprio ("rosto de Mehmet"), o membro decepado leva artigo ("o rosto de Mehmet").
                __result.HasProperName = false;
                __result.SetStringProperty("PTBR_Gender", PortugueseBodyParts.CodigoGenero(gen));
                __result.SetStringProperty("OverrideIArticle", PortugueseBodyParts.ArtigoIndefinido(gen));
            }
            catch (Exception) { }
        }
    }

    // -------------------------------------------------------------------------
    // 4. Implantes cibernéticos: "Partes do corpo-alvo: Head, Face" -> "Partes do corpo-alvo: Cabeça, Rosto"
    // -------------------------------------------------------------------------

    [HarmonyPatch]
    public static class CyberneticsTargetBodyPartsPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var t = AccessTools.TypeByName("XRL.World.Parts.CyberneticsBaseItem");
            var ev = AccessTools.TypeByName("XRL.World.GetShortDescriptionEvent");
            return t == null || ev == null ? null : AccessTools.Method(t, "HandleEvent", new[] { ev });
        }

        public static void Postfix(object E)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || E == null) return;
            try
            {
                var tb = Traverse.Create(E).Field("Postfix").GetValue<TextBuilder>();
                if (tb == null || tb.Length == 0) return;

                string s = tb.ToString();
                const string marcador = "Partes do corpo-alvo: ";
                int idx = s.IndexOf(marcador, StringComparison.Ordinal);
                if (idx < 0) return;

                int ini = idx + marcador.Length;
                int fim = s.IndexOf('\n', ini);
                if (fim < 0) fim = s.Length;

                // Pode haver "}}" de fechamento de cor {{rules|...}} no fim da linha
                string linha = s.Substring(ini, fim - ini);
                string sufixoCor = "";
                if (linha.EndsWith("}}", StringComparison.Ordinal))
                {
                    sufixoCor = "}}";
                    linha = linha.Substring(0, linha.Length - 2);
                }

                string[] partes = linha.Split(',');
                bool mudou = false;
                for (int i = 0; i < partes.Length; i++)
                {
                    string item = partes[i].Trim();
                    string sep = null;
                    int posSep = item.IndexOf(" e ", StringComparison.Ordinal);
                    if (posSep > 0) sep = " e ";
                    else
                    {
                        posSep = item.IndexOf(" and ", StringComparison.Ordinal);
                        if (posSep > 0) sep = " and ";
                    }

                    if (sep != null)
                    {
                        string a = item.Substring(0, posSep).Trim();
                        string b = item.Substring(posSep + sep.Length).Trim();
                        if (PortugueseBodyParts.Buscar(a, out string pa, out _)) { a = pa; mudou = true; }
                        if (PortugueseBodyParts.Buscar(b, out string pb, out _)) { b = pb; mudou = true; }
                        partes[i] = a + " e " + b;
                    }
                    else if (PortugueseBodyParts.Buscar(item, out string pt, out _))
                    {
                        partes[i] = pt;
                        mudou = true;
                    }
                    else
                    {
                        partes[i] = item;
                    }
                }

                if (!mudou) return;

                string novo = s.Substring(0, ini) + string.Join(", ", partes) + sufixoCor + s.Substring(fim);
                tb.Clear();
                tb.Append(novo);
            }
            catch (Exception) { }
        }
    }
}
