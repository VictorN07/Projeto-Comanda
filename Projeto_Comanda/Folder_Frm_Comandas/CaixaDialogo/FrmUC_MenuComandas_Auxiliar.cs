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
    public partial class FrmUC_MenuComandas_Auxiliar : UserControl {
        
        public FrmUC_Comanda comanda;
        public FrmUC_MenuComandas_Auxiliar(int contador, FrmUC_Comanda comanda) {
            InitializeComponent();
            Lbl_NomeComanda.Text = $"Comanda {contador}";
            this.comanda = comanda;
            
        }

        private void FrmUC_MenuComandas_Auxiliar_Click(object sender, EventArgs e) {
            comanda.BringToFront();
        }
    }
}
