using DFe.Classes.Entidades;
using DFe.Classes.Flags;
using DFe.Utils;
using NFe.Classes.Informacoes.Detalhe;
using NFe.Classes.Informacoes.Identificacao.Tipos;
using NFe.Classes.Servicos.Evento;
using NFe.Classes.Servicos.Tipos;
using NFe.Utils.Enderecos;
using Xunit;

namespace NFe.Utils.Testes
{
    /// <summary>
    ///     Itens do upstream (NT 2025.002 v1.30) que o fork tinha perdido em merge anterior e foram restaurados:
    ///     evento 112150 - Atualização da Data de Previsão de Entrega e prod/tpCredPresIBSZFM (I05k).
    /// </summary>
    public class AtualizacaoPrevisaoEntregaETpCredPresIbsZfmTestes
    {
        [Theory(DisplayName = "Evento 112150 -> recepção de eventos da SVRS")]
        [InlineData(TipoAmbiente.Producao, "https://nfe.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        [InlineData(TipoAmbiente.Homologacao, "https://nfe-homologacao.svrs.rs.gov.br/ws/recepcaoevento/recepcaoevento4.asmx")]
        public void DeveEventoAtualizacaoDataPrevisaoDeEntregaUsarSvrs(TipoAmbiente ambiente, string urlEsperada)
        {
            var url = Enderecador.ObterUrlServico(ServicoNFe.RecepcaoEventoAtualizacaoDataPrevisaoDeEntrega, VersaoServico.Versao100,
                Estado.SP, ambiente, ModeloDocumento.NFe, TipoEmissao.teNormal);

            Assert.Equal(urlEsperada, url);
        }

        [Fact(DisplayName = "Evento 112150 -> versão do serviço 1.00")]
        public void DeveEventoAtualizacaoDataPrevisaoDeEntregaTerVersao100()
        {
            Assert.Equal("1.00", ServicoNFe.RecepcaoEventoAtualizacaoDataPrevisaoDeEntrega.VersaoServicoParaString(VersaoServico.Versao100));
        }

        [Fact(DisplayName = "Evento 112150 -> detEvento serializa dPrevEntrega como AAAA-MM-DD")]
        public void DeveSerializarDPrevEntregaSomenteData()
        {
            var det = new detEvento
            {
                versao = "1.00",
                descEvento = NFeTipoEvento.TeNfeAtualizacaoDataPrevisaoDeEntrega.Descricao(),
                cOrgaoAutor = Estado.SP,
                tpAutor = TipoAutor.taEmpresaEmitente,
                verAplic = "1.0",
                dPrevEntrega = new System.DateTime(2027, 1, 15)
            };

            var xml = FuncoesXml.ClasseParaXmlString(det);

            Assert.Contains("<dPrevEntrega>2027-01-15</dPrevEntrega>", xml);
        }

        [Fact(DisplayName = "detEvento sem dPrevEntrega não gera a tag")]
        public void NaoDeveGerarDPrevEntregaQuandoAusente()
        {
            var xml = FuncoesXml.ClasseParaXmlString(new detEvento { versao = "1.00", descEvento = "Cancelamento" });

            Assert.DoesNotContain("dPrevEntrega", xml);
        }

        [Fact(DisplayName = "prod/tpCredPresIBSZFM -> sai depois de gCred/cBenef e antes de CFOP")]
        public void DeveSerializarTpCredPresIbsZfmNaOrdemDoXsd()
        {
            var prod = new prod { cBenef = "SP123456", tpCredPresIBSZFM = tpCredPresIBSZFM.BensDeCapital, CFOP = 5102 };

            var xml = FuncoesXml.ClasseParaXmlString(prod);

            Assert.Contains("<tpCredPresIBSZFM>2</tpCredPresIBSZFM>", xml);
            Assert.True(xml.IndexOf("<cBenef>") < xml.IndexOf("<tpCredPresIBSZFM>"));
            Assert.True(xml.IndexOf("<tpCredPresIBSZFM>") < xml.IndexOf("<CFOP>"));
        }

        [Fact(DisplayName = "prod sem tpCredPresIBSZFM não gera a tag")]
        public void NaoDeveGerarTpCredPresIbsZfmQuandoAusente()
        {
            Assert.DoesNotContain("tpCredPresIBSZFM", FuncoesXml.ClasseParaXmlString(new prod { CFOP = 5102 }));
        }
    }
}
