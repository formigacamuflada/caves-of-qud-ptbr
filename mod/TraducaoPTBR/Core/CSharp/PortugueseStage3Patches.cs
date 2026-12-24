using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using XRL.UI;
using XRL.World;
using XRL.World.Parts;
using XRL.World.Text;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Patches cirúrgicos da Etapa 3:
    /// 1) Recipiente (Container.cs): Container.AttemptOpen testa `Preposition == "in"` para escolher
    ///    "Opening" vs "Examining". Como traduzimos "in" para "dentro", todo baú saía como "Examinando".
    ///    Corrigimos o título no PickItem.ShowPicker quando o Container tem Preposition == "dentro".
    /// 2) Marcos de vila (IZoneLandmark.Append): o original concatena "in" + "the"/"a"/"Argyve's" + nome
    ///    com artigos ingleses fixos. Em PT-BR montamos "na oficina de Argyve", "perto do moinho da vila", etc.
    /// </summary>
    [HarmonyPatch]
    public static class ContainerPickerTitlePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var t = typeof(PickItem);
            foreach (var m in t.GetMethods(BindingFlags.Public | BindingFlags.Static))
            {
                if (m.Name != "ShowPicker") continue;
                var ps = m.GetParameters();
                if (ps.Length >= 8 && ps[1].ParameterType.IsByRef)
                    return m;
            }
            return null;
        }

        public static void Prefix(GameObject Container, ref string Title)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Container == null || string.IsNullOrEmpty(Title))
                return;
            try
            {
                var cont = Container.GetPart<Container>();
                if (cont == null) return;
                string prep = cont.Preposition?.Trim();
                if (string.Equals(prep, "dentro", StringComparison.OrdinalIgnoreCase) &&
                    Title.IndexOf("Examinando ", StringComparison.Ordinal) >= 0)
                {
                    Title = Title.Replace("Examinando ", "Abrindo ");
                }
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class ZoneLandmarkAppendPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(IZoneLandmark), "Append", new[] { typeof(TextBuilder), typeof(GameObject) });
        }

        public static bool Prefix(IZoneLandmark __instance, TextBuilder Builder, GameObject Object)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null || Builder == null)
                return true;
            try
            {
                Zone currentZone = __instance.ParentObject?.CurrentZone;
                string displayName = __instance.GetDisplayName();
                if (string.IsNullOrEmpty(displayName)) return true;

                string prep = __instance.Preposition;
                if (!string.IsNullOrEmpty(prep))
                {
                    if (string.Equals(prep, "in", StringComparison.OrdinalIgnoreCase)) prep = "em";
                    else if (string.Equals(prep, "by", StringComparison.OrdinalIgnoreCase)) prep = "perto de";
                    else if (string.Equals(prep, "at", StringComparison.OrdinalIgnoreCase)) prep = "em";
                    else if (string.Equals(prep, "on", StringComparison.OrdinalIgnoreCase)) prep = "sobre";
                }

                TranslatorPortuguese.ResolveGenderAndNumber(null, displayName, out bool fem, out bool plural);
                string frase;

                if (Object != null && (__instance.OwnerBlueprint == Object.Blueprint || (Object.HasID && __instance.OwnerID == Object.BaseID)))
                {
                    string poss = fem ? (plural ? "suas" : "sua") : (plural ? "seus" : "seu");
                    frase = poss + " " + displayName;
                }
                else
                {
                    GameObject owner = null;
                    if (currentZone != null)
                    {
                        if (__instance.OwnerID != 0) owner = currentZone.FindObjectByID(__instance.OwnerID);
                        if (owner == null && !string.IsNullOrEmpty(__instance.OwnerBlueprint))
                            owner = currentZone.FindObject(__instance.OwnerBlueprint);
                    }

                    if (owner != null)
                    {
                        string artDef = fem ? (plural ? "as" : "a") : (plural ? "os" : "o");
                        string ownerName = owner.GetReferenceDisplayName(int.MaxValue, null, null, NoColor: false, Stripped: true, ColorOnly: false, WithoutTitles: true, Short: true);
                        frase = artDef + " " + displayName + " de " + ownerName;
                    }
                    else if (__instance.Indefinite)
                    {
                        string artIndef = fem ? (plural ? "umas" : "uma") : (plural ? "uns" : "um");
                        frase = artIndef + " " + displayName;
                    }
                    else
                    {
                        string artDef = fem ? (plural ? "as" : "a") : (plural ? "os" : "o");
                        frase = artDef + " " + displayName;
                    }
                }

                string combinado = string.IsNullOrEmpty(prep) ? frase : prep + " " + frase;
                combinado = PortugueseGrammarHelper.ApplyContractions(combinado);
                Builder.Compound(combinado);
                return false;
            }
            catch (Exception)
            {
                return true;
            }
        }
    }

    /// <summary>
    /// Tela de Efeitos Ativos (GameObject.cs -> BookUI.ShowBook("&WActive Effects&Y - " + DisplayName))
    /// e resumo hardcoded do efeito Prone (Prone.EffectSummary).
    /// </summary>
    [HarmonyPatch]
    public static class BookUIShowBookPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(BookUI), "ShowBook", new[] { typeof(string), typeof(string), typeof(string), typeof(Action<int>), typeof(Action<int>) });
        }

        public static void Prefix(ref string PageText, ref string BookTitle)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            try
            {
                if (!string.IsNullOrEmpty(BookTitle) && BookTitle.IndexOf("Active Effects", StringComparison.Ordinal) >= 0)
                {
                    BookTitle = BookTitle.Replace("Active Effects", "Efeitos Ativos");
                }
                if (!string.IsNullOrEmpty(PageText))
                {
                    if (PageText == "No active effects.")
                        PageText = "Nenhum efeito ativo.";
                    else if (PageText.IndexOf("Must spend a turn to stand up.", StringComparison.Ordinal) >= 0)
                    {
                        PageText = PageText.Replace(
                            "-6 Agility.\n-5 DV.\n-80 move speed.\nMust spend a turn to stand up.",
                            "-6 de Agilidade.\n-5 de DV.\n-80 de velocidade de movimento.\nPrecisa gastar um turno para se levantar.");
                    }
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Entradas fixas da Cronologia gravadas direto em inglês via JournalAPI.AddAccomplishment
    /// (WaterRitual.cs: "In sacred ritual you shared your X with Y.", StatOnEat.cs: "You ate X.").
    /// </summary>
    [HarmonyPatch]
    public static class JournalAccomplishmentPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var t = AccessTools.TypeByName("Qud.API.JournalAPI");
            return t == null ? null : AccessTools.Method(t, "AddAccomplishment");
        }

        public static void Prefix(ref string text)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(text)) return;
            try
            {
                const string prefRitual = "In sacred ritual you shared your ";
                if (text.StartsWith(prefRitual, StringComparison.Ordinal) && text.EndsWith(".", StringComparison.Ordinal))
                {
                    int idx = text.LastIndexOf(" with ", StringComparison.Ordinal);
                    if (idx > prefRitual.Length)
                    {
                        string liq = text.Substring(prefRitual.Length, idx - prefRitual.Length);
                        string npc = text.Substring(idx + 6, text.Length - idx - 7);
                        TranslatorPortuguese.ResolveGenderAndNumber(null, liq, out bool fem, out bool plural);
                        string poss = fem ? (plural ? "suas" : "sua") : (plural ? "seus" : "seu");
                        text = PortugueseGrammarHelper.ApplyContractions($"Em ritual sagrado, você compartilhou {poss} {liq} com {npc}.");
                        return;
                    }
                }
                if (text.StartsWith("You ate ", StringComparison.Ordinal) && text.EndsWith(".", StringComparison.Ordinal))
                {
                    string comida = text.Substring(8, text.Length - 9);
                    text = PortugueseGrammarHelper.ApplyContractions($"Você comeu {comida}.");
                    return;
                }
                if (text.StartsWith("You read ", StringComparison.Ordinal) && text.EndsWith(".", StringComparison.Ordinal))
                {
                    string livro = text.Substring(9, text.Length - 10);
                    text = PortugueseGrammarHelper.ApplyContractions($"Você leu {livro}.");
                    return;
                }
                if (text.StartsWith("You named ", StringComparison.Ordinal) && text.EndsWith("'.", StringComparison.Ordinal))
                {
                    int idxQuote = text.IndexOf(" '", 10, StringComparison.Ordinal);
                    if (idxQuote > 10)
                    {
                        string alvo = text.Substring(10, idxQuote - 10);
                        string nome = text.Substring(idxQuote + 2, text.Length - idxQuote - 4);
                        text = PortugueseGrammarHelper.ApplyContractions($"Você batizou {alvo} de '{nome}'.");
                        return;
                    }
                }
                if (text.StartsWith("You started calling ", StringComparison.Ordinal) && text.EndsWith("'.", StringComparison.Ordinal))
                {
                    const string sep = " by the name '";
                    int idxSep = text.IndexOf(sep, 20, StringComparison.Ordinal);
                    if (idxSep > 20)
                    {
                        string alvo = text.Substring(20, idxSep - 20);
                        string nome = text.Substring(idxSep + sep.Length, text.Length - idxSep - sep.Length - 2);
                        text = PortugueseGrammarHelper.ApplyContractions($"Você passou a chamar {alvo} pelo nome '{nome}'.");
                        return;
                    }
                }
                const string prefGenoma = "Your genome destabilized and you gained the ";
                if (text.StartsWith(prefGenoma, StringComparison.Ordinal) && text.EndsWith(".", StringComparison.Ordinal))
                {
                    string resto = text.Substring(prefGenoma.Length, text.Length - prefGenoma.Length - 1);
                    if (resto.EndsWith(" mutação", StringComparison.OrdinalIgnoreCase))
                        resto = resto.Substring(0, resto.Length - " mutação".Length);
                    else if (resto.EndsWith(" mutation", StringComparison.OrdinalIgnoreCase))
                        resto = resto.Substring(0, resto.Length - " mutation".Length);
                    text = $"Seu genoma se desestabilizou e você ganhou a mutação {resto}.";
                    return;
                }
                if (text.StartsWith("On the ", StringComparison.Ordinal))
                {
                    int idxOf = text.IndexOf(" of ", 7, StringComparison.Ordinal);
                    int idxComma = idxOf > 7 ? text.IndexOf(", ", idxOf + 4, StringComparison.Ordinal) : -1;
                    if (idxComma > 0)
                    {
                        string dia = text.Substring(7, idxOf - 7);
                        if (dia.EndsWith("st", StringComparison.Ordinal) || dia.EndsWith("nd", StringComparison.Ordinal)
                            || dia.EndsWith("rd", StringComparison.Ordinal) || dia.EndsWith("th", StringComparison.Ordinal))
                        {
                            dia = dia.Substring(0, dia.Length - 2) + "º";
                        }
                        string mes = text.Substring(idxOf + 4, idxComma - (idxOf + 4));
                        string motivo = text.Substring(idxComma + 2);
                        if (motivo.Length > 0)
                        {
                            string capMotivo = char.ToUpperInvariant(motivo[0]) + motivo.Substring(1);
                            string ptMotivo = PortugueseDeathReason.Traduzir(capMotivo);
                            if (ptMotivo != capMotivo && ptMotivo.Length > 0)
                            {
                                ptMotivo = char.ToLowerInvariant(ptMotivo[0]) + ptMotivo.Substring(1);
                                text = PortugueseGrammarHelper.ApplyContractions($"Em {dia} de {mes}, {ptMotivo}");
                            }
                        }
                    }
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// PitMaterial.PaintPit sobrescreve em código hardcoded DisplayName="craggy ledge", OverrideIArticle="a"
    /// e Description._Short="Ground material splinters and opens onto a void.".
    /// Traduzimos após PaintPit para "saliência escarpada" (F); o centro do poço ("open air") vira "céu aberto" (M).
    /// </summary>
    [HarmonyPatch]
    public static class PitMaterialPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var t = AccessTools.TypeByName("XRL.World.Parts.PitMaterial");
            return t == null ? null : AccessTools.Method(t, "PaintPit");
        }

        public static void Postfix(object __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null) return;
            try
            {
                var part = __instance as IPart;
                var go = part?.ParentObject;
                if (go == null) return;
                if (go.Render != null && string.Equals(go.Render.DisplayName, "craggy ledge", StringComparison.OrdinalIgnoreCase))
                {
                    go.Render.DisplayName = "saliência escarpada";
                    go.SetStringProperty("PTBR_Gender", "F");
                    go.SetStringProperty("OverrideIArticle", "uma");
                }
                else if (go.Render != null && string.Equals(go.Render.DisplayName, "open air", StringComparison.OrdinalIgnoreCase))
                {
                    go.Render.DisplayName = "céu aberto";
                    go.SetStringProperty("PTBR_Gender", "M");
                }
                var desc = go.GetPart<Description>();
                if (desc != null && string.Equals(desc._Short, "Ground material splinters and opens onto a void.", StringComparison.Ordinal))
                {
                    desc._Short = "O terreno se estilhaça e se abre para o vazio.";
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Tonic.cs define BehaviorDescription hardcoded em inglês como padrão ("This item is a tonic...").
    /// Traduz antes de anexar às regras na descrição curta de todos os tônicos e cogumelos-tônicos.
    /// </summary>
    [HarmonyPatch]
    public static class TonicDescriptionPatch
    {
        private const string PadraoEn = "This item is a tonic. Applying one tonic while under the effects of another may produce undesired results.";
        private const string PadraoPt = "Este item é um tônico. Aplicar um tônico sob o efeito de outro pode produzir resultados indesejados.";

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var t = AccessTools.TypeByName("XRL.World.Parts.Tonic");
            var ev = AccessTools.TypeByName("XRL.World.GetShortDescriptionEvent");
            return t == null || ev == null ? null : AccessTools.Method(t, "HandleEvent", new[] { ev });
        }

        public static void Prefix(object __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null) return;
            try
            {
                var tonic = __instance as Tonic;
                if (tonic != null && string.Equals(tonic.BehaviorDescription, PadraoEn, StringComparison.Ordinal))
                {
                    tonic.BehaviorDescription = PadraoPt;
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// EnergyStorage.GetChargeStatus retorna rótulos fixos em inglês ("Full", "Fresh", "Used", "Low", "Drained"...).
    /// Traduz todos os 7 estilos textuais (electrical, clockwork, kinetic, tension, glow, dark, bio) mantendo a cor.
    /// </summary>
    [HarmonyPatch]
    public static class EnergyStorageStatusPatch
    {
        private static readonly string[] Electrical = { "Esgotada", "Muito Baixa", "Baixa", "Usada", "Alta", "Cheia" };
        private static readonly string[] Clockwork = { "Sem Corda", "Quase Sem Corda", "Pouca Corda", "Meia Corda", "Bem Enrolada", "Corda Máxima" };
        private static readonly string[] Kinetic = { "Parada", "Muito Lenta", "Lenta", "Rápida", "Quase Máxima", "Velocidade Máxima" };
        private static readonly string[] Tension = { "Frouxa", "Muito Frouxa", "Meio Frouxa", "Pouco Tensa", "Tensa", "Tensão Máxima" };
        private static readonly string[] Glow = { "Apagada", "Muito Fraca", "Fraca", "Brilho Médio", "Brilhante", "Luminosa" };
        private static readonly string[] Dark = { "Cinza", "Cinza-Escuro", "Preto Turvo", "Preto", "Preto Profundo", "Preto Puro" };
        private static readonly string[] Bio = { "Exausta", "Fraca", "Debilitada", "Fadigada", "Vivaz", "Vigorosa" };

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var t = AccessTools.TypeByName("XRL.World.Capabilities.EnergyStorage");
            return t == null ? null : AccessTools.Method(t, "GetChargeStatus", new[] { typeof(int), typeof(int), typeof(string) });
        }

        public static void Postfix(int Charge, int MaxCharge, string Style, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(Style)) return;
            try
            {
                string[] tab = null;
                switch (Style)
                {
                    case "electrical": tab = Electrical; break;
                    case "clockwork": tab = Clockwork; break;
                    case "kinetic": tab = Kinetic; break;
                    case "tension": tab = Tension; break;
                    case "glow": tab = Glow; break;
                    case "dark": tab = Dark; break;
                    case "bio": tab = Bio; break;
                }
                if (tab == null) return;
                int nivel = XRL.World.Capabilities.EnergyStorage.GetChargeLevel(Charge, MaxCharge);
                if (nivel < 0 || nivel >= tab.Length) return;
                __result = XRL.World.Capabilities.EnergyStorage.ColorByChargeLevel(tab[nivel], nivel);
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// EquipCharge.HandleEvent(GetShortDescriptionEvent) monta hardcoded em inglês
    /// "Regains charge when worn ou held in hand, much more quickly while in combat.".
    /// </summary>
    [HarmonyPatch]
    public static class EquipChargeDescriptionPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var t = AccessTools.TypeByName("XRL.World.Parts.EquipCharge");
            var ev = AccessTools.TypeByName("XRL.World.GetShortDescriptionEvent");
            return t == null || ev == null ? null : AccessTools.Method(t, "HandleEvent", new[] { ev });
        }

        public static void Postfix(object E)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || E == null) return;
            try
            {
                var tb = Traverse.Create(E).Field("Postfix").GetValue<XRL.World.Text.TextBuilder>();
                if (tb == null || tb.Length == 0) return;
                string s = tb.ToString();
                int idx = s.IndexOf("Regains charge when ", StringComparison.Ordinal);
                if (idx < 0) return;
                int fim = s.IndexOf(".}}", idx, StringComparison.Ordinal);
                if (fim < 0) fim = s.Length;
                string trecho = s.Substring(idx, fim - idx);
                string pt = trecho
                    .Replace("Regains charge when ", "Recupera carga quando ")
                    .Replace(", much more quickly while in combat", ", muito mais rápido em combate")
                    .Replace(", more quickly while in combat", ", mais rápido em combate")
                    .Replace(", much less quickly while in combat", ", muito mais devagar em combate")
                    .Replace(", less quickly while in combat", ", mais devagar em combate")
                    .Replace(" not in combat", " fora de combate")
                    .Replace(" in combat", " em combate")
                    .Replace("used in some indeterminate fashion", "usada de alguma forma indeterminada")
                    .Replace("objects are nearby", "há objetos por perto")
                    .Replace("enclosing something", "envolve algo")
                    .Replace("containing inventory", "contém itens")
                    .Replace("held in hand", "segura na mão")
                    .Replace("implanted", "implantada")
                    .Replace("carried", "carregada")
                    .Replace("existing", "existe")
                    .Replace("worn", "equipada");
                if (pt == trecho) return;
                string novo = s.Substring(0, idx) + pt + s.Substring(fim);
                tb.Clear();
                tb.Append(novo);
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// NavigationBonus.HandleEvent(GetShortDescriptionEvent) monta hardcoded em inglês
    /// ("Chance of becoming lost reduced by 10%.", "Chance of interesting encounters...", "Speed while traveling...").
    /// </summary>
    [HarmonyPatch]
    public static class NavigationBonusDescriptionPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var t = AccessTools.TypeByName("XRL.World.Parts.NavigationBonus");
            var ev = AccessTools.TypeByName("XRL.World.GetShortDescriptionEvent");
            return t == null || ev == null ? null : AccessTools.Method(t, "HandleEvent", new[] { ev });
        }

        public static void Postfix(object E)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || E == null) return;
            try
            {
                var tb = Traverse.Create(E).Field("Postfix").GetValue<XRL.World.Text.TextBuilder>();
                if (tb == null || tb.Length == 0) return;
                string s = tb.ToString();
                if (s.IndexOf("Chance of becoming lost", StringComparison.Ordinal) < 0 &&
                    s.IndexOf("Chance of interesting encounters", StringComparison.Ordinal) < 0 &&
                    s.IndexOf("Chance of encountering ", StringComparison.Ordinal) < 0 &&
                    s.IndexOf("Speed while traveling on the world map", StringComparison.Ordinal) < 0)
                {
                    return;
                }

                string novo = s
                    .Replace("Chance of becoming lost in certain terrain ", "Chance de se perder em certos terrenos ")
                    .Replace("Chance of becoming lost in ", "Chance de se perder em ")
                    .Replace("Chance of becoming lost ", "Chance de se perder ")
                    .Replace("Chance of interesting encounters while traveling through certain terrain on the world map", "Chance de encontros interessantes ao viajar por certos terrenos no mapa-múndi ")
                    .Replace("Chance of interesting encounters while traveling through ", "Chance de encontros interessantes ao viajar por ")
                    .Replace("Chance of interesting encounters while traveling ", "Chance de encontros interessantes ao viajar ")
                    .Replace("Chance of encountering ", "Chance de encontrar ")
                    .Replace(" while traveling through other terrain on the world map ", " ao viajar por outros terrenos no mapa-múndi ")
                    .Replace(" while traveling on the world map ", " ao viajar no mapa-múndi ")
                    .Replace(" on the world map ", " no mapa-múndi ")
                    .Replace("Speed while traveling on the world map in certain terrain ", "Velocidade ao viajar no mapa-múndi em certos terrenos ")
                    .Replace("Speed while traveling on the world map in ", "Velocidade ao viajar no mapa-múndi em ")
                    .Replace("Speed while traveling on the world map ", "Velocidade ao viajar no mapa-múndi ")
                    .Replace(" reduced by ", " reduzida em ")
                    .Replace(" increased by ", " aumentada em ")
                    .Replace("  adjusted by ", " ajustada em ")
                    .Replace(" adjusted by ", " ajustada em ")
                    .Replace("% to ", "% a ")
                    // Nomes de terreno vindos de BaseTerrainSurvivalSkill.GetTerrainName()
                    .Replace("salt marshes", "pântanos salgados")
                    .Replace("marshes", "pântanos")
                    .Replace("desert canyons", "cânions desérticos")
                    .Replace("canyons", "cânions")
                    .Replace("salt dunes", "dunas de sal")
                    .Replace("flower fields", "campos floridos")
                    .Replace("jungles", "selvas")
                    .Replace("hills and mountains", "colinas e montanhas")
                    .Replace("the river", "o rio")
                    .Replace("ruins", "ruínas")
                    .Replace("the Moon Stair", "a Escadaria da Lua")
                    .Replace("the Palladium Reef", "o Recife de Paládio")
                    .Replace("fungal forests", "florestas de fungos");

                novo = PortugueseGrammarHelper.ApplyContractions(novo);
                if (!string.Equals(novo, s, StringComparison.Ordinal))
                {
                    tb.Clear();
                    tb.Append(novo);
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Helpers e patches para nomes de torretas geradas dinamicamente (IntegratedWeaponHosts / TurretTinker)
    /// e para torretas já gravadas em saves antigos com TurretName em inglês (ex.: "low-light laser turret").
    /// </summary>
    internal static class PortugueseTurretHelper
    {
        private static readonly (string En, string Pt)[] NomesFixos = new[]
        {
            ("low-dimensionality eigenturret", "eigentorreta de baixa dimensionalidade"),
            ("blood-gradient vacuum turret", "torreta de vácuo de gradiente sanguíneo"),
            ("miniature chaingun turret", "torreta de metralhadora em miniatura"),
            ("low-light laser turret", "torreta de laser de baixa luz"),
            ("low-vibe spaser turret", "torreta spaser de baixa vibração"),
            ("di-thermo beam turret", "torreta de feixe ditérmico"),
            ("space inverter turret", "torreta de inversor espacial"),
            ("flamethrower turret", "torreta lança-chamas"),
            ("sixgun turret", "torreta de revólver"),
        };

        internal static string TraduzirNomeTorreta(string nome)
        {
            if (string.IsNullOrEmpty(nome)) return nome;
            for (int i = 0; i < NomesFixos.Length; i++)
            {
                if (string.Equals(nome, NomesFixos[i].En, StringComparison.OrdinalIgnoreCase))
                    return NomesFixos[i].Pt;
            }
            if (nome.EndsWith(" turret", StringComparison.OrdinalIgnoreCase) && nome.Length > " turret".Length)
            {
                string arma = nome.Substring(0, nome.Length - " turret".Length).Trim();
                if (arma.IndexOf("torreta", StringComparison.OrdinalIgnoreCase) >= 0) return arma;
                return "torreta de " + arma;
            }
            return nome;
        }

        internal static string TraduzirNomeTorretaEmTexto(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return texto;
            for (int i = 0; i < NomesFixos.Length; i++)
            {
                int idx = texto.IndexOf(NomesFixos[i].En, StringComparison.OrdinalIgnoreCase);
                if (idx >= 0)
                {
                    string pt = NomesFixos[i].Pt;
                    if (char.IsUpper(texto[idx]))
                        pt = char.ToUpper(pt[0]) + pt.Substring(1);
                    return texto.Substring(0, idx) + pt + texto.Substring(idx + NomesFixos[i].En.Length);
                }
            }
            return texto;
        }
    }

    [HarmonyPatch]
    public static class IntegratedWeaponHostsTurretNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var t = AccessTools.TypeByName("XRL.World.Capabilities.IntegratedWeaponHosts");
            return t == null ? null : AccessTools.Method(t, "GetTurretNameFromWeapon", new[] { typeof(GameObject) });
        }

        public static bool Prefix(GameObject weapon, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || weapon == null) return true;
            try
            {
                string tag = weapon.GetTagOrStringProperty("TurretName");
                if (!string.IsNullOrEmpty(tag))
                {
                    __result = PortugueseTurretHelper.TraduzirNomeTorreta(tag);
                    return false;
                }
                string nomeArma = weapon.Render != null ? weapon.Render.DisplayName : null;
                if (string.IsNullOrEmpty(nomeArma)) return true;
                if (nomeArma.IndexOf("torreta", StringComparison.OrdinalIgnoreCase) >= 0)
                {
                    __result = nomeArma;
                    return false;
                }
                __result = "torreta de " + nomeArma;
                return false;
            }
            catch (Exception)
            {
                return true;
            }
        }
    }

    [HarmonyPatch]
    public static class TurretTinkerReferenceNamePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var t = AccessTools.TypeByName("XRL.World.Parts.TurretTinker");
            return t == null ? null : AccessTools.Method(t, "GetTurretReferenceName", Type.EmptyTypes);
        }

        public static void Postfix(ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(__result)) return;
            try
            {
                if (string.Equals(__result, "turret", StringComparison.OrdinalIgnoreCase))
                    __result = "torreta";
                else if (string.Equals(__result, "random turret", StringComparison.OrdinalIgnoreCase))
                    __result = "torreta aleatória";
                else if (string.Equals(__result, "dynamic turret", StringComparison.OrdinalIgnoreCase))
                    __result = "torreta dinâmica";
                else
                    __result = PortugueseTurretHelper.TraduzirNomeTorreta(__result);
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class TurretTinkerCollectStatsPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var t = AccessTools.TypeByName("XRL.World.Parts.TurretTinker");
            var sc = AccessTools.TypeByName("XRL.Templates.StatCollector");
            return t == null || sc == null ? null : AccessTools.Method(t, "CollectStats", new[] { sc });
        }

        public static void Postfix(XRL.Templates.StatCollector stats)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || stats == null) return;
            try
            {
                stats.Set("An", "uma");
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Cookbook.GenerateCookbook() usa o ID interno inglês do líquido (ex.: "cider", "blood", "honey")
    /// em títulos focais ("Guisar com Cider"). Este helper traduz qualquer ID de líquido para o nome PT-BR
    /// definido em Liquids.xml, tanto na geração quanto na exibição de livros já gravados em saves antigos.
    /// </summary>
    internal static class PortugueseCookbookHelper
    {
        private static readonly System.Text.RegularExpressions.Regex RxLiquidIds =
            new System.Text.RegularExpressions.Regex(
                @"\b(acid|algae|asphalt|brainbrine|blood|cider|cloning|convalessence|goo|honey|ink|neutronflux|oil|ooze|proteangunk|putrid|salt|sap|slime|sludge|sunslag|warmstatic|water|wax|wine)\b",
                System.Text.RegularExpressions.RegexOptions.IgnoreCase | System.Text.RegularExpressions.RegexOptions.Compiled);

        internal static string TraduzirLiquidoEmTitulo(string texto)
        {
            if (string.IsNullOrEmpty(texto)) return texto;
            if (!RxLiquidIds.IsMatch(texto)) return texto;
            return RxLiquidIds.Replace(texto, m =>
            {
                try
                {
                    var liq = XRL.World.Parts.LiquidVolume.GetLiquid(m.Value.ToLowerInvariant());
                    if (liq == null) return m.Value;
                    string nome = ConsoleLib.Console.ColorUtility.StripFormatting(liq.GetName(null));
                    if (string.IsNullOrEmpty(nome)) return m.Value;
                    if (char.IsUpper(m.Value[0]))
                    {
#pragma warning disable CS0618 // MakeTitleCase já recebe nosso patch GrammarIsLowerCapWordPatch para PT-BR
                        return XRL.Language.Grammar.MakeTitleCase(nome);
#pragma warning restore CS0618
                    }
                    return nome;
                }
                catch (Exception)
                {
                    return m.Value;
                }
            });
        }
    }

    [HarmonyPatch]
    public static class CookbookGeneratePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var t = AccessTools.TypeByName("XRL.World.Parts.Cookbook");
            return t == null ? null : AccessTools.Method(t, "GenerateCookbook", Type.EmptyTypes);
        }

        public static void Postfix(XRL.World.Parts.Cookbook __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance?.ParentObject?.Render == null) return;
            try
            {
                string dn = __instance.ParentObject.Render.DisplayName;
                if (string.IsNullOrEmpty(dn)) return;
                string novo = PortugueseCookbookHelper.TraduzirLiquidoEmTitulo(dn);
                if (!string.Equals(novo, dn, StringComparison.Ordinal))
                    __instance.ParentObject.Render.DisplayName = novo;
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// Corrige retroativamente descriptionPostfix já serializado em saves antigos de ingredientes culinários
    /// ("Adiciona efeitos de poderosos de plantas..." / "Adiciona efeitos de de artefatos..." -> "Adiciona efeitos ...").
    /// </summary>
    [HarmonyPatch]
    public static class PreparedCookingIngredientDescriptionFixPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var t = AccessTools.TypeByName("XRL.World.Parts.PreparedCookingIngredient");
            var ev = AccessTools.TypeByName("XRL.World.GetShortDescriptionEvent");
            return t == null || ev == null ? null : AccessTools.Method(t, "HandleEvent", new[] { ev });
        }

        private static readonly string[] PrefixosDuplicados = new[]
        {
            "de ", "poderosos ", "simples ", "especiais ", "voláteis ", "incertos ", "dissociativos", "aleatórios"
        };

        public static void Prefix(XRL.World.Parts.PreparedCookingIngredient __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null) return;
            string s = __instance.descriptionPostfix;
            const string pref = "Adiciona efeitos de ";
            if (string.IsNullOrEmpty(s) || !s.StartsWith(pref, StringComparison.Ordinal)) return;
            string resto = s.Substring(pref.Length);
            for (int i = 0; i < PrefixosDuplicados.Length; i++)
            {
                if (resto.StartsWith(PrefixosDuplicados[i], StringComparison.Ordinal))
                {
                    __instance.descriptionPostfix = "Adiciona efeitos " + resto;
                    return;
                }
            }
        }
    }
}
