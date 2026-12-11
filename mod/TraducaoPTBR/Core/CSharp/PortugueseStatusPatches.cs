using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using HarmonyLib;
using XRL;
using XRL.World;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Habilidades registradas com o nome fixo no código, sem passar pela tabela de strings
    /// (ex.: "Bask" da mutação Photosynthesis das plantas do Diaspora). O nome é procurado na tabela SEM contexto
    /// (Strings.Etapa2UI.xml / Strings.Etapa4.SemContexto.xml). O nome fica gravado na habilidade: vale para
    /// personagens criados depois da atualização.
    /// </summary>
    [HarmonyPatch]
    public static class AbilityNamePatch
    {
        public static MethodBase TargetMethod() =>
            AccessTools.Method(AccessTools.TypeByName("XRL.World.Parts.ActivatedAbilities"), "AddAbility");

        public static void Prefix(ref string Name)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(Name)) return;
            if (PortugueseDidX.BuscarSemLog(null, Name, out string pt)) Name = pt;
        }
    }

    /// <summary>
    /// Nível de ferimento ao olhar (L) uma criatura ou objeto ("Perfeito", "Ferido", "Danificado"...): concorda com o
    /// gênero de quem é olhado (Perfeita / Perfeite; uma espada "Danificada"). Strings.Etapa4.Parte5.xml traz o masculino.
    /// </summary>
    [HarmonyPatch(typeof(XRL.Rules.Strings), nameof(XRL.Rules.Strings.WoundLevel))]
    public static class WoundLevelPatch
    {
        private static readonly Regex Palavras = new Regex(
            @"\b(Perfeit|Ferid|Machucad|Danificad|Intact)o\b", RegexOptions.Compiled);

        public static void Postfix(GameObject GO, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || GO == null || string.IsNullOrEmpty(__result)) return;
            try
            {
                string fim = PortugueseGender.Pick(PortugueseGender.Classify(GO), "o", "a", "e", "e", "o", "a");
                if (fim != "o") __result = Palavras.Replace(__result, m => m.Groups[1].Value + fim);
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Barra de status: rótulos de fome/sede ("Satisfeito", "Sedento"...) são calculados uma vez, sem tokens.
    /// Aqui a terminação concorda com o gênero do jogador (Satisfeita / Satisfeite), na hora de exibir.
    /// </summary>
    [HarmonyPatch]
    public static class SustenanceLabelPatch
    {
        // formas masculinas traduzidas (Strings.MainMenuAndUI.xml, Strings.Etapa4.Parte3/4.xml)
        private static readonly Regex Palavras = new Regex(
            @"\b(Satisfeit|Famint|Esfomead|Saciad|Sedent|Ressequid|Desidratad|Murch|Dessecad|Sec|Úmid|Encharcad|Molhad)o\b",
            RegexOptions.Compiled);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("Qud.UI.PlayerStatusBar");
            if (type == null) return null;
            foreach (var m in type.GetMethods(BindingFlags.Instance | BindingFlags.NonPublic | BindingFlags.Public))
            {
                var ps = m.GetParameters();
                if (m.Name == "UpdateString" && ps.Length >= 2 && ps[1].ParameterType == typeof(StringBuilder)) return m;
            }
            return null;
        }

        public static void Prefix(object type, StringBuilder data)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || data == null || type == null || type.ToString() != "FoodWater") return;
            try
            {
                GameObject p = The.Player;
                if (p == null) return;
                GeneroPT g = PortugueseGender.Classify(p);
                string fim = PortugueseGender.Pick(g, "o", "a", "e", "e", "o", "a");
                if (fim == "o") return;
                string s = data.ToString();
                string novo = Palavras.Replace(s, m => m.Groups[1].Value + fim);
                if (novo != s) { data.Clear(); data.Append(novo); }
            }
            catch (Exception) { }
        }
    }
}
