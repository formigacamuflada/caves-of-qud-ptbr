using System;
using XRL.World;

namespace TraducaoPTBR.Language
{
    /// <summary>
    /// Montagem do nome de objetos em pt-BR (Etapa 3). O jogo monta "[marcas] [adjetivos] NOME [cláusulas] [etiquetas]"
    /// com pesos numéricos (DescriptionBuilder: adjetivo -500, nome 10, cláusula 600, etiqueta 1100). Em português o
    /// adjetivo vem DEPOIS do nome: "uma tocha acesa", "um babuíno ensanguentado", "uma poça profunda".
    /// - AddAdjective: o adjetivo vai para o peso 300 + ajuste (entre o nome e as cláusulas), mantendo a ordem relativa
    ///   entre adjetivos.
    /// - AddHonorific (títulos como "Warden" Yrame) continua ANTES do nome.
    /// - Concordância: um adjetivo pode trazer {g:o:a:e} (ou {g:o:a:e:os:as}); é resolvido pelo gênero do objeto
    ///   (PortugueseGender.Classify: pronomes para criaturas, gênero da palavra para coisas). Ex.: "aces{g:o:a:e}".
    /// Ganchado por TranslatorPortuguese.CreateDescriptionBuilder (mecanismo oficial do jogo para outros idiomas).
    /// </summary>
#pragma warning disable CS0618 // construtor marcado obsoleto: é o que o próprio TranslatorBase usa
    public class PortugueseDescriptionBuilder : DescriptionBuilder
    {
        public const int PesoAdjetivo = 300;

        public PortugueseDescriptionBuilder(int Cutoff, bool BaseOnly) : base(Cutoff, BaseOnly) { }

        // Nomes gravados em inglês pelo código do jogo ("amaranthine prism").
        public override void AddBase(string Base, int OrderAdjust = 0, bool Secondary = false) =>
            base.AddBase(PortugueseHardcodedNames.Traduzir(Base), OrderAdjust, Secondary);

        public override void ReplacePrimaryBase(string Base, int OrderAdjust = 0) =>
            base.ReplacePrimaryBase(PortugueseHardcodedNames.Traduzir(Base), OrderAdjust);

        public override void AddAdjective(string Adjective, int OrderAdjust = 0)
        {
            if (BaseOnly || string.IsNullOrEmpty(Adjective)) return;
            int ajuste = Math.Max(-280, Math.Min(280, OrderAdjust));
            Add(PortugueseHardcodedNames.TraduzirAdjetivo(Adjective.Trim()), PesoAdjetivo + ajuste);
        }

        public override void AddTag(string Tag, int OrderAdjust = 0) =>
            base.AddTag(PortugueseHardcodedNames.TraduzirEtiqueta(Tag), OrderAdjust);

        public override void AddHonorific(string Honorific, int OrderAdjust = 0)
        {
            if (BaseOnly || string.IsNullOrEmpty(Honorific)) return;
            Add(Honorific, -500 + 60);
        }

        /// Criatura (tem cérebro): pelos pronomes. Coisa: pela palavra principal do nome que está sendo montado
        /// ("poça", "tocha"), que já vem traduzida — mais confiável que o nome do modelo.
        private GeneroPT GeneroDoNome()
        {
            if (Object != null && Object.Brain != null) return PortugueseGender.Classify(Object);
            string palavra = string.IsNullOrEmpty(PrimaryBase) ? null : TranslatorPortuguese.StripFormatting(PrimaryBase);
            TranslatorPortuguese.ResolveGenderAndNumber(Object, palavra, out bool fem, out bool plural);
            if (plural) return fem ? GeneroPT.PluralFeminino : GeneroPT.PluralMasculino;
            return fem ? GeneroPT.Feminino : GeneroPT.Masculino;
        }

