using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text.RegularExpressions;
using HarmonyLib;
using XRL.World;
using XRL.World.Parts;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Nomes de objetos que o código do jogo grava em inglês por cima do nome traduzido no XML (Render.DisplayName = "...").
    /// Traduzidos ao montar o nome (PortugueseDescriptionBuilder.AddBase), então valem também para o que já está no save.
    /// </summary>
    public static class PortugueseHardcodedNames
    {
        private static readonly Dictionary<string, string> Exatos = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            // CyclopeanPrism.ResetPrism: ao desequipar, o prisma volta ao nome inglês.
            { "{{K|amaranthine}} prism", "prisma {{K|amarantino}}" },
            // MoltingBasilisk.SyncState
            { "molting basilisk husk", "casca de basilisco em muda" },
            { "molting basilisk", "basilisco em muda" },
            // HindrenQuestOutcome
            { "Hindriarch Esk", "Hindriarca Esk" },
            // MultiHorns.ChangeLevel (gameObject.Render.DisplayName = HornsName)
            { "horn", "chifre" },
            { "little horn", "chifre pequeno" },
            { "horns", "chifres" },
            { "antlers", "galhada" },
        };

        // CherubimSpawner.BestowElement: "glass querubim babuíno" → "querubim babuíno de vidro".
        private static readonly Dictionary<string, string> Castas = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "glass", "de vidro" }, { "jeweled", "de joias" }, { "star", "estelar" }, { "time", "do tempo" },
            { "salt", "de sal" }, { "ice", "de gelo" }, { "learned", "erudito" }, { "mighty", "poderoso" },
            { "chaotic", "caótico" }, { "electric", "elétrico" }, { "quickened", "acelerado" },
        };

        // Adjetivos passados em inglês direto a AddAdjective, fora da tabela de strings. {g:...} concorda com o nome.
        private static readonly Dictionary<string, string> Adjetivos = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "{{K|deactivated}}", "{{K|desativad{g:o:a:e}}}" },   // PowerSwitch.InactiveAdjective
            { "gigantic", "gigantesc{g:o:a:e}" },
            { "burrowing", "{g:escavador:escavadora:escavadore:escavadores:escavadoras}" },
            { "empty", "vazi{g:o:a:e}" },
            { "disarmed", "desarmad{g:o:a:e}" },
            { "lost", "perdid{g:o:a:e}" },
            { "stable", "{g:estável:estável:estável:estáveis:estáveis}" },
        };

        // Etiquetas entre colchetes no fim do nome.
        private static readonly Dictionary<string, string> Etiquetas = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "{{y|[{{K|deactivated}}]}}", "{{y|[{{K|desativad{g:o:a:e}}}]}}" },   // ArtificialIntelligence
            { "{{y|[{{K|no cells}}]}}", "{{y|[{{K|sem células}}]}}" },             // EnergyCellRack
            { "{{y|[1 cell]}}", "{{y|[1 célula]}}" },
        };

        private static readonly Regex Celulas = new Regex(@"^\{\{y\|\[(\d+) cells\]\}\}$", RegexOptions.Compiled);

        public static string TraduzirAdjetivo(string adjetivo) =>
            !string.IsNullOrEmpty(adjetivo) && PortugueseGrammarHelper.IsPortugueseActive
                && Adjetivos.TryGetValue(adjetivo, out string pt) ? pt : adjetivo;

        public static string TraduzirEtiqueta(string etiqueta)
        {
            if (string.IsNullOrEmpty(etiqueta) || !PortugueseGrammarHelper.IsPortugueseActive) return etiqueta;
            if (Etiquetas.TryGetValue(etiqueta, out string pt)) return pt;
            return etiqueta.EndsWith(" cells]}}", StringComparison.Ordinal) ? Celulas.Replace(etiqueta, "{{y|[$1 células]}}") : etiqueta;
        }

        private static readonly Regex Querubim = new Regex(@"^([a-z]+) (querubim\b.*)$", RegexOptions.Compiled | RegexOptions.Singleline);

        private static readonly Regex SoupSludgeRe = new Regex(
            @"\b(mono|di|tri|tetra|penta|hexa|hepta|octa|ennea|deca|hendeca|dodeca|triskaideca|tetrakaideca|pentakaideca|hexakaideca|heptakaideca|octakaideca|enneakaideca|icosa|poly)sludge\b",
            RegexOptions.Compiled | RegexOptions.IgnoreCase);

        public static string Traduzir(string nome)
        {
            if (string.IsNullOrEmpty(nome) || !PortugueseGrammarHelper.IsPortugueseActive) return nome;
            if (Exatos.TryGetValue(nome, out string pt)) return pt;

            if (nome.IndexOf("sludge", StringComparison.OrdinalIgnoreCase) >= 0)
            {
                nome = SoupSludgeRe.Replace(nome, m =>
                {
                    string pref = m.Groups[1].Value;
                    bool cap = char.IsUpper(pref[0]);
                    string p = pref.ToLowerInvariant()
                        .Replace("ennea", "enea")
                        .Replace("kaideca", "caideca");
                    if (p == "poly") p = "poli";
                    string res = p + "lama";
                    return cap ? char.ToUpperInvariant(res[0]) + res.Substring(1) : res;
                });
            }

            const string deathPilgrim = " and death pilgrim of the ";
            int dpIdx = nome.IndexOf(deathPilgrim, StringComparison.Ordinal);
            if (dpIdx > 0)
            {
                string antes = nome.Substring(0, dpIdx);
                string culto = nome.Substring(dpIdx + deathPilgrim.Length);
                TranslatorPortuguese.ResolveGenderAndNumber(null, culto, out bool fem, out bool plural);
                string prep = fem ? (plural ? "das " : "da ") : (plural ? "dos " : "do ");
                nome = antes + " e peregrin{g:o:a:e} da morte " + prep + culto;
            }

            if (nome.StartsWith("mechanical ", StringComparison.Ordinal))
            {
                // Os "Mechanical ... Cherub" já trazem "mecânico" no nome traduzido.
                string resto = Traduzir(nome.Substring("mechanical ".Length));
                return resto.IndexOf("mecânic", StringComparison.Ordinal) >= 0 ? resto : resto + " mecânic{g:o:a:e}";
            }
            if (nome.StartsWith("mural of ", StringComparison.Ordinal))
                return "mural de " + nome.Substring("mural of ".Length);
            if (nome.StartsWith("clone of ", StringComparison.Ordinal))
            {
                string resto = nome.Substring("clone of ".Length);
                if (resto.StartsWith("a ", StringComparison.Ordinal)) resto = resto.Substring(2);
                else if (resto.StartsWith("an ", StringComparison.Ordinal)) resto = resto.Substring(3);
                return "clone de " + resto;
            }
            if (nome.IndexOf(" querubim", StringComparison.Ordinal) > 0)
            {
                Match m = Querubim.Match(nome);
                if (m.Success && Castas.TryGetValue(m.Groups[1].Value, out string casta)) return m.Groups[2].Value + " " + casta;
            }
            return nome;
        }
    }

    /// <summary>
    /// PowerSwitch.InactiveDescription ("It is powered off.") é texto fixo no campo do objeto. A troca vale só durante a
    /// montagem da descrição, para não alterar o save nem o empilhamento (SameAs compara o campo).
    /// </summary>
    [HarmonyPatch]
    public static class PowerSwitchDescriptionPatch
    {
        private const string Ingles = "{{C|=pronouns.Subjective= =verb:are:afterpronoun= powered off.}}";

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(PowerSwitch), "HandleEvent", new[] { typeof(GetShortDescriptionEvent) });

        public static void Prefix(PowerSwitch __instance, out bool __state)
        {
            __state = PortugueseGrammarHelper.IsPortugueseActive && __instance.InactiveDescription == Ingles;
            if (__state) __instance.InactiveDescription = "{{C|A energia está desligada.}}";
        }

        public static void Finalizer(PowerSwitch __instance, bool __state)
        {
            if (__state) __instance.InactiveDescription = Ingles;
        }
    }

    /// <summary>
    /// Mensagens fixas em campos serializados de PowerSwitch ("... recognize your ...", "... starts up with a hum.",
    /// "... shuts down with a whir.", psicometria e falha de acesso) e RemotePowerSwitch.
    /// Troca temporária em Prefix/Finalizer para funcionar em saves existentes sem poluir o save nem quebrar SameAs.
    /// </summary>
    [HarmonyPatch]
    public static class PowerSwitchMessagesPatch
    {
        private static readonly Dictionary<string, string> Mapa = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "=subject.The==subject.name= =verb:start= up with a hum.", "=subject.The==subject.name= =verb:liga= com um zumbido." },
            { "=subject.The==subject.name= =verb:shut= down with a whir.", "=subject.The==subject.name= =verb:desliga= com um zunido." },
            { "Nothing happens.", "Nada acontece." },
            { "=subject.The==subject.name= =verb:recognize= your =object.name=.", "=subject.The==subject.name= =verb:reconhece= =object.gen:seu:sua:seu= =object.name=." },
            { "{{g|You touch =subject.the==subject.name= and recall =pronouns.possessive= passcode. =pronouns.Subjective= =verb:beep:afterpronoun= warmly.}}", "{{g|Você toca =subject.the==subject.name= e recorda sua senha de acesso. =pronouns.Subjective= =verb:apita:afterpronoun= suavemente.}}" },
            { "{{r|A loud buzz is emitted. The unauthorized glyph flashes on the display.}}", "{{r|Um zumbido alto ecoa. O glifo de acesso negado pisca no visor.}}" },
        };

        public struct Estado
        {
            public PowerSwitch Alvo;
            public string ActOk, ActFail, DeactOk, DeactFail, KeyOk, PsyOk, AccFail;
        }

        internal static Estado Trocar(PowerSwitch ps)
        {
            var st = new Estado();
            if (!PortugueseGrammarHelper.IsPortugueseActive || ps == null) return st;
            st.Alvo = ps;
            TrocarCampo(ref ps.ActivateSuccessMessage, out st.ActOk);
            TrocarCampo(ref ps.ActivateFailureMessage, out st.ActFail);
            TrocarCampo(ref ps.DeactivateSuccessMessage, out st.DeactOk);
            TrocarCampo(ref ps.DeactivateFailureMessage, out st.DeactFail);
            TrocarCampo(ref ps.KeyObjectAccessMessage, out st.KeyOk);
            TrocarCampo(ref ps.PsychometryAccessMessage, out st.PsyOk);
            TrocarCampo(ref ps.AccessFailureMessage, out st.AccFail);
            return st;
        }

        internal static void Restaurar(Estado st)
        {
            var ps = st.Alvo;
            if (ps == null) return;
            if (st.ActOk != null) ps.ActivateSuccessMessage = st.ActOk;
            if (st.ActFail != null) ps.ActivateFailureMessage = st.ActFail;
            if (st.DeactOk != null) ps.DeactivateSuccessMessage = st.DeactOk;
            if (st.DeactFail != null) ps.DeactivateFailureMessage = st.DeactFail;
            if (st.KeyOk != null) ps.KeyObjectAccessMessage = st.KeyOk;
            if (st.PsyOk != null) ps.PsychometryAccessMessage = st.PsyOk;
            if (st.AccFail != null) ps.AccessFailureMessage = st.AccFail;
        }

        private static void TrocarCampo(ref string campo, out string original)
        {
            original = null;
            if (!string.IsNullOrEmpty(campo) && Mapa.TryGetValue(campo, out string pt))
            {
                original = campo;
                campo = pt;
            }
        }

        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods()
        {
            var m1 = AccessTools.Method(typeof(PowerSwitch), "AccessCheck", new[] { typeof(GameObject), typeof(bool), typeof(IEvent) });
            if (m1 != null) yield return m1;
            var m2 = AccessTools.Method(typeof(PowerSwitch), "TryPowerSwitchOn", new[] { typeof(GameObject), typeof(IEvent) });
            if (m2 != null) yield return m2;
            var m3 = AccessTools.Method(typeof(PowerSwitch), "TryPowerSwitchOff", new[] { typeof(GameObject), typeof(IEvent) });
            if (m3 != null) yield return m3;
        }

        public static void Prefix(PowerSwitch __instance, out Estado __state)
        {
            __state = Trocar(__instance);
        }

        public static void Finalizer(Estado __state)
        {
            Restaurar(__state);
        }
    }

    /// <summary>
    /// RemotePowerSwitch.HandleEvent(InventoryActionEvent) lê ActivateSuccessMessage/DeactivateSuccessMessage diretamente
    /// do PowerSwitch conectado. Usa o mesmo swap temporário de PowerSwitchMessagesPatch.
    /// </summary>
    [HarmonyPatch]
    public static class RemotePowerSwitchMessagesPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(RemotePowerSwitch), "HandleEvent", new[] { typeof(InventoryActionEvent) });

        public static void Prefix(RemotePowerSwitch __instance, out PowerSwitchMessagesPatch.Estado __state)
        {
            __state = default;
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null) return;
            try { __state = PowerSwitchMessagesPatch.Trocar(__instance.Connected()); }
            catch (Exception) { }
        }

        public static void Finalizer(PowerSwitchMessagesPatch.Estado __state)
        {
            PowerSwitchMessagesPatch.Restaurar(__state);
        }
    }

    /// <summary>
    /// Mensagens fixas de acesso por psicometria / acesso negado em ForceProjector.AccessCheck.
    /// </summary>
    [HarmonyPatch]
    public static class ForceProjectorAccessPatch
    {
        private const string PsyEn = "You touch =subject.t= and recall =pronouns.possessive= passcode. =pronouns.Subjective= =verb:beep:afterpronoun= warmly.";
        private const string PsyPt = "Você toca =subject.t= e recorda sua senha de acesso. =pronouns.Subjective= =verb:apita:afterpronoun= suavemente.";
        private const string FailEn = "A loud buzz is emitted. The unauthorized glyph flashes on the display.";
        private const string FailPt = "Um zumbido alto ecoa. O glifo de acesso negado pisca no visor.";

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(ForceProjector), "AccessCheck", new[] { typeof(GameObject), typeof(bool) });

        public static void Prefix(ForceProjector __instance, out int __state)
        {
            __state = 0;
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null) return;
            if (__instance.PsychometryAccessMessage == PsyEn) { __instance.PsychometryAccessMessage = PsyPt; __state |= 1; }
            if (__instance.AccessFailureMessage == FailEn) { __instance.AccessFailureMessage = FailPt; __state |= 2; }
        }

        public static void Finalizer(ForceProjector __instance, int __state)
        {
            if (__instance == null || __state == 0) return;
            if ((__state & 1) != 0) __instance.PsychometryAccessMessage = PsyEn;
            if ((__state & 2) != 0) __instance.AccessFailureMessage = FailEn;
        }
    }

    /// <summary>
    /// MoltingBasilisk.SyncState também troca a descrição por texto fixo, conforme o basilisco esteja parado (casca) ou caçando.
    /// </summary>
    [HarmonyPatch]
    public static class MoltingBasiliskStatePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() => AccessTools.Method(typeof(MoltingBasilisk), "SyncState", Type.EmptyTypes);

        public static void Postfix(MoltingBasilisk __instance)
        {
            GameObject obj = __instance.ParentObject;
            if (obj == null || !PortugueseGrammarHelper.IsPortugueseActive) return;
            bool casca = obj.Target == null;
            obj.SetStringProperty("PTBR_Gender", casca ? "F" : "M");
            Description desc = obj.GetPart<Description>();
            if (desc == null) return;
            desc.Short = casca
                ? "A pele trocada é de quartzo fosco e escultural."
                : "Um lagarto de escamas de quartzo repousa na quietude de um molde de artista. Quando a presa se acostuma demais com sua falta de vida e passa por perto, o basilisco desperta e abocanha como um trovão.";
        }
    }

    /// <summary>
    /// Traduz as frases montadas em C# pelo efeito LatchedOnto:
    /// - WhatSubjectIsHeldBy: elimina o possessivo inglês "'s" ("o furão-de-cripta's mordida feroz" ->
    ///   "a mordida feroz do furão-de-cripta" / "sua mordida feroz");
    /// - Expired: "... releases ..." -> "... solta você." / "... solta ê mopango tumbícola.";
    /// - GetDetails: descrição do efeito na janela de status.
    /// </summary>
    [HarmonyPatch]
    public static class LatchedOntoWhatHeldByPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(XRL.World.Effects.LatchedOnto), "WhatSubjectIsHeldBy", new[] { typeof(bool), typeof(bool), typeof(bool) });

        private static string NomeComArtigo(GameObject obj, bool indefinido)
        {
            if (obj == null) return string.Empty;
            string tpl = indefinido ? "=subject.an=" : "=subject.t=";
            return XRL.GameText.VariableReplace(tpl, obj);
        }

        public static bool Prefix(XRL.World.Effects.LatchedOnto __instance, bool NullOkay, bool Indefinite, bool SecondPerson, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null)
                return true;
            try
            {
                if (__instance.LatchedOnWeapon != null && __instance.LatchedOnWeapon.IsNowhere())
                    __instance.LatchedOnWeapon = null;
                var w = __instance.LatchedOnWeapon;
                if (w == null)
                {
                    __result = NullOkay ? null : "o agarrão";
                    return false;
                }
                if (w.HasProperName || w.Equipped == null)
                {
                    __result = NomeComArtigo(w, Indefinite);
                    return false;
                }
                if (SecondPerson)
                {
                    TranslatorPortuguese.ResolveGenderAndNumber(w, null, out bool fem, out bool plural);
                    string seu = fem ? (plural ? "suas " : "sua ") : (plural ? "seus " : "seu ");
                    __result = seu + w.ShortDisplayName;
                    return false;
                }
                var eq = w.Equipped;
                string raw = NomeComArtigo(w, Indefinite) + " de " + NomeComArtigo(eq, Indefinite);
                __result = PortugueseGrammarHelper.ApplyContractions(raw);
                return false;
            }
            catch (Exception)
            {
                return true;
            }
        }
    }

    [HarmonyPatch]
    public static class LatchedOntoExpiredPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(XRL.World.Effects.LatchedOnto), "Expired", Type.EmptyTypes);

        public static bool Prefix(XRL.World.Effects.LatchedOnto __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null)
                return true;
            try
            {
                var w = __instance.LatchedOnWeapon;
                if (w == null) return false;
                string text = __instance.WhatSubjectIsHeldBy(NullOkay: true);
                if (text != null && __instance.Object != null)
                {
                    string cor = XRL.World.Capabilities.ColorCoding.ConsequentialColor(__instance.Object);
                    string suj = PortugueseDidX.MaiusculaInicial(text);
                    string verbo = PortugueseVerbs.ForObject(w, "solta");
                    if (__instance.Object.IsPlayer())
                    {
                        IComponent<GameObject>.AddPlayerMessage(cor + suj + cor + verbo + " você.");
                    }
                    else if (__instance.Object.IsVisible())
                    {
                        string alvo = XRL.GameText.VariableReplace("=subject.t=", __instance.Object);
                        IComponent<GameObject>.AddPlayerMessage(cor + suj + cor + verbo + " " + alvo + cor + ".");
                    }
                }
                return false;
            }
            catch (Exception)
            {
                return true;
            }
        }
    }

    [HarmonyPatch]
    public static class LatchedOntoDetailsPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(XRL.World.Effects.LatchedOnto), "GetDetails", Type.EmptyTypes);

        public static bool Prefix(XRL.World.Effects.LatchedOnto __instance, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null)
                return true;
            try
            {
                GeneroPT g = __instance.Object != null ? PortugueseGender.Classify(__instance.Object) : GeneroPT.Masculino;
                string preso = PortugueseGender.Pick(g, "Preso", "Presa", "Prese", "Prese", "Presi", "Presos", "Presas", "Preses");
                string text = __instance.WhatSubjectIsHeldBy(NullOkay: true, Indefinite: true);
                __result = text == null
                    ? preso + ".\nNão pode se mover sem se libertar primeiro."
                    : PortugueseGrammarHelper.ApplyContractions(preso + " por " + text + ".\nNão pode se mover sem se libertar primeiro.");
                return false;
            }
            catch (Exception)
            {
                return true;
            }
        }
    }

    /// <summary>
    /// Traduz as descrições poéticas hardcoded em CherubimSpawner.BaseDescription / BaseMechanicalDescription
    /// diretamente na leitura (Description.GetShortDescription), cobrindo querubins orgânicos, mecânicos e
    /// hexaquerubins inclusive em saves já existentes, com concordância de gênero em pele, espécie e atributos.
    /// </summary>
    [HarmonyPatch]
    public static class CherubimDescriptionPatch
    {
        private const string PrefOrg = "Gallium veins press against the underside of ";
        private const string PrefMec = "Dials tick and vacuum tubes mantle under synthetic ";

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(Description), "GetShortDescription", new[] { typeof(bool), typeof(bool), typeof(string) });

        private static string TipoCriaturaPt(GameObject obj)
        {
            if (obj.HasTag("AlternateCreatureType"))
            {
                string alt = obj.GetTag("AlternateCreatureType");
                if (string.Equals(alt, "vase", StringComparison.OrdinalIgnoreCase)) return "vaso";
                if (string.Equals(alt, "grazer", StringComparison.OrdinalIgnoreCase)) return "pastador";
                return alt;
            }
            string bpName = obj.GetBlueprint()?.GetPartParameter<string>("Render", "DisplayName");
            if (!string.IsNullOrEmpty(bpName))
            {
                string limpo = ConsoleLib.Console.ColorUtility.StripFormatting(bpName).Trim();
                if (limpo.StartsWith("querubim ", StringComparison.OrdinalIgnoreCase))
                    limpo = limpo.Substring("querubim ".Length).Trim();
                if (limpo.EndsWith(" mecânico", StringComparison.OrdinalIgnoreCase))
                    limpo = limpo.Substring(0, limpo.Length - " mecânico".Length).Trim();
                if (limpo.StartsWith("de ", StringComparison.OrdinalIgnoreCase))
                    limpo = limpo.Substring(3).Trim();
                if (!string.IsNullOrEmpty(limpo))
                    return limpo;
            }
            return "ser";
        }

        private static string MontarDescricao(GameObject obj, bool mecanico)
        {
            string skin = obj.GetxTag("TextFragments", "Skin");
            if (string.IsNullOrEmpty(skin)) skin = "pele";
            TranslatorPortuguese.ResolveGenderAndNumber(null, skin, out bool skinFem, out bool skinPl);

            string tipo = TipoCriaturaPt(obj);
            TranslatorPortuguese.ResolveGenderAndNumber(null, tipo, out bool tipoFem, out bool tipoPl);

            string rawFeat = obj.GetxTag("TextFragments", "PoeticFeatures") ?? "";
            var lista = new List<string>();
            foreach (string raw in rawFeat.Split(','))
            {
                string f = raw.Trim();
                if (!string.IsNullOrEmpty(f)) lista.Add(f);
            }

            GeneroPT g = PortugueseGender.Classify(obj);
            string ele = PortugueseGender.Pick(g, "ele", "ela", "elu", "ile", "ilo", "eles", "elas", "elus");
            string lancado = PortugueseGender.Pick(g, "lançado", "lançada", "lançade", "lançade", "lançadi", "lançados", "lançadas", "lançades");

            if (!mecanico)
            {
                string seuSkin = skinFem ? (skinPl ? "suas" : "sua") : (skinPl ? "seus" : "seu");
                string crist = skinFem ? (skinPl ? "cristalinas" : "cristalina") : (skinPl ? "cristalinos" : "cristalino");
                string artTipo = tipoFem ? (tipoPl ? "as" : "a") : (tipoPl ? "os" : "o");
                string arq = tipoFem ? (tipoPl ? "arquetípicas" : "arquetípica") : (tipoPl ? "arquetípicos" : "arquetípico");

                var comArtigo = new List<string>(lista.Count);
                foreach (string f in lista)
                {
                    TranslatorPortuguese.ResolveGenderAndNumber(null, f, out bool ff, out bool fp);
                    string af = ff ? (fp ? "as " : "a ") : (fp ? "os " : "o ");
                    comArtigo.Add(af + f);
                }
                string feats = string.Join(", ", comArtigo);

                return "Veias de gálio pressionam a face interna de " + seuSkin + " " + skin + " " + crist
                    + " e cintilam com calor. Seu corpo é perfeito, todo umedecido por um filme amniótico; teria "
                    + ele + " acabado de se desprender de uma tela a óleo? Teria " + ele + " sido " + lancado
                    + " ao reino material por um cérebro sonhador e gotejante? Qualquer que tenha sido o embrião, "
                    + ele + " agora é " + artTipo + " " + tipo + " " + arq
                    + "; está tudo ali, em simulacro impecável: " + feats + ". A perfeição se consumou.";
            }
            else
            {
                string sint = skinFem ? (skinPl ? "sintéticas" : "sintética") : (skinPl ? "sintéticos" : "sintético");
                string deTipo = tipoFem ? (tipoPl ? "das" : "da") : (tipoPl ? "dos" : "do");
                string feats;
                if (lista.Count == 0) feats = "Seus traços";
                else if (lista.Count == 1) feats = PortugueseGender.Capitalize(lista[0]);
                else feats = PortugueseGender.Capitalize(string.Join(", ", lista.GetRange(0, lista.Count - 1)) + " e " + lista[lista.Count - 1]);

                return "Mostradores tiquetaqueiam e válvulas a vácuo recobrem-se sob " + skin + " " + sint
                    + " e dentro de juntas plásticas. " + feats + " são forjados por uma vasta maquinaria bifurcada na forma ideal "
                    + deTipo + " " + tipo + ". Pela maestria de sua construção, " + ele
                    + " assemelha-se intimamente ao seu referente, mas uma engrenagem exposta aqui e uma válvula de escape ali traem a verdade de sua natureza. "
                    + "Seus movimentos são curtos e miméticos; " + ele + " habita o vale entre as montanhas da vida e da imaginação.";
            }
        }

        public static void Prefix(Description __instance, out string __state)
        {
            __state = null;
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null || __instance.ParentObject == null)
                return;
            string s = __instance._Short;
            if (string.IsNullOrEmpty(s)) return;
            bool org = s.StartsWith(PrefOrg, StringComparison.Ordinal);
            bool mec = !org && s.StartsWith(PrefMec, StringComparison.Ordinal);
            if (!org && !mec) return;
            try
            {
                __state = s;
                __instance._Short = MontarDescricao(__instance.ParentObject, mec);
            }
            catch (Exception)
            {
                __state = null;
            }
        }

        public static void Finalizer(Description __instance, string __state)
        {
            if (__state != null && __instance != null)
                __instance._Short = __state;
        }
    }

    /// <summary>
    /// HexacherubimSpawner.HandleEvent faz DisplayName.Replace("cherub", "hexacherub"), que não casa
    /// quando o nome do blueprint está traduzido para "querubim". Ajusta para "hexaquerubim".
    /// </summary>
    [HarmonyPatch]
    public static class HexacherubimNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(HexacherubimSpawner), "HandleEvent", new[] { typeof(BeforeObjectCreatedEvent) });

        public static void Postfix(BeforeObjectCreatedEvent E)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || E?.ReplacementObject?.Render == null)
                return;
            string dn = E.ReplacementObject.Render.DisplayName;
            if (!string.IsNullOrEmpty(dn) && dn.IndexOf("querubim", StringComparison.OrdinalIgnoreCase) >= 0 &&
                dn.IndexOf("hexaquerubim", StringComparison.OrdinalIgnoreCase) < 0)
            {
                E.ReplacementObject.Render.DisplayName = dn.Replace("querubim", "hexaquerubim").Replace("Querubim", "Hexaquerubim");
            }
        }
    }
}
