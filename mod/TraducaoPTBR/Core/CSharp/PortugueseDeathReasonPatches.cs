using System;
using System.Reflection;
using System.Text.RegularExpressions;
using HarmonyLib;
using XRL;
using XRL.World;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Motivo da morte do jogador ("You were bitten to death by a matron weeater."): montado em
    /// Physics.cs com pedaços fixos em inglês e mostrado por CheckpointingSystem.ShowDeathMessage.
    /// A frase é desmontada aqui (sujeito / "acidentalmente" / categoria / dano refletido / preposição + matador) e a
    /// categoria ("bitten to death") vem da tabela "Motivo da Morte" (Base/Strings.Efeitos.xml), com {g:o:a:e}
    /// concordando com o jogador. Frases inteiras fixas ("Your mind winked out of existence.") também vão na tabela.
    /// </summary>
    public static class PortugueseDeathReason
    {
        public const string Contexto = "Motivo da Morte";
        internal static readonly TabelaDePadroes Tabela = new TabelaDePadroes(Contexto) { Pista = TabelaDePadroes.PistaCurta };

        private static readonly Regex Frase = new Regex(
            @"^(?<suj>You convinced yourself (?:your|you) |Your metabolism |Your vital essence was |You were |You )" +
            @"(?<acid>accidentally )?(?<cat>.+?)(?<refl> via reflected damage)?" +
            @"(?: (?<prep>by colliding with|because of|by|from) (?<quem>.+?))?\.?$",
            RegexOptions.Singleline | RegexOptions.Compiled);

        public static string Traduzir(string msg)
        {
            if (string.IsNullOrEmpty(msg) || !PortugueseGrammarHelper.IsPortugueseActive) return msg;
            try
            {
                GameObject eu = The.Player;
                if (Tabela.TentarTraduzir(msg, eu, out string inteira)) return inteira;
                Match m = Frase.Match(msg.Trim());
                if (!m.Success || !Tabela.TentarTraduzir(m.Groups["cat"].Value, eu, out string cat))
                {
                    Tabela.RegistrarAusente(msg);
                    return msg;
                }
                string suj = m.Groups["suj"].Value;
                bool morreu = cat.StartsWith("morreu", StringComparison.Ordinal) || cat.StartsWith("sangrou", StringComparison.Ordinal);
                string inicio;
                if (suj.StartsWith("You convinced", StringComparison.Ordinal)) inicio = "Você se convenceu de que " + (morreu ? "" : "foi ");
                else if (suj == "Your metabolism ") inicio = "Seu metabolismo ";
                else if (suj == "Your vital essence was ") inicio = "Sua essência vital foi ";
                else if (suj == "You were ") inicio = "Você foi ";
                else inicio = "Você ";
                string r = inicio + (m.Groups["acid"].Success ? "acidentalmente " : "") + cat;
                if (m.Groups["refl"].Success) r += " por dano refletido";
                if (m.Groups["prep"].Success)
                {
                    string prep;
                    switch (m.Groups["prep"].Value)
                    {
                        case "by colliding with": prep = "ao colidir com"; break;
                        case "because of": prep = "por causa de"; break;
                        default: prep = "por"; break;
                    }
                    r += " " + prep + " " + m.Groups["quem"].Value;
                }
                return PortugueseGrammarHelper.ApplyContractions(r + ".");
            }
            catch (Exception ex)
            {
                MetricsManager.LogException("TraducaoPTBR Motivo da Morte", ex);
                return msg;
            }
        }
        private static readonly Regex FraseTerceiraPessoa = new Regex(
            @"^(?<pron>He|She|They|It|Elu|Ilu|Ile|Ilo|Ele|Ela|Elus|Eles|Elas)\s+(?<aux>was |were )?" +
            @"(?<acid>accidentally )?(?<cat>.+?)(?<refl> via reflected damage)?" +
            @"(?: (?<prep>by colliding with|because of|by|from) (?<quem>.+?))?\.?$",
            RegexOptions.Singleline | RegexOptions.Compiled);

        private static string TraduzirPronome3a(string pron, out GeneroPT g)
        {
            switch (pron)
            {
                case "She": case "Ela": g = GeneroPT.Feminino; return "Ela";
                case "He": case "Ele": g = GeneroPT.Masculino; return "Ele";
                case "They": case "Elu": g = GeneroPT.Neutro; return "Elu";
                case "Ilu": g = GeneroPT.Neutro; return "Ilu";
                case "Ile": g = GeneroPT.NeutroIle; return "Ile";
                case "Ilo": g = GeneroPT.NeutroIlo; return "Ilo";
                case "Elus": g = GeneroPT.PluralNeutro; return "Elus";
                case "Eles": g = GeneroPT.PluralMasculino; return "Eles";
                case "Elas": g = GeneroPT.PluralFeminino; return "Elas";
                default: g = GeneroPT.Masculino; return "Ele";
            }
        }

        public static string TraduzirTerceiraPessoa(string msg)
        {
            if (string.IsNullOrEmpty(msg) || !PortugueseGrammarHelper.IsPortugueseActive) return msg;
            try
            {
                Match m = FraseTerceiraPessoa.Match(msg.Trim());
                if (!m.Success) return msg;
                string pronPt = TraduzirPronome3a(m.Groups["pron"].Value, out GeneroPT g);
                string catRaw = m.Groups["cat"].Value;
                string cat;
                if (TabelaDePadroes.TentarSilencioso(Contexto, catRaw, out string bruto))
                    cat = TabelaDePadroes.GeneroPorTipo(bruto, g);
                else if (!Tabela.TentarTraduzir(catRaw, null, out cat))
                    return msg;
                bool plural = PortugueseGender.IsPlural(g);
                bool temAux = m.Groups["aux"].Success;
                bool morreu = cat.StartsWith("morreu", StringComparison.Ordinal) || cat.StartsWith("sangrou", StringComparison.Ordinal);
                string inicio = pronPt + " " + (temAux && !morreu ? (plural ? "foram " : "foi ") : "");
                string r = inicio + (m.Groups["acid"].Success ? "acidentalmente " : "") + cat;
                if (m.Groups["refl"].Success) r += " por dano refletido";
                if (m.Groups["prep"].Success)
                {
                    string prep;
                    switch (m.Groups["prep"].Value)
                    {
                        case "by colliding with": prep = "ao colidir com"; break;
                        case "because of": prep = "por causa de"; break;
                        default: prep = "por"; break;
                    }
                    string quem = m.Groups["quem"].Value;
                    if (quem == "you") quem = "você";
                    r += " " + prep + " " + quem;
                }
                return PortugueseGrammarHelper.ApplyContractions(r + ".");
            }
            catch (Exception) { return msg; }
        }
    }

    [HarmonyPatch]
    public static class PortugueseDeathMessagePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() =>
            AccessTools.Method(AccessTools.TypeByName("XRL.CheckpointingSystem"), "ShowDeathMessage",
                new[] { typeof(string), typeof(string), typeof(bool) });

        public static void Prefix(ref string message)
        {
            message = PortugueseDeathReason.Traduzir(message);
        }
    }
}

namespace TraducaoPTBR.Language
{
    /// Lápide e resumo do jogo: XRLCore.ConstructScore lê Game.DeathReason direto (sem passar pela janela de morte).
    [HarmonyLib.HarmonyPatch]
    public static class PortugueseDeathReasonScorePatch
    {
        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static System.Collections.Generic.IEnumerable<System.Reflection.MethodBase> TargetMethods()
        {
            var t = HarmonyLib.AccessTools.TypeByName("XRL.Core.XRLCore");
            if (t == null) yield break;
            foreach (var m in t.GetMethods(System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.DeclaredOnly))
                if (m.Name == "ConstructScore") yield return m;
        }

        public static void Prefix()
        {
            try
            {
                var g = XRL.The.Game;
                if (g == null || string.IsNullOrEmpty(g.DeathReason) || g.DeathReason == "<nodeath>") return;
                g.DeathReason = PortugueseDeathReason.Traduzir(g.DeathReason);
            }
            catch (System.Exception) { }
        }
    }
}
