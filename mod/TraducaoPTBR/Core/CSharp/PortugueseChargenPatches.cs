using System;
using HarmonyLib;
using XRL;
using XRL.Language;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Nomes da criação de personagem que o jogo guarda como texto comum, fora do alcance dos XMLs de idioma:
    /// - vocações que os genótipos do DLC Diaspora redeclaram (&lt;subtypes&gt; com ícone próprio). Sem DisplayName, o jogo
    ///   preenche o nome com o identificador inglês ("Apostle"); com DisplayName, é um nome próprio do genótipo
    ///   ("Prophet" no Arbusto, "Wallflower" na Flor...);
    /// - títulos de grupos de vocação ("Humanoid Callings") e nomes de classe ("Plant Callings", "Animal Callings").
    /// NÃO declare &lt;subtypes&gt; no DLC_Diaspora/Genotypes.xml para traduzi-los: o arquivo de idioma é lido como dado e
    /// cria blocos de vocação duplicados, sem ícone (vocações de planta repetidas com quadrados brancos, vocações
    /// humanoides na tela principal). Aqui só se troca o texto depois da carga.
    /// Tabela: DLC_Diaspora/Strings.DiasporaChargen.xml, contextos abaixo.
    /// </summary>
    public static class PortugueseChargenNames
    {
        public const string CtxOverride = "Chargen Subtype Override";        // ID "Genótipo:Vocação" (nome próprio do genótipo)
        public const string CtxSelecao = "Chargen Subtype Selection Title";  // ID = título inglês
        public const string CtxClasse = "Chargen Subtype Class";             // ID = nome inglês da classe

        public static bool Buscar(string contexto, string id, out string pt)
        {
            pt = null;
            if (string.IsNullOrEmpty(id)) return false;
            // Lookup silencioso (evita "String table miss" quando Aplicar() roda uma segunda vez já traduzido)
            return TabelaDePadroes.TentarSilencioso(contexto, id, out pt) && !string.IsNullOrEmpty(pt) && pt != id;
        }

        /// Idempotente: roda depois da carga de genótipos e de vocações (a ordem entre as duas não é garantida).
        public static void Aplicar()
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            try
            {
                foreach (SubtypeClass c in SubtypeFactory.Classes)
                {
                    if (c != null && Buscar(CtxClasse, c.DisplayName, out string pt))
                        c.DisplayName = pt;
                }
                foreach (GenotypeEntry g in GenotypeFactory.Genotypes)
                {
                    if (g?.Subtypes == null) continue;
                    foreach (var sel in g.Subtypes)
                    {
                        if (!string.IsNullOrEmpty(sel.Title) && Buscar(CtxSelecao, sel.Title, out string t))
                            sel.Title = t;
                        if (sel.Overrides == null || sel.Overrides.Count == 0) continue;
                        SubtypeClass cls = null;
                        try { cls = sel.Class; } catch (Exception) { }
                        foreach (SubtypeEntry o in sel.Overrides)
                        {
                            if (o == null) continue;
                            if (string.IsNullOrEmpty(o.BaseDisplayName) || o.BaseDisplayName == o.Name)
                            {
                                // sem nome próprio: usar o nome (já traduzido) da vocação base
                                SubtypeEntry baseEntry = cls?.GetSubtype(o.Name);
                                if (baseEntry != null && !string.IsNullOrEmpty(baseEntry.BaseDisplayName))
                                    o.BaseDisplayName = baseEntry.BaseDisplayName;
                            }
                            else if (Buscar(CtxOverride, g.Name + ":" + o.Name, out string pt))
                            {
                                o.BaseDisplayName = pt;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MetricsManager.LogException("TraducaoPTBR ChargenNames", ex);
            }
        }
    }

    [HarmonyPatch(typeof(GenotypeFactory), nameof(GenotypeFactory.Load))]
    public static class GenotypeNamesPatch
    {
        public static void Postfix() => PortugueseChargenNames.Aplicar();
    }

    [HarmonyPatch(typeof(SubtypeFactory), nameof(SubtypeFactory.Load))]
    public static class SubtypeClassNamesPatch
    {
        public static void Postfix() => PortugueseChargenNames.Aplicar();
    }
}
