using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using XRL.Language;
using XRL.World;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Categoria de gênero gramatical em português de um objeto/personagem (ver GLOSSARIO.md, seção 6).
    /// </summary>
    public enum GeneroPT
    {
        Masculino,      // ele
        Feminino,       // ela
        Neutro,         // elu (sistema elu): "they" singular, hartind, neopronomes sie/xe/ze
        NeutroIle,      // ile (sistema ile): elverson (ey/em/eir)
        PluralMasculino,
        PluralFeminino
    }

    public static class PortugueseGender
    {
        /// Classifica o objeto pelo provedor de pronomes do jogo (Genders.xml / PronounSets.xml).
        public static GeneroPT Classify(GameObject obj)
        {
            if (obj == null) return GeneroPT.Masculino;
            IPronounProvider provider = null;
            try { provider = obj.GetPronounProvider(false, false); } catch (Exception) { }
            string name = provider?.Name?.ToLowerInvariant() ?? string.Empty;

            switch (name)
            {
                case "male":
                case "hindren male":
                    return GeneroPT.Masculino;
                case "female":
                case "hindren female":
                    return GeneroPT.Feminino;
                case "nonspecific":
                case "hartind":
                    return GeneroPT.Neutro;
                case "elverson":
                    return GeneroPT.NeutroIle;
                case "plural":
                case "collective":
                case "males":
                    return GeneroPT.PluralMasculino;
                case "females":
                    return GeneroPT.PluralFeminino;
                case "neuter":
                case "neuterperson":
                    return FromWord(obj);
            }

            // Conjuntos de neopronomes (sie/hir, xe/xem, ze/zir...) e conjuntos gerados.
            if (name.Contains("/")) return GeneroPT.Neutro;
            if (provider != null)
            {
                if (provider.Plural) return GeneroPT.PluralMasculino;
                if (provider.PseudoPlural) return GeneroPT.Neutro;
                string subj = provider.Subjective?.ToLowerInvariant();
                if (subj == "she") return GeneroPT.Feminino;
                if (subj == "he") return GeneroPT.Masculino;
            }
            return FromWord(obj);
        }

        /// Gênero gramatical da palavra (coisas e animais "it"): o mesmo critério dos artigos do TranslatorPortuguese.
        private static GeneroPT FromWord(GameObject obj)
        {
            try
            {
                TranslatorPortuguese.ResolveGenderAndNumber(obj, null, out bool feminine, out bool plural);
                if (plural) return feminine ? GeneroPT.PluralFeminino : GeneroPT.PluralMasculino;
                return feminine ? GeneroPT.Feminino : GeneroPT.Masculino;
            }
            catch (Exception)
            {
                return GeneroPT.Masculino;
            }
        }

        public static bool IsPlural(GeneroPT g) => g == GeneroPT.PluralMasculino || g == GeneroPT.PluralFeminino;

        public static string Pick(GeneroPT g, string m, string f, string n, string ile, string pm, string pf)
        {
            switch (g)
            {
                case GeneroPT.Feminino: return f;
                case GeneroPT.Neutro: return n;
                case GeneroPT.NeutroIle: return ile;
                case GeneroPT.PluralMasculino: return pm;
                case GeneroPT.PluralFeminino: return pf;
                default: return m;
            }
        }

        public static string Capitalize(string s) =>
            string.IsNullOrEmpty(s) ? s : char.ToUpperInvariant(s[0]) + s.Substring(1);
    }

    /// <summary>
    /// Pronomes e termos de tratamento dos NPCs (=x.they=, =x.them=, =x.its=, =x.theirs=, =x.itself=,
    /// =x.personTerm=, =x.siblingTerm=...) em português. Só substitui o que vem do Genders.xml (sem tradução
    /// oficial); conjuntos de PronounSets.xml (jogador, neopronomes) já vêm traduzidos pelo XML do mod.
    /// </summary>
    [HarmonyPatch]
    public static class PortuguesePronounReplacerPatch
    {
        private static readonly string[] PronounMethods =
            { "Subjective", "Objective", "Possessive", "SubstantivePossessive", "Reflexive" };
        private static readonly string[] TermMethods =
            { "PersonTerm", "ImmaturePersonTerm", "FormalAddressTerm", "OffspringTerm", "SiblingTerm", "ParentTerm" };

        public static IEnumerable<MethodBase> TargetMethods()
        {
            var type = AccessTools.TypeByName("XRL.World.Text.Delegates.GameObjectReplacers");
            if (type == null) yield break;
            foreach (var m in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            {
                if (Array.IndexOf(PronounMethods, m.Name) < 0 && Array.IndexOf(TermMethods, m.Name) < 0) continue;
                var ps = m.GetParameters();
                if (m.ReturnType == typeof(string) && ps.Length == 2 && ps[1].ParameterType == typeof(GameObject))
                    yield return m;
            }
        }

        public static void Postfix(MethodBase __originalMethod, GameObject Object, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Object == null || string.IsNullOrEmpty(__result))
                return;
            try
            {
                IPronounProvider provider = Object.GetPronounProvider();
                bool fromGender = provider is Gender;
                bool capital = __result.Length > 0 && char.IsUpper(__result[0]);
                string name = __originalMethod.Name;
                string pt = null;

                if (Array.IndexOf(PronounMethods, name) >= 0)
                {
                    if (!fromGender) return; // PronounSets.xml já traduzido
                    GeneroPT g = PortugueseGender.Classify(Object);
                    switch (name)
                    {
                        case "Subjective":
                        case "Objective":
                            pt = PortugueseGender.Pick(g, "ele", "ela", "elu", "ile", "eles", "elas");
                            break;
                        case "Possessive":
                            // O possessivo concorda com a coisa possuída; "seu" é a forma menos marcada.
                            pt = "seu";
                            break;
                        case "SubstantivePossessive":
                            pt = PortugueseGender.Pick(g, "dele", "dela", "delu", "dile", "deles", "delas");
                            break;
                        case "Reflexive":
                            pt = PortugueseGender.Pick(g, "si mesmo", "si mesma", "si mesme", "si mesme", "si mesmos", "si mesmas");
                            break;
                    }
                }
                else
                {
                    pt = TranslateTerm(__result, PortugueseGender.Classify(Object));
                }

                if (!string.IsNullOrEmpty(pt))
                    __result = capital ? PortugueseGender.Capitalize(pt) : pt;
            }
            catch (Exception)
            {
                // Em caso de erro, mantém o texto original do jogo.
            }
        }

        /// Termos de tratamento do Genders.xml / PronounSets.xml (inglês) → português.
        private static string TranslateTerm(string english, GeneroPT g)
        {
            switch (english.Trim().ToLowerInvariant())
            {
                case "man": return "homem";
                case "woman": return "mulher";
                case "men": return "homens";
                case "women": return "mulheres";
                case "person":
                case "human": return "pessoa";
                case "people":
                case "humans": return "pessoas";
                case "boy": return "menino";
                case "girl": return "menina";
                case "boys": return "meninos";
                case "girls": return "meninas";
                case "child": return PortugueseGender.Pick(g, "filho", "filha", "filhe", "filhe", "filhos", "filhas");
                case "children": return "crianças";
                case "faun": return "filhote";
                case "friend": return PortugueseGender.Pick(g, "amigo", "amiga", "amigue", "amigue", "amigos", "amigas");
                case "friends": return PortugueseGender.Pick(g, "amigos", "amigas", "amigues", "amigues", "amigos", "amigas");
                case "buck": return "gamo";
                case "my doe": return "minha corça";
                case "hartind": return "hartind";
                case "son": return "filho";
                case "daughter": return "filha";
                case "sons": return "filhos";
                case "daughters": return "filhas";
                case "brother": return "irmão";
                case "sister": return "irmã";
                case "brothers": return "irmãos";
                case "sisters": return "irmãs";
                case "sib":
                case "sibling": return PortugueseGender.Pick(g, "irmão", "irmã", "irmane", "irmane", "irmãos", "irmãs");
                case "sibs":
                case "siblings": return "irmanes";
                case "father": return "pai";
                case "mother": return "mãe";
                case "fathers": return "pais";
                case "mothers": return "mães";
                case "parent":
                case "progenitor": return PortugueseGender.Pick(g, "pai", "mãe", "progenitore", "progenitore", "pais", "mães");
                case "parents":
                case "progenitors": return "progenitores";
                default: return null; // termo desconhecido (mod/gerado): mantém o original
            }
        }
    }
}
