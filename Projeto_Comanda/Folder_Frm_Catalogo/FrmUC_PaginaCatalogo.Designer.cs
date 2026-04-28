namespace Projeto_Comanda {
    partial class FrmUC_PaginaCatalogo {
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
            ListViewItem listViewItem1 = new ListViewItem("");
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUC_PaginaCatalogo));
            ListV_TabelaProduto = new ListView();
            Clm_ID = new ColumnHeader();
            Clm_Nome = new ColumnHeader();
            Clm_Tipo = new ColumnHeader();
            Clm_Preco = new ColumnHeader();
            Btn_Adicionar = new Button();
            imageList1 = new ImageList(components);
            Btn_RemoverProduto = new Button();
            Btn_EditarProduto = new Button();
            SuspendLayout();
            // 
            // ListV_TabelaProduto
            // 
            ListV_TabelaProduto.Columns.AddRange(new ColumnHeader[] { Clm_ID, Clm_Nome, Clm_Tipo, Clm_Preco });
            listViewItem1.Tag = "";
            ListV_TabelaProduto.Items.AddRange(new ListViewItem[] { listViewItem1 });
            ListV_TabelaProduto.Location = new Point(12, 23);
            ListV_TabelaProduto.Name = "ListV_TabelaProduto";
            ListV_TabelaProduto.Size = new Size(682, 321);
            ListV_TabelaProduto.TabIndex = 0;
            ListV_TabelaProduto.UseCompatibleStateImageBehavior = false;
            ListV_TabelaProduto.View = View.Details;
            ListV_TabelaProduto.MouseDown += ListV_TabelaProduto_MouseDown;
            // 
            // Clm_ID
            // 
            Clm_ID.Text = "ID";
            // 
            // Clm_Nome
            // 
            Clm_Nome.Text = "Nome";
            Clm_Nome.Width = 200;
            // 
            // Clm_Tipo
            // 
            Clm_Tipo.Text = "Tipo";
            Clm_Tipo.Width = 150;
            // 
            // Clm_Preco
            // 
            Clm_Preco.Text = "Preco";
            Clm_Preco.Width = 200;
            // 
            // Btn_Adicionar
            // 
            Btn_Adicionar.Font = new Font("Segoe UI", 9.5F);
            Btn_Adicionar.ImageAlign = ContentAlignment.MiddleRight;
            Btn_Adicionar.ImageKey = "mais.png";
            Btn_Adicionar.ImageList = imageList1;
            Btn_Adicionar.Location = new Point(24, 350);
            Btn_Adicionar.Name = "Btn_Adicionar";
            Btn_Adicionar.Padding = new Padding(0, 0, 5, 0);
            Btn_Adicionar.Size = new Size(207, 31);
            Btn_Adicionar.TabIndex = 2;
            Btn_Adicionar.Text = "Adicionar novo Produto";
            Btn_Adicionar.UseVisualStyleBackColor = true;
            Btn_Adicionar.Click += Btn_Adicionar_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "mais.png");
            imageList1.Images.SetKeyName(1, "menos.png");
            imageList1.Images.SetKeyName(2, "pincel.png");
            // 
            // Btn_RemoverProduto
            // 
            Btn_RemoverProduto.Font = new Font("Segoe UI", 9.5F);
            Btn_RemoverProduto.ImageAlign = ContentAlignment.MiddleRight;
            Btn_RemoverProduto.ImageKey = "menos.png";
            Btn_RemoverProduto.ImageList = imageList1;
            Btn_RemoverProduto.Location = new Point(470, 350);
            Btn_RemoverProduto.Name = "Btn_RemoverProduto";
            Btn_RemoverProduto.Size = new Size(207, 31);
            Btn_RemoverProduto.TabIndex = 7;
            Btn_RemoverProduto.Text = "Remover produto Existente";
            Btn_RemoverProduto.UseVisualStyleBackColor = true;
            Btn_RemoverProduto.Click += Btn_RemoverProduto_Click;
            // 
            // Btn_EditarProduto
            // 
            Btn_EditarProduto.Font = new Font("Segoe UI", 9.5F);
            Btn_EditarProduto.ImageAlign = ContentAlignment.MiddleRight;
            Btn_EditarProduto.ImageKey = "pincel.png";
            Btn_EditarProduto.ImageList = imageList1;
            Btn_EditarProduto.Location = new Point(246, 350);
            Btn_EditarProduto.Name = "Btn_EditarProduto";
            Btn_EditarProduto.Padding = new Padding(0, 0, 5, 0);
            Btn_EditarProduto.Size = new Size(207, 31);
            Btn_EditarProduto.TabIndex = 8;
            Btn_EditarProduto.Text = "Editar produto Existente";
            Btn_EditarProduto.UseVisualStyleBackColor = true;
            Btn_EditarProduto.Click += Btn_EditarProduto_Click;
            // 
            // FrmUC_PaginaCatalogo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(Btn_EditarProduto);
            Controls.Add(Btn_RemoverProduto);
            Controls.Add(Btn_Adicionar);
            Controls.Add(ListV_TabelaProduto);
            Name = "FrmUC_PaginaCatalogo";
            Size = new Size(718, 392);
            ResumeLayout(false);
        }

        #endregion

        private ListView ListV_TabelaProduto;
        private ColumnHeader Clm_ID;
        private ColumnHeader Clm_Nome;
        private ColumnHeader Clm_Tipo;
        private ColumnHeader Clm_Preco;
        private Button Btn_Adicionar;
        private ImageList imageList1;
        private Button Btn_RemoverProduto;
        private Button Btn_EditarProduto;
    }
}
