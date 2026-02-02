namespace Projeto_Comanda {
    partial class FrmUC_Comanda {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUC_Comanda));
            Btn_Encerrar = new Button();
            imageList1 = new ImageList(components);
            Lbl_NomeComanda = new Label();
            panel1 = new Panel();
            FlowLP_ListaProdutos = new FlowLayoutPanel();
            Btn_Adicionar = new Button();
            Btn_Remover = new Button();
            Btn_Cancelar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // Btn_Encerrar
            // 
            Btn_Encerrar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Btn_Encerrar.ImageAlign = ContentAlignment.MiddleRight;
            Btn_Encerrar.ImageKey = "aceitar.png";
            Btn_Encerrar.ImageList = imageList1;
            Btn_Encerrar.Location = new Point(537, 347);
            Btn_Encerrar.Name = "Btn_Encerrar";
            Btn_Encerrar.Size = new Size(172, 30);
            Btn_Encerrar.TabIndex = 0;
            Btn_Encerrar.Text = "Encerrar Comanda";
            Btn_Encerrar.UseVisualStyleBackColor = true;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "mais.png");
            imageList1.Images.SetKeyName(1, "menos.png");
            imageList1.Images.SetKeyName(2, "aceitar.png");
            imageList1.Images.SetKeyName(3, "cancelar.png");
            // 
            // Lbl_NomeComanda
            // 
            Lbl_NomeComanda.AutoSize = true;
            Lbl_NomeComanda.Font = new Font("Segoe UI", 20F);
            Lbl_NomeComanda.Location = new Point(38, 14);
            Lbl_NomeComanda.Name = "Lbl_NomeComanda";
            Lbl_NomeComanda.Size = new Size(80, 37);
            Lbl_NomeComanda.TabIndex = 1;
            Lbl_NomeComanda.Text = "Mesa";
            // 
            // panel1
            // 
            panel1.Controls.Add(Lbl_NomeComanda);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(718, 63);
            panel1.TabIndex = 2;
            // 
            // FlowLP_ListaProdutos
            // 
            FlowLP_ListaProdutos.AutoScroll = true;
            FlowLP_ListaProdutos.BorderStyle = BorderStyle.Fixed3D;
            FlowLP_ListaProdutos.Location = new Point(14, 90);
            FlowLP_ListaProdutos.Name = "FlowLP_ListaProdutos";
            FlowLP_ListaProdutos.Padding = new Padding(4, 0, 5, 5);
            FlowLP_ListaProdutos.Size = new Size(517, 261);
            FlowLP_ListaProdutos.TabIndex = 3;
            // 
            // Btn_Adicionar
            // 
            Btn_Adicionar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Btn_Adicionar.ImageAlign = ContentAlignment.MiddleRight;
            Btn_Adicionar.ImageKey = "mais.png";
            Btn_Adicionar.ImageList = imageList1;
            Btn_Adicionar.Location = new Point(537, 90);
            Btn_Adicionar.Name = "Btn_Adicionar";
            Btn_Adicionar.Size = new Size(172, 30);
            Btn_Adicionar.TabIndex = 4;
            Btn_Adicionar.Text = "Adicionar Produto";
            Btn_Adicionar.UseVisualStyleBackColor = true;
            Btn_Adicionar.Click += Btn_Adicionar_Click;
            // 
            // Btn_Remover
            // 
            Btn_Remover.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Btn_Remover.ImageAlign = ContentAlignment.MiddleRight;
            Btn_Remover.ImageKey = "menos.png";
            Btn_Remover.ImageList = imageList1;
            Btn_Remover.Location = new Point(537, 126);
            Btn_Remover.Name = "Btn_Remover";
            Btn_Remover.Size = new Size(172, 30);
            Btn_Remover.TabIndex = 5;
            Btn_Remover.Text = "Remover Produto";
            Btn_Remover.UseVisualStyleBackColor = true;
            Btn_Remover.Click += Btn_Remover_Click;
            // 
            // Btn_Cancelar
            // 
            Btn_Cancelar.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Btn_Cancelar.ImageAlign = ContentAlignment.MiddleRight;
            Btn_Cancelar.ImageKey = "cancelar.png";
            Btn_Cancelar.ImageList = imageList1;
            Btn_Cancelar.Location = new Point(537, 311);
            Btn_Cancelar.Name = "Btn_Cancelar";
            Btn_Cancelar.Size = new Size(172, 30);
            Btn_Cancelar.TabIndex = 6;
            Btn_Cancelar.Text = "Cancelar Comanda";
            Btn_Cancelar.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.Location = new Point(63, 68);
            label1.Name = "label1";
            label1.Size = new Size(23, 19);
            label1.TabIndex = 7;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.Location = new Point(167, 68);
            label2.Name = "label2";
            label2.Size = new Size(50, 19);
            label2.TabIndex = 8;
            label2.Text = "Nome";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.Location = new Point(318, 68);
            label3.Name = "label3";
            label3.Size = new Size(39, 19);
            label3.TabIndex = 9;
            label3.Text = "Tipo";
            // 
            // FrmUC_Comanda
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Btn_Cancelar);
            Controls.Add(Btn_Remover);
            Controls.Add(Btn_Adicionar);
            Controls.Add(FlowLP_ListaProdutos);
            Controls.Add(panel1);
            Controls.Add(Btn_Encerrar);
            Name = "FrmUC_Comanda";
            Size = new Size(718, 392);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Btn_Encerrar;
        private Label Lbl_NomeComanda;
        private Panel panel1;
        private FlowLayoutPanel FlowLP_ListaProdutos;
        private Button Btn_Adicionar;
        private Button Btn_Remover;
        private ImageList imageList1;
        private Button Btn_Cancelar;
        private Label label1;
        private Label label2;
        private Label label3;
    }
}
