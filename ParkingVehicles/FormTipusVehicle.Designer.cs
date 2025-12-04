namespace ParkingVehicles
{
    partial class FormTipusVehicle
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormTipusVehicle));
            this.barraEstat = new System.Windows.Forms.StatusStrip();
            this.lblBarraEstat = new System.Windows.Forms.ToolStripStatusLabel();
            this.menuApp = new System.Windows.Forms.MenuStrip();
            this.appToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.finalitzarProgramaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.grpbEditarDades = new System.Windows.Forms.GroupBox();
            this.numTarifa = new System.Windows.Forms.NumericUpDown();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnAfegirTipus = new System.Windows.Forms.Button();
            this.lblTarifa = new System.Windows.Forms.Label();
            this.lblNom = new System.Windows.Forms.Label();
            this.txtNom = new System.Windows.Forms.TextBox();
            this.btnClean = new System.Windows.Forms.Button();
            this.dgvTipus = new System.Windows.Forms.DataGridView();
            this.barraEstat.SuspendLayout();
            this.menuApp.SuspendLayout();
            this.grpbEditarDades.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTarifa)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTipus)).BeginInit();
            this.SuspendLayout();
            // 
            // barraEstat
            // 
            this.barraEstat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(94)))), ((int)(((byte)(115)))), ((int)(((byte)(128)))));
            this.barraEstat.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.barraEstat.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblBarraEstat});
            this.barraEstat.Location = new System.Drawing.Point(0, 647);
            this.barraEstat.Name = "barraEstat";
            this.barraEstat.Size = new System.Drawing.Size(1062, 26);
            this.barraEstat.TabIndex = 2;
            this.barraEstat.Text = "statusStrip1";
            // 
            // lblBarraEstat
            // 
            this.lblBarraEstat.Name = "lblBarraEstat";
            this.lblBarraEstat.Size = new System.Drawing.Size(76, 20);
            this.lblBarraEstat.Text = "Estat App:";
            // 
            // menuApp
            // 
            this.menuApp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(77)))), ((int)(((byte)(89)))));
            this.menuApp.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.menuApp.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuApp.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.appToolStripMenuItem});
            this.menuApp.Location = new System.Drawing.Point(0, 0);
            this.menuApp.Name = "menuApp";
            this.menuApp.Size = new System.Drawing.Size(1062, 40);
            this.menuApp.TabIndex = 33;
            this.menuApp.Text = "Menu";
            // 
            // appToolStripMenuItem
            // 
            this.appToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.finalitzarProgramaToolStripMenuItem});
            this.appToolStripMenuItem.Font = new System.Drawing.Font("Impact", 14F);
            this.appToolStripMenuItem.ForeColor = System.Drawing.SystemColors.ControlLight;
            this.appToolStripMenuItem.Image = global::ParkingVehicles.Properties.Resources.aparcamiento_de_coches;
            this.appToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.appToolStripMenuItem.Name = "appToolStripMenuItem";
            this.appToolStripMenuItem.Size = new System.Drawing.Size(212, 36);
            this.appToolStripMenuItem.Text = "Parking Mariola";
            // 
            // finalitzarProgramaToolStripMenuItem
            // 
            this.finalitzarProgramaToolStripMenuItem.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.finalitzarProgramaToolStripMenuItem.Image = global::ParkingVehicles.Properties.Resources.atras__3_;
            this.finalitzarProgramaToolStripMenuItem.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            this.finalitzarProgramaToolStripMenuItem.Name = "finalitzarProgramaToolStripMenuItem";
            this.finalitzarProgramaToolStripMenuItem.Size = new System.Drawing.Size(207, 38);
            this.finalitzarProgramaToolStripMenuItem.Text = "Tornar arrere";
            this.finalitzarProgramaToolStripMenuItem.Click += new System.EventHandler(this.tancarFinestraToolStripMenuItem_Click);
            // 
            // grpbEditarDades
            // 
            this.grpbEditarDades.Controls.Add(this.numTarifa);
            this.grpbEditarDades.Controls.Add(this.btnEliminar);
            this.grpbEditarDades.Controls.Add(this.btnAfegirTipus);
            this.grpbEditarDades.Controls.Add(this.lblTarifa);
            this.grpbEditarDades.Controls.Add(this.lblNom);
            this.grpbEditarDades.Controls.Add(this.txtNom);
            this.grpbEditarDades.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbEditarDades.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.grpbEditarDades.Location = new System.Drawing.Point(39, 60);
            this.grpbEditarDades.Margin = new System.Windows.Forms.Padding(10);
            this.grpbEditarDades.Name = "grpbEditarDades";
            this.grpbEditarDades.Size = new System.Drawing.Size(984, 145);
            this.grpbEditarDades.TabIndex = 36;
            this.grpbEditarDades.TabStop = false;
            this.grpbEditarDades.Text = "Dades del tipus de vehicle";
            // 
            // numTarifa
            // 
            this.numTarifa.DecimalPlaces = 2;
            this.numTarifa.Increment = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numTarifa.Location = new System.Drawing.Point(196, 97);
            this.numTarifa.Maximum = new decimal(new int[] {
            500,
            0,
            0,
            0});
            this.numTarifa.Minimum = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            this.numTarifa.Name = "numTarifa";
            this.numTarifa.Size = new System.Drawing.Size(276, 26);
            this.numTarifa.TabIndex = 32;
            this.numTarifa.Value = new decimal(new int[] {
            1,
            0,
            0,
            131072});
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(242)))), ((int)(((byte)(73)))), ((int)(((byte)(73)))));
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnEliminar.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnEliminar.Location = new System.Drawing.Point(780, 89);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(165, 41);
            this.btnEliminar.TabIndex = 9;
            this.btnEliminar.Text = "Eliminar tipus";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnAfegirTipus
            // 
            this.btnAfegirTipus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(217)))), ((int)(((byte)(139)))));
            this.btnAfegirTipus.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAfegirTipus.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAfegirTipus.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnAfegirTipus.Location = new System.Drawing.Point(780, 36);
            this.btnAfegirTipus.Name = "btnAfegirTipus";
            this.btnAfegirTipus.Size = new System.Drawing.Size(165, 41);
            this.btnAfegirTipus.TabIndex = 31;
            this.btnAfegirTipus.Text = "Afegir tipus";
            this.btnAfegirTipus.UseVisualStyleBackColor = false;
            this.btnAfegirTipus.Click += new System.EventHandler(this.btnAfegirTipus_Click);
            // 
            // lblTarifa
            // 
            this.lblTarifa.AutoSize = true;
            this.lblTarifa.Location = new System.Drawing.Point(24, 99);
            this.lblTarifa.Name = "lblTarifa";
            this.lblTarifa.Size = new System.Drawing.Size(116, 20);
            this.lblTarifa.TabIndex = 5;
            this.lblTarifa.Text = "Tarifa (€/hora)";
            // 
            // lblNom
            // 
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(24, 56);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(112, 20);
            this.lblNom.TabIndex = 2;
            this.lblNom.Text = "Nom del tipus";
            // 
            // txtNom
            // 
            this.txtNom.Location = new System.Drawing.Point(196, 53);
            this.txtNom.Name = "txtNom";
            this.txtNom.Size = new System.Drawing.Size(276, 26);
            this.txtNom.TabIndex = 0;
            // 
            // btnClean
            // 
            this.btnClean.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnClean.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClean.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClean.Location = new System.Drawing.Point(852, 596);
            this.btnClean.Name = "btnClean";
            this.btnClean.Size = new System.Drawing.Size(171, 41);
            this.btnClean.TabIndex = 35;
            this.btnClean.Text = "Esborrar selecció";
            this.btnClean.UseVisualStyleBackColor = false;
            this.btnClean.Click += new System.EventHandler(this.btnClean_Click);
            // 
            // dgvTipus
            // 
            this.dgvTipus.AllowUserToAddRows = false;
            this.dgvTipus.AllowUserToDeleteRows = false;
            this.dgvTipus.AllowUserToResizeColumns = false;
            this.dgvTipus.AllowUserToResizeRows = false;
            this.dgvTipus.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTipus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTipus.Location = new System.Drawing.Point(39, 224);
            this.dgvTipus.Name = "dgvTipus";
            this.dgvTipus.ReadOnly = true;
            this.dgvTipus.RowHeadersWidth = 51;
            this.dgvTipus.RowTemplate.Height = 24;
            this.dgvTipus.Size = new System.Drawing.Size(984, 366);
            this.dgvTipus.TabIndex = 34;
            this.dgvTipus.SelectionChanged += new System.EventHandler(this.dgvTipus_SelectionChanged);
            // 
            // FormTipusVehicle
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(126)))), ((int)(((byte)(140)))));
            this.ClientSize = new System.Drawing.Size(1062, 673);
            this.Controls.Add(this.grpbEditarDades);
            this.Controls.Add(this.btnClean);
            this.Controls.Add(this.dgvTipus);
            this.Controls.Add(this.menuApp);
            this.Controls.Add(this.barraEstat);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "FormTipusVehicle";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormTipusVehicle";
            this.Load += new System.EventHandler(this.FormTipusVehicle_Load);
            this.barraEstat.ResumeLayout(false);
            this.barraEstat.PerformLayout();
            this.menuApp.ResumeLayout(false);
            this.menuApp.PerformLayout();
            this.grpbEditarDades.ResumeLayout(false);
            this.grpbEditarDades.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTarifa)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTipus)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.StatusStrip barraEstat;
        private System.Windows.Forms.ToolStripStatusLabel lblBarraEstat;
        private System.Windows.Forms.MenuStrip menuApp;
        private System.Windows.Forms.ToolStripMenuItem appToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem finalitzarProgramaToolStripMenuItem;
        private System.Windows.Forms.GroupBox grpbEditarDades;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnAfegirTipus;
        private System.Windows.Forms.Label lblTarifa;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.TextBox txtNom;
        private System.Windows.Forms.Button btnClean;
        private System.Windows.Forms.DataGridView dgvTipus;
        private System.Windows.Forms.NumericUpDown numTarifa;
    }
}