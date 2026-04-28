using Projeto_Comanda.Folder_Frm_Comandas.CaixaDialogo;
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
    public partial class FrmUC_Comanda : UserControl {
        private FrmUC_MenuComandas refMenuComanda;//refencia apenas para BringToFront do Menu
        private List<PagamentosVenda> MetodosDePagamentos = new List<PagamentosVenda>();
        public event EventHandler? FecharComanda; //Evento que fecharar Panel no MenuComandas
        private string selecionado;//Qual produto foi selecionado
        private decimal ValorTotal;
        public int IDComanda;//Id para referenciar a venda
        public FrmUC_Comanda(int contador, FrmUC_MenuComandas refMenuComanda) {
            InitializeComponent();
            IDComanda = contador;
            Lbl_NomeComanda.Text = $"Mesa{IDComanda}";
            this.refMenuComanda = refMenuComanda;
        }

        //verificar qual produto foi clicado, auxiliando evento: Remover
        private void MeuUserControl_BotaoClicadoNoFilho(object sender, EventArgs e) {
            var ucSelecionado = sender as FrmUC_Comanda_Produto;
            selecionado = ucSelecionado!.Lbl_IdProduto.Text;
            ucSelecionado.BackColor = Color.SkyBlue;
            foreach (Control item in FlowLP_ListaProdutos.Controls) {
                if (item is FrmUC_Comanda_Produto ucNaLista) {
                    if (ucNaLista.Lbl_IdProduto.Text != ucSelecionado.Lbl_IdProduto.Text) {
                        ucNaLista.BackColor = Color.White;
                    }
                }
            }
        }

        //Evento Alterar Label de valor total
        private void ValorTotalAlterado(object sender, EventArgs e) {
            var frmProduto = sender as FrmUC_Comanda_Produto;
            var precoPego = frmProduto.Produto.Preco;
            if (frmProduto.UltimaOperacao == "SOMA") {
                ValorTotal += precoPego;
            }
            if (frmProduto.UltimaOperacao == "SUBTRACAO") {
                ValorTotal -= precoPego;
            }
            Lbl_valorTotal.Text = ValorTotal.ToString("C2");

        }

        //Evento Adicionar novo produto a comanda
        private void Btn_Adicionar_Click(object sender, EventArgs e) {
            if (!MetodosAuxiliaresDB.VerificaProdutosExistente(true)) return;
            FrmUC_Comanda_Produto uc = new FrmUC_Comanda_Produto();
            uc.Size = new Size(480, 58);
            uc.BotaoClicadoNoFilho += MeuUserControl_BotaoClicadoNoFilho!;
            uc.ValorAlterado += ValorTotalAlterado!; // 
            Frm_AdicionarProduto_Comanda adicionar = new Frm_AdicionarProduto_Comanda(uc);
            DialogResult respostaAdicao = adicionar.ShowDialog();
            if (respostaAdicao == DialogResult.OK) {
                FlowLP_ListaProdutos.Controls.Add(uc);
            } else if (adicionar.DialogResult == DialogResult.Cancel) {
                uc.ValorAlterado -= ValorTotalAlterado!;
                uc.BotaoClicadoNoFilho -= MeuUserControl_BotaoClicadoNoFilho;
            }
            ReorganizarComanda();
        }


        //Evento Remover Produto da comanda
        private void Btn_Remover_Click(object sender, EventArgs e) {
            var ucParaRemover = FlowLP_ListaProdutos.Controls.OfType<FrmUC_Comanda_Produto>().FirstOrDefault(uc => uc.Lbl_IdProduto.Text == selecionado);
            if (ucParaRemover != null) {
                FlowLP_ListaProdutos.Controls.Remove(ucParaRemover);
                ucParaRemover.Dispose();
            }
            ReorganizarComanda();
        }

        //Reogarniza Produtos por ordem de chegada
        private void ReorganizarComanda() {
            int ordem = 0;
            foreach (var intem in FlowLP_ListaProdutos.Controls) {
                ordem++;
                if (intem is FrmUC_Comanda_Produto produto) produto.Lbl_IdProduto.Text = ordem.ToString();
            }
        }

        //Evento do Btn para voltar pro menuComanda
        private void VoltarMenuComanda_Click(object sender, EventArgs e) {
            refMenuComanda.BringToFront();
        }

        //Evento para Cancelar a comanda, fazendo toda a operações ja feitas serem cancelada
        private void Btn_Cancelar_Click(object sender, EventArgs e) {
            DialogResult resultado = MessageBox.Show("Deseja Cancelar a comanda?", "Cancelando a comanda", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (resultado == DialogResult.Yes) {
                FecharComanda?.Invoke(this, EventArgs.Empty);
                this.Dispose();
            }
        }

        //fechar comanda e adicionar produto na tabela vendas
        private void Btn_Encerrar_Click(object sender, EventArgs e) {
            DialogResult resultado = DialogResult.None;
            //Verificação para ver se ouverar erros
            if (ValorTotal == 0) {
                MessageBox.Show("Não é possivel Encerrar a comanda com Valor Total igual a R$00,00. Para evitar problema no sistema utilize o botão 'Cancelar Comanda' para finaliza-la", "Impossivel Encerrar comanda", MessageBoxButtons.OK, MessageBoxIcon.Information);
            } else if (ValorTotal != decimal.Parse(Label_ValorJaPago.Text.Replace("R$", ""))) {
                resultado = MessageBox.Show($"Parece que ainda falta R${ValorTotal - decimal.Parse(Label_ValorJaPago.Text.Replace("R$", ""))}, Deseja realmente finalizar a comanda?", "Encerrar a comanda", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            } else if (ValorTotal == decimal.Parse(Label_ValorJaPago.Text.Replace("R$", ""))) {
                resultado = MessageBox.Show("Deseja finalizar a comanda?", "Encerrar a comanda", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            }

            //adicionando Produto a comando caso tudo ja esteja verificado
            if (resultado == DialogResult.Yes) {
                
                using (var db = new DataContext()) {
                    Vendas vendaComanda = new Vendas() {
                        HorarioVenda = DateTime.Now,
                        ValorTotal = Decimal.Parse(Lbl_valorTotal.Text.Replace("R$", ""))
                    };
                    foreach (FrmUC_Comanda_Produto produtos in FlowLP_ListaProdutos.Controls) {
                        vendaComanda.Itens.Add(new ItemVenda {
                            ProdutoId = produtos.Produto.Id,
                            ValorUnitario = produtos.Produto.Preco,
                            Quantidade = int.Parse(produtos.Lbl_Contador.Text),
                            ValorSomado = produtos.Produto.Preco * decimal.Parse(produtos.Lbl_Contador.Text)
                        });
                    }
                    if (MetodosDePagamentos.Count > 0) {
                        foreach (PagamentosVenda metodos in MetodosDePagamentos) {
                            vendaComanda.MetodosDePagamento.Add(metodos);
                        }
                    } else if (MetodosDePagamentos.Count == 0) {
                        vendaComanda.MetodosDePagamento.Add(new PagamentosVenda {
                            Valor = 0,
                            Metodo = "Metodo não adicionado"
                        });
                    }
                    db.Vendas.Add(vendaComanda);
                    db.SaveChanges();
                    FecharComanda?.Invoke(this, EventArgs.Empty);
                    ComunicadorFormularios.NotificarFinalizacaoDePedido(e);
                    this.Dispose();
                }
            }
        }

        //Evento para alterar label de falor ja pago(falor ja pago é pego diretamento da operação do MetodoPagamento)
        private void AtualizarValorTotalLabel(object sender, EventArgs e) {
            decimal total = 0;
            foreach (PagamentosVenda var in MetodosDePagamentos) {
                total += var.Valor;
            }
            Label_ValorJaPago.Text = total.ToString("C2");
        }

        //Aciona Frm para Metodo de Pagamento
        //O metodo de pagamento pode ser chamado varias vezes
        private void Btn_MetodoPagamento_Click(object sender, EventArgs e) {
            if (decimal.Parse(Lbl_valorTotal.Text.Replace("R$", "")) > 0) {
                decimal Restante = decimal.Parse(Lbl_valorTotal.Text.Replace("R$", "")) - decimal.Parse(Label_ValorJaPago.Text.Replace("R$", ""));
                var Pagamento = new Frm_Pagamento_Comanda(MetodosDePagamentos);
                Pagamento.Lbl_ValoRestante.Text = Restante.ToString("C2");
                Pagamento.AtualizarValor += AtualizarValorTotalLabel!;
                Pagamento.ShowDialog();
            } else MessageBox.Show("Valor total precisa ser maior que R$00,00. Impossivel adicionar pagamento!", "Impossivel adicionar pagamento", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

    }
}
