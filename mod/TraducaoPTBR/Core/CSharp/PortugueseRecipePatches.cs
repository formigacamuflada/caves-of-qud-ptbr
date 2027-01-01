using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using XRL.World;
using XRL.World.Conversations.Parts;
using XRL.World.Skills.Cooking;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Receitas de assinatura (AppleMatz, MushroomCider, ThePorridge...): cada classe devolve o nome fixo em inglês em
    /// GetDisplayName(), sem passar pela tabela de strings. O nome vem da tabela "Receita de Assinatura"
    /// (Base/Strings.Fixas.Manual.xml) e vale na conversa, na fogueira e no diário. A identidade da receita
    /// (GetOriginalName) não muda, então saves que já a conhecem continuam reconhecendo.
    /// </summary>
    [HarmonyPatch]
    public static class SignatureRecipeNamePatch
    {
        internal const string Contexto = "Receita de Assinatura";

        private static readonly string[] Classes =
        {
            "AppleMatz", "BoneBabka", "CloacaSurprise", "CrystalDelight", "GoatAndSweetLeaf",
            "HotandSpiny", "MahLahSoup", "MushroomCider", "ThePorridge", "TongueAndCheek"
        };

        /// Ligado enquanto o jogo escolhe o ícone, que depende de palavras inglesas do nome ("soup", "porridge").
        [ThreadStatic]
        internal static bool ManterIngles;

        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods() =>
            Classes.Select(c => AccessTools.TypeByName("XRL.World.Skills.Cooking." + c))
                .Where(t => t != null)
                .Select(t => (MethodBase)AccessTools.DeclaredMethod(t, "GetDisplayName", Type.EmptyTypes))
                .Where(m => m != null);

        public static void Postfix(ref string __result)
        {
            if (ManterIngles || !PortugueseGrammarHelper.IsPortugueseActive) return;
            if (TabelaDePadroes.TentarSilencioso(Contexto, __result, out string pt)) __result = pt;
        }
    }

    /// <summary>Mantém o ícone próprio das receitas de assinatura (CookingRecipe.GenerateRecipeTile).</summary>
    [HarmonyPatch]
    public static class SignatureRecipeTilePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(CookingRecipe), "GenerateRecipeTile", new[] { typeof(CookingRecipe) });

        public static void Prefix() => SignatureRecipeNamePatch.ManterIngles = true;

        public static void Finalizer() => SignatureRecipeNamePatch.ManterIngles = false;
    }

    /// <summary>
    /// Pedido do prato favorito no Ritual da Água ("Would you share the favorite dish of Kyakukya's villagers?"): vem do
    /// atributo RecipeText de Factions.xml e fica gravado no save com a facção. Traduzido na leitura, vale também para
    /// saves existentes.
    /// </summary>
    [HarmonyPatch]
    public static class WaterRitualRecipeTextPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(typeof(WaterRitualCookingRecipe), "GetSpecificRecipe", Type.EmptyTypes);

        public static void Postfix(WaterRitualCookingRecipe __instance)
        {
            if (string.IsNullOrEmpty(__instance?.Text) || !PortugueseGrammarHelper.IsPortugueseActive) return;
            if (TabelaDePadroes.TentarSilencioso(SignatureRecipeNamePatch.Contexto, __instance.Text.Trim(), out string pt))
                __instance.Text = pt;
        }
    }
}
