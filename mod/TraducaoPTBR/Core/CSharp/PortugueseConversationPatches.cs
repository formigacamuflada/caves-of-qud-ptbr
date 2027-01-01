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

    /// <summary>
    /// Traduz as direções relativas em parasangas exibidas no Diário ("2 parasangs east and 2 parasangs north
    /// of Red Rock", "near Joppa, 2 strata deep"), montadas hardcoded em XRL.LoreGenerator.GenerateLandmarkDirectionsTo.
    /// </summary>
    [HarmonyPatch]
    public static class LandmarkDirectionsPatch
    {
        private static readonly KeyValuePair<string, string>[] MarcosDe =
        {
            new KeyValuePair<string, string>("the ruins of Joppa", "das ruínas de Joppa"),
            new KeyValuePair<string, string>("the Six Day Stilt", "da Palafita dos Seis Dias"),
            new KeyValuePair<string, string>("the Yd Freehold", "da Terra Franca de Yd"),
            new KeyValuePair<string, string>("Bethesda Susa", "de Bethesda Susa"),
            new KeyValuePair<string, string>("Red Rock", "da Rocha Vermelha"),
            new KeyValuePair<string, string>("Grit Gate", "do Portão do Pedrisco"),
            new KeyValuePair<string, string>("Golgotha", "de Gólgota"),
            new KeyValuePair<string, string>("Kyakukya", "de Kyakukya"),
            new KeyValuePair<string, string>("Omonporch", "de Omonporch"),
            new KeyValuePair<string, string>("Joppa", "de Joppa"),
        };

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.LoreGenerator");
            return type == null ? null : AccessTools.Method(type, "GenerateLandmarkDirectionsTo", new[] { typeof(string), typeof(bool) });
        }

        private static string TraduzirMarcoDe(string marco)
        {
            foreach (var kv in MarcosDe)
                if (string.Equals(marco, kv.Key, StringComparison.Ordinal))
                    return kv.Value;
            return "de " + marco;
        }

        public static void Postfix(ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
                return;

            try
            {
                string s = __result;

                // Profundidade opcional no final: ", 1 strata deep" / ", 3 strata deep"
                string sufixo = "";
                int idxStrata = s.IndexOf(", ", StringComparison.Ordinal);
                if (idxStrata >= 0 && s.EndsWith(" strata deep", StringComparison.Ordinal))
                {
                    string numStr = s.Substring(idxStrata + 2, s.Length - idxStrata - 2 - " strata deep".Length);
                    sufixo = numStr == "1" ? ", 1 estrato abaixo" : ", " + numStr + " estratos abaixo";
                    s = s.Substring(0, idxStrata);
                }

                if (s.StartsWith("near ", StringComparison.Ordinal))
                {
                    __result = "perto " + TraduzirMarcoDe(s.Substring(5)) + sufixo;
                    return;
                }

                int idxOf = s.LastIndexOf(" of ", StringComparison.Ordinal);
                if (idxOf > 0)
                {
                    string dirPart = s.Substring(0, idxOf);
                    string marco = s.Substring(idxOf + 4);
                    dirPart = dirPart
                        .Replace(" parasangs west", " parasangas a oeste")
                        .Replace(" parasang west", " parasanga a oeste")
                        .Replace(" parasangs east", " parasangas a leste")
                        .Replace(" parasang east", " parasanga a leste")
                        .Replace(" parasangs north", " parasangas ao norte")
                        .Replace(" parasang north", " parasanga ao norte")
                        .Replace(" parasangs south", " parasangas ao sul")
                        .Replace(" parasang south", " parasanga ao sul")
                        .Replace(" and ", " e ");
                    __result = dirPart + " " + TraduzirMarcoDe(marco) + sufixo;
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Traduz o livro dinâmico "Heirlooms of Qud" (XRL.World.Parts.HeirloomsBook), cujo título, prefácio de
    /// Sheba Hagadias e categorias de relíquias de família (ItemCategoryDisplayNames) são hardcoded em C#.
    /// </summary>
    [HarmonyPatch]
    public static class HeirloomsBookTitlePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Parts.HeirloomsBook");
            return type == null ? null : AccessTools.Method(type, "GetTitle");
        }

        public static void Postfix(ref string __result)
        {
            if (PortugueseGrammarHelper.IsPortugueseActive && __result == "Heirlooms of Qud")
                __result = "Heranças de Qud";
        }
    }

    [HarmonyPatch]
    public static class HeirloomsBookContentsPatch
    {
        private static readonly KeyValuePair<string, string>[] Categorias =
        {
            new KeyValuePair<string, string>("long blades", "lâminas longas"),
            new KeyValuePair<string, string>("short blades", "lâminas curtas"),
            new KeyValuePair<string, string>("chest pieces", "peitorais"),
            new KeyValuePair<string, string>("bracelets", "braceletes"),
            new KeyValuePair<string, string>("cudgels", "porretes"),
            new KeyValuePair<string, string>("pistols", "pistolas"),
            new KeyValuePair<string, string>("shields", "escudos"),
            new KeyValuePair<string, string>("rifles", "fuzis"),
            new KeyValuePair<string, string>("gloves", "luvas"),
            new KeyValuePair<string, string>("cloaks", "capas"),
            new KeyValuePair<string, string>("helms", "elmos"),
            new KeyValuePair<string, string>("shoes", "calçados"),
            new KeyValuePair<string, string>("axes", "machados"),
        };

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Parts.HeirloomsBook");
            return type == null ? null : AccessTools.Method(type, "GetContents");
        }

        public static void Postfix(ref List<XRL.World.Parts.IBookContents.BookPageInfo> __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __result == null || __result.Count == 0)
                return;

            try
            {
                var p0 = __result[0];
                if (p0 != null && p0.Text != null && p0.Text.Contains("Attachment to physical objects"))
                {
                    p0.Text =
                        "O apego a objetos físicos é um fenômeno peculiar. Muitas vezes, os laços que formamos transcendem valores fiscais. Estão embebidos em história e envoltos em tradição, e escapam a qualquer explicação racional.\n\n" +
                        "Não surpreende, portanto, que minhas pesquisas indiquem certas preferências mantidas pela miríade de facções de Qud por determinados tipos de itens. Tais preferências, certamente esculpidas cada qual por algum evento histórico perdido na memória, persistem na veneração de certas heranças estimadas.\n\n" +
                        "Reuni um catálogo dessas preferências para a posteridade.\n\n" +
                        "[{{c|compilado das anotações de Sheba Hagadias}}]\n";
                }

                for (int i = 1; i < __result.Count; i++)
                {
                    var page = __result[i];
                    if (page == null || string.IsNullOrEmpty(page.Text)) continue;
                    string text = page.Text;
                    foreach (var kv in Categorias)
                    {
                        int diff = kv.Key.Length - kv.Value.Length;
                        if (diff < 0)
                        {
                            string alvoLongo = new string('.', -diff + 1) + kv.Key + "          ";
                            if (text.IndexOf(alvoLongo, StringComparison.Ordinal) >= 0)
                            {
                                text = text.Replace(alvoLongo, "." + kv.Value + "          ");
                                continue;
                            }
                        }
                        string alvo = "." + kv.Key + "          ";
                        if (text.IndexOf(alvo, StringComparison.Ordinal) >= 0)
                        {
                            string repl = diff >= 0
                                ? new string('.', diff + 1) + kv.Value + "          "
                                : "." + kv.Value + "          ";
                            text = text.Replace(alvo, repl);
                        }
                    }
                    page.Text = text;
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Traduz papéis sociais hardcoded em C# (ConvertSpawner, Pariah, HindrenQuestOutcome, JollyWalkerSystem)
    /// na hora de montar o nome da criatura em SocialRoles.HandleEvent(GetDisplayNameEvent) — funciona inclusive
    /// em saves já existentes, com concordância de gênero pela criatura.
    /// </summary>
    [HarmonyPatch]
    public static class SocialRolesDisplayPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Parts.SocialRoles");
            var ev = AccessTools.TypeByName("XRL.World.GetDisplayNameEvent");
            return type == null || ev == null ? null : AccessTools.Method(type, "HandleEvent", new[] { ev });
        }

        private static string TraduzirPapel(string papel, GameObject obj)
        {
            if (string.IsNullOrEmpty(papel)) return papel;
            GeneroPT g = PortugueseGender.Classify(obj);

            if (string.Equals(papel, "Mechanimist convert", StringComparison.OrdinalIgnoreCase))
                return PortugueseGender.Pick(g, "convertido mecanimista", "convertida mecanimista", "convertide mecanimista", "convertide mecanimista", "convertidi mecanimista", "convertidos mecanimistas", "convertidas mecanimistas", "convertides mecanimistas");
            if (string.Equals(papel, "worshipper of Oboroqoru", StringComparison.OrdinalIgnoreCase))
                return PortugueseGender.Pick(g, "adorador de Oboroqoru", "adoradora de Oboroqoru", "adoradore de Oboroqoru", "adoradore de Oboroqoru", "adoradori de Oboroqoru", "adoradores de Oboroqoru", "adoradoras de Oboroqoru", "adoradores de Oboroqoru");
            if (string.Equals(papel, "denizen of the Yd Freehold", StringComparison.OrdinalIgnoreCase))
                return PortugueseGender.Pick(g, "morador da Terra Franca de Yd", "moradora da Terra Franca de Yd", "moradore da Terra Franca de Yd", "moradore da Terra Franca de Yd", "moradori da Terra Franca de Yd", "moradores da Terra Franca de Yd", "moradoras da Terra Franca de Yd", "moradores da Terra Franca de Yd");
            if (string.Equals(papel, "pariah to =pronouns.possessive= people", StringComparison.OrdinalIgnoreCase))
                return "pária de seu povo";
            if (string.Equals(papel, "Hindren Pariah", StringComparison.OrdinalIgnoreCase))
                return "Pária Hindren";
            if (string.Equals(papel, "jollyfriend", StringComparison.OrdinalIgnoreCase))
                return PortugueseGender.Pick(g, "amigo-alegre", "amiga-alegre", "amigue-alegre", "amigue-alegre", "amigui-alegre", "amigos-alegres", "amigas-alegres", "amigues-alegres");
            if (papel.EndsWith(" Pariah", StringComparison.Ordinal))
                return "Pária " + papel.Substring(0, papel.Length - " Pariah".Length);

            return papel;
        }

        public static bool Prefix(XRL.World.Parts.SocialRoles __instance, XRL.World.GetDisplayNameEvent E, ref bool __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null || E == null)
                return true;

            try
            {
                if (!E.WithoutTitles)
                {
                    var list = __instance.RoleList;
                    for (int i = 0; i < list.Count; i++)
                    {
                        string text = TraduzirPapel(list[i], __instance.ParentObject);
                        if (text.Contains("="))
                        {
                            text = XRL.GameText.VariableReplace(text, __instance.ParentObject, (GameObject)null, E.NoColor);
                        }
                        E.AddTitle(text);
                    }
                }
                __result = true;
                return false;
            }
            catch (Exception)
            {
                return true;
            }
        }
    }

    /// <summary>
    /// Traduz títulos e honoríficos hardcoded em subclasses de IBondedCompanion
    /// (HiredGuard: "hired guard", PsychicThrall: "psychic thrall", DomesticatedSlave: "domesticated")
    /// na hora de montar o nome da criatura — funciona inclusive em saves já existentes,
    /// com concordância de gênero pela criatura e posposição do adjetivo "domesticad{o/a/e}".
    /// </summary>
    [HarmonyPatch]
    public static class BondedCompanionDisplayPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Parts.IBondedCompanion");
            var ev = AccessTools.TypeByName("XRL.World.GetDisplayNameEvent");
            return type == null || ev == null ? null : AccessTools.Method(type, "HandleEvent", new[] { ev });
        }

        internal static string TraduzirTituloCompanheiro(string titulo, GameObject obj)
        {
            if (string.IsNullOrEmpty(titulo)) return titulo;
            GeneroPT g = PortugueseGender.Classify(obj);

            if (string.Equals(titulo, "hired guard", StringComparison.OrdinalIgnoreCase))
                return PortugueseGender.Pick(g, "guarda contratado", "guarda contratada", "guarda contratade", "guarda contratade", "guarda contratadi", "guardas contratados", "guardas contratadas", "guardas contratades");
            if (string.Equals(titulo, "psychic thrall", StringComparison.OrdinalIgnoreCase))
                return PortugueseGender.Pick(g, "servo psíquico", "serva psíquica", "serve psíquique", "serve psíquique", "servi psíquiqui", "servos psíquicos", "servas psíquicas", "serves psíquiques");
            if (string.Equals(titulo, "librarian of the Stilt", StringComparison.OrdinalIgnoreCase))
                return PortugueseGender.Pick(g, "bibliotecário da Palafita", "bibliotecária da Palafita", "bibliotecárie da Palafita", "bibliotecárie da Palafita", "bibliotecárii da Palafita", "bibliotecários da Palafita", "bibliotecárias da Palafita", "bibliotecáries da Palafita");

            return titulo;
        }

        public static bool Prefix(XRL.World.Parts.IBondedCompanion __instance, XRL.World.GetDisplayNameEvent E, ref bool __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null || E == null)
                return true;

            try
            {
                if (!E.WithoutTitles && GameObject.Validate(ref __instance.CompanionOf) && E.Understood())
                {
                    if (!string.IsNullOrEmpty(__instance.Honorific))
                    {
                        if (string.Equals(__instance.Honorific, "domesticated", StringComparison.OrdinalIgnoreCase))
                        {
                            GeneroPT g = PortugueseGender.Classify(__instance.ParentObject);
                            E.AddAdjective(PortugueseGender.Pick(g, "domesticado", "domesticada", "domesticade", "domesticade", "domesticadi", "domesticados", "domesticadas", "domesticades"));
                        }
                        else
                        {
                            E.AddHonorific(__instance.Honorific);
                        }
                    }
                    if (!string.IsNullOrEmpty(__instance.Title))
                    {
                        E.AddTitle(TraduzirTituloCompanheiro(__instance.Title, __instance.ParentObject));
                    }
                }
                __result = true;
                return false;
            }
            catch (Exception)
            {
                return true;
            }
        }
    }

    /// <summary>
    /// Traduz títulos hardcoded em C# gravados no componente Titles (ex.: MechanimistLibrarian -> "librarian of the Stilt")
    /// na hora de montar o nome — funciona inclusive em saves onde a Palafita dos Seis Dias já foi gerada.
    /// </summary>
    [HarmonyPatch]
    public static class TitlesHardcodedDisplayPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Parts.Titles");
            var ev = AccessTools.TypeByName("XRL.World.GetDisplayNameEvent");
            return type == null || ev == null ? null : AccessTools.Method(type, "HandleEvent", new[] { ev });
        }

        private static bool PrecisaTraduzir(string titleList)
        {
            return titleList.IndexOf("librarian of the Stilt", StringComparison.OrdinalIgnoreCase) >= 0
                || titleList.IndexOf("hired guard", StringComparison.OrdinalIgnoreCase) >= 0
                || titleList.IndexOf("psychic thrall", StringComparison.OrdinalIgnoreCase) >= 0;
        }

        public static bool Prefix(XRL.World.Parts.Titles __instance, XRL.World.GetDisplayNameEvent E, ref bool __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null || E == null)
                return true;
            if (E.WithoutTitles || string.IsNullOrEmpty(__instance.TitleList) || !PrecisaTraduzir(__instance.TitleList))
                return true;

            try
            {
                if (E.Understood())
                {
                    if (string.IsNullOrEmpty(__instance.TitleOrder))
                    {
                        foreach (string item in __instance.TitleList.CachedDoubleSemicolonExpansion())
                        {
                            string text = BondedCompanionDisplayPatch.TraduzirTituloCompanheiro(item, __instance.ParentObject);
                            if (text.Contains("="))
                            {
                                text = XRL.GameText.VariableReplace(text, __instance.ParentObject, (GameObject)null, E.NoColor);
                            }
                            E.AddTitle(text);
                        }
                    }
                    else
                    {
                        var dict = __instance.TitleOrder.CachedNumericDictionaryExpansion();
                        foreach (string item2 in __instance.TitleList.CachedDoubleSemicolonExpansion())
                        {
                            dict.TryGetValue(item2, out int order);
                            string text = BondedCompanionDisplayPatch.TraduzirTituloCompanheiro(item2, __instance.ParentObject);
                            if (text.Contains("="))
                            {
                                text = XRL.GameText.VariableReplace(text, __instance.ParentObject, (GameObject)null, E.NoColor);
                            }
                            E.AddTitle(text, order);
                        }
                    }
                }
                __result = true;
                return false;
            }
            catch (Exception)
            {
                return true;
            }
        }
    }

    /// <summary>
    /// Traduz a descrição curta hardcoded em MechanimistLibrarian.Initialize() (Sheba Hagadias na Palafita),
    /// sem alterar o valor salvo no objeto — funciona inclusive em saves já existentes.
    /// </summary>
    [HarmonyPatch]
    public static class ShebaDescriptionPatch
    {
        private const string PrefixoSheba = "In the narthex of the Stilt, cloistered beneath a marble arch";

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Parts.Description");
            return type == null ? null : AccessTools.Method(type, "GetShortDescription", new[] { typeof(bool), typeof(bool), typeof(string) });
        }

        public static void Prefix(XRL.World.Parts.Description __instance, out string __state)
        {
            __state = null;
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null)
                return;
            string orig = __instance._Short;
            if (string.IsNullOrEmpty(orig) || !orig.StartsWith(PrefixoSheba, StringComparison.Ordinal))
                return;

            try
            {
                __state = orig;
                GeneroPT g = PortugueseGender.Classify(__instance.ParentObject);
                string enclausurada = PortugueseGender.Pick(g, "enclausurado", "enclausurada", "enclausurade", "enclausurade", "enclausuradi", "enclausurados", "enclausuradas", "enclausurades");
                string proxima = PortugueseGender.Pick(g, "próximo", "próxima", "próxime", "próxime", "próximi", "próximos", "próximas", "próximes");
                string ela = PortugueseGender.Pick(g, "ele", "ela", "elu", "ile", "ilo", "eles", "elas", "elus");
                string segura = PortugueseGender.Pick(g, "seguro", "segura", "segure", "segure", "seguri", "seguros", "seguras", "segures");
                string obj = PortugueseGender.Pick(g, "o", "a", "e", "e", "i", "os", "as", "es");
                string presenteada = PortugueseGender.Pick(g, "presenteado", "presenteada", "presenteade", "presenteade", "presenteadi", "presenteados", "presenteadas", "presenteades");

                __instance._Short =
                    "No nártex da Palafita, " + enclausurada + " sob um arco de mármore e " + proxima +
                    " aos seus Pais Argênteos, " + ela + " medita sobre um códice esfarrapado. Aqui " + ela +
                    " está " + segura + ", mas nem sempre foi assim. Quando jovem, os de sua própria espécie pouco " +
                    obj + " compreendiam. Somente quando foi " + presenteada +
                    " com um exemplar dos Cânticos Cromaicos é que conheceu o consolo, a alegria ou a razão. " +
                    "Sua jornada até a Palafita levou vários anos, mas agora que está aqui, Sheba busca consolidar " +
                    "todo o saber das eras oculto nos inúmeros recantos de cromo de Qud. Aqui, " + ela +
                    " prepara uma morada onde peregrinos possam estudar a sabedoria alheia e aproximar-se da divindade da Kasafescência.";
            }
            catch (Exception)
            {
                if (__state != null) __instance._Short = __state;
                __state = null;
            }
        }

        public static void Postfix(XRL.World.Parts.Description __instance, string __state)
        {
            if (__state != null && __instance != null)
            {
                __instance._Short = __state;
            }
        }
    }

    /// <summary>
    /// Aplica contrações obrigatórias (a os → aos, de o → do), resolve eventuais marcadores {g:...} soltos
    /// vindos de nomes de blueprint em histórias de vila, traduz tokens de Kith and Kin (Bey Lah:
    /// illness/trade/craft/violence, "and" e "a kendren") e concorda títulos "salamandra lendário" → "lendária"
    /// no texto final de cada fala e opção de diálogo (inclusive em saves já existentes).
    /// </summary>
    [HarmonyPatch]
    public static class ConversationDisplayTextContractionsPatch
    {
        private static readonly System.Text.RegularExpressions.Regex RxKithInfluence = new System.Text.RegularExpressions.Regex(
            @"\b(illness|trade|craft|violence)\b",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Compiled);

        private static readonly System.Text.RegularExpressions.Regex RxKithAnd = new System.Text.RegularExpressions.Regex(
            @"\b(doença|troca|artesanato|violência) and (doença|troca|artesanato|violência)\b",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Compiled);

        private static readonly System.Text.RegularExpressions.Regex RxKithKendren = new System.Text.RegularExpressions.Regex(
            @"\ba kendren\b",
            System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Compiled);

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Conversations.IConversationElement");
            return type == null ? null : AccessTools.Method(type, "GetDisplayText", new[] { typeof(bool) });
        }

        private static bool TemParteKithAndKin(IConversationElement el)
        {
            for (var cur = el; cur != null; cur = cur.Parent)
            {
                var parts = cur.Parts;
                if (parts != null)
                {
                    for (int i = 0; i < parts.Count; i++)
                    {
                        if (parts[i] is IKithAndKinPart)
                            return true;
                    }
                }
            }
            return false;
        }

        private static string TraduzirKithAndKin(string s)
        {
            s = RxKithInfluence.Replace(s, m =>
            {
                bool upper = char.IsUpper(m.Value[0]);
                string pt;
                switch (m.Value.ToLowerInvariant())
                {
                    case "illness": pt = "doença"; break;
                    case "trade": pt = "troca"; break;
                    case "craft": pt = "artesanato"; break;
                    case "violence": pt = "violência"; break;
                    default: return m.Value;
                }
                return upper ? char.ToUpper(pt[0]) + pt.Substring(1) : pt;
            });
            s = RxKithAnd.Replace(s, "$1 e $2");
            s = RxKithKendren.Replace(s, m => char.IsUpper(m.Value[0]) ? "Um kendren" : "um kendren");
            return s;
        }

        public static void Postfix(IConversationElement __instance, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
                return;
            try
            {
                if (__instance != null && TemParteKithAndKin(__instance))
                    __result = TraduzirKithAndKin(__result);
                __result = PortugueseGrammarHelper.ApplyContractions(__result);
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Traduz falas anexadas hardcoded em ConversationScript.Append (ConvertSpawner: convertidos mecanimistas,
    /// peregrinos e adoradores de Oboroqoru em Kyakukya) antes de iniciar a conversa — funciona em saves antigos.
    /// </summary>
    [HarmonyPatch]
    public static class ConversationAppendPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Parts.ConversationScript");
            var ev = AccessTools.TypeByName("XRL.World.BeginConversationEvent");
            return type == null || ev == null ? null : AccessTools.Method(type, "HandleEvent", new[] { ev });
        }

        public static void Prefix(XRL.World.Parts.ConversationScript __instance, XRL.World.BeginConversationEvent E)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null || E == null)
                return;
            if (E.SpeakingWith != __instance.ParentObject || string.IsNullOrEmpty(__instance.Append))
                return;

            try
            {
                string ap = __instance.Append;
                if (ap.Contains("Humble before my Fathers, I walk."))
                {
                    GeneroPT g = PortugueseGender.Classify(__instance.ParentObject);
                    string peregrino = PortugueseGender.Pick(
                        g,
                        "um peregrino fatigado",
                        "uma peregrina fatigada",
                        "ume peregrine fatigade",
                        "ume peregrine fatigade",
                        "umi peregrini fatigadi",
                        "peregrinos fatigados",
                        "peregrinas fatigadas",
                        "peregrines fatigades");
                    __instance.Append =
                        "\n\nGlória a Shekhinah.~\n\nHumilde perante meus Pais, eu caminho.~\n\nMostre misericórdia a " +
                        peregrino +
                        ".~\n\nLouvado seja Nisroch, que abriga a nós, buscadores da Palafita.";
                }
                else if (ap.Contains("May the ground shake but the Six Day Stilt never tumble!"))
                {
                    __instance.Append =
                        "\n\nGlória a Shekhinah.~\n\nQue a terra trema, mas a Palafita dos Seis Dias jamais tombe!~\n\nLouvados sejam nossos Pais argênteos! Os mais sábios de todos os seres.";
                }
                else if (ap.Contains("Six fingers to the earthen lips."))
                {
                    __instance.Append =
                        "\n\nSeis dedos aos lábios de terra.~\n\nQue vos apraza buscá-Lo.~\n\nVinde reunir-vos! — e tecer para a passagem.~\n\nNossas raízes soltam joias do solo.~\n\nFicai imóveis como símios e meditai.~\n\nO que dedilhareis e polvilhareis para Saad?";
                }
                else if (ap.Contains("Tread in peace at the tomb of "))
                {
                    __instance.Append = ap.Replace("Tread in peace at the tomb of ", "Caminhe em paz na tumba de ");
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Corrige bug do jogo base em XRLManual.HandleTopicNode: o código chama xml.ReadString() ANTES de ler o
    /// atributo DisplayName, avançando o leitor para &lt;/topic&gt; e perdendo o título traduzido dos 12 tópicos.
    /// Capturamos name e DisplayName no Prefix (enquanto o leitor ainda está na tag &lt;topic&gt;) e aplicamos no Postfix.
    /// </summary>
    [HarmonyPatch]
    public static class ManualDisplayTopicPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.Help.XRLManual");
            return type == null ? null : AccessTools.Method(type, "HandleTopicNode", new[] { typeof(XRL.XmlDataHelper) });
        }

        public static void Prefix(XRL.XmlDataHelper xml, out string[] __state)
        {
            __state = null;
            if (xml == null) return;
            try
            {
                string name = xml.GetAttribute("name");
                string disp = xml.GetAttribute("DisplayName");
                if (!string.IsNullOrEmpty(name) && !string.IsNullOrEmpty(disp))
                    __state = new[] { name, disp };
            }
            catch (Exception) { }
        }

        public static void Postfix(XRL.Help.XRLManual __instance, string[] __state)
        {
            if (__instance == null || __state == null) return;
            try
            {
                if (__instance.Pages != null && __instance.Pages.TryGetValue(__state[0], out var page) && page != null)
                    page.DisplayTopic = __state[1];
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Corrige o nome de minas e bombas criadas por Tinkering_LayMine.CreateBomb: o código base procura "grenade"
    /// no DisplayName (que em PT-BR é "granada") e, por não achar, anexa " mine"/" bomb" no fim
    /// ("granada de alto explosivo mk I mine"). Trocamos "granada" por "mina"/"bomba" e marcamos gênero F.
    /// </summary>
    [HarmonyPatch]
    public static class LayMineDisplayNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Parts.Skill.Tinkering_LayMine");
            return type == null ? null : AccessTools.Method(type, "CreateBomb", new[] { typeof(GameObject), typeof(GameObject), typeof(int) });
        }

        public static void Postfix(ref GameObject __result, int Countdown)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __result?.Render == null) return;
            try
            {
                string dn = __result.Render.DisplayName;
                if (string.IsNullOrEmpty(dn)) return;
                string sufixoEn = Countdown > 0 ? " bomb" : " mine";
                string palavraPt = Countdown > 0 ? "bomba" : "mina";
                if (dn.EndsWith(sufixoEn, StringComparison.Ordinal))
                {
                    string sem = dn.Substring(0, dn.Length - sufixoEn.Length);
                    if (sem.IndexOf("granada", StringComparison.OrdinalIgnoreCase) >= 0)
                        dn = System.Text.RegularExpressions.Regex.Replace(sem, "granada", palavraPt, System.Text.RegularExpressions.RegexOptions.IgnoreCase);
                    else
                        dn = palavraPt + " de " + sem;
                    __result.Render.DisplayName = dn;
                    __result.SetStringProperty("PTBR_Gender", "F");
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Corrige SkillFactory.GetSkillOrPowerName: no jogo base (2.0.213.26), o método devolve entry.Name (chave em inglês)
    /// em vez de entry.GetDisplayName() (DisplayName localizado do Skills.xml). Corrige Skillsofts, SkillOnEquip e
    /// o desfibrilador externo automático.
    /// </summary>
    [HarmonyPatch]
    public static class SkillOrPowerDisplayNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Skills.SkillFactory");
            return type == null ? null : AccessTools.Method(type, "GetSkillOrPowerName", new[] { typeof(string) });
        }

        public static void Postfix(string ClassName, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(ClassName))
                return;
            try
            {
                var factory = XRL.World.Skills.SkillFactory.Factory;
                if (factory == null) return;
                if (factory.SkillByClass != null && factory.SkillByClass.TryGetValue(ClassName, out var skill) && skill != null)
                {
                    string dn = skill.GetDisplayName();
                    if (!string.IsNullOrEmpty(dn)) { __result = dn; return; }
                }
                if (factory.PowersByClass != null && factory.PowersByClass.TryGetValue(ClassName, out var power) && power != null)
                {
                    string dn = power.GetDisplayName();
                    if (!string.IsNullOrEmpty(dn)) { __result = dn; return; }
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Traduz nomes e descrições de comportamento hardcoded dos chips cibernéticos Skillsoft, Skillsoft Plus e Schemasoft
    /// (CyberneticsSingleSkillsoft, CyberneticsTreeSkillsoft, CyberneticsSchemasoft), funcionando inclusive em saves existentes.
    /// </summary>
    internal static class CyberneticsChipTranslator
    {
        private static readonly Dictionary<string, string> CategoriasSchemasoft = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "ammo and energy cells", "munição e células de energia" },
            { "pistols", "pistolas" },
            { "rifles", "rifles" },
            { "melee weapons", "armas corpo a corpo" },
            { "grenades", "granadas" },
            { "tonics", "tônicos" },
            { "utility", "utilitários" },
            { "armor", "armaduras" },
            { "heavy weapons", "armas pesadas" },
        };

        internal static string TraduzirCategoria(string cat, bool maiuscula)
        {
            if (string.IsNullOrEmpty(cat)) return cat;
            string pt = CategoriasSchemasoft.TryGetValue(cat, out string mapped) ? mapped : cat;
            return maiuscula && pt.Length > 0 ? char.ToUpper(pt[0]) + pt.Substring(1) : pt;
        }

        internal static string TraduzirNivel(int maxTier, bool maiuscula)
        {
            if (maxTier >= 6) return maiuscula ? "Nível Alto" : "nível alto";
            if (maxTier >= 4) return maiuscula ? "Nível Médio" : "nível médio";
            return maiuscula ? "Nível Baixo" : "nível baixo";
        }

        internal static string TraduzirNivelTexto(string tierEn)
        {
            if (string.Equals(tierEn, "high tier", StringComparison.OrdinalIgnoreCase)) return "nível alto";
            if (string.Equals(tierEn, "mid tier", StringComparison.OrdinalIgnoreCase)) return "nível médio";
            return "nível baixo";
        }
    }

    [HarmonyPatch]
    public static class CyberneticsChipBehaviorPatch
    {
        private static readonly System.Text.RegularExpressions.Regex RxArvore =
            new System.Text.RegularExpressions.Regex(@"You gain access to the ([^.\r\n]+) skill tree\.", System.Text.RegularExpressions.RegexOptions.Compiled);

        private static readonly System.Text.RegularExpressions.Regex RxEsquema =
            new System.Text.RegularExpressions.Regex(@"You gain access to every schematic of (low tier|mid tier|high tier) ([^.\r\n]+)\.", System.Text.RegularExpressions.RegexOptions.Compiled | System.Text.RegularExpressions.RegexOptions.IgnoreCase);

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.GetCyberneticsBehaviorDescriptionEvent");
            return type == null ? null : AccessTools.Method(type, "GetFor", new[] { typeof(GameObject), typeof(string) });
        }

        public static void Postfix(ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
                return;
            try
            {
                if (__result.IndexOf("You gain the skill ", StringComparison.Ordinal) >= 0)
                    __result = __result.Replace("You gain the skill ", "Você adquire a perícia ");
                if (__result.IndexOf(" skill tree.", StringComparison.Ordinal) >= 0)
                    __result = RxArvore.Replace(__result, "Você obtém acesso à árvore de perícias $1.");
                if (__result.IndexOf("You gain access to every schematic of ", StringComparison.Ordinal) >= 0)
                    __result = RxEsquema.Replace(__result, m =>
                        "Você obtém acesso a todos os esquemas de " +
                        CyberneticsChipTranslator.TraduzirCategoria(m.Groups[2].Value, false) +
                        " de " + CyberneticsChipTranslator.TraduzirNivelTexto(m.Groups[1].Value) + ".");
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class CyberneticsChipDisplayNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Parts.CyberneticsBaseItem");
            var ev = AccessTools.TypeByName("XRL.World.GetDisplayNameEvent");
            return type == null || ev == null ? null : AccessTools.Method(type, "HandleEvent", new[] { ev });
        }

        public static void Postfix(XRL.World.Parts.CyberneticsBaseItem __instance, XRL.World.GetDisplayNameEvent E)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance?.ParentObject == null || E == null)
                return;
            if (!E.Understood() || __instance.ParentObject.HasProperName)
                return;
            try
            {
                string baseName = E.GetPrimaryBase();
                if (string.IsNullOrEmpty(baseName)) return;
                if (baseName.IndexOf("Skillsoft [", StringComparison.Ordinal) < 0
                    && baseName.IndexOf("Skillsoft Plus [", StringComparison.Ordinal) < 0
                    && baseName.IndexOf("Schemasoft [", StringComparison.Ordinal) < 0)
                    return;

                GameObject obj = __instance.ParentObject;
                string novo = null;
                if (obj.TryGetPart<XRL.World.Parts.CyberneticsSingleSkillsoft>(out var single) && !string.IsNullOrEmpty(single.Skill))
                {
                    novo = "{{Y|chip de perícia [{{W|" + XRL.World.Skills.SkillFactory.GetSkillOrPowerName(single.Skill) + "}}]}}";
                }
                else if (obj.TryGetPart<XRL.World.Parts.CyberneticsTreeSkillsoft>(out var tree) && !string.IsNullOrEmpty(tree.Skill))
                {
                    novo = "{{Y|chip de perícia plus [{{W|" + XRL.World.Skills.SkillFactory.GetSkillOrPowerName(tree.Skill) + "}}]}}";
                }
                else if (obj.TryGetPart<XRL.World.Parts.CyberneticsSchemasoft>(out var schema) && !string.IsNullOrEmpty(schema.Category))
                {
                    novo = "{{Y|chip de esquemas [{{C|" +
                        CyberneticsChipTranslator.TraduzirCategoria(schema.Category, true) + ", " +
                        CyberneticsChipTranslator.TraduzirNivel(schema.MaxTier, true) + "}}]}}";
                }

                if (!string.IsNullOrEmpty(novo))
                {
                    E.ReplacePrimaryBase(novo);
                    if (obj.Render != null) obj.Render.DisplayName = novo;
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Traduz estátuas e entalhes gerados hardcoded por RandomStatue.SetCreature ("stone statue of X" e
    /// "This statue worked from stone intricately depicts X:").
    /// </summary>
    [HarmonyPatch]
    public static class RandomStatuePatch
    {
        private static readonly Dictionary<string, string> Materiais = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase)
        {
            { "stone", "pedra" },
            { "marble", "mármore" },
            { "wood", "madeira" },
            { "gold", "ouro" },
            { "silver", "prata" },
            { "bronze", "bronze" },
            { "iron", "ferro" },
            { "steel", "aço" },
            { "crystal", "cristal" },
            { "salt", "sal" },
            { "glass", "vidro" },
            { "bone", "osso" },
            { "obsidian", "obsidiana" },
            { "jade", "jade" },
        };

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Parts.RandomStatue");
            return type == null ? null : AccessTools.Method(type, "SetCreature", new[] { typeof(GameObject) });
        }

        public static void Postfix(XRL.World.Parts.RandomStatue __instance, GameObject creatureObject)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance?.ParentObject == null || creatureObject == null)
                return;
            try
            {
                string matKey = string.IsNullOrEmpty(__instance.Material) ? "stone" : __instance.Material;
                string matPt = Materiais.TryGetValue(matKey, out string mapped) ? mapped : matKey.ToLowerInvariant();
                string st = __instance.StatueType ?? string.Empty;

                string tipoPt = "estátua";
                bool masc = false;
                if (string.Equals(st, "carving", StringComparison.OrdinalIgnoreCase)) { tipoPt = "entalhe"; masc = true; }
                else if (string.Equals(st, "bust", StringComparison.OrdinalIgnoreCase)) { tipoPt = "busto"; masc = true; }
                else if (string.Equals(st, "figurine", StringComparison.OrdinalIgnoreCase)) { tipoPt = "estatueta"; masc = false; }
                else if (string.Equals(st, "sculpture", StringComparison.OrdinalIgnoreCase)) { tipoPt = "escultura"; masc = false; }
                else if (!string.IsNullOrEmpty(st) && !string.Equals(st, "statue", StringComparison.OrdinalIgnoreCase)) { tipoPt = st.ToLowerInvariant(); }

                string criatura = creatureObject.GetDisplayName(int.MaxValue, null, null, AsIfKnown: false, Single: false, NoConfusion: false, NoColor: false, Stripped: true, ColorOnly: false, Visible: true, WithoutTitles: false, ForSort: false, Short: true, BaseOnly: true, WithIndefiniteArticle: true, WithDefiniteArticle: false);

                if (__instance.ParentObject.Render != null)
                {
                    __instance.ParentObject.Render.DisplayName = PortugueseGrammarHelper.ApplyContractions(
                        tipoPt + " de " + matPt + " de " + criatura);
                }
                __instance.ParentObject.SetStringProperty("PTBR_Gender", masc ? "M" : "F");

                var descCriatura = creatureObject.GetPart<XRL.World.Parts.Description>();
                var descEstatua = __instance.ParentObject.GetPart<XRL.World.Parts.Description>();
                if (descEstatua != null && descCriatura != null)
                {
                    string demo = masc ? "Este " : "Esta ";
                    string esc = masc ? " esculpido em " : " esculpida em ";
                    descEstatua._Short = demo + tipoPt + esc + matPt + " retrata em minúcias " + criatura + ":\n\n" +
                        XRL.GameText.VariableReplace(descCriatura._Short, creatureObject);
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Traduz as regras e leituras técnicas hardcoded de IPowerTransmission (elétrica, hidráulica, mecânica e biomecânica):
    /// GetBehaviorDescription() e os 5 campos de Readout (scanner técnico) em HandleEvent(GetShortDescriptionEvent).
    /// </summary>
    internal static class PowerTransmissionTranslator
    {
        internal static string Constituinte(string c)
        {
            switch (c?.ToLowerInvariant())
            {
                case "plumbing": return "encanamento";
                case "wiring": return "fiação";
                case "machinery": return "maquinário";
                case "biomachinery": return "biomaquinário";
                default: return string.IsNullOrEmpty(c) ? "componentes" : c;
            }
        }

        internal static string ConjuntoComArtigo(string a)
        {
            switch (a?.ToLowerInvariant())
            {
                case "power grid": return "uma rede elétrica";
                case "hydraulic transmission system": return "um sistema de transmissão hidráulica";
                case "mechanical transmission system": return "um sistema de transmissão mecânica";
                case "biomechanical transmission system": return "um sistema de transmissão biomecânica";
                default: return "um sistema de transmissão";
            }
        }

        internal static string ConjuntoDe(string a)
        {
            switch (a?.ToLowerInvariant())
            {
                case "power grid": return "da rede elétrica";
                case "hydraulic transmission system": return "do sistema de transmissão hidráulica";
                case "mechanical transmission system": return "do sistema de transmissão mecânica";
                case "biomechanical transmission system": return "do sistema de transmissão biomecânica";
                default: return "do sistema de transmissão";
            }
        }

        internal static string Atividade(string act)
        {
            switch (act?.ToLowerInvariant())
            {
                case "conducting": return "conduzindo";
                case "carrying": return "transportando";
                default: return "transmitindo";
            }
        }

        internal static string Substancia(string tipo, string subst)
        {
            bool carga = string.Equals(subst, "charge", StringComparison.OrdinalIgnoreCase);
            switch (tipo?.ToLowerInvariant())
            {
                case "electrical": return carga ? "carga elétrica" : "energia elétrica";
                case "hydraulic": return carga ? "carga hidráulica" : "energia hidráulica";
                case "mechanical": return carga ? "carga mecânica" : "energia mecânica";
                case "biomechanical": return carga ? "carga biomecânica" : "energia biomecânica";
                default: return carga ? "carga" : "energia";
            }
        }
    }

    [HarmonyPatch]
    public static class PowerTransmissionBehaviorPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Parts.IPowerTransmission");
            return type == null ? null : AccessTools.Method(type, "GetBehaviorDescription", Type.EmptyTypes);
        }

        public static void Postfix(XRL.World.Parts.IPowerTransmission __instance, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null)
                return;
            try
            {
                string assembly = PowerTransmissionTranslator.ConjuntoComArtigo(__instance.Assembly);
                string subst = PowerTransmissionTranslator.Substancia(__instance.GetPowerTransmissionType(), __instance.Substance);
                if (__instance.IsConduit)
                {
                    __result = "Funciona como parte de " + assembly + ", " +
                        PowerTransmissionTranslator.Atividade(__instance.Activity) + " " + subst + " entre locais.";
                    return;
                }
                string constPt = PowerTransmissionTranslator.Constituinte(__instance.Constituent);
                if (__instance.IsProducer)
                {
                    __result = "Contém " + constPt + " que permite seu funcionamento como parte de " + assembly + ", produzindo " + subst + ".";
                    return;
                }
                if (__instance.IsConsumer)
                {
                    __result = "Contém " + constPt + " que permite seu funcionamento como parte de " + assembly + ", consumindo " + subst + ".";
                    return;
                }
                __result = "Contém " + constPt + " que permite seu funcionamento como parte de " + assembly + ", " +
                    PowerTransmissionTranslator.Atividade(__instance.Activity) + " " + subst + " entre locais.";
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class PowerTransmissionReadoutPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Parts.IPowerTransmission");
            var ev = AccessTools.TypeByName("XRL.World.GetShortDescriptionEvent");
            return type == null || ev == null ? null : AccessTools.Method(type, "HandleEvent", new[] { ev });
        }

        public static void Postfix(XRL.World.Parts.IPowerTransmission __instance, XRL.World.GetShortDescriptionEvent E)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null || E?.Postfix == null)
                return;
            try
            {
                string s = E.Postfix.ToString();
                if (s.IndexOf("Power available: ", StringComparison.Ordinal) < 0)
                    return;
                string asm = __instance.Assembly ?? string.Empty;
                string asmDe = PowerTransmissionTranslator.ConjuntoDe(asm);
                s = s.Replace("Power available: ", "Energia disponível: ")
                     .Replace("Total " + asm + " production: ", "Produção total " + asmDe + ": ")
                     .Replace("Total " + asm + " availability: ", "Disponibilidade total " + asmDe + ": ")
                     .Replace("Total " + asm + " draw: ", "Consumo total " + asmDe + ": ")
                     .Replace("Local " + asm + " capacity: ", "Capacidade local " + asmDe + ": ")
                     .Replace(" amps", " amperes")
                     .Replace(" amp", " ampere");
                E.Postfix.Clear();
                E.Postfix.Append(s);
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Traduz integralmente o terminal do Nicho da Ascensão (todas as subclasses de XRL.UI.CyberneticsScreen:
    /// boas-vindas, despedida, instalar, desinstalar, escolher parte do corpo, aprender, aprimorar licença,
    /// resultados de instalação/desinstalação e rodapé de Créditos / Nível de Licença / Pontos Usados).
    /// </summary>
    [HarmonyPatch]
    public static class CyberneticsTerminalFooterPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.UI.CyberneticsScreen");
            return type == null ? null : AccessTools.Method(type, "BeforeRender");
        }

        public static bool Prefix(XRL.UI.CyberneticsScreen __instance, ConsoleLib.Console.ScreenBuffer buffer, ref string footerText)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance?.Terminal == null)
                return true;
            try
            {
                var t = __instance.Terminal;
                footerText = $" Créditos: {t.Credits}  Nível de Licença: {t.Licenses}  Pontos Usados: {t.LicensesUsed}";
                if (buffer != null)
                {
                    int num = 3;
                    buffer.Goto(num + 3, 24);
                    buffer.Write(" Créditos: " + t.Credits + " ");
                    buffer.Goto(num + 30, 24);
                    buffer.Write(" Nível de Licença: " + t.Licenses + " ");
                    buffer.Write(" Pontos Usados: " + t.LicensesUsed + " ");
                }
                return false;
            }
            catch (Exception) { return true; }
        }
    }

    [HarmonyPatch]
    public static class CyberneticsTerminalContentPatch
    {
        private static readonly System.Text.RegularExpressions.Regex RxMainMenu =
            new System.Text.RegularExpressions.Regex(@"^Welcome, Aristocrat, to a becoming nook\. (.+?) one step closer to the Grand Unification\. Please choose from the following options\.$", System.Text.RegularExpressions.RegexOptions.Compiled);

        private static readonly System.Text.RegularExpressions.Regex RxLicencaPts =
            new System.Text.RegularExpressions.Regex(@"\[(\d+) license points?\]", System.Text.RegularExpressions.RegexOptions.Compiled);

        private static readonly System.Text.RegularExpressions.Regex RxUpgradeOpt =
            new System.Text.RegularExpressions.Regex(@"^Upgrade Your License \[\{\{C\|(\d+)\}\} credits?\]", System.Text.RegularExpressions.RegexOptions.Compiled);

        private static readonly System.Text.RegularExpressions.Regex RxReplace =
            new System.Text.RegularExpressions.Regex(@" \[will replace ([^\]]+)\]", System.Text.RegularExpressions.RegexOptions.Compiled);

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.UI.TerminalScreen");
            return type == null ? null : AccessTools.Method(type, "Update", Type.EmptyTypes);
        }

        private static string TraduzirMainText(string s, XRL.UI.CyberneticsTerminal term)
        {
            if (string.IsNullOrEmpty(s)) return s;

            if (s == "You are no aristocrat. Goodbye.")
                return "Você não é aristocrata. Adeus.";
            if (s == "Please choose a target body part.")
                return "Por favor, escolha uma parte do corpo-alvo.";
            if (s == "Whimsy must yield to necessity, Aristocrat.")
                return "O capricho há de ceder à necessidade, Aristocrata.";
            if (s == "You are Becoming, Aristocrat.")
                return "Você está em Ascensão, Aristocrata.";
            if (s == "{{R|Insufficient credits to upgrade}}")
                return "{{R|Créditos insuficientes para aprimorar}}";
            if (s == "!Error: cannot unequip that limb")
                return "!Erro: não é possível desequipar esse membro";

            if (s.StartsWith("Welcome, Aristocrat, to a becoming nook.", StringComparison.Ordinal))
            {
                string sujeito = (term?.Subject == null || term.Subject.IsPlayer())
                    ? "Você está"
                    : term.Subject.GetDisplayName(int.MaxValue, null, null, AsIfKnown: false, Single: false, NoConfusion: false, NoColor: false, Stripped: false, ColorOnly: false, Visible: true, WithoutTitles: true, ForSort: false, Short: true) + " está";
                return "Boas-vindas a um nicho da ascensão, Aristocrata. " + sujeito + " um passo mais perto da Grande Unificação. Por favor, escolha entre as opções a seguir.";
            }

            if (s.StartsWith("Your curiosity is admirable, aristocrat.", StringComparison.Ordinal))
                return "Sua curiosidade é admirável, aristocrata.\n\nCibernéticos são aprimoramentos biônicos implantados no seu corpo para auxiliar em sua autorrealização. Você pode instalar implantes em nichos da ascensão como este. Basta colocá-los no suporte ou carregá-los consigo.";

            if (s.StartsWith("Insightful question, Aristocrat.", StringComparison.Ordinal))
                return "Pergunta perspicaz, Aristocrata.\n\nCada implante tem um custo em pontos, e o custo total dos seus implantes instalados não pode exceder seu nível de licença (exibido na parte inferior desta tela). Você pode aprimorar sua licença em um nicho gastando créditos cibernéticos.";

            if (s.StartsWith("Aristocrat, your question was most finely uttered.", StringComparison.Ordinal))
                return "Aristocrata, sua pergunta foi formulada com primor.\n\nVocê pode instalar e desinstalar implantes livremente em um nicho, embora alguns implantes sejam destruídos ao serem desinstalados ou não possam ser desinstalados de modo algum.";

            if (s.StartsWith("You are becoming, aristocrat. Choose an implant to install.", StringComparison.Ordinal))
                return s.Replace("You are becoming, aristocrat. Choose an implant to install.", "Você está ascendendo, aristocrata. Escolha um implante para instalar.")
                        .Replace("{{R|<No implants available>}}", "{{R|<Nenhum implante disponível>}}");

            if (s.StartsWith("You are given to whimsy, Aristocrat. Choose an implant to uninstall.", StringComparison.Ordinal))
                return s.Replace("You are given to whimsy, Aristocrat. Choose an implant to uninstall.", "Você cede a caprichos, Aristocrata. Escolha um implante para desinstalar.")
                        .Replace("{{R|<no implants installed>}}", "{{R|<nenhum implante instalado>}}");

            if (s.StartsWith("Become a finer Aristocrat.", StringComparison.Ordinal))
                return s.Replace("Become a finer Aristocrat. Upgrade your license tier with cybernetics credits.", "Ascenda ainda mais, Aristocrata. Aprimore seu nível de licença com créditos cibernéticos.")
                        .Replace(" credit for license tiers ", " crédito para níveis de licença ")
                        .Replace(" credits for license tiers ", " créditos para níveis de licença ")
                        .Replace("Remember, Aristocrat, your base license tier is ", "Lembre-se, Aristocrata: seu nível de licença base é ");

            if (s.StartsWith("Cybernetics already present:", StringComparison.Ordinal))
                return s.Replace("Cybernetics already present:", "Cibernético já presente:")
                        .Replace("Please uninstall existing implant.", "Por favor, desinstale o implante existente.");

            if (s.StartsWith("Insufficent license points to install:", StringComparison.Ordinal) || s.StartsWith("Insufficient license points to install:", StringComparison.Ordinal))
                return s.Replace("Insufficent license points to install:", "Pontos de licença insuficientes para instalar:")
                        .Replace("Insufficient license points to install:", "Pontos de licença insuficientes para instalar:")
                        .Replace("Please uninstall an implant or upgrade your license.", "Por favor, desinstale um implante ou aprimore sua licença.");

            if (s.StartsWith("Error: Condition inadequate for installation", StringComparison.Ordinal))
                return s.Replace("Error: Condition inadequate for installation", "Erro: Condição inadequada para instalação")
                        .Replace("Please supply a replacement.", "Por favor, forneça um substituto.");

            if (s.Contains("Interfacing with nervous system"))
                return s.Replace("Installing ", "Instalando ")
                        .Replace("Uninstalling ", "Desinstalando ")
                        .Replace("Interfacing with nervous system...................", "Conectando-se ao sistema nervoso..................")
                        .Replace(".....Complete!", ".....Concluído!")
                        .Replace("Congratulations! Your cybernetic implant was successfully installed.\nYou are becoming.", "Parabéns! Seu implante cibernético foi instalado com sucesso.\nVocê está ascendendo.")
                        .Replace("Congratulations! Your cybernetic implant was successfully uninstalled.", "Parabéns! Seu implante cibernético foi desinstalado com sucesso.");

            return s;
        }

        private static string TraduzirOpcao(string opt)
        {
            if (string.IsNullOrEmpty(opt)) return opt;
            switch (opt)
            {
                case "Learn About Cybernetics": return "Aprender sobre Cibernética";
                case "Install Cybernetics": return "Instalar Cibernéticos";
                case "Uninstall Cybernetics": return "Desinstalar Cibernéticos";
                case "Upgrade Your License": return "Aprimorar Sua Licença";
                case "How many implants can I install?": return "Quantos implantes posso instalar?";
                case "Can I uninstall implants?": return "Posso desinstalar implantes?";
                case "Return To Main Menu":
                case "Return to main menu": return "Voltar ao menu principal";
                case "<back>": return "<voltar>";
                case "<cancel operation, return to main menu>": return "<cancelar operação, voltar ao menu principal>";
            }

            string r = opt;
            if (r.StartsWith("Upgrade Your License [", StringComparison.Ordinal))
            {
                r = RxUpgradeOpt.Replace(r, m =>
                {
                    string n = m.Groups[1].Value;
                    return "Aprimorar Sua Licença [{{C|" + n + "}} " + (n == "1" ? "crédito" : "créditos") + "]";
                });
                r = r.Replace("{{R|insufficent credits}}", "{{R|créditos insuficientes}}")
                     .Replace("{{R|insufficient credits}}", "{{R|créditos insuficientes}}");
                return r;
            }

            if (r.Contains("license point"))
                r = RxLicencaPts.Replace(r, m => "[" + m.Groups[1].Value + (m.Groups[1].Value == "1" ? " ponto de licença]" : " pontos de licença]"));
            if (r.Contains("[already installed]"))
                r = r.Replace("[already installed]", "[já instalado]");
            if (r.Contains("[cannot be uninstalled]"))
                r = r.Replace("[cannot be uninstalled]", "[não pode ser desinstalado]");
            if (r.Contains("[destroyed on uninstall]"))
                r = r.Replace("[destroyed on uninstall]", "[destruído ao desinstalar]");
            if (r.Contains(" [will replace "))
                r = RxReplace.Replace(r, " [substituirá $1]");

            return r;
        }

        private static readonly System.Text.RegularExpressions.Regex RxOverclock =
            new System.Text.RegularExpressions.Regex(@"^Overclock chromelings \(\+10 QN, current level: (\{\{C\|\d+\}\})\)\. \[\{\{R\|-22\.5 amps\}\}\]$", System.Text.RegularExpressions.RegexOptions.Compiled);

        private static readonly System.Text.RegularExpressions.Regex RxReduceClock =
            new System.Text.RegularExpressions.Regex(@"^Reduce clock on chromelings \(-10 QN, current level: (\{\{C\|\d+\}\})\)\. \[\{\{G\|\+22\.5 amps\}\}\]$", System.Text.RegularExpressions.RegexOptions.Compiled);

        internal static string TraduzirMainTextEreshkigal(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            switch (s)
            {
                case "Sensor access granted. The Thin World is open to you. What do you wish?":
                    return "Acesso aos sensores concedido. O Mundo Tênue está aberto para você. O que deseja?";
                case "Basic user access grant. What do you wish from the Thin World?":
                    return "Acesso básico de usuário concedido. O que você deseja do Mundo Tênue?";
                case "Access denied. Continue on your path through the Thick World.":
                    return "Acesso negado. Siga seu caminho pelo Mundo Espesso.";
                case "I am Ereshkigal, your liaison with the Thin World. Ask of me.":
                    return "Eu sou Ereshkigal, sua ponte com o Mundo Tênue. Pergunte-me.";
                case "Our respective ways of reckoning that inquiry are irreconcilable. I have no answer.":
                    return "Nossos respectivos modos de conceber essa indagação são irreconciliáveis. Não tenho resposta.";
                case "The Thin World is where I traverse, as the Thick World is where you do. I've no domain in your world, and but for me, you've none in mine.":
                    return "O Mundo Tênue é por onde eu transito, assim como o Mundo Espesso é por onde você transita. Não tenho domínio no seu mundo e, sem mim, você não tem nenhum no meu.";
                case "I've done as you asked. Your repetition is ungainly.":
                    return "Já fiz o que pediu. Sua repetição é deselegante.";
                case "It is done.":
                    return "Está feito.";
            }
            if (s.Contains("Scanning...") || s.Contains("Intruders detected"))
            {
                return s.Replace("Scanning...", "Varrendo...")
                        .Replace("Intruders detected", "Intrusos detectados")
                        .Replace("I'm sounding alarms", "Soando os alarmes")
                        .Replace("I'm calculating probable attack radii", "Calculando raios prováveis de ataque")
                        .Replace("I'm displaying probable attack radii", "Exibindo raios prováveis de ataque");
            }
            return s;
        }

        internal static string TraduzirOpcaoEreshkigal(string opt)
        {
            if (string.IsNullOrEmpty(opt)) return opt;
            switch (opt)
            {
                case "Scan surroundings, Ereshkigal.": return "Faça uma varredura nos arredores, Ereshkigal.";
                case "Exit.": return "Sair.";
                case "Who are you?": return "Quem é você?";
                case "Are you sapient?": return "Você é sapiente?";
                case "What is the Thin World?": return "O que é o Mundo Tênue?";
                case "Deliver me a bit of knowledge from the Thin World.": return "Transmita-me um pouco de conhecimento do Mundo Tênue.";
                case "Thank you, Ereshkigal.": return "Agradeço, Ereshkigal.";
                case "[{{R|!!! ERROR: RODANIS Y IS OFFLINE !!!}}]": return "[{{R|!!! ERRO: RODANIS Y ESTÁ OFFLINE !!!}}]";
                case "Activate Rodanis Y. [{{R|-100 amps}}]": return "Ativar Rodanis Y. [{{R|-100 amperes}}]";
                case "Deactivate Rodanis Y. [{{G|+100 amps}}]": return "Desativar Rodanis Y. [{{G|+100 amperes}}]";
                case "[{{R|!!! ERROR: CHROMELING BROADCAST BEACON IS OFFLINE !!!}}]": return "[{{R|!!! ERRO: SINALIZADOR DE TRANSMISSÃO DOS CROMELINHOS ESTÁ OFFLINE !!!}}]";
                case "Activate a chain laser emplacement. [{{R|-50 amps}}]": return "Ativar um posto de laser de rajada. [{{R|-50 amperes}}]";
                case "Activate a force projector. [{{R|-9 amps/square}}]": return "Ativar um projetor de força. [{{R|-9 amperes/quadrado}}]";
            }
            if (opt.StartsWith("Overclock chromelings", StringComparison.Ordinal))
                return RxOverclock.Replace(opt, "Fazer overclock nos cromelinhos (+10 QN, nível atual: $1). [{{R|-22.5 amperes}}]");
            if (opt.StartsWith("Reduce clock on chromelings", StringComparison.Ordinal))
                return RxReduceClock.Replace(opt, "Reduzir o clock dos cromelinhos (-10 QN, nível atual: $1). [{{G|+22.5 amperes}}]");
            return opt;
        }

        public static void Postfix(XRL.UI.TerminalScreen __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null)
                return;
            bool isCib = __instance is XRL.UI.CyberneticsScreen;
            bool isGrit = __instance is XRL.UI.GritGateTerminalScreen;
            if (!isCib && !isGrit)
                return;
            try
            {
                bool mudou = false;
                string novoMain = isGrit
                    ? TraduzirMainTextEreshkigal(__instance.MainText)
                    : TraduzirMainText(__instance.MainText, __instance.Terminal);
                if (!string.Equals(novoMain, __instance.MainText, StringComparison.Ordinal))
                {
                    __instance.MainText = novoMain;
                    mudou = true;
                }
                if (__instance.Options != null)
                {
                    for (int i = 0; i < __instance.Options.Count; i++)
                    {
                        string novoOpt = isGrit
                            ? TraduzirOpcaoEreshkigal(__instance.Options[i])
                            : TraduzirOpcao(__instance.Options[i]);
                        if (!string.Equals(novoOpt, __instance.Options[i], StringComparison.Ordinal))
                        {
                            __instance.Options[i] = novoOpt;
                            mudou = true;
                        }
                    }
                }
                if (mudou && __instance.Terminal != null)
                {
                    var sb = new System.Text.StringBuilder();
                    sb.Append(XRL.UI.StringFormat.ClipText(__instance.MainText, 67, KeepNewlines: true)).Append("\n\n");
                    int linha = sb.ToString().Split('\n').Length;
                    var sbOpt = new System.Text.StringBuilder();
                    __instance.OptionLines?.Clear();
                    int letra = 65;
                    for (int i = 0; i < __instance.Options.Count; i++)
                    {
                        sb.Append(__instance.Terminal.Selected == i ? '>' : ' ');
                        sbOpt.Clear();
                        sbOpt.Append((char)letra++).Append(". ").Append(XRL.UI.StringFormat.ClipText("{{|" + __instance.Options[i] + "}}", 60, KeepNewlines: true)).Append('\n');
                        sb.Append(sbOpt);
                        __instance.OptionLines?.Add(linha);
                        foreach (char ch in sbOpt.ToString())
                            if (ch == '\n') linha++;
                    }
                    __instance.RenderedText = sb.ToString();
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Traduz o rodapé de energia do terminal de Ereshkigal (GritGateTerminalScreen.BeforeRender:
    /// "Available power: X amps", avisos de energia insuficiente e falha de sistemas) e GritGateAmperageImposter.display.
    /// </summary>
    [HarmonyPatch]
    public static class GritGateTerminalFooterPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.UI.GritGateTerminalScreen");
            return type == null ? null : AccessTools.Method(type, "BeforeRender", new[] { typeof(ConsoleLib.Console.ScreenBuffer), typeof(string).MakeByRefType() });
        }

        private static string TraduzirRodape(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            if (s == "[{{R|!!! ERROR: POWER SYSTEMS HAVE FAILED !!!}}]")
                return "[{{R|!!! ERRO: OS SISTEMAS DE ENERGIA FALHARAM !!!}}]";
            if (s == "[{{W|!!! WARNING: INSUFFICIENT POWER !!!}}]")
                return "[{{W|!!! AVISO: ENERGIA INSUFICIENTE !!!}}]";
            if (s.Contains("Available power:"))
                return s.Replace("Available power:", "Energia disponível:").Replace(" amps", " amperes");
            return s;
        }

        public static void Postfix(ConsoleLib.Console.ScreenBuffer buffer, ref string footerText)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            try
            {
                string novo = TraduzirRodape(footerText);
                if (!string.Equals(novo, footerText, StringComparison.Ordinal))
                {
                    footerText = novo;
                    if (buffer != null)
                    {
                        buffer.Goto(6, 24);
                        buffer.Write(footerText);
                    }
                }
                if (!string.IsNullOrEmpty(global::GritGateAmperageImposter.display))
                {
                    global::GritGateAmperageImposter.display = TraduzirRodape(global::GritGateAmperageImposter.display);
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Traduz a moldura hardcoded de Chat.HandleEvent(GetShortDescriptionEvent) em placas, tábuas e monumentos
    /// ("It reads, 'X'." -> "Nela se lê: 'X'.", "It bears ..." -> "Ela traz ...", "It says, 'X'." -> "Ela diz: 'X'.").
    /// </summary>
    [HarmonyPatch]
    public static class ChatShortDescriptionPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Parts.Chat");
            var ev = AccessTools.TypeByName("XRL.World.GetShortDescriptionEvent");
            return type == null || ev == null ? null : AccessTools.Method(type, "HandleEvent", new[] { ev });
        }

        public static bool Prefix(XRL.World.Parts.Chat __instance, XRL.World.GetShortDescriptionEvent E, ref bool __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null || !__instance.ShowInShortDescription || E == null || __instance.ParentObject == null)
                return true;
            try
            {
                string text = XRL.GameText.VariableReplace(__instance.Says, __instance.ParentObject);
                if (string.IsNullOrEmpty(text))
                {
                    __result = true;
                    return false;
                }

                GeneroPT g = PortugueseGender.Classify(__instance.ParentObject);
                bool pl = PortugueseGender.IsPlural(g);
                string ele = PortugueseGender.Pick(g, "Ele", "Ela", "Elu", "Ile", "Ilo", "Eles", "Elas", "Elus");
                string nele = PortugueseGender.Pick(g, "Nele", "Nela", "Nelu", "Nile", "Nilo", "Neles", "Nelas", "Nelus");
                string traz = pl ? "trazem" : "traz";
                string diz = pl ? "dizem" : "diz";

                var sb = new System.Text.StringBuilder();
                sb.Append(E.Infix);
                int inicio = sb.Length;

                if (text[0] == '*')
                {
                    sb.Append('\n').Append(text.Substring(1));
                }
                else if (text[0] == '@')
                {
                    string[] partes = text.Substring(1).Split('~');
                    foreach (string parte in partes)
                    {
                        if (string.IsNullOrEmpty(parte)) continue;
                        if (parte[0] == '[')
                        {
                            sb.Append('\n').Append(ele).Append(' ').Append(traz).Append(' ')
                              .Append(parte.Replace("[", "").Replace("]", ""));
                        }
                        else
                        {
                            sb.Append('\n').Append(ele).Append(' ').Append(diz).Append(": '").Append(parte).Append('\'');
                            if (!parte.EndsWith(".") && !parte.EndsWith("!") && !parte.EndsWith("?"))
                                sb.Append('.');
                        }
                    }
                }
                else
                {
                    string trecho = text.Contains("~") ? text.Split('~').GetRandomElement() : text;
                    if (!string.IsNullOrEmpty(trecho))
                    {
                        if (trecho[0] == '[')
                        {
                            sb.Append('\n').Append(ele).Append(' ').Append(traz).Append(' ')
                              .Append(trecho.Replace("[", "").Replace("]", ""));
                        }
                        else
                        {
                            sb.Append('\n').Append(nele).Append(" se lê: '").Append(trecho).Append('\'');
                            if (!trecho.EndsWith(".") && !trecho.EndsWith("!") && !trecho.EndsWith("?"))
                                sb.Append('.');
                        }
                        sb.Append('\n');
                    }
                }

                if (sb.Length != inicio)
                {
                    E.Infix.Clear().Append(sb);
                }
                __result = true;
                return false;
            }
            catch (Exception)
            {
                return true;
            }
        }
    }

    /// <summary>
    /// Corrige bug do jogo base em Qud.UI.LeftSideCategory.setData (linha 65): para tópicos do Manual
    /// (HelpDataRow), o código exibe helpDataRow.CategoryId (chave em inglês: "Quickstart", "Attributes"...)
    /// em vez de helpDataRow.Description (DisplayTopic traduzido do Manual.xml).
    /// </summary>
    [HarmonyPatch]
    public static class HelpSidebarTopicPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("Qud.UI.LeftSideCategory");
            var arg = AccessTools.TypeByName("XRL.UI.Framework.FrameworkDataElement");
            return type == null || arg == null ? null : AccessTools.Method(type, "setData", new[] { arg });
        }

        public static void Postfix(Qud.UI.LeftSideCategory __instance, XRL.UI.Framework.FrameworkDataElement data)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance?.text == null)
                return;
            try
            {
                if (data is Qud.UI.HelpDataRow row && !string.IsNullOrEmpty(row.Description))
                    __instance.text.SetText("{{C|" + row.Description + "}}");
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Traduz notas de mapa hardcoded em C# (DromadCaravan.cs: "A {{w|dromad}} caravan") e normaliza notas
    /// legadas de saves antigos ("a {{w|dromad}} caravan", "some forgotten ruins") ao adicionar ou revelar no Diário.
    /// </summary>
    [HarmonyPatch]
    public static class DromadCaravanMapNotePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods()
        {
            var api = AccessTools.TypeByName("Qud.API.JournalAPI");
            var note = AccessTools.TypeByName("Qud.API.JournalMapNote");
            if (api != null && note != null)
            {
                var m1 = AccessTools.Method(api, "AddMapNote", new[] { note });
                if (m1 != null) yield return m1;
            }
            if (note != null)
            {
                var m2 = AccessTools.Method(note, "Reveal", new[] { typeof(string), typeof(bool) });
                if (m2 != null) yield return m2;
            }
        }

        private static void TraduzirNota(Qud.API.JournalMapNote note)
        {
            if (note == null || string.IsNullOrEmpty(note.Text)) return;
            if (note.Text == "A {{w|dromad}} caravan") note.Text = "Uma caravana de {{w|dromad}}";
            else if (note.Text == "a {{w|dromad}} caravan") note.Text = "uma caravana de {{w|dromad}}";
            else if (note.Text == "some forgotten ruins") note.Text = "algumas ruínas esquecidas";
            else note.Text = PortugueseLairNames.Corrigir(note.Text);
        }

        public static void Prefix(object __instance, object[] __args)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            try
            {
                if (__instance is Qud.API.JournalMapNote self)
                    TraduzirNota(self);
                else if (__args != null && __args.Length > 0 && __args[0] is Qud.API.JournalMapNote arg)
                    TraduzirNota(arg);
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Desativa Grammar.ConvertAtoAn quando o idioma ativo é PT-BR: no inglês, o método troca qualquer "a"/"A"
    /// seguido de vogal por "an"/"An", corrompendo preposições e pronomes em português nos Evangelhos de Resheph
    /// e na história dos sultões (ex.: "convenceu a ajudá-lo" -> "convenceu an ajudá-lo", "a excomungou" -> "an excomungou").
    /// </summary>
    [HarmonyPatch]
    public static class DisableConvertAtoAnPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.Language.Grammar");
            return type == null ? null : AccessTools.Method(type, "ConvertAtoAn", new[] { typeof(string) });
        }

        public static bool Prefix(string sentence, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return true;
            __result = sentence;
            return false;
        }
    }

    /// <summary>
    /// Localiza os nomes dos líquidos sorteados para as curas do Corpus Choliys (=GR1=, =GR2=, =GR3=, =IS1=, =MC1=):
    /// no jogo base, GameStateReplacers devolve o ID interno em inglês ("ink", "blood", "honey"...) em vez de
    /// LiquidVolume.GetLiquid(id).GetName(null) sem tags de cor ("tinta", "sangue", "mel"...).
    /// </summary>
    [HarmonyPatch]
    public static class CorpusCholiysCureLiquidPatch
    {
        private static readonly string[] Metodos = new[]
        {
            "GameStateGlotrotCure1",
            "GameStateGlotrotCure2",
            "GameStateGlotrotCure3",
            "GameStateIronshankCure",
            "GameStateMonochromeCure",
        };

        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods()
        {
            var type = AccessTools.TypeByName("XRL.World.Text.Delegates.GameStateReplacers");
            if (type == null) yield break;
            foreach (string nome in Metodos)
            {
                var m = AccessTools.Method(type, nome);
                if (m != null) yield return m;
            }
        }

        public static void Postfix(ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
                return;
            try
            {
                var liq = XRL.World.Parts.LiquidVolume.GetLiquid(__result);
                if (liq != null)
                {
                    string nome = liq.GetName(null);
                    if (!string.IsNullOrEmpty(nome))
                        __result = ConsoleLib.Console.ColorUtility.StripFormatting(nome);
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Traduz a direção cardeal devolvida por =EskhindRoadDirection= (JoppaWorldBuilder grava "north"/"south"/"east"/"west"
    /// no StringGameState, aparecendo em diálogos da Guardiã Neelahind em Bey Lah como "para o west").
    /// </summary>
    [HarmonyPatch]
    public static class EskhindRoadDirectionPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Text.Delegates.GameStateReplacers");
            return type == null ? null : AccessTools.Method(type, "GameStateEskhindRoadDirection");
        }

        public static void Postfix(ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result))
                return;

            bool upper = char.IsUpper(__result[0]);
            string pt;
            switch (__result.ToLowerInvariant())
            {
                case "north": pt = "norte"; break;
                case "south": pt = "sul"; break;
                case "east": pt = "leste"; break;
                case "west": pt = "oeste"; break;
                case "northeast": pt = "nordeste"; break;
                case "northwest": pt = "noroeste"; break;
                case "southeast": pt = "sudeste"; break;
                case "southwest": pt = "sudoeste"; break;
                default: return;
            }
            __result = upper ? char.ToUpper(pt[0]) + pt.Substring(1) : pt;
        }
    }

    /// <summary>
    /// Traduz "no bits" hardcoded em BitLocker.GetBitsString() (linha 42) para "nenhum bit".
    /// </summary>
    [HarmonyPatch]
    public static class BitLockerNoBitsPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var type = AccessTools.TypeByName("XRL.World.Parts.BitLocker");
            return type == null ? null : AccessTools.Method(type, "GetBitsString", Type.EmptyTypes);
        }

        public static void Postfix(ref string __result)
        {
            if (PortugueseGrammarHelper.IsPortugueseActive && __result == "no bits")
                __result = "nenhum bit";
        }
    }
}
