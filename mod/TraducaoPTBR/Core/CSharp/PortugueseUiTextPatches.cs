using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Textos de interface montados no código, fora da tabela de strings e que não são mensagens do registro:
    /// - barra da mira de arma à distância (PickTargetWindow.currentText: "Space-select | lock (F1) | Fire Missile Weapon",
    ///   modos de tiro "Sure Fire", "Ultra Fire"...);
    /// - linhas da descrição ao olhar uma criatura do grupo (Brain: "Engagement style: aggressive", "Fighting X").
    /// Trocas de trechos fixos; nomes dos modos conforme o GLOSSARIO.md (perícias de Arco e Fuzil).
    /// </summary>
    public static class PortugueseUiText
    {
        public static readonly KeyValuePair<string, string>[] Mira =
        {
            new KeyValuePair<string, string>("}}-select | unlock (", "}}-selecionar | destravar ("),
            new KeyValuePair<string, string>("}}-select | lock (", "}}-selecionar | travar ("),
            new KeyValuePair<string, string>("Fire Missile Weapon", "Disparar Arma à Distância"),
            new KeyValuePair<string, string>(" - Suppressive Fire", " - Fogo de Supressão"),
            new KeyValuePair<string, string>(" - Flattening Fire", " - Fogo Arrasador"),
            new KeyValuePair<string, string>(" - Wounding Fire", " - Fogo Dilacerante"),
            new KeyValuePair<string, string>(" - Disorienting Fire", " - Fogo Desorientador"),
            new KeyValuePair<string, string>(" - Sure Fire", " - Tiro Certeiro"),
            new KeyValuePair<string, string>(" - Beacon Fire", " - Fogo Sinalizador"),
            new KeyValuePair<string, string>(" - Ultra Fire", " - Ultrafogo"),
            new KeyValuePair<string, string>("(not marked)", "(sem marca)"),
        };

        public static readonly KeyValuePair<string, string>[] Descricao =
        {
            new KeyValuePair<string, string>("Engagement style: {{g|defensive}}", "Estilo de combate: {{g|defensivo}}"),
            new KeyValuePair<string, string>("Engagement style: {{r|aggressive}}", "Estilo de combate: {{r|agressivo}}"),
            new KeyValuePair<string, string>("Base demeanor: {{r|aggressive}}", "Temperamento: {{r|agressivo}}"),
            new KeyValuePair<string, string>("Base demeanor: {{g|docile}}", "Temperamento: {{g|dócil}}"),
            new KeyValuePair<string, string>("\nFighting {{r|", "\nLutando contra {{r|"),
        };

        public static string Trocar(string s, KeyValuePair<string, string>[] tabela)
        {
            if (string.IsNullOrEmpty(s)) return s;
            foreach (var kv in tabela)
                if (s.IndexOf(kv.Key, StringComparison.Ordinal) >= 0) s = s.Replace(kv.Key, kv.Value);
            return s;
        }
    }

    [HarmonyPatch]
    public static class PickTargetWindowTextPatch
    {
        private static FieldInfo Campo;
        private static string UltimoIn, UltimoOut;

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var t = AccessTools.TypeByName("Qud.UI.PickTargetWindow");
            Campo = t == null ? null : AccessTools.Field(t, "currentText");
            return t == null ? null : AccessTools.Method(t, "Update");
        }

        public static void Prefix()
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Campo == null) return;
            try
            {
                string s = Campo.GetValue(null) as string;
                if (s == null || s == UltimoOut) return;
                if (s != UltimoIn)
                {
                    UltimoIn = s;
                    UltimoOut = PortugueseUiText.Trocar(s, PortugueseUiText.Mira);
                }
                if (UltimoOut != s) Campo.SetValue(null, UltimoOut);
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class BrainDescriptionPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            var brain = AccessTools.TypeByName("XRL.World.Parts.Brain");
            var ev = AccessTools.TypeByName("XRL.World.GetShortDescriptionEvent");
            return brain == null || ev == null ? null : AccessTools.Method(brain, "HandleEvent", new[] { ev });
        }

        public static void Postfix(object E)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || E == null) return;
            try
            {
                var tb = Traverse.Create(E).Field("Postfix").GetValue<XRL.World.Text.TextBuilder>();
                if (tb == null || tb.Length == 0) return;
                string s = tb.ToString();
                string n = PortugueseUiText.Trocar(s, PortugueseUiText.Descricao);
                if (n == s) return;
                tb.Remove(0, tb.Length);
                tb.Append(n);
            }
            catch (Exception) { }
        }
    }
}

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Títulos fixos do layout das telas (texto gravado no próprio componente UITextSkin, fora do código e da tabela:
    /// "SECONDARY ATTRIBUTES", "RESISTANCES" na ficha). Prefixo em UITextSkin.Apply: se o texto inteiro (ou o miolo
    /// de uma cor) estiver na tabela "Rótulo de Tela" (Base/Strings.Efeitos.xml), troca antes de desenhar.
    /// Também traduz cabeçalhos de categoria de inventário/comércio/baú ("[-] Food", "[-] {{K|Missile Weapons}}")
    /// consultando o contexto "Physics (Inventory) Category" da tabela de strings.
    /// Só textos exatos: frases montadas continuam com seus próprios motores.
    /// </summary>
    [HarmonyPatch]
    public static class PortugueseScreenLabelPatch
    {
        internal static readonly TabelaDePadroes Tabela = new TabelaDePadroes("Rótulo de Tela") { RegistraLinhas = false };

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(AccessTools.TypeByName("XRL.UI.UITextSkin"), "Apply");

        private static AccessTools.FieldRef<XRL.UI.UITextSkin, string> _formatado;
        private static AccessTools.FieldRef<XRL.UI.UITextSkin, string> Formatado =>
            _formatado ?? (_formatado = AccessTools.FieldRefAccess<XRL.UI.UITextSkin, string>("formattedText"));

        private static bool TentarTraduzirCategoria(string t, out string pt)
        {
            pt = null;
            if (t.Length < 6) return false;
            if (!t.StartsWith("[-] ", StringComparison.Ordinal) && !t.StartsWith("[+] ", StringComparison.Ordinal))
                return false;

            string prefixo = t.Substring(0, 4);
            string resto = t.Substring(4);
            string corAbre = null;
            string cat = resto;

            if (resto.Length > 6 && resto.StartsWith("{{", StringComparison.Ordinal) && resto.EndsWith("}}", StringComparison.Ordinal))
            {
                int bar = resto.IndexOf('|');
                if (bar > 2 && bar < resto.Length - 2 && resto.IndexOf("{{", bar, StringComparison.Ordinal) < 0)
                {
                    corAbre = resto.Substring(0, bar + 1);
                    cat = resto.Substring(bar + 1, resto.Length - bar - 3);
                }
            }

            if (string.IsNullOrEmpty(cat)) return false;
            if (!TabelaDePadroes.TentarSilencioso("Physics (Inventory) Category", cat, out string tr) || tr == cat)
                return false;

            pt = corAbre != null ? prefixo + corAbre + tr + "}}" : prefixo + tr;
            return true;
        }

        public static void Prefix(XRL.UI.UITextSkin __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null) return;
            try
            {
                string t = __instance.text;
                if (string.IsNullOrEmpty(t) || t.Length > 60 || t.IndexOf('\n') >= 0) return;
                if ((Tabela.TentarTraduzir(t, null, out string pt) || TentarTraduzirCategoria(t, out pt)) && pt != t)
                {
                    __instance.text = pt;
                    Formatado(__instance) = null;
                }
            }
            catch (Exception) { }
        }
    }
}

namespace TraducaoPTBR.Language
{
    /// Rótulo da escolha de direção (PickDirection.ShowPicker("Talk"), "Open", "Shove"...): fixo no código; usa a
    /// tabela "Rótulo de Tela".
    [HarmonyPatch]
    public static class PortuguesePickDirectionLabelPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(AccessTools.TypeByName("XRL.UI.PickDirection"), "ShowPicker", new[] { typeof(string) });

        public static void Prefix(ref string Label)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || string.IsNullOrEmpty(Label)) return;
            if (PortugueseScreenLabelPatch.Tabela.TentarTraduzir(Label, null, out string pt)) Label = pt;
        }
    }

    /// Botões inferiores fixos do prefab da tela de Mods ("[Esc] Back", "[r] Save and Reload", "[u] Undo").
    [HarmonyPatch]
    public static class ModManagerBottomButtonsPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(AccessTools.TypeByName("Qud.UI.ModManagerUI"), "Show");

        private static string TraduzirBotao(string t)
        {
            if (string.IsNullOrEmpty(t)) return t;
            t = t.Replace("Save and Reload", "Salvar e Recarregar");
            t = t.Replace("|Back}}", "|Voltar}}");
            t = t.Replace("] Back", "] Voltar");
            t = t.Replace("|Undo}}", "|Desfazer}}");
            t = t.Replace("] Undo", "] Desfazer");
            return t;
        }

        public static void Postfix(object __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null) return;
            try
            {
                var ms1 = Traverse.Create(__instance).Field("ms1").GetValue();
                if (ms1 == null) return;
                var opts = Traverse.Create(ms1).Field("bottomContextOptions").GetValue<List<Qud.UI.QudMenuItem>>();
                if (opts == null) return;
                for (int i = 0; i < opts.Count; i++)
                {
                    var item = opts[i];
                    string novo = TraduzirBotao(item.text);
                    if (novo != item.text)
                    {
                        item.text = novo;
                        opts[i] = item;
                    }
                }
            }
            catch (Exception) { }
        }
    }

    [HarmonyPatch]
    public static class ModManagerBackButtonTextPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(AccessTools.TypeByName("Qud.UI.ModManagerUI"), "SetBackButtonText", new[] { typeof(string) });

        public static void Prefix(ref string text)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            if (text == "Back") text = "Voltar";
        }
    }

    /// <summary>
    /// Traduz o rótulo/dica acima dos botões da barra de filtros de categoria no inventário, comércio, baú,
    /// diário e artefataria (Qud.UI.FilterBarCategoryButton.SetCategory), mantendo o ID interno em inglês
    /// em this.category para não quebrar ícones nem filtros.
    /// </summary>
    [HarmonyPatch]
    public static class FilterBarCategoryTooltipPatch
    {
        private static readonly Dictionary<string, string> Extras = new Dictionary<string, string>(StringComparer.Ordinal)
        {
            { "Natural Missile Weapons", "Armas Naturais à Distância" },
            { "Locations", "Locais" },
            { "Gossip and Lore", "Boatos e Folclore" },
            { "Sultan Histories", "Histórias de Sultões" },
            { "Village Histories", "Histórias de Vilas" },
            { "Chronology", "Cronologia" },
            { "General Notes", "Anotações Gerais" },
            { "Recipes", "Receitas" },
            { "CommonMods", "Modificações Comuns" },
            { "WeaponMods", "Modificações de Arma" },
            { "BladeMods", "Modificações de Lâmina" },
            { "LongBladeMods", "Modificações de Lâmina Longa" },
            { "CudgelMods", "Modificações de Clava" },
            { "AxeMods", "Modificações de Machado" },
            { "ThrownWeaponMods", "Modificações de Arma de Arremesso" },
            { "GrenadeMods", "Modificações de Granada" },
            { "MissileWeaponMods", "Modificações de Arma à Distância" },
            { "BowMods", "Modificações de Arco" },
            { "FirearmMods", "Modificações de Arma de Fogo" },
            { "RifleMods", "Modificações de Fuzil" },
            { "PistolMods", "Modificações de Pistola" },
            { "BeamWeaponMods", "Modificações de Arma de Feixe" },
            { "MagazineMods", "Modificações de Carregador" },
            { "BodyMods", "Modificações de Armadura Corporal" },
            { "CloakMods", "Modificações de Capa" },
            { "MaskMods", "Modificações de Máscara" },
            { "BootMods", "Modificações de Botas" },
            { "GauntletMods", "Modificações de Manoplas" },
            { "HeadwearMods", "Modificações de Cabeça" },
            { "HelmetMods", "Modificações de Elmo" },
            { "EyewearMods", "Modificações de Visor" },
            { "ShieldMods", "Modificações de Escudo" },
            { "GloveMods", "Modificações de Luvas" },
            { "BracerMods", "Modificações de Braçais" },
            { "WingsMods", "Modificações de Asas" },
            { "ExoskeletonMods", "Modificações de Exoesqueleto" },
            { "EnergyCellMods", "Modificações de Célula de Energia" },
            { "ElectronicsMods", "Modificações de Eletrônicos" },
        };

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(AccessTools.TypeByName("Qud.UI.FilterBarCategoryButton"), "SetCategory", new[] { typeof(string), typeof(string) });

        public static void Prefix(string category, ref string tooltip)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            string chave = string.IsNullOrEmpty(tooltip) ? category : tooltip;
            if (string.IsNullOrEmpty(chave)) return;
            try
            {
                if (TabelaDePadroes.TentarSilencioso("Physics (Inventory) Category", chave, out string pt) && !string.IsNullOrEmpty(pt) && pt != chave)
                {
                    tooltip = pt;
                    return;
                }
                if (Extras.TryGetValue(chave, out string ex))
                {
                    tooltip = ex;
                    return;
                }
                if (PortugueseScreenLabelPatch.Tabela.TentarTraduzir(chave, null, out string rot) && !string.IsNullOrEmpty(rot) && rot != chave)
                {
                    tooltip = rot;
                }
            }
            catch (Exception) { }
        }
    }
}
