using Projeto_ComandaBiblioteca;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Projeto_Comanda.Folder_Frm_Comandas.CaixaDialogo {
    public partial class Frm_Pagamento_Comanda : Form {
        public event EventHandler AtualizarValor;
        bool pagamento;
        List<PagamentosVenda> referencia;
        public Frm_Pagamento_Comanda(List<PagamentosVenda> refe) {
            InitializeComponent();
            referencia = refe;
            pagamento = true;
            CheckBox_AdicionarValor.Checked = pagamento;
            CmbBox_Reverter.Enabled = false;
            CarregarMetodosAReverter();
        }

        private void textBox1_TextChanged(object sender, EventArgs e) {
            var texto = System.Text.RegularExpressions.Regex.Replace(TxtBox_ValorPagamento.Text, @"[^\d]", "");
            if (string.IsNullOrEmpty(texto)) texto = "0";
            double valor = double.Parse(texto) / 100;
            TxtBox_ValorPagamento.Text = string.Format("{0:N2}", valor);
            TxtBox_ValorPagamento.SelectionStart = TxtBox_ValorPagamento.Text.Length;
        }

        private void CarregarMetodosAReverter() {
            if (referencia.Count > 0) {
                var lista = referencia.ToList();
                CmbBox_Reverter.DataSource = lista;
                CmbBox_Reverter.DisplayMember = "ExibicaoPagamento";
                CmbBox_Reverter.SelectedIndex = -1;
            }
        }

        private void checkBox_ReverterPagamento_CheckedChanged(object sender, EventArgs e) {
            CheckBox_ReverterPagamento.Checked = true;
            CheckBox_AdicionarValor.Checked = false;
            TxtBox_ValorPagamento.Enabled = false;
            CmbBox_Metodo.Enabled = false;
            CmbBox_Reverter.Enabled = true;
            pagamento = false;
            CmbBox_Metodo.Text = "";
        }

        private void button1_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void CheckBox_AdicionarValor_CheckedChanged(object sender, EventArgs e) {
            CheckBox_AdicionarValor.Checked = true;
            CheckBox_ReverterPagamento.Checked = false;
            TxtBox_ValorPagamento.Enabled = true;
            CmbBox_Metodo.Enabled = true;
            CmbBox_Reverter.Enabled = false;
            pagamento = true;
            CmbBox_Reverter.Text = "";
        }

        private void Btn_Confirmar_Click(object sender, EventArgs e) {
            if (pagamento == true) {
                if (!string.IsNullOrWhiteSpace(CmbBox_Metodo.Text) && !string.IsNullOrWhiteSpace(TxtBox_ValorPagamento.Text)) {
                    DialogResult resp = MessageBox.Show("Deseja confirmar?", "Confirmar pagamento", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                    if (resp == DialogResult.Yes) {
                        var metodo = new PagamentosVenda() {
                            Metodo = CmbBox_Metodo.Text,
                            Valor = decimal.Parse(TxtBox_ValorPagamento.Text)
                        };
                        referencia.Add(metodo);
                        AtualizarValor?.Invoke(this, EventArgs.Empty);
                        this.Close();
                    }
                } else MessageBox.Show("Por favor Preencher todos os campos antes!", "Campos não Preenchido", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                
            } else if (pagamento == false) {
                DialogResult resp = MessageBox.Show("Deseja confirmar a Reverção do pagamento?", "Reverter pagamento", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resp == DialogResult.Yes) {
                    PagamentosVenda pag = (PagamentosVenda)CmbBox_Reverter.SelectedItem!;
                    referencia.Remove(pag);
                    AtualizarValor?.Invoke(this, EventArgs.Empty);
                    MessageBox.Show("Produto removido", "Removido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
        }
    }
}
