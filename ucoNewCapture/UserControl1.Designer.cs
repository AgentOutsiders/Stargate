namespace ucoNewCapture
{
    partial class ucoCapture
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
            this.txtSomme = new System.Windows.Forms.TextBox();
            this.lblnumCapture = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblEspece = new System.Windows.Forms.Label();
            this.cboInformateur = new System.Windows.Forms.ComboBox();
            this.ptbEspece = new System.Windows.Forms.PictureBox();
            this.btnAnnul = new System.Windows.Forms.Button();
            this.btnValider = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.ptbEspece)).BeginInit();
            this.SuspendLayout();
            // 
            // txtSomme
            // 
            this.txtSomme.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSomme.Location = new System.Drawing.Point(92, 74);
            this.txtSomme.Name = "txtSomme";
            this.txtSomme.Size = new System.Drawing.Size(100, 26);
            this.txtSomme.TabIndex = 10;
            this.txtSomme.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.txtSomme_KeyPress);
            // 
            // lblnumCapture
            // 
            this.lblnumCapture.AutoSize = true;
            this.lblnumCapture.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblnumCapture.Location = new System.Drawing.Point(20, 77);
            this.lblnumCapture.Name = "lblnumCapture";
            this.lblnumCapture.Size = new System.Drawing.Size(74, 20);
            this.lblnumCapture.TabIndex = 9;
            this.lblnumCapture.Text = "Capturé :";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.Location = new System.Drawing.Point(20, 23);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(52, 20);
            this.lblDate.TabIndex = 8;
            this.lblDate.Text = "Date :";
            // 
            // dtpDate
            // 
            this.dtpDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDate.Location = new System.Drawing.Point(78, 18);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(252, 26);
            this.dtpDate.TabIndex = 7;
            // 
            // lblEspece
            // 
            this.lblEspece.AutoSize = true;
            this.lblEspece.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEspece.Location = new System.Drawing.Point(20, 123);
            this.lblEspece.Name = "lblEspece";
            this.lblEspece.Size = new System.Drawing.Size(71, 20);
            this.lblEspece.TabIndex = 12;
            this.lblEspece.Text = "Espece :";
            // 
            // cboInformateur
            // 
            this.cboInformateur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboInformateur.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboInformateur.FormattingEnabled = true;
            this.cboInformateur.Location = new System.Drawing.Point(97, 120);
            this.cboInformateur.Name = "cboInformateur";
            this.cboInformateur.Size = new System.Drawing.Size(178, 28);
            this.cboInformateur.TabIndex = 13;
            this.cboInformateur.SelectedIndexChanged += new System.EventHandler(this.cboInformateur_SelectedIndexChanged);
            // 
            // ptbEspece
            // 
            this.ptbEspece.Location = new System.Drawing.Point(50, 154);
            this.ptbEspece.Name = "ptbEspece";
            this.ptbEspece.Size = new System.Drawing.Size(260, 260);
            this.ptbEspece.TabIndex = 14;
            this.ptbEspece.TabStop = false;
            // 
            // btnAnnul
            // 
            this.btnAnnul.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnnul.Location = new System.Drawing.Point(78, 430);
            this.btnAnnul.Name = "btnAnnul";
            this.btnAnnul.Size = new System.Drawing.Size(78, 32);
            this.btnAnnul.TabIndex = 15;
            this.btnAnnul.Text = "Annuler";
            this.btnAnnul.UseVisualStyleBackColor = true;
            this.btnAnnul.Click += new System.EventHandler(this.btnAnnuler_Click);
            // 
            // btnValider
            // 
            this.btnValider.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnValider.Location = new System.Drawing.Point(162, 430);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(78, 32);
            this.btnValider.TabIndex = 16;
            this.btnValider.Text = "Valider";
            this.btnValider.UseVisualStyleBackColor = true;
            this.btnValider.Click += new System.EventHandler(this.btnValider_Click);
            // 
            // ucoCapture
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnValider);
            this.Controls.Add(this.btnAnnul);
            this.Controls.Add(this.ptbEspece);
            this.Controls.Add(this.cboInformateur);
            this.Controls.Add(this.lblEspece);
            this.Controls.Add(this.txtSomme);
            this.Controls.Add(this.lblnumCapture);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtpDate);
            this.Name = "ucoCapture";
            this.Size = new System.Drawing.Size(350, 475);
            this.Load += new System.EventHandler(this.ucoCapture_Load);
            ((System.ComponentModel.ISupportInitialize)(this.ptbEspece)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtSomme;
        private System.Windows.Forms.Label lblnumCapture;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblEspece;
        private System.Windows.Forms.ComboBox cboInformateur;
        private System.Windows.Forms.PictureBox ptbEspece;
        private System.Windows.Forms.Button btnAnnul;
        private System.Windows.Forms.Button btnValider;
    }
}
