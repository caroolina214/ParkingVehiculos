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
    public partial class FormTipusVehicle : Form
    {
        public FormTipusVehicle(bool mostrarEditor)
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi; //Per a obtenir millor resolució

            grpbEditarDades.Visible = mostrarEditor;

            if (!mostrarEditor)
            {
                dgvTipus.Location = new Point(34, 71);
                dgvTipus.Size = new Size(984, 517);
            }
            else
            {
                dgvTipus.Location = new Point(34, 222);
                dgvTipus.Size = new Size(984, 366);
            }
        }

        private void FormTipusVehicle_Load(object sender, EventArgs e)
        {
            dgvTipus.DataSource = new DataManager().llistarTipus();
            FuncDGV.dadesTipus(dgvTipus);
            dgvTipus.ClearSelection();
        }

        private void tancarFinestraToolStripMenuItem_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private bool comprovarDades()
        {
            bool ok = true;
            if (string.IsNullOrWhiteSpace(txtNom.Text))
            {
                txtNom.BackColor = Color.MistyRose;
                ok = false;
            }

            return ok;
        }

        private void netejarCamps()
        {
            txtNom.Clear();
            numTarifa.Value = numTarifa.Minimum;
        }

        private void btnAfegirTipus_Click(object sender, EventArgs e)
        {
            bool ok_accio = false;

            txtNom.BackColor = SystemColors.Window;

            if (!comprovarDades())
            {
                MessageBox.Show("<!> No s'ha realitzat l'acció.\nRevisa els camps.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {
                if (dgvTipus.SelectedRows.Count > 0)
                {
                    int id_t = (int)dgvTipus.SelectedRows[0].Cells["Id"].Value;

                    ok_accio = DataManager.editarTipus(id_t, txtNom.Text, numTarifa.Value);
                }
                else
                {
                    ok_accio = DataManager.afegirTipus(txtNom.Text, numTarifa.Value);
                }

                if (ok_accio)
                    MessageBox.Show("Tipus de vehicle guardat correctament.", "Correcte", MessageBoxButtons.OK, MessageBoxIcon.Information);
                else
                    MessageBox.Show("No s'ha pogut guardar el tipus de vehicle.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);

                dgvTipus.DataSource = new DataManager().llistarTipus();
                FuncDGV.dadesTipus(dgvTipus);
                dgvTipus.ClearSelection();
                netejarCamps();
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTipus.Rows.Count <= 0)
            {
                MessageBox.Show("Prova primer a afegir un tipus de vehicle.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (dgvTipus.SelectedRows.Count > 0)
            {
                int id_t = (int)dgvTipus.SelectedRows[0].Cells["Id"].Value;
                string nom = dgvTipus.SelectedRows[0].Cells["Nombre"].Value.ToString();
                decimal tarifa = (decimal)dgvTipus.SelectedRows[0].Cells["TarifaHora"].Value;

                DialogResult res = MessageBox.Show($"Estàs segur que vols eliminar el vehicle [{id_t}] {nom} - {tarifa}€/h ?" +
                                                   "\n\nAquesta acció no es pot desfer.",
                                                   "Confirmar eliminació", MessageBoxButtons.OKCancel, MessageBoxIcon.Warning);

                if (res == DialogResult.OK)
                {
                    DataManager.eliminarTipus(id_t);
                    MessageBox.Show("Tipus de vehicle eliminat correctament.", "Operació realitzada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    dgvTipus.DataSource = new DataManager().llistarTipus();
                    FuncDGV.dadesTipus(dgvTipus);
                }
                else
                {
                    MessageBox.Show("El tipus de vehicle no s'ha eliminat", "Operació cancel·lada", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }

                dgvTipus.ClearSelection();
            }
            else
            {
                MessageBox.Show("Prova primer a seleccionar un tipus de vehicle.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void dgvTipus_SelectionChanged(object sender, EventArgs e)
        {
            bool tipus_selec = dgvTipus != null && dgvTipus.SelectedRows.Count > 0;

            btnEliminar.Enabled = tipus_selec;
            btnAfegirTipus.Text = tipus_selec ? "Modificar dades" : "Afegir tipus";
            btnClean.Enabled = tipus_selec;

            if (tipus_selec)
            {
                TiposVehiculo tipo = dgvTipus.SelectedRows[0].DataBoundItem as TiposVehiculo;
                int id_tipus = tipo.Id;
                txtNom.Text = tipo.Nombre;
                numTarifa.Value = tipo.TarifaHora;

                btnClean.BackColor = Color.FromArgb(255, 138, 101);
                lblBarraEstat.Text = $"Gestió de Tipus de vehicles : Total [{dgvTipus.Rows.Count}] - Seleccionat [{tipo.Id}]";
            }
            else
            {
                netejarCamps();
                btnClean.BackColor = SystemColors.InactiveCaption;
                lblBarraEstat.Text = $"Gestió de Tipus de vehicles : Total [{dgvTipus.Rows.Count}] - Cap tipus de vehicle seleccionat";
            }
        }

        private void btnClean_Click(object sender, EventArgs e)
        {
            dgvTipus.ClearSelection();
        }
    }
}
