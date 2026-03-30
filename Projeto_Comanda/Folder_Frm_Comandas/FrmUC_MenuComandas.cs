using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Microsoft.EntityFrameworkCore.DbLoggerCategory.Database;

namespace Projeto_Comanda.Folder_Frm_Comandas.CaixaDialogo {
    public partial class FrmUC_MenuComandas : UserControl {
        int Contador = 0;// contador para o Id da comanda do **DIA**
        Panel refPanel;//Referencia para Mostra Comanda no PanelPrincipal. um auxiliar
        public FrmUC_MenuComandas(Panel refPanel) {
            InitializeComponent();
            this.refPanel = refPanel;
        }

        //Evento para adicionar uma nova comanda dentro do panel do MenuComanda
        private void Btn_AdicionarComanda_Click(object sender, EventArgs e) {
            Contador++;
            DialogResult result = MessageBox.Show("Deseja Adicionar uma nova comanda?", "Adicionar comanda", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (result == DialogResult.Yes) {
                FrmUC_Comanda novaComanda = new FrmUC_Comanda(Contador, this);
                novaComanda.Dock = DockStyle.Fill;
                novaComanda.FecharComanda += ApagarComanda;
                refPanel.Controls.Add(novaComanda);
                novaComanda.BringToFront();
                FrmUC_MenuComandas_Auxiliar auxliarComanda = new FrmUC_MenuComandas_Auxiliar(Contador, novaComanda);
                FlwLytPnl_MenuComanda.Controls.Add(auxliarComanda);
            }
        }

        //EventoPai: Para ser invocado pelos objetos filhos avisando que já pode ser fechado/Encerrado
        private void ApagarComanda(object sender, EventArgs e) {
            foreach(var comanda in FlwLytPnl_MenuComanda.Controls) {
                if (comanda is not null) {
                    var auxilar = comanda as FrmUC_MenuComandas_Auxiliar;
                    if (auxilar.comanda == sender as FrmUC_Comanda) {
                        FlwLytPnl_MenuComanda.Controls.Remove(auxilar);
                    }
                }
            }
            
        }
    }
}
