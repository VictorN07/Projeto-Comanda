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
    public partial class FrmUC_PaginSobre : UserControl {
        public FrmUC_PaginSobre() {
            InitializeComponent();
        }

        private void Btn_Github_Click(object sender, EventArgs e) {
            string url = "https://github.com/VictorN07";
            try {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo {
                    FileName = url,
                    UseShellExecute = true
                });
            } catch (Exception ex) {
                MessageBox.Show("Não foi possivel abrir o link: " + ex.Message);
            }

        }

        
    }
}
