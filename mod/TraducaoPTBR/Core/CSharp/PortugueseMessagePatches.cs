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
            AddTargets(targets, AccessTools.TypeByName("XRL.UI.Popup"), name => name.StartsWith("Show") || name.StartsWith("AskString") || name.StartsWith("AskNumber"));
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
                { "You swell with the inspiration to name an item.", "Você sente uma onda de inspiração para batizar um item." },
                { "Rename yourself", "Renomear a si mesmo" },
                { "Rename your companion", "Renomear companheiro" },
                { "Sort by", "Ordenar por" },
                { "Options", "Opções" },
                { "Open", "Abrir" },
            };

        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static System.Collections.Generic.IEnumerable<System.Reflection.MethodBase> TargetMethods()
        {
            var type = HarmonyLib.AccessTools.TypeByName("XRL.UI.Popup");
            if (type == null) yield break;
            foreach (var m in type.GetMethods(System.Reflection.BindingFlags.Public | System.Reflection.BindingFlags.Static | System.Reflection.BindingFlags.DeclaredOnly))
            {
                if (!m.Name.StartsWith("PickOption") && m.Name != "ShowColorPicker") continue;
                if (m.IsGenericMethodDefinition) continue;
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
            if (!string.IsNullOrEmpty(Title))
                Title = Titulos.TryGetValue(Title, out string pt) ? pt : PortugueseGrammarHelper.ApplyContractions(PortugueseFixedMessages.Traduzir(Title));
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

        // GameObject.HandleEvent ("Instruct X to follow at what distance?"): só nesta lista, por serem palavras comuns.
        private static readonly System.Collections.Generic.Dictionary<string, string> OpcoesDistancia =
            new System.Collections.Generic.Dictionary<string, string>(System.StringComparer.Ordinal)
            {
                { "close", "perto" },
                { "medium", "média" },
                { "far", "longe" },
            };

        // Modos de tiro (MissileWeapon) e destinos (XRLCore, CmdMoveUp).
        private static readonly System.Collections.Generic.Dictionary<string, string> OpcoesFixas =
            new System.Collections.Generic.Dictionary<string, string>(System.StringComparer.Ordinal)
            {
                { "mark target", "marcar alvo" },
                { "Flattening Fire", "Fogo Arrasador" },
                { "Suppressive Fire", "Fogo de Supressão" },
                { "Disorienting Fire", "Fogo Desorientador" },
                { "Wounding Fire", "Fogo Dilacerante" },
                { "Beacon Fire", "Fogo Sinalizador" },
                { "Sure Fire", "Tiro Certeiro" },
                { "Ultra Fire", "Ultrafogo" },
                { "world map", "mapa-múndi" },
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
            else if (Options.Count == 3 && Options[0] == "close" && Options[1] == "medium" && Options[2] == "far")
            {
                mapa = OpcoesDistancia;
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

            try
            {
                string[] lista = null;
                bool isItemNamingList = Title == "You swell with the inspiration to name an item."
                    || Title == "Você sente uma onda de inspiração para batizar um item.";

                for (int i = 0; i < Options.Count; i++)
                {
                    string item = Options[i];
                    if (string.IsNullOrEmpty(item)) continue;
                    string pt = null;

                    if (mapa != null && mapa.TryGetValue(item, out string mapped))
                    {
                        pt = mapped;
                    }
                    else if (i == 0 && item == "none" && (Title == "Select your maker's mark." || Title == "Selecione sua marca de artífice."))
                    {
                        pt = "nenhuma";
                    }
                    else if (isItemNamingList && item == "nothing")
                    {
                        pt = "nada";
                    }
                    else
                    {
                        pt = TraduzirOpcaoHardcoded(item);
                    }

                    if (pt != null && pt != item)
                    {
                        if (lista == null)
                        {
                            lista = new string[Options.Count];
                            for (int j = 0; j < Options.Count; j++) lista[j] = Options[j];
                        }
                        lista[i] = pt;
                    }
                }

                if (lista != null)
                    Options = lista;
            }
            catch (System.Exception) { }
        }

        private static string TraduzirOpcaoHardcoded(string item)
        {
            if (OpcoesFixas.TryGetValue(item, out string fixa)) return fixa;

            // Bed.AttemptSleep: "Until " + hora do dia (já traduzida).
            if (item.StartsWith("Until ", System.StringComparison.Ordinal))
            {
                string hora = item.Substring("Until ".Length);
                if (hora.StartsWith("Os ", System.StringComparison.Ordinal) || hora.StartsWith("As ", System.StringComparison.Ordinal))
                    return "Até " + char.ToLowerInvariant(hora[0]) + hora.Substring(1);
                TranslatorPortuguese.ResolveGenderAndNumber(null, hora, out bool fem, out bool _);
                return "Até " + (fem ? "a " : "o ") + hora;
            }

            if (item == "Enter a name.") return "Digitar um nome.";
            if (item == "Choose a random name from your own culture.") return "Escolher um nome aleatório da sua própria cultura.";

            if (item.StartsWith("Enter a name for ", System.StringComparison.Ordinal) && item.EndsWith(".", System.StringComparison.Ordinal))
            {
                string alvo = item.Substring("Enter a name for ".Length, item.Length - "Enter a name for ".Length - 1);
                return PortugueseGrammarHelper.ApplyContractions("Digitar um nome para " + alvo + ".");
            }

            if (item.StartsWith("Name ", System.StringComparison.Ordinal) &&
                item.EndsWith(" qualities.", System.StringComparison.Ordinal) &&
                item.IndexOf(" based on ", System.StringComparison.Ordinal) > 0)
            {
                return "Dar um nome com base em suas qualidades.";
            }

            const string prefCultura = "Choose a random name from ";
            if (item.StartsWith(prefCultura, System.StringComparison.Ordinal))
            {
                string resto = item.Substring(prefCultura.Length);
                if (resto.EndsWith("'s culture.", System.StringComparison.Ordinal))
                {
                    string dono = resto.Substring(0, resto.Length - "'s culture.".Length);
                    return PortugueseGrammarHelper.ApplyContractions("Escolher um nome aleatório da cultura de " + dono + ".");
                }
                if (resto.EndsWith("' culture.", System.StringComparison.Ordinal))
                {
                    string dono = resto.Substring(0, resto.Length - "' culture.".Length);
                    return PortugueseGrammarHelper.ApplyContractions("Escolher um nome aleatório da cultura de " + dono + ".");
                }
            }

            if (item.IndexOf("[toggled ", System.StringComparison.Ordinal) >= 0 ||
                item.IndexOf("[allowed]", System.StringComparison.Ordinal) >= 0 ||
                item.IndexOf("[forbidden]", System.StringComparison.Ordinal) >= 0)
            {
                return item
                    .Replace("{{y|[toggled off]}}", "{{y|[desligada]}}")
                    .Replace("{{g|[toggled on]}}", "{{g|[ligada]}}")
                    .Replace("{{Y|[allowed]}}", "{{Y|[permitida]}}")
                    .Replace("{{K|[forbidden]}}", "{{K|[proibida]}}");
            }

            return null;
        }
    }
}
