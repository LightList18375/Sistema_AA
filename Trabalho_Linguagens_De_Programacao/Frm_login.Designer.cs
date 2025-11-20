namespace Sistema_de_Defesa_Aerea
{
    partial class Frm_login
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
            btn_entrar = new Button();
            btn_sair = new Button();
            Lbl_usuario = new Label();
            txt_usuario = new TextBox();
            lbl_senha = new Label();
            txt_senha = new TextBox();
            SuspendLayout();
            // 
            // btn_entrar
            // 
            btn_entrar.Location = new Point(229, 302);
            btn_entrar.Name = "btn_entrar";
            btn_entrar.Size = new Size(112, 34);
            btn_entrar.TabIndex = 0;
            btn_entrar.Text = "Entrar";
            btn_entrar.UseVisualStyleBackColor = true;
            btn_entrar.Click += btn_entrar_Click;
            // 
            // btn_sair
            // 
            btn_sair.Location = new Point(448, 302);
            btn_sair.Name = "btn_sair";
            btn_sair.Size = new Size(112, 34);
            btn_sair.TabIndex = 1;
            btn_sair.Text = "Sair";
            btn_sair.UseVisualStyleBackColor = true;
            btn_sair.Click += btn_sair_Click;
            // 
            // Lbl_usuario
            // 
            Lbl_usuario.AutoSize = true;
            Lbl_usuario.Location = new Point(241, 113);
            Lbl_usuario.Name = "Lbl_usuario";
            Lbl_usuario.Size = new Size(76, 25);
            Lbl_usuario.TabIndex = 2;
            Lbl_usuario.Text = "Usuário:";
            // 
            // txt_usuario
            // 
            txt_usuario.Location = new Point(338, 110);
            txt_usuario.Name = "txt_usuario";
            txt_usuario.Size = new Size(222, 31);
            txt_usuario.TabIndex = 3;
            // 
            // lbl_senha
            // 
            lbl_senha.AutoSize = true;
            lbl_senha.Location = new Point(241, 186);
            lbl_senha.Name = "lbl_senha";
            lbl_senha.Size = new Size(64, 25);
            lbl_senha.TabIndex = 4;
            lbl_senha.Text = "Senha:";
            // 
            // txt_senha
            // 
            txt_senha.Location = new Point(338, 183);
            txt_senha.Name = "txt_senha";
            txt_senha.Size = new Size(222, 31);
            txt_senha.TabIndex = 5;
            txt_senha.UseSystemPasswordChar = true;
            // 
            // Frm_login
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(txt_senha);
            Controls.Add(lbl_senha);
            Controls.Add(txt_usuario);
            Controls.Add(Lbl_usuario);
            Controls.Add(btn_sair);
            Controls.Add(btn_entrar);
            MaximizeBox = false;
            Name = "Frm_login";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Login";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btn_entrar;
        private Button btn_sair;
        private Label Lbl_usuario;
        private TextBox txt_usuario;
        private Label lbl_senha;
        private TextBox txt_senha;
    }
}