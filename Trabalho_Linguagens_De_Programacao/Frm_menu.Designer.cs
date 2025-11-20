namespace Sistema_de_Defesa_Aerea
{
    partial class Frm_principal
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
            menuStrip1 = new MenuStrip();
            artilhariaToolStripMenuItem = new ToolStripMenuItem();
            radarToolStripMenuItem = new ToolStripMenuItem();
            seleçãoDeAlvosToolStripMenuItem = new ToolStripMenuItem();
            registroDeArtilhariaToolStripMenuItem = new ToolStripMenuItem();
            consultaToolStripMenuItem = new ToolStripMenuItem();
            registroToolStripMenuItem = new ToolStripMenuItem();
            consultaToolStripMenuItem1 = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { artilhariaToolStripMenuItem, radarToolStripMenuItem, seleçãoDeAlvosToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(899, 33);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // artilhariaToolStripMenuItem
            // 
            artilhariaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { registroDeArtilhariaToolStripMenuItem, consultaToolStripMenuItem });
            artilhariaToolStripMenuItem.Name = "artilhariaToolStripMenuItem";
            artilhariaToolStripMenuItem.Size = new Size(98, 29);
            artilhariaToolStripMenuItem.Text = "Artilharia";
            // 
            // radarToolStripMenuItem
            // 
            radarToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { registroToolStripMenuItem, consultaToolStripMenuItem1 });
            radarToolStripMenuItem.Name = "radarToolStripMenuItem";
            radarToolStripMenuItem.Size = new Size(74, 29);
            radarToolStripMenuItem.Text = "Radar";
            // 
            // seleçãoDeAlvosToolStripMenuItem
            // 
            seleçãoDeAlvosToolStripMenuItem.Name = "seleçãoDeAlvosToolStripMenuItem";
            seleçãoDeAlvosToolStripMenuItem.Size = new Size(159, 29);
            seleçãoDeAlvosToolStripMenuItem.Text = "Seleção de alvos";
            // 
            // registroDeArtilhariaToolStripMenuItem
            // 
            registroDeArtilhariaToolStripMenuItem.Name = "registroDeArtilhariaToolStripMenuItem";
            registroDeArtilhariaToolStripMenuItem.Size = new Size(270, 34);
            registroDeArtilhariaToolStripMenuItem.Text = "Registro ";
            // 
            // consultaToolStripMenuItem
            // 
            consultaToolStripMenuItem.Name = "consultaToolStripMenuItem";
            consultaToolStripMenuItem.Size = new Size(270, 34);
            consultaToolStripMenuItem.Text = "Consulta";
            // 
            // registroToolStripMenuItem
            // 
            registroToolStripMenuItem.Name = "registroToolStripMenuItem";
            registroToolStripMenuItem.Size = new Size(270, 34);
            registroToolStripMenuItem.Text = "Registro";
            // 
            // consultaToolStripMenuItem1
            // 
            consultaToolStripMenuItem1.Name = "consultaToolStripMenuItem1";
            consultaToolStripMenuItem1.Size = new Size(270, 34);
            consultaToolStripMenuItem1.Text = "Consulta";
            // 
            // Frm_principal
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(899, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "Frm_principal";
            Text = "Form1";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem artilhariaToolStripMenuItem;
        private ToolStripMenuItem registroDeArtilhariaToolStripMenuItem;
        private ToolStripMenuItem consultaToolStripMenuItem;
        private ToolStripMenuItem radarToolStripMenuItem;
        private ToolStripMenuItem registroToolStripMenuItem;
        private ToolStripMenuItem consultaToolStripMenuItem1;
        private ToolStripMenuItem seleçãoDeAlvosToolStripMenuItem;
    }
}
