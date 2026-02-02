using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto_Comanda {
    public partial class FrmUC_Comanda : UserControl {
        private int contador = 0;
        private string selecionado;
        public FrmUC_Comanda() {
            InitializeComponent();

        }

        private void MeuUserControl_BotaoClicadoNoFilho(object sender, EventArgs e) {
            var ucSelecionado = sender as FrmUC_Comanda_Produto;
            selecionado = ucSelecionado.Lbl_IdProduto.Text;
            ucSelecionado.BackColor = Color.SkyBlue;
            foreach (Control item in FlowLP_ListaProdutos.Controls) {
                if (item is FrmUC_Comanda_Produto ucNaLista) {
                    if(ucNaLista.Lbl_IdProduto.Text != ucSelecionado.Lbl_IdProduto.Text) {
                        ucNaLista.BackColor = Color.White;
                    }
                }
            }
        }
        private void Btn_Adicionar_Click(object sender, EventArgs e) {
            contador++;
            FrmUC_Comanda_Produto uc = new FrmUC_Comanda_Produto();
            uc.Size = new Size(480, 58);
            uc.Lbl_IdProduto.Text = contador.ToString();
            uc.BotaoClicadoNoFilho += MeuUserControl_BotaoClicadoNoFilho;
            FlowLP_ListaProdutos.Controls.Add(uc);

        }

        private void Btn_Remover_Click(object sender, EventArgs e) {
            var ucParaRemover = FlowLP_ListaProdutos.Controls.OfType<FrmUC_Comanda_Produto>().FirstOrDefault(uc => uc.Lbl_IdProduto.Text == selecionado);
            if (ucParaRemover != null) {
                FlowLP_ListaProdutos.Controls.Remove(ucParaRemover);
                ucParaRemover.Dispose();
            }

        }
    }
}