        public override string ToString()
        {
            string s = base.ToString();
            if (string.IsNullOrEmpty(s)) return s;
            // Etiquetas de estado montadas fixas em inglês por efeitos (Wading, Swimming, Prone, Sitting, Enclosed, Engulfed, Stuck, Rusted, ShatteredArmor)
            if (s.IndexOf("[{{B|", StringComparison.Ordinal) >= 0)
            {
                s = s.Replace("[{{B|wading}}]", "[{{B|vadeando}}]");
                s = s.Replace("[{{B|swimming}}]", "[{{B|nadando}}]");
                s = s.Replace("[{{B|lying on ", "[{{B|deitad{g:o:a:e} em ");
                s = s.Replace("[{{B|prone}}]", "[{{B|caíd{g:o:a:e}}}]");
                s = s.Replace("[{{B|sitting on ", "[{{B|sentad{g:o:a:e} em ");
                s = s.Replace("[{{B|sitting}}]", "[{{B|sentad{g:o:a:e}}}]");
                s = s.Replace("[{{B|enclosed in ", "[{{B|encerrad{g:o:a:e} em ");
                s = s.Replace("[{{B|engulfed by ", "[{{B|engolfad{g:o:a:e} por ");
                s = s.Replace("[{{B|stuck}}]", "[{{B|pres{g:o:a:e}}}]");
            }
            if (s.IndexOf("[{{r|", StringComparison.Ordinal) >= 0)
            {
                s = s.Replace("[{{r|rusted}}]", "[{{r|enferrujad{g:o:a:e}}}]");
                s = s.Replace("[{{r|cracked}}]", "[{{r|rachad{g:o:a:e}}}]");
            }
            if (s.IndexOf("{g:", StringComparison.Ordinal) >= 0)
            {
                try { s = TabelaDePadroes.GeneroPorTipo(s, GeneroDoNome()); } catch (Exception) { }
            }
            // Pseudópodes de humores já gravados em saves com o nome inglês fixo no código.
            s = PortuguesePseudopodNamePatch.Traduzir(s);
            // Títulos de heróis lendários com espécie feminina ("Yaxonal, salamandra lendário" → "lendária").
            s = PortugueseGrammarHelper.CorrigirGeneroLendario(s);
            // Compatibilidade com saves existentes: torretas com TurretName inglês já gravado em Render.DisplayName
            // e livros de receitas focais gravados com ID de líquido em inglês ("Guisar com Cider").
            if (Object != null)
            {
                try
                {
                    if (s.IndexOf("turret", StringComparison.OrdinalIgnoreCase) >= 0 && Object.HasTag("TinkerTurret"))
                        s = PortugueseTurretHelper.TraduzirNomeTorretaEmTexto(s);
                    else if (Object.HasPart<XRL.World.Parts.Cookbook>())
                        s = PortugueseCookbookHelper.TraduzirLiquidoEmTitulo(s);
                    else if (Object.HasPart<XRL.World.Parts.MerchantRevealer>())
                        s = PortugueseGrammarHelper.ApplyContractions(s);
                }
                catch (Exception) { }
            }
            return s;
        }
    }
#pragma warning restore CS0618
}

namespace TraducaoPTBR.Language
{
    /// GetDisplayNameEvent é reaproveitado (pool) e cria o DescriptionBuilder uma vez só: um evento criado antes de o
    /// português ser ativado ficaria com o construtor inglês. Ao voltar ao pool (Reset), troca-se pelo português.
    [HarmonyLib.HarmonyPatch]
    public static class PortugueseDisplayNameEventResetPatch
    {
        public static bool Prepare() => PortuguesePatchGuard.Ok(TargetMethod);

        public static System.Reflection.MethodBase TargetMethod() =>
            HarmonyLib.AccessTools.Method(typeof(XRL.World.GetDisplayNameEvent), "Reset");

        public static void Postfix(XRL.World.GetDisplayNameEvent __instance)
        {
            if (PortugueseGrammarHelper.IsPortugueseActive && !(__instance.DB is PortugueseDescriptionBuilder))
                __instance.DB = new PortugueseDescriptionBuilder(int.MaxValue, false);
        }
    }
}
