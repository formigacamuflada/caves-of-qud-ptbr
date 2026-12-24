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
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(AccessTools.TypeByName("XRL.World.Parts.ActivatedAbilities"), "AddAbility");

        public static void Prefix(ref string Name)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(Name)) return;
            if (PortugueseDidX.BuscarSemLog(null, Name, out string pt))
            {
                Name = pt;
                return;
            }
            if (Name == "Fly")
            {
                Name = "Voar";
                return;
            }
            int idxParen = Name.IndexOf(" (", StringComparison.Ordinal);
            if (idxParen > 0)
            {
                string baseName = Name.Substring(0, idxParen);
                string suffix = Name.Substring(idxParen);
                if (baseName == "Fly")
                {
                    Name = "Voar" + suffix;
                }
                else if (PortugueseDidX.BuscarSemLog(null, baseName, out string basePt))
                {
                    Name = basePt + suffix;
                }
            }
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
    /// Ao olhar (L): atitude ("Amistoso", "Neutro") e dificuldade ("Mediano") concordam com quem é olhado
    /// (Amistosa / Amistose, Mediana / Mediane). A tabela do jogo (DifficultyTranslations) fica intacta, pois também
    /// é usada para ler opções.
    /// </summary>
    [HarmonyPatch]
    public static class FeelingDifficultyPatch
    {
        private static readonly Regex Palavras = new Regex(@"\b(Amistos|Neutr|Median)o\b", RegexOptions.Compiled);

        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods()
        {
            var desc = AccessTools.Method(AccessTools.TypeByName("XRL.World.Parts.Description"), "GetFeelingDescription");
            if (desc != null) yield return desc;
            var de = AccessTools.TypeByName("XRL.World.Capabilities.DifficultyEvaluation");
            if (de == null) yield break;
            foreach (var m in de.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
                if (m.Name == "GetDifficultyDescription" && m.ReturnType == typeof(string)) yield return m;
        }

        public static string Ajustar(GameObject alvo, string texto)
        {
            if (alvo == null || string.IsNullOrEmpty(texto)) return texto;
            string fim = PortugueseGender.Pick(PortugueseGender.Classify(alvo), "o", "a", "e", "e", "o", "a");
            return fim == "o" ? texto : Palavras.Replace(texto, m => m.Groups[1].Value + fim);
        }

        public static void Postfix(object __instance, object[] __args, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __result == null) return;
            try
            {
                GameObject alvo = (__instance as XRL.World.IPart)?.ParentObject
                    ?? (__args.Length > 0 ? __args[0] as GameObject : null);
                __result = Ajustar(alvo, __result);
            }
            catch (Exception) { }
        }
    }

    /// Linhas de reputação na descrição (GivesRep): "Amado/Admirado/Malvisto/Odiado por ..." concordam com quem é descrito.
    /// O jogo não passa o dono como sujeito do texto, então o trecho acrescentado é ajustado depois.
    [HarmonyPatch]
    public static class GivesRepDescriptionPatch
    {
        private static readonly Regex Palavras = new Regex(@"\b(Amad|Admirad|Malvist|Odiad)o por\b", RegexOptions.Compiled);

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(AccessTools.TypeByName("XRL.World.Parts.GivesRep"), "AppendReputationDescription",
                new[] { typeof(XRL.World.Text.TextBuilder) });

        public static void Prefix(XRL.World.Text.TextBuilder SB, out int __state) => __state = SB?.Length ?? 0;

        public static void Postfix(XRL.World.IPart __instance, XRL.World.Text.TextBuilder SB, int __state)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || SB == null || SB.Length <= __state) return;
            try
            {
                GameObject dono = __instance?.ParentObject;
                if (dono == null) return;
                string fim = PortugueseGender.Pick(PortugueseGender.Classify(dono), "o", "a", "e", "e", "os", "as");
                if (fim == "o") return;
                string trecho = SB.ToString(__state, SB.Length - __state);
                string novo = Palavras.Replace(trecho, m => m.Groups[1].Value + fim + " por");
                if (novo == trecho) return;
                SB.Remove(__state, SB.Length - __state);
                SB.Append(novo);
            }
            catch (Exception) { }
        }
    }

    /// Sobrecarga de GetDifficultyDescription que devolve o texto em "out string Description".
    [HarmonyPatch]
    public static class DifficultyOutPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var de = AccessTools.TypeByName("XRL.World.Capabilities.DifficultyEvaluation");
            if (de == null) return null;
            foreach (var m in de.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
                if (m.Name == "GetDifficultyDescription" && m.ReturnType == typeof(void)) return m;
            return null;
        }

        public static void Postfix(ref string Description, GameObject Subject)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Description == null) return;
            try { Description = FeelingDifficultyPatch.Ajustar(Subject, Description); } catch (Exception) { }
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

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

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

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Bônus de armadura na descrição do item ("-1 to hit in melee", "+2 Heat Resistance"): Armor.DescribeBonus usa o
    /// rótulo inglês fixo, que também é a chave do ShouldDescribeStatBonusEvent. O prefixo refaz o método em pt-BR,
    /// mandando a chave inglesa para o evento e escrevendo o rótulo traduzido.
    /// </summary>
    [HarmonyLib.HarmonyPatch]
    public static class PortugueseArmorBonusPatch
    {
        private static readonly System.Collections.Generic.Dictionary<string, string> Rotulos =
            new System.Collections.Generic.Dictionary<string, string>
        {
            { "Heat Resistance", "de Resistência a Calor" },
            { "Cold Resistance", "de Resistência a Frio" },
            { "Electrical Resistance", "de Resistência Elétrica" },
            { "Acid Resistance", "de Resistência a Ácido" },
            { "MA", "MA" },
            { "Strength", "de Força" },
            { "Agility", "de Agilidade" },
            { "Toughness", "de Vigor" },
            { "Intelligence", "de Inteligência" },
            { "Willpower", "de Vontade" },
            { "Ego", "de Ego" },
            { "Quickness", "de Rapidez" },
            { "carry capacity", "na capacidade de carga" },
            { "to hit in melee", "para acertar corpo a corpo" },
        };

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static System.Reflection.MethodBase TargetMethod() =>
            HarmonyLib.AccessTools.Method(typeof(XRL.World.Parts.Armor), "DescribeBonus");

        public static bool Prefix(XRL.World.Parts.Armor __instance, XRL.World.Text.TextBuilder SB, int amount, string what,
            char posColor, char negColor, bool isPerc)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || !Rotulos.TryGetValue(what, out string pt)) return true;
            if (amount != 0 && XRL.World.ShouldDescribeStatBonusEvent.Check(__instance.ParentObject, __instance, what, amount))
            {
                SB.Append("\n{{");
                if (amount > 0) SB.Append(posColor).Append('|').Append('+');
                else SB.Append(negColor).Append('|');
                SB.Append(amount);
                if (isPerc) SB.Append('%');
                SB.Append(' ').Append(pt).Append("}}");
            }
            return false;
        }
    }
}

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Painel de detalhes da mutação na ficha (CharacterStatusScreen.HandleHighlightMutation): "RANK 3/10" vem fixo de
    /// BaseMutation.UpdateLine, e os detalhes repetem as linhas "{{w|This rank}}:" / "{{w|Next rank}}:" e os motivos
    /// ("* This X's base rank is 1.") — passam pelo motor de mensagens fixas, linha a linha.
    /// </summary>
    [HarmonyLib.HarmonyPatch]
    public static class PortugueseMutationDetailsPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static System.Reflection.MethodBase TargetMethod() =>
            HarmonyLib.AccessTools.Method(HarmonyLib.AccessTools.TypeByName("Qud.UI.CharacterStatusScreen"), "HandleHighlightMutation");

        public static void Prefix(object element)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || !(element is Qud.UI.CharacterStatusLineData d)) return;
            if (d.Rank != null && d.Rank.Contains("RANK ")) d.Rank = d.Rank.Replace("RANK ", "NÍVEL ");
            if (!string.IsNullOrEmpty(d.Details)) d.Details = PortugueseFixedMessages.Traduzir(d.Details);
        }
    }
}
