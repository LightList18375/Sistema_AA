using System;
using System.Data;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using SistemaAA.controller;
using SistemaAA.model;

namespace SistemaAA.view
{
    public partial class Frm_login : Form
    {
        public Frm_login()
        {
            InitializeComponent();
        }

        private void btn_entrar_Click(object sender, EventArgs e)
        {
            short idOperador = 0;
            if (!short.TryParse(txt_senha.Text, out idOperador))
            {
                MessageBox.Show("ID inválido.");
                return;
            }

            var OpCrtl = new OperadorController();
            if (OpCrtl.ValidarOperador(txt_usuario.Text, idOperador, out Operador operador))
            {
                Frm_principal frm = new Frm_principal();
                frm.Show();
                this.Hide();
                
            }
            else
            {
                MessageBox.Show("Usuário ou senha incorretos.");
            }
        }

        private void btn_sair_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void txt_usuario_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
