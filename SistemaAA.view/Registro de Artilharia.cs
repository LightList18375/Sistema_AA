using SistemaAA.controller;
using SistemaAA.model;

namespace SistemaAA.view
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void Tb_TituloRegistroArtilharia_TextChanged(object sender, EventArgs e)
        {

        }

        private void Tb_SistemaArtilharia_TextChanged(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void Btn_SalvarArtilharia_Click(object sender, EventArgs e)
        {
            try
            {
                var arma = new Artilharia
                {
                    Id_sistema = Convert.ToInt16(Tb_SistemaArtilharia.Text), // ou comboBoxSistema.SelectedValue
                    Descrição = Tb_DescricaoArtilharia.Text,
                    Latitude = string.IsNullOrWhiteSpace(Tb_LatitudeArtilharia.Text) ? 0 : Convert.ToDecimal(Tb_LatitudeArtilharia.Text),
                    Longitude = string.IsNullOrWhiteSpace(Tb_LongitudeArtilharia.Text) ? 0 : Convert.ToDecimal(Tb_LongitudeArtilharia.Text),
                    Estatus = chkOnline.Checked ? true : false
                };

                var controller = new ArtilhariaController();
                bool sucesso = controller.Cadastrar(arma);

                if (sucesso)
                {
                    MessageBox.Show("Artilharia registrada com sucesso!");
                    Limpar();
                }
                else
                {
                    MessageBox.Show("Erro ao registrar artilharia.");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Valores inválidos. Verifique os campos.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erro: " + ex.Message);
            }
        }

        private void Limpar()
        {
            Tb_SistemaArtilharia.Clear();
            Tb_DescricaoArtilharia.Clear();
            Tb_LatitudeArtilharia.Clear();
            Tb_LongitudeArtilharia.Clear();
            chkOnline.Checked = false;
        }
    }
}
