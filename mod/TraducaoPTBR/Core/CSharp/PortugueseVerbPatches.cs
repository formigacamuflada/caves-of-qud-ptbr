using System;
using System.Collections.Generic;
using HarmonyLib;
using XRL.Language;
using XRL.World;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Conjugação verbal PT-BR para os tokens de verbo do jogo (=x.verb:...=, =x.Does:...=).
    ///
    /// Convenção dos textos traduzidos: o argumento do token é o verbo na 3ª pessoa do SINGULAR
    /// do presente (ou de outro tempo), ex.: =subject.Does:sofre=, =object.verb:cai=.
    /// Essa forma já serve para "você" e para sujeitos no singular; para sujeitos no plural
    /// o motor gera a forma plural (sofre → sofrem, é → são, tem → têm, caiu → caíram).
    ///
    /// Verbos em inglês (textos ainda não traduzidos) são deixados com o comportamento original do jogo.
    /// </summary>
    public static class PortugueseVerbs
    {
        /// Verbos em inglês usados pelo jogo: ao encontrá-los, o patch não interfere.
        public static readonly HashSet<string> EnglishVerbs = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "absorb",
            "activate",
            "add",
            "already",
            "am",
            "amputate",
            "appear",
            "appears",
            "are",
            "aren't",
            "ask",
            "asks",
            "attack",
            "attacks",
            "attempt",
            "attune",
            "backswing",
            "bandage",
            "bask",
            "be",
            "bear",
            "beat",
            "become",
            "becomes",
            "been",
            "begin",
            "begins",
            "beguile",
            "being",
            "believe",
            "believes",
            "blink",
            "block",
            "blocks",
            "blow",
            "blur",
            "break",
            "breaks",
            "breathe",
            "bring",
            "brings",
            "build",
            "builds",
            "bump",
            "burn",
            "burns",
            "burrow",
            "burst",
            "buy",
            "buys",
            "buzz",
            "call",
            "calls",
            "came",
            "can",
            "can't",
            "cannot",
            "cause",
            "cease",
            "change",
            "changes",
            "charge",
            "chop",
            "clasp",
            "clean",
            "cleave",
            "click",
            "climb",
            "cohere",
            "collapse",
            "collect",
            "collide",
            "comes",
            "conjure",
            "consider",
            "contain",
            "continue",
            "continues",
            "convert",
            "cool",
            "could",
            "create",
            "creates",
            "crumble",
            "crush",
            "cut",
            "cuts",
            "dash",
            "deal",
            "decide",
            "dematerialize",
            "desecrate",
            "destabilize",
            "destroy",
            "destroys",
            "detach",
            "detonate",
            "did",
            "didn't",
            "die",
            "dies",
            "dig",
            "disappear",
            "disarm",
            "discharge",
            "discorporate",
            "disintegrate",
            "dismiss",
            "dissipate",
            "do",
            "dodge",
            "dodges",
            "does",
            "doesn't",
            "don't",
            "draw",
            "drink",
            "drinks",
            "drop",
            "dust",
            "eat",
            "eats",
            "eject",
            "emit",
            "enter",
            "equip",
            "erupt",
            "evade",
            "exit",
            "expect",
            "expel",
            "extinguish",
            "extrude",
            "fail",
            "fall",
            "falls",
            "feel",
            "feels",
            "find",
            "finds",
            "fire",
            "fires",
            "flicker",
            "flinch",
            "fling",
            "flip",
            "flush",
            "focus",
            "follow",
            "follows",
            "found",
            "freeze",
            "freezes",
            "gain",
            "gave",
            "get",
            "gets",
            "give",
            "gives",
            "go",
            "goes",
            "gone",
            "got",
            "grab",
            "grant",
            "grow",
            "grows",
            "had",
            "happen",
            "happens",
            "has",
            "have",
            "heal",
            "hear",
            "hears",
            "help",
            "helps",
            "hiss",
            "hit",
            "hits",
            "hold",
            "holds",
            "hook",
            "howl",
            "hum",
            "identify",
            "ignore",
            "impale",
            "impel",
            "implode",
            "incense",
            "include",
            "includes",
            "infiltrate",
            "intercept",
            "intimidate",
            "invoke",
            "is",
            "juke",
            "jump",
            "jut",
            "keep",
            "keeps",
            "kick",
            "kill",
            "kills",
            "know",
            "knows",
            "lapse",
            "latch",
            "launch",
            "lead",
            "leads",
            "leak",
            "learn",
            "learns",
            "leave",
            "leaves",
            "let",
            "lets",
            "light",
            "live",
            "lives",
            "lock",
            "look",
            "looks",
            "loosen",
            "lop",
            "lose",
            "loses",
            "made",
            "make",
            "makes",
            "manage",
            "match",
            "maul",
            "may",
            "mean",
            "means",
            "meet",
            "meets",
            "melt",
            "melts",
            "might",
            "miss",
            "misses",
            "move",
            "moves",
            "multiply",
            "must",
            "need",
            "needs",
            "offer",
            "offers",
            "ogle",
            "open",
            "opens",
            "pass",
            "pay",
            "pays",
            "peer",
            "penetrate",
            "perform",
            "phase",
            "pick",
            "play",
            "plays",
            "plop",
            "pluck",
            "pony",
            "pop",
            "pounce",
            "pour",
            "press",
            "pull",
            "pulls",
            "push",
            "put",
            "puts",
            "raise",
            "reach",
            "reaches",
            "react",
            "read",
            "reads",
            "rebuke",
            "receive",
            "recharge",
            "recover",
            "recrystallize",
            "reel",
            "reflect",
            "refuse",
            "regenerate",
            "rejoinder",
            "release",
            "remain",
            "remember",
            "report",
            "require",
            "resist",
            "return",
            "reveal",
            "revert",
            "rifle",
            "roar",
            "roll",
            "run",
            "runs",
            "rush",
            "said",
            "saw",
            "say",
            "says",
            "scrounge",
            "seal",
            "see",
            "seem",
            "seems",
            "sees",
            "sell",
            "sells",
            "send",
            "sends",
            "sense",
            "serve",
            "serves",
            "set",
            "sets",
            "shake",
            "shall",
            "shame",
            "shank",
            "shatter",
            "shift",
            "shimmer",
            "shoot",
            "should",
            "shout",
            "show",
            "shower",
            "shows",
            "shrink",
            "sit",
            "sits",
            "slam",
            "slip",
            "slot",
            "smash",
            "sniff",
            "snore",
            "spark",
            "speak",
            "speaks",
            "spend",
            "spends",
            "spew",
            "spin",
            "spit",
            "spot",
            "stand",
            "stands",
            "stare",
            "start",
            "starve",
            "staunch",
            "stay",
            "stays",
            "stiffen",
            "stop",
            "stops",
            "strike",
            "strikes",
            "subdue",
            "suffer",
            "suggest",
            "sunder",
            "swap",
            "swim",
            "swing",
            "swings",
            "swipe",
            "take",
            "takes",
            "taunt",
            "teach",
            "teleport",
            "tell",
            "tells",
            "think",
            "thinks",
            "thirst",
            "throw",
            "throws",
            "tighten",
            "tinker",
            "toast",
            "told",
            "took",
            "toss",
            "touch",
            "trample",
            "transfer",
            "tries",
            "trim",
            "try",
            "turn",
            "understand",
            "unequip",
            "unlock",
            "unroot",
            "unseal",
            "use",
            "uses",
            "vanish",
            "vibrate",
            "voice",
            "wade",
            "wait",
            "waits",
            "wake",
            "walk",
            "walks",
            "wander",
            "want",
            "wants",
            "was",
            "watch",
            "watches",
            "waver",
            "went",
            "were",
            "will",
            "win",
            "wince",
            "wins",
            "won't",
            "work",
            "works",
            "would",
            "write",
            "writes",
            "yell",
            // Usados pelo jogo em Does()/GetVerb(): sem eles o "s" some ("Yrame join you!") e o motor de mensagens entende plural.
            "apply", "arrive", "atomize", "beep", "butcher", "cost",
            "cure", "descend", "determine", "disorient", "extricate", "flash",
            "gift", "harvest", "inject", "join", "lack", "materialize",
            "metabolize", "mill", "piece", "preserve", "provide", "quantum",
            "reclaim", "recombine", "rip", "share", "shy", "slouch",
            "snag", "step", "weigh", "wound",
        };

        /// Palavras que podem vir antes do verbo e não são flexionadas ("se esquiva", "não consegue").
        private static readonly HashSet<string> Clitics = new HashSet<string>(StringComparer.OrdinalIgnoreCase)
        {
            "se", "não", "nem", "lhe", "lhes", "me", "te", "nos", "o", "a", "os", "as", "já", "ainda", "também", "logo", "quase"
        };

        private static readonly Dictionary<string, string> IrregularPlural = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            // presente
            { "é", "são" }, { "está", "estão" }, { "tem", "têm" }, { "vem", "vêm" }, { "vai", "vão" },
            { "dá", "dão" }, { "há", "há" }, { "faz", "fazem" }, { "diz", "dizem" }, { "traz", "trazem" },
            { "põe", "põem" }, { "vê", "veem" }, { "lê", "leem" }, { "crê", "creem" }, { "ri", "riem" },
            { "sorri", "sorriem" }, { "quer", "querem" }, { "requer", "requerem" }, { "provê", "proveem" },
            { "revê", "reveem" }, { "prevê", "preveem" },
            // pretérito perfeito
            { "foi", "foram" }, { "teve", "tiveram" }, { "fez", "fizeram" }, { "esteve", "estiveram" },
            { "pôde", "puderam" }, { "deu", "deram" }, { "viu", "viram" }, { "veio", "vieram" },
            { "disse", "disseram" }, { "pôs", "puseram" }, { "trouxe", "trouxeram" }, { "quis", "quiseram" },
            { "soube", "souberam" }, { "houve", "houve" }, { "coube", "couberam" }, { "caiu", "caíram" },
            { "saiu", "saíram" }, { "atraiu", "atraíram" }, { "possuiu", "possuíram" }, { "destruiu", "destruíram" },
            { "construiu", "construíram" }, { "fugiu", "fugiram" }, { "era", "eram" }, { "ia", "iam" },
            { "tinha", "tinham" }, { "vinha", "vinham" }, { "punha", "punham" }
        };

        /// Quando true (definido por PortugueseDidX.Montar), os verbos já vêm de templates PT-BR
        /// e não devem ser tratados como verbos ingleses mesmo quando homógrafos (ex.: "assume", "implode").
        [ThreadStatic]
        internal static bool ForcePortuguese;

        public static bool LooksEnglish(string verb)
        {
            if (ForcePortuguese) return false;
            if (string.IsNullOrEmpty(verb)) return true;
            string first = verb.Trim().Split(' ')[0];
            return EnglishVerbs.Contains(first);
        }

        /// Conjuga o verbo (dado na 3ª pessoa do singular) para o número pedido.
        public static string Conjugate(string verb, bool plural)
        {
            if (!plural || string.IsNullOrEmpty(verb)) return verb;
            string[] parts = verb.Split(' ');
            for (int i = 0; i < parts.Length; i++)
            {
                if (parts[i].Length == 0 || Clitics.Contains(parts[i])) continue;
                parts[i] = PluralizeVerbWord(parts[i]);
                break;
            }
            return string.Join(" ", parts);
        }

        public static string PluralizeVerbWord(string w)
        {
            if (string.IsNullOrEmpty(w)) return w;
            // preserva sufixos de cor/pontuação simples
            if (IrregularPlural.TryGetValue(w, out string irr)) return MatchCase(w, irr);
            string l = w.ToLowerInvariant();
            if (l.EndsWith("ém")) return w.Substring(0, w.Length - 2) + "êm";      // contém → contêm
            if (l.EndsWith("õe")) return w + "m";                                   // compõe → compõem
            if (l.EndsWith("ói")) return w.Substring(0, w.Length - 2) + "oem";      // destrói → destroem
            if (l.EndsWith("ai") || l.EndsWith("ui")) return w.Substring(0, w.Length - 1) + "em"; // cai → caem, possui → possuem
            if (l.EndsWith("ê")) return w.Substring(0, w.Length - 1) + "eem";       // vê → veem
            if (l.EndsWith("á")) return w.Substring(0, w.Length - 1) + "ão";        // dá → dão
            if (l.EndsWith("ou")) return w.Substring(0, w.Length - 2) + "aram";     // atacou → atacaram
            if (l.EndsWith("eu")) return w.Substring(0, w.Length - 2) + "eram";     // sofreu → sofreram
            if (l.EndsWith("iu")) return w.Substring(0, w.Length - 2) + "iram";     // partiu → partiram
            if (l.EndsWith("z") || l.EndsWith("r") || l.EndsWith("l")) return w + "em"; // conduz → conduzem
            if (l.EndsWith("m") || l.EndsWith("s")) return w;                       // já plural ou invariável
            char c = l[l.Length - 1];
            if ("aeio".IndexOf(c) >= 0) return w + "m";                             // fala → falam, sofre → sofrem
            return w;
        }

        private static string MatchCase(string original, string replacement)
        {
            if (original.Length > 0 && char.IsUpper(original[0]) && replacement.Length > 0)
                return char.ToUpperInvariant(replacement[0]) + replacement.Substring(1);
            return replacement;
        }

        /// Conjuga um verbo em português para o objeto dado (mesma regra de GameObjectGetVerbPatch,
        /// sem depender do método obsoleto GameObject.GetVerb).
        public static string ForObject(GameObject obj, string verb, bool prependSpace = true, bool adjunctAntecedent = false, bool secondPerson = true, bool asIfKnown = false)
        {
            if (string.IsNullOrEmpty(verb)) return string.Empty;
            bool plural = false;
            try
            {
                bool youSubject = secondPerson && obj != null && obj.IsPlayer() && Grammar.AllowSecondPerson;
                if (!adjunctAntecedent && !youSubject && obj != null)
                    plural = obj.GetPlurality(asIfKnown);
                if (youSubject && !adjunctAntecedent)
                {
                    var prov = obj.GetPronounProvider();
                    plural = prov != null && HarmonyLib.Traverse.Create(prov).Property("Plural").GetValue<bool>()
                        && !HarmonyLib.Traverse.Create(prov).Property("PseudoPlural").GetValue<bool>();
                }
            }
            catch (Exception) { plural = false; }
            string conj = Conjugate(verb.Trim(), plural);
            return prependSpace ? " " + conj : conj;
        }
    }

    /// GameObject.GetVerb: flexiona o verbo conforme o sujeito (você/singular → forma dada; plural → plural).
    [HarmonyPatch(typeof(GameObject), nameof(GameObject.GetVerb))]
    public static class GameObjectGetVerbPatch
    {
        public static void Postfix(GameObject __instance, string Verb, bool PrependSpace, bool AdjunctAntecedent, bool SecondPerson, bool AsIfKnown, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(Verb) || PortugueseVerbs.LooksEnglish(Verb))
                return;
            __result = PortugueseVerbs.ForObject(__instance, Verb, PrependSpace, AdjunctAntecedent, SecondPerson, AsIfKnown);
        }
    }

    /// Grammar.ThirdPerson: em português o verbo já chega na 3ª pessoa; não aplicar a regra inglesa (+s).
    [HarmonyPatch(typeof(Grammar), nameof(Grammar.ThirdPerson))]
    public static class GrammarThirdPersonPatch
    {
        public static bool Prefix(string word, bool PrependSpace, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(word) || PortugueseVerbs.LooksEnglish(word))
                return true;
            __result = PrependSpace ? " " + word.Trim() : word.Trim();
            return false;
        }
    }
}

