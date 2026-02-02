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
    public partial class FrmUC_Comanda_Produto : UserControl {
        public event EventHandler BotaoClicadoNoFilho;
        public FrmUC_Comanda_Produto() {
            InitializeComponent();
        }

        private void FrmUC_Comanda_Produto_Click(object sender, EventArgs e) {
            BotaoClicadoNoFilho?.Invoke(this, EventArgs.Empty);
        }
    }
}
