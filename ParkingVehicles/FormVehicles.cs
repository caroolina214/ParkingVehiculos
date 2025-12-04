using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParkingVehicles
{
    public partial class FormVehicles : Form
    {
        public FormVehicles(bool mostrarEditor)
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi; //Per a obtenir millor resolució

            grpbEditarDades.Visible = mostrarEditor;

            if(!mostrarEditor)
            {
                dgvVehicles.Location = new Point(34, 71);
                dgvVehicles.Size = new Size(984, 517);
            }
            else
            {
                dgvVehicles.Location = new Point(34, 222);
                dgvVehicles.Size = new Size(984, 366);
            }
        }

        private void FormVehicles_Load(object sender, EventArgs e)
        {
            DataManager.carregarCmbTipos(cmbTipus);
            dgvVehicles.DataSource = new DataManager().llistarVehicles();
            FuncDGV.dadesVehicles(dgvVehicles);
            dgvVehicles.ClearSelection();
        }

        private void tancarFinestraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void llistarTipusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTipusVehicle fTipus = new FormTipusVehicle(false);
            fTipus.ShowDialog();
        }
        

        private void afegirOModificarTipusToolStripMenuItem_Click(object sender, EventArgs e)
        {
            FormTipusVehicle fTipus = new FormTipusVehicle(true);
            fTipus.ShowDialog();
        }

        private bool comprovarDades()
        {
            bool ok = true;
            if (string.IsNullOrWhiteSpace(txtMatricula.Text))
            {
                txtMatricula.BackColor = Color.MistyRose;
                ok = false;
            }
            if (string.IsNullOrWhiteSpace(txtMarca.Text))
            {
                txtMarca.BackColor = Color.MistyRose;
                ok = false;
            }
            if (string.IsNullOrWhiteSpace(txtModel.Text))
            {
                txtModel.BackColor = Color.MistyRose;
                ok = false;
            }
            if (cmbTipus.SelectedIndex == -1)
            {
                cmbTipus.BackColor = Color.MistyRose;
                ok = false;
            }
            return ok;
        }

        private void netejarCamps()
        {
            txtMatricula.Clear();
            txtMarca.Clear();
            txtModel.Clear();
            cmbTipus.SelectedIndex = -1;
        }

        
        private void btnAfegirVehicle_Click(object sender, EventArgs e)
        {
            bool ok_accio = false;

            txtMatricula.BackColor = SystemColors.Window;
            txtMarca.BackColor = SystemColors.Window;
            txtModel.BackColor = SystemColors.Window;
            cmbTipus.BackColor = SystemColors.Window;

            if (!comprovarDades())
            {
                MessageBox.Show("<!> No s'ha realitzat l'acció.\nRevisa els camps.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (dgvVehicles.SelectedRows.Count > 0)
                {
                    int id_v = (int)dgvVehicles.SelectedRows[0].Cells["Id"].Value;

                    ok_accio = DataManager.editarVehicle(id_v, txtMatricula.Text, txtMarca.Text, txtModel.Text, (int)cmbTipus.SelectedValue);
                }
                else
                {
                    ok_accio = DataManager.afegirVehicle(txtMatricula.Text, txtMarca.Text, txtModel.Text, (int)cmbTipus.SelectedValue);
                }

                if (ok_accio)
                    MessageBox.Show("Vehicle guardat correctament.", "Correcte", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("No s'ha pogut guardar el vehicle.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                dgvVehicles.DataSource = new DataManager().llistarVehicles();
                FuncDGV.dadesVehicles(dgvVehicles);
                dgvVehicles.ClearSelection();
                netejarCamps();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvVehicles.Rows.Count <= 0)
            {
                MessageBox.Show("Prova primer a afegir un vehicle.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (dgvVehicles.SelectedRows.Count > 0)
            {
                int id_v = (int)dgvVehicles.SelectedRows[0].Cells["Id"].Value;
                string matricula = dgvVehicles.SelectedRows[0].Cells["Matricula"].Value.ToString();
                string model = dgvVehicles.SelectedRows[0].Cells["Modelo"].Value.ToString();
                string marca = dgvVehicles.SelectedRows[0].Cells["Marca"].Value.ToString();

                DialogResult res = MessageBox.Show($"Estàs segur que vols eliminar el vehicle [{id_v}] {matricula} {model} - {marca}?" +
                                                   "\n\nAquesta acció no es pot desfer.",
                                                   "Confirmar eliminació", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

                if (res == DialogResult.OK)
                {
                    DataManager.eliminarVehicle(id_v);
                    MessageBox.Show("Vehicle eliminat correctament.", "Operació realitzada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvVehicles.DataSource = new DataManager().llistarVehicles();
                    FuncDGV.dadesVehicles(dgvVehicles);
                }
                else
                {
                    MessageBox.Show("El vehicle no s'ha eliminat", "Operació cancel·lada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                dgvVehicles.ClearSelection();
            }
            else
            {
                MessageBox.Show("Prova primer a seleccionar un vehicle.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvVehicles_SelectionChanged(object sender, EventArgs e)
        {
            bool v_selec = dgvVehicles != null && dgvVehicles.SelectedRows.Count > 0;

            btnEliminar.Enabled = v_selec;
            btnAfegirVehicle.Text = v_selec ? "Modificar dades" : "Afegir vehicle";
            btnClean.Enabled = v_selec;

            if (v_selec)
            {
                int id_v = (int)dgvVehicles.SelectedRows[0].Cells["Id"].Value;

                txtMatricula.Text = dgvVehicles.SelectedRows[0].Cells["Matricula"].Value.ToString();
                txtMarca.Text = dgvVehicles.SelectedRows[0].Cells["Marca"].Value.ToString();
                txtModel.Text = dgvVehicles.SelectedRows[0].Cells["Modelo"].Value.ToString();
                cmbTipus.SelectedValue = (int)dgvVehicles.SelectedRows[0].Cells["TipoVehiculoId"].Value;

                btnClean.BackColor = Color.FromArgb(255, 138, 101);
                lblBarraEstat.Text = $"Gestió de Vehicles : Total [{dgvVehicles.Rows.Count}] - Seleccionat [{id_v}]";
            }
            else
            {
                netejarCamps();
                btnClean.BackColor = SystemColors.InactiveCaption;
                lblBarraEstat.Text = $"Gestió de Vehicles : Total [{dgvVehicles.Rows.Count}] - Cap vehicle seleccionat";
            }
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            dgvVehicles.ClearSelection();
        }
    }
}
