using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using Projeto_ComandaBiblioteca;
using OfficeOpenXml;
using System.IO;
using Projeto_Comanda;
using Microsoft.EntityFrameworkCore.Design.Internal;

namespace Projeto_Comanda.Folder_Frm_Metricas {
    public partial class FrmUC_Metricas : UserControl {

        public FrmUC_Metricas() {
            InitializeComponent();
            ComunicadorFormularios.UmPedidoFinalizado += NovoPedidoFinalizado;
            DateTime_DiaSelecionado.Value = DateTime.Now;
        }

        

        /*  -Botao para Exportar as metricar para uma planilha.-
         *Antes de começar deve ser necessario informar o seguinte questionario:
         *  - "Deseja confirmar a geração da planilha? Obs: a planilha sera criada
         *     com base na data [DATA SELECIONADA]!".
         *Devara pegar os dados do banco de dados e exportar para uma planilha.
         *caso ocorra algum erro:
         *  - Deve se mostrar uma mensagem de erro e não fazer nada
         *caso tudo ocorra bem:
         *  -Ao final da execução deverar informar que a planilha foi criada com existo.
         */
        private void Btn_Exportar_Click(object sender, EventArgs e) {
            if (!VerificaProdutosVendidosComRelacaoAData()) return;
            using (var db = new DataContext()) {
                    //verificando decisão
                DialogResult Result = MessageBox.Show($"Deseja confirmar a geração da planilha?\n" +
                        $" Obs: a planilha sera criada com base na data {DateTime_DiaSelecionado.Value.ToString("dd/MM/yyyy")}",
                        "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

                if (Result == DialogResult.Yes) {
                    using (FolderBrowserDialog fbd = new FolderBrowserDialog()) {
                        fbd.Description = "Selecione a pasta onde deseja salvar o arquivo";

                        if (fbd.ShowDialog() == DialogResult.OK) {
                            string nomeData = DateTime_DiaSelecionado.Value.Date.ToString("dd/MM/yyyy");
                            string nomeParaArquivo = $"Relatorio_ProdutosVendidos_{nomeData}.xlsx";
                            string caminhoArquivo = Path.Combine(fbd.SelectedPath, nomeParaArquivo.Replace("/", "-"));
                            ExcelPackage.License.SetNonCommercialPersonal("Usuario");
                            using (var planilha = new ExcelPackage(new FileInfo(caminhoArquivo))) {
                                var aba = planilha.Workbook.Worksheets.Add("Produtos_Vendidos");
                                aba.Cells["A1"].Value = "ID";
                                aba.Cells["B1"].Value = "VendasId";
                                aba.Cells["C1"].Value = "ProdutoId";
                                aba.Cells["D1"].Value = "ValorUnitario";
                                aba.Cells["E1"].Value = "Quantiadade";
                                aba.Cells["F1"].Value = "ValorSomado";

                                var listaVendas = db.Vendas.Where(v => v.HorarioVenda.Date == DateTime_DiaSelecionado.Value.Date)
                                    .SelectMany(v => v.Itens);

                                int linhaAtual = 2;
                                foreach (var v in listaVendas) {
                                    
                                    aba.Cells[linhaAtual, 1].Value = v.Id;
                                    aba.Cells[linhaAtual, 2].Value = v.VendasId;
                                    aba.Cells[linhaAtual, 3].Value = v.ProdutoId;
                                    aba.Cells[linhaAtual, 4].Value = v.ValorUnitario.ToString("C2");
                                    aba.Cells[linhaAtual, 5].Value = v.Quantidade;
                                    aba.Cells[linhaAtual, 6].Value = v.ValorSomado.ToString("C2");

                                    linhaAtual++;
                                }
                                planilha.Save();
                                MessageBox.Show("Planilha salva com sucesso!", "Planilha salva", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                        }
                    }
                }
            }
        }

        /* --Atualizar Metricas da pagina baseado na Data selecionada--
         * Verificar se existe produtos relacionado com a  data escolhida
         * Deverar atualizar:
         * Lbl_QuantidadeVendas, Lbl_ValorTotalBruto e Lbl_ProdutoMaisVendido.
         * Com base na Tabela Vendas.
         * Devera utilizar o Where com base na data selecionada para atualizar as metricas da pagina.
         *
         */
        private void DateTime_DiaSelecionado_ValueChanged(object sender, EventArgs e) {
            if (!MetodosAuxiliaresDB.VerificarVendasExistente(false)) { return; }
            using (var db = new DataContext()) {
                var numQuery = from vendas in db.Vendas
                    where (vendas.HorarioVenda.Date == DateTime_DiaSelecionado.Value.Date)
                    select vendas;

                Lbl_QuantidadeVendas.Text = numQuery.Count().ToString();

                decimal valorTotal = 0;
                foreach (var valor in numQuery) {
                    valorTotal += valor.ValorTotal;
                }
                Lbl_ValorTotalBruto.Text = valorTotal.ToString("C2");

                var maisVendido = db.Vendas.Where(x => x.HorarioVenda.Date == DateTime_DiaSelecionado.Value.Date)
                    .SelectMany(v => v.Itens)
                    .GroupBy(item => item.ProdutoId)
                    .Select(g => new { Id = g.Key, TotalVendido = g.Sum(i => i.Quantidade) })
                    .OrderByDescending(res => res.TotalVendido)
                    .FirstOrDefault();
                if (maisVendido != null) {
                        var idCampeao = maisVendido.Id;
                        var produtoEncontrado = db.Produtos.FirstOrDefault(x => x.Id == idCampeao);
                        Lbl_ProdutoMaisVendido.Text = produtoEncontrado.Nome;
                } else {
                    Lbl_ProdutoMaisVendido.Text = "Sem Produtos";
                }
            }
        }
        //Ele auxiliara o metodo Btn_Exportar_click verificando
        //se a quantidade de vendas relacionado a data é maior que 0
        private bool VerificaProdutosVendidosComRelacaoAData() {
            using(var db = new DataContext()) {
                var quantidadeDeVendas = db.Vendas.Where(x => x.HorarioVenda.Date == DateTime_DiaSelecionado.Value.Date).ToList();
                if (quantidadeDeVendas.Count > 0) {
                    return true;
                } else {
                    MessageBox.Show($"Opa!! Parece que você ainda não tem nenhuma" +
                        $" venda relacionado a essa data {DateTime_DiaSelecionado.Value.Date.ToString("dd/MM/yyyy")}!" +
                        $" Tente usar outra data.",
                        "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return false;
                }
            }
        }

        private void NovoPedidoFinalizado(object sender, EventArgs e) {
            DateTime_DiaSelecionado_ValueChanged(null, new EventArgs());
        }
    }
}
