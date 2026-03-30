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
            button1 = new Button();
            imageList2 = new ImageList(components);
            label8 = new Label();
            FlowLP_ListaProdutos = new FlowLayoutPanel();
            Btn_Adicionar = new Button();
            Btn_Remover = new Button();
            Btn_Cancelar = new Button();
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            Lbl_Preco = new Label();
            Lbl_Quantidade = new Label();
            panel2 = new Panel();
            label7 = new Label();
            Label_ValorJaPago = new Label();
            label6 = new Label();
            Lbl_valorTotal = new Label();
            label4 = new Label();
            Lbl_TituloValorTotal = new Label();
            Btn_MetodoPagamento = new Button();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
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
            Btn_Encerrar.Click += Btn_Encerrar_Click;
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
            panel1.Controls.Add(button1);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(Lbl_NomeComanda);
            panel1.Dock = DockStyle.Top;
            panel1.Location = new Point(0, 0);
            panel1.Name = "panel1";
            panel1.Size = new Size(718, 60);
            panel1.TabIndex = 2;
            // 
            // button1
            // 
            button1.BackColor = Color.Transparent;
            button1.BackgroundImageLayout = ImageLayout.None;
            button1.FlatAppearance.BorderSize = 0;
            button1.FlatStyle = FlatStyle.Flat;
            button1.ImageKey = "voltar.png";
            button1.ImageList = imageList2;
            button1.Location = new Point(611, 3);
            button1.Name = "button1";
            button1.Size = new Size(49, 49);
            button1.TabIndex = 2;
            button1.UseVisualStyleBackColor = false;
            button1.Click += VoltarMenuComanda_Click;
            // 
            // imageList2
            // 
            imageList2.ColorDepth = ColorDepth.Depth32Bit;
            imageList2.ImageStream = (ImageListStreamer)resources.GetObject("imageList2.ImageStream");
            imageList2.TransparentColor = Color.Transparent;
            imageList2.Images.SetKeyName(0, "voltar.png");
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 20F);
            label8.Location = new Point(24, 14);
            label8.Name = "label8";
            label8.Size = new Size(80, 37);
            label8.TabIndex = 1;
            label8.Text = "Mesa";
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
            Btn_Adicionar.Location = new Point(537, 61);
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
            Btn_Remover.Location = new Point(538, 93);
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
            Btn_Cancelar.Click += Btn_Cancelar_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label1.Location = new Point(24, 68);
            label1.Name = "label1";
            label1.Size = new Size(23, 19);
            label1.TabIndex = 7;
            label1.Text = "ID";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.Location = new Point(91, 68);
            label2.Name = "label2";
            label2.Size = new Size(50, 19);
            label2.TabIndex = 8;
            label2.Text = "Nome";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label3.Location = new Point(195, 68);
            label3.Name = "label3";
            label3.Size = new Size(39, 19);
            label3.TabIndex = 9;
            label3.Text = "Tipo";
            // 
            // Lbl_Preco
            // 
            Lbl_Preco.AutoSize = true;
            Lbl_Preco.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Lbl_Preco.Location = new Point(284, 68);
            Lbl_Preco.Name = "Lbl_Preco";
            Lbl_Preco.Size = new Size(48, 19);
            Lbl_Preco.TabIndex = 10;
            Lbl_Preco.Text = "Preço";
            // 
            // Lbl_Quantidade
            // 
            Lbl_Quantidade.AutoSize = true;
            Lbl_Quantidade.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Lbl_Quantidade.Location = new Point(391, 68);
            Lbl_Quantidade.Name = "Lbl_Quantidade";
            Lbl_Quantidade.Size = new Size(87, 19);
            Lbl_Quantidade.TabIndex = 11;
            Lbl_Quantidade.Text = "Quantidade";
            // 
            // panel2
            // 
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(label7);
            panel2.Controls.Add(Label_ValorJaPago);
            panel2.Controls.Add(label6);
            panel2.Controls.Add(Lbl_valorTotal);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(Lbl_TituloValorTotal);
            panel2.Location = new Point(537, 162);
            panel2.Name = "panel2";
            panel2.Size = new Size(172, 143);
            panel2.TabIndex = 12;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label7.Location = new Point(19, 83);
            label7.Name = "label7";
            label7.Size = new Size(134, 19);
            label7.TabIndex = 5;
            label7.Text = "Valor total ja Pago";
            // 
            // Label_ValorJaPago
            // 
            Label_ValorJaPago.AutoSize = true;
            Label_ValorJaPago.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            Label_ValorJaPago.Location = new Point(49, 110);
            Label_ValorJaPago.Name = "Label_ValorJaPago";
            Label_ValorJaPago.Size = new Size(72, 20);
            Label_ValorJaPago.TabIndex = 4;
            Label_ValorJaPago.Text = "R$ 00,00";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label6.Location = new Point(6, 64);
            label6.Name = "label6";
            label6.Size = new Size(159, 19);
            label6.TabIndex = 3;
            label6.Text = "-------------------------\r\n";
            // 
            // Lbl_valorTotal
            // 
            Lbl_valorTotal.AutoSize = true;
            Lbl_valorTotal.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            Lbl_valorTotal.Location = new Point(49, 44);
            Lbl_valorTotal.Name = "Lbl_valorTotal";
            Lbl_valorTotal.Size = new Size(72, 20);
            Lbl_valorTotal.TabIndex = 2;
            Lbl_valorTotal.Text = "R$ 00,00";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label4.Location = new Point(6, 25);
            label4.Name = "label4";
            label4.Size = new Size(159, 19);
            label4.TabIndex = 1;
            label4.Text = "-------------------------\r\n";
            // 
            // Lbl_TituloValorTotal
            // 
            Lbl_TituloValorTotal.AutoSize = true;
            Lbl_TituloValorTotal.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Lbl_TituloValorTotal.Location = new Point(2, 6);
            Lbl_TituloValorTotal.Name = "Lbl_TituloValorTotal";
            Lbl_TituloValorTotal.Size = new Size(168, 19);
            Lbl_TituloValorTotal.TabIndex = 0;
            Lbl_TituloValorTotal.Text = "Valor total da Comanda";
            // 
            // Btn_MetodoPagamento
            // 
            Btn_MetodoPagamento.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            Btn_MetodoPagamento.ImageAlign = ContentAlignment.MiddleRight;
            Btn_MetodoPagamento.ImageKey = "(nenhum)";
            Btn_MetodoPagamento.ImageList = imageList1;
            Btn_MetodoPagamento.Location = new Point(537, 126);
            Btn_MetodoPagamento.Name = "Btn_MetodoPagamento";
            Btn_MetodoPagamento.Size = new Size(172, 30);
            Btn_MetodoPagamento.TabIndex = 13;
            Btn_MetodoPagamento.Text = "Metodo de Pagamento";
            Btn_MetodoPagamento.UseVisualStyleBackColor = true;
            Btn_MetodoPagamento.Click += Btn_MetodoPagamento_Click;
            // 
            // FrmUC_Comanda
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(Btn_MetodoPagamento);
            Controls.Add(panel2);
            Controls.Add(Lbl_Quantidade);
            Controls.Add(Lbl_Preco);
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
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button Btn_Encerrar;
        private Panel panel1;
        private FlowLayoutPanel FlowLP_ListaProdutos;
        private Button Btn_Adicionar;
        private Button Btn_Remover;
        private ImageList imageList1;
        private Button Btn_Cancelar;
        private Label label1;
        private Label label2;
        private Label label3;
        private Label Lbl_Preco;
        private Label Lbl_Quantidade;
        private Panel panel2;
        private Label Lbl_valorTotal;
        private Label label4;
        private Label Lbl_TituloValorTotal;
        private Label label6;
        private Button button1;
        private ImageList imageList2;
        private Label Lbl_NomeComanda;
        private Label label7;
        private Label Label_ValorJaPago;
        private Label label8;
        private Button Btn_MetodoPagamento;
    }
}
