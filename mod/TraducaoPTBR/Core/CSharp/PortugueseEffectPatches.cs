using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using HarmonyLib;
using XRL;
using XRL.World;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Nomes de efeito escritos fixos no código ("{{G|defensive stance}}", "{{C|stunned}}", "stuck in a web"...):
    /// ~95 efeitos definem o DisplayName ou o GetDescription() sem passar pela tabela de strings.
    /// Postfix em Effect.GetDescription/GetStateDescription e em TODAS as sobrescritas desses métodos nas classes de
    /// efeito: o texto passa pela tabela "Efeito" (Base/Strings.Efeitos.xml), com o mesmo formato das mensagens
    /// fixas (* → {1}; {g:o:a:e} concorda com quem sofre o efeito). Texto já em português não casa com nada e passa.
    /// </summary>
    [HarmonyPatch]
    public static class PortugueseEffectDescriptionPatch
    {
        public const string Contexto = "Efeito";
        internal static readonly TabelaDePadroes Tabela = new TabelaDePadroes(Contexto) { Pista = TabelaDePadroes.PistaCurta };

        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods()
        {
            var nomes = new[] { "GetDescription", "GetStateDescription" };
            var tipos = new List<Type> { typeof(Effect) };
            tipos.AddRange(typeof(Effect).Assembly.GetTypes().Where(t => t.IsSubclassOf(typeof(Effect)) && !t.IsAbstract && !t.ContainsGenericParameters));
            foreach (var t in tipos)
            {
                foreach (var nome in nomes)
                {
                    MethodInfo m = t.GetMethod(nome, BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly, null, Type.EmptyTypes, null);
                    if (m != null && m.ReturnType == typeof(string) && m.GetMethodBody() != null) yield return m;
                }
            }
        }

        public static void Postfix(Effect __instance, ref string __result)
        {
            if (string.IsNullOrEmpty(__result) || !PortugueseGrammarHelper.IsPortugueseActive) return;
            __result = Tabela.Traduzir(__result, __instance?.Object);
            // Textos vindos de dados com concordância (ex.: líquido "molhad{g:o:a:e}") mesmo sem entrada na tabela.
            if (__result.IndexOf("{g:", StringComparison.Ordinal) >= 0)
                __result = TabelaDePadroes.Genero(__result, __instance?.Object).Trim();
        }
    }

    /// <summary>
    /// Textos que sobem do personagem no mapa ("*stunned*", "*critical hit*", "*block (+2 AV)"): também fixos no código.
    /// Mesma tabela de padrões, contexto "Texto Flutuante" (Base/Strings.Efeitos.xml). A versão do GameObject sabe de
    /// quem sai o texto (concordância {g:o:a:e}); a da célula não.
    /// </summary>
    [HarmonyPatch]
    public static class PortugueseParticleTextObjectPatch
    {
        public const string Contexto = "Texto Flutuante";
        internal static readonly TabelaDePadroes Tabela = new TabelaDePadroes(Contexto) { Pista = TabelaDePadroes.PistaCurta };

        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods() =>
            typeof(GameObject).GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                .Where(m => m.Name == "ParticleText" && m.GetParameters().Length > 0 && m.GetParameters()[0].ParameterType == typeof(string));

        public static void Prefix(GameObject __instance, ref string Text)
        {
            if (!Util.Candidato(Text)) return;
            Text = Util.Traduzir(Text, __instance);
        }

        internal static class Util
        {
            /// Só textos com letras (descarta blocos/partículas de 1-2 caracteres e números).
            public static bool Candidato(string t)
            {
                if (string.IsNullOrEmpty(t) || t.Length < 4 || !PortugueseGrammarHelper.IsPortugueseActive) return false;
                for (int i = 0; i < t.Length; i++) if (char.IsLetter(t[i]) && t[i] < 128) return true;
                return false;
            }

            /// Tira os asteriscos de enfeite ("*stunned*", "*block (+2 AV)"), procura na tabela "Texto Flutuante" e,
            /// se não houver, na de efeitos (os adjetivos são os mesmos); devolve os asteriscos.
            public static string Traduzir(string texto, GameObject dono)
            {
                string pre = "", suf = "", miolo = texto;
                if (miolo.Length > 1 && miolo[0] == '*') { pre = "*"; miolo = miolo.Substring(1); }
                if (miolo.Length > 1 && miolo[miolo.Length - 1] == '*') { suf = "*"; miolo = miolo.Substring(0, miolo.Length - 1); }
                if (Tabela.TentarTraduzir(miolo, dono, out string r)
                    || PortugueseEffectDescriptionPatch.Tabela.TentarTraduzir(miolo, dono, out r))
                    return pre + r + suf;
                Tabela.RegistrarAusente(texto);
                return texto;
            }
        }
    }

    [HarmonyPatch]
    public static class PortugueseParticleTextCellPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.OkMany(TargetMethods);

        public static IEnumerable<MethodBase> TargetMethods() =>
            typeof(Cell).GetMethods(BindingFlags.Instance | BindingFlags.Public | BindingFlags.DeclaredOnly)
                .Where(m => m.Name == "ParticleText" && m.GetParameters().Length > 0 && m.GetParameters()[0].ParameterType == typeof(string));

        public static void Prefix(ref string Text)
        {
            if (!PortugueseParticleTextObjectPatch.Util.Candidato(Text)) return;
            Text = PortugueseParticleTextObjectPatch.Util.Traduzir(Text, null);
        }
    }
}
