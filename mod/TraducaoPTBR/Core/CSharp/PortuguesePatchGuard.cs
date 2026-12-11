using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Proteção dos patches que localizam o alvo por reflexão (TargetMethod/TargetMethods).
    /// O jogo aplica todos os patches do mod com um único Harmony.PatchAll: se UM patch lança exceção (método não
    /// encontrado, ambíguo...), todos os seguintes deixam de ser aplicados — em 2026-12-11 isso desligou a conjugação
    /// de verbos ("se banhas", "acertas"). Cada patch declara `Prepare() => PortuguesePatchGuard.Ok(TargetMethod)`:
    /// se o alvo falhar, só ele é pulado e o motivo vai para o Player.log.
    /// </summary>
    public static class PortuguesePatchGuard
    {
        public static bool Ok(Func<MethodBase> alvo)
        {
            try
            {
                if (alvo() != null) return true;
                Registrar(alvo, "alvo não encontrado");
            }
            catch (Exception ex)
            {
                Registrar(alvo, (ex.InnerException ?? ex).Message);
            }
            return false;
        }

        public static bool OkMany(Func<IEnumerable<MethodBase>> alvos)
        {
            try
            {
                if (alvos()?.Any(m => m != null) == true) return true;
                Registrar(alvos, "nenhum alvo encontrado");
            }
            catch (Exception ex)
            {
                Registrar(alvos, (ex.InnerException ?? ex).Message);
            }
            return false;
        }

        private static void Registrar(Delegate d, string motivo)
        {
            string quem = d?.Method?.DeclaringType?.Name ?? "?";
            MetricsManager.LogError("TraducaoPTBR: patch " + quem + " ignorado — " + motivo);
        }
    }
}
