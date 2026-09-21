namespace ucoNewContact
{
    partial class IsDigit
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
            this.dtpDatePiker = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblSomme = new System.Windows.Forms.Label();
            this.lblApreciation = new System.Windows.Forms.Label();
            this.lblInformateur = new System.Windows.Forms.Label();
            this.rtbApreciation = new System.Windows.Forms.RichTextBox();
            this.txtSomme = new System.Windows.Forms.TextBox();
            this.cboInformateur = new System.Windows.Forms.ComboBox();
            this.btnAnnul = new System.Windows.Forms.Button();
            this.lblEuro = new System.Windows.Forms.Label();
            this.btnValider = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // dtpDatePiker
            // 
            this.dtpDatePiker.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpDatePiker.Location = new System.Drawing.Point(82, 21);
            this.dtpDatePiker.Name = "dtpDatePiker";
            this.dtpDatePiker.Size = new System.Drawing.Size(252, 26);
            this.dtpDatePiker.TabIndex = 0;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDate.Location = new System.Drawing.Point(24, 26);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(52, 20);
            this.lblDate.TabIndex = 1;
            this.lblDate.Text = "Date :";
            // 
            // lblSomme
            // 
            this.lblSomme.AutoSize = true;
            this.lblSomme.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSomme.Location = new System.Drawing.Point(24, 80);
            this.lblSomme.Name = "lblSomme";
            this.lblSomme.Size = new System.Drawing.Size(72, 20);
            this.lblSomme.TabIndex = 2;
            this.lblSomme.Text = "Somme :";
            // 
            // lblApreciation
            // 
            this.lblApreciation.AutoSize = true;
            this.lblApreciation.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblApreciation.Location = new System.Drawing.Point(24, 134);
            this.lblApreciation.Name = "lblApreciation";
            this.lblApreciation.Size = new System.Drawing.Size(97, 20);
            this.lblApreciation.TabIndex = 3;
            this.lblApreciation.Text = "Apréciation :";
            // 
            // lblInformateur
            // 
            this.lblInformateur.AutoSize = true;
            this.lblInformateur.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInformateur.Location = new System.Drawing.Point(24, 332);
            this.lblInformateur.Name = "lblInformateur";
            this.lblInformateur.Size = new System.Drawing.Size(104, 20);
            this.lblInformateur.TabIndex = 4;
            this.lblInformateur.Text = "Informateur : ";
            // 
            // rtbApreciation
            // 
            this.rtbApreciation.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.rtbApreciation.Location = new System.Drawing.Point(126, 134);
            this.rtbApreciation.Name = "rtbApreciation";
            this.rtbApreciation.Size = new System.Drawing.Size(208, 175);
            this.rtbApreciation.TabIndex = 5;
            this.rtbApreciation.Text = "";
            // 
            // txtSomme
            // 
            this.txtSomme.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtSomme.Location = new System.Drawing.Point(96, 77);
            this.txtSomme.Name = "txtSomme";
            this.txtSomme.Size = new System.Drawing.Size(100, 26);
            this.txtSomme.TabIndex = 6;
            this.txtSomme.TextChanged += new System.EventHandler(this.txtSomme_TextChanged);
            this.txtSomme.KeyPress += new System.Windows.Forms.KeyPressEventHandler(this.textBox1_KeyPress);
            // 
            // cboInformateur
            // 
            this.cboInformateur.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboInformateur.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboInformateur.FormattingEnabled = true;
            this.cboInformateur.Location = new System.Drawing.Point(126, 329);
            this.cboInformateur.Name = "cboInformateur";
            this.cboInformateur.Size = new System.Drawing.Size(178, 28);
            this.cboInformateur.TabIndex = 7;
            // 
            // btnAnnul
            // 
            this.btnAnnul.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnAnnul.Location = new System.Drawing.Point(78, 430);
            this.btnAnnul.Name = "btnAnnul";
            this.btnAnnul.Size = new System.Drawing.Size(78, 32);
            this.btnAnnul.TabIndex = 8;
            this.btnAnnul.Text = "Annuler";
            this.btnAnnul.UseVisualStyleBackColor = true;
            this.btnAnnul.Click += new System.EventHandler(this.btnAnnul_Click);
            // 
            // lblEuro
            // 
            this.lblEuro.AutoSize = true;
            this.lblEuro.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblEuro.Location = new System.Drawing.Point(199, 80);
            this.lblEuro.Name = "lblEuro";
            this.lblEuro.Size = new System.Drawing.Size(18, 20);
            this.lblEuro.TabIndex = 10;
            this.lblEuro.Text = "€";
            // 
            // btnValider
            // 
            this.btnValider.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnValider.Location = new System.Drawing.Point(162, 430);
            this.btnValider.Name = "btnValider";
            this.btnValider.Size = new System.Drawing.Size(78, 32);
            this.btnValider.TabIndex = 11;
            this.btnValider.Text = "Valider";
            this.btnValider.UseVisualStyleBackColor = true;
            this.btnValider.Click += new System.EventHandler(this.btnValider_Click);
            // 
            // ucoContact
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.btnValider);
            this.Controls.Add(this.lblEuro);
            this.Controls.Add(this.btnAnnul);
            this.Controls.Add(this.cboInformateur);
            this.Controls.Add(this.txtSomme);
            this.Controls.Add(this.rtbApreciation);
            this.Controls.Add(this.lblInformateur);
            this.Controls.Add(this.lblApreciation);
            this.Controls.Add(this.lblSomme);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtpDatePiker);
            this.Name = "ucoContact";
            this.Size = new System.Drawing.Size(350, 475);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DateTimePicker dtpDatePiker;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblSomme;
        private System.Windows.Forms.Label lblApreciation;
        private System.Windows.Forms.Label lblInformateur;
        private System.Windows.Forms.RichTextBox rtbApreciation;
        private System.Windows.Forms.TextBox txtSomme;
        private System.Windows.Forms.ComboBox cboInformateur;
        private System.Windows.Forms.Button btnAnnul;
        private System.Windows.Forms.Label lblEuro;
        private System.Windows.Forms.Button btnValider;
    }
}