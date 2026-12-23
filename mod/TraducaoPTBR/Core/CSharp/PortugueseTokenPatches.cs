using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using XRL.Language;
using XRL.Rules;
using XRL.World;
using XRL.World.Text.Delegates;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Versões em português de tokens do jogo que geravam inglês fixo (direções, "is", "it is", "it does",
    /// demonstrativos, "one of those", "its item"). Todos os patches só atuam com o idioma pt-BR ativo.
    /// Ver docs/HANDOFF.md ("Tokens próprios do mod e substituição de tokens do jogo").
    /// </summary>
    public static class PortugueseTokens
    {
        private static readonly Dictionary<string, string> Cardinais = new Dictionary<string, string>
        {
            { "N", "norte" }, { "S", "sul" }, { "E", "leste" }, { "W", "oeste" },
            { "NE", "nordeste" }, { "NW", "noroeste" }, { "SE", "sudeste" }, { "SW", "sudoeste" }
        };

        private static readonly Dictionary<string, string> Curtas = new Dictionary<string, string>
        {
            { "N", "N" }, { "S", "S" }, { "E", "L" }, { "W", "O" },
            { "NE", "NE" }, { "NW", "NO" }, { "SE", "SE" }, { "SW", "SO" }, { "U", "C" }, { "D", "B" }
        };

        public static string Code(string d) => d?.Trim().ToUpperInvariant() ?? string.Empty;

        public static bool IsPlayerYou(GameObject o)
        {
            try { return o != null && o.IsPlayer() && Grammar.AllowSecondPerson; }
            catch (Exception) { return false; }
        }

        /// Contração "dele/dela/delu/dile/dilo/deles/delas/delus" (ou null para o jogador)
        public static string DeQuem(GameObject o)
        {
            if (o == null || IsPlayerYou(o)) return null;
            string[] f = PortugueseGender.Formas(o);
            if (f != null) return f[1];
            return PortugueseGender.Pick(PortugueseGender.Classify(o), "dele", "dela", "delu", "dile", "dilo", "deles", "delas", "delus");
        }

        /// Pronome sujeito em português (você / vocês / ele / ela / elu / ile / ilo / eles / elas / elus / neopronome do XML).
        public static string Sujeito(GameObject o)
        {
            if (IsPlayerYou(o))
            {
                try
                {
                    if (o.GetPronounProvider(false, false)?.Plural == true) return "vocês";
                }
                catch (Exception) { }
                return "você";
            }
            string[] f = PortugueseGender.Formas(o);
            if (f != null) return f[0];
            try
            {
                IPronounProvider p = o.GetPronounProvider();
                if (p != null && !(p is Gender) && !string.IsNullOrEmpty(p.Subjective))
                    return p.Subjective; // PronounSets.xml traduzido (elu, ilu, ile...)
            }
            catch (Exception) { }
            return PortugueseGender.Pick(PortugueseGender.Classify(o), "ele", "ela", "elu", "ile", "ilo", "eles", "elas", "elus");
        }

        public static string Expandida(string d)
        {
            string c = Code(d);
            if (Cardinais.TryGetValue(c, out string n)) return n;
            switch (c)
            {
                case "U": return "cima";
                case "D": return "baixo";
                case ".": return "aqui";
                case "?": case "": return "algum lugar";
            }
            return null;
        }

        public static string Indicativa(string d)
        {
            string c = Code(d);
            if (Cardinais.TryGetValue(c, out string n)) return "para o " + n;
            switch (c)
            {
                case "U": return "para cima";
                case "D": return "para baixo";
                case ".": return "aqui";
                case "?": case "": return "para algum lugar";
            }
            return null;
        }

        public static string Descricao(string d, GameObject actor)
        {
            string c = Code(d);
            string de = DeQuem(actor);
            string sufixo = de == null ? "" : " " + de;
            if (Cardinais.TryGetValue(c, out string n)) return "ao " + n + sufixo;
            switch (c)
            {
                case "U": return "acima" + sufixo;
                case "D": return "abaixo" + sufixo;
                case ".": return "aqui";
                case "?": case "": return "em algum lugar";
            }
            return null;
        }

        public static string Origem(string d, GameObject actor)
        {
            string c = Code(d);
            string de = DeQuem(actor);
            string sufixo = de == null ? "" : " " + de;
            if (Cardinais.TryGetValue(c, out string n)) return "do " + n + sufixo;
            switch (c)
            {
                case "U": return "de cima";
                case "D": return "de baixo";
                case ".": return "de perto";
                case "?": case "": return "de algum lugar";
            }
            return null;
        }

        public static string Curta(string d)
        {
            string c = Code(d);
            if (Curtas.TryGetValue(c, out string s)) return s;
            if (c == ".") return "aqui";
            return null;
        }

        public static string Capitalizar(string s, bool cap) => cap ? PortugueseGender.Capitalize(s) : s;

        public static bool StartsUpper(string s) => !string.IsNullOrEmpty(s) && char.IsUpper(s[0]);
    }

    // ---------------------------------------------------------------- Direções (XRL.Rules.Directions)

    [HarmonyPatch(typeof(Directions), nameof(Directions.GetExpandedDirection))]
    public static class DirExpandedPatch
    {
        public static void Postfix(string D, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            string pt = PortugueseTokens.Expandida(D);
            if (pt != null) __result = pt;
        }
    }

    [HarmonyPatch(typeof(Directions), nameof(Directions.GetIndicativeDirection))]
    public static class DirIndicativePatch
    {
        public static void Postfix(string D, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            string pt = PortugueseTokens.Indicativa(D);
            if (pt != null) __result = pt;
        }
    }

    [HarmonyPatch(typeof(Directions), nameof(Directions.GetDirectionDescription), new Type[] { typeof(string) })]
    public static class DirDescriptionPatch
    {
        public static void Postfix(string Direction, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            string pt = PortugueseTokens.Descricao(Direction, null);
            if (pt != null) __result = pt;
        }
    }

    [HarmonyPatch(typeof(Directions), nameof(Directions.GetDirectionDescription), new Type[] { typeof(GameObject), typeof(string) })]
    public static class DirDescriptionActorPatch
    {
        public static void Postfix(GameObject Actor, string Direction, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            string pt = PortugueseTokens.Descricao(Direction, Actor);
            if (pt != null) __result = pt;
        }
    }

    [HarmonyPatch(typeof(Directions), nameof(Directions.GetIncomingDirectionDescription), new Type[] { typeof(string) })]
    public static class DirIncomingPatch
    {
        public static void Postfix(string Direction, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            string pt = PortugueseTokens.Origem(Direction, null);
            if (pt != null) __result = pt;
        }
    }

    [HarmonyPatch(typeof(Directions), nameof(Directions.GetIncomingDirectionDescription), new Type[] { typeof(GameObject), typeof(string) })]
    public static class DirIncomingActorPatch
    {
        public static void Postfix(GameObject Actor, string Direction, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            string pt = PortugueseTokens.Origem(Direction, Actor);
            if (pt != null) __result = pt;
        }
    }

    [HarmonyPatch(typeof(Directions), nameof(Directions.GetDirectionShortDescription))]
    public static class DirShortPatch
    {
        public static void Postfix(string Direction, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            string pt = PortugueseTokens.Curta(Direction);
            if (pt != null) __result = pt;
        }
    }

    // ---------------------------------------------------------------- "is", "it is", "it has"

    /// =x.is= (no jogo: GetVerb("are")) → "está"/"estão" (estado é o uso mais comum nos textos do jogo).
    [HarmonyPatch(typeof(GameObjectReplacers), nameof(GameObjectReplacers.Is))]
    public static class IsReplacerPatch
    {
        public static void Postfix(GameObject Object, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Object == null) return;
            try { __result = PortugueseVerbs.ForObject(Object, "está", prependSpace: false); } catch (Exception) { }
        }
    }

    /// GameObject.Itis/itis/Ithas/ithas ("it's", "he has") → "ele está", "ela tem", "elu está"...
    [HarmonyPatch]
    public static class ItIsHasPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (string n in new[] { "get_Itis", "get_itis", "get_Ithas", "get_ithas" })
            {
                var m = AccessTools.Method(typeof(GameObject), n);
                if (m != null) yield return m;
            }
        }

        public static void Postfix(MethodBase __originalMethod, GameObject __instance, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null) return;
            try
            {
                string name = __originalMethod.Name;
                bool cap = name == "get_Itis" || name == "get_Ithas";
                string verbo = name.EndsWith("is", StringComparison.OrdinalIgnoreCase) ? "está" : "tem";
                string texto = PortugueseTokens.Sujeito(__instance) + PortugueseVerbs.ForObject(__instance, verbo, prependSpace: true);
                __result = PortugueseTokens.Capitalizar(texto, cap);
            }
            catch (Exception) { }
        }
    }

    // ---------------------------------------------------------------- "it does" (=x.it.does:verbo=)

    /// O original escreve "you"/"it" em inglês + verbo. Em pt-BR: "você/ele/ela/elu..." + verbo conjugado.
    [HarmonyPatch(typeof(GameObjectReplacers), nameof(GameObjectReplacers.ItDoes))]
    public static class ItDoesPatch
    {
        public static bool Prefix(VariableContext Context, GameObject Object)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Object == null || Context == null) return true;
            try
            {
                string verb = Context.Parameters.Count >= 1 ? Context.Parameters[0] : Context.Default;
                if (string.IsNullOrEmpty(verb) || PortugueseVerbs.LooksEnglish(verb)) return true;
                Context.Value.Append(PortugueseTokens.Sujeito(Object))
                    .Append(PortugueseVerbs.ForObject(Object, verb, prependSpace: true));
                if (Context.Capitalize) Translator.InitUpper(Context.Value);
                return false;
            }
            catch (Exception)
            {
                return true;
            }
        }
    }

    // ---------------------------------------------------------------- Demonstrativos (this/that)

    /// =x.this=, =x.that=, =x.this.they=, =x.that.them=... → este/esta/estu/estes/estas, aquele/aquela/aquelu...;
    /// quando o original devolve um pronome pessoal (you/she/he/they), devolve o pronome em português.
    [HarmonyPatch]
    public static class DemonstrativePatch
    {
        private static readonly string[] Metodos =
        {
            "IndicativeProximal", "IndicativeProximalSubjective", "IndicativeProximalObjective",
            "IndicativeDistal", "IndicativeDistalSubjective", "IndicativeDistalObjective"
        };

        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods()
        {
            foreach (var m in typeof(GameObjectReplacers).GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            {
                if (Array.IndexOf(Metodos, m.Name) < 0 || m.ReturnType != typeof(string)) continue;
                var ps = m.GetParameters();
                if (ps.Length == 2 && ps[1].ParameterType == typeof(GameObject)) yield return m;
            }
        }

        public static void Postfix(MethodBase __originalMethod, GameObject Object, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Object == null || string.IsNullOrEmpty(__result)) return;
            try
            {
                bool cap = PortugueseTokens.StartsUpper(__result);
                string en = __result.Trim().ToLowerInvariant();
                bool proximal = __originalMethod.Name.StartsWith("IndicativeProximal");
                string pt;
                if (en == "this" || en == "these" || en == "that" || en == "those")
                {
                    GeneroPT g = PortugueseGender.Classify(Object);
                    pt = proximal
                        ? PortugueseGender.Pick(g, "este", "esta", "estu", "estu", "isto", "estes", "estas", "estus")
                        : PortugueseGender.Pick(g, "aquele", "aquela", "aquelu", "aquelu", "aquilo", "aqueles", "aquelas", "aquelus");
                }
                else
                {
                    pt = PortugueseTokens.Sujeito(Object); // pronome pessoal (you/she/he/they...)
                }
                __result = PortugueseTokens.Capitalizar(pt, cap);
            }
            catch (Exception) { }
        }
    }

    // ---------------------------------------------------------------- "one of those"

    [HarmonyPatch(typeof(GameObjectReplacers), nameof(GameObjectReplacers.PhraseOneOfThose))]
    public static class OneOfThosePatch
    {
        public static void Postfix(VariableContext Context, GameObject Object, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Object == null) return;
            try
            {
                string pt;
                if (Object.IsMassNoun(AsIfKnown: true)) pt = "um pouco disso";
                else if (Object.IsPlural) pt = "um conjunto desses";
                else
                {
                    TranslatorPortuguese.ResolveGenderAndNumber(Object, null, out bool fem, out bool _);
                    pt = fem ? "uma dessas" : "um desses";
                }
                __result = PortugueseTokens.Capitalizar(pt, Context != null && Context.Capitalize);
            }
            catch (Exception) { }
        }
    }

    // ---------------------------------------------------------------- "its item" (=x.its.item#objeto=)

    /// "his quills" → "seus espinhos": o possessivo concorda com o objeto possuído (gênero e número).
    [HarmonyPatch(typeof(GameObjectReplacers), nameof(GameObjectReplacers.PossessivePronounItem))]
    public static class PossessiveItemPatch
    {
        public static void Postfix(VariableContext Context, GameObject Possessor, GameObject Item, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Item == null || Context == null) return;
            try
            {
                string nome = Item.GetDisplayName(
                    AsIfKnown: Context.HasParameter("asIfKnown"),
                    WithoutTitles: !Context.HasParameter("withTitles"),
                    Short: true,
                    IncludeAdjunctNoun: Context.HasParameter("includeAdjunctNoun"));
                TranslatorPortuguese.ResolveGenderAndNumber(Item, null, out bool fem, out bool plural);
                string poss = fem ? (plural ? "suas" : "sua") : (plural ? "seus" : "seu");
                __result = PortugueseTokens.Capitalizar(poss, Context.Capitalize) + " " + nome;
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// =x.a.number= ("a 15", "an 8"): em português o número vai sem artigo ("15% de chance"). Sem este patch saía
    /// "a 15% de chance" / "an 8% de chance" (Grammar.AOrAnBeforeNumber é só inglês).
    /// </summary>
    [HarmonyPatch]
    public static class PortugueseNumberWithArticlePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(NumberReplacers), "GetNumberWithArticle", new[] { typeof(VariableContext), typeof(int) });

        public static bool Prefix(VariableContext Context, int Number)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return true;
            Context.Value.Append(Number);
            return false;
        }
    }
}
