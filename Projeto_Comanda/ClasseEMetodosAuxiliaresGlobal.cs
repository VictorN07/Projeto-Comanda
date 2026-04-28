using Projeto_ComandaBiblioteca;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Projeto_Comanda {
    public static class ComunicadorFormularios {

        public static event EventHandler UmPedidoFinalizado;

        public static void NotificarFinalizacaoDePedido(EventArgs e) {
            UmPedidoFinalizado?.Invoke(null, e);
        }
    }

    public static class MetodosAuxiliaresDB {

        /// <summary>
        /// Verifica se a quantidade de vendas é maior que 0
        /// </summary>
        /// <param name="MensagemDeAviso">Informar uma mensagem de aviso. Parametro começa como False</param>
        /// <returns>retorna true se maior que 0, se não retorna false</returns>
        public static bool VerificarVendasExistente(bool MensagemDeAviso = false) {
            using (var db = new DataContext()) {
                if (db.Vendas.Count() > 0) {
                    return true;
                } else {
                    if (MensagemDeAviso) {
                        MessageBox.Show("Opa! Parece que você ainda não tem nenhuma venda registrada!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    return false;
                }
            }
        }

        /// <summary>
        /// Verifica se a quantidade de produtos é maior que 0
        /// </summary>
        /// <param name="MensagemDeAviso">Informar uma mensagem de aviso. Parametro começa como False</param>
        /// <returns>retorna true se maior que 0, se não retorna false</returns>
        public static bool VerificaProdutosExistente(bool MensagemDeAviso = false) {
            using (var db = new DataContext()) {
                if (db.Produtos.Count() > 0) {
                    return true;
                } else {
                    if (MensagemDeAviso) {
                        MessageBox.Show("Opa! Parece que você ainda não tem nenhuma venda registrada!", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    return false;
                }
            }
        }
    }
}
