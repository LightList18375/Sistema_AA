namespace SistemaAA.view
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            Tb_DescricaoArtilharia = new TextBox();
            Tb_LongitudeArtilharia = new TextBox();
            Tb_LatitudeArtilharia = new TextBox();
            Tb_SistemaArtilharia = new TextBox();
            Lbl_DescriçãoArtilharia = new Label();
            Lbl_LongitudeArtilharia = new Label();
            Lbl_LatitudeArtilharia = new Label();
            Lbl_StatusArtilharia = new Label();
            Btn_SalvarArtilharia = new Button();
            label1 = new Label();
            chkOnline = new CheckBox();
            label2 = new Label();
            SuspendLayout();
            // 
            // Tb_DescricaoArtilharia
            // 
            Tb_DescricaoArtilharia.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Tb_DescricaoArtilharia.Location = new Point(379, 217);
            Tb_DescricaoArtilharia.Margin = new Padding(3, 4, 3, 4);
            Tb_DescricaoArtilharia.Name = "Tb_DescricaoArtilharia";
            Tb_DescricaoArtilharia.Size = new Size(295, 39);
            Tb_DescricaoArtilharia.TabIndex = 1;
            // 
            // Tb_LongitudeArtilharia
            // 
            Tb_LongitudeArtilharia.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Tb_LongitudeArtilharia.Location = new Point(379, 287);
            Tb_LongitudeArtilharia.Margin = new Padding(3, 4, 3, 4);
            Tb_LongitudeArtilharia.Name = "Tb_LongitudeArtilharia";
            Tb_LongitudeArtilharia.Size = new Size(295, 39);
            Tb_LongitudeArtilharia.TabIndex = 2;
            // 
            // Tb_LatitudeArtilharia
            // 
            Tb_LatitudeArtilharia.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Tb_LatitudeArtilharia.Location = new Point(379, 353);
            Tb_LatitudeArtilharia.Margin = new Padding(3, 4, 3, 4);
            Tb_LatitudeArtilharia.Name = "Tb_LatitudeArtilharia";
            Tb_LatitudeArtilharia.Size = new Size(295, 39);
            Tb_LatitudeArtilharia.TabIndex = 3;
            // 
            // Tb_SistemaArtilharia
            // 
            Tb_SistemaArtilharia.Font = new Font("Segoe UI", 14.25F, FontStyle.Regular, GraphicsUnit.Point, 0);
            Tb_SistemaArtilharia.Location = new Point(379, 152);
            Tb_SistemaArtilharia.Margin = new Padding(3, 4, 3, 4);
            Tb_SistemaArtilharia.Name = "Tb_SistemaArtilharia";
            Tb_SistemaArtilharia.Size = new Size(295, 39);
            Tb_SistemaArtilharia.TabIndex = 4;
            Tb_SistemaArtilharia.TextChanged += Tb_SistemaArtilharia_TextChanged;
            // 
            // Lbl_DescriçãoArtilharia
            // 
            Lbl_DescriçãoArtilharia.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_DescriçãoArtilharia.Location = new Point(217, 215);
            Lbl_DescriçãoArtilharia.Name = "Lbl_DescriçãoArtilharia";
            Lbl_DescriçãoArtilharia.Size = new Size(156, 41);
            Lbl_DescriçãoArtilharia.TabIndex = 5;
            Lbl_DescriçãoArtilharia.Text = "Descrição";
            // 
            // Lbl_LongitudeArtilharia
            // 
            Lbl_LongitudeArtilharia.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_LongitudeArtilharia.Location = new Point(217, 285);
            Lbl_LongitudeArtilharia.Name = "Lbl_LongitudeArtilharia";
            Lbl_LongitudeArtilharia.Size = new Size(156, 41);
            Lbl_LongitudeArtilharia.TabIndex = 7;
            Lbl_LongitudeArtilharia.Text = "Longitude";
            // 
            // Lbl_LatitudeArtilharia
            // 
            Lbl_LatitudeArtilharia.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_LatitudeArtilharia.Location = new Point(217, 353);
            Lbl_LatitudeArtilharia.Name = "Lbl_LatitudeArtilharia";
            Lbl_LatitudeArtilharia.Size = new Size(156, 41);
            Lbl_LatitudeArtilharia.TabIndex = 8;
            Lbl_LatitudeArtilharia.Text = "Latitude";
            // 
            // Lbl_StatusArtilharia
            // 
            Lbl_StatusArtilharia.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Lbl_StatusArtilharia.Location = new Point(217, 426);
            Lbl_StatusArtilharia.Name = "Lbl_StatusArtilharia";
            Lbl_StatusArtilharia.Size = new Size(156, 41);
            Lbl_StatusArtilharia.TabIndex = 9;
            Lbl_StatusArtilharia.Text = "Status";
            // 
            // Btn_SalvarArtilharia
            // 
            Btn_SalvarArtilharia.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            Btn_SalvarArtilharia.Location = new Point(373, 532);
            Btn_SalvarArtilharia.Margin = new Padding(3, 4, 3, 4);
            Btn_SalvarArtilharia.Name = "Btn_SalvarArtilharia";
            Btn_SalvarArtilharia.Size = new Size(136, 59);
            Btn_SalvarArtilharia.TabIndex = 10;
            Btn_SalvarArtilharia.Text = "Salvar";
            Btn_SalvarArtilharia.UseVisualStyleBackColor = true;
            Btn_SalvarArtilharia.Click += Btn_SalvarArtilharia_Click;
            // 
            // label1
            // 
            label1.Font = new Font("Segoe UI", 15.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(217, 152);
            label1.Name = "label1";
            label1.Size = new Size(156, 41);
            label1.TabIndex = 11;
            label1.Text = "Sistema";
            label1.Click += label1_Click;
            // 
            // chkOnline
            // 
            chkOnline.AutoSize = true;
            chkOnline.Checked = true;
            chkOnline.CheckState = CheckState.Checked;
            chkOnline.Location = new Point(379, 443);
            chkOnline.Name = "chkOnline";
            chkOnline.Size = new Size(74, 24);
            chkOnline.TabIndex = 13;
            chkOnline.Text = "Online";
            chkOnline.UseVisualStyleBackColor = true;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 48F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(88, 9);
            label2.Name = "label2";
            label2.Size = new Size(762, 106);
            label2.TabIndex = 14;
            label2.Text = "Registrar Artilharia";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(914, 600);
            Controls.Add(label2);
            Controls.Add(chkOnline);
            Controls.Add(label1);
            Controls.Add(Btn_SalvarArtilharia);
            Controls.Add(Lbl_StatusArtilharia);
            Controls.Add(Lbl_LatitudeArtilharia);
            Controls.Add(Lbl_LongitudeArtilharia);
            Controls.Add(Lbl_DescriçãoArtilharia);
            Controls.Add(Tb_SistemaArtilharia);
            Controls.Add(Tb_LatitudeArtilharia);
            Controls.Add(Tb_LongitudeArtilharia);
            Controls.Add(Tb_DescricaoArtilharia);
            Margin = new Padding(3, 4, 3, 4);
            Name = "Form1";
            Text = "Registro de Artilharia";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private TextBox Tb_DescricaoArtilharia;
        private TextBox Tb_LongitudeArtilharia;
        private TextBox Tb_LatitudeArtilharia;
        private TextBox Tb_SistemaArtilharia;
        private Label Lbl_DescriçãoArtilharia;
        private Label Lbl_LongitudeArtilharia;
        private Label Lbl_LatitudeArtilharia;
        private Label Lbl_StatusArtilharia;
        private Button Btn_SalvarArtilharia;
        private Label label1;
        private CheckBox chkOnline;
        private Label label2;
    }
}
