namespace ParkingVehicles
{
    partial class FormVehicles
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormVehicles));
            this.barraEstat = new System.Windows.Forms.StatusStrip();
            this.lblBarraEstat = new System.Windows.Forms.ToolStripStatusLabel();
            this.dgvVehicles = new System.Windows.Forms.DataGridView();
            this.btnClean = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnAfegirVehicle = new System.Windows.Forms.Button();
            this.menuApp = new System.Windows.Forms.MenuStrip();
            this.tipusDeVehiclesToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.llistarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.afegirOModificarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.grpbEditarDades = new System.Windows.Forms.GroupBox();
            this.lblMarca = new System.Windows.Forms.Label();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.lblModel = new System.Windows.Forms.Label();
            this.txtModel = new System.Windows.Forms.TextBox();
            this.lblTipus = new System.Windows.Forms.Label();
            this.lblMatricula = new System.Windows.Forms.Label();
            this.cmbTipus = new System.Windows.Forms.ComboBox();
            this.txtMatricula = new System.Windows.Forms.TextBox();
            this.appToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.finalitzarProgramaToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.barraEstat.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicles)).BeginInit();
            this.menuApp.SuspendLayout();
            this.grpbEditarDades.SuspendLayout();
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
            this.lblBarraEstat.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.lblBarraEstat.Name = "lblBarraEstat";
            this.lblBarraEstat.Size = new System.Drawing.Size(76, 20);
            this.lblBarraEstat.Text = "Estat App:";
            // 
            // dgvVehicles
            // 
            this.dgvVehicles.AllowUserToAddRows = false;
            this.dgvVehicles.AllowUserToDeleteRows = false;
            this.dgvVehicles.AllowUserToResizeColumns = false;
            this.dgvVehicles.AllowUserToResizeRows = false;
            this.dgvVehicles.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvVehicles.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvVehicles.Location = new System.Drawing.Point(39, 222);
            this.dgvVehicles.Name = "dgvVehicles";
            this.dgvVehicles.ReadOnly = true;
            this.dgvVehicles.RowHeadersWidth = 51;
            this.dgvVehicles.RowTemplate.Height = 24;
            this.dgvVehicles.Size = new System.Drawing.Size(984, 366);
            this.dgvVehicles.TabIndex = 3;
            this.dgvVehicles.SelectionChanged += new System.EventHandler(this.dgvVehicles_SelectionChanged);
            // 
            // btnClean
            // 
            this.btnClean.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(128)))), ((int)(((byte)(128)))));
            this.btnClean.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnClean.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnClean.Location = new System.Drawing.Point(852, 594);
            this.btnClean.Name = "btnClean";
            this.btnClean.Size = new System.Drawing.Size(171, 41);
            this.btnClean.TabIndex = 7;
            this.btnClean.Text = "Esborrar selecció";
            this.btnClean.UseVisualStyleBackColor = false;
            this.btnClean.Click += new System.EventHandler(this.btnClean_Click);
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
            this.btnEliminar.Text = "Eliminar vehicle";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnAfegirVehicle
            // 
            this.btnAfegirVehicle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(4)))), ((int)(((byte)(217)))), ((int)(((byte)(139)))));
            this.btnAfegirVehicle.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnAfegirVehicle.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAfegirVehicle.ForeColor = System.Drawing.SystemColors.ControlText;
            this.btnAfegirVehicle.Location = new System.Drawing.Point(780, 36);
            this.btnAfegirVehicle.Name = "btnAfegirVehicle";
            this.btnAfegirVehicle.Size = new System.Drawing.Size(165, 41);
            this.btnAfegirVehicle.TabIndex = 31;
            this.btnAfegirVehicle.Text = "Afegir vehicle";
            this.btnAfegirVehicle.UseVisualStyleBackColor = false;
            this.btnAfegirVehicle.Click += new System.EventHandler(this.btnAfegirVehicle_Click);
            // 
            // menuApp
            // 
            this.menuApp.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(77)))), ((int)(((byte)(89)))));
            this.menuApp.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.menuApp.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuApp.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.appToolStripMenuItem,
            this.tipusDeVehiclesToolStripMenuItem});
            this.menuApp.Location = new System.Drawing.Point(0, 0);
            this.menuApp.Name = "menuApp";
            this.menuApp.Size = new System.Drawing.Size(1062, 40);
            this.menuApp.TabIndex = 32;
            this.menuApp.Text = "Menu";
            // 
            // tipusDeVehiclesToolStripMenuItem
            // 
            this.tipusDeVehiclesToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.llistarToolStripMenuItem,
            this.afegirOModificarToolStripMenuItem});
            this.tipusDeVehiclesToolStripMenuItem.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.tipusDeVehiclesToolStripMenuItem.Name = "tipusDeVehiclesToolStripMenuItem";
            this.tipusDeVehiclesToolStripMenuItem.Size = new System.Drawing.Size(152, 36);
            this.tipusDeVehiclesToolStripMenuItem.Text = "Tipus de vehicles";
            // 
            // llistarToolStripMenuItem
            // 
            this.llistarToolStripMenuItem.Name = "llistarToolStripMenuItem";
            this.llistarToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.llistarToolStripMenuItem.Text = "Llistar";
            this.llistarToolStripMenuItem.Click += new System.EventHandler(this.llistarTipusToolStripMenuItem_Click);
            // 
            // afegirOModificarToolStripMenuItem
            // 
            this.afegirOModificarToolStripMenuItem.Name = "afegirOModificarToolStripMenuItem";
            this.afegirOModificarToolStripMenuItem.Size = new System.Drawing.Size(230, 28);
            this.afegirOModificarToolStripMenuItem.Text = "Afegir o modificar";
            this.afegirOModificarToolStripMenuItem.Click += new System.EventHandler(this.afegirOModificarTipusToolStripMenuItem_Click);
            // 
            // grpbEditarDades
            // 
            this.grpbEditarDades.Controls.Add(this.lblMarca);
            this.grpbEditarDades.Controls.Add(this.txtMarca);
            this.grpbEditarDades.Controls.Add(this.btnEliminar);
            this.grpbEditarDades.Controls.Add(this.btnAfegirVehicle);
            this.grpbEditarDades.Controls.Add(this.lblModel);
            this.grpbEditarDades.Controls.Add(this.txtModel);
            this.grpbEditarDades.Controls.Add(this.lblTipus);
            this.grpbEditarDades.Controls.Add(this.lblMatricula);
            this.grpbEditarDades.Controls.Add(this.cmbTipus);
            this.grpbEditarDades.Controls.Add(this.txtMatricula);
            this.grpbEditarDades.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.grpbEditarDades.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.grpbEditarDades.Location = new System.Drawing.Point(39, 58);
            this.grpbEditarDades.Margin = new System.Windows.Forms.Padding(10);
            this.grpbEditarDades.Name = "grpbEditarDades";
            this.grpbEditarDades.Size = new System.Drawing.Size(984, 145);
            this.grpbEditarDades.TabIndex = 33;
            this.grpbEditarDades.TabStop = false;
            this.grpbEditarDades.Text = "Dades del vehicle";
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Location = new System.Drawing.Point(398, 103);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(56, 20);
            this.lblMarca.TabIndex = 7;
            this.lblMarca.Text = "Marca";
            // 
            // txtMarca
            // 
            this.txtMarca.Location = new System.Drawing.Point(507, 96);
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(202, 26);
            this.txtMarca.TabIndex = 6;
            // 
            // lblModel
            // 
            this.lblModel.AutoSize = true;
            this.lblModel.Location = new System.Drawing.Point(398, 62);
            this.lblModel.Name = "lblModel";
            this.lblModel.Size = new System.Drawing.Size(54, 20);
            this.lblModel.TabIndex = 5;
            this.lblModel.Text = "Model";
            // 
            // txtModel
            // 
            this.txtModel.Location = new System.Drawing.Point(507, 55);
            this.txtModel.Name = "txtModel";
            this.txtModel.Size = new System.Drawing.Size(202, 26);
            this.txtModel.TabIndex = 4;
            // 
            // lblTipus
            // 
            this.lblTipus.AutoSize = true;
            this.lblTipus.Location = new System.Drawing.Point(24, 99);
            this.lblTipus.Name = "lblTipus";
            this.lblTipus.Size = new System.Drawing.Size(50, 20);
            this.lblTipus.TabIndex = 3;
            this.lblTipus.Text = "Tipus";
            // 
            // lblMatricula
            // 
            this.lblMatricula.AutoSize = true;
            this.lblMatricula.Location = new System.Drawing.Point(24, 52);
            this.lblMatricula.Name = "lblMatricula";
            this.lblMatricula.Size = new System.Drawing.Size(78, 20);
            this.lblMatricula.TabIndex = 2;
            this.lblMatricula.Text = "Matricula";
            // 
            // cmbTipus
            // 
            this.cmbTipus.FormattingEnabled = true;
            this.cmbTipus.Location = new System.Drawing.Point(133, 96);
            this.cmbTipus.Name = "cmbTipus";
            this.cmbTipus.Size = new System.Drawing.Size(202, 28);
            this.cmbTipus.TabIndex = 1;
            // 
            // txtMatricula
            // 
            this.txtMatricula.Location = new System.Drawing.Point(133, 52);
            this.txtMatricula.Name = "txtMatricula";
            this.txtMatricula.Size = new System.Drawing.Size(202, 26);
            this.txtMatricula.TabIndex = 0;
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
            this.finalitzarProgramaToolStripMenuItem.Size = new System.Drawing.Size(236, 38);
            this.finalitzarProgramaToolStripMenuItem.Text = "Tornar arrere";
            this.finalitzarProgramaToolStripMenuItem.Click += new System.EventHandler(this.tancarFinestraToolStripMenuItem_Click);
            // 
            // FormVehicles
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(126)))), ((int)(((byte)(140)))));
            this.ClientSize = new System.Drawing.Size(1062, 673);
            this.Controls.Add(this.grpbEditarDades);
            this.Controls.Add(this.menuApp);
            this.Controls.Add(this.btnClean);
            this.Controls.Add(this.dgvVehicles);
            this.Controls.Add(this.barraEstat);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormVehicles";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "FormVehicles";
            this.Load += new System.EventHandler(this.FormVehicles_Load);
            this.barraEstat.ResumeLayout(false);
            this.barraEstat.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvVehicles)).EndInit();
            this.menuApp.ResumeLayout(false);
            this.menuApp.PerformLayout();
            this.grpbEditarDades.ResumeLayout(false);
            this.grpbEditarDades.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.StatusStrip barraEstat;
        private System.Windows.Forms.ToolStripStatusLabel lblBarraEstat;
        private System.Windows.Forms.DataGridView dgvVehicles;
        private System.Windows.Forms.Button btnClean;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button btnAfegirVehicle;
        private System.Windows.Forms.MenuStrip menuApp;
        private System.Windows.Forms.ToolStripMenuItem appToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem finalitzarProgramaToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tipusDeVehiclesToolStripMenuItem;
        private System.Windows.Forms.GroupBox grpbEditarDades;
        private System.Windows.Forms.ToolStripMenuItem llistarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem afegirOModificarToolStripMenuItem;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.TextBox txtMarca;
        private System.Windows.Forms.Label lblModel;
        private System.Windows.Forms.TextBox txtModel;
        private System.Windows.Forms.Label lblTipus;
        private System.Windows.Forms.Label lblMatricula;
        private System.Windows.Forms.ComboBox cmbTipus;
        private System.Windows.Forms.TextBox txtMatricula;
    }
}