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

namespace Projeto_Comanda.Folder_Frm_Catalogo {
    public partial class Form_AdicionarProduto_Catalogo : Form {
        public event Action SucessoAoSalvar;
        bool checkarCaixa = false;
        public Form_AdicionarProduto_Catalogo() {
            InitializeComponent();
            CarregarCategorias();
            TxtB_CategoriaProduto.Enabled = false;
        }

        private void CarregarCategorias() {
            using (var db = new DataContext()) {
                var listaCategoria = db.Produtos.Select(p => p.Categoria).Distinct().ToList();
                CmbB_CategoriaProduto.DataSource = listaCategoria;
                CmbB_CategoriaProduto.SelectedIndex = -1;
            }
        }
        private void CheckB_NovaCategoria_CheckedChanged(object sender, EventArgs e) {
            if (checkarCaixa == false) {
                CmbB_CategoriaProduto.Enabled = false;
                CmbB_CategoriaProduto.Text = "";
                TxtB_CategoriaProduto.Enabled = true;
                checkarCaixa = true;
            } else if (checkarCaixa == true) {
                TxtB_CategoriaProduto.Enabled = false;
                TxtB_CategoriaProduto.Clear();
                CmbB_CategoriaProduto.Enabled = true;
                checkarCaixa = false;
            }
        }

        private void Btn_Cancelar_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void Btn_AdicionarProduto_Click(object sender, EventArgs e) {
            if (VerificarSeVazios()) {
                DialogResult resultado = MessageBox.Show("Gostaria de confirmar a Adição do Produto?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                if (resultado == DialogResult.Yes) {
                    using (var db = new DataContext()) {
                        Produto novoProduto = new Produto() {
                            Nome = TxtB_NomeProduto.Text,
                            Categoria = checkarCaixa == false ? CmbB_CategoriaProduto.Text : TxtB_CategoriaProduto.Text,
                            Preco = decimal.Parse(TxtB_PrecoProduto.Text)
                        };
                        db.Produtos.Add(novoProduto);
                        db.SaveChanges();
                        SucessoAoSalvar?.Invoke();
                    }
                    MessageBox.Show("Produto salvo com Sucesso", "Salvando Produto", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.Close();
                }
            }
        }

        private bool VerificarSeVazios() {
            bool test = true;
            if (!string.IsNullOrWhiteSpace(TxtB_NomeProduto.Text)) {
                if (TxtB_NomeProduto.Text.Length >= 3) {
                    if (TxtB_PrecoProduto.Text != "0") {
                        if (checkarCaixa == false) {
                            if (!string.IsNullOrWhiteSpace(CmbB_CategoriaProduto.Text)) {
                                test = true;
                            } else {
                                CmbB_CategoriaProduto.Focus();
                                test = false;
                            }
                        } else if (checkarCaixa == true) {
                            if (!String.IsNullOrWhiteSpace(TxtB_CategoriaProduto.Text)) {
                                test = true;
                            } else {
                                TxtB_CategoriaProduto.Focus();
                                test = false;
                            }
                        }
                    } else {
                        TxtB_PrecoProduto.Focus();
                        MessageBox.Show("Valor não pode ser menor que 0", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        test = false;
                    }
                } else {
                    TxtB_NomeProduto.Focus();
                    MessageBox.Show("O Nome do produto deve conter pelo menos 3 Caracteres", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return test = false;
                }
            } else {
                TxtB_CategoriaProduto.Focus();
                test = false;
            }


            if (test == false) {
                MessageBox.Show("Por favor Prencha todos os campos antes de adicionar um novo produto",
                    "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            return test;
        }

        private void TxtB_PrecoProduto_TextChanged(object sender, EventArgs e) {
            string apenasNumeros = System.Text.RegularExpressions.Regex.Replace(TxtB_PrecoProduto.Text, @"[^\d]", "");
            if (string.IsNullOrEmpty(apenasNumeros)) apenasNumeros = "0";
            double valor = double.Parse(apenasNumeros) / 100;
            TxtB_PrecoProduto.Text = string.Format("{0:N2}", valor);
            TxtB_PrecoProduto.SelectionStart = TxtB_PrecoProduto.Text.Length;
        }
    }
}
