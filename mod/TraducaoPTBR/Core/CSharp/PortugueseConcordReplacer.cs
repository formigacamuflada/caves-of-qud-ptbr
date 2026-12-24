using System;
using XRL.World;
using XRL.World.Text.Delegates;
using XRL.World.Text.Attributes;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Token de concordância de gênero para os textos traduzidos:
    ///   =x.gen:o:a:e=          → "o" (masculino), "a" (feminino), "e" (neutro: elu/ile)
    ///   =x.gen:o:a:e:os:as=    → com formas de plural (padrão: acrescenta "s")
    /// Ex.: "=subject.The.name= está ferid=subject.gen:o:a:e=." → ferido / ferida / feride.
    /// O gênero vem do provedor de pronomes do jogo (ver PortugueseGender.Classify e GLOSSARIO.md, seção 6).
    /// </summary>
    [HasVariableReplacer(Lang = "pt-BR")]
    public static class PortugueseConcordReplacer
    {
        [VariableReplacer(new string[] { "gen", "genero" })]
        public static string Genero(VariableContext Context, GameObject Object)
        {
            var formas = new string[Context.Parameters.Count];
            for (int i = 0; i < formas.Length; i++) formas[i] = Context.Parameters[i];
            return Escolher(formas, Object);
        }

        /// Escolhe a forma (o, a, e, os, as...) pelo gênero do objeto. Sem objeto: masculino.
        internal static string Escolher(string[] formas, GameObject Object)
        {
            int n = formas.Length;
            string m = n > 0 ? formas[0] : "o";
            string f = n > 1 ? formas[1] : "a";
            string neu = n > 2 ? formas[2] : "e";
            string pm = n > 3 ? formas[3] : m + "s";
            string pf = n > 4 ? formas[4] : f + "s";
            string pn = n > 5 ? formas[5] : PortugueseGender.ParaPluralNeutro(neu, pm);
            string ilo = n > 6 ? formas[6] : PortugueseGender.ParaI(neu);
            if (Object == null) return m;
            GeneroPT g;
            try { g = PortugueseGender.Classify(Object); }
            catch (Exception) { g = GeneroPT.Masculino; }
            return PortugueseGender.Pick(g, m, f, neu, neu, ilo, pm, pf, pn);
        }
    }
}
