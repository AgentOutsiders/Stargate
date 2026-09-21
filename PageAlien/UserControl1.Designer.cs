namespace PageAlien
{
    partial class ucoPageAlien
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
            this.flpAlien = new System.Windows.Forms.FlowLayoutPanel();
            this.chkAllie = new System.Windows.Forms.CheckBox();
            this.chkEnemi = new System.Windows.Forms.CheckBox();
            this.SuspendLayout();
            // 
            // flpAlien
            // 
            this.flpAlien.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpAlien.AutoScroll = true;
            this.flpAlien.Location = new System.Drawing.Point(0, 134);
            this.flpAlien.Name = "flpAlien";
            this.flpAlien.Size = new System.Drawing.Size(800, 316);
            this.flpAlien.TabIndex = 0;
            // 
            // chkAllie
            // 
            this.chkAllie.AutoSize = true;
            this.chkAllie.Checked = true;
            this.chkAllie.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAllie.Location = new System.Drawing.Point(22, 23);
            this.chkAllie.Name = "chkAllie";
            this.chkAllie.Size = new System.Drawing.Size(45, 17);
            this.chkAllie.TabIndex = 1;
            this.chkAllie.Text = "Allié";
            this.chkAllie.UseVisualStyleBackColor = true;
            this.chkAllie.CheckedChanged += new System.EventHandler(this.chkAllie_CheckedChanged);
            // 
            // chkEnemi
            // 
            this.chkEnemi.AutoSize = true;
            this.chkEnemi.Checked = true;
            this.chkEnemi.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkEnemi.Location = new System.Drawing.Point(22, 62);
            this.chkEnemi.Name = "chkEnemi";
            this.chkEnemi.Size = new System.Drawing.Size(55, 17);
            this.chkEnemi.TabIndex = 2;
            this.chkEnemi.Text = "Enemi";
            this.chkEnemi.UseVisualStyleBackColor = true;
            this.chkEnemi.CheckedChanged += new System.EventHandler(this.chkEnemi_CheckedChanged);
            // 
            // ucoPageAlien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.Controls.Add(this.chkEnemi);
            this.Controls.Add(this.chkAllie);
            this.Controls.Add(this.flpAlien);
            this.Name = "ucoPageAlien";
            this.Size = new System.Drawing.Size(800, 450);
            this.Load += new System.EventHandler(this.ucoPageAlien_Load);
            this.Resize += new System.EventHandler(this.ucoPageAlien_Resize);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flpAlien;
        private System.Windows.Forms.CheckBox chkAllie;
        private System.Windows.Forms.CheckBox chkEnemi;
    }
}
