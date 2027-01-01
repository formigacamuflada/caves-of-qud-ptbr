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

    /// <summary>
    /// QudSubtypeModule.ChoiceFromSelection monta hardcoded em inglês:
    /// Description = "Choose from " + text.ToLower() + "." (ex.: "Choose from vocações humanoides.").
    /// </summary>
    [HarmonyPatch]
    public static class QudSubtypeSelectionDescriptionPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static System.Reflection.MethodBase TargetMethod()
        {
            var mod = AccessTools.TypeByName("XRL.CharacterBuilds.Qud.QudSubtypeModule");
            var sel = AccessTools.TypeByName("XRL.GenotypeEntry+SubtypeSelection");
            return mod == null || sel == null ? null : AccessTools.Method(mod, "ChoiceFromSelection", new[] { sel });
        }

        public static void Postfix(XRL.UI.Framework.ChoiceWithColorIcon __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __result == null || string.IsNullOrEmpty(__result.Description))
                return;
            const string pref = "Choose from ";
            if (!__result.Description.StartsWith(pref, StringComparison.Ordinal))
                return;

            string resto = __result.Description.Substring(pref.Length);
            TranslatorPortuguese.ResolveGenderAndNumber(null, resto.TrimEnd('.'), out bool fem, out bool plural);
            string art = plural ? (fem ? "as " : "os ") : (fem ? "a " : "o ");
            __result.Description = "Escolha entre " + art + resto;
        }
    }

    /// <summary>
    /// Traduz mensagens hardcoded de pré-requisito anatômico/compatibilidade de mutações na criação de personagem
    /// (GetMutationCompatibilityEvent.Messages: "Must have at least 2 Floating Nearby slots.", "Must have at least one body.", etc.).
    /// </summary>
    [HarmonyPatch]
    public static class QudMutationCompatibilityMessagesPatch
    {
        private static readonly System.Collections.Generic.Dictionary<string, string> Exatas =
            new System.Collections.Generic.Dictionary<string, string>(StringComparer.Ordinal)
            {
                { "Must have at least one body.", "É preciso ter pelo menos um corpo." },
                { "Must have at least one face.", "É preciso ter pelo menos um rosto." },
                { "Must have at least one head.", "É preciso ter pelo menos uma cabeça." },
                { "Must have at least one arm.", "É preciso ter pelo menos um braço." },
                { "Must have at least one pair of feet.", "É preciso ter pelo menos um par de pés." },
                { "Must have at least one hand or foot.", "É preciso ter pelo menos uma mão ou um pé." },
                { "Must have legs or feet.", "É preciso ter pernas ou pés." },
                { "Must have Tail rank 2.", "É preciso ter Cauda no nível 2." },
                { "Must have a Floating Nearby slot.", "É preciso ter um espaço Flutuando por Perto." },
            };

        private static readonly System.Text.RegularExpressions.Regex RxFloatingSlots =
            new System.Text.RegularExpressions.Regex(@"^Must have at least (\d+) Floating Nearby slots\.$", System.Text.RegularExpressions.RegexOptions.Compiled);

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static System.Reflection.MethodBase TargetMethod()
        {
            var t = AccessTools.TypeByName("XRL.CharacterBuilds.Qud.QudMutationsModule+Mutation");
            var ev = AccessTools.TypeByName("XRL.World.GetMutationCompatibilityEvent");
            return t == null || ev == null ? null : AccessTools.Method(t, "Validate", new[] { ev });
        }

        public static void Postfix(object __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null)
                return;
            try
            {
                var msgs = Traverse.Create(__instance).Field("Messages").GetValue<System.Collections.Generic.IList<string>>();
                if (msgs == null || msgs.Count == 0) return;
                for (int i = 0; i < msgs.Count; i++)
                {
                    string s = msgs[i];
                    if (string.IsNullOrEmpty(s)) continue;
                    if (Exatas.TryGetValue(s, out string pt))
                    {
                        msgs[i] = pt;
                        continue;
                    }
                    var m = RxFloatingSlots.Match(s);
                    if (m.Success)
                        msgs[i] = "É preciso ter pelo menos " + m.Groups[1].Value + " espaços Flutuando por Perto.";
                }
            }
            catch (Exception) { }
        }
    }
}
