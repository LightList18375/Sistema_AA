using Microsoft.EntityFrameworkCore;
using SistemaAA.controller;
using SistemaAA.model;

namespace SistemaAA.view
{
    public partial class FrmRadarConsulta : Form
    {
        private readonly RadarController controller = new RadarController();
        public FrmRadarConsulta()
        {
            InitializeComponent();
            this.Load += FrmRadarConsulta_Load;
        }

        private void FrmRadarConsulta_Load(object sender, EventArgs e)
        {
            try
            {
                using var db = new AppDbContext();
                {
                    db.Database.OpenConnection();
                    db.Database.CloseConnection();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao conectar ao banco de dados: " + ex.Message);
                return;
            }
            try
            {
                var Lista = controller.Listar();
                dataGridView1.DataSource = Lista;

                dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dataGridView1.ReadOnly = true;
                dataGridView1.AllowUserToAddRows = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao carregar os radares: " + ex.Message);
            }
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void btnFiltrar_Click(object sender, EventArgs e)
        {
            string termo = txtFiltro.Text.Trim();

            try
            {
                var lista = string.IsNullOrWhiteSpace(termo)
                    ? controller.Listar()
                    : controller.Filtrar(termo);

                dataGridView1.DataSource = lista;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro ao filtrar: " + ex.Message);
            }
        }

        private void txtFiltro_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
