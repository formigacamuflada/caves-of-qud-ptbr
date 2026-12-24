using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using XRL.Language;
using XRL.World;
using XRL.World.Text;
using XRL.World.Text.Delegates;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Categoria de gênero gramatical em português de um objeto/personagem (ver GLOSSARIO.md, seção 6).
    /// </summary>
    public enum GeneroPT
    {
        Masculino,       // o/ele/o
        Feminino,        // a/ela/a
        Neutro,          // ê/elu/e (sistema elu): "they" singular, hartind, xe/xem (ilu)
        NeutroLe,        // le/elu/e: neopronome sie/hir
        NeutroIle,       // ê/ile/e (sistema ile): elverson (ey/em/eir), ze/zir
        NeutroIlo,       // i/ilo/i: neuterperson (it/its pessoal)
        PluralMasculino, // os/eles/os
        PluralFeminino,  // as/elas/as
        PluralNeutro     // ês/elus/es: plural, collective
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
                    return obj.Brain == null ? FromWord(obj) : GeneroPT.PluralNeutro;
                case "males":
                    return GeneroPT.PluralMasculino;
                case "females":
                    return GeneroPT.PluralFeminino;
                case "neuter":
                    return FromWord(obj);
                case "neuterperson":
                    return NeutroPessoalNaoHumanoide(obj) ? FromWord(obj) : GeneroPT.NeutroIlo;
            }

            // Conjuntos de pronomes (PronounSets.xml, neopronomes, gerados pelo jogo, divinos).
            if (provider != null && !(provider is Gender))
            {
                PronounKind kind = KindOf(provider);
                switch (kind)
                {
                    case PronounKind.Divino:
                    case PronounKind.Masculino: return GeneroPT.Masculino;
                    case PronounKind.Feminino: return GeneroPT.Feminino;
                    case PronounKind.Ile: return GeneroPT.NeutroIle;
                    case PronounKind.Ilo: return GeneroPT.NeutroIlo;
                    case PronounKind.Plural: return GeneroPT.PluralNeutro;
                    case PronounKind.Coisa: return FromWord(obj);
                    case PronounKind.JaTraduzido:
                        switch (provider.Subjective?.ToLowerInvariant())
                        {
                            case "ele": return GeneroPT.Masculino;
                            case "ela": return GeneroPT.Feminino;
                            case "eles": return GeneroPT.PluralMasculino;
                            case "elas": return GeneroPT.PluralFeminino;
                            case "elus": return GeneroPT.PluralNeutro;
                            case "ile": return GeneroPT.NeutroIle;
                            case "ilo": return GeneroPT.NeutroIlo;
                            case "elu":
                                return name.StartsWith("elu/elu/") || name.StartsWith("sie/")
                                    ? GeneroPT.NeutroLe
                                    : GeneroPT.Neutro;
                            default: return GeneroPT.Neutro;
                        }
                    case PronounKind.Elu:
                        return name.StartsWith("sie/") ? GeneroPT.NeutroLe : GeneroPT.Neutro;
                    default: return GeneroPT.Neutro;
                }
            }
            if (name.Contains("/")) return GeneroPT.Neutro;
            if (provider != null)
            {
                if (provider.Plural) return GeneroPT.PluralNeutro;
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
        public enum PronounKind { JaTraduzido, Jogador, Masculino, Feminino, Plural, Coisa, Elu, Ilu, Ile, Ilo, Divino }

        private static bool EhConjuntoPessoaIt(IPronounProvider p)
        {
            if (p == null) return false;
            string n = p.Name?.ToLowerInvariant() ?? string.Empty;
            if (n.Contains("/human/") || n.Contains("/pessoa/")) return true;
            string pt = p.PersonTerm?.ToLowerInvariant() ?? string.Empty;
            return pt == "human" || pt == "pessoa";
        }

        public static PronounKind KindOf(IPronounProvider p)
        {
            string subj = p?.Subjective ?? string.Empty;
            string low = subj.ToLowerInvariant();
            switch (low)
            {
                case "você": case "vocês": case "elu": case "elus": case "ilu": case "ile": case "ilo":
                case "ele": case "ela": case "eles": case "elas":
                    return PronounKind.JaTraduzido;   // traduzido pelo PronounSets.xml do mod
                case "you": return PronounKind.Jogador;
                case "xe": return PronounKind.Ilu;
                case "ze": case "ey": return PronounKind.Ile;
                case "sie": return PronounKind.Elu;
                case "it": return EhConjuntoPessoaIt(p) ? PronounKind.Ilo : PronounKind.Coisa;
            }
            if (subj == "He") return PronounKind.Divino;       // conjunto divino (ex.: Oboroqoru), com maiúscula
            if (low == "he") return PronounKind.Masculino;
            if (low == "she") return PronounKind.Feminino;
            if (low == "they") return p.Plural ? PronounKind.Plural : PronounKind.Elu;
            return PronounKind.Elu;                              // gerados pelo jogo, qe/qem/qyr e desconhecidos
        }

        /// Formas em português: sujeito/objeto, contração "de + pronome", reflexivo. null = manter o texto original.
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
                    Pick(g, "ele", "ela", "elu", "ile", "ilo", "eles", "elas", "elus"),
                    Pick(g, "dele", "dela", "delu", "dile", "dilo", "deles", "delas", "delus"),
                    Pick(g, "si mesmo", "si mesma", "si mesme", "si mesme", "si mesmi", "si mesmos", "si mesmas", "si mesmes")
                };
            }
            switch (KindOf(p))
            {
                case PronounKind.Divino: return new[] { "Ele", "Dele", "Si Mesmo" };
                case PronounKind.Masculino: return new[] { "ele", "dele", "si mesmo" };
                case PronounKind.Feminino: return new[] { "ela", "dela", "si mesma" };
                case PronounKind.Plural: return new[] { "elus", "delus", "si mesmes" };
                case PronounKind.Ilu: return new[] { "ilu", "dilu", "si mesme" };
                case PronounKind.Ile: return new[] { "ile", "dile", "si mesme" };
                case PronounKind.Ilo: return new[] { "ilo", "dilo", "si mesmi" };
                case PronounKind.Elu: return new[] { "elu", "delu", "si mesme" };
                case PronounKind.Coisa:
                    GeneroPT g = Classify(obj);
                    return new[]
                    {
                        Pick(g, "ele", "ela", "ele", "ele", "ilo", "eles", "elas", "eles"),
                        Pick(g, "dele", "dela", "dele", "dele", "dilo", "deles", "delas", "deles"),
                        Pick(g, "si mesmo", "si mesma", "si mesmo", "si mesmo", "si mesmi", "si mesmos", "si mesmas", "si mesmos")
                    };
                default: return null; // JaTraduzido / Jogador: o XML do mod já cuida
            }
        }

        public static GeneroPT ClassifyProvider(IPronounProvider provider, string fallbackName = null)
        {
            if (provider == null)
            {
                if (!string.IsNullOrEmpty(fallbackName))
                {
                    TranslatorPortuguese.ResolveGenderAndNumber(null, fallbackName, out bool fem, out bool pl);
                    if (pl) return fem ? GeneroPT.PluralFeminino : GeneroPT.PluralMasculino;
                    return fem ? GeneroPT.Feminino : GeneroPT.Masculino;
                }
                return GeneroPT.Masculino;
            }
            string name = provider.Name?.ToLowerInvariant() ?? string.Empty;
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
                    return GeneroPT.PluralNeutro;
                case "males":
                    return GeneroPT.PluralMasculino;
                case "females":
                    return GeneroPT.PluralFeminino;
                case "neuterperson":
                    return GeneroPT.NeutroIlo;
                case "neuter":
                    if (!string.IsNullOrEmpty(fallbackName))
                    {
                        TranslatorPortuguese.ResolveGenderAndNumber(null, fallbackName, out bool fem, out bool pl);
                        if (pl) return fem ? GeneroPT.PluralFeminino : GeneroPT.PluralMasculino;
                        return fem ? GeneroPT.Feminino : GeneroPT.Masculino;
                    }
                    return GeneroPT.Masculino;
            }

            if (!(provider is Gender))
            {
                switch (KindOf(provider))
                {
                    case PronounKind.Divino:
                    case PronounKind.Masculino: return GeneroPT.Masculino;
                    case PronounKind.Feminino: return GeneroPT.Feminino;
                    case PronounKind.Ile: return GeneroPT.NeutroIle;
                    case PronounKind.Ilo: return GeneroPT.NeutroIlo;
                    case PronounKind.Plural: return GeneroPT.PluralNeutro;
                    case PronounKind.Coisa:
                        if (!string.IsNullOrEmpty(fallbackName))
                        {
                            TranslatorPortuguese.ResolveGenderAndNumber(null, fallbackName, out bool fem, out bool pl);
                            if (pl) return fem ? GeneroPT.PluralFeminino : GeneroPT.PluralMasculino;
                            return fem ? GeneroPT.Feminino : GeneroPT.Masculino;
                        }
                        return GeneroPT.Masculino;
                    case PronounKind.JaTraduzido:
                        switch (provider.Subjective?.ToLowerInvariant())
                        {
                            case "ele": return GeneroPT.Masculino;
                            case "ela": return GeneroPT.Feminino;
                            case "eles": return GeneroPT.PluralMasculino;
                            case "elas": return GeneroPT.PluralFeminino;
                            case "elus": return GeneroPT.PluralNeutro;
                            case "ile": return GeneroPT.NeutroIle;
                            case "ilo": return GeneroPT.NeutroIlo;
                            case "elu":
                                return name.StartsWith("elu/elu/") || name.StartsWith("sie/")
                                    ? GeneroPT.NeutroLe
                                    : GeneroPT.Neutro;
                            default: return GeneroPT.Neutro;
                        }
                    case PronounKind.Elu:
                        return name.StartsWith("sie/") ? GeneroPT.NeutroLe : GeneroPT.Neutro;
                    default: return GeneroPT.Neutro;
                }
            }

            if (provider.Plural) return GeneroPT.PluralNeutro;
            if (provider.PseudoPlural) return GeneroPT.Neutro;
            string subj = provider.Subjective?.ToLowerInvariant();
            if (subj == "she") return GeneroPT.Feminino;
            if (subj == "he") return GeneroPT.Masculino;
            return GeneroPT.Masculino;
        }

        public static string[] FormasForProvider(IPronounProvider p, string fallbackName = null)
        {
            if (p == null) return null;
            if (p is Gender)
            {
                GeneroPT g = ClassifyProvider(p, fallbackName);
                return new[]
                {
                    Pick(g, "ele", "ela", "elu", "ile", "ilo", "eles", "elas", "elus"),
                    Pick(g, "dele", "dela", "delu", "dile", "dilo", "deles", "delas", "delus"),
                    Pick(g, "si mesmo", "si mesma", "si mesme", "si mesme", "si mesmi", "si mesmos", "si mesmas", "si mesmes")
                };
            }
            switch (KindOf(p))
            {
                case PronounKind.Divino: return new[] { "Ele", "Dele", "Si Mesmo" };
                case PronounKind.Masculino: return new[] { "ele", "dele", "si mesmo" };
                case PronounKind.Feminino: return new[] { "ela", "dela", "si mesma" };
                case PronounKind.Plural: return new[] { "elus", "delus", "si mesmes" };
                case PronounKind.Ilu: return new[] { "ilu", "dilu", "si mesme" };
                case PronounKind.Ile: return new[] { "ile", "dile", "si mesme" };
                case PronounKind.Ilo: return new[] { "ilo", "dilo", "si mesmi" };
                case PronounKind.Elu: return new[] { "elu", "delu", "si mesme" };
                case PronounKind.Coisa:
                    GeneroPT g = ClassifyProvider(p, fallbackName);
                    return new[]
                    {
                        Pick(g, "ele", "ela", "ele", "ele", "ilo", "eles", "elas", "eles"),
                        Pick(g, "dele", "dela", "dele", "dele", "dilo", "deles", "delas", "deles"),
                        Pick(g, "si mesmo", "si mesma", "si mesmo", "si mesmo", "si mesmi", "si mesmos", "si mesmas", "si mesmos")
                    };
                default: return null;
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

        private static readonly HashSet<string> ConversasGenericasAnimais = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "Animals", "Antelopes", "Apes", "Birds", "Clams", "Crabs", "Fish", "Frogs",
            "Fungi", "Goats", "Insects", "Oozes", "Plants", "Reptiles", "Robots", "Spiders",
            "Tortoises", "WaterBirds", "Worms"
        };

        /// <summary>
        /// Em Creatures.xml, a Freehold atribui Gender="neuterperson" a todas as bases de monstros/plantas/robôs
        /// não mamíferos (BasePlant, BaseOoze, BaseInsect, BaseSpider, BaseCrab, BaseFish, BaseWorm, BaseClam,
        /// BaseUrchin, TinkerTurret, Galgal, Mimic...) para que usem "it/its" em inglês.
        /// Em PT-BR, apenas pessoas/entidades nomeadas, o jogador, clones, humanoides e NPCs com diálogo próprio
        /// (ex.: Tikva, Dreamer, Euclid, jogador/mascote com i/ilo/i) usam o conjunto i/ilo/i; criaturas genéricas
        /// sem nome próprio seguem o gênero gramatical da palavra ("um marfim jovem", "uma cunha gelatinosa").
        /// </summary>
        public static bool NeutroPessoalNaoHumanoide(GameObject obj)
        {
            try
            {
                if (obj == null || obj.IsPlayer() || obj.IsOriginalPlayerBody() || obj.HasProperName) return false;
                if (obj.HasProperty("IsClone") || obj.HasProperty("CloneOf") || obj.HasProperty("NamedVillager")) return false;
                var conv = obj.GetPart<XRL.World.Parts.ConversationScript>();
                if (conv != null && !string.IsNullOrEmpty(conv.ConversationID)
                    && !ConversasGenericasAnimais.Contains(conv.ConversationID))
                    return false;
                var bp = obj.GetBlueprint();
                if (bp != null && (bp.DescendsFrom("BaseHumanoid") || bp.DescendsFrom("Humanoid")))
                    return false;
                return true;
            }
            catch (Exception) { return false; }
        }

        /// <summary>
        /// Animais não humanoides com sexo sorteado funcionam como epicenos em PT-BR (decisão 3a do Lote D,
        /// GLOSSARIO.md seção 7): artigo, adjetivos e pronomes seguem o gênero da palavra ("a salamandra... ela",
        /// "o urso... ele"). Exclui o jogador, criaturas nomeadas, clones, humanoides, goatfolk e NPCs com diálogo
        /// próprio (ignorando conversas genéricas de sons de animais herdadas de BaseAnimal).
        /// </summary>
        public static bool AnimalEpiceno(GameObject obj)
        {
            try
            {
                if (obj == null || obj.IsPlayer() || obj.IsOriginalPlayerBody() || obj.HasProperName) return false;
                if (obj.HasProperty("IsClone") || obj.HasProperty("CloneOf") || obj.HasProperty("NamedVillager")) return false;
                var conv = obj.GetPart<XRL.World.Parts.ConversationScript>();
                if (conv != null && !string.IsNullOrEmpty(conv.ConversationID)
                    && !ConversasGenericasAnimais.Contains(conv.ConversationID))
                    return false;
                var bp = obj.GetBlueprint();
                if (bp == null) return false;
                // Babuínos comuns herdam de BaseApe/BaseHumanoid, mas "babuíno" é epiceno (masculino) em PT-BR
                if (bp.DescendsFrom("BaseBaboon")) return true;
                if (!bp.DescendsFrom("BaseAnimal") && !bp.DescendsFrom("Animal")) return false;
                if (bp.DescendsFrom("BaseHumanoid") || bp.DescendsFrom("Humanoid") || bp.DescendsFrom("Goatfolk")
                    || bp.DescendsFrom("BaseHindren") || bp.DescendsFrom("BaseUrshiib") || bp.DescendsFrom("BaseDromad")
                    || bp.DescendsFrom("BaseMopango") || bp.DescendsFrom("BaseSlynth"))
                    return false;
                return true;
            }
            catch (Exception) { return false; }
        }

        public static bool IsPlural(GeneroPT g) =>
            g == GeneroPT.PluralMasculino || g == GeneroPT.PluralFeminino || g == GeneroPT.PluralNeutro;

        /// Deriva a desinência -i/-is do conjunto i/ilo/i a partir da forma neutra em -e/-es.
        public static string ParaI(string n)
        {
            if (string.IsNullOrEmpty(n)) return n;
            if (n == "e") return "i";
            if (n == "E") return "I";
            if (n == "es") return "is";
            if (n == "Es") return "Is";
            if (n.EndsWith("e", StringComparison.Ordinal)) return n.Substring(0, n.Length - 1) + "i";
            if (n.EndsWith("es", StringComparison.Ordinal)) return n.Substring(0, n.Length - 2) + "is";
            return n;
        }

        /// Deriva a forma plural neutra quando o parâmetro pm também está no plural.
        public static string ParaPluralNeutro(string n, string pm)
        {
            if (string.IsNullOrEmpty(n)) return n;
            bool pmPlural = !string.IsNullOrEmpty(pm) && pm.EndsWith("s", StringComparison.Ordinal);
            if (!pmPlural || n.EndsWith("s", StringComparison.Ordinal)) return n;
            return n + "s";
        }

        public static string Pick(GeneroPT g, string m, string f, string n, string ile, string pm, string pf)
            => Pick(g, m, f, n, ile, ParaI(n), pm, pf, ParaPluralNeutro(n, pm));

        public static string Pick(GeneroPT g, string m, string f, string n, string ile, string ilo, string pm, string pf, string pn)
        {
            switch (g)
            {
                case GeneroPT.Feminino: return f;
                case GeneroPT.Neutro:
                case GeneroPT.NeutroLe: return n;
                case GeneroPT.NeutroIle: return ile;
                case GeneroPT.NeutroIlo: return ilo;
                case GeneroPT.PluralMasculino: return pm;
                case GeneroPT.PluralFeminino: return pf;
                case GeneroPT.PluralNeutro: return pn;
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
        internal static string TranslateTerm(string english, GeneroPT g)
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
                case "child": return PortugueseGender.Pick(g, "filho", "filha", "filhe", "filhe", "filhi", "filhos", "filhas", "filhes");
                case "children": return "crianças";
                case "faun": return "filhote";
                case "friend": return PortugueseGender.Pick(g, "amigo", "amiga", "amigue", "amigue", "amigui", "amigos", "amigas", "amigues");
                case "friends": return PortugueseGender.Pick(g, "amigos", "amigas", "amigues", "amigues", "amiguis", "amigos", "amigas", "amigues");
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
                case "sibling": return PortugueseGender.Pick(g, "irmão", "irmã", "irmane", "irmane", "irmani", "irmãos", "irmãs", "irmanes");
                case "sibs":
                case "siblings": return PortugueseGender.Pick(g, "irmãos", "irmãs", "irmanes", "irmanes", "irmanis", "irmãos", "irmãs", "irmanes");
                case "father": return "pai";
                case "mother": return "mãe";
                case "fathers": return "pais";
                case "mothers": return "mães";
                case "parent":
                case "progenitor": return PortugueseGender.Pick(g, "pai", "mãe", "progenitore", "progenitore", "progenitori", "pais", "mães", "progenitores");
                case "parents":
                case "progenitors": return "progenitores";
                default: return null; // termo desconhecido (mod/gerado): mantém o original
            }
        }
    }

    /// <summary>
    /// Pronomes, artigos e termos de GenderedNounReplacers (=person.Subjective=, =person.objective=,
    /// =person.possessive=, =person.a.name=, =person.t=, =person.is=...) usados em HistoricEvents
    /// (como CorruptAdministrator, BecomesKnownFor e FoundAsBabe).
    /// </summary>
    [HarmonyPatch]
    public static class PortugueseGenderedNounReplacerPatch
    {
        private static readonly string[] SupportedMethods =
        {
            "Subjective", "Objective", "Possessive", "SubstantivePossessive", "Reflexive",
            "PersonTerm", "ImmaturePersonTerm", "FormalAddressTerm", "OffspringTerm", "SiblingTerm", "ParentTerm",
            "IndicativeProximal", "IndicativeDistal",
            "WithDefiniteArticle", "WithIndefiniteArticle", "WithIndefiniteArticleIfPlural", "IndefiniteArticle",
            "Is", "Itis"
        };

        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods()
        {
            var type = AccessTools.TypeByName("XRL.World.Text.Delegates.GenderedNounReplacers");
            if (type == null) yield break;
            foreach (var m in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            {
                if (Array.IndexOf(SupportedMethods, m.Name) < 0) continue;
                var ps = m.GetParameters();
                if (m.ReturnType == typeof(string) && ps.Length == 2 && ps[1].ParameterType == typeof(GenderedNoun))
                    yield return m;
            }
        }

        public static void Postfix(MethodBase __originalMethod, VariableContext Context, GenderedNoun Noun, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
                return;
            try
            {
                string method = __originalMethod.Name;
                bool capital = (Context != null && Context.Capitalize) || (__result.Length > 0 && char.IsUpper(__result[0]));
                GeneroPT g = PortugueseGender.ClassifyProvider(Noun.Pronouns, Noun.Name);
                string[] f = PortugueseGender.FormasForProvider(Noun.Pronouns, Noun.Name);
                string pt = null;

                switch (method)
                {
                    case "Subjective":
                    case "Objective":
                        if (f != null) pt = f[0];
                        break;
                    case "Possessive":
                        if (f != null) pt = f[0] == "Ele" ? "Seu" : "seu";
                        break;
                    case "SubstantivePossessive":
                        if (f != null) pt = f[1];
                        break;
                    case "Reflexive":
                        if (f != null) pt = f[2];
                        break;
                    case "PersonTerm":
                    case "ImmaturePersonTerm":
                    case "FormalAddressTerm":
                    case "OffspringTerm":
                    case "SiblingTerm":
                    case "ParentTerm":
                        pt = PortuguesePronounReplacerPatch.TranslateTerm(__result, g);
                        break;
                    case "IndicativeProximal":
                        pt = PortugueseGender.Pick(g, "este", "esta", "estu", "estu", "isto", "estes", "estas", "estus");
                        break;
                    case "IndicativeDistal":
                        pt = PortugueseGender.Pick(g, "aquele", "aquela", "aquelu", "aquelu", "aquilo", "aqueles", "aquelas", "aquelus");
                        break;
                    case "Is":
                        pt = PortugueseGender.IsPlural(g) ? "estão" : "está";
                        break;
                    case "Itis":
                        if (f != null)
                            pt = f[0] + (PortugueseGender.IsPlural(g) ? " estão" : " está");
                        break;
                    case "WithDefiniteArticle":
                        if (!Noun.Proper && !string.IsNullOrEmpty(Noun.Name))
                        {
                            TranslatorPortuguese.ResolveGenderAndNumber(null, Noun.Name, out bool fem, out bool wordPl);
                            bool pl = wordPl || (Noun.Pronouns != null && Noun.Pronouns.Plural);
                            string art = pl ? (fem ? "as" : "os") : (fem ? "a" : "o");
                            __result = (Context != null && Context.Capitalize ? PortugueseGender.Capitalize(art) : art) + " " + Noun.Name;
                        }
                        return;
                    case "WithIndefiniteArticle":
                        if (!Noun.Proper && !string.IsNullOrEmpty(Noun.Name))
                        {
                            TranslatorPortuguese.ResolveGenderAndNumber(null, Noun.Name, out bool fem, out bool wordPl);
                            bool pl = wordPl || (Noun.Pronouns != null && Noun.Pronouns.Plural);
                            string art = pl ? (fem ? "umas" : "uns") : (fem ? "uma" : "um");
                            __result = (Context != null && Context.Capitalize ? PortugueseGender.Capitalize(art) : art) + " " + Noun.Name;
                        }
                        return;
                    case "WithIndefiniteArticleIfPlural":
                        if (!Noun.Proper && !string.IsNullOrEmpty(Noun.Name) &&
                            !(Noun.Pronouns != null && (Noun.Pronouns.Plural || Noun.Pronouns.PseudoPlural)))
                        {
                            TranslatorPortuguese.ResolveGenderAndNumber(null, Noun.Name, out bool fem, out bool wordPl);
                            string art = wordPl ? (fem ? "umas" : "uns") : (fem ? "uma" : "um");
                            __result = (Context != null && Context.Capitalize ? PortugueseGender.Capitalize(art) : art) + " " + Noun.Name;
                        }
                        return;
                    case "IndefiniteArticle":
                        if (!Noun.Proper)
                        {
                            TranslatorPortuguese.ResolveGenderAndNumber(null, Noun.Name ?? string.Empty, out bool fem, out bool wordPl);
                            bool pl = wordPl || (Noun.Pronouns != null && Noun.Pronouns.Plural);
                            string art = pl ? (fem ? "umas " : "uns ") : (fem ? "uma " : "um ");
                            __result = Context != null && Context.Capitalize ? PortugueseGender.Capitalize(art) : art;
                        }
                        return;
                }

                if (!string.IsNullOrEmpty(pt))
                    __result = capital ? PortugueseGender.Capitalize(pt) : pt;
            }
            catch (Exception)
            {
            }
        }
    }
}
