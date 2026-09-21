namespace CarteMission
{
    partial class ucoCarteMission
    {
        /// <summary>
        /// Variable nécessaire au concepteur.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Nettoyage des ressources utilisées.
        /// </summary>
        /// <param name="disposing">true si les ressources managées doivent être supprimées ; sinon, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Code généré par le Concepteur de composants

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas 
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblMission = new System.Windows.Forms.Label();
            this.lblDateFin = new System.Windows.Forms.Label();
            this.lblDateDebut = new System.Windows.Forms.Label();
            this.lblChefMission = new System.Windows.Forms.Label();
            this.lblBudget = new System.Windows.Forms.Label();
            this.pboPlanet = new System.Windows.Forms.PictureBox();
            ((System.ComponentModel.ISupportInitialize)(this.pboPlanet)).BeginInit();
            this.SuspendLayout();
            // 
            // lblMission
            // 
            this.lblMission.AutoSize = true;
            this.lblMission.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblMission.Location = new System.Drawing.Point(100, 12);
            this.lblMission.Name = "lblMission";
            this.lblMission.Size = new System.Drawing.Size(64, 13);
            this.lblMission.TabIndex = 0;
            this.lblMission.Text = "NomMission";
            this.lblMission.Click += new System.EventHandler(this.ucoCarteMission_Click);
            // 
            // lblDateFin
            // 
            this.lblDateFin.AutoSize = true;
            this.lblDateFin.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDateFin.Location = new System.Drawing.Point(182, 203);
            this.lblDateFin.Name = "lblDateFin";
            this.lblDateFin.Size = new System.Drawing.Size(44, 13);
            this.lblDateFin.TabIndex = 1;
            this.lblDateFin.Text = "DateFin";
            this.lblDateFin.Click += new System.EventHandler(this.ucoCarteMission_Click);
            // 
            // lblDateDebut
            // 
            this.lblDateDebut.AutoSize = true;
            this.lblDateDebut.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblDateDebut.Location = new System.Drawing.Point(30, 203);
            this.lblDateDebut.Name = "lblDateDebut";
            this.lblDateDebut.Size = new System.Drawing.Size(59, 13);
            this.lblDateDebut.TabIndex = 2;
            this.lblDateDebut.Text = "DateDebut";
            this.lblDateDebut.Click += new System.EventHandler(this.ucoCarteMission_Click);
            // 
            // lblChefMission
            // 
            this.lblChefMission.AutoSize = true;
            this.lblChefMission.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblChefMission.Location = new System.Drawing.Point(30, 256);
            this.lblChefMission.Name = "lblChefMission";
            this.lblChefMission.Size = new System.Drawing.Size(64, 13);
            this.lblChefMission.TabIndex = 3;
            this.lblChefMission.Text = "ChefMission";
            this.lblChefMission.Click += new System.EventHandler(this.ucoCarteMission_Click);
            // 
            // lblBudget
            // 
            this.lblBudget.AutoSize = true;
            this.lblBudget.Cursor = System.Windows.Forms.Cursors.Hand;
            this.lblBudget.Location = new System.Drawing.Point(182, 256);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(41, 13);
            this.lblBudget.TabIndex = 4;
            this.lblBudget.Text = "Budget";
            this.lblBudget.Click += new System.EventHandler(this.ucoCarteMission_Click);
            // 
            // pboPlanet
            // 
            this.pboPlanet.Location = new System.Drawing.Point(52, 40);
            this.pboPlanet.Name = "pboPlanet";
            this.pboPlanet.Size = new System.Drawing.Size(162, 125);
            this.pboPlanet.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            this.pboPlanet.TabIndex = 5;
            this.pboPlanet.TabStop = false;
            // 
            // ucoCarteMission
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pboPlanet);
            this.Controls.Add(this.lblBudget);
            this.Controls.Add(this.lblChefMission);
            this.Controls.Add(this.lblDateDebut);
            this.Controls.Add(this.lblDateFin);
            this.Controls.Add(this.lblMission);
            this.Cursor = System.Windows.Forms.Cursors.Hand;
            this.Name = "ucoCarteMission";
            this.Size = new System.Drawing.Size(263, 309);
            this.Load += new System.EventHandler(this.ucoCarteMission_Load);
            this.Click += new System.EventHandler(this.ucoCarteMission_Click);
            ((System.ComponentModel.ISupportInitialize)(this.pboPlanet)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMission;
        private System.Windows.Forms.Label lblDateFin;
        private System.Windows.Forms.Label lblDateDebut;
        private System.Windows.Forms.Label lblChefMission;
        private System.Windows.Forms.Label lblBudget;
        private System.Windows.Forms.PictureBox pboPlanet;
    }
}
