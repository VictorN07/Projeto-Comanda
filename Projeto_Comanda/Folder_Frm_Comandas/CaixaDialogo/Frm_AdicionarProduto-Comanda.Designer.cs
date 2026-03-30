namespace Projeto_Comanda.Folder_Frm_Comandas.CaixaDialogo {
    partial class Frm_AdicionarProduto_Comanda {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Frm_AdicionarProduto_Comanda));
            panel1 = new Panel();
            Lbl_Titulo = new Label();
            CmbB_Produtos = new ComboBox();
            Btn_AdicionarProduto = new Button();
            imageList1 = new ImageList(components);
            Btn_Cancelar = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // panel1
            // 
            panel1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.Controls.Add(Lbl_Titulo);
            panel1.Location = new Point(2, 1);
            panel1.Name = "panel1";
            panel1.Size = new Size(402, 34);
            panel1.TabIndex = 0;
            // 
            // Lbl_Titulo
            // 
            Lbl_Titulo.AutoSize = true;
            Lbl_Titulo.Location = new Point(26, 8);
            Lbl_Titulo.Name = "Lbl_Titulo";
            Lbl_Titulo.Size = new Size(168, 15);
            Lbl_Titulo.TabIndex = 0;
            Lbl_Titulo.Text = "Adicionar produto a Comanda";
            // 
            // CmbB_Produtos
            // 
            CmbB_Produtos.FormattingEnabled = true;
            CmbB_Produtos.Location = new Point(28, 54);
            CmbB_Produtos.Name = "CmbB_Produtos";
            CmbB_Produtos.Size = new Size(347, 23);
            CmbB_Produtos.TabIndex = 1;
            // 
            // Btn_AdicionarProduto
            // 
            Btn_AdicionarProduto.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Btn_AdicionarProduto.ImageAlign = ContentAlignment.MiddleRight;
            Btn_AdicionarProduto.ImageKey = "aceitar.png";
            Btn_AdicionarProduto.ImageList = imageList1;
            Btn_AdicionarProduto.Location = new Point(12, 116);
            Btn_AdicionarProduto.Name = "Btn_AdicionarProduto";
            Btn_AdicionarProduto.Padding = new Padding(4, 0, 0, 0);
            Btn_AdicionarProduto.Size = new Size(150, 35);
            Btn_AdicionarProduto.TabIndex = 2;
            Btn_AdicionarProduto.Text = "Adicionar Produto";
            Btn_AdicionarProduto.TextAlign = ContentAlignment.MiddleLeft;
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
            // Btn_Cancelar
            // 
            Btn_Cancelar.Font = new Font("Segoe UI", 12.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Btn_Cancelar.ImageAlign = ContentAlignment.MiddleRight;
            Btn_Cancelar.ImageKey = "cancelar.png";
            Btn_Cancelar.ImageList = imageList1;
            Btn_Cancelar.Location = new Point(262, 116);
            Btn_Cancelar.Name = "Btn_Cancelar";
            Btn_Cancelar.Size = new Size(130, 35);
            Btn_Cancelar.TabIndex = 3;
            Btn_Cancelar.Text = "Cancelar";
            Btn_Cancelar.UseVisualStyleBackColor = true;
            Btn_Cancelar.Click += Btn_Cancelar_Click;
            // 
            // Frm_AdicionarProduto_Comanda
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(404, 163);
            ControlBox = false;
            Controls.Add(Btn_Cancelar);
            Controls.Add(Btn_AdicionarProduto);
            Controls.Add(CmbB_Produtos);
            Controls.Add(panel1);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "Frm_AdicionarProduto_Comanda";
            ShowInTaskbar = false;
            SizeGripStyle = SizeGripStyle.Hide;
            StartPosition = FormStartPosition.CenterScreen;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panel1;
        private Label Lbl_Titulo;
        private ComboBox CmbB_Produtos;
        private Button Btn_AdicionarProduto;
        private Button Btn_Cancelar;
        private ImageList imageList1;
    }
}