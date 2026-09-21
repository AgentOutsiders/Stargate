namespace PageTableauBord
{
    partial class ucoPageTableauBord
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
            this.flpMission = new System.Windows.Forms.FlowLayoutPanel();
            this.btnAjouterMission = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // flpMission
            // 
            this.flpMission.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpMission.Location = new System.Drawing.Point(0, 0);
            this.flpMission.Name = "flpMission";
            this.flpMission.Size = new System.Drawing.Size(498, 366);
            this.flpMission.TabIndex = 0;
            // 
            // btnAjouterMission
            // 
            this.btnAjouterMission.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Right)));
            this.btnAjouterMission.Location = new System.Drawing.Point(504, 305);
            this.btnAjouterMission.Name = "btnAjouterMission";
            this.btnAjouterMission.Size = new System.Drawing.Size(88, 58);
            this.btnAjouterMission.TabIndex = 0;
            this.btnAjouterMission.Text = "Ajouter une mission";
            this.btnAjouterMission.UseVisualStyleBackColor = true;
            this.btnAjouterMission.Click += new System.EventHandler(this.btnAjouterMission_Click);
            // 
            // ucoPageTableauBord
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnAjouterMission);
            this.Controls.Add(this.flpMission);
            this.Name = "ucoPageTableauBord";
            this.Size = new System.Drawing.Size(595, 366);
            this.Load += new System.EventHandler(this.ucoPageTableauBord_Load);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flpMission;
        private System.Windows.Forms.Button btnAjouterMission;
    }
}
