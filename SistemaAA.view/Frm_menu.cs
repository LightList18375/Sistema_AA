using SistemaAA.model;

namespace SistemaAA.view
{
    public partial class Frm_principal : Form
    {
        public Frm_principal()
        {
            InitializeComponent();
        }

        private void Frm_principal_Load(object sender, EventArgs e)
        {

        }

        private void registroDeArtilhariaToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void consultaToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmArtilhariaConsulta frm = new FrmArtilhariaConsulta();
            frm.MdiParent = this; // Definindo MDI Parent
            frm.Show();
        }

        private void registroToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void consultaToolStripMenuItem1_Click(object sender, EventArgs e)
        {
            FrmRadarConsulta frm = new FrmRadarConsulta();
            frm.MdiParent = this;
            frm.Show();
        }

        private void seleçãoDeAlvosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FrmSelecionarAlvos frm = new FrmSelecionarAlvos();
            frm.MdiParent = this;
            frm.Show();
        }
    }
}
