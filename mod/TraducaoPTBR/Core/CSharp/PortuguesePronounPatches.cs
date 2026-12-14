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
                    return AnimalEpiceno(obj) ? FromWord(obj) : GeneroPT.Masculino;
                case "hindren male":
                    return GeneroPT.Masculino;
                case "female":
                    return AnimalEpiceno(obj) ? FromWord(obj) : GeneroPT.Feminino;
                case "hindren female":
                    return GeneroPT.Feminino;
                case "nonspecific":
                    return NaoEspecificoPadrao(obj) ? FromWord(obj) : GeneroPT.Neutro;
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

            // Conjuntos de pronomes (PronounSets.xml, neopronomes, gerados pelo jogo, divinos).
            if (provider != null && !(provider is Gender))
            {
                switch (KindOf(provider))
                {
                    case PronounKind.Divino:
                    case PronounKind.Masculino: return GeneroPT.Masculino;
                    case PronounKind.Feminino: return GeneroPT.Feminino;
                    case PronounKind.Plural: return GeneroPT.PluralMasculino;
                    case PronounKind.Coisa: return FromWord(obj);
                    default: return GeneroPT.Neutro;
                }
            }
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

        /// Tipo de um conjunto de pronomes que NÃO vem do Genders.xml (decisões no GLOSSARIO.md, seção 6).
        public enum PronounKind { JaTraduzido, Jogador, Masculino, Feminino, Plural, Coisa, Elu, Ilu, El, Divino }

        public static PronounKind KindOf(IPronounProvider p)
        {
            string subj = p?.Subjective ?? string.Empty;
            string low = subj.ToLowerInvariant();
            switch (low)
            {
                case "você": case "vocês": case "elu": case "ilu": case "el": case "ile": case "ele": case "ela":
                    return PronounKind.JaTraduzido;   // traduzido pelo PronounSets.xml do mod
                case "you": return PronounKind.Jogador;
                case "xe": return PronounKind.Ilu;
                case "ze": return PronounKind.El;
                case "sie": return PronounKind.Elu;
                case "it": return PronounKind.Coisa;
            }
            if (subj == "He") return PronounKind.Divino;       // conjunto divino (ex.: Oboroqoru), com maiúscula
            if (low == "he") return PronounKind.Masculino;
            if (low == "she") return PronounKind.Feminino;
            if (low == "they") return p.Plural ? PronounKind.Plural : PronounKind.Elu;
            return PronounKind.Elu;                              // gerados pelo jogo, qe/qem/qyr e desconhecidos
        }

        /// Formas em português: sujeito/objeto, "de + pronome", reflexivo. null = manter o texto original.
        public static string[] Formas(GameObject obj)
        {
            if (obj == null) return null;
            IPronounProvider p;
            try { p = obj.GetPronounProvider(); } catch (Exception) { return null; }
            if (p == null) return null;
            if (p is Gender)
            {
                GeneroPT g = Classify(obj);
                return new[]
                {
                    Pick(g, "ele", "ela", "elu", "ile", "eles", "elas"),
                    Pick(g, "dele", "dela", "delu", "dile", "deles", "delas"),
                    Pick(g, "si mesmo", "si mesma", "si mesme", "si mesme", "si mesmos", "si mesmas")
                };
            }
            switch (KindOf(p))
            {
                case PronounKind.Divino: return new[] { "Ele", "Dele", "Si Mesmo" };
                case PronounKind.Masculino: return new[] { "ele", "dele", "si mesmo" };
                case PronounKind.Feminino: return new[] { "ela", "dela", "si mesma" };
                case PronounKind.Plural: return new[] { "eles", "deles", "si mesmos" };
                case PronounKind.Ilu: return new[] { "ilu", "dilu", "si mesme" };
                case PronounKind.El: return new[] { "el", "del", "si mesme" };
                case PronounKind.Elu: return new[] { "elu", "delu", "si mesme" };
                case PronounKind.Coisa:
                    GeneroPT g = Classify(obj);
                    return new[] { Pick(g, "ele", "ela", "ele", "ele", "eles", "elas"), Pick(g, "dele", "dela", "dele", "dele", "deles", "delas"), Pick(g, "si mesmo", "si mesma", "si mesmo", "si mesmo", "si mesmos", "si mesmas") };
                default: return null; // JaTraduzido / Jogador: o XML do mod já cuida
            }
        }

        public static bool IsDivine(GameObject obj)
        {
            try { var p = obj?.GetPronounProvider(); return p != null && !(p is Gender) && KindOf(p) == PronounKind.Divino; }
            catch (Exception) { return false; }
        }

        /// <summary>
        /// "nonspecific" (they) que o jogo dá POR PADRÃO a toda criatura com cérebro sem gênero definido
        /// (GameObject.GetGender: plantas, alguns monstros). Decisão do usuário (2026-12-11, GLOSSARIO seção 6):
        /// nesses casos o português segue o gênero da palavra ("a trepadeira", "o espinheiro"), não le/ume.
        /// Continuam neutros: quem tem o gênero no blueprint/propriedade (Gender, RandomGender), nome próprio,
        /// o jogador, clones e aldeões nomeados.
        /// </summary>
        public static bool NaoEspecificoPadrao(GameObject obj)
        {
            try
            {
                if (obj == null || obj.IsPlayer() || obj.IsOriginalPlayerBody() || obj.HasProperName) return false;
                if (!string.IsNullOrEmpty(obj.GetPropertyOrTag("Gender")) || !string.IsNullOrEmpty(obj.GetPropertyOrTag("RandomGender"))) return false;
                if (obj.HasProperty("IsClone") || obj.HasProperty("CloneOf") || obj.HasProperty("NamedVillager")) return false;
                return true;
            }
            catch (Exception) { return false; }
        }

        /// <summary>
        /// Animais não humanoides com sexo sorteado funcionam como epicenos em PT-BR (decisão 3a do Lote D,
        /// GLOSSARIO.md seção 7): artigo, adjetivos e pronomes seguem o gênero da palavra ("a salamandra... ela",
        /// "o urso... ele"). Exclui o jogador, criaturas nomeadas, clones, humanoides, goatfolk e NPCs com diálogo.
        /// </summary>
        public static bool AnimalEpiceno(GameObject obj)
        {
            try
            {
                if (obj == null || obj.IsPlayer() || obj.IsOriginalPlayerBody() || obj.HasProperName) return false;
                if (obj.HasProperty("IsClone") || obj.HasProperty("CloneOf") || obj.HasProperty("NamedVillager")) return false;
                if (obj.HasPart("ConversationScript")) return false;
                var bp = obj.GetBlueprint();
                if (bp == null) return false;
                if (!bp.DescendsFrom("BaseAnimal") && !bp.DescendsFrom("Animal")) return false;
                if (bp.DescendsFrom("BaseHumanoid") || bp.DescendsFrom("Humanoid") || bp.DescendsFrom("Goatfolk")) return false;
                // Se o blueprint fixa um sexo explícito (ex.: javali M, rainha F), respeita o blueprint;
                // só torna epiceno o sexo sorteado (RandomGender).
                if (!string.IsNullOrEmpty(obj.GetPropertyOrTag("Gender")) && string.IsNullOrEmpty(obj.GetPropertyOrTag("RandomGender")))
                    return false;
                return true;
            }
            catch (Exception) { return false; }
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

        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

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
                bool capital = __result.Length > 0 && char.IsUpper(__result[0]);
                string name = __originalMethod.Name;
                string pt = null;

                if (Array.IndexOf(PronounMethods, name) >= 0)
                {
                    string[] f = PortugueseGender.Formas(Object);
                    if (f == null) return; // jogador / PronounSets.xml já traduzido
                    switch (name)
                    {
                        case "Subjective":
                        case "Objective": pt = f[0]; break;
                        case "Possessive": pt = f[0] == "Ele" ? "Seu" : "seu"; break; // concorda com a coisa possuída
                        case "SubstantivePossessive": pt = f[1]; break;
                        case "Reflexive": pt = f[2]; break;
                    }
                    if (PortugueseGender.IsDivine(Object)) capital = true;
                }
                else
                {
                    pt = TranslateTerm(__result, PortugueseGender.Classify(Object));
                    if (PortugueseGender.IsDivine(Object)) capital = true;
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
                case "god": return "deus";
                case "godling": return "pequeno deus";
                case "lord": return "senhor";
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
