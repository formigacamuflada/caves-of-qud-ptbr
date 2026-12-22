using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using XRL.Language;
using XRL.World;
using XRL.World.Conversations;
using XRL.World.Conversations.Parts;
using XRL.World.Text;
using XRL.World.Text.Delegates;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Patches cirúrgicos da Etapa 5 para textos de diálogo montados diretamente em C# fora da tabela de strings:
    /// 1) Bloco de reputação do Ritual da Água (WaterRitual.HandleEvent(DisplayTextEvent));
    /// 2) Tags de escolha hardcoded em GetChoiceTagEvent (reputação, iniciar ritual da água,
    ///    aceitar/concluir missão, lutar, entregar livros, exigir reputação, etc.);
    /// 3) Tokens =x.species= e =x.apparentSpecies= (GameObjectReplacers.Species / ApparentSpecies),
    ///    que devolviam a tag inglesa "human", "bear", "crab", etc.
    /// </summary>
    [HarmonyPatch]
    public static class WaterRitualDisplayTextPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(WaterRitual), "HandleEvent", new[] { typeof(DisplayTextEvent) });
        }

        public static void Postfix(DisplayTextEvent E)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || E == null || E.Text == null || E.Text.Length == 0)
                return;

            try
            {
                string s = E.Text.ToString();
                if (s.IndexOf("Your reputation with ", StringComparison.Ordinal) < 0 &&
                    s.IndexOf(" can award an additional ", StringComparison.Ordinal) < 0)
                    return;

                s = s.Replace("Your reputation with ", "Sua reputação com ")
                     .Replace(" is {{C|", " é {{C|")
                     .Replace(" can award an additional {{C|", " pode conceder mais {{C|")
                     .Replace("}} reputation.}}", "}} de reputação.}}");

                E.Text.Clear().Append(s);
            }
            catch (Exception) { }
        }
    }

    internal static class PortugueseChoiceTagTranslator
    {
        internal static string Traduzir(string tag)
        {
            if (string.IsNullOrEmpty(tag)) return tag;
            string s = tag;

            // Tags exatas / comuns fora da tabela de strings
            s = s.Replace("[Fight]", "[Lutar]")
                 .Replace("[Give Books]", "[Entregar Livros]")
                 .Replace("[Select limb to infect]", "[Escolher membro para infectar]")
                 .Replace("[greater victory]", "[vitória maior]")
                 .Replace("[victory]", "[vitória]")
                 .Replace("[Accept Quest - level-based reward]", "[Aceitar Missão — recompensa por nível]")
                 .Replace("[Accept Quest]", "[Aceitar Missão]")
                 .Replace("[Complete Quest Step]", "[Concluir Etapa da Missão]")
                 .Replace("[Complete Quest - level-based reward]", "[Concluir Missão — recompensa por nível]")
                 .Replace("[Complete Quest]", "[Concluir Missão]");

            // Ritual da Água
            s = s.Replace("[begin water ritual; ", "[iniciar ritual da água; ")
                 .Replace("}} dram of ", "}} dracma de ")
                 .Replace("}} drams of ", "}} dracmas de ")
                 .Replace("[learn to cook ", "[aprender a cozinhar ")
                 .Replace("[become infected with ", "[ser infectado por ")
                 .Replace("[gain ", "[ganhar ")
                 .Replace("{{W|skill points}}", "{{W|pontos de perícia}}")
                 .Replace("[learn ", "[aprender ")
                 .Replace("}} reputation]", "}} de reputação]")
                 .Replace(" reputation]", " de reputação]");

            // RequireReputation
            s = s.Replace("[Hated by ", "[Odiado por ")
                 .Replace("[Disliked by ", "[Malquisto por ")
                 .Replace("[Indifferent to ", "[Indiferente a ")
                 .Replace("[Liked by ", "[Bem-quisto por ")
                 .Replace("[Loved by ", "[Amado por ");

            return s;
        }
    }

    [HarmonyPatch]
    public static class ConversationChoiceTagForPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(GetChoiceTagEvent), "For", new[] { typeof(IConversationElement), typeof(string) });
        }

        public static void Postfix(ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
                return;
            try
            {
                __result = PortugueseChoiceTagTranslator.Traduzir(__result);
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class ConversationChoiceTagTryPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(GetChoiceTagEvent), "Try", new[] { typeof(IConversationElement), typeof(string).MakeByRefType() });
        }

        public static void Postfix(ref string Tag, bool __result)
        {
            if (!__result || !PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(Tag))
                return;
            try
            {
                Tag = PortugueseChoiceTagTranslator.Traduzir(Tag);
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class SpeciesTokenPatch
    {
        private static readonly Dictionary<string, string> Especies = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "aloe", "babosa" },
            { "amoeba", "ameba" },
            { "ant", "formiga" },
            { "antelope", "antílope" },
            { "ape", "símio" },
            { "azurepuff", "bufa-anil" },
            { "baboon", "babuíno" },
            { "badger", "texugo" },
            { "baetyl", "bétilo" },
            { "bat", "morcego" },
            { "bear", "urso" },
            { "beetle", "besouro" },
            { "bipedal robot", "robô bípede" },
            { "bird", "ave" },
            { "bush", "arbusto" },
            { "cat", "gato" },
            { "catfish", "bagre" },
            { "centipede", "centopeia" },
            { "chameleon", "camaleão" },
            { "clam", "marisco" },
            { "crab", "caranguejo" },
            { "cragmensch", "cragmensch" },
            { "croc", "crocodilo" },
            { "crow", "corvo" },
            { "crystal", "cristal" },
            { "dawnglider", "planador-da-aurora" },
            { "dog", "cão" },
            { "dragonfly", "libélula" },
            { "dromad", "dromad" },
            { "eel", "enguia" },
            { "equine", "equino" },
            { "fish", "peixe" },
            { "flamingo", "flamingo" },
            { "flower", "flor" },
            { "fly", "mosca" },
            { "fractus", "fractus" },
            { "frog", "sapo" },
            { "gibbon", "gibão" },
            { "goat", "cabra" },
            { "goatfolk", "goatfolk" },
            { "goldpuff", "bufa-dourada" },
            { "grass", "capim" },
            { "hexapedal robot", "robô hexápode" },
            { "hindren", "hindren" },
            { "horse", "cavalo" },
            { "hover robot", "robô flutuante" },
            { "humanoid robot", "robô humanoide" },
            { "humor", "humor" },
            { "iguana", "iguana" },
            { "infrastructure", "infraestrutura" },
            { "jadepuff", "bufa-jade" },
            { "jelly", "água-viva" },
            { "knollworm", "verme-de-outeiro" },
            { "lagroot", "raiz-lag" },
            { "lah", "lah" },
            { "lamprey", "lampreia" },
            { "leech", "sanguessuga" },
            { "lichen", "líquen" },
            { "lilypad", "nenúfar" },
            { "living flesh", "carne viva" },
            { "mecha", "mecha" },
            { "mopango", "mopango" },
            { "moth", "mariposa" },
            { "oddity", "curiosidade" },
            { "ooze", "lodo" },
            { "perch", "perca" },
            { "pig", "porco" },
            { "prickler", "espinhento" },
            { "quadrupedal robot", "robô quadrúpede" },
            { "qudzu", "qudzu" },
            { "root", "raiz" },
            { "rosepuff", "bufa-rosa" },
            { "salamander", "salamandra" },
            { "salthopper", "gafanhoto-do-sal" },
            { "scorpion", "escorpião" },
            { "shark", "tubarão" },
            { "sheyd", "sheyd" },
            { "slug", "lesma" },
            { "slynth", "slynth" },
            { "snail", "caracol" },
            { "snapjaw", "snapjaw" },
            { "spider", "aranha" },
            { "star", "estrela" },
            { "succulent", "suculenta" },
            { "svardym", "svardym" },
            { "swine", "suíno" },
            { "tick", "carrapato" },
            { "tortoise", "tartaruga" },
            { "tree", "árvore" },
            { "tripedal robot", "robô trípede" },
            { "troll", "troll" },
            { "turret", "torreta" },
            { "urchin", "ouriço" },
            { "urshiib", "urshiib" },
            { "vantaflower", "vantaflor" },
            { "vine", "trepadeira" },
            { "wheeled robot", "robô com rodas" },
            { "woodsprog", "woodsprog" },
            { "worm", "verme" },
        };

        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods()
        {
            var m1 = AccessTools.Method(typeof(GameObjectReplacers), nameof(GameObjectReplacers.Species), new[] { typeof(VariableContext), typeof(GameObject) });
            if (m1 != null) yield return m1;
            var m2 = AccessTools.Method(typeof(GameObjectReplacers), nameof(GameObjectReplacers.ApparentSpecies), new[] { typeof(VariableContext), typeof(GameObject) });
            if (m2 != null) yield return m2;
        }

        public static bool Prefix(MethodBase __originalMethod, VariableContext Context, GameObject Object)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Context == null || Object == null)
                return true;

            try
            {
                bool apparent = __originalMethod.Name == nameof(GameObjectReplacers.ApparentSpecies);
                string raw = (apparent ? Object.GetApparentSpecies() : Object.GetSpecies()) ?? Context.Default;
                if (string.IsNullOrEmpty(raw))
                    return true;

                string pt;
                if (string.Equals(raw, "human", StringComparison.OrdinalIgnoreCase))
                {
                    var g = PortugueseGender.Classify(Object);
                    pt = PortugueseGender.Pick(g, "humano", "humana", "humane", "humane", "humanos", "humanas");
                }
                else if (!Especies.TryGetValue(raw, out pt))
                {
                    pt = raw;
                }

                Context.Value.Append(pt);
                if (Context.Capitalize)
                    Translator.InitUpper(Context.Value);
                return false;
            }
            catch (Exception)
            {
                return true;
            }
        }
    }
}
