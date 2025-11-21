namespace SistemaAA.view
{
    partial class Registro_de_Radar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Tb_AlcanceRadar = new TextBox();
            Tb_LongitudeRadar = new TextBox();
            Tb_LatitudeRadar = new TextBox();
            Lbl_AlcanceRadar = new Label();
            Lbl_LatitudeRadar = new Label();
            Lbl_LongitudeRadar = new Label();
            Btn_SalvarRadar = new Button();
            Tb_SistemaRadar = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // Tb_AlcanceRadar
            // 
            Tb_AlcanceRadar.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Tb_AlcanceRadar.Location = new Point(453, 229);
            Tb_AlcanceRadar.Margin = new Padding(3, 4, 3, 4);
            Tb_AlcanceRadar.Name = "Tb_AlcanceRadar";
            Tb_AlcanceRadar.Size = new Size(272, 47);
            Tb_AlcanceRadar.TabIndex = 1;
            Tb_AlcanceRadar.TextChanged += Tb_AlcanceRadar_TextChanged;
            // 
            // Tb_LongitudeRadar
            // 
            Tb_LongitudeRadar.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Tb_LongitudeRadar.Location = new Point(453, 380);
            Tb_LongitudeRadar.Margin = new Padding(3, 4, 3, 4);
            Tb_LongitudeRadar.Name = "Tb_LongitudeRadar";
            Tb_LongitudeRadar.Size = new Size(272, 47);
            Tb_LongitudeRadar.TabIndex = 2;
            // 
            // Tb_LatitudeRadar
            // 
            Tb_LatitudeRadar.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Tb_LatitudeRadar.Location = new Point(453, 305);
            Tb_LatitudeRadar.Margin = new Padding(3, 4, 3, 4);
            Tb_LatitudeRadar.Name = "Tb_LatitudeRadar";
            Tb_LatitudeRadar.Size = new Size(272, 47);
            Tb_LatitudeRadar.TabIndex = 3;
            // 
            // Lbl_AlcanceRadar
            // 
            Lbl_AlcanceRadar.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_AlcanceRadar.Location = new Point(197, 223);
            Lbl_AlcanceRadar.Name = "Lbl_AlcanceRadar";
            Lbl_AlcanceRadar.Size = new Size(193, 53);
            Lbl_AlcanceRadar.TabIndex = 4;
            Lbl_AlcanceRadar.Text = "Alcance";
            // 
            // Lbl_LatitudeRadar
            // 
            Lbl_LatitudeRadar.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_LatitudeRadar.Location = new Point(197, 299);
            Lbl_LatitudeRadar.Name = "Lbl_LatitudeRadar";
            Lbl_LatitudeRadar.Size = new Size(193, 53);
            Lbl_LatitudeRadar.TabIndex = 5;
            Lbl_LatitudeRadar.Text = "Latitude";
            // 
            // Lbl_LongitudeRadar
            // 
            Lbl_LongitudeRadar.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_LongitudeRadar.Location = new Point(197, 374);
            Lbl_LongitudeRadar.Name = "Lbl_LongitudeRadar";
            Lbl_LongitudeRadar.Size = new Size(193, 53);
            Lbl_LongitudeRadar.TabIndex = 6;
            Lbl_LongitudeRadar.Text = "Longitude";
            // 
            // Btn_SalvarRadar
            // 
            Btn_SalvarRadar.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Btn_SalvarRadar.Location = new Point(392, 475);
            Btn_SalvarRadar.Margin = new Padding(3, 4, 3, 4);
            Btn_SalvarRadar.Name = "Btn_SalvarRadar";
            Btn_SalvarRadar.Size = new Size(137, 52);
            Btn_SalvarRadar.TabIndex = 7;
            Btn_SalvarRadar.Text = "Salvar";
            Btn_SalvarRadar.UseVisualStyleBackColor = true;
            Btn_SalvarRadar.Click += Btn_SalvarRadar_Click;
            // 
            // Tb_SistemaRadar
            // 
            Tb_SistemaRadar.Font = new Font("Segoe UI", 18F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Tb_SistemaRadar.Location = new Point(453, 159);
            Tb_SistemaRadar.Margin = new Padding(3, 4, 3, 4);
            Tb_SistemaRadar.Name = "Tb_SistemaRadar";
            Tb_SistemaRadar.Size = new Size(272, 47);
            Tb_SistemaRadar.TabIndex = 8;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 20.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(197, 153);
            label1.Name = "label1";
            label1.Size = new Size(193, 53);
            label1.TabIndex = 9;
            label1.Text = "Sistema";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(150, 9);
            label2.Name = "label2";
            label2.Size = new Size(626, 106);
            label2.TabIndex = 10;
            label2.Text = "Registrar Radar";
            // 
            // Registro_de_Radar
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(Tb_SistemaRadar);
            Controls.Add(Btn_SalvarRadar);
            Controls.Add(Lbl_LongitudeRadar);
            Controls.Add(Lbl_LatitudeRadar);
            Controls.Add(Lbl_AlcanceRadar);
            Controls.Add(Tb_LatitudeRadar);
            Controls.Add(Tb_LongitudeRadar);
            Controls.Add(Tb_AlcanceRadar);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Registro_de_Radar";
            Text = "Registro_de_Radar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox Tb_AlcanceRadar;
        private TextBox Tb_LongitudeRadar;
        private TextBox Tb_LatitudeRadar;
        private Label Lbl_AlcanceRadar;
        private Label Lbl_LatitudeRadar;
        private Label Lbl_LongitudeRadar;
        private Button Btn_SalvarRadar;
        private TextBox Tb_SistemaRadar;
        private Label label1;
        private Label label2;
    }
}