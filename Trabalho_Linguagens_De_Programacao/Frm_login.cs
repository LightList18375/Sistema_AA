using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;

namespace Sistema_de_Defesa_Aerea
{
    public partial class Frm_login : Form
    {
        SqlConnection Conexao = new SqlConnection(
     @"Server=DESKTOP-ET4EIU4;Database=Sistema_aereo;Trusted_Connection=True;"
 );


        public Frm_login()
        {
            InitializeComponent();
            txt_usuario.Select();
        }

        // 🔹 Verifica campos vazios
        bool VerificarCampos()
        {
            if (txt_usuario.Text == "" || txt_senha.Text == "")
            {
                MessageBox.Show("Preencha todos os campos!",
                    "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

                txt_usuario.Select();
                return false;
            }
            return true;
        }

        private void btn_entrar_Click(object sender, EventArgs e)
        {
            if (!VerificarCampos())
                return;

            try
            {
                Conexao.Open();

                string query =
                    "SELECT * FROM Operador WHERE Nome = @user AND Id_operador = @senha";

                SqlCommand cmd = new SqlCommand(query, Conexao);
                cmd.Parameters.AddWithValue("@user", txt_usuario.Text);
                cmd.Parameters.AddWithValue("@senha", txt_senha.Text);

                DataTable tabela = new DataTable();
                SqlDataAdapter da = new SqlDataAdapter(cmd);
                da.Fill(tabela);

                if (tabela.Rows.Count == 1)
                {
                    // Login OK
                    Frm_principal principal = new Frm_principal();
                    this.Hide();
                    principal.Show();
                }
                else
                {
                    MessageBox.Show("Usuário ou senha incorretos!",
                        "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);

                    txt_usuario.Text = "";
                    txt_senha.Text = "";
                    txt_usuario.Select();
                }
            }
            catch (Exception erro)
            {
                MessageBox.Show("Erro ao conectar: " + erro.Message);
            }
            finally
            {
                Conexao.Close();
            }
        }


        private void btn_sair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
