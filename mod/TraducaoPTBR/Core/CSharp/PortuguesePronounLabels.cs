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
            { "neuter", "neutro (coisa)" },
            { "nonspecific", "não especificado (elu)" },
            { "neuterperson", "pessoa neutra (ele/ela conforme o nome)" },
            { "male", "masculino (ele)" },
            { "female", "feminino (ela)" },
            { "plural", "plural (eles)" },
            { "collective", "coletivo (eles)" },
            { "males", "masculino plural (eles)" },
            { "females", "feminino plural (elas)" },
            { "hindren male", "macho hindren (ele)" },
            { "hindren female", "fêmea hindren (ela)" },
            { "hartind", "hartind (elu)" },
            { "elverson", "elverson (ile)" },
        };

        /// Conjuntos derivados dos gêneros (nome calculado em inglês: sujeito/objeto/.../termos).
        private static readonly Dictionary<string, string> Conjuntos = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "pseudo-plural/they/them/their/theirs/themself/human/child/friend/child/sib/progenitor",
              "elu/delu/si mesme/pessoa/criança/amigue/filhe/irmane/progenitore" },
            { "it/it/its/its/itself/human/child/friend/child/sib/progenitor",
              "ele ou ela (conforme o nome)/pessoa/criança/amigue/filhe/irmane/progenitore" },
            { "he/him/his/his/himself/man/boy/friend/son/brother/father",
              "ele/dele/si mesmo/homem/menino/amigo/filho/irmão/pai" },
            { "she/her/her/hers/herself/woman/girl/friend/daughter/sister/mother",
              "ela/dela/si mesma/mulher/menina/amiga/filha/irmã/mãe" },
            { "plural/they/them/their/theirs/themselves/humans/children/friends/children/sibs/progenitors",
              "eles/deles/si mesmos/humanos/crianças/amigos/filhos/irmãos/progenitores" },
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
}
