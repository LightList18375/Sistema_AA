using Microsoft.EntityFrameworkCore;
using SistemaAA.controller;
using SistemaAA.model;

namespace SistemaAA.view
{
    public partial class FrmArtilhariaConsulta : Form
    {
        private readonly ArtilhariaController controller = new ArtilhariaController();
        public FrmArtilhariaConsulta()
        {
            InitializeComponent();
            this.Load += FrmArtilhariaConsulta_Load;
        }

        private void FrmArtilhariaConsulta_Load(object sender, EventArgs e)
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

        private void FrmArtilhariaConsulta_Load_1(object sender, EventArgs e)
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
    }
}
