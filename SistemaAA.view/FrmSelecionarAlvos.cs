using SistemaAA.Controller;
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
    public partial class FrmSelecionarAlvos : Form
    {
        private readonly AlvosController controller = new AlvosController();
        public FrmSelecionarAlvos()
        {
            InitializeComponent();
        }

        private void FrmSelecionarAlvos_Load(object sender, EventArgs e)
        {
            dataGridView1.DataSource = controller.Listar();

            DataGridViewButtonColumn btnSelect = new DataGridViewButtonColumn();
            btnSelect.HeaderText = "Selecionar";
            btnSelect.Text = "Select";
            btnSelect.UseColumnTextForButtonValue = true;
            btnSelect.Width = 80;

            dataGridView1.Columns.Add(btnSelect);

            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private List<Alvo> alvosSelecionados = new List<Alvo>();

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            if (dataGridView1.Columns[e.ColumnIndex] is DataGridViewButtonColumn)
            {
                Alvo alvo = (Alvo)dataGridView1.Rows[e.RowIndex].DataBoundItem;

                if (!alvosSelecionados.Exists(a => a.Id_alvos == alvo.Id_alvos))
                    alvosSelecionados.Add(alvo);

                MessageBox.Show($"Alvo {alvo.Id_alvos} marcado para seleção.");
            }
        }

        private void dataGridView1_CurrentCellDirtyStateChanged(object sender, EventArgs e)
        {
            if (dataGridView1.IsCurrentCellDirty)
                dataGridView1.CommitEdit(DataGridViewDataErrorContexts.Commit);
        }

        private void btnConfirmar_Click(object sender, EventArgs e)
        {
            if (alvosSelecionados.Count > 0)
            {
                string ids = string.Join(", ", alvosSelecionados.Select(a => a.Id_alvos));
                MessageBox.Show($"Alvos selecionados: {ids}");
            }
            else
            {
                MessageBox.Show("Nenhum alvo selecionado.");
            }
        }
    }
}
