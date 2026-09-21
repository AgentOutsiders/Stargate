namespace CarteAlien
{
    partial class ucoCarteAlien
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
            this.pboAlien = new System.Windows.Forms.PictureBox();
            this.lblNom = new System.Windows.Forms.Label();
            this.lblCouleur = new System.Windows.Forms.Label();
            this.lblContact_Arme = new System.Windows.Forms.Label();
            this.lblDegre = new System.Windows.Forms.Label();
            this.lblInstrument = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.pboAlien)).BeginInit();
            this.SuspendLayout();
            // 
            // pboAlien
            // 
            this.pboAlien.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.pboAlien.Location = new System.Drawing.Point(10, 24);
            this.pboAlien.Name = "pboAlien";
            this.pboAlien.Size = new System.Drawing.Size(252, 162);
            this.pboAlien.SizeMode = System.Windows.Forms.PictureBoxSizeMode.CenterImage;
            this.pboAlien.TabIndex = 0;
            this.pboAlien.TabStop = false;
            // 
            // lblNom
            // 
            this.lblNom.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.lblNom.AutoSize = true;
            this.lblNom.Location = new System.Drawing.Point(104, 205);
            this.lblNom.Name = "lblNom";
            this.lblNom.Size = new System.Drawing.Size(55, 13);
            this.lblNom.TabIndex = 1;
            this.lblNom.Text = "Nom Alien";
            this.lblNom.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblCouleur
            // 
            this.lblCouleur.AutoSize = true;
            this.lblCouleur.Location = new System.Drawing.Point(7, 226);
            this.lblCouleur.Name = "lblCouleur";
            this.lblCouleur.Size = new System.Drawing.Size(52, 13);
            this.lblCouleur.TabIndex = 2;
            this.lblCouleur.Text = "Couleur : ";
            // 
            // lblContact_Arme
            // 
            this.lblContact_Arme.AutoSize = true;
            this.lblContact_Arme.Location = new System.Drawing.Point(7, 249);
            this.lblContact_Arme.Name = "lblContact_Arme";
            this.lblContact_Arme.Size = new System.Drawing.Size(36, 13);
            this.lblContact_Arme.TabIndex = 3;
            this.lblContact_Arme.Text = "Degre";
            // 
            // lblDegre
            // 
            this.lblDegre.AutoSize = true;
            this.lblDegre.Location = new System.Drawing.Point(7, 271);
            this.lblDegre.Name = "lblDegre";
            this.lblDegre.Size = new System.Drawing.Size(34, 13);
            this.lblDegre.TabIndex = 4;
            this.lblDegre.Text = "Taux ";
            // 
            // lblInstrument
            // 
            this.lblInstrument.AutoSize = true;
            this.lblInstrument.Location = new System.Drawing.Point(7, 293);
            this.lblInstrument.Name = "lblInstrument";
            this.lblInstrument.Size = new System.Drawing.Size(126, 13);
            this.lblInstrument.TabIndex = 5;
            this.lblInstrument.Text = "Instrument vide si enemie";
            // 
            // ucoCarteAlien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.AppWorkspace;
            this.Controls.Add(this.lblInstrument);
            this.Controls.Add(this.lblDegre);
            this.Controls.Add(this.lblContact_Arme);
            this.Controls.Add(this.lblCouleur);
            this.Controls.Add(this.lblNom);
            this.Controls.Add(this.pboAlien);
            this.Name = "ucoCarteAlien";
            this.Size = new System.Drawing.Size(274, 385);
            ((System.ComponentModel.ISupportInitialize)(this.pboAlien)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox pboAlien;
        private System.Windows.Forms.Label lblNom;
        private System.Windows.Forms.Label lblCouleur;
        private System.Windows.Forms.Label lblContact_Arme;
        private System.Windows.Forms.Label lblDegre;
        private System.Windows.Forms.Label lblInstrument;
    }
}
