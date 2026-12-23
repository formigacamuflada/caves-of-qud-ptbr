using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using HarmonyLib;
using Qud.API;
using Qud.UI;
using XRL;
using XRL.UI;
using XRL.UI.Framework;
using XRL.World;
using XRL.World.Parts;
using XRL.World.Text;
using XRL.World.Text.Attributes;
using XRL.World.Text.Delegates;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Formatação de nomes de facções com artigo em português (o/a/os/as/ês)
    /// para facções marcadas com FormatWithArticle="true" em Factions.xml / ChiliadFactions.xml
    /// e facções procedurais (cultos de sultão, vilas, etc.).
    /// </summary>
    public static class PortugueseFactionHelper
    {
        private static readonly Dictionary<string, string> ArtigosPorFaccao = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // Factions.xml
            { "Joppa", "os " },
            { "Kyakukya", "os " },
            { "Ezra", "os " },
            { "Naphtaali", "a " },
            { "Issachari", "a " },
            { "Hindren", "os " },
            { "Mopango", "ês " },
            { "Girsh", "os " },
            { "Barathrumites", "os " },
            { "Consortium", "o " },
            { "Templar", "os " },
            { "Mechanimists", "os " },
            { "Gyre Wights", "os " },
            { "Mamon", "os " },
            { "Seekers", "os " },
            { "Wardens", "a " },
            { "Merchants", "a " },
            { "Farmers", "a " },
            { "Resheph", "o " },
            { "Daughters", "as " },
            { "YdFreehold", "os " },
            // ChiliadFactions.xml
            { "Yanshufim", "os " },
            { "Knight Liminal", "os " },
            { "Quetzal Council", "o " },
            { "Chiliad Mamon", "os " }
        };

        private static readonly string[] PrefixosFemininos =
        {
            "Linhagem ", "Ordem ", "Seita ", "Irmandade ", "Casa ", "Igreja ",
            "Liga ", "Aliança ", "Congregação ", "Comunidade ", "Sociedade ",
            "Guarda ", "Tribo ", "Legião ", "Família ", "Confraria ",
            "Assembleia ", "Corte ", "Guilda ", "Fraternidade ", "Escola ",
            "Facção ", "Fé ", "Casta ", "Hoste ", "Falange ", "Tropa ",
            "Estirpe ", "Dinastia ", "Sina ", "Companhia ", "Alcatéia ", "Alcateia ",
            "Horda ", "Coorte ", "Cruzada ", "Diáspora ", "Frente "
        };

        public static string GetArticle(Faction faction)
        {
            if (faction == null || !faction.FormatWithArticle)
                return "";

            if (!string.IsNullOrEmpty(faction.Name) && ArtigosPorFaccao.TryGetValue(faction.Name, out var art))
                return art;

            string display = faction.DisplayName ?? "";
            if (!string.IsNullOrEmpty(display))
            {
                // Já começa com artigo explícito?
                if (display.StartsWith("o ", StringComparison.OrdinalIgnoreCase) ||
                    display.StartsWith("a ", StringComparison.OrdinalIgnoreCase) ||
                    display.StartsWith("os ", StringComparison.OrdinalIgnoreCase) ||
                    display.StartsWith("as ", StringComparison.OrdinalIgnoreCase) ||
                    display.StartsWith("ês ", StringComparison.OrdinalIgnoreCase))
                {
                    return "";
                }

                // Detectar substantivos femininos comuns em facções procedurais (cultos, casas, ordens...)
                foreach (var pref in PrefixosFemininos)
                {
                    if (display.StartsWith(pref, StringComparison.OrdinalIgnoreCase))
                        return faction.Plural ? "as " : "a ";
                }

                // Fallback pela primeira palavra via TranslatorPortuguese
                TranslatorPortuguese.ResolveGenderAndNumber(null, display, out bool isFem, out bool _);
                if (isFem)
                    return faction.Plural ? "as " : "a ";
            }

            return faction.Plural ? "os " : "o ";
        }

        public static string FormatName(Faction faction)
        {
            if (faction == null)
                return "";
            return GetArticle(faction) + (faction.DisplayName ?? faction.Name ?? "");
        }

        public static string StripArticle(string text)
        {
            if (string.IsNullOrEmpty(text))
                return text;

            foreach (var prefix in new[] { "the ", "The ", "os ", "Os ", "as ", "As ", "ês ", "Ês ", "o ", "O ", "a ", "A " })
            {
                if (text.StartsWith(prefix, StringComparison.Ordinal))
                    return text.Substring(prefix.Length);
            }
            return text;
        }
    }

    /// <summary>
    /// Corrige um bug do carregador original do jogo (Factions.HandleFactionNode, linha 584):
    /// ao mesclar Factions.xml de tradução (Lang="pt-BR") sem atributo Parent,
    /// `faction.Parent = Reader.ParseAttribute&lt;string&gt;("Parent")` sobrescreve Parent com null.
    /// Este patch preserva o Parent anterior quando o XML de tradução não o especifica.
    /// </summary>
    [HarmonyPatch]
    public static class FactionsHandleFactionNodeParentFixPatch
    {
        public sealed class SavedParent
        {
            public string FactionName;
            public string Parent;
        }

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(Factions), "HandleFactionNode", new[] { typeof(XmlDataHelper) });
        }

        public static void Prefix(XmlDataHelper Reader, out SavedParent __state)
        {
            __state = null;
            if (Reader == null)
                return;

            try
            {
                if (Reader.HasAttribute("Parent"))
                    return;

                string name = Reader.GetAttribute("Name");
                if (string.IsNullOrEmpty(name))
                    return;

                Faction existing = Factions.GetIfExists(name);
                if (existing != null && !string.IsNullOrEmpty(existing.Parent))
                {
                    __state = new SavedParent { FactionName = name, Parent = existing.Parent };
                }
            }
            catch (Exception) { }
        }

        public static void Postfix(SavedParent __state)
        {
            if (__state == null)
                return;

            try
            {
                Faction faction = Factions.GetIfExists(__state.FactionName);
                if (faction != null && string.IsNullOrEmpty(faction.Parent))
                {
                    faction.SetParent(__state.Parent);
                }
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class FactionGetFormattedNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(Faction), "GetFormattedName", Type.EmptyTypes);
        }

        public static bool Prefix(Faction __instance, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null)
                return true;

            __result = PortugueseFactionHelper.FormatName(__instance);
            return false;
        }
    }

    [HarmonyPatch]
    public static class FactionGetFormattedGroupNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(Faction), "GetFormattedGroupName", new[] { typeof(string) });
        }

        public static void Postfix(ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
                return;

            __result = PortugueseFactionHelper.StripArticle(__result);
        }
    }

    [HarmonyPatch]
    public static class FactionReplacerFormattedNameColorPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(
                typeof(FactionReplacers),
                "FormattedNameColor",
                new[] { typeof(VariableContext), typeof(Faction), typeof(string) });
        }

        public static bool Prefix(VariableContext Context, Faction Faction, string Color)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Context == null || Faction == null)
                return true;

            string article = PortugueseFactionHelper.GetArticle(Faction);
            string display = Faction.DisplayName ?? Faction.Name ?? "";

            if (Context.Capitalize)
            {
                if (!string.IsNullOrEmpty(article))
                    article = char.ToUpper(article[0]) + article.Substring(1);
                else if (!string.IsNullOrEmpty(display))
                    display = char.ToUpper(display[0]) + display.Substring(1);
            }

            if (!string.IsNullOrEmpty(article))
                Context.Value.Append(article);

            if (!string.IsNullOrEmpty(Color))
            {
                Context.Value.Append("{{").Append(Color).Append('|').Append(display).Append("}}");
            }
            else
            {
                Context.Value.Append(display);
            }

            return false;
        }
    }

    /// <summary>
    /// Localiza HistoryAPI.GetSultanTerm() ("sultan" -> "sultão") quando pt-BR está ativo,
    /// corrigindo =sultanTerm= e =sultanTerm|plural= ("sultões") em facções, segredos e história.
    /// </summary>
    [HarmonyPatch]
    public static class HistoryAPIGetSultanTermPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(HistoryAPI), "GetSultanTerm", Type.EmptyTypes);
        }

        public static void Postfix(ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
                return;

            if (string.Equals(__result, "sultan", StringComparison.Ordinal))
                __result = "sultão";
            else if (string.Equals(__result, "Sultan", StringComparison.Ordinal))
                __result = "Sultão";
        }
    }

    /// <summary>
    /// Substitui o pós-processador `|article` (que chamava Grammar.A -> "a"/"an" em inglês)
    /// por artigo indefinido em português ("um"/"uma") conforme o gênero da primeira palavra.
    /// Corrige "an asa diáfana" -> "uma asa diáfana" em HistorySpice e mensagens procedurais.
    /// </summary>
    [HarmonyPatch]
    public static class PostProcessorArticlePortuguesePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(PostProcessors), "Article", new[] { typeof(VariableContext) });
        }

        public static bool Prefix(VariableContext Context)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Context == null)
                return true;

            string raw = Context.Value.ToString();
            if (string.IsNullOrEmpty(raw))
                return false;

            string trimmed = raw.TrimStart();
            // Não duplicar se já começar com artigo indefinido/definido em português
            if (trimmed.StartsWith("um ", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("uma ", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("uns ", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("umas ", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("o ", StringComparison.OrdinalIgnoreCase) ||
                trimmed.StartsWith("a ", StringComparison.OrdinalIgnoreCase))
            {
                return false;
            }

            TranslatorPortuguese.ResolveGenderAndNumber(null, trimmed, out bool isFem, out bool isPlur);
            string art = isPlur ? (isFem ? "umas " : "uns ") : (isFem ? "uma " : "um ");
            if (Context.Capitalize)
                art = char.ToUpper(art[0]) + art.Substring(1);

            Context.Value.Clear();
            Context.Value.Append(art).Append(raw);
            return false;
        }
    }

    /// <summary>
    /// Sobrescreve o token `=sultanTerm=` oficialmente em pt-BR (evita inlining de HistoryAPI.GetSultanTerm),
    /// garantindo "sultão"/"Sultão" e plural "sultões" em segredos de facções, santuários e história.
    /// </summary>
    [HasVariableReplacer(Lang = "pt-BR", Override = true)]
    public static class PortugueseSultanTermReplacer
    {
        [VariableReplacer("sultanTerm", Capitalization = true)]
        public static void SultanTerm(VariableContext Context)
        {
            string term = HistoryAPI.GetSultanTerm();
            if (string.Equals(term, "sultan", StringComparison.OrdinalIgnoreCase))
                term = "sultão";
            if (!string.IsNullOrEmpty(term) && Context.Capitalize)
                term = char.ToUpper(term[0]) + term.Substring(1);
            Context.Value.Append(term);
        }
    }

    /// <summary>
    /// Aplica contrações em GivesRep.AppendReputationDescription (inclusive através de tags de cor:
    /// "por {{C|o Consórcio de Phyta}}" -> "pelo {{C|Consórcio de Phyta}}",
    /// "por {{C|os aldeões de Qabakh}}" -> "pelos {{C|aldeões de Qabakh}}").
    /// </summary>
    [HarmonyPatch]
    public static class GivesRepContractionsPatch
    {
        private static readonly Regex PorCorArtigoRegex = new Regex(
            @"\bpor (\{\{[^|}]+\|)(os |as |o |a )",
            RegexOptions.Compiled);

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(GivesRep), "AppendReputationDescription", new[] { typeof(TextBuilder) });
        }

        public static void Postfix(TextBuilder SB)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || SB == null || SB.Length == 0)
                return;

            string text = SB.ToString();
            string updated = PorCorArtigoRegex.Replace(text, m =>
            {
                string tag = m.Groups[1].Value;
                string art = m.Groups[2].Value;
                if (art == "os ") return "pelos " + tag;
                if (art == "as ") return "pelas " + tag;
                if (art == "o ") return "pelo " + tag;
                if (art == "a ") return "pela " + tag;
                return m.Value;
            });
            updated = PortugueseGrammarHelper.ApplyContractions(updated);
            if (!string.Equals(updated, text, StringComparison.Ordinal))
            {
                SB.Clear();
                SB.Append(updated);
            }
        }
    }

    /// <summary>
    /// Traduz JournalScreen.GetSultansDisplayName() para "Histórias de Sultões" em pt-BR,
    /// corrigindo o popup "Você anota esta informação na seção Histórias de Sultões > Resheph do seu diário."
    /// </summary>
    [HarmonyPatch]
    public static class JournalScreenGetSultansDisplayNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(JournalScreen), "GetSultansDisplayName", Type.EmptyTypes);
        }

        public static void Postfix(ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
                return;

            if (__result.StartsWith("Sultan Histories", StringComparison.OrdinalIgnoreCase) ||
                __result.StartsWith("Sultão Histories", StringComparison.OrdinalIgnoreCase) ||
                __result.StartsWith("sultão Histories", StringComparison.OrdinalIgnoreCase))
            {
                __result = "Histórias de Sultões";
            }
        }
    }

    /// <summary>
    /// Aplica contrações obrigatórias em português ("por os" -> "pelos", "de o" -> "do", etc.)
    /// diretamente nas linhas renderizadas do Diário (JournalLine.setData), corrigindo
    /// "-conhecido por os aldeões de Joppa" -> "-conhecido pelos aldeões de Joppa".
    /// </summary>
    [HarmonyPatch]
    public static class JournalLineSetDataContractionsPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(JournalLine), "setData", new[] { typeof(FrameworkDataElement) });
        }

        public static void Postfix(JournalLine __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null || __instance.text == null)
                return;

            string cur = __instance.text.text;
            if (string.IsNullOrEmpty(cur))
                return;

            string updated = PortugueseGrammarHelper.ApplyContractions(cur);
            if (!string.Equals(updated, cur, StringComparison.Ordinal))
            {
                __instance.text.SetText(updated);
            }
        }
    }
}
