using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text.RegularExpressions;
using HarmonyLib;
using XRL;
using XRL.World;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Linhas de regra da descrição de itens escritas fixas no código, sem passar pela tabela de strings
    /// (ex.: "This item's AV and DV modifiers are being averaged across all body parts of the same type.").
    /// Todas chegam por Extensions.AppendRules(texto): o texto passa pela tabela "Regra de Item"
    /// (Base/Strings.Fixas.Manual.xml), no formato das mensagens fixas (* → {1}). Texto já em português não casa e passa.
    /// </summary>
    [HarmonyPatch]
    public static class PortugueseItemRulesPatch
    {
        private static readonly TabelaDePadroes Tabela = new TabelaDePadroes("Regra de Item") { RegistraLinhas = false };

        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods() =>
            AccessTools.GetDeclaredMethods(typeof(XRL.Extensions)).Where(m =>
            {
                if (m.Name != "AppendRules") return false;
                var p = m.GetParameters();
                return p.Length >= 2 && p[1].ParameterType == typeof(string);
            });

        public static void Prefix(ref string Text)
        {
            if (string.IsNullOrEmpty(Text) || !PortugueseGrammarHelper.IsPortugueseActive) return;
            if (Tabela.TentarTraduzir(Text, null, out string pt)) Text = pt;
        }
    }

    /// <summary>
    /// Strings._S devolve o texto da tabela SEM processar tokens (só _T processa). Quando o original não tem token e a
    /// tradução usa =player.gen:o:a:e=, a marca aparecia crua ("Você é transportad=player.gen:o:a:e=!").
    /// Aqui só esse token é resolvido; se o original já tem tokens, quem chamou os processa depois.
    /// </summary>
    [HarmonyPatch]
    public static class PortuguesePlainStringGenderPatch
    {
        private static readonly Regex Token = new Regex(@"=player\.gen:([^=]*)=", RegexOptions.Compiled);

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(XRL.Language.Strings), "_S", new[] { typeof(string), typeof(string) });

        public static void Postfix(string ID, ref string __result)
        {
            if (__result == null || __result.IndexOf("=player.gen:", StringComparison.Ordinal) < 0) return;
            if (ID == null || ID.IndexOf('=') >= 0 || !PortugueseGrammarHelper.IsPortugueseActive) return;
            __result = Token.Replace(__result, m => PortugueseConcordReplacer.Escolher(m.Groups[1].Value.Split(':'), The.Player));
        }
    }

    /// <summary>
    /// Humores (ElementalJelly) e pan-humor (Panhumor) renomeiam os pseudópodes no código conforme o elemento
    /// ("flaming/hoary/acidic/sparking pseudopod"), por cima do nome traduzido no XML.
    /// </summary>
    [HarmonyPatch]
    public static class PortuguesePseudopodNamePatch
    {
        private static readonly string[][] Nomes =
        {
            new[] { "flaming pseudopod", "pseudópode flamejante" },
            new[] { "hoary pseudopod", "pseudópode gélido" },
            new[] { "acidic pseudopod", "pseudópode ácido" },
            new[] { "sparking pseudopod", "pseudópode faiscante" },
        };

        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods() =>
            new[] { "XRL.World.Parts.ElementalJelly", "XRL.World.Parts.Panhumor" }
                .Select(t => AccessTools.TypeByName(t))
                .Where(t => t != null)
                .Select(t => (MethodBase)AccessTools.Method(t, "SetupPod", new[] { typeof(GameObject) }))
                .Where(m => m != null);

        public static void Postfix(GameObject obj)
        {
            if (obj?.Render == null || !PortugueseGrammarHelper.IsPortugueseActive) return;
            obj.Render.DisplayName = Traduzir(obj.Render.DisplayName);
        }

        /// Usado também por PortugueseDescriptionBuilder, para criaturas já gravadas em saves com o nome inglês.
        internal static string Traduzir(string s)
        {
            if (string.IsNullOrEmpty(s) || s.IndexOf(" pseudopod", StringComparison.Ordinal) < 0) return s;
            foreach (var n in Nomes) s = s.Replace(n[0], n[1]);
            return s;
        }
    }
}
