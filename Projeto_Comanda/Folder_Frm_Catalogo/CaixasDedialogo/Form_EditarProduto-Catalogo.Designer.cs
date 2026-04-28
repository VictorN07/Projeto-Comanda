namespace Projeto_Comanda.Folder_Frm_Catalogo.CaixasDedialogo {
    partial class Form_EditarProduto_Catalogo {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form_EditarProduto_Catalogo));
            Lbl_Titulo = new Label();
            Lbl_NomeOriginal = new Label();
            Btn_Confirmar = new Button();
            imageList1 = new ImageList(components);
            TextB_NomeNovo = new TextBox();
            CheckB_Nome = new CheckBox();
            panel1 = new Panel();
            Lbl_CategoriaOriginal = new Label();
            Lbl_PrecoOriginal = new Label();
            Btn_Cancelar = new Button();
            Lbl_NomeNovo = new Label();
            Lbl_Informativo = new Label();
            CheckB_Preco = new CheckBox();
            TextB_PrecoNovo = new TextBox();
            label1 = new Label();
            Panel_NovaCategoria = new Panel();
            TextB_NovaCategoria = new TextBox();
            label3 = new Label();
            CheckB_NovaCategoria = new CheckBox();
            CombB_CategoriaExistente = new ComboBox();
            CheckB_AlterarCategoria = new CheckBox();
            panel1.SuspendLayout();
            Panel_NovaCategoria.SuspendLayout();
            SuspendLayout();
            // 
            // Lbl_Titulo
            // 
            Lbl_Titulo.AutoSize = true;
            Lbl_Titulo.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            Lbl_Titulo.Location = new Point(11, 11);
            Lbl_Titulo.Name = "Lbl_Titulo";
            Lbl_Titulo.Size = new Size(158, 20);
            Lbl_Titulo.TabIndex = 0;
            Lbl_Titulo.Text = "Informações original:";
            // 
            // Lbl_NomeOriginal
            // 
            Lbl_NomeOriginal.AutoSize = true;
            Lbl_NomeOriginal.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_NomeOriginal.Location = new Point(29, 39);
            Lbl_NomeOriginal.Name = "Lbl_NomeOriginal";
            Lbl_NomeOriginal.Size = new Size(110, 15);
            Lbl_NomeOriginal.TabIndex = 1;
            Lbl_NomeOriginal.Text = "Nome produto Test";
            // 
            // Btn_Confirmar
            // 
            Btn_Confirmar.BackColor = SystemColors.ControlLightLight;
            Btn_Confirmar.ImageAlign = ContentAlignment.MiddleRight;
            Btn_Confirmar.ImageIndex = 0;
            Btn_Confirmar.ImageList = imageList1;
            Btn_Confirmar.Location = new Point(86, 254);
            Btn_Confirmar.Name = "Btn_Confirmar";
            Btn_Confirmar.Padding = new Padding(0, 0, 5, 0);
            Btn_Confirmar.Size = new Size(146, 34);
            Btn_Confirmar.TabIndex = 2;
            Btn_Confirmar.Text = "Confirmar Edição";
            Btn_Confirmar.UseVisualStyleBackColor = false;
            Btn_Confirmar.Click += Btn_Confirmar_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "aceitar.png");
            imageList1.Images.SetKeyName(1, "cancelar.png");
            // 
            // TextB_NomeNovo
            // 
            TextB_NomeNovo.Location = new Point(51, 122);
            TextB_NomeNovo.Name = "TextB_NomeNovo";
            TextB_NomeNovo.Size = new Size(220, 23);
            TextB_NomeNovo.TabIndex = 3;
            // 
            // CheckB_Nome
            // 
            CheckB_Nome.AutoSize = true;
            CheckB_Nome.Location = new Point(30, 126);
            CheckB_Nome.Name = "CheckB_Nome";
            CheckB_Nome.Size = new Size(15, 14);
            CheckB_Nome.TabIndex = 4;
            CheckB_Nome.UseVisualStyleBackColor = true;
            CheckB_Nome.CheckedChanged += CheckB_Nome_CheckedChanged;
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ActiveCaption;
            panel1.BorderStyle = BorderStyle.FixedSingle;
            panel1.Controls.Add(Lbl_CategoriaOriginal);
            panel1.Controls.Add(Lbl_PrecoOriginal);
            panel1.Controls.Add(Lbl_Titulo);
            panel1.Controls.Add(Lbl_NomeOriginal);
            panel1.Location = new Point(-1, -2);
            panel1.Name = "panel1";
            panel1.Size = new Size(627, 71);
            panel1.TabIndex = 5;
            // 
            // Lbl_CategoriaOriginal
            // 
            Lbl_CategoriaOriginal.AutoSize = true;
            Lbl_CategoriaOriginal.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_CategoriaOriginal.Location = new Point(439, 39);
            Lbl_CategoriaOriginal.Name = "Lbl_CategoriaOriginal";
            Lbl_CategoriaOriginal.Size = new Size(125, 15);
            Lbl_CategoriaOriginal.TabIndex = 3;
            Lbl_CategoriaOriginal.Text = "Categoria produto test";
            // 
            // Lbl_PrecoOriginal
            // 
            Lbl_PrecoOriginal.AutoSize = true;
            Lbl_PrecoOriginal.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_PrecoOriginal.Location = new Point(265, 39);
            Lbl_PrecoOriginal.Name = "Lbl_PrecoOriginal";
            Lbl_PrecoOriginal.Size = new Size(52, 15);
            Lbl_PrecoOriginal.TabIndex = 2;
            Lbl_PrecoOriginal.Text = "R$00,00";
            // 
            // Btn_Cancelar
            // 
            Btn_Cancelar.BackColor = SystemColors.ControlLightLight;
            Btn_Cancelar.ImageAlign = ContentAlignment.MiddleRight;
            Btn_Cancelar.ImageIndex = 1;
            Btn_Cancelar.ImageList = imageList1;
            Btn_Cancelar.Location = new Point(376, 254);
            Btn_Cancelar.Name = "Btn_Cancelar";
            Btn_Cancelar.Padding = new Padding(0, 0, 5, 0);
            Btn_Cancelar.Size = new Size(142, 34);
            Btn_Cancelar.TabIndex = 6;
            Btn_Cancelar.Text = "Cancelar Edição";
            Btn_Cancelar.UseVisualStyleBackColor = false;
            Btn_Cancelar.Click += Btn_Cancelar_Click;
            // 
            // Lbl_NomeNovo
            // 
            Lbl_NomeNovo.AutoSize = true;
            Lbl_NomeNovo.Location = new Point(29, 104);
            Lbl_NomeNovo.Name = "Lbl_NomeNovo";
            Lbl_NomeNovo.Size = new Size(136, 15);
            Lbl_NomeNovo.TabIndex = 7;
            Lbl_NomeNovo.Text = "Novo nome do produto:";
            // 
            // Lbl_Informativo
            // 
            Lbl_Informativo.AutoSize = true;
            Lbl_Informativo.ForeColor = Color.Brown;
            Lbl_Informativo.Location = new Point(120, 72);
            Lbl_Informativo.Name = "Lbl_Informativo";
            Lbl_Informativo.Size = new Size(329, 15);
            Lbl_Informativo.TabIndex = 8;
            Lbl_Informativo.Text = "(Marque apenas as caixas das informações que deseja alterar)";
            // 
            // CheckB_Preco
            // 
            CheckB_Preco.AutoSize = true;
            CheckB_Preco.Location = new Point(30, 195);
            CheckB_Preco.Name = "CheckB_Preco";
            CheckB_Preco.Size = new Size(15, 14);
            CheckB_Preco.TabIndex = 10;
            CheckB_Preco.UseVisualStyleBackColor = true;
            CheckB_Preco.CheckedChanged += CheckB_Preco_CheckedChanged;
            // 
            // TextB_PrecoNovo
            // 
            TextB_PrecoNovo.Location = new Point(51, 191);
            TextB_PrecoNovo.Name = "TextB_PrecoNovo";
            TextB_PrecoNovo.Size = new Size(220, 23);
            TextB_PrecoNovo.TabIndex = 9;
            TextB_PrecoNovo.TextAlign = HorizontalAlignment.Right;
            TextB_PrecoNovo.TextChanged += TextB_PrecoNovo_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(30, 173);
            label1.Name = "label1";
            label1.Size = new Size(135, 15);
            label1.TabIndex = 11;
            label1.Text = "Novo preco do produto:";
            // 
            // Panel_NovaCategoria
            // 
            Panel_NovaCategoria.BackColor = Color.AntiqueWhite;
            Panel_NovaCategoria.BorderStyle = BorderStyle.FixedSingle;
            Panel_NovaCategoria.Controls.Add(TextB_NovaCategoria);
            Panel_NovaCategoria.Controls.Add(label3);
            Panel_NovaCategoria.Controls.Add(CheckB_NovaCategoria);
            Panel_NovaCategoria.Controls.Add(CombB_CategoriaExistente);
            Panel_NovaCategoria.Location = new Point(292, 122);
            Panel_NovaCategoria.Name = "Panel_NovaCategoria";
            Panel_NovaCategoria.Size = new Size(319, 111);
            Panel_NovaCategoria.TabIndex = 12;
            // 
            // TextB_NovaCategoria
            // 
            TextB_NovaCategoria.Location = new Point(26, 78);
            TextB_NovaCategoria.Name = "TextB_NovaCategoria";
            TextB_NovaCategoria.Size = new Size(245, 23);
            TextB_NovaCategoria.TabIndex = 16;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(26, 5);
            label3.Name = "label3";
            label3.Size = new Size(194, 15);
            label3.TabIndex = 15;
            label3.Text = "Alterar categoria por uma existente:";
            // 
            // CheckB_NovaCategoria
            // 
            CheckB_NovaCategoria.AutoSize = true;
            CheckB_NovaCategoria.Location = new Point(26, 61);
            CheckB_NovaCategoria.Name = "CheckB_NovaCategoria";
            CheckB_NovaCategoria.Size = new Size(162, 19);
            CheckB_NovaCategoria.TabIndex = 14;
            CheckB_NovaCategoria.Text = "Criar uma nova categoria:";
            CheckB_NovaCategoria.UseVisualStyleBackColor = true;
            CheckB_NovaCategoria.CheckedChanged += CheckB_NovaCategoria_CheckedChanged;
            // 
            // CombB_CategoriaExistente
            // 
            CombB_CategoriaExistente.DropDownStyle = ComboBoxStyle.DropDownList;
            CombB_CategoriaExistente.FormattingEnabled = true;
            CombB_CategoriaExistente.Location = new Point(26, 21);
            CombB_CategoriaExistente.Name = "CombB_CategoriaExistente";
            CombB_CategoriaExistente.Size = new Size(245, 23);
            CombB_CategoriaExistente.TabIndex = 0;
            // 
            // CheckB_AlterarCategoria
            // 
            CheckB_AlterarCategoria.AutoSize = true;
            CheckB_AlterarCategoria.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            CheckB_AlterarCategoria.Location = new Point(352, 103);
            CheckB_AlterarCategoria.Name = "CheckB_AlterarCategoria";
            CheckB_AlterarCategoria.Size = new Size(180, 19);
            CheckB_AlterarCategoria.TabIndex = 17;
            CheckB_AlterarCategoria.Text = "Nova categoria do produto?";
            CheckB_AlterarCategoria.UseVisualStyleBackColor = true;
            CheckB_AlterarCategoria.CheckedChanged += CheckB_AlterarCategoria_CheckedChanged;
            // 
            // Form_EditarProduto_Catalogo
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(623, 300);
            ControlBox = false;
            Controls.Add(CheckB_AlterarCategoria);
            Controls.Add(Panel_NovaCategoria);
            Controls.Add(label1);
            Controls.Add(CheckB_Preco);
            Controls.Add(TextB_PrecoNovo);
            Controls.Add(Lbl_Informativo);
            Controls.Add(Lbl_NomeNovo);
            Controls.Add(Btn_Cancelar);
            Controls.Add(panel1);
            Controls.Add(CheckB_Nome);
            Controls.Add(TextB_NomeNovo);
            Controls.Add(Btn_Confirmar);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            Name = "Form_EditarProduto_Catalogo";
            StartPosition = FormStartPosition.CenterScreen;
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            Panel_NovaCategoria.ResumeLayout(false);
            Panel_NovaCategoria.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Lbl_Titulo;
        private Label Lbl_NomeOriginal;
        private Button Btn_Confirmar;
        private TextBox TextB_NomeNovo;
        private CheckBox CheckB_Nome;
        private Panel panel1;
        private Label Lbl_PrecoOriginal;
        private Label Lbl_CategoriaOriginal;
        private Button Btn_Cancelar;
        private Label Lbl_NomeNovo;
        private Label Lbl_Informativo;
        private CheckBox CheckB_Preco;
        private TextBox TextB_PrecoNovo;
        private Label label1;
        private Panel Panel_NovaCategoria;
        private ComboBox CombB_CategoriaExistente;
        private CheckBox CheckB_NovaCategoria;
        private Label label3;
        private ImageList imageList1;
        private TextBox TextB_NovaCategoria;
        private CheckBox CheckB_AlterarCategoria;
    }
}