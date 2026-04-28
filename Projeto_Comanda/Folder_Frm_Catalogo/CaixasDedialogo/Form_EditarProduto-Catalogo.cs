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

namespace Projeto_Comanda.Folder_Frm_Catalogo.CaixasDedialogo {
    public partial class Form_EditarProduto_Catalogo : Form {
        Produto produtoOriginal;
        public Form_EditarProduto_Catalogo(Produto original) {
            InitializeComponent();
            produtoOriginal = original;
            CarregarInformaçãoProdutoOriginal();
            CarregarCheckB_CategoriaExistente();
            CheckB_AlterarCategoria_CheckedChanged(new object(), new EventArgs());
            Panel_NovaCategoria.Enabled = false;
            TextB_NovaCategoria.Enabled = false;
            TextB_NomeNovo.Enabled = false;
            TextB_PrecoNovo.Enabled = false;

        }

        private void CarregarInformaçãoProdutoOriginal() {
            Lbl_NomeOriginal.Text = produtoOriginal.Nome;
            Lbl_PrecoOriginal.Text = produtoOriginal.Preco.ToString("C2");
            Lbl_CategoriaOriginal.Text = produtoOriginal.Categoria;
        }

        private void CarregarCheckB_CategoriaExistente() {
            using (var db = new DataContext()) {
                var listaCarregada = db.Produtos.Select(p => p.Categoria).Distinct().ToList();
                CombB_CategoriaExistente.DataSource = listaCarregada;
                CombB_CategoriaExistente.SelectedIndex = -1;
            }
        }

        private void CheckB_NovaCategoria_CheckedChanged(object sender, EventArgs e) {
            if (CheckB_NovaCategoria.Checked == true) {
                TextB_NovaCategoria.Enabled = true;
                CombB_CategoriaExistente.Text = "";
                CombB_CategoriaExistente.Enabled = false;

            } else {
                TextB_NovaCategoria.Enabled = false;
                CombB_CategoriaExistente.Enabled = true;
            }
        }

        private void Btn_Cancelar_Click(object sender, EventArgs e) {
            this.Close();
        }

        private void CheckB_Nome_CheckedChanged(object sender, EventArgs e) {
            if (CheckB_Nome.Checked == true) {
                TextB_NomeNovo.Enabled = true;
            } else { TextB_NomeNovo.Enabled = false; }
        }

        private void CheckB_Preco_CheckedChanged(object sender, EventArgs e) {
            if (CheckB_Preco.Checked == true) {
                TextB_PrecoNovo.Enabled = true;
            } else { TextB_PrecoNovo.Enabled = false; }
        }

        private void Btn_Confirmar_Click(object sender, EventArgs e) {
            if (VerificarTodosCamposPreenchido()) {
                using (var db = new DataContext()) {
                    var novoProduto = new Produto {
                        Id = produtoOriginal.Id,
                        Nome = CheckB_Nome.Checked == true ? TextB_NomeNovo.Text : produtoOriginal.Nome,
                        Preco = CheckB_Preco.Checked == true ? decimal.Parse(TextB_PrecoNovo.Text) : produtoOriginal.Preco,
                        Categoria = CheckB_AlterarCategoria.Checked == false ? produtoOriginal.Categoria :
                                CheckB_NovaCategoria.Checked == true ? TextB_NovaCategoria.Text :
                                CombB_CategoriaExistente.Text
                    };
                    db.Produtos.Update(novoProduto);
                    db.SaveChanges();
                }
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private bool VerificarTodosCamposPreenchido() {
            if (CheckB_Preco.Checked == true) {
                if (string.IsNullOrWhiteSpace(TextB_PrecoNovo.Text)) {
                    MessageBox.Show("Por favor preencha todos os campos antes de prosseguir! Campo novo preco.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    TextB_PrecoNovo.Focus();
                    return false;
                }
            }
            if (CheckB_Nome.Checked == true) {
                if (string.IsNullOrEmpty(TextB_NomeNovo.Text)) {
                    MessageBox.Show("Por favor preencha todos os campos antes de prosseguir! Campo novo nome.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    TextB_NomeNovo.Focus();
                    return false;
                }
            }
            if (CheckB_AlterarCategoria.Checked == true) {
                if (CheckB_NovaCategoria.Checked == false) {
                    if (CombB_CategoriaExistente.SelectedIndex == -1) {
                        MessageBox.Show("Por favor preencha todos os campos antes de prosseguir! Campo categoria existente.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        CombB_CategoriaExistente.Focus();
                        return false;
                    }
                }
                if (CheckB_NovaCategoria.Checked == true) {
                    if (string.IsNullOrWhiteSpace(TextB_NovaCategoria.Text)) {
                        MessageBox.Show("Por favor preencha todos os campos antes de prosseguir! Campo nova categoria.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        TextB_NovaCategoria.Focus();
                        return false;
                    }
                }
            }
            if(CheckB_AlterarCategoria.Checked == false && CheckB_Preco.Checked == false && CheckB_Nome.Checked == false) {
                MessageBox.Show("Parece que você não selecionou nenhum campo! Caso não queira fazer uma edição basta clicar no botao Cancelar.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return false;
            }
            return true;
        }

        private void TextB_PrecoNovo_TextChanged(object sender, EventArgs e) {
            string texto = System.Text.RegularExpressions.Regex.Replace(TextB_PrecoNovo.Text, @"[^\d]", "");
            if (string.IsNullOrEmpty(texto)) texto = "0";
            double valor = double.Parse(texto) / 100;
            TextB_PrecoNovo.Text = string.Format("{0:N2}", valor);
            TextB_PrecoNovo.SelectionStart = TextB_PrecoNovo.Text.Length;
        }

        private void CheckB_AlterarCategoria_CheckedChanged(object sender, EventArgs e) {
            if (CheckB_AlterarCategoria.Enabled == true) {
                Panel_NovaCategoria.Enabled = true;
            } else {
                Panel_NovaCategoria.Enabled = false;
            }

        }
    }
}
