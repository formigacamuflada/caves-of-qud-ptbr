using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Aplica as contrações obrigatórias (de + o → do, em + a → na, a + o → ao...) em todo texto
    /// que chega ao registro de mensagens e às janelas de aviso. Necessário porque os tokens
    /// (=x.the.name=, =x.a.name=) geram o artigo separado da preposição escrita no texto.
    /// </summary>
    [HarmonyPatch]
    public static class PortugueseMessageContractionPatch
    {
        public static IEnumerable<MethodBase> TargetMethods()
        {
            var targets = new List<MethodBase>();
            AddTargets(targets, AccessTools.TypeByName("XRL.Messages.MessageQueue"), name => name == "AddPlayerMessage");
            AddTargets(targets, AccessTools.TypeByName("XRL.UI.Popup"), name => name.StartsWith("Show"));
            return targets;
        }

        private static void AddTargets(List<MethodBase> targets, Type type, Func<string, bool> nameFilter)
        {
            if (type == null) return;
            foreach (var m in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            {
                if (!nameFilter(m.Name) || m.IsGenericMethodDefinition || m.IsAbstract) continue;
                if (m.GetParameters().Any(p => p.Name == "Message" && p.ParameterType == typeof(string)))
                    targets.Add(m);
            }
        }

        public static void Prefix(ref string Message)
        {
            if (PortugueseGrammarHelper.IsPortugueseActive && !string.IsNullOrEmpty(Message))
                Message = PortugueseGrammarHelper.ApplyContractions(Message);
        }
    }
}
