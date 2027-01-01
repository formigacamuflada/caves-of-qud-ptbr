using System;
using System.Reflection;
using System.Text.RegularExpressions;
using HarmonyLib;
using XRL.World;
using XRL.World.Parts;
using XRL.World.Text.Attributes;
using XRL.World.Text.Delegates;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Pós-processadores próprios para nomes de lugar que entram no texto com o artigo junto:
    ///   =x|artigo=   → antepõe o artigo definido conforme a primeira palavra ("oficina" → "a oficina").
    ///   =x|prep:de=  → antepõe a preposição já contraída ("a oficina de Narem" → "da oficina de Narem").
    /// </summary>
    [HasVariableReplacer(Lang = "pt-BR")]
    public static class PortugueseLocationPostProcessors
    {
        [VariablePostProcessor(new string[] { "artigo" })]
        public static void Artigo(VariableContext Context)
        {
            string s = Context.Value.ToString();
            if (string.IsNullOrEmpty(s)) return;
            TranslatorPortuguese.ResolveGenderAndNumber(null, s, out bool fem, out bool plural);
            Context.Value.Clear();
            Context.Value.Append(fem ? (plural ? "as " : "a ") : (plural ? "os " : "o ")).Append(s);
        }

        [VariablePostProcessor(new string[] { "prep" })]
        public static void Prep(VariableContext Context)
        {
            if (Context.Parameters.Count == 0) return;
            string s = PortugueseGrammarHelper.ApplyContractions(Context.Parameters[0] + " " + Context.Value.ToString());
            Context.Value.Clear();
            Context.Value.Append(s);
        }
    }

    /// <summary>
    /// Covis de mercador: até a v1.0.1 o nome era sempre montado com "o" ("o oficina de Narem") e ficou gravado nos
    /// saves (notas do diário, nome e texto dos anúncios). Usado por ApplyContractions e pelos anúncios.
    /// </summary>
    public static class PortugueseLairNames
    {
        private static readonly Regex Errado = new Regex(
            @"\b(o|O|do|Do|no|No|ao|Ao|pelo|Pelo) (oficina|cozinha|destilaria) de\b", RegexOptions.Compiled);

        public static string Corrigir(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            if (s.IndexOf("o oficina", StringComparison.OrdinalIgnoreCase) < 0 &&
                s.IndexOf("o cozinha", StringComparison.OrdinalIgnoreCase) < 0 &&
                s.IndexOf("o destilaria", StringComparison.OrdinalIgnoreCase) < 0) return s;
            return Errado.Replace(s, m => Feminino(m.Groups[1].Value) + " " + m.Groups[2].Value + " de");
        }

        private static string Feminino(string artigo)
        {
            switch (artigo)
            {
                case "O": return "A";
                case "ao": return "à";
                case "Ao": return "À";
                default: return artigo.Substring(0, artigo.Length - 1) + "a";
            }
        }
    }

    /// <summary>Texto do anúncio de mercador ("Os melhores produtos em a oficina..." → "na oficina..."), novo ou já salvo.</summary>
    [HarmonyPatch]
    public static class MerchantAdvertisementTextPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(MerchantRevealer), "HandleEvent", new[] { typeof(InventoryActionEvent) });

        public static void Prefix(MerchantRevealer __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            __instance.bookText = PortugueseGrammarHelper.ApplyContractions(__instance.bookText);
        }
    }
}
