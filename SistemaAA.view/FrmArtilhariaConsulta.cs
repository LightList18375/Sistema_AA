using SistemaAA.controller;

namespace SistemaAA.view
{
    public partial class FrmArtilhariaConsulta : Form
    {
        private readonly ArtilhariaController controller = new ArtilhariaController();
        public FrmArtilhariaConsulta()
        {
            InitializeComponent();
        }

        private void FrmArtilhariaConsulta_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controller.Listar();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
