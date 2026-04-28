using Microsoft.EntityFrameworkCore;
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
    public partial class Frm_AdicionarProduto_Comanda : Form {
        public event EventHandler AdicionarProduto_;
        FrmUC_Comanda_Produto novoProduto;
        public Frm_AdicionarProduto_Comanda(FrmUC_Comanda_Produto produto) {
            novoProduto = produto;
            InitializeComponent();
            CarregarCategorias();
        }

        private void CarregarCategorias() {
            bool verificar = true;
            using (var db = new DataContext()) {
                var listaCategoria = db.Produtos.ToList();
                if(listaCategoria.Count > 0) {
                    CmbB_Produtos.DataSource = listaCategoria;
                    CmbB_Produtos.DisplayMember = "ExibicaoProduto";
                    CmbB_Produtos.SelectedIndex = -1;
                } else {
                    MessageBox.Show("Opa! Parece que você não tem produto registrado, Por favor adicione um produto antes de começar!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    this.DialogResult = DialogResult.No;
                    verificar = false;
                }
            }
            if (verificar == false) {
                this.Close();
            }
            
        }

        private void Btn_Cancelar_Click(object sender, EventArgs e) {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }

        private void Btn_AdicionarProduto_Click(object sender, EventArgs e) {
            DialogResult resultado = MessageBox.Show("Gostaria de confirmar a Adição do Produto?", "Confirmação", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (!string.IsNullOrWhiteSpace(CmbB_Produtos.Text)) {
                if (resultado == DialogResult.Yes) {
                    Produto produtoSelecionado = (Produto)CmbB_Produtos.SelectedItem;
                    novoProduto.Produto = produtoSelecionado;
                    novoProduto.Lbl_NomeProduto.Text = produtoSelecionado.Nome;
                    novoProduto.Lbl_TipoProduto.Text = produtoSelecionado.Categoria;
                    novoProduto.Lbl_Valor.Text = produtoSelecionado.Preco.ToString();
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            } else if(string.IsNullOrWhiteSpace(CmbB_Produtos.Text)) {
                CmbB_Produtos.Focus();
                MessageBox.Show("Por favor preencha o campo", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