namespace TraducaoPTBR.Language
{
    /// =x.verb:...= quando x é um "GenderedNoun" (ex.: variantes de mutação na criação de personagem, antes de existir
    /// o objeto). O jogo devolve o verbo cru no plural; aqui geramos o plural em português ("despontam", "são").
    [HarmonyLib.HarmonyPatch]
    public static class GenderedNounVerbPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static System.Collections.Generic.IEnumerable<System.Reflection.MethodBase> TargetMethods()
        {
            var type = HarmonyLib.AccessTools.TypeByName("XRL.World.Text.Delegates.GameObjectReplacers");
            if (type == null) yield break;
            foreach (var m in type.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly))
            {
                var ps = m.GetParameters();
                if (m.Name == "Verb" && m.ReturnType == typeof(string) && ps.Length == 2 && ps[1].ParameterType.Name == "GenderedNoun")
                    yield return m;
            }
        }

        public static void Postfix(object Object, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Object == null || string.IsNullOrEmpty(__result)
                || PortugueseVerbs.LooksEnglish(__result))
                return;
            try
            {
                bool plural = HarmonyLib.Traverse.Create(Object).Property("Pronouns").Property("Plural").GetValue<bool>();
                if (plural) __result = PortugueseVerbs.Conjugate(__result.Trim(), true);
            }
            catch (System.Exception) { }
        }
    }
}
