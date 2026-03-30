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

namespace Projeto_Comanda {
    public partial class FrmUC_Comanda_Produto : UserControl {
        public event EventHandler BotaoClicadoNoFilho;
        public event EventHandler ValorAlterado;
        int Contador = 0;
        public Produto Produto;
        public string UltimaOperacao { get; private set; }
        public FrmUC_Comanda_Produto() {
            InitializeComponent();
        }

        private void FrmUC_Comanda_Produto_Click(object sender, EventArgs e) {
            BotaoClicadoNoFilho?.Invoke(this, EventArgs.Empty);
        }

        private void Btn_Mais_Click(object sender, EventArgs e) {
            Contador++;
            Lbl_Contador.Text = Contador.ToString();
            this.UltimaOperacao = "SOMA";
            ValorAlterado?.Invoke(this, EventArgs.Empty);
        }

        private void Btn_Menos_Click(object sender, EventArgs e) {
            if(Contador > 0) {
                Contador--;
                this.UltimaOperacao = "SUBTRACAO";
                Lbl_Contador.Text = Contador.ToString();
                ValorAlterado?.Invoke(this, EventArgs.Empty);
            }
        }
    }
}
