using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Aplica as contrações obrigatórias (de + o → do, em + a → na, a + o → ao...) em todo texto
    /// que chega ao registro de mensagens e às janelas de aviso. Necessário porque os tokens
    /// (=x.the.name=, =x.a.name=) geram o artigo separado da preposição escrita no texto.
    /// </summary>
    [HarmonyPatch]
    public static class PortugueseMessageContractionPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods()
        {
            var targets = new List<MethodBase>();
            AddTargets(targets, AccessTools.TypeByName("XRL.Messages.MessageQueue"), name => name == "AddPlayerMessage");
            AddTargets(targets, AccessTools.TypeByName("XRL.UI.Popup"), name => name.StartsWith("Show"));
            return targets;
        }

        private static void AddTargets(List<MethodBase> targets, Type type, Func<string, bool> nameFilter)
        {
            if (type == null) return;
            foreach (var m in type.GetMethods(BindingFlags.Public | BindingFlags.Static | BindingFlags.DeclaredOnly))
            {
                if (!nameFilter(m.Name) || m.IsGenericMethodDefinition || m.IsAbstract) continue;
                if (m.GetParameters().Any(p => p.Name == "Message" && p.ParameterType == typeof(string)))
                    targets.Add(m);
            }
        }

        public static void Prefix(ref string Message)
        {
            if (PortugueseGrammarHelper.IsPortugueseActive && !string.IsNullOrEmpty(Message))
            {
                if (Message.IndexOf("{{W|Locations > ", StringComparison.Ordinal) >= 0)
                    Message = Message.Replace("{{W|Locations > ", "{{W|Locais > ");
                if (Message.IndexOf("You are now {{|}} and {{|}}.", StringComparison.Ordinal) >= 0)
                    Message = Message.Replace("\nYou are now {{|}} and {{|}}.", "").Replace("You are now {{|}} and {{|}}.", "");
                if (Message.StartsWith("Membro do seu grupo, ", StringComparison.Ordinal))
                {
                    int idxMorreu = Message.IndexOf(", morreu. ", StringComparison.Ordinal);
                    if (idxMorreu > 0)
                    {
                        string cab = Message.Substring(0, idxMorreu + ", morreu. ".Length);
                        string cauda = Message.Substring(idxMorreu + ", morreu. ".Length);
                        string caudaPt = PortugueseDeathReason.TraduzirTerceiraPessoa(cauda);
                        if (caudaPt != cauda)
                            Message = cab + caudaPt;
                    }
                }
                Message = PortugueseGrammarHelper.ApplyContractions(PortugueseFixedMessages.Traduzir(Message));
            }
        }
    }
}

namespace TraducaoPTBR.Language
{
    /// Títulos de janelas de escolha (Popup.PickOption) que o jogo escreve direto no código, fora da tabela de strings.
    [HarmonyLib.HarmonyPatch]
    public static class PortuguesePopupTitlePatch
    {
        private static readonly System.Collections.Generic.Dictionary<string, string> Titulos =
            new System.Collections.Generic.Dictionary<string, string>
            {
                { "Choose variant", "Escolher variante" },
                { "Species trait rank advancement", "Avanço de nível de traço da espécie" },
                { "select an action", "selecione uma ação" },
            };

        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static System.Collections.Generic.IEnumerable<System.Reflection.MethodBase> TargetMethods()
        {
            var type = HarmonyLib.AccessTools.TypeByName("XRL.UI.Popup");
            if (type == null) yield break;
            foreach (var m in type.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly))
            {
                if (!m.Name.StartsWith("PickOption") || m.IsGenericMethodDefinition) continue;
                bool titulo = false, intro = false;
                foreach (var p in m.GetParameters())
                {
                    if (p.Name == "Title" && p.ParameterType == typeof(string)) titulo = true;
                    if (p.Name == "Intro" && p.ParameterType == typeof(string)) intro = true;
                }
                if (titulo && intro) yield return m;
            }
        }

        // A introdução (texto acima das opções) também é montada no código às vezes ("X's rank remains at 2.\n...");
        // passa pelo motor de mensagens fixas, que a traduz inteira ou linha a linha.
        public static void Prefix(ref string Title, ref string Intro)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive) return;
            if (Title != null && Titulos.TryGetValue(Title, out string pt)) Title = pt;
            if (!string.IsNullOrEmpty(Intro)) Intro = PortugueseGrammarHelper.ApplyContractions(PortugueseFixedMessages.Traduzir(Intro));
        }
    }

    /// Traduz as opções hardcoded do menu de pausa (XRLCore.cs: Set/Restore Checkpoint, Control Mapping, Options,
    /// Game Info, Save and Quit — preservando eventual prefixo de cor "&K" quando desabilitado).
    [HarmonyLib.HarmonyPatch]
    public static class PauseMenuOptionsPatch
    {
        private static readonly System.Collections.Generic.Dictionary<string, string> OpcoesPausa =
            new System.Collections.Generic.Dictionary<string, string>(System.StringComparer.Ordinal)
            {
                { "Set Checkpoint", "Definir Ponto de Controle" },
                { "&KSet Checkpoint", "&KDefinir Ponto de Controle" },
                { "Restore Checkpoint", "Restaurar Ponto de Controle" },
                { "&KRestore Checkpoint", "&KRestaurar Ponto de Controle" },
                { "Control Mapping", "Mapeamento de Controles" },
                { "Options", "Opções" },
                { "Game Info", "Informações da Partida" },
                { "Save and Quit", "Salvar e Sair" },
            };

        private static readonly System.Collections.Generic.Dictionary<string, string> OpcoesAcaoComercio =
            new System.Collections.Generic.Dictionary<string, string>(System.StringComparer.Ordinal)
            {
                { "Look", "Olhar" },
                { "Add to trade", "Adicionar à troca" },
                { "Identify", "Identificar" },
                { "Repair", "Reparar" },
                { "Recharge", "Recarregar" },
                { "Read", "Ler" },
            };

        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static System.Collections.Generic.IEnumerable<System.Reflection.MethodBase> TargetMethods()
        {
            var type = HarmonyLib.AccessTools.TypeByName("XRL.UI.Popup");
            if (type == null) yield break;
            foreach (var m in type.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly))
            {
                if (m.Name != "PickOption" && m.Name != "PickOptionAsync") continue;
                var ps = m.GetParameters();
                if (System.Linq.Enumerable.Any(ps, p => p.Name == "Options" && p.ParameterType == typeof(System.Collections.Generic.IReadOnlyList<string>)))
                    yield return m;
            }
        }

        public static void Prefix(string Title, ref System.Collections.Generic.IReadOnlyList<string> Options)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Options == null || Options.Count == 0)
                return;
            System.Collections.Generic.Dictionary<string, string> mapa = null;
            if (Title == "select an action" || Title == "selecione uma ação")
            {
                mapa = OpcoesAcaoComercio;
            }
            else if (Options.Count >= 4)
            {
                for (int i = 0; i < Options.Count; i++)
                {
                    if (Options[i] == "Control Mapping" || Options[i] == "Save and Quit")
                    {
                        mapa = OpcoesPausa;
                        break;
                    }
                }
            }
            if (mapa == null) return;
            try
            {
                var lista = new string[Options.Count];
                for (int i = 0; i < Options.Count; i++)
                {
                    string item = Options[i];
                    lista[i] = item != null && mapa.TryGetValue(item, out string pt) ? pt : item;
                }
                Options = lista;
            }
            catch (System.Exception) { }
        }
    }
}
