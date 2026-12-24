using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using HarmonyLib;
using HistoryKit;
using Qud.API;
using Qud.UI;
using XRL;
using XRL.UI;
using XRL.UI.Framework;
using XRL.World;
using XRL.World.Parts;
using XRL.World.Parts.Skill;
using XRL.World.Skills;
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

    /// <summary>
    /// Traduz pronomes ingleses ("he"/"she"/"they", "him"/"her"/"them", "his"/"their")
    /// ao expandir `=spice.entity:subjectPronoun=` / `objectPronoun` / `possessivePronoun`
    /// sem alterar HistoricEntitySnapshot.GetProperty (preserva checagens internas como BornAsHeir).
    /// </summary>
    [HarmonyPatch]
    public static class HistoricStringExpanderPronounPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(
                typeof(HistoricStringExpander),
                "DelegateExpandQuery",
                new[] { typeof(SpiceContext), typeof(string[]) });
        }

        public static void Postfix(string[] Strings, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result) || Strings == null || Strings.Length < 2)
                return;

            string key = Strings[Strings.Length - 1];
            if (key == "subjectPronoun")
            {
                if (string.Equals(__result, "he", StringComparison.OrdinalIgnoreCase)) __result = "ele";
                else if (string.Equals(__result, "she", StringComparison.OrdinalIgnoreCase)) __result = "ela";
                else if (string.Equals(__result, "they", StringComparison.OrdinalIgnoreCase)) __result = "elu";
                else if (string.Equals(__result, "ey", StringComparison.OrdinalIgnoreCase)) __result = "ile";
                else if (string.Equals(__result, "xe", StringComparison.OrdinalIgnoreCase)) __result = "ilu";
                else if (string.Equals(__result, "it", StringComparison.OrdinalIgnoreCase)) __result = "ilo";
            }
            else if (key == "objectPronoun")
            {
                if (string.Equals(__result, "him", StringComparison.OrdinalIgnoreCase)) __result = "ele";
                else if (string.Equals(__result, "her", StringComparison.OrdinalIgnoreCase)) __result = "ela";
                else if (string.Equals(__result, "them", StringComparison.OrdinalIgnoreCase)) __result = "elu";
                else if (string.Equals(__result, "em", StringComparison.OrdinalIgnoreCase)) __result = "ile";
                else if (string.Equals(__result, "xem", StringComparison.OrdinalIgnoreCase)) __result = "ilu";
                else if (string.Equals(__result, "it", StringComparison.OrdinalIgnoreCase)) __result = "ilo";
            }
            else if (key == "possessivePronoun")
            {
                if (string.Equals(__result, "his", StringComparison.OrdinalIgnoreCase)) __result = "seu";
                else if (string.Equals(__result, "her", StringComparison.OrdinalIgnoreCase)) __result = "sua";
                else if (string.Equals(__result, "their", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(__result, "eir", StringComparison.OrdinalIgnoreCase) ||
                         string.Equals(__result, "xyr", StringComparison.OrdinalIgnoreCase)) __result = "sue";
                else if (string.Equals(__result, "its", StringComparison.OrdinalIgnoreCase)) __result = "sui";
            }
        }
    }

    /// <summary>
    /// Localiza MissileWeapon.GetDetailedStats() (hardcoded em inglês no jogo base):
    /// Weapon Class, Accuracy, Multiple ammo/projectiles, Spray fire, -25 move speed e bônus de penetração.
    /// </summary>
    [HarmonyPatch]
    public static class MissileWeaponDetailedStatsPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(MissileWeapon), "GetDetailedStats", Type.EmptyTypes);
        }

        public static void Postfix(ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
                return;

            string s = __result;
            s = s.Replace("\nWeapon Class: Pistol", "\nClasse da Arma: Pistola");
            s = s.Replace("\nWeapon Class: Bows && Rifles", "\nClasse da Arma: Arco e Fuzil");
            s = s.Replace("\nWeapon Class: Heavy Weapon", "\nClasse da Arma: Arma Pesada");
            s = s.Replace("\nWeapon Class: ", "\nClasse da Arma: ");

            s = s.Replace("\nAccuracy: Very High", "\nPrecisão: Muito Alta");
            s = s.Replace("\nAccuracy: High", "\nPrecisão: Alta");
            s = s.Replace("\nAccuracy: Medium", "\nPrecisão: Média");
            s = s.Replace("\nAccuracy: Very Low", "\nPrecisão: Muito Baixa");
            s = s.Replace("\nAccuracy: Low", "\nPrecisão: Baixa");

            s = s.Replace("\nMultiple ammo used per shot: ", "\nMunição consumida por disparo: ");
            s = s.Replace("\nMultiple projectiles per shot: ", "\nProjéteis por disparo: ");
            s = s.Replace(
                "\nSpray fire: This item can be fired while adjacent to multiple enemies without risk of the shot going wild.",
                "\nDisparo em leque: este item pode ser disparado adjacente a vários inimigos sem risco de o tiro sair descontrolado.");
            s = s.Replace("\n-25 move speed", "\n-25 de Velocidade de Movimento");
            s = s.Replace(
                "\nProjectiles fired with this weapon receive bonus penetration based on the wielder's Strength.",
                "\nProjéteis disparados com esta arma recebem bônus de penetração com base na Força do portador.");
            s = s.Replace(
                "\nProjectiles fired with this weapon receive bonus penetration based on the wielder's Agility.",
                "\nProjéteis disparados com esta arma recebem bônus de penetração com base na Agilidade do portador.");
            s = s.Replace(
                "\nProjectiles fired with this weapon receive bonus penetration based on the wielder's ",
                "\nProjéteis disparados com esta arma recebem bônus de penetração com base em ");

            __result = s;
        }
    }

    /// <summary>
    /// Corrige SkillReplacers.SkillName(VariableContext, BaseSkill) para devolver o nome localizado
    /// de Skills.xml (ex.: "Amputar Membro" em vez de "Amputate Limb" ao aprender perícia por livro/relíquia).
    /// </summary>
    [HarmonyPatch]
    public static class SkillReplacerBaseSkillNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(SkillReplacers), "SkillName", new[] { typeof(VariableContext), typeof(BaseSkill) });
        }

        public static void Postfix(BaseSkill Skill, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Skill == null)
                return;

            try
            {
                string localized = SkillFactory.GetSkillOrPowerName(Skill.Name);
                if (!string.IsNullOrEmpty(localized) && !string.Equals(localized, Skill.Name, StringComparison.Ordinal))
                    __result = localized;
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Corrige o DisplayName hardcoded "miner mk I/II/III" e "bomber mk I/II/III" em Miner.SetupMinerConfiguration.
    /// </summary>
    [HarmonyPatch]
    public static class MinerDisplayNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(Miner), "SetupMinerConfiguration", Type.EmptyTypes);
        }

        public static void Postfix(Miner __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance?.ParentObject?.Render == null)
                return;

            string dn = __instance.ParentObject.Render.DisplayName;
            if (string.IsNullOrEmpty(dn))
                return;

            if (dn.Contains("miner mk "))
                __instance.ParentObject.Render.DisplayName = dn.Replace("miner mk ", "minadora Mk ");
            else if (dn.Contains("bomber mk "))
                __instance.ParentObject.Render.DisplayName = dn.Replace("bomber mk ", "bombardeira Mk ");
        }
    }

    /// <summary>
    /// Traduz os verbos ingleses passados a GameObject.ConfirmUseImportant
    /// (ex.: Verb="use", Extra="up" -> "consumir", ""; "drop" -> "largar"; "eat" -> "comer"; "donate" -> "doar").
    /// </summary>
    [HarmonyPatch]
    public static class ConfirmUseImportantVerbPatch
    {
        private static readonly Dictionary<string, string> VerbosPT = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "use", "usar" },
            { "drop", "largar" },
            { "eat", "comer" },
            { "drink", "beber" },
            { "donate", "doar" },
            { "butcher", "esquartejar" },
            { "load", "carregar" },
            { "sell", "vender" },
            { "trade", "trocar" },
            { "give", "dar" },
            { "offer", "oferecer" },
            { "disassemble", "desmontar" },
            { "apply", "aplicar" },
            { "equip", "equipar" },
            { "throw", "arremessar" },
            { "preserve", "conservar" },
            { "destroy", "destruir" },
            { "consume", "consumir" },
            { "sacrifice", "sacrificar" }
        };

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(
                typeof(GameObject),
                "ConfirmUseImportant",
                new[] { typeof(GameObject), typeof(string), typeof(string), typeof(int) });
        }

        public static void Prefix(ref string Verb, ref string Extra)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive)
                return;

            if (string.Equals(Verb, "use", StringComparison.OrdinalIgnoreCase) &&
                string.Equals(Extra, "up", StringComparison.OrdinalIgnoreCase))
            {
                Verb = "consumir";
                Extra = null;
                return;
            }

            if (!string.IsNullOrEmpty(Verb) && VerbosPT.TryGetValue(Verb, out var pt))
            {
                Verb = pt;
            }
        }
    }

    /// <summary>
    /// Traduz nomes de atributos em inglês em PowerEntryRequirement.Render (ex.: "15 Intelligence" -> "15 Inteligência").
    /// </summary>
    [HarmonyPatch]
    public static class PowerEntryRequirementRenderPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(PowerEntryRequirement), "Render", new[] { typeof(GameObject), typeof(StringBuilder) });
        }

        public static void Postfix(StringBuilder sb)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || sb == null || sb.Length == 0)
                return;

            sb.Replace("Strength", "Força");
            sb.Replace("Agility", "Agilidade");
            sb.Replace("Toughness", "Vigor");
            sb.Replace("Intelligence", "Inteligência");
            sb.Replace("Willpower", "Vontade");
        }
    }

    /// <summary>
    /// Corrige dois bugs do jogo base na tela de Perícias (SPNode.cs:237 e SkillsAndPowersScreen.cs:179):
    /// 1. Pré-requisitos de poder em SPNode.ModernUIText usavam Entry.Name em vez de Entry.GetDisplayName() (ex.: "Disassemble" -> "Desmontar").
    /// 2. O popup de compra passava node.Power.Name em vez de GetDisplayName() (ex.: "Butchery" -> "Açougue").
    /// </summary>
    public static class PortugueseSkillDisplayHelper
    {
        private static Dictionary<string, string> _englishToPt;

        private static Dictionary<string, string> GetMap()
        {
            if (_englishToPt != null)
                return _englishToPt;

            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
            try
            {
                var factory = SkillFactory.Factory;
                if (factory != null)
                {
                    foreach (var skill in factory.SkillList.Values)
                    {
                        if (skill == null) continue;
                        string dn = skill.GetDisplayName();
                        if (!string.IsNullOrEmpty(skill.Name) && !string.IsNullOrEmpty(dn) && !string.Equals(skill.Name, dn, StringComparison.Ordinal))
                            map[skill.Name] = dn;
                        if (skill.Powers != null)
                        {
                            foreach (var power in skill.Powers.Values)
                            {
                                if (power == null) continue;
                                string pdn = power.GetDisplayName();
                                if (!string.IsNullOrEmpty(power.Name) && !string.IsNullOrEmpty(pdn) && !string.Equals(power.Name, pdn, StringComparison.Ordinal))
                                    map[power.Name] = pdn;
                            }
                        }
                    }
                }
            }
            catch (Exception) { }

            if (map.Count > 0)
                _englishToPt = map;
            return map;
        }

        public static string TranslateSkillOrPowerName(string englishName)
        {
            if (string.IsNullOrEmpty(englishName))
                return englishName;
            var map = GetMap();
            return map.TryGetValue(englishName, out var pt) ? pt : englishName;
        }
    }

    [HarmonyPatch]
    public static class SPNodeModernUITextPatch
    {
        private static readonly Regex ColoredTokenRegex = new Regex(@"(\{\{[GR]\|)([^{}|]+)(\}\})", RegexOptions.Compiled);

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(SPNode), "ModernUIText", new[] { typeof(GameObject) });
        }

        public static void Postfix(ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
                return;

            string s = __result;
            s = s.Replace("Strength", "Força")
                 .Replace("Agility", "Agilidade")
                 .Replace("Toughness", "Vigor")
                 .Replace("Intelligence", "Inteligência")
                 .Replace("Willpower", "Vontade");

            s = ColoredTokenRegex.Replace(s, m =>
            {
                string inner = m.Groups[2].Value;
                string pt = PortugueseSkillDisplayHelper.TranslateSkillOrPowerName(inner);
                return m.Groups[1].Value + pt + m.Groups[3].Value;
            });

            __result = s;
        }
    }

    [HarmonyPatch]
    public static class SkillPurchaseConfirmNamePatch
    {
        private static readonly Regex BuyConfirmRegex = new Regex(
            @"^(Tem certeza de que deseja comprar )(.+?)( por \{\{C\|)",
            RegexOptions.Compiled);

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(
                typeof(Popup),
                nameof(Popup.ShowYesNo),
                new[] { typeof(string), typeof(string), typeof(bool), typeof(DialogResult), typeof(Action<DialogResult>) });
        }

        public static void Prefix(ref string Message)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(Message))
                return;

            if (Message.StartsWith("Tem certeza de que deseja comprar ", StringComparison.Ordinal))
            {
                Message = BuyConfirmRegex.Replace(Message, m =>
                    m.Groups[1].Value +
                    PortugueseSkillDisplayHelper.TranslateSkillOrPowerName(m.Groups[2].Value) +
                    m.Groups[3].Value);
            }
        }
    }

    /// <summary>
    /// Aplica contrações obrigatórias em português ("por os" -> "pelos", "de o" -> "do", etc.)
    /// nas inscrições geradas por Tombstone.GetInscription() antes do enquadramento ASCII da lápide
    /// (=engraving|tombstone=), preservando o alinhamento exato das bordas.
    /// Também corrige lápides já gravadas em saves antigos ao inspecioná-las.
    /// </summary>
    [HarmonyPatch]
    public static class TombstoneGetInscriptionContractionsPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(Tombstone), nameof(Tombstone.GetInscription), Type.EmptyTypes);
        }

        public static void Postfix(Tombstone __instance, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
                return;

            string updated = PortugueseGrammarHelper.ApplyContractions(__result);
            if (!string.Equals(updated, __result, StringComparison.Ordinal))
            {
                __result = updated;
                if (__instance != null)
                    __instance.Inscription = updated;
            }
        }
    }

    [HarmonyPatch]
    public static class TombstoneShortDescriptionContractionsPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(
                typeof(Tombstone),
                nameof(Tombstone.HandleEvent),
                new[] { typeof(GetShortDescriptionEvent) });
        }

        public static void Prefix(Tombstone __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null || string.IsNullOrEmpty(__instance.Inscription))
                return;

            string updated = PortugueseGrammarHelper.ApplyContractions(__instance.Inscription);
            if (!string.Equals(updated, __instance.Inscription, StringComparison.Ordinal))
            {
                __instance.Inscription = updated;
                __instance.BoxRendered = null;
            }
        }
    }

    /// <summary>
    /// Traduz o nome hardcoded "shrine to <sultão>" atribuído em SultanShrine.ShrineInitialize()
    /// e VillageCoda.SetStatueVisuals() para "santuário de <sultão>", incluindo correção de
    /// santuários já gravados em saves antigos ao atualizar pontos de interesse / inspeção.
    /// </summary>
    public static class PortugueseShrineHelper
    {
        public static void FixShrineDisplayName(GameObject obj)
        {
            if (obj?.Render == null) return;
            string name = obj.Render.DisplayName;
            if (!string.IsNullOrEmpty(name) && name.StartsWith("shrine to ", StringComparison.OrdinalIgnoreCase))
            {
                obj.Render.DisplayName = "santuário de " + name.Substring("shrine to ".Length);
            }
        }
    }

    [HarmonyPatch]
    public static class SultanShrineNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(SultanShrine), nameof(SultanShrine.ShrineInitialize), Type.EmptyTypes);
        }

        public static void Postfix(SultanShrine __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance?.ParentObject == null)
                return;

            PortugueseShrineHelper.FixShrineDisplayName(__instance.ParentObject);
        }
    }

    [HarmonyPatch]
    public static class SultanShrinePoiNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(
                typeof(SultanShrine),
                nameof(SultanShrine.HandleEvent),
                new[] { typeof(GetPointsOfInterestEvent) });
        }

        public static void Prefix(SultanShrine __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance?.ParentObject == null)
                return;

            PortugueseShrineHelper.FixShrineDisplayName(__instance.ParentObject);
        }
    }

    [HarmonyPatch]
    public static class VillageCodaStatueNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.ZoneBuilders.VillageCoda");
            return type == null ? null : AccessTools.Method(type, "SetStatueVisuals", new[] { typeof(GameObject) });
        }

        public static void Postfix(GameObject Object)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Object == null)
                return;

            PortugueseShrineHelper.FixShrineDisplayName(Object);
        }
    }
}
