using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using XRL;
using XRL.World;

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
}
