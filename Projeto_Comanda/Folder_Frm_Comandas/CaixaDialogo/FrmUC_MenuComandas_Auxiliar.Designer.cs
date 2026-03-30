namespace Projeto_Comanda.Folder_Frm_Comandas.CaixaDialogo {
    partial class FrmUC_MenuComandas_Auxiliar {
        /// <summary> 
        /// Variável de designer necessária.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary> 
        /// Limpar os recursos que estão sendo usados.
        /// </summary>
        /// <param name="disposing">true se for necessário descartar os recursos gerenciados; caso contrário, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código gerado pelo Designer de Componentes

        /// <summary> 
        /// Método necessário para suporte ao Designer - não modifique 
        /// o conteúdo deste método com o editor de código.
        /// </summary>
        private void InitializeComponent() {
            Lbl_NomeComanda = new Label();
            SuspendLayout();
            // 
            // Lbl_NomeComanda
            // 
            Lbl_NomeComanda.AutoSize = true;
            Lbl_NomeComanda.Font = new Font("Segoe UI Semibold", 11F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_NomeComanda.Location = new Point(24, 14);
            Lbl_NomeComanda.Name = "Lbl_NomeComanda";
            Lbl_NomeComanda.Size = new Size(74, 20);
            Lbl_NomeComanda.TabIndex = 0;
            Lbl_NomeComanda.Text = "Comanda";
            // 
            // FrmUC_MenuComandas_Auxiliar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ControlLight;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(Lbl_NomeComanda);
            Margin = new Padding(22, 3, 3, 5);
            Name = "FrmUC_MenuComandas_Auxiliar";
            Size = new Size(133, 156);
            Click += FrmUC_MenuComandas_Auxiliar_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Lbl_NomeComanda;
    }
}
