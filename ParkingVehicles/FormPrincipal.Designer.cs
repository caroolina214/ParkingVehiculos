namespace ParkingVehicles
{
    partial class FormPrincipal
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormPrincipal));
            this.btnLlistarVehicles = new System.Windows.Forms.Button();
            this.btnLlistarTipus = new System.Windows.Forms.Button();
            this.btnModificarVehicles = new System.Windows.Forms.Button();
            this.btnModificarTipus = new System.Windows.Forms.Button();
            this.lblTitolL2 = new System.Windows.Forms.Label();
            this.lblTitolL1 = new System.Windows.Forms.Label();
            this.lblInici = new System.Windows.Forms.Label();
            this.imgLogo = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.imgLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // btnLlistarVehicles
            // 
            this.btnLlistarVehicles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(77)))), ((int)(((byte)(135)))));
            this.btnLlistarVehicles.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLlistarVehicles.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLlistarVehicles.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnLlistarVehicles.Location = new System.Drawing.Point(81, 432);
            this.btnLlistarVehicles.Name = "btnLlistarVehicles";
            this.btnLlistarVehicles.Size = new System.Drawing.Size(411, 41);
            this.btnLlistarVehicles.TabIndex = 10;
            this.btnLlistarVehicles.Text = "Llistar vehicles";
            this.btnLlistarVehicles.UseVisualStyleBackColor = false;
            this.btnLlistarVehicles.Click += new System.EventHandler(this.btnLlistarVehicles_Click);
            // 
            // btnLlistarTipus
            // 
            this.btnLlistarTipus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(77)))), ((int)(((byte)(135)))));
            this.btnLlistarTipus.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnLlistarTipus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLlistarTipus.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnLlistarTipus.Location = new System.Drawing.Point(568, 432);
            this.btnLlistarTipus.Name = "btnLlistarTipus";
            this.btnLlistarTipus.Size = new System.Drawing.Size(411, 41);
            this.btnLlistarTipus.TabIndex = 11;
            this.btnLlistarTipus.Text = "Consultar tipus de vehicles i tarfies";
            this.btnLlistarTipus.UseVisualStyleBackColor = false;
            this.btnLlistarTipus.Click += new System.EventHandler(this.btnLlistarTipus_Click);
            // 
            // btnModificarVehicles
            // 
            this.btnModificarVehicles.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(77)))), ((int)(((byte)(135)))));
            this.btnModificarVehicles.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnModificarVehicles.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModificarVehicles.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnModificarVehicles.Location = new System.Drawing.Point(81, 507);
            this.btnModificarVehicles.Name = "btnModificarVehicles";
            this.btnModificarVehicles.Size = new System.Drawing.Size(411, 41);
            this.btnModificarVehicles.TabIndex = 12;
            this.btnModificarVehicles.Text = "Afegir o modificar vehicles";
            this.btnModificarVehicles.UseVisualStyleBackColor = false;
            this.btnModificarVehicles.Click += new System.EventHandler(this.btnModificarVehicles_Click);
            // 
            // btnModificarTipus
            // 
            this.btnModificarTipus.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(56)))), ((int)(((byte)(77)))), ((int)(((byte)(135)))));
            this.btnModificarTipus.FlatStyle = System.Windows.Forms.FlatStyle.Popup;
            this.btnModificarTipus.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnModificarTipus.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnModificarTipus.Location = new System.Drawing.Point(568, 507);
            this.btnModificarTipus.Name = "btnModificarTipus";
            this.btnModificarTipus.Size = new System.Drawing.Size(411, 41);
            this.btnModificarTipus.TabIndex = 13;
            this.btnModificarTipus.Text = "Afegir o modificar tipus de vehicles i tarfies";
            this.btnModificarTipus.UseVisualStyleBackColor = false;
            this.btnModificarTipus.Click += new System.EventHandler(this.btnModificarTipus_Click);
            // 
            // lblTitolL2
            // 
            this.lblTitolL2.AutoSize = true;
            this.lblTitolL2.Font = new System.Drawing.Font("Ferro Rosso", 40F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitolL2.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.lblTitolL2.Location = new System.Drawing.Point(530, 178);
            this.lblTitolL2.Name = "lblTitolL2";
            this.lblTitolL2.Size = new System.Drawing.Size(251, 68);
            this.lblTitolL2.TabIndex = 14;
            this.lblTitolL2.Text = "Parking";
            // 
            // lblTitolL1
            // 
            this.lblTitolL1.AutoSize = true;
            this.lblTitolL1.Font = new System.Drawing.Font("Impact", 50F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitolL1.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.lblTitolL1.Location = new System.Drawing.Point(505, 85);
            this.lblTitolL1.Name = "lblTitolL1";
            this.lblTitolL1.Size = new System.Drawing.Size(306, 102);
            this.lblTitolL1.TabIndex = 15;
            this.lblTitolL1.Text = "Mariola";
            // 
            // lblInici
            // 
            this.lblInici.AutoSize = true;
            this.lblInici.BackColor = System.Drawing.Color.Transparent;
            this.lblInici.Font = new System.Drawing.Font("Microsoft Sans Serif", 25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInici.ForeColor = System.Drawing.SystemColors.InactiveBorder;
            this.lblInici.Location = new System.Drawing.Point(256, 319);
            this.lblInici.Name = "lblInici";
            this.lblInici.Size = new System.Drawing.Size(555, 48);
            this.lblInici.TabIndex = 16;
            this.lblInici.Text = "Benvingut, que vols fer avuí?";
            // 
            // imgLogo
            // 
            this.imgLogo.BackColor = System.Drawing.Color.Transparent;
            this.imgLogo.Image = global::ParkingVehicles.Properties.Resources.LogoParking;
            this.imgLogo.Location = new System.Drawing.Point(267, 53);
            this.imgLogo.Name = "imgLogo";
            this.imgLogo.Size = new System.Drawing.Size(224, 217);
            this.imgLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.imgLogo.TabIndex = 17;
            this.imgLogo.TabStop = false;
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(120F, 120F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(104)))), ((int)(((byte)(126)))), ((int)(((byte)(140)))));
            this.ClientSize = new System.Drawing.Size(1062, 673);
            this.Controls.Add(this.lblInici);
            this.Controls.Add(this.lblTitolL1);
            this.Controls.Add(this.lblTitolL2);
            this.Controls.Add(this.btnModificarTipus);
            this.Controls.Add(this.btnModificarVehicles);
            this.Controls.Add(this.btnLlistarTipus);
            this.Controls.Add(this.btnLlistarVehicles);
            this.Controls.Add(this.imgLogo);
            this.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormPrincipal";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Inici";
            ((System.ComponentModel.ISupportInitialize)(this.imgLogo)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.Button btnLlistarVehicles;
        private System.Windows.Forms.Button btnLlistarTipus;
        private System.Windows.Forms.Button btnModificarVehicles;
        private System.Windows.Forms.Button btnModificarTipus;
        private System.Windows.Forms.Label lblTitolL2;
        private System.Windows.Forms.Label lblTitolL1;
        private System.Windows.Forms.Label lblInici;
        private System.Windows.Forms.PictureBox imgLogo;
    }
}