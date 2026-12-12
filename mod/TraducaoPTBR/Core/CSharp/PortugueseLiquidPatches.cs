using System;
using System.Collections.Generic;
using HarmonyLib;
using XRL.World.Parts;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Nomes de líquidos misturados (Etapa 3). O jogo põe os adjetivos dos líquidos secundários ANTES do nome do
    /// principal ("salty water", "bloody brackish water"). Em português: "água salgada", "água salobra ensanguentada".
    /// - Token =liquid.name=: a ordem vem da tabela ("Liquid Volume - Get compound name", traduzida com o nome antes);
    ///   aqui só se resolve a concordância {g:o:a:e} pelo gênero do líquido principal.
    /// - LiquidVolume.GetLiquidName (montado no código): refeito em pt-BR, nome + adjetivos, com concordância.
    /// Gênero de cada líquido pelo nome em português (GLOSSARIO.md seção 7).
    /// </summary>
    public static class PortugueseLiquids
    {
        private static readonly Dictionary<string, GeneroPT> Generos = new Dictionary<string, GeneroPT>(StringComparer.OrdinalIgnoreCase)
        {
            { "water", GeneroPT.Feminino }, { "algae", GeneroPT.PluralFeminino }, { "sap", GeneroPT.Feminino },
            { "slime", GeneroPT.Feminino }, { "goo", GeneroPT.Feminino }, { "lava", GeneroPT.Feminino },
            { "proteangunk", GeneroPT.Feminino }, { "putrid", GeneroPT.Feminino }, { "putrescence", GeneroPT.Feminino },
            { "brainbrine", GeneroPT.Feminino }, { "cloning", GeneroPT.Feminino }, { "cloningdraught", GeneroPT.Feminino },
            { "convalessence", GeneroPT.Feminino }, { "ink", GeneroPT.Feminino }, { "sunslag", GeneroPT.Feminino },
            { "wax", GeneroPT.Feminino }, { "warmstatic", GeneroPT.Feminino }, { "sludge", GeneroPT.Feminino },
            { "cider", GeneroPT.Feminino },
        };

        public static GeneroPT GeneroDe(string liquidId) =>
            liquidId != null && Generos.TryGetValue(liquidId, out var g) ? g : GeneroPT.Masculino;

        public static string Concordar(string texto, LiquidVolume lv)
        {
            if (string.IsNullOrEmpty(texto) || texto.IndexOf("{g:", StringComparison.Ordinal) < 0) return texto;
            string primario = null;
            try { if (lv != null) { if (lv.Primary == null) lv.RecalculatePrimary(); primario = lv.Primary; } } catch (Exception) { }
            return TabelaDePadroes.GeneroPorTipo(texto, GeneroDe(primario));
        }
    }

    [HarmonyPatch]
    public static class PortugueseLiquidNameReplacerPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static System.Reflection.MethodBase TargetMethod() =>
            AccessTools.Method(typeof(XRL.World.Text.Delegates.LiquidReplacers), "LiquidName",
                new[] { typeof(XRL.World.Text.Delegates.VariableContext), typeof(LiquidVolume) });

        public static void Postfix(XRL.World.Text.Delegates.VariableContext Context, LiquidVolume LV)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Context?.Value == null) return;
            string v = Context.Value.ToString();
            if (v.IndexOf("{g:", StringComparison.Ordinal) < 0) return;
            string r = PortugueseLiquids.Concordar(v, LV);
            Context.Value.Length = 0;
            Context.Value.Append(r);
        }
    }

    [HarmonyPatch(typeof(LiquidVolume), nameof(LiquidVolume.GetLiquidName))]
    public static class PortugueseGetLiquidNamePatch
    {
        public static bool Prefix(LiquidVolume __instance, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null) return true;
            try
            {
                var comp = __instance.ComponentLiquids;
                if (comp == null || comp.Count <= 1) return true;
                if (__instance.Primary == null) __instance.RecalculatePrimary();
                string prim = __instance.Primary;
                if (prim == null) return true;
                var partes = new List<string> { LiquidVolume.Liquids[prim].GetName(__instance) };
                var ordem = __instance.GetSortedComponentLiquidKeys();
                if (ordem != null)
                    foreach (string id in ordem)
                        if (id != prim)
                        {
                            string adj = LiquidVolume.Liquids[id].GetAdjective(__instance);
                            if (!string.IsNullOrEmpty(adj)) partes.Add(adj);
                        }
                __result = PortugueseLiquids.Concordar(string.Join(" ", partes), __instance);
                return false;
            }
            catch (Exception) { return true; }
        }
    }
}
