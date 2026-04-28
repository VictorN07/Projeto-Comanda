namespace Projeto_Comanda.Folder_Frm_Metricas {
    partial class FrmUC_Metricas {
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
            Btn_Exportar = new Button();
            panel1 = new Panel();
            Lbl_QuantidadeVendas = new Label();
            label1 = new Label();
            DateTime_DiaSelecionado = new DateTimePicker();
            panel2 = new Panel();
            Lbl_ValorTotalBruto = new Label();
            label4 = new Label();
            label5 = new Label();
            panel3 = new Panel();
            Lbl_ProdutoMaisVendido = new Label();
            label7 = new Label();
            panel4 = new Panel();
            label8 = new Label();
            label9 = new Label();
            label10 = new Label();
            label11 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            panel3.SuspendLayout();
            panel4.SuspendLayout();
            SuspendLayout();
            // 
            // Btn_Exportar
            // 
            Btn_Exportar.Font = new Font("Segoe UI", 12F);
            Btn_Exportar.Location = new Point(439, 282);
            Btn_Exportar.Name = "Btn_Exportar";
            Btn_Exportar.Size = new Size(269, 39);
            Btn_Exportar.TabIndex = 0;
            Btn_Exportar.Text = "Exportar metricas para Planilha";
            Btn_Exportar.UseVisualStyleBackColor = true;
            Btn_Exportar.Click += Btn_Exportar_Click;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.Control;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(Lbl_QuantidadeVendas);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(35, 12);
            panel1.Name = "panel1";
            panel1.Size = new Size(114, 92);
            panel1.TabIndex = 1;
            // 
            // Lbl_QuantidadeVendas
            // 
            Lbl_QuantidadeVendas.AutoSize = true;
            Lbl_QuantidadeVendas.Font = new Font("Segoe UI", 25F, FontStyle.Bold);
            Lbl_QuantidadeVendas.Location = new Point(36, 30);
            Lbl_QuantidadeVendas.Name = "Lbl_QuantidadeVendas";
            Lbl_QuantidadeVendas.Size = new Size(40, 46);
            Lbl_QuantidadeVendas.TabIndex = 1;
            Lbl_QuantidadeVendas.Text = "0";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            label1.Location = new Point(12, 0);
            label1.Name = "label1";
            label1.Size = new Size(88, 30);
            label1.TabIndex = 0;
            label1.Text = "Quantidade de\r\n vendas";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // DateTime_DiaSelecionado
            // 
            DateTime_DiaSelecionado.Format = DateTimePickerFormat.Short;
            DateTime_DiaSelecionado.Location = new Point(187, 46);
            DateTime_DiaSelecionado.Name = "DateTime_DiaSelecionado";
            DateTime_DiaSelecionado.Size = new Size(96, 23);
            DateTime_DiaSelecionado.TabIndex = 2;
            DateTime_DiaSelecionado.Value = new DateTime(2026, 4, 18, 0, 0, 0, 0);
            DateTime_DiaSelecionado.ValueChanged += DateTime_DiaSelecionado_ValueChanged;
            // 
            // panel2
            // 
            panel2.BackColor = SystemColors.Control;
            panel2.BorderStyle = BorderStyle.FixedSingle;
            panel2.Controls.Add(Lbl_ValorTotalBruto);
            panel2.Controls.Add(label4);
            panel2.Location = new Point(186, 12);
            panel2.Name = "panel2";
            panel2.Size = new Size(154, 92);
            panel2.TabIndex = 3;
            // 
            // Lbl_ValorTotalBruto
            // 
            Lbl_ValorTotalBruto.AutoSize = true;
            Lbl_ValorTotalBruto.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            Lbl_ValorTotalBruto.Location = new Point(33, 43);
            Lbl_ValorTotalBruto.Name = "Lbl_ValorTotalBruto";
            Lbl_ValorTotalBruto.Size = new Size(78, 28);
            Lbl_ValorTotalBruto.TabIndex = 1;
            Lbl_ValorTotalBruto.Text = "R$0,00";
            Lbl_ValorTotalBruto.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Underline);
            label4.Location = new Point(13, 9);
            label4.Name = "label4";
            label4.Size = new Size(136, 21);
            label4.TabIndex = 0;
            label4.Text = "Valor total bruto\r\n";
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 14.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(28, 44);
            label5.Name = "label5";
            label5.Size = new Size(153, 25);
            label5.TabIndex = 4;
            label5.Text = "Metricas do dia:";
            // 
            // panel3
            // 
            panel3.BackColor = SystemColors.Control;
            panel3.BorderStyle = BorderStyle.FixedSingle;
            panel3.Controls.Add(Lbl_ProdutoMaisVendido);
            panel3.Controls.Add(label7);
            panel3.Location = new Point(35, 119);
            panel3.Name = "panel3";
            panel3.Size = new Size(305, 96);
            panel3.TabIndex = 4;
            // 
            // Lbl_ProdutoMaisVendido
            // 
            Lbl_ProdutoMaisVendido.AutoSize = true;
            Lbl_ProdutoMaisVendido.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            Lbl_ProdutoMaisVendido.Location = new Point(9, 39);
            Lbl_ProdutoMaisVendido.Name = "Lbl_ProdutoMaisVendido";
            Lbl_ProdutoMaisVendido.Size = new Size(107, 20);
            Lbl_ProdutoMaisVendido.TabIndex = 1;
            Lbl_ProdutoMaisVendido.Text = "Sem Produtos";
            Lbl_ProdutoMaisVendido.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 12F, FontStyle.Bold | FontStyle.Underline);
            label7.Location = new Point(59, 9);
            label7.Name = "label7";
            label7.Size = new Size(179, 21);
            label7.TabIndex = 0;
            label7.Text = "Produto mais vendido";
            label7.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panel4
            // 
            panel4.BackColor = SystemColors.ControlLight;
            panel4.BorderStyle = BorderStyle.Fixed3D;
            panel4.Controls.Add(panel1);
            panel4.Controls.Add(panel3);
            panel4.Controls.Add(panel2);
            panel4.Location = new Point(28, 75);
            panel4.Name = "panel4";
            panel4.Size = new Size(392, 246);
            panel4.TabIndex = 5;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(439, 139);
            label8.Name = "label8";
            label8.Size = new Size(274, 42);
            label8.TabIndex = 6;
            label8.Text = "Para conseguir ver todas as metricas\r\n é necessario exportar a planilha";
            label8.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(446, 75);
            label9.Name = "label9";
            label9.Size = new Size(267, 42);
            label9.TabIndex = 7;
            label9.Text = "As metricas dessa paginas\r\n é apenas para pequenas consultars";
            label9.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label10.ForeColor = Color.Firebrick;
            label10.Location = new Point(454, 218);
            label10.Name = "label10";
            label10.Size = new Size(248, 57);
            label10.TabIndex = 8;
            label10.Text = "(Obs: Antes de exportar\r\n a planilha selecione a data\r\n que deseja ver as metricas/Vendas)";
            label10.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI", 15F, FontStyle.Bold);
            label11.ForeColor = Color.Firebrick;
            label11.Location = new Point(299, 41);
            label11.Name = "label11";
            label11.Size = new Size(50, 28);
            label11.TabIndex = 9;
            label11.Text = "<---";
            label11.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // FrmUC_Metricas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label11);
            Controls.Add(label10);
            Controls.Add(label9);
            Controls.Add(label8);
            Controls.Add(panel4);
            Controls.Add(label5);
            Controls.Add(DateTime_DiaSelecionado);
            Controls.Add(Btn_Exportar);
            Name = "FrmUC_Metricas";
            Size = new Size(718, 392);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            panel3.ResumeLayout(false);
            panel3.PerformLayout();
            panel4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Btn_Exportar;
        private Panel panel1;
        private DateTimePicker DateTime_DiaSelecionado;
        private Label label1;
        private Label Lbl_QuantidadeVendas;
        private Panel panel2;
        private Label Lbl_ValorTotalBruto;
        private Label label4;
        private Label label5;
        private Panel panel3;
        private Label Lbl_ProdutoMaisVendido;
        private Label label7;
        private Panel panel4;
        private Label label8;
        private Label label9;
        private Label label10;
        private Label label11;
    }
}
