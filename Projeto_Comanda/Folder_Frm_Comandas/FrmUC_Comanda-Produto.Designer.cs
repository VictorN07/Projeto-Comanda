namespace Projeto_Comanda {
    partial class FrmUC_Comanda_Produto {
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
            components = new System.ComponentModel.Container();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUC_Comanda_Produto));
            Lbl_NomeProduto = new Label();
            Lbl_Contador = new Label();
            Btn_Menos = new Button();
            imageList1 = new ImageList(components);
            Btn_Mais = new Button();
            Lbl_TipoProduto = new Label();
            Lbl_IdProduto = new Label();
            Lbl_Valor = new Label();
            SuspendLayout();
            // 
            // Lbl_NomeProduto
            // 
            Lbl_NomeProduto.AutoSize = true;
            Lbl_NomeProduto.Font = new Font("Segoe UI", 15F);
            Lbl_NomeProduto.Location = new Point(49, 12);
            Lbl_NomeProduto.Name = "Lbl_NomeProduto";
            Lbl_NomeProduto.Size = new Size(84, 28);
            Lbl_NomeProduto.TabIndex = 0;
            Lbl_NomeProduto.Text = "Produto";
            Lbl_NomeProduto.Click += FrmUC_Comanda_Produto_Click;
            // 
            // Lbl_Contador
            // 
            Lbl_Contador.AutoSize = true;
            Lbl_Contador.Font = new Font("Arial", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Lbl_Contador.Location = new Point(402, 12);
            Lbl_Contador.Name = "Lbl_Contador";
            Lbl_Contador.Size = new Size(29, 32);
            Lbl_Contador.TabIndex = 1;
            Lbl_Contador.Text = "0";
            // 
            // Btn_Menos
            // 
            Btn_Menos.ImageIndex = 1;
            Btn_Menos.ImageList = imageList1;
            Btn_Menos.Location = new Point(361, 12);
            Btn_Menos.Name = "Btn_Menos";
            Btn_Menos.Size = new Size(35, 32);
            Btn_Menos.TabIndex = 2;
            Btn_Menos.UseVisualStyleBackColor = true;
            Btn_Menos.Click += Btn_Menos_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "mais.png");
            imageList1.Images.SetKeyName(1, "menos.png");
            // 
            // Btn_Mais
            // 
            Btn_Mais.ImageIndex = 0;
            Btn_Mais.ImageList = imageList1;
            Btn_Mais.Location = new Point(437, 12);
            Btn_Mais.Name = "Btn_Mais";
            Btn_Mais.Size = new Size(35, 32);
            Btn_Mais.TabIndex = 3;
            Btn_Mais.UseVisualStyleBackColor = true;
            Btn_Mais.Click += Btn_Mais_Click;
            // 
            // Lbl_TipoProduto
            // 
            Lbl_TipoProduto.AutoSize = true;
            Lbl_TipoProduto.Font = new Font("Segoe UI", 15F);
            Lbl_TipoProduto.Location = new Point(160, 12);
            Lbl_TipoProduto.Name = "Lbl_TipoProduto";
            Lbl_TipoProduto.Size = new Size(51, 28);
            Lbl_TipoProduto.TabIndex = 4;
            Lbl_TipoProduto.Text = "Tipo";
            Lbl_TipoProduto.Click += FrmUC_Comanda_Produto_Click;
            // 
            // Lbl_IdProduto
            // 
            Lbl_IdProduto.AutoSize = true;
            Lbl_IdProduto.Font = new Font("Segoe UI", 15F);
            Lbl_IdProduto.Location = new Point(3, 12);
            Lbl_IdProduto.Name = "Lbl_IdProduto";
            Lbl_IdProduto.Size = new Size(31, 28);
            Lbl_IdProduto.TabIndex = 5;
            Lbl_IdProduto.Text = "ID";
            Lbl_IdProduto.Click += FrmUC_Comanda_Produto_Click;
            // 
            // Lbl_Valor
            // 
            Lbl_Valor.AutoSize = true;
            Lbl_Valor.Font = new Font("Segoe UI", 15F);
            Lbl_Valor.Location = new Point(248, 15);
            Lbl_Valor.Name = "Lbl_Valor";
            Lbl_Valor.Size = new Size(60, 28);
            Lbl_Valor.TabIndex = 6;
            Lbl_Valor.Text = "00,00";
            // 
            // FrmUC_Comanda_Produto
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            BorderStyle = BorderStyle.FixedSingle;
            Controls.Add(Lbl_Valor);
            Controls.Add(Lbl_IdProduto);
            Controls.Add(Lbl_TipoProduto);
            Controls.Add(Btn_Mais);
            Controls.Add(Btn_Menos);
            Controls.Add(Lbl_Contador);
            Controls.Add(Lbl_NomeProduto);
            Name = "FrmUC_Comanda_Produto";
            Size = new Size(478, 56);
            Click += FrmUC_Comanda_Produto_Click;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ImageList imageList1;
        public Label Lbl_IdProduto;
        public Label Lbl_NomeProduto;
        public Label Lbl_TipoProduto;
        public Label Lbl_Valor;
        public Button Btn_Menos;
        public Button Btn_Mais;
        public Label Lbl_Contador;
    }
}
