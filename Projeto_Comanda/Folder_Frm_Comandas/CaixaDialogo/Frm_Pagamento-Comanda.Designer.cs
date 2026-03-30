namespace Projeto_Comanda.Folder_Frm_Comandas.CaixaDialogo {
    partial class Frm_Pagamento_Comanda {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing) {
            if (disposing && (components != null)) {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent() {
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_Pagamento_Comanda));
            panel1 = new Panel();
            label2 = new Label();
            Lbl_ValoRestante = new Label();
            Lbl_TItulo = new Label();
            CmbBox_Metodo = new ComboBox();
            TxtBox_ValorPagamento = new TextBox();
            Lbl_Valor = new Label();
            label1 = new Label();
            CheckBox_AdicionarValor = new CheckBox();
            CheckBox_ReverterPagamento = new CheckBox();
            label3 = new Label();
            label4 = new Label();
            CmbBox_Reverter = new ComboBox();
            Btn_Cancelar = new Button();
            imageList1 = new ImageList(components);
            Btn_Confirmar = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(label2);
            panel1.Controls.Add(Lbl_ValoRestante);
            panel1.Controls.Add(Lbl_TItulo);
            panel1.Location = new Point(1, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(501, 43);
            panel1.TabIndex = 0;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.ForeColor = SystemColors.Desktop;
            label2.Location = new Point(265, 13);
            label2.Name = "label2";
            label2.Size = new Size(124, 21);
            label2.TabIndex = 3;
            label2.Text = "Valor Restante:";
            // 
            // Lbl_ValoRestante
            // 
            Lbl_ValoRestante.AutoSize = true;
            Lbl_ValoRestante.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_ValoRestante.ForeColor = SystemColors.Desktop;
            Lbl_ValoRestante.Location = new Point(386, 13);
            Lbl_ValoRestante.Name = "Lbl_ValoRestante";
            Lbl_ValoRestante.Size = new Size(73, 21);
            Lbl_ValoRestante.TabIndex = 2;
            Lbl_ValoRestante.Text = "R$ 00,00";
            // 
            // Lbl_TItulo
            // 
            Lbl_TItulo.AutoSize = true;
            Lbl_TItulo.Font = new Font("Segoe UI", 12F);
            Lbl_TItulo.ForeColor = SystemColors.Desktop;
            Lbl_TItulo.Location = new Point(11, 8);
            Lbl_TItulo.Name = "Lbl_TItulo";
            Lbl_TItulo.Size = new Size(145, 21);
            Lbl_TItulo.TabIndex = 1;
            Lbl_TItulo.Text = "Area de Pagamento";
            // 
            // CmbBox_Metodo
            // 
            CmbBox_Metodo.FormattingEnabled = true;
            CmbBox_Metodo.Items.AddRange(new object[] { "Crédito", "Débito", "Pix", "Dinheiro" });
            CmbBox_Metodo.Location = new Point(266, 124);
            CmbBox_Metodo.Name = "CmbBox_Metodo";
            CmbBox_Metodo.Size = new Size(214, 23);
            CmbBox_Metodo.TabIndex = 2;
            // 
            // TxtBox_ValorPagamento
            // 
            TxtBox_ValorPagamento.BorderStyle = BorderStyle.FixedSingle;
            TxtBox_ValorPagamento.Location = new Point(12, 124);
            TxtBox_ValorPagamento.Name = "TxtBox_ValorPagamento";
            TxtBox_ValorPagamento.Size = new Size(227, 23);
            TxtBox_ValorPagamento.TabIndex = 3;
            TxtBox_ValorPagamento.TextChanged += textBox1_TextChanged;
            // 
            // Lbl_Valor
            // 
            Lbl_Valor.AutoSize = true;
            Lbl_Valor.Font = new Font("Segoe UI", 10F);
            Lbl_Valor.Location = new Point(12, 102);
            Lbl_Valor.Name = "Lbl_Valor";
            Lbl_Valor.Size = new Size(114, 19);
            Lbl_Valor.TabIndex = 4;
            Lbl_Valor.Text = "Valor Pagamento";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F);
            label1.Location = new Point(261, 102);
            label1.Name = "label1";
            label1.Size = new Size(151, 19);
            label1.TabIndex = 5;
            label1.Text = "Metodo de Pagamento";
            // 
            // CheckBox_AdicionarValor
            // 
            CheckBox_AdicionarValor.AutoSize = true;
            CheckBox_AdicionarValor.Font = new Font("Segoe UI", 11F);
            CheckBox_AdicionarValor.Location = new Point(32, 62);
            CheckBox_AdicionarValor.Name = "CheckBox_AdicionarValor";
            CheckBox_AdicionarValor.Size = new Size(171, 24);
            CheckBox_AdicionarValor.TabIndex = 6;
            CheckBox_AdicionarValor.Text = "Adicionar Pagamento";
            CheckBox_AdicionarValor.UseVisualStyleBackColor = true;
            CheckBox_AdicionarValor.Click += CheckBox_AdicionarValor_CheckedChanged;
            // 
            // CheckBox_ReverterPagamento
            // 
            CheckBox_ReverterPagamento.AutoSize = true;
            CheckBox_ReverterPagamento.Font = new Font("Segoe UI", 11F);
            CheckBox_ReverterPagamento.Location = new Point(289, 62);
            CheckBox_ReverterPagamento.Name = "CheckBox_ReverterPagamento";
            CheckBox_ReverterPagamento.Size = new Size(162, 24);
            CheckBox_ReverterPagamento.TabIndex = 7;
            CheckBox_ReverterPagamento.Text = "Reverter Pagamento";
            CheckBox_ReverterPagamento.UseVisualStyleBackColor = true;
            CheckBox_ReverterPagamento.Click += checkBox_ReverterPagamento_CheckedChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.BackColor = Color.Transparent;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(1, 83);
            label3.Name = "label3";
            label3.Size = new Size(501, 19);
            label3.TabIndex = 8;
            label3.Text = "----------------------------------------------------------------------------------";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(160, 165);
            label4.Name = "label4";
            label4.Size = new Size(165, 15);
            label4.TabIndex = 9;
            label4.Text = "Pagamento para ser Revertido";
            // 
            // CmbBox_Reverter
            // 
            CmbBox_Reverter.FormattingEnabled = true;
            CmbBox_Reverter.Location = new Point(12, 183);
            CmbBox_Reverter.Name = "CmbBox_Reverter";
            CmbBox_Reverter.Size = new Size(468, 23);
            CmbBox_Reverter.TabIndex = 10;
            // 
            // Btn_Cancelar
            // 
            Btn_Cancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Btn_Cancelar.ImageAlign = ContentAlignment.MiddleRight;
            Btn_Cancelar.ImageKey = "cancelar.png";
            Btn_Cancelar.ImageList = imageList1;
            Btn_Cancelar.Location = new Point(360, 236);
            Btn_Cancelar.Name = "Btn_Cancelar";
            Btn_Cancelar.Padding = new Padding(0, 0, 10, 0);
            Btn_Cancelar.Size = new Size(120, 29);
            Btn_Cancelar.TabIndex = 11;
            Btn_Cancelar.Text = "Cancelar";
            Btn_Cancelar.UseVisualStyleBackColor = true;
            Btn_Cancelar.Click += button1_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "aceitar.png");
            imageList1.Images.SetKeyName(1, "cancelar.png");
            // 
            // Btn_Confirmar
            // 
            Btn_Confirmar.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Btn_Confirmar.ImageAlign = ContentAlignment.MiddleRight;
            Btn_Confirmar.ImageKey = "aceitar.png";
            Btn_Confirmar.ImageList = imageList1;
            Btn_Confirmar.Location = new Point(12, 236);
            Btn_Confirmar.Name = "Btn_Confirmar";
            Btn_Confirmar.Padding = new Padding(0, 0, 10, 0);
            Btn_Confirmar.Size = new Size(120, 29);
            Btn_Confirmar.TabIndex = 12;
            Btn_Confirmar.Text = "Confirmar";
            Btn_Confirmar.UseVisualStyleBackColor = true;
            Btn_Confirmar.Click += Btn_Confirmar_Click;
            // 
            // Frm_Pagamento_Comanda
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(504, 276);
            ControlBox = false;
            Controls.Add(Btn_Confirmar);
            Controls.Add(Btn_Cancelar);
            Controls.Add(CmbBox_Reverter);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(CheckBox_ReverterPagamento);
            Controls.Add(CheckBox_AdicionarValor);
            Controls.Add(label1);
            Controls.Add(Lbl_Valor);
            Controls.Add(TxtBox_ValorPagamento);
            Controls.Add(CmbBox_Metodo);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Frm_Pagamento_Comanda";
            ShowInTaskbar = false;
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label Lbl_TItulo;
        private ComboBox CmbBox_Metodo;
        private TextBox TxtBox_ValorPagamento;
        private Label Lbl_Valor;
        private Label label1;
        private CheckBox CheckBox_AdicionarValor;
        private CheckBox CheckBox_ReverterPagamento;
        private Label label2;
        private Label label3;
        private Label label4;
        private ComboBox CmbBox_Reverter;
        private Button Btn_Cancelar;
        private Button Btn_Confirmar;
        private ImageList imageList1;
        public Label Lbl_ValoRestante;
    }
}