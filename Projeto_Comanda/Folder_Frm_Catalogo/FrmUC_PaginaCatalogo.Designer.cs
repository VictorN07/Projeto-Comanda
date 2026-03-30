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
            ListViewItem listViewItem3 = new ListViewItem("");
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUC_PaginaCatalogo));
            ListV_TabelaProduto = new ListView();
            Clm_ID = new ColumnHeader();
            Clm_Nome = new ColumnHeader();
            Clm_Tipo = new ColumnHeader();
            Clm_Preco = new ColumnHeader();
            Btn_Adicionar = new Button();
            imageList1 = new ImageList(components);
            comboBox1 = new ComboBox();
            comboBox2 = new ComboBox();
            comboBox3 = new ComboBox();
            checkBox1 = new CheckBox();
            Btn_RemoverProduto = new Button();
            button2 = new Button();
            SuspendLayout();
            // 
            // ListV_TabelaProduto
            // 
            ListV_TabelaProduto.Columns.AddRange(new ColumnHeader[] { Clm_ID, Clm_Nome, Clm_Tipo, Clm_Preco });
            listViewItem3.Tag = "";
            ListV_TabelaProduto.Items.AddRange(new ListViewItem[] { listViewItem3 });
            ListV_TabelaProduto.Location = new Point(12, 39);
            ListV_TabelaProduto.Name = "ListV_TabelaProduto";
            ListV_TabelaProduto.Size = new Size(682, 305);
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
            // comboBox1
            // 
            comboBox1.FormattingEnabled = true;
            comboBox1.Location = new Point(319, 10);
            comboBox1.Name = "comboBox1";
            comboBox1.Size = new Size(156, 23);
            comboBox1.TabIndex = 3;
            comboBox1.Text = "Ordenação por Tipo";
            // 
            // comboBox2
            // 
            comboBox2.FormattingEnabled = true;
            comboBox2.Items.AddRange(new object[] { "(Sem-Filtro)", "A-Z", "Z-A" });
            comboBox2.Location = new Point(122, 10);
            comboBox2.Name = "comboBox2";
            comboBox2.Size = new Size(172, 23);
            comboBox2.TabIndex = 4;
            comboBox2.Text = "Ordenação por Nome";
            comboBox2.SelectedIndexChanged += comboBox2_SelectedIndexChanged;
            // 
            // comboBox3
            // 
            comboBox3.FormattingEnabled = true;
            comboBox3.Items.AddRange(new object[] { "(Sem-Filtro)", "Maior para menor", "Menor para maior" });
            comboBox3.Location = new Point(489, 10);
            comboBox3.Name = "comboBox3";
            comboBox3.Size = new Size(205, 23);
            comboBox3.TabIndex = 5;
            comboBox3.Text = "Ordenação por Preço";
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(12, 12);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(104, 19);
            checkBox1.TabIndex = 6;
            checkBox1.Text = "Ordenar por ID";
            checkBox1.UseVisualStyleBackColor = true;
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
            // button2
            // 
            button2.Font = new Font("Segoe UI", 9.5F);
            button2.ImageAlign = ContentAlignment.MiddleRight;
            button2.ImageKey = "pincel.png";
            button2.ImageList = imageList1;
            button2.Location = new Point(246, 350);
            button2.Name = "button2";
            button2.Padding = new Padding(0, 0, 5, 0);
            button2.Size = new Size(207, 31);
            button2.TabIndex = 8;
            button2.Text = "Editar produto Existente";
            button2.UseVisualStyleBackColor = true;
            // 
            // FrmUC_PaginaCatalogo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(button2);
            Controls.Add(Btn_RemoverProduto);
            Controls.Add(checkBox1);
            Controls.Add(comboBox3);
            Controls.Add(comboBox2);
            Controls.Add(comboBox1);
            Controls.Add(Btn_Adicionar);
            Controls.Add(ListV_TabelaProduto);
            Name = "FrmUC_PaginaCatalogo";
            Size = new Size(718, 392);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ListView ListV_TabelaProduto;
        private ColumnHeader Clm_ID;
        private ColumnHeader Clm_Nome;
        private ColumnHeader Clm_Tipo;
        private ColumnHeader Clm_Preco;
        private Button Btn_Adicionar;
        private ComboBox comboBox1;
        private ComboBox comboBox2;
        private ComboBox comboBox3;
        private CheckBox checkBox1;
        private ImageList imageList1;
        private Button Btn_RemoverProduto;
        private Button button2;
    }
}
