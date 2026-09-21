namespace CartePlanet
{
    partial class ucoCartePlanet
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
            this.pboImage = new System.Windows.Forms.PictureBox();
            this.lblNom = new System.Windows.Forms.Label();
            this.lblGravite = new System.Windows.Forms.Label();
            this.lblTemp = new System.Windows.Forms.Label();
            this.lblDatabaz = new System.Windows.Forms.Label();
            this.flpRace = new System.Windows.Forms.FlowLayoutPanel();
            this.flpMission = new System.Windows.Forms.FlowLayoutPanel();
            this.lblRace = new System.Windows.Forms.Label();
            this.lblMission = new System.Windows.Forms.Label();
            this.lblImage = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pboImage)).BeginInit();
            this.SuspendLayout();
            // 
            // pboImage
            // 
            this.pboImage.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pboImage.Location = new System.Drawing.Point(10, 10);
            this.pboImage.Name = "pboImage";
            this.pboImage.Size = new System.Drawing.Size(300, 300);
            this.pboImage.TabIndex = 0;
            this.pboImage.TabStop = false;
            this.pboImage.Click += new System.EventHandler(this.pboImage_Click);
            // 
            // lblNom
            // 
            this.lblNom.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(20, 340);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(74, 13);
            this.lblNom.TabIndex = 1;
            this.lblNom.Text = "nom de planet";
            // 
            // lblGravite
            // 
            this.lblGravite.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblGravite.AutoSize = true;
            this.lblGravite.Location = new System.Drawing.Point(20, 380);
            this.lblGravite.Name = "lblGravite";
            this.lblGravite.Size = new System.Drawing.Size(97, 13);
            this.lblGravite.TabIndex = 2;
            this.lblGravite.Text = "gravité de la planet";
            // 
            // lblTemp
            // 
            this.lblTemp.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblTemp.AutoSize = true;
            this.lblTemp.Location = new System.Drawing.Point(20, 420);
            this.lblTemp.Name = "lblTemp";
            this.lblTemp.Size = new System.Drawing.Size(121, 13);
            this.lblTemp.TabIndex = 3;
            this.lblTemp.Text = "température de la planet";
            // 
            // lblDatabaz
            // 
            this.lblDatabaz.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblDatabaz.AutoSize = true;
            this.lblDatabaz.Location = new System.Drawing.Point(20, 460);
            this.lblDatabaz.Name = "lblDatabaz";
            this.lblDatabaz.Size = new System.Drawing.Size(167, 13);
            this.lblDatabaz.TabIndex = 4;
            this.lblDatabaz.Text = "Planet avec ou non de la databaz";
            // 
            // flpRace
            // 
            this.flpRace.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpRace.Location = new System.Drawing.Point(3, 515);
            this.flpRace.Name = "flpRace";
            this.flpRace.Size = new System.Drawing.Size(307, 100);
            this.flpRace.TabIndex = 5;
            // 
            // flpMission
            // 
            this.flpMission.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpMission.Location = new System.Drawing.Point(3, 640);
            this.flpMission.Name = "flpMission";
            this.flpMission.Size = new System.Drawing.Size(307, 100);
            this.flpMission.TabIndex = 6;
            // 
            // lblRace
            // 
            this.lblRace.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblRace.AutoSize = true;
            this.lblRace.Location = new System.Drawing.Point(20, 500);
            this.lblRace.Name = "lblRace";
            this.lblRace.Size = new System.Drawing.Size(103, 13);
            this.lblRace.TabIndex = 7;
            this.lblRace.Text = "Les Race présente :";
            // 
            // lblMission
            // 
            this.lblMission.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblMission.AutoSize = true;
            this.lblMission.Location = new System.Drawing.Point(20, 625);
            this.lblMission.Name = "lblMission";
            this.lblMission.Size = new System.Drawing.Size(106, 13);
            this.lblMission.TabIndex = 8;
            this.lblMission.Text = "Mission de la planet :";
            // 
            // lblImage
            // 
            this.lblImage.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left)));
            this.lblImage.AutoSize = true;
            this.lblImage.Location = new System.Drawing.Point(90, 313);
            this.lblImage.Name = "lblImage";
            this.lblImage.Size = new System.Drawing.Size(126, 13);
            this.lblImage.TabIndex = 9;
            this.lblImage.Text = "Aucune Image disponible";
            // 
            // ucoCartePlanet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.lblImage);
            this.Controls.Add(this.lblMission);
            this.Controls.Add(this.lblRace);
            this.Controls.Add(this.flpMission);
            this.Controls.Add(this.flpRace);
            this.Controls.Add(this.lblDatabaz);
            this.Controls.Add(this.lblTemp);
            this.Controls.Add(this.lblGravite);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.pboImage);
            this.Name = "ucoCartePlanet";
            this.Size = new System.Drawing.Size(320, 750);
            this.Load += new System.EventHandler(this.CartePlanet_Load);
            ((System.ComponentModel.ISupportInitialize)(this.pboImage)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pboImage;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label lblGravite;
        private System.Windows.Forms.Label lblTemp;
        private System.Windows.Forms.Label lblDatabaz;
        private System.Windows.Forms.FlowLayoutPanel flpRace;
        private System.Windows.Forms.FlowLayoutPanel flpMission;
        private System.Windows.Forms.Label lblRace;
        private System.Windows.Forms.Label lblMission;
        private System.Windows.Forms.Label lblImage;
    }
}
