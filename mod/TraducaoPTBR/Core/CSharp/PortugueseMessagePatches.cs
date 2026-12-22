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
        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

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
            {
                if (Message.IndexOf("{{W|Locations > ", StringComparison.Ordinal) >= 0)
                    Message = Message.Replace("{{W|Locations > ", "{{W|Locais > ");
                Message = PortugueseGrammarHelper.ApplyContractions(PortugueseFixedMessages.Traduzir(Message));
            }
        }
    }
}

namespace TraducaoPTBR.Language
{
    /// Títulos de janelas de escolha (Popup.PickOption) que o jogo escreve direto no código, fora da tabela de strings.
    [HarmonyLib.HarmonyPatch]
    public static class PortuguesePopupTitlePatch
    {
        private static readonly System.Collections.Generic.Dictionary<string, string> Titulos =
            new System.Collections.Generic.Dictionary<string, string>
            {
                { "Choose variant", "Escolher variante" },
                { "Species trait rank advancement", "Avanço de nível de traço da espécie" },
            };

        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static System.Collections.Generic.IEnumerable<System.Reflection.MethodBase> TargetMethods()
        {
            var type = HarmonyLib.AccessTools.TypeByName("XRL.UI.Popup");
            if (type == null) yield break;
            foreach (var m in type.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly))
            {
                if (!m.Name.StartsWith("PickOption") || m.IsGenericMethodDefinition) continue;
                bool titulo = false, intro = false;
                foreach (var p in m.GetParameters())
                {
                    if (p.Name == "Title" && p.ParameterType == typeof(string)) titulo = true;
                    if (p.Name == "Intro" && p.ParameterType == typeof(string)) intro = true;
                }
                if (titulo && intro) yield return m;
            }
        }

        // A introdução (texto acima das opções) também é montada no código às vezes ("X's rank remains at 2.\n...");
        // passa pelo motor de mensagens fixas, que a traduz inteira ou linha a linha.
        public static void Prefix(ref string Title, ref string Intro)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            if (Title != null && Titulos.TryGetValue(Title, out string pt)) Title = pt;
            if (!string.IsNullOrEmpty(Intro)) Intro = PortugueseGrammarHelper.ApplyContractions(PortugueseFixedMessages.Traduzir(Intro));
        }
    }
}
