using Projeto_Comanda.Folder_Frm_Comandas.CaixaDialogo;
using Projeto_Comanda.Folder_Frm_Metricas;
namespace Projeto_Comanda
{
    public partial class Frm_Principal : Form {
        FrmUC_MenuComandas uc1;
        FrmUC_PaginaCatalogo uc2;
        FrmUC_PaginSobre uc4;
        FrmUC_Metricas uc3;
        public Frm_Principal() {
            InitializeComponent();
            uc1 = new FrmUC_MenuComandas(Pnl_Conteudo);
            uc2 = new FrmUC_PaginaCatalogo();
            uc3 = new FrmUC_Metricas();
            uc4 = new FrmUC_PaginSobre();
            IniciarUserControls();

        }

        public void IniciarUserControls() {
            Pnl_Conteudo.Controls.Add(uc1);
            Pnl_Conteudo.Controls.Add(uc2);
            Pnl_Conteudo.Controls.Add(uc3);
            Pnl_Conteudo.Controls.Add(uc4);
            uc2.Dock= DockStyle.Fill;
            uc4.Dock = DockStyle.Fill;

            uc1.BringToFront();
        }
        private void Btn_Comandas_Click(object sender, EventArgs e) {
            Btn_Comandas.BackColor = Color.White;
            Btn_Catalogo.BackColor = Color.Gray;
            Btn_Metricas.BackColor = Color.Gray;
            Btn_Sobre.BackColor = Color.Gray;
            Lbl_Titulo.Text = "Pagina Comandas";
            uc1.BringToFront();
        }
        private void Btn_Catalogo_Click(object sender, EventArgs e) {
            Btn_Comandas.BackColor = Color.Gray;
            Btn_Catalogo.BackColor = Color.White;
            Btn_Metricas.BackColor = Color.Gray;
            Btn_Sobre.BackColor = Color.Gray;
            Lbl_Titulo.Text = "Pagina Catalogo";
            uc2.BringToFront();
        }
        private void Btn_Metricas_Click(object sender, EventArgs e) {
            Btn_Comandas.BackColor = Color.Gray;
            Btn_Catalogo.BackColor = Color.Gray;
            Btn_Metricas.BackColor = Color.White;
            Btn_Sobre.BackColor = Color.Gray;
            Lbl_Titulo.Text = "Pagina Metricas";
            uc3.BringToFront();
        }

        private void Btn_Sobre_Click(object sender, EventArgs e) {
            Btn_Comandas.BackColor = Color.Gray;
            Btn_Catalogo.BackColor = Color.Gray;
            Btn_Metricas.BackColor = Color.Gray;
            Btn_Sobre.BackColor = Color.White;
            Lbl_Titulo.Text = "Pagina Sobre";
            uc4.BringToFront();
        }

       
    }
}
