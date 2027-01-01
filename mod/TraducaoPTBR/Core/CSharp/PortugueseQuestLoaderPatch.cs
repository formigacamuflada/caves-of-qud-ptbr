using System;
using System.Collections.Generic;
using System.Globalization;
using System.Reflection;
using HarmonyLib;
using Qud.API;
using XRL;
using XRL.Language;
using XRL.UI;
using XRL.World;
using XRL.World.Anatomy;
using XRL.World.QuestManagers;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Corrige um bug do carregador original do jogo (QuestLoader.XMLParsing.HandleQuest):
    /// ao mesclar um arquivo Quests.xml de tradução (Lang="pt-BR"), HandleQuest recria
    /// currentQuest.StepsByID = new Dictionary&lt;string, QuestStep&gt;() e sobrescreve
    /// QuestGiverName / QuestGiverLocationName / QuestGiverLocationZoneID com null.
    /// Sem este patch, todas as etapas de missão perderiam XP, Optional, Hidden, Collapse e Value.
    /// </summary>
    [HarmonyPatch]
    public static class PortugueseQuestLoaderPatch
    {
        public sealed class SavedQuestState
        {
            public string Id;
            public Dictionary<string, QuestStep> StepsByID;
            public string QuestGiverName;
            public string QuestGiverLocationName;
            public string QuestGiverLocationZoneID;
        }

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(QuestLoader.XMLParsing), "HandleQuest", new[] { typeof(XmlDataHelper) });
        }

        public static void Prefix(QuestLoader.XMLParsing __instance, XmlDataHelper xml, out SavedQuestState __state)
        {
            __state = null;
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null || xml == null)
                return;

            try
            {
                string id = xml.GetAttribute("ID");
                if (string.IsNullOrEmpty(id))
                    id = xml.GetAttribute("Name");
                if (string.IsNullOrEmpty(id))
                    return;

                var quests = __instance.QuestsByID;
                if (quests != null && quests.TryGetValue(id, out var existing) && existing != null)
                {
                    __state = new SavedQuestState
                    {
                        Id = id,
                        StepsByID = existing.StepsByID,
                        QuestGiverName = existing.QuestGiverName,
                        QuestGiverLocationName = existing.QuestGiverLocationName,
                        QuestGiverLocationZoneID = existing.QuestGiverLocationZoneID
                    };
                }
            }
            catch (Exception) { }
        }

        public static void Postfix(QuestLoader.XMLParsing __instance, SavedQuestState __state)
        {
            if (__state == null || __instance == null)
                return;

            try
            {
                var quests = __instance.QuestsByID;
                if (quests == null || !quests.TryGetValue(__state.Id, out var quest) || quest == null)
                    return;

                if (string.IsNullOrEmpty(quest.QuestGiverName))
                    quest.QuestGiverName = __state.QuestGiverName;
                if (string.IsNullOrEmpty(quest.QuestGiverLocationName))
                    quest.QuestGiverLocationName = __state.QuestGiverLocationName;
                if (string.IsNullOrEmpty(quest.QuestGiverLocationZoneID))
                    quest.QuestGiverLocationZoneID = __state.QuestGiverLocationZoneID;

                if (__state.StepsByID != null && __state.StepsByID.Count > 0)
                {
                    var newSteps = quest.StepsByID;
                    var merged = new Dictionary<string, QuestStep>(__state.StepsByID.Count);

                    foreach (var kvp in __state.StepsByID)
                    {
                        var orig = kvp.Value;
                        if (newSteps != null && newSteps.TryGetValue(kvp.Key, out var translated) && translated != null)
                        {
                            if (!string.IsNullOrEmpty(translated.Name))
                                orig.Name = translated.Name;
                            if (!string.IsNullOrEmpty(translated.Text))
                                orig.Text = translated.Text;
                        }
                        merged[kvp.Key] = orig;
                    }

                    // Preservar também eventuais etapas novas que só existam no arquivo mesclado
                    if (newSteps != null)
                    {
                        foreach (var kvp in newSteps)
                        {
                            if (!merged.ContainsKey(kvp.Key))
                                merged[kvp.Key] = kvp.Value;
                        }
                    }

                    quest.StepsByID = merged;
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Tradução da missão dinâmica de Pax Klanq ("Spread Klanq around Qud in 4 Ways of Your Choosing"),
    /// montada inteiramente em C# por XRL.World.QuestManagers.SpreadPax, mais correção crítica de
    /// SpreadPax.Check() para reconhecer os nomes de zonas traduzidos em PT-BR (Portão do Pedrisco,
    /// Palafita dos Seis Dias, Rocha Vermelha, Arco Enferrujado, Poço de Ferrugem, Minas de Asfalto).
    /// </summary>
    public static class SpreadPaxPortugueseHelper
    {
        public const string NomeMissaoPt = "Espalhe Klanq por Qud de 4 Formas à Sua Escolha";

        // (em/no/na para o título, de/do/da para o texto, padrões PT-BR que aparecem em ZoneDisplayName)
        internal static readonly Dictionary<string, (string Em, string De, string[] AliasesPt)> Lugares =
            new Dictionary<string, (string, string, string[])>(StringComparer.OrdinalIgnoreCase)
            {
                { "Joppa", ("em Joppa", "de Joppa", new[] { "Joppa" }) },
                { "Kyakukya", ("em Kyakukya", "de Kyakukya", new[] { "Kyakukya" }) },
                { "Asphalt Mines", ("nas Minas de Asfalto", "das Minas de Asfalto", new[] { "Minas de Asfalto" }) },
                { "Rusted Archway", ("no Arco Enferrujado", "do Arco Enferrujado", new[] { "arco enferrujado" }) },
                { "Rustwell", ("nos Poços de Ferrugem", "dos Poços de Ferrugem", new[] { "Poço de Ferrugem", "Poços de Ferrugem" }) },
                { "Red Rock", ("na Rocha Vermelha", "da Rocha Vermelha", new[] { "Rocha Vermelha" }) },
                { "Grit Gate", ("no Portão do Pedrisco", "do Portão do Pedrisco", new[] { "Portão do Pedrisco" }) },
                { "Six Day Stilt", ("na Palafita dos Seis Dias", "da Palafita dos Seis Dias", new[] { "Palafita dos Seis Dias", "Arraial da Palafita" }) },
                { "Golgotha", ("em Golgotha", "de Golgotha", new[] { "Golgotha" }) },
                { "Bethesda Susa", ("em Bethesda Susa", "de Bethesda Susa", new[] { "Bethesda Susa" }) },
                { "Omonporch", ("em Omonporch", "de Omonporch", new[] { "Omonporch" }) },
            };

        public static void TraduzirMissao(Quest quest, SpreadPax sp)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || quest == null || sp == null)
                return;
            try
            {
                if (string.Equals(quest.Name, SpreadPax.questName, StringComparison.Ordinal))
                    quest.Name = NomeMissaoPt;

                if (!string.IsNullOrEmpty(quest.Accomplishment) &&
                    quest.Accomplishment.StartsWith("Conspiring with its eponymous", StringComparison.Ordinal))
                {
                    quest.Accomplishment = "Conspirando com o cientista fúngico que lhe dá nome, você espalhou Klanq por toda Qud.";
                }

                if (!string.IsNullOrEmpty(quest.Hagiograph) &&
                    quest.Hagiograph.Contains("cemented a historic alliance with the godhead Klanq"))
                {
                    quest.Hagiograph = "Bendito seja o dia " + XRL.GameText.VariableReplace("=time.day=") + " de " + XRL.World.Calendar.GetMonth()
                        + ", quando =name= selou uma aliança histórica com a divindade Klanq e ambos se tornaram um só! "
                        + "Juntos, o ser conhecido como Klanq-=name= soprou o Vapor Real por cada recanto e fenda de Qud.";
                }

                if (sp.Steps == null || quest.StepsByID == null)
                    return;

                for (int i = 0; i < sp.Steps.Count; i++)
                {
                    var ps = sp.Steps[i];
                    if (ps == null || string.IsNullOrEmpty(ps.Name) || string.IsNullOrEmpty(ps.Target))
                        continue;
                    if (!quest.StepsByID.TryGetValue(ps.Name, out var qs) || qs == null)
                        continue;
                    if (!string.IsNullOrEmpty(qs.Name) && !qs.Name.StartsWith("Spread Klanq", StringComparison.Ordinal))
                        continue;

                    if (ps.Target.StartsWith("Underground:", StringComparison.Ordinal))
                    {
                        qs.Name = "Espalhe Klanq nas Profundezas da Terra";
                        qs.Text = "Sopre esporos de Klanq a uma profundidade de pelo menos 20 níveis.";
                    }
                    else if (ps.Target.StartsWith("Faction:", StringComparison.Ordinal))
                    {
                        string facKey = ps.Target.Substring("Faction:".Length);
                        Faction fac = Factions.GetIfExists(facKey);
                        string formatted = fac != null ? fac.GetFormattedName() : facKey;
                        string disp = fac != null ? fac.DisplayName : facKey;
                        qs.Name = "Espalhe Klanq entre " + formatted;
                        qs.Text = "Sopre esporos de Klanq em um membro sapiente da facção " + disp + ".";
                    }
                    else if (ps.Target.StartsWith("Item:", StringComparison.Ordinal))
                    {
                        string bp = ps.Target.Substring("Item:".Length);
                        GameObject sample = GameObject.CreateSample(bp);
                        string itemRef = sample != null
                            ? sample.GetReferenceDisplayName(int.MaxValue, null, null, NoColor: false, Stripped: true, ColorOnly: false, WithoutTitles: false, Short: true, BaseOnly: false, WithIndefiniteArticle: true)
                            : bp;
                        qs.Name = "Espalhe Klanq sobre " + itemRef;
                        qs.Text = "Sopre esporos de Klanq sobre " + itemRef + ".";
                    }
                    else if (ps.Target.StartsWith("Place:", StringComparison.Ordinal))
                    {
                        string placeKey = ps.Target.Substring("Place:".Length);
                        if (Lugares.TryGetValue(placeKey, out var info))
                        {
                            qs.Name = "Espalhe Klanq " + info.Em;
                            qs.Text = "Sopre esporos de Klanq nas proximidades " + info.De + ".";
                        }
                        else
                        {
                            qs.Name = "Espalhe Klanq em " + placeKey;
                            qs.Text = "Sopre esporos de Klanq nas proximidades de " + placeKey + ".";
                        }
                    }
                }
            }
            catch (Exception) { }
        }

        public static void TraduzirSeAtiva()
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || The.Game?.Quests == null)
                return;
            try
            {
                foreach (var q in The.Game.Quests.Values)
                {
                    if (q?.System is SpreadPax sp)
                        TraduzirMissao(q, sp);
                }
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class SpreadPaxStartQuestPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(XRLGame), "StartQuest", new[] { typeof(Quest), typeof(string), typeof(string), typeof(string) });

        public static void Prefix(Quest Quest)
        {
            if (Quest?.System is SpreadPax sp)
                SpreadPaxPortugueseHelper.TraduzirMissao(Quest, sp);
        }
    }

    [HarmonyPatch]
    public static class SpreadPaxQuestsScreenPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var t = AccessTools.TypeByName("Qud.UI.QuestsStatusScreen");
            return t == null ? null : AccessTools.Method(t, "UpdateViewFromData", Type.EmptyTypes);
        }

        public static void Prefix()
        {
            SpreadPaxPortugueseHelper.TraduzirSeAtiva();
        }
    }

    [HarmonyPatch]
    public static class SpreadPaxCheckPlacePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(SpreadPax), "Check", Type.EmptyTypes);

        public static void Postfix(SpreadPax __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance?.Steps == null || The.Player?.CurrentZone == null)
                return;
            try
            {
                SpreadPaxPortugueseHelper.TraduzirSeAtiva();
                string zoneName = WorldFactory.Factory.ZoneDisplayName(The.Player.CurrentZone.ZoneID);
                if (string.IsNullOrEmpty(zoneName)) return;

                bool completouAlgum = false;
                for (int i = 0; i < __instance.Steps.Count; i++)
                {
                    var step = __instance.Steps[i];
                    if (step == null || step.Finished || string.IsNullOrEmpty(step.Target) || !step.Target.StartsWith("Place:", StringComparison.Ordinal))
                        continue;

                    string placeKey = step.Target.Substring("Place:".Length);
                    if (SpreadPaxPortugueseHelper.Lugares.TryGetValue(placeKey, out var info))
                    {
                        foreach (string alias in info.AliasesPt)
                        {
                            if (CultureInfo.InvariantCulture.CompareInfo.IndexOf(zoneName, alias, CompareOptions.IgnoreCase) >= 0)
                            {
                                The.Game.FinishQuestStep(__instance.MyQuestID, step.Name);
                                step.Finished = true;
                                completouAlgum = true;
                                break;
                            }
                        }
                    }
                }

                if (completouAlgum)
                {
                    int concluidos = 0;
                    for (int i = 0; i < __instance.Steps.Count; i++)
                        if (__instance.Steps[i] != null && __instance.Steps[i].Finished) concluidos++;
                    if (concluidos >= 4 && !The.Game.HasFinishedQuest(__instance.MyQuestID))
                        The.Game.FinishQuest(__instance.MyQuestID);
                }
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class SpreadPaxFinishPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(SpreadPax), "Finish", Type.EmptyTypes);

        public static bool Prefix()
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive)
                return true;
            try
            {
                XRL.World.Parts.Body body = The.Player?.Body;
                if (body == null) return false;
                foreach (BodyPart item in body.LoopParts())
                {
                    if (item.Equipped?.Blueprint == "PaxInfection" && item.Equipped.Destroy(null, Silent: true))
                    {
                        string ordinalName = item.GetOrdinalName();
                        TranslatorPortuguese.ResolveGenderAndNumber(null, ordinalName, out bool fem, out bool plural);
                        string seu = fem ? (plural ? "suas" : "sua") : (plural ? "seus" : "seu");
                        string emSeu = fem ? (plural ? "em suas" : "em sua") : (plural ? "em seus" : "em seu");
                        string deSeu = fem ? (plural ? "de suas" : "de sua") : (plural ? "de seus" : "de seu");

                        Popup.Show("A crosta de pele infectada " + emSeu + " " + ordinalName + " se solta e se desprende.");
                        JournalAPI.AddAccomplishment(
                            "Para consternação dos fungos em toda parte, você curou a infecção de Pax Klanq " + emSeu + " " + ordinalName + ".",
                            "Bendito seja o dia " + XRL.GameText.VariableReplace("=time.day=") + " de " + XRL.World.Calendar.GetMonth()
                                + ", quando =name= rompeu uma falsa aliança com o fungo traiçoeiro Klanq ao erradicá-lo " + deSeu + " " + ordinalName + "!",
                            "Enquanto viajava por " + The.Player.CurrentZone.GetTerrainDisplayName()
                                + ", =name= deparou-se com um clã de fungos realizando um ritual secreto. Por causa de " + seu
                                + " <spice.elements." + The.Player.GetMythicDomain() + ".quality.!random>, eles repreenderam =name= com fúria e dissolveram o Klanq "
                                + emSeu + " " + ordinalName + ".",
                            null, "general", MuralCategory.BodyExperienceNeutral, MuralWeight.Medium, null, -1L);
                    }
                }
                return false;
            }
            catch (Exception)
            {
                return true;
            }
        }
    }
}
