namespace Projeto_Comanda
{
    public partial class Frm_Principal : Form {
        FrmUC_Comanda uc1 = new FrmUC_Comanda();
        FrmUC_PaginaCatalogo uc2 = new FrmUC_PaginaCatalogo();
        FrmUC_PaginSobre uc4 = new FrmUC_PaginSobre();
        public Frm_Principal() {
            InitializeComponent();
            IniciarUserControls();
        }

        public void IniciarUserControls() {
            Pnl_Conteudo.Controls.Add(uc1);
            Pnl_Conteudo.Controls.Add(uc2);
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
