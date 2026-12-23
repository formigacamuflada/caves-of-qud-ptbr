using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using XRL.Language;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Rótulos em português para gêneros e conjuntos de pronomes na criação de personagem (janelas "Escolher Gênero",
    /// "Escolher Conjunto de Pronomes" e as linhas "Gênero:"/"Pronomes:"). O jogo mostra o nome interno (Gender.Name /
    /// PronounSet.Name), que também é chave de busca e de salvamento — por isso só o TEXTO EXIBIDO é trocado.
    /// Os gêneros vêm do Genders.xml (fora do ExampleLanguage); termos conforme GLOSSARIO.md, seção 6.
    /// </summary>
    public static class PortuguesePronounLabels
    {
        private static readonly Dictionary<string, string> Generos = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "neuter", "neutro (coisa/objeto)" },
            { "nonspecific", "não especificade (ê/elu/e)" },
            { "neuterperson", "neutro pessoal (i/ilo/i)" },
            { "male", "masculino (o/ele/o)" },
            { "female", "feminino (a/ela/a)" },
            { "plural", "plural (ês/elus/es)" },
            { "collective", "coletivo (ês/elus/es)" },
            { "males", "masculino plural (os/eles/os)" },
            { "females", "feminino plural (as/elas/as)" },
            { "hindren male", "macho hindren (o/ele/o)" },
            { "hindren female", "fêmea hindren (a/ela/a)" },
            { "hartind", "hartind (ê/elu/e)" },
            { "elverson", "elverson (ê/ile/e)" },
        };

        /// Conjuntos no formato português "artigo/pronome/final — termos" (sem calco de "he/him" e sem repetição
        /// "elu/elu/delu/delu" da concatenação do PronounSets.xml).
        private static readonly Dictionary<string, string> Conjuntos = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "pseudo-plural/they/them/their/theirs/themself/human/child/friend/child/sib/progenitor",
              "ê/elu/e — pessoa, criança, amigue, filhe, irmane, progenitore" },
            { "it/it/its/its/itself/human/child/friend/child/sib/progenitor",
              "i/ilo/i — pessoa, criança, amigui, filhi, irmani, progenitori" },
            { "he/him/his/his/himself/man/boy/friend/son/brother/father",
              "o/ele/o — homem, menino, amigo, filho, irmão, pai" },
            { "she/her/her/hers/herself/woman/girl/friend/daughter/sister/mother",
              "a/ela/a — mulher, menina, amiga, filha, irmã, mãe" },
            { "plural/they/them/their/theirs/themselves/humans/children/friends/children/sibs/progenitors",
              "ês/elus/es — pessoas, crianças, amigues, filhes, irmanes, progenitores" },
            { "elu/elu/delu/delu/si mesme/pessoa/criança/amigue/filhe/irmane/progenitore",
              "le/elu/e — pessoa, criança, amigue, filhe, irmane, progenitore" },
            { "ilu/ilu/dilu/dilu/si mesme/pessoa/criança/amigue/filhe/irmane/progenitore",
              "ê/ilu/e — pessoa, criança, amigue, filhe, irmane, progenitore" },
            { "ile/ile/dile/dile/si mesme/pessoa/criança/amigue/filhe/irmane/progenitore",
              "ê/ile/e — pessoa, criança, amigue, filhe, irmane, progenitore" },
            { "el/el/del/del/si mesme/pessoa/criança/amigue/filhe/irmane/progenitore",
              "ê/ile/e — pessoa, criança, amigue, filhe, irmane, progenitore" },
        };

        public static string Rotulo(string nome)
        {
            if (string.IsNullOrEmpty(nome)) return nome;
            if (Generos.TryGetValue(nome, out string g)) return g;
            if (Conjuntos.TryGetValue(nome, out string c)) return c;
            return nome;
        }

        private static readonly string[][] Janelas =
        {
            new[] { "Chargen CustomizeCharacter Gender Popup", "Choose Gender" },
            new[] { "Chargen CustomizeCharacter Gender Popup Base", "Select Base Gender" },
            new[] { "Chargen CustomizeCharacter PronounSet Popup", "Choose Pronoun Set" },
            new[] { "Chargen CustomizeCharacter PronounSet Popup Base", "Select Base Set" },
        };

        public static bool EhJanelaDePronomes(string titulo)
        {
            if (string.IsNullOrEmpty(titulo)) return false;
            foreach (var j in Janelas)
                if (titulo == j[1] || titulo == Strings._S(j[0], j[1])) return true;
            return false;
        }
    }

    /// Popup.PickOption / PickOptionAsync: troca o texto das opções nas janelas de gênero e pronomes (a ordem e o
    /// número de opções não mudam, então o índice escolhido continua valendo).
    [HarmonyPatch]
    public static class PronounPopupOptionsPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods()
        {
            var type = AccessTools.TypeByName("XRL.UI.Popup");
            if (type == null) yield break;
            foreach (var m in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            {
                if (m.Name != "PickOption" && m.Name != "PickOptionAsync") continue;
                var ps = m.GetParameters();
                if (ps.Any(p => p.Name == "Title" && p.ParameterType == typeof(string))
                    && ps.Any(p => p.Name == "Options" && p.ParameterType == typeof(IReadOnlyList<string>)))
                    yield return m;
            }
        }

        public static void Prefix(string Title, ref IReadOnlyList<string> Options)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Options == null || !PortuguesePronounLabels.EhJanelaDePronomes(Title))
                return;
            try { Options = Options.Select(PortuguesePronounLabels.Rotulo).ToArray(); }
            catch (Exception) { }
        }
    }

    /// Linhas "Gênero:" e "Pronomes:" da tela Personalizar.
    [HarmonyPatch]
    public static class CustomizeGenderNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods()
        {
            var type = AccessTools.TypeByName("XRL.CharacterBuilds.Qud.QudCustomizeCharacterModule");
            if (type == null) yield break;
            foreach (string p in new[] { "genderName", "pronounSetName" })
            {
                var m = AccessTools.PropertyGetter(type, p);
                if (m != null) yield return m;
            }
        }

        public static void Postfix(ref string __result)
        {
            if (PortugueseGrammarHelper.IsPortugueseActive) __result = PortuguesePronounLabels.Rotulo(__result);
        }
    }

    /// Habilita escolha de gênero e conjunto de pronomes automaticamente quando pt-BR está ativo
    /// (necessário em português porque adjetivos, HUD e tratamento flexionam pelo gênero do jogador).
    [HarmonyPatch]
    public static class PortugueseEnablePronounSelectionPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods()
        {
            var m1 = AccessTools.Method(typeof(XRL.World.Gender), "Init");
            if (m1 != null) yield return m1;
            var m2 = AccessTools.Method(typeof(XRL.World.PronounSet), "Init");
            if (m2 != null) yield return m2;
        }

        public static void Postfix()
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            XRL.World.Gender.EnableSelection = true;
            XRL.World.PronounSet.EnableSelection = true;
        }
    }

    /// Garante Gender/PronounSet.EnableSelection = true também ao abrir Personalizar na criação de personagem.
    [HarmonyPatch]
    public static class CustomizeEnablePronounSelectionPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(AccessTools.TypeByName("XRL.CharacterBuilds.Qud.UI.QudCustomizeCharacterModuleWindow"), "GetSelections");

        public static void Prefix()
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            XRL.World.Gender.EnableSelection = true;
            XRL.World.PronounSet.EnableSelection = true;
        }
    }
}
