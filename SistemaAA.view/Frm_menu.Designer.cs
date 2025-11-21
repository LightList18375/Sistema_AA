namespace SistemaAA.view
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
            registroDeArtilhariaToolStripMenuItem = new ToolStripMenuItem();
            consultaToolStripMenuItem = new ToolStripMenuItem();
            radarToolStripMenuItem = new ToolStripMenuItem();
            registroToolStripMenuItem = new ToolStripMenuItem();
            consultaToolStripMenuItem1 = new ToolStripMenuItem();
            seleçãoDeAlvosToolStripMenuItem = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(24, 24);
            menuStrip1.Items.AddRange(new ToolStripItem[] { artilhariaToolStripMenuItem, radarToolStripMenuItem, seleçãoDeAlvosToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(719, 28);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            menuStrip1.ItemClicked += menuStrip1_ItemClicked;
            // 
            // artilhariaToolStripMenuItem
            // 
            artilhariaToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { registroDeArtilhariaToolStripMenuItem, consultaToolStripMenuItem });
            artilhariaToolStripMenuItem.Name = "artilhariaToolStripMenuItem";
            artilhariaToolStripMenuItem.Size = new Size(84, 24);
            artilhariaToolStripMenuItem.Text = "Artilharia";
            // 
            // registroDeArtilhariaToolStripMenuItem
            // 
            registroDeArtilhariaToolStripMenuItem.Name = "registroDeArtilhariaToolStripMenuItem";
            registroDeArtilhariaToolStripMenuItem.Size = new Size(151, 26);
            registroDeArtilhariaToolStripMenuItem.Text = "Registro ";
            registroDeArtilhariaToolStripMenuItem.Click += registroDeArtilhariaToolStripMenuItem_Click;
            // 
            // consultaToolStripMenuItem
            // 
            consultaToolStripMenuItem.Name = "consultaToolStripMenuItem";
            consultaToolStripMenuItem.Size = new Size(151, 26);
            consultaToolStripMenuItem.Text = "Consulta";
            consultaToolStripMenuItem.Click += consultaToolStripMenuItem_Click;
            // 
            // radarToolStripMenuItem
            // 
            radarToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { registroToolStripMenuItem, consultaToolStripMenuItem1 });
            radarToolStripMenuItem.Name = "radarToolStripMenuItem";
            radarToolStripMenuItem.Size = new Size(62, 24);
            radarToolStripMenuItem.Text = "Radar";
            // 
            // registroToolStripMenuItem
            // 
            registroToolStripMenuItem.Name = "registroToolStripMenuItem";
            registroToolStripMenuItem.Size = new Size(149, 26);
            registroToolStripMenuItem.Text = "Registro";
            registroToolStripMenuItem.Click += registroToolStripMenuItem_Click;
            // 
            // consultaToolStripMenuItem1
            // 
            consultaToolStripMenuItem1.Name = "consultaToolStripMenuItem1";
            consultaToolStripMenuItem1.Size = new Size(149, 26);
            consultaToolStripMenuItem1.Text = "Consulta";
            consultaToolStripMenuItem1.Click += consultaToolStripMenuItem1_Click;
            // 
            // seleçãoDeAlvosToolStripMenuItem
            // 
            seleçãoDeAlvosToolStripMenuItem.Name = "seleçãoDeAlvosToolStripMenuItem";
            seleçãoDeAlvosToolStripMenuItem.Size = new Size(134, 24);
            seleçãoDeAlvosToolStripMenuItem.Text = "Seleção de alvos";
            seleçãoDeAlvosToolStripMenuItem.Click += seleçãoDeAlvosToolStripMenuItem_Click;
            // 
            // Frm_principal
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(719, 360);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(2);
            Name = "Frm_principal";
            Text = "Form1";
            Load += Frm_principal_Load;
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
