namespace Projeto_Comanda {
    partial class FrmUC_PaginSobre {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUC_PaginSobre));
            Lbl_Titulo = new Label();
            panel1 = new Panel();
            panel2 = new Panel();
            label4 = new Label();
            label3 = new Label();
            Btn_Github = new Button();
            imageList1 = new ImageList(components);
            label2 = new Label();
            label1 = new Label();
            label5 = new Label();
            panel1.SuspendLayout();
            panel2.SuspendLayout();
            SuspendLayout();
            // 
            // Lbl_Titulo
            // 
            Lbl_Titulo.AutoSize = true;
            Lbl_Titulo.Font = new Font("Arial", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Lbl_Titulo.Location = new Point(3, 9);
            Lbl_Titulo.Name = "Lbl_Titulo";
            Lbl_Titulo.Size = new Size(387, 32);
            Lbl_Titulo.TabIndex = 0;
            Lbl_Titulo.Text = "Informações sobre o Programa";
            // 
            // panel1
            // 
            panel1.BackColor = SystemColors.ControlLight;
            panel1.BorderStyle = BorderStyle.Fixed3D;
            panel1.Controls.Add(panel2);
            panel1.Controls.Add(Btn_Github);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label1);
            panel1.Location = new Point(3, 44);
            panel1.Name = "panel1";
            panel1.Size = new Size(712, 345);
            panel1.TabIndex = 1;
            // 
            // panel2
            // 
            panel2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            panel2.BorderStyle = BorderStyle.Fixed3D;
            panel2.Controls.Add(label5);
            panel2.Controls.Add(label4);
            panel2.Controls.Add(label3);
            panel2.Location = new Point(13, 33);
            panel2.Name = "panel2";
            panel2.Size = new Size(680, 227);
            panel2.TabIndex = 4;
            // 
            // label4
            // 
            label4.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 10F);
            label4.Location = new Point(-2, 128);
            label4.Name = "label4";
            label4.Size = new Size(678, 57);
            label4.TabIndex = 4;
            label4.Text = resources.GetString("label4.Text");
            label4.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label3
            // 
            label3.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 10F);
            label3.Location = new Point(9, 20);
            label3.Name = "label3";
            label3.Size = new Size(652, 57);
            label3.TabIndex = 3;
            label3.Text = resources.GetString("label3.Text");
            label3.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // Btn_Github
            // 
            Btn_Github.BackColor = SystemColors.ControlDark;
            Btn_Github.FlatStyle = FlatStyle.Popup;
            Btn_Github.Font = new Font("Arial", 20.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Btn_Github.ForeColor = SystemColors.Control;
            Btn_Github.ImageAlign = ContentAlignment.MiddleRight;
            Btn_Github.ImageKey = "social.png";
            Btn_Github.ImageList = imageList1;
            Btn_Github.Location = new Point(237, 266);
            Btn_Github.Name = "Btn_Github";
            Btn_Github.Size = new Size(248, 41);
            Btn_Github.TabIndex = 2;
            Btn_Github.Text = "Ir para Github";
            Btn_Github.UseVisualStyleBackColor = false;
            Btn_Github.Click += Btn_Github_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "social.png");
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label2.Location = new Point(232, 310);
            label2.Name = "label2";
            label2.Size = new Size(258, 19);
            label2.TabIndex = 1;
            label2.Text = "Autoridade: Victor gomes dos Santos";
            label2.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label1
            // 
            label1.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            label1.Location = new Point(40, 13);
            label1.Name = "label1";
            label1.Size = new Size(636, 17);
            label1.TabIndex = 0;
            label1.Text = "* Esse programa tem como intuito de ser apenas um projeto, não espere uma versão de uso publico *";
            label1.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // label5
            // 
            label5.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            label5.Location = new Point(98, 93);
            label5.Name = "label5";
            label5.Size = new Size(443, 19);
            label5.TabIndex = 5;
            label5.Text = "Essa comanda foi criada com foco em restaurantes e lanchonetes";
            label5.TextAlign = ContentAlignment.MiddleCenter;
          
            // 
            // FrmUC_PaginSobre
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(panel1);
            Controls.Add(Lbl_Titulo);
            Name = "FrmUC_PaginSobre";
            Size = new Size(718, 392);
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            panel2.ResumeLayout(false);
            panel2.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label Lbl_Titulo;
        private Panel panel1;
        private Label label1;
        private Label label2;
        private Label label3;
        private Button Btn_Github;
        private ImageList imageList1;
        private Panel panel2;
        private Label label4;
        private Label label5;
    }
}
