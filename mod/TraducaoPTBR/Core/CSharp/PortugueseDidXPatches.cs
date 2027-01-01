using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using HarmonyLib;
using XRL;
using XRL.Language;
using XRL.World;
using XRL.World.Text;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Mensagens montadas pelo código do jogo a partir de um verbo em inglês
    /// (Messaging.XDidY / XDidYToZ / WDidXToYWithZ, chamadas por DidX, DidXToY, XDidYToZ...).
    /// Ex.: XDidYToZ(jogador, "pet", mascote) → "You pet NaN-N/A." / DidX("die", EndMark: "!") → "O snapjaw morre!".
    ///
    /// A tradução fica na tabela de strings, contexto "DidX" (Base/Strings.DidX.xml). A chave (ID) é a frase
    /// inglesa SEM o sujeito, com [obj] / [iobj] no lugar dos objetos (ou [obj's] / [iobj's] quando possessivos):
    ///   ID="pet [obj]"            → "=verb:acaricia= [obj]"
    ///   ID="are destroyed"        → "=verb:é= destruíd=subject.gen:o:a:e="
    ///   ID="transfer [obj] to [iobj]" → "=verb:transfere= [obj] para [iobj]"
    /// O valor é o predicado em português (verbo na 3ª pessoa do singular, como nos demais textos); o motor põe o
    /// sujeito na frente ("Você", "O snapjaw", "Seu revólver", "O braço do snapjaw") e a pontuação final.
    /// Use [subj] no valor para pôr o sujeito em outra posição. Tokens disponíveis: subject (quem age),
    /// object ([obj]), indireto ([iobj]). Um "*" na chave casa qualquer trecho, reaproveitado no valor como {1}, {2}...
    ///
    /// Sem tradução, a mensagem sai como no original (inglês) e, com a opção de registrar strings ausentes ligada,
    /// a chave aparece no Player.log como "String table miss ... Context="DidX" ID="..."".
    /// </summary>
    public static class PortugueseDidX
    {
        public const string Contexto = "DidX";

        private static readonly MethodInfo ContextStrings =
            AccessTools.Method(AccessTools.TypeByName("XRL.Language.StringsLoader"), "ContextStrings");

        private static readonly MethodInfo HandleMessage = AccessTools.Method(
            AccessTools.TypeByName("XRL.World.Capabilities.Messaging"), "HandleMessage",
            new[] { typeof(GameObject), typeof(string), typeof(char), typeof(bool), typeof(bool), typeof(GameObject), typeof(GameObject), typeof(string), typeof(string) });

        private static object PadroesFonte;
        private static int PadroesQtd = -1;
        private static List<KeyValuePair<Regex, string>> Padroes;
        private static readonly HashSet<string> Registradas = new HashSet<string>();
        private static readonly Regex Espacos = new Regex(@"\s+");

        private static IDictionary<string, string> Tabela()
        {
            try { return ContextStrings?.Invoke(null, new object[] { Contexto }) as IDictionary<string, string>; }
            catch (Exception) { return null; }
        }

        /// Busca na tabela de strings de um contexto (null = sem contexto) sem registrar "miss" no Player.log.
        public static bool BuscarSemLog(string contexto, string id, out string valor)
        {
            valor = null;
            if (string.IsNullOrEmpty(id)) return false;
            try
            {
                var t = ContextStrings?.Invoke(null, new object[] { contexto }) as IDictionary<string, string>;
                return t != null && t.TryGetValue(id, out valor) && !string.IsNullOrEmpty(valor);
            }
            catch (Exception) { return false; }
        }

        public static bool Ativo => PortugueseGrammarHelper.IsPortugueseActive && ContextStrings != null && HandleMessage != null;

        public static string Chave(string verb, string prep, GameObject obj, bool objPoss, string iprep, GameObject iobj, bool iobjPoss, string extra)
        {
            var sb = new StringBuilder();
            Juntar(sb, verb);
            Juntar(sb, prep);
            if (obj != null) Juntar(sb, objPoss ? "[obj's]" : "[obj]");
            Juntar(sb, iprep);
            if (iobj != null) Juntar(sb, iobjPoss ? "[iobj's]" : "[iobj]");
            if (!string.IsNullOrEmpty(extra))
            {
                string e = extra.Trim();
                if (e.StartsWith(",") || e.StartsWith(";") || e.StartsWith(".")) sb.Append(e);
                else Juntar(sb, e);
            }
            return Espacos.Replace(sb.ToString(), " ").Trim();
        }

        private static void Juntar(StringBuilder sb, string s)
        {
            if (string.IsNullOrEmpty(s) || s.Trim().Length == 0) return;
            if (sb.Length > 0) sb.Append(' ');
            sb.Append(s.Trim());
        }

        public static bool Traduzir(string chave, out string pt)
        {
            pt = null;
            var tabela = Tabela();
            if (tabela == null) return false;
            if (tabela.TryGetValue(chave, out pt) && !string.IsNullOrEmpty(pt)) return true;
            // padrões com "*"
            if (!ReferenceEquals(PadroesFonte, tabela) || PadroesQtd != tabela.Count)
            {
                Padroes = new List<KeyValuePair<Regex, string>>();
                foreach (var kv in tabela)
                {
                    if (kv.Key.IndexOf('*') < 0) continue;
                    string re = "^" + Regex.Escape(kv.Key).Replace(@"\*", "(.+?)") + "$";
                    Padroes.Add(new KeyValuePair<Regex, string>(new Regex(re, RegexOptions.Singleline), kv.Value));
                }
                // o padrão com mais texto fixo vence ("feel a concussive blast around *" antes de "feel a concussive blast *")
                Padroes.Sort((a, b) => Fixo(b.Key).CompareTo(Fixo(a.Key)));
                PadroesFonte = tabela;
                PadroesQtd = tabela.Count;
            }
            foreach (var p in Padroes)
            {
                Match m = p.Key.Match(chave);
                if (!m.Success) continue;
                string v = p.Value;
                for (int i = 1; i < m.Groups.Count; i++) v = v.Replace("{" + i + "}", m.Groups[i].Value);
                pt = v;
                return true;
            }
            pt = null;
            return false;
        }

        private static int Fixo(Regex r) => r.ToString().Replace("(.+?)", "").Length;

        public static void RegistrarAusente(string chave)
        {
            if (!Strings.DebugMisses || chave == null || !Registradas.Add(chave)) return;
            MetricsManager.LogError("String table miss - Lang pt-BR - Context=\"" + Contexto + "\" ID=\"" + chave.Replace("\"", "&quot;") + "\"");
        }

        private static bool EhJogador(GameObject o)
        {
            try { return o != null && o.IsPlayer(); } catch (Exception) { return false; }
        }

        private static string Possessivo(GameObject item, bool maiuscula)
        {
            TranslatorPortuguese.ResolveGenderAndNumber(item, null, out bool fem, out bool plural);
            string p = fem ? (plural ? "suas" : "sua") : (plural ? "seus" : "seu");
            string nome = item.GetDisplayName(Short: true, WithoutTitles: true);
            return (maiuscula ? PortugueseGender.Capitalize(p) : p) + " " + nome;
        }

        /// Frase de um objeto ([obj]/[iobj]). alias: nome do argumento no ReplaceBuilder; donoAlias: alias do dono.
        private static string FraseObjeto(GameObject obj, GameObject actor, GameObject dono, bool indefinido, string alias, string donoAlias, ref GameObject donoUsado)
        {
            if (obj == null) return "";
            if (actor != null && obj == actor) return "a =subject.itself=";
            if (EhJogador(obj)) return "você";
            if (dono != null && !obj.HasProperName)
            {
                if (EhJogador(dono) || dono == actor) return Possessivo(obj, false);
                donoUsado = dono;
                return "=" + alias + ".t= de =" + donoAlias + ".t=";
            }
            return indefinido ? "=" + alias + ".an=" : "=" + alias + ".t=";
        }

        /// Monta a mensagem final (ainda com tokens) e processa os tokens.
        public static string Montar(string pt, GameObject actor, GameObject subjDono, string direcao, bool direcaoTarde, bool indefSujeito,
            GameObject obj, GameObject objDono, bool indefObj, GameObject iobj, GameObject iobjDono, bool indefIObj, string endMark)
        {
            // sujeito
            string sujeito;
            GameObject donoSujeito = null;
            if (EhJogador(actor))
            {
                sujeito = "=subject.T=";
                direcao = null;
            }
            else
            {
                GameObject dono = subjDono ?? actor?.Holder;
                if (dono != null && !actor.HasProperName && (subjDono == null || string.IsNullOrEmpty(direcao) || direcaoTarde))
                {
                    if (EhJogador(dono)) { sujeito = Possessivo(actor, true); direcao = null; }
                    else { sujeito = "=subject.T= de =dono.t="; donoSujeito = dono; }
                }
                else sujeito = indefSujeito ? "=subject.An=" : "=subject.T=";
                if (!string.IsNullOrEmpty(direcao) && !direcaoTarde) sujeito += " " + direcao;
            }

            GameObject donoObj = null, donoIObj = null;
            string fObj = FraseObjeto(obj, actor, objDono, indefObj, "object", "objdono", ref donoObj);
            string fIObj = FraseObjeto(iobj, actor, iobjDono, indefIObj, "indireto", "indiretodono", ref donoIObj);

            string texto = pt.Contains("[subj]") ? pt.Replace("[subj]", sujeito) : sujeito + " " + pt;
            texto = texto.Replace("[obj's]", fObj).Replace("[obj]", fObj).Replace("[iobj's]", fIObj).Replace("[iobj]", fIObj);
            if (!string.IsNullOrEmpty(direcao) && direcaoTarde) texto += " " + direcao;
            texto = texto.TrimEnd() + (endMark ?? ".");

            ReplaceBuilder rb = texto.StartReplace().SetSubject(actor);
            if (obj != null) rb.SetObject(obj, Silent: true);
            if (iobj != null) rb.SetArgument("indireto", iobj, Silent: true);
            if (donoSujeito != null) rb.SetArgument("dono", donoSujeito, Silent: true);
            if (donoObj != null) rb.SetArgument("objdono", donoObj, Silent: true);
            if (donoIObj != null) rb.SetArgument("indiretodono", donoIObj, Silent: true);
            string r;
            bool prevForce = PortugueseVerbs.ForcePortuguese;
            PortugueseVerbs.ForcePortuguese = true;
            try { r = rb.ToString(); }
            finally { PortugueseVerbs.ForcePortuguese = prevForce; }
            // maiúscula inicial (o sujeito pode vir depois de uma cor ou ser "seu ...")
            return MaiusculaInicial(r);
        }

        /// Põe em maiúscula a primeira letra visível (pula marcação de cor "{{x|" e "&x").
        public static string MaiusculaInicial(string s)
        {
            if (string.IsNullOrEmpty(s)) return s;
            int i = 0;
            while (i < s.Length)
            {
                if (s[i] == '{' && i + 1 < s.Length && s[i + 1] == '{')
                {
                    int bar = s.IndexOf('|', i);
                    if (bar < 0) return s;
                    i = bar + 1;
                    continue;
                }
                if ((s[i] == '&' || s[i] == '^') && i + 1 < s.Length) { i += 2; continue; }
                if (char.IsLetter(s[i]))
                {
                    if (char.IsUpper(s[i])) return s;
                    return s.Substring(0, i) + char.ToUpperInvariant(s[i]) + s.Substring(i + 1);
                }
                i++;
            }
            return s;
        }

        public static void Emitir(GameObject source, string msg, char cor, bool fromDialog, bool usePopup, GameObject bom, GameObject ruim)
        {
            HandleMessage.Invoke(null, new object[] { source, msg, cor, fromDialog, usePopup, bom, ruim, null, null });
        }

        public static bool Visivel(GameObject o)
        {
            try { return o != null && o.IsVisible(); } catch (Exception) { return false; }
        }

        public static string Direcao(GameObject alvo)
        {
            try { return The.Player?.DescribeDirectionToward(alvo); } catch (Exception) { return null; }
        }
    }

    /// Messaging.XDidY (DidX): sujeito + verbo [+ extra].
    [HarmonyPatch]
    public static class XDidYPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() => AccessTools.Method(AccessTools.TypeByName("XRL.World.Capabilities.Messaging"), "XDidY");

        public static bool Prefix(GameObject Actor, string Verb, string Extra, string EndMark, string SubjectOverride, string Color,
            GameObject ColorAsGoodFor, GameObject ColorAsBadFor, bool UseFullNames, bool IndefiniteSubject, GameObject SubjectPossessedBy,
            GameObject Source, bool DescribeSubjectDirection, bool DescribeSubjectDirectionLate, bool AlwaysVisible, bool FromDialog,
            bool UsePopup, GameObject UseVisibilityOf, string ExpectMessage)
        {
            if (!PortugueseDidX.Ativo || ExpectMessage != null || SubjectOverride != null || Actor == null || string.IsNullOrEmpty(Verb))
                return true;
            try
            {
                string chave = PortugueseDidX.Chave(Verb, null, null, false, null, null, false, Extra);
                if (!PortugueseDidX.Traduzir(chave, out string pt)) { PortugueseDidX.RegistrarAusente(chave); return true; }

                if (!UsePopup && FromDialog && (SubjectPossessedBy?.IsPlayer() ?? Actor.IsHeldByPlayer())) UsePopup = true;
                bool jogador = Actor.IsPlayer();
                if (!jogador && !AlwaysVisible && !PortugueseDidX.Visivel(UseVisibilityOf ?? Source ?? Actor)) return false;
                string dir = (!jogador && (DescribeSubjectDirection || DescribeSubjectDirectionLate))
                    ? PortugueseDidX.Direcao(SubjectPossessedBy ?? Source ?? Actor) : null;

                string msg = PortugueseDidX.Montar(pt, Actor, SubjectPossessedBy, dir, DescribeSubjectDirectionLate, IndefiniteSubject,
                    null, null, false, null, null, false, EndMark);
                bool temCor = !string.IsNullOrEmpty(Color);
                if (temCor) msg = "{{" + Color + "|" + msg + "}}";
                PortugueseDidX.Emitir(Source ?? Actor ?? The.Player, msg, ' ', FromDialog, UsePopup,
                    temCor ? null : ColorAsGoodFor, temCor ? null : ColorAsBadFor);
                return false;
            }
            catch (Exception ex)
            {
                MetricsManager.LogException("TraducaoPTBR XDidY", ex);
                return true;
            }
        }
    }

    /// Messaging.XDidYToZ (DidXToY, XDidYToZ): sujeito + verbo [+ preposição] + objeto [+ extra].
    [HarmonyPatch]
    public static class XDidYToZPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() => AccessTools.Method(AccessTools.TypeByName("XRL.World.Capabilities.Messaging"), "XDidYToZ");

        public static bool Prefix(GameObject Actor, string Verb, string Preposition, GameObject Object, string Extra, string EndMark,
            string SubjectOverride, string Color, GameObject ColorAsGoodFor, GameObject ColorAsBadFor, bool UseFullNames,
            bool IndefiniteSubject, bool IndefiniteObject, bool IndefiniteObjectForOthers, bool PossessiveObject,
            GameObject SubjectPossessedBy, GameObject ObjectPossessedBy, GameObject Source, bool DescribeSubjectDirection,
            bool DescribeSubjectDirectionLate, bool AlwaysVisible, bool FromDialog, bool UsePopup, GameObject UseVisibilityOf,
            string ExpectMessage)
        {
            if (!PortugueseDidX.Ativo || ExpectMessage != null || SubjectOverride != null || Actor == null || Object == null
                || string.IsNullOrEmpty(Verb))
                return true;
            try
            {
                if (!GameObject.Validate(ref Object)) return true;
                string chave = PortugueseDidX.Chave(Verb, Preposition, Object, PossessiveObject, null, null, false, Extra);
                if (!PortugueseDidX.Traduzir(chave, out string pt)) { PortugueseDidX.RegistrarAusente(chave); return true; }

                if (!UsePopup && FromDialog && (Object.IsPlayer() || (SubjectPossessedBy?.IsPlayer() ?? Actor.IsHeldByPlayer())
                    || (ObjectPossessedBy?.IsPlayer() ?? Object.IsHeldByPlayer())))
                    UsePopup = true;
                bool jogador = Actor.IsPlayer();
                if (!jogador && !AlwaysVisible && !PortugueseDidX.Visivel(UseVisibilityOf ?? Source ?? Actor)) return false;
                string dir = (!jogador && (DescribeSubjectDirection || DescribeSubjectDirectionLate))
                    ? PortugueseDidX.Direcao(SubjectPossessedBy ?? Source ?? Actor) : null;

                string msg = PortugueseDidX.Montar(pt, Actor, SubjectPossessedBy, dir, DescribeSubjectDirectionLate, IndefiniteSubject,
                    Object, ObjectPossessedBy, IndefiniteObject || (!jogador && IndefiniteObjectForOthers), null, null, false, EndMark);
                char cor = string.IsNullOrEmpty(Color) ? ' ' : Color[Color.Length - 1];
                PortugueseDidX.Emitir(Source ?? Actor ?? The.Player, msg, cor, FromDialog, UsePopup, ColorAsGoodFor, ColorAsBadFor);
                return false;
            }
            catch (Exception ex)
            {
                MetricsManager.LogException("TraducaoPTBR XDidYToZ", ex);
                return true;
            }
        }
    }

    /// Messaging.WDidXToYWithZ (DidXToYWithZ): sujeito + verbo [+ prep] + objeto direto + prep + objeto indireto [+ extra].
    [HarmonyPatch]
    public static class WDidXToYWithZPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static MethodBase TargetMethod() => AccessTools.Method(AccessTools.TypeByName("XRL.World.Capabilities.Messaging"), "WDidXToYWithZ");

        public static bool Prefix(GameObject Actor, string Verb, string DirectPreposition, GameObject DirectObject,
            string IndirectPreposition, GameObject IndirectObject, string Extra, string EndMark, string SubjectOverride, string Color,
            GameObject ColorAsGoodFor, GameObject ColorAsBadFor, bool UseFullNames, bool IndefiniteSubject, bool IndefiniteDirectObject,
            bool IndefiniteIndirectObject, bool IndefiniteDirectObjectForOthers, bool IndefiniteIndirectObjectForOthers,
            bool PossessiveDirectObject, bool PossessiveIndirectObject, GameObject SubjectPossessedBy, GameObject DirectObjectPossessedBy,
            GameObject IndirectObjectPossessedBy, GameObject Source, bool DescribeSubjectDirection, bool DescribeSubjectDirectionLate,
            bool AlwaysVisible, bool FromDialog, bool UsePopup, GameObject UseVisibilityOf, string ExpectMessage)
        {
            if (!PortugueseDidX.Ativo || ExpectMessage != null || SubjectOverride != null || Actor == null || DirectObject == null
                || IndirectObject == null || string.IsNullOrEmpty(Verb))
                return true;
            try
            {
                if (!GameObject.Validate(ref DirectObject) || !GameObject.Validate(ref IndirectObject)) return true;
                string chave = PortugueseDidX.Chave(Verb, DirectPreposition, DirectObject, PossessiveDirectObject,
                    IndirectPreposition, IndirectObject, PossessiveIndirectObject, Extra);
                if (!PortugueseDidX.Traduzir(chave, out string pt)) { PortugueseDidX.RegistrarAusente(chave); return true; }

                if (!UsePopup && FromDialog && (DirectObject.IsPlayer() || IndirectObject.IsPlayer()
                    || (SubjectPossessedBy?.IsPlayer() ?? Actor.IsHeldByPlayer())
                    || (DirectObjectPossessedBy?.IsPlayer() ?? DirectObject.IsHeldByPlayer())
                    || (IndirectObjectPossessedBy?.IsPlayer() ?? IndirectObject.IsHeldByPlayer())))
                    UsePopup = true;
                bool jogador = Actor.IsPlayer();
                if (!jogador && !AlwaysVisible && !PortugueseDidX.Visivel(UseVisibilityOf ?? Source ?? Actor)) return false;
                string dir = (!jogador && (DescribeSubjectDirection || DescribeSubjectDirectionLate))
                    ? PortugueseDidX.Direcao(SubjectPossessedBy ?? Source ?? Actor) : null;

                string msg = PortugueseDidX.Montar(pt, Actor, SubjectPossessedBy, dir, DescribeSubjectDirectionLate, IndefiniteSubject,
                    DirectObject, DirectObjectPossessedBy, IndefiniteDirectObject || (!jogador && IndefiniteDirectObjectForOthers),
                    IndirectObject, IndirectObjectPossessedBy, IndefiniteIndirectObject || (!jogador && IndefiniteIndirectObjectForOthers),
                    EndMark);
                char cor = string.IsNullOrEmpty(Color) ? ' ' : Color[0];
                PortugueseDidX.Emitir(Source ?? Actor ?? The.Player, msg, cor, FromDialog, UsePopup, ColorAsGoodFor, ColorAsBadFor);
                return false;
            }
            catch (Exception ex)
            {
                MetricsManager.LogException("TraducaoPTBR WDidXToYWithZ", ex);
                return true;
            }
        }
    }
}
