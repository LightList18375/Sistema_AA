using SistemaAA.controller;
using SistemaAA.model;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemaAA.view
{
    public partial class Registro_de_Radar : Form
    {
        public Registro_de_Radar()
        {
            InitializeComponent();
        }

        private void Tb_AlcanceRadar_TextChanged(object sender, EventArgs e)
        {

        }

        private void Btn_SalvarRadar_Click(object sender, EventArgs e)
        {
            try
            {
                var radar = new Radar
                {
                    Id_sistema = Convert.ToInt16(Tb_SistemaRadar.Text),
                    Alcance = string.IsNullOrWhiteSpace(Tb_AlcanceRadar.Text) ? 0 : Convert.ToDecimal(Tb_AlcanceRadar.Text),
                    Latitude = string.IsNullOrWhiteSpace(Tb_LatitudeRadar.Text) ? 0 : Convert.ToDecimal(Tb_LatitudeRadar.Text),
                    Longitude = string.IsNullOrWhiteSpace(Tb_LongitudeRadar.Text) ? 0 : Convert.ToDecimal(Tb_LongitudeRadar.Text)
                };

                var controller = new RadarController();
                bool sucesso = controller.Cadastrar(radar);

                if (sucesso)
                {
                    MessageBox.Show("Novo radar registrado.");
                    LimparCampos();
                }
                else
                {
                    MessageBox.Show("Ocorreu um erro durante o registro.");
                }
            }
            catch (FormatException)
            {
                MessageBox.Show("Favor preencher os campos corretamente");
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Erro: {ex.Message}");
            }
        }

        private void LimparCampos()
        {
            Tb_SistemaRadar.Clear();
            Tb_AlcanceRadar.Clear();
            Tb_LatitudeRadar.Clear();
            Tb_LongitudeRadar.Clear();
        }
    }
}
