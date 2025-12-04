using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ParkingVehicles
{
    internal class FuncDGV
    {
        private static void aplicarColorDGV(DataGridView dgv)
        {
            //Capçalera
            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(56, 77, 135);
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.FromArgb(222, 222, 222);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = Color.FromArgb(56, 77, 135);
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.FromArgb(222, 222, 222);
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Microsoft JhengHei UI", 11, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(3);
            dgv.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;

            //Files
            dgv.DefaultCellStyle.BackColor = Color.FromArgb(160,177,222);
            //dgv.DefaultCellStyle.BackColor = Color.FromArgb(79, 110, 193);
            dgv.DefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(4, 217, 139);
            //dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(67, 217, 189);
            dgv.DefaultCellStyle.SelectionForeColor = Color.FromArgb(2, 24, 89);
            dgv.DefaultCellStyle.Font = new Font("Microsoft JhengHei UI", 10);

            //Files alternes
            //dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(130, 170, 246);
            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(208, 221, 240);
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = Color.Black;
            dgv.DefaultCellStyle.SelectionBackColor = Color.FromArgb(4, 217, 139);
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = Color.FromArgb(2, 24, 89);
            dgv.AlternatingRowsDefaultCellStyle.Font = new Font("Microsoft JhengHei UI", 10);

        }

        public static void aplicarFormatDGV(DataGridView dgv)
        {
            dgv.ReadOnly = true;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            //dgv.RowHeadersWidth = 30;
            dgv.RowHeadersVisible = false;

            //Text de les capçaleres en majúscules
            foreach (DataGridViewColumn col in dgv.Columns)
            {
                if (col.ValueType == typeof(int))
                {
                    //Ajustar columnes numèriques
                    col.AutoSizeMode = DataGridViewAutoSizeColumnMode.ColumnHeader;
                }

                col.HeaderText = col.HeaderText.ToUpper();
            }

            aplicarColorDGV(dgv);
        }

        public static void dadesVehicles(DataGridView dgv)
        {
            dgv.Columns["TiposVehiculo"].Visible = false;

            if (dgv.Columns.Contains("TipoVehiculoId"))
                dgv.Columns["TipoVehiculoId"].Visible = false;

            if (!dgv.Columns.Contains("NomTipoVehiculo"))
            {
                dgv.Columns.Add("NomTipoVehiculo", "Tipus de vehicle");
            }
            foreach (DataGridViewRow row in dgv.Rows)
            {
                Vehiculos v = row.DataBoundItem as Vehiculos;
                if (v != null)
                {
                    row.Cells["NomTipoVehiculo"].Value = v.TiposVehiculo.Nombre;
                }
            }

            aplicarFormatDGV(dgv);
        }

        public static void dadesTipus(DataGridView dgv)
        {
            dgv.Columns["Vehiculos"].Visible = false;

            //if (dgv.Columns.Contains("TipoVehiculoId"))
            //    dgv.Columns["TipoVehiculoId"].Visible = false;

            //if (!dgv.Columns.Contains("NomTipoVehiculo"))
            //{
            //    dgv.Columns.Add("NomTipoVehiculo", "Tipus de vehicle");
            //}
            //foreach (DataGridViewRow row in dgv.Rows)
            //{
            //    Vehiculos v = row.DataBoundItem as Vehiculos;
            //    if (v != null)
            //    {
            //        row.Cells["NomTipoVehiculo"].Value = v.TiposVehiculo.Nombre;
            //    }
            //}

            aplicarFormatDGV(dgv);
        }
    }
}
