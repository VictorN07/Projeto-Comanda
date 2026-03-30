namespace Projeto_Comanda.Folder_Frm_Comandas.CaixaDialogo {
    partial class FrmUC_MenuComandas {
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FrmUC_MenuComandas));
            FlwLytPnl_MenuComanda = new FlowLayoutPanel();
            Btn_AdicionarComanda = new Button();
            imageList1 = new ImageList(components);
            SuspendLayout();
            // 
            // FlwLytPnl_MenuComanda
            // 
            FlwLytPnl_MenuComanda.BackColor = Color.WhiteSmoke;
            FlwLytPnl_MenuComanda.BorderStyle = BorderStyle.Fixed3D;
            FlwLytPnl_MenuComanda.Location = new Point(21, 15);
            FlwLytPnl_MenuComanda.Name = "FlwLytPnl_MenuComanda";
            FlwLytPnl_MenuComanda.Padding = new Padding(10);
            FlwLytPnl_MenuComanda.Size = new Size(524, 356);
            FlwLytPnl_MenuComanda.TabIndex = 0;
            // 
            // Btn_AdicionarComanda
            // 
            Btn_AdicionarComanda.FlatAppearance.BorderSize = 0;
            Btn_AdicionarComanda.FlatStyle = FlatStyle.Flat;
            Btn_AdicionarComanda.Font = new Font("Segoe UI Semibold", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Btn_AdicionarComanda.ImageAlign = ContentAlignment.BottomCenter;
            Btn_AdicionarComanda.ImageKey = "mais.png";
            Btn_AdicionarComanda.ImageList = imageList1;
            Btn_AdicionarComanda.Location = new Point(470, 300);
            Btn_AdicionarComanda.Name = "Btn_AdicionarComanda";
            Btn_AdicionarComanda.Padding = new Padding(0, 5, 0, 0);
            Btn_AdicionarComanda.Size = new Size(69, 67);
            Btn_AdicionarComanda.TabIndex = 1;
            Btn_AdicionarComanda.TextAlign = ContentAlignment.TopCenter;
            Btn_AdicionarComanda.UseVisualStyleBackColor = true;
            Btn_AdicionarComanda.Click += Btn_AdicionarComanda_Click;
            // 
            // imageList1
            // 
            imageList1.ColorDepth = ColorDepth.Depth32Bit;
            imageList1.ImageStream = (ImageListStreamer)resources.GetObject("imageList1.ImageStream");
            imageList1.TransparentColor = Color.Transparent;
            imageList1.Images.SetKeyName(0, "mais.png");
            imageList1.Images.SetKeyName(1, "menos.png");
            // 
            // FrmUC_MenuComandas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            Controls.Add(Btn_AdicionarComanda);
            Controls.Add(FlwLytPnl_MenuComanda);
            Name = "FrmUC_MenuComandas";
            Size = new Size(718, 392);
            ResumeLayout(false);
        }

        #endregion

        private FlowLayoutPanel FlwLytPnl_MenuComanda;
        private Button Btn_AdicionarComanda;
        private ImageList imageList1;
    }
}
