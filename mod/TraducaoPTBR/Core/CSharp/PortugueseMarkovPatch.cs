using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using XRL;
using XRL.Rules;
using XRL.World;
using XRL.World.Parts;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Patches para o sistema de livros procedurais (Markov) em pt-BR:
    /// 1. Carrega LibraryCorpus.pt-BR.json apenas quando pt-BR está ativo (sem afetar o inglês).
    /// 2. Corrige o bug do jogo base em MarkovBook.SetContents que anexa ": Unabridged" após a tradução.
    /// 3. Evita loop infinito em MarkovChain.GenerateSeedFromWord quando uma semente não existe no corpus PT-BR.
    /// 4. Localiza as pistas dinâmicas de LoreGenerator.RuinOfHouseIsnerLore injetadas nos livros de Markov.
    /// </summary>
    [HarmonyPatch]
    public static class MarkovBookEnsureCorpusPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(MarkovBook), "EnsureCorpusLoaded", new[] { typeof(string) });
        }

        public static bool Prefix(string Corpus)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive ||
                !string.Equals(Corpus, "LibraryCorpus.json", StringComparison.OrdinalIgnoreCase))
            {
                return true;
            }

            try
            {
                if (MarkovBook.CorpusData.ContainsKey(Corpus))
                    return false;

                string ptPath = DataManager.FilePathFromBasePreferModFile("LibraryCorpus.pt-BR.json");
                if (string.IsNullOrEmpty(ptPath) || !File.Exists(ptPath))
                    return true;

                MarkovChainData data = MarkovChainData.LoadFromFile("LibraryCorpus.pt-BR.json");
                if (data == null || data.Chain == null || data.Chain.Count == 0)
                    return true;

                MarkovBook.CorpusData[Corpus] = data;
                MarkovBook.PostprocessLoadedCorpus(data);
                return false;
            }
            catch (Exception ex)
            {
                MetricsManager.LogException("TraducaoPTBR:EnsureCorpusLoaded:" + Corpus, ex);
                return true;
            }
        }
    }

    [HarmonyPatch]
    public static class MarkovBookUnabridgedFixPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(MarkovBook), "SetContents", new[] { typeof(int), typeof(string) });
        }

        public static void Postfix(MarkovBook __instance)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || __instance == null || string.IsNullOrEmpty(__instance.Title))
                return;

            const string bugSuffix = ": Unabridged";
            if (__instance.Title.EndsWith(bugSuffix, StringComparison.Ordinal))
            {
                __instance.Title = __instance.Title.Substring(0, __instance.Title.Length - bugSuffix.Length);
                if (__instance.ParentObject?.Render != null)
                    __instance.ParentObject.Render.DisplayName = __instance.Title;
            }
        }
    }

    [HarmonyPatch]
    public static class MarkovGenerateSeedFromWordSafePatch
    {
        private static readonly Dictionary<string, string[]> EnglishSeedFallback = new Dictionary<string, string[]>(StringComparer.OrdinalIgnoreCase)
        {
            { "The", new[] { "O", "A", "Os", "As" } },
            { "A", new[] { "Um", "Uma" } },
            { "An", new[] { "Um", "Uma" } },
            { "On", new[] { "Sobre", "Em", "No", "Na" } },
            { "Of", new[] { "De", "Do", "Da" } },
            { "In", new[] { "Em", "No", "Na" } }
        };

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(MarkovChain), "GenerateSeedFromWord", new[] { typeof(MarkovChainData), typeof(string) });
        }

        public static bool Prefix(MarkovChainData Data, string word, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive || Data == null || Data.Chain == null || Data.Chain.Count == 0)
                return true;

            string[] keys = Data.Chain.Keys.ToArray();
            int len = keys.Length;

            if (string.IsNullOrEmpty(word) || word == "0")
            {
                __result = keys[Stat.Random(0, len - 1)];
                return false;
            }

            string searchWord = word;
            if (EnglishSeedFallback.TryGetValue(word, out var mapped) && mapped.Length > 0)
            {
                searchWord = mapped[Stat.Random(0, mapped.Length - 1)];
            }

            string prefix = searchWord + " ";
            int start = Stat.Random(0, len - 1);

            // Busca exata limitada a 1 volta completa (sem loop infinito)
            for (int i = 0; i < len; i++)
            {
                string k = keys[(start + i) % len];
                if (k.StartsWith(prefix, StringComparison.Ordinal))
                {
                    __result = k;
                    return false;
                }
            }

            // Fallback case-insensitive
            for (int i = 0; i < len; i++)
            {
                string k = keys[(start + i) % len];
                if (k.StartsWith(prefix, StringComparison.OrdinalIgnoreCase))
                {
                    __result = k;
                    return false;
                }
            }

            // Fallback seguro para OpeningWords ou chave aleatória
            if (Data.OpeningWords != null && Data.OpeningWords.Count > 0)
            {
                __result = Data.OpeningWords[Stat.Random(0, Data.OpeningWords.Count - 1)];
            }
            else
            {
                __result = keys[start];
            }
            return false;
        }
    }

    [HarmonyPatch]
    public static class LoreGeneratorIsnerPortuguesePatch
    {
        private static readonly (string Nome, int X, int Y)[] Marcos =
        {
            ("Joppa", 11, 22),
            ("a Rocha Vermelha", 11, 20),
            ("o Portão do Pedrisco", 22, 14),
            ("a Palafita dos Seis Dias", 5, 2),
            ("Golgotha", 23, 9),
            ("Bethesda Susa", 25, 3),
            ("Kyakukya", 27, 20),
            ("Omonporch", 53, 4),
            ("a Terra Franca de Yd", 67, 17)
        };

        private static readonly (string Nome, int X, int Y)[] MarcosAlt =
        {
            ("as ruínas de Joppa", 11, 22),
            ("a Rocha Vermelha", 11, 20),
            ("o Portão do Pedrisco", 22, 14),
            ("a Palafita dos Seis Dias", 5, 2),
            ("Golgotha", 23, 9),
            ("Bethesda Susa", 25, 3),
            ("Kyakukya", 27, 20),
            ("Omonporch", 53, 4),
            ("a Terra Franca de Yd", 67, 17)
        };

        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod()
        {
            return AccessTools.Method(typeof(LoreGenerator), "RuinOfHouseIsnerLore", new[] { typeof(int), typeof(int) });
        }

        public static bool Prefix(int X, int Y, ref string __result)
        {
            if (!PortugueseGrammarHelper.IsPortugueseActive)
                return true;

            bool alt = The.Game != null && The.Game.AlternateStart;
            var lista = alt ? MarcosAlt : Marcos;
            var marco = lista[Stat.Random(0, lista.Length - 1)];

            int dx = X - marco.X;
            int dy = Y - marco.Y;
            string dirX = (dx < 0) ? "a oeste" : "a leste";
            string dirY = (dy < 0) ? "ao norte" : "ao sul";
            dx = Math.Abs(dx);
            dy = Math.Abs(dy);

            int dist;
            string dir;
            if (Stat.Random(0, 1) == 0)
            {
                dist = dx;
                dir = dirX;
            }
            else
            {
                dist = dy;
                dir = dirY;
            }

            // Conectores de 2 palavras muito frequentes em português para engatar na cadeia de Markov
            string[] conectores = { "sobre a ", "para a ", "com a ", "em sua " };
            string conector = conectores[Stat.Random(0, conectores.Length - 1)];

            string[] objetos =
            {
                "{Ruína da Casa Isner, ",
                "{pistola obra-prima Ruína da Casa Isner, ",
                "{arca contendo a Ruína da Casa Isner, ",
                "{caixa guardando a Ruína da Casa Isner, ",
                "{famoso revólver Ruína da Casa Isner, ",
                "{esconderijo da Ruína da Casa Isner, ",
                "{pistola obra-prima perdida, "
            };
            string objeto = objetos[Stat.Random(0, objetos.Length - 1)];

            string deMarco = PreposicaoDe(marco.Nome);
            string unidade = (dist == 1) ? "parasanga" : "parasangas";

            int r = Stat.Random(0, 60);
            string fim;
            if (r < 10)
            {
                fim = (dist == 0)
                    ? $"que dizem estar guardada a menos de uma parasanga {dir} {deMarco}.}}"
                    : $"que dizem estar guardada a cerca de {dist} {unidade} {dir} {deMarco}.}}";
            }
            else if (r < 20)
            {
                fim = (dist == 0)
                    ? $"segundo rumores escondida a menos de uma parasanga {dir} {deMarco}.}}"
                    : $"segundo rumores escondida a {dist} {unidade} {dir} {deMarco}.}}";
            }
            else if (r < 30)
            {
                fim = (dist == 0)
                    ? $"localizada a menos de uma parasanga {dir} {deMarco}, segundo conta a história.}}"
                    : $"localizada a {dist} {unidade} {dir} {deMarco}, segundo conta a história.}}";
            }
            else if (r < 40)
            {
                fim = (dist == 0)
                    ? $"localizada perto {deMarco}, a menos de uma parasanga {dir}.}}"
                    : $"localizada perto {deMarco}, a umas {dist} {unidade} {dir}.}}";
            }
            else if (r >= 50)
            {
                fim = (dist == 0)
                    ? $"onde a guardei a menos de uma parasanga {dir} {deMarco}.}}"
                    : $"onde a guardei a {dist} {unidade} {dir} {deMarco}.}}";
            }
            else
            {
                fim = (dist == 0)
                    ? $"que escondi {dir} {deMarco}, a menos de uma parasanga.}}"
                    : $"que escondi {dir} {deMarco}, a cerca de {dist} {unidade}.}}";
            }

            __result = conector + objeto + fim;
            return false;
        }

        private static string PreposicaoDe(string nome)
        {
            if (nome.StartsWith("os ", StringComparison.Ordinal)) return "dos " + nome.Substring(3);
            if (nome.StartsWith("as ", StringComparison.Ordinal)) return "das " + nome.Substring(3);
            if (nome.StartsWith("o ", StringComparison.Ordinal)) return "do " + nome.Substring(2);
            if (nome.StartsWith("a ", StringComparison.Ordinal)) return "da " + nome.Substring(2);
            return "de " + nome;
        }
    }
}
