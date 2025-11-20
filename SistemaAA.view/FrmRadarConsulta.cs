using SistemaAA.controller;

namespace SistemaAA.view
{
    public partial class FrmRadarConsulta : Form
    {
        private readonly RadarController controller = new RadarController();
        public FrmRadarConsulta()
        {
            InitializeComponent();
        }

        private void FrmRadarConsulta_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controller.Listar();
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
