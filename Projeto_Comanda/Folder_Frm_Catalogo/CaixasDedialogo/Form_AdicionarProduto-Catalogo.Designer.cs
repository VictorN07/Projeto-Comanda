namespace Projeto_Comanda.Folder_Frm_Catalogo {
    partial class Form_AdicionarProduto_Catalogo {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_AdicionarProduto_Catalogo));
            panel1 = new Panel();
            Lbl_TituloFrm = new Label();
            TxtB_NomeProduto = new TextBox();
            Btn_AdicionarProduto = new Button();
            imageList1 = new ImageList(components);
            Lbl_Auxiliar = new Label();
            Lbl_NomeProduto = new Label();
            CmbB_CategoriaProduto = new ComboBox();
            CheckB_NovaCategoria = new CheckBox();
            Lbl_CategoriaProduto = new Label();
            Lbl_Preco = new Label();
            pictureBox1 = new PictureBox();
            Btn_Cancelar = new Button();
            TxtB_CategoriaProduto = new TextBox();
            TxtB_PrecoProduto = new TextBox();
            Lbl_Auxiliarcategoria = new Label();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(Lbl_TituloFrm);
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(631, 44);
            panel1.TabIndex = 0;
            // 
            // Lbl_TituloFrm
            // 
            Lbl_TituloFrm.AutoSize = true;
            Lbl_TituloFrm.Font = new Font("Arial", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_TituloFrm.ForeColor = Color.White;
            Lbl_TituloFrm.Location = new Point(29, 13);
            Lbl_TituloFrm.Name = "Lbl_TituloFrm";
            Lbl_TituloFrm.Size = new Size(215, 19);
            Lbl_TituloFrm.TabIndex = 0;
            Lbl_TituloFrm.Text = "Adicionando novo Produto";
            // 
            // TxtB_NomeProduto
            // 
            TxtB_NomeProduto.Location = new Point(30, 113);
            TxtB_NomeProduto.Name = "TxtB_NomeProduto";
            TxtB_NomeProduto.Size = new Size(362, 23);
            TxtB_NomeProduto.TabIndex = 1;
            // 
            // Btn_AdicionarProduto
            // 
            Btn_AdicionarProduto.Font = new Font("Segoe UI", 12F);
            Btn_AdicionarProduto.ImageAlign = ContentAlignment.MiddleRight;
            Btn_AdicionarProduto.ImageKey = "aceitar.png";
            Btn_AdicionarProduto.ImageList = imageList1;
            Btn_AdicionarProduto.Location = new Point(32, 295);
            Btn_AdicionarProduto.Name = "Btn_AdicionarProduto";
            Btn_AdicionarProduto.RightToLeft = RightToLeft.No;
            Btn_AdicionarProduto.Size = new Size(177, 31);
            Btn_AdicionarProduto.TabIndex = 2;
            Btn_AdicionarProduto.Text = "Adicionar Produto";
            Btn_AdicionarProduto.UseVisualStyleBackColor = true;
            Btn_AdicionarProduto.Click += Btn_AdicionarProduto_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "aceitar.png");
            imageList1.Images.SetKeyName(1, "cancelar.png");
            // 
            // Lbl_Auxiliar
            // 
            Lbl_Auxiliar.AutoSize = true;
            Lbl_Auxiliar.Font = new Font("Segoe UI", 12F);
            Lbl_Auxiliar.ForeColor = Color.IndianRed;
            Lbl_Auxiliar.Location = new Point(30, 47);
            Lbl_Auxiliar.Name = "Lbl_Auxiliar";
            Lbl_Auxiliar.Size = new Size(273, 21);
            Lbl_Auxiliar.TabIndex = 3;
            Lbl_Auxiliar.Text = "Por favor Preencha todos os campos *";
            // 
            // Lbl_NomeProduto
            // 
            Lbl_NomeProduto.AutoSize = true;
            Lbl_NomeProduto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Lbl_NomeProduto.Location = new Point(30, 95);
            Lbl_NomeProduto.Name = "Lbl_NomeProduto";
            Lbl_NomeProduto.Size = new Size(114, 15);
            Lbl_NomeProduto.TabIndex = 4;
            Lbl_NomeProduto.Text = "Nome do Produto *";
            // 
            // CmbB_CategoriaProduto
            // 
            CmbB_CategoriaProduto.FormattingEnabled = true;
            CmbB_CategoriaProduto.Location = new Point(30, 164);
            CmbB_CategoriaProduto.Name = "CmbB_CategoriaProduto";
            CmbB_CategoriaProduto.Size = new Size(248, 23);
            CmbB_CategoriaProduto.TabIndex = 5;
            // 
            // CheckB_NovaCategoria
            // 
            CheckB_NovaCategoria.AutoSize = true;
            CheckB_NovaCategoria.Location = new Point(284, 166);
            CheckB_NovaCategoria.Name = "CheckB_NovaCategoria";
            CheckB_NovaCategoria.Size = new Size(108, 19);
            CheckB_NovaCategoria.TabIndex = 6;
            CheckB_NovaCategoria.Text = "Nova Categoria";
            CheckB_NovaCategoria.UseVisualStyleBackColor = true;
            CheckB_NovaCategoria.CheckedChanged += CheckB_NovaCategoria_CheckedChanged;
            // 
            // Lbl_CategoriaProduto
            // 
            Lbl_CategoriaProduto.AutoSize = true;
            Lbl_CategoriaProduto.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Lbl_CategoriaProduto.Location = new Point(30, 146);
            Lbl_CategoriaProduto.Name = "Lbl_CategoriaProduto";
            Lbl_CategoriaProduto.Size = new Size(133, 15);
            Lbl_CategoriaProduto.TabIndex = 7;
            Lbl_CategoriaProduto.Text = "Categoria do Produto *";
            // 
            // Lbl_Preco
            // 
            Lbl_Preco.AutoSize = true;
            Lbl_Preco.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Lbl_Preco.Location = new Point(30, 231);
            Lbl_Preco.Name = "Lbl_Preco";
            Lbl_Preco.Size = new Size(112, 15);
            Lbl_Preco.TabIndex = 8;
            Lbl_Preco.Text = "Preço do Produto *";
            // 
            // pictureBox1
            // 
            pictureBox1.Image = Properties.Resources.produto;
            pictureBox1.Location = new Point(435, 113);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(182, 159);
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
            pictureBox1.TabIndex = 11;
            pictureBox1.TabStop = false;
            // 
            // Btn_Cancelar
            // 
            Btn_Cancelar.Font = new Font("Segoe UI", 12F);
            Btn_Cancelar.ImageAlign = ContentAlignment.MiddleRight;
            Btn_Cancelar.ImageKey = "cancelar.png";
            Btn_Cancelar.ImageList = imageList1;
            Btn_Cancelar.Location = new Point(435, 295);
            Btn_Cancelar.Name = "Btn_Cancelar";
            Btn_Cancelar.RightToLeft = RightToLeft.No;
            Btn_Cancelar.Size = new Size(177, 31);
            Btn_Cancelar.TabIndex = 12;
            Btn_Cancelar.Text = "Cancelar Aplicação";
            Btn_Cancelar.UseVisualStyleBackColor = true;
            Btn_Cancelar.Click += Btn_Cancelar_Click;
            // 
            // TxtB_CategoriaProduto
            // 
            TxtB_CategoriaProduto.BackColor = SystemColors.Window;
            TxtB_CategoriaProduto.Location = new Point(30, 193);
            TxtB_CategoriaProduto.Name = "TxtB_CategoriaProduto";
            TxtB_CategoriaProduto.Size = new Size(362, 23);
            TxtB_CategoriaProduto.TabIndex = 10;
            // 
            // TxtB_PrecoProduto
            // 
            TxtB_PrecoProduto.BackColor = SystemColors.Window;
            TxtB_PrecoProduto.Location = new Point(30, 249);
            TxtB_PrecoProduto.Name = "TxtB_PrecoProduto";
            TxtB_PrecoProduto.Size = new Size(362, 23);
            TxtB_PrecoProduto.TabIndex = 15;
            TxtB_PrecoProduto.Text = "0,00";
            TxtB_PrecoProduto.TextAlign = HorizontalAlignment.Right;
            TxtB_PrecoProduto.TextChanged += TxtB_PrecoProduto_TextChanged;
            // 
            // Lbl_Auxiliarcategoria
            // 
            Lbl_Auxiliarcategoria.AutoSize = true;
            Lbl_Auxiliarcategoria.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            Lbl_Auxiliarcategoria.ForeColor = Color.IndianRed;
            Lbl_Auxiliarcategoria.Location = new Point(169, 146);
            Lbl_Auxiliarcategoria.Name = "Lbl_Auxiliarcategoria";
            Lbl_Auxiliarcategoria.Size = new Size(225, 15);
            Lbl_Auxiliarcategoria.TabIndex = 16;
            Lbl_Auxiliarcategoria.Text = "Evite nomes de categoria muito longos.";
            // 
            // Form_AdicionarProduto_Catalogo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(633, 333);
            ControlBox = false;
            Controls.Add(Lbl_Auxiliarcategoria);
            Controls.Add(TxtB_PrecoProduto);
            Controls.Add(Btn_Cancelar);
            Controls.Add(pictureBox1);
            Controls.Add(TxtB_CategoriaProduto);
            Controls.Add(Lbl_Preco);
            Controls.Add(Lbl_CategoriaProduto);
            Controls.Add(CheckB_NovaCategoria);
            Controls.Add(CmbB_CategoriaProduto);
            Controls.Add(Lbl_NomeProduto);
            Controls.Add(Lbl_Auxiliar);
            Controls.Add(Btn_AdicionarProduto);
            Controls.Add(TxtB_NomeProduto);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Form_AdicionarProduto_Catalogo";
            ShowInTaskbar = false;
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Panel panel1;
        private Label Lbl_TituloFrm;
        private TextBox TxtB_NomeProduto;
        private Button Btn_AdicionarProduto;
        private Label Lbl_Auxiliar;
        private Label Lbl_NomeProduto;
        private ComboBox CmbB_CategoriaProduto;
        private CheckBox CheckB_NovaCategoria;
        private Label Lbl_CategoriaProduto;
        private Label Lbl_Preco;
        private ImageList imageList1;
        private PictureBox pictureBox1;
        private Button Btn_Cancelar;
        private TextBox TxtB_CategoriaProduto;
        private TextBox TxtB_PrecoProduto;
        private Label Lbl_Auxiliarcategoria;
    }
}