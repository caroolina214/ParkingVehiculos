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
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.Dpi; //Per a obtenir millor resolució
        }

        private void btnLlistarVehicles_Click(object sender, EventArgs e)
        {
            FormVehicles fVehicles = new FormVehicles(false);
            fVehicles.ShowDialog();
        }

        private void btnLlistarTipus_Click(object sender, EventArgs e)
        {
            FormTipusVehicle fTipus = new FormTipusVehicle(false);
            fTipus.ShowDialog();
        }

        private void btnModificarVehicles_Click(object sender, EventArgs e)
        {
            FormVehicles fVehicles = new FormVehicles(true);
            fVehicles.ShowDialog();
        }

        private void btnModificarTipus_Click(object sender, EventArgs e)
        {
            FormTipusVehicle fTipus = new FormTipusVehicle(true);
            fTipus.ShowDialog();
        }
    }
}
