using Projeto_Comanda.Folder_Frm_Catalogo;
using Projeto_Comanda.Folder_Frm_Catalogo.CaixasDedialogo;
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

namespace Projeto_Comanda {
    public partial class FrmUC_PaginaCatalogo : UserControl {
        ListViewHitTestInfo ProdutoSelecionado;
        public FrmUC_PaginaCatalogo() {
            InitializeComponent();
            CarregarTabela();
        }

        public void CarregarTabela() {
            ListV_TabelaProduto.Items.Clear();
            using (var db = new DataContext()) {
                var listaDeProdutos = db.Produtos.ToList();
                foreach (var p in listaDeProdutos) {
                    ListViewItem linha = new ListViewItem(p.Id.ToString());
                    linha.SubItems.Add(p.Nome);
                    linha.SubItems.Add(p.Categoria);
                    linha.SubItems.Add(p.Preco.ToString("C2"));

                    ListV_TabelaProduto.Items.Add(linha);
                }
            }
        }

        private void Btn_Adicionar_Click(object sender, EventArgs e) {
            Form_AdicionarProduto_Catalogo novoProduto = new Form_AdicionarProduto_Catalogo();
            novoProduto.SucessoAoSalvar += CarregarTabela;
            novoProduto.ShowDialog();
        }


        //Pegar qual Referencia do Objeto filho foi selecionada
        private void ListV_TabelaProduto_MouseDown(object sender, MouseEventArgs e) {
            ProdutoSelecionado = ListV_TabelaProduto.HitTest(e.Location);
            if (ProdutoSelecionado.Item != null) {
                AlterarCorObjetoSelecionado();
            }
        }

        // Alterar(Atualizar) BackGround do Objeto selecionado, fins de auxiliar o usuario
        private void AlterarCorObjetoSelecionado() {
            ProdutoSelecionado.Item.BackColor = Color.AntiqueWhite;
            foreach (ListViewItem produtos in ListV_TabelaProduto.Items) {
                if (produtos != ProdutoSelecionado.Item) {
                    produtos.BackColor = Color.White;
                }
            }
        }

        private void Btn_RemoverProduto_Click(object sender, EventArgs e) {
            if (ProdutoSelecionado != null) {
                DialogResult resp = MessageBox.Show("Deseja realmente excluir este produto?", "Aviso", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (resp == DialogResult.Yes) {
                    using (DataContext db = new DataContext()) {
                        try {
                            var produto = db.Produtos.Find(int.Parse(ProdutoSelecionado.Item.Text));
                            db.Produtos.Remove(produto);
                            db.SaveChanges();
                            MessageBox.Show("Produto removido com Sucesso!", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            CarregarTabela();
                        }
                        catch (Exception ex) {
                            MessageBox.Show($"Ops!! Ouve algum erro na hora de excluir seu produto {ex.Message}",
                                "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }

                }
            } else MessageBox.Show("Selecione um produto antes de tentar removelo", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void Btn_EditarProduto_Click(object sender, EventArgs e) {
            if (ProdutoSelecionado != null) {
                using (DataContext db = new DataContext()) {
                    var produto = db.Produtos.Find(int.Parse(ProdutoSelecionado.Item.Text));
                    Form_EditarProduto_Catalogo editarProduto = new Form_EditarProduto_Catalogo(produto);
                    editarProduto.ShowDialog();
                    if (editarProduto.DialogResult == DialogResult.OK) {
                        MessageBox.Show("Produto Editado com Sucesso!", "Concluido", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        CarregarTabela();
                    }
                }
            } else {
                MessageBox.Show("Ops!! Por favor selecione um produto antes de editar!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);

            }
        }
    }
}
