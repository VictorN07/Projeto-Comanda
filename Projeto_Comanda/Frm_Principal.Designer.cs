namespace Projeto_Comanda
{
    partial class Frm_Principal
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Principal));
            panel1 = new Panel();
            Lbl_Titulo = new Label();
            panel2 = new Panel();
            Btn_Sobre = new Button();
            Btn_Metricas = new Button();
            Btn_Catalogo = new Button();
            Btn_Comandas = new Button();
            Pnl_Conteudo = new Panel();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = Color.FromArgb(94, 159, 163);
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(Lbl_Titulo);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(844, 68);
            panel1.TabIndex = 0;
            // 
            // Lbl_Titulo
            // 
            Lbl_Titulo.AutoSize = true;
            Lbl_Titulo.Font = new Font("Arial", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_Titulo.ForeColor = SystemColors.Menu;
            Lbl_Titulo.Location = new Point(11, 17);
            Lbl_Titulo.Name = "Lbl_Titulo";
            Lbl_Titulo.Size = new Size(254, 32);
            Lbl_Titulo.TabIndex = 0;
            Lbl_Titulo.Text = "Pagina Comandas";
            // 
            // panel2
            // 
            panel2.BackColor = Color.FromArgb(137, 179, 153);
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(Btn_Sobre);
            panel2.Controls.Add(Btn_Metricas);
            panel2.Controls.Add(Btn_Catalogo);
            panel2.Controls.Add(Btn_Comandas);
            panel2.Dock = DockStyle.Left;
            panel2.Location = new Point(0, 68);
            panel2.Name = "panel2";
            panel2.Size = new Size(123, 401);
            panel2.TabIndex = 1;
            // 
            // Btn_Sobre
            // 
            Btn_Sobre.BackColor = Color.Gray;
            Btn_Sobre.FlatStyle = FlatStyle.Flat;
            Btn_Sobre.Font = new Font("Arial", 15F);
            Btn_Sobre.Location = new Point(3, 165);
            Btn_Sobre.Name = "Btn_Sobre";
            Btn_Sobre.Size = new Size(130, 34);
            Btn_Sobre.TabIndex = 3;
            Btn_Sobre.Text = "Sobre";
            Btn_Sobre.UseVisualStyleBackColor = false;
            Btn_Sobre.Click += Btn_Sobre_Click;
            // 
            // Btn_Metricas
            // 
            Btn_Metricas.BackColor = Color.Gray;
            Btn_Metricas.FlatStyle = FlatStyle.Flat;
            Btn_Metricas.Font = new Font("Arial", 15F);
            Btn_Metricas.Location = new Point(3, 115);
            Btn_Metricas.Name = "Btn_Metricas";
            Btn_Metricas.Size = new Size(130, 34);
            Btn_Metricas.TabIndex = 2;
            Btn_Metricas.Text = "Métricas";
            Btn_Metricas.UseVisualStyleBackColor = false;
            Btn_Metricas.Click += Btn_Metricas_Click;
            // 
            // Btn_Catalogo
            // 
            Btn_Catalogo.BackColor = Color.Gray;
            Btn_Catalogo.FlatStyle = FlatStyle.Flat;
            Btn_Catalogo.Font = new Font("Arial", 15F);
            Btn_Catalogo.Location = new Point(3, 67);
            Btn_Catalogo.Name = "Btn_Catalogo";
            Btn_Catalogo.Size = new Size(130, 34);
            Btn_Catalogo.TabIndex = 1;
            Btn_Catalogo.Text = "Catálogo";
            Btn_Catalogo.UseVisualStyleBackColor = false;
            Btn_Catalogo.Click += Btn_Catalogo_Click;
            // 
            // Btn_Comandas
            // 
            Btn_Comandas.BackColor = Color.White;
            Btn_Comandas.FlatStyle = FlatStyle.Flat;
            Btn_Comandas.Font = new Font("Arial", 15F);
            Btn_Comandas.Location = new Point(3, 17);
            Btn_Comandas.Name = "Btn_Comandas";
            Btn_Comandas.Size = new Size(130, 34);
            Btn_Comandas.TabIndex = 0;
            Btn_Comandas.Text = "Comandas";
            Btn_Comandas.UseVisualStyleBackColor = false;
            Btn_Comandas.Click += Btn_Comandas_Click;
            // 
            // Pnl_Conteudo
            // 
            Pnl_Conteudo.BackColor = SystemColors.Control;
            Pnl_Conteudo.Dock = DockStyle.Fill;
            Pnl_Conteudo.Location = new Point(123, 68);
            Pnl_Conteudo.Name = "Pnl_Conteudo";
            Pnl_Conteudo.Size = new Size(721, 401);
            Pnl_Conteudo.TabIndex = 2;
            // 
            // Frm_Principal
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(844, 469);
            Controls.Add(Pnl_Conteudo);
            Controls.Add(panel2);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Icon = (Icon)resources.GetObject("$this.Icon");
            MaximizeBox = false;
            Name = "Frm_Principal";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Projeto Comanda";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Panel panel2;
        private Label Lbl_Titulo;
        private Button Btn_Comandas;
        private Button Btn_Sobre;
        private Button Btn_Metricas;
        private Button Btn_Catalogo;
        public Panel Pnl_Conteudo;
    }
}
