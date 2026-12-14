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
                }
            }
            catch (Exception) { }
        }
    }

    /// <summary>
    /// PitMaterial.PaintPit sobrescreve em código hardcoded DisplayName="craggy ledge", OverrideIArticle="a"
    /// e Description._Short="Ground material splinters and opens onto a void.".
    /// Traduzimos após PaintPit para "saliência escarpada" (F).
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
                    go.SetStringProperty("OverrideIArticle", "uma");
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
}
