namespace login
{
    partial class Form_identif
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

        #region Code généré par le Concepteur Windows Form

        /// <summary>
        /// Méthode requise pour la prise en charge du concepteur - ne modifiez pas
        /// le contenu de cette méthode avec l'éditeur de code.
        /// </summary>
        private void InitializeComponent()
        {
            this.gbx_identif = new System.Windows.Forms.GroupBox();
            this.btn_valid = new System.Windows.Forms.Button();
            this.tbx_mdp = new System.Windows.Forms.TextBox();
            this.tbx_login = new System.Windows.Forms.TextBox();
            this.lbl_mdp = new System.Windows.Forms.Label();
            this.lbl_login = new System.Windows.Forms.Label();
            this.gbx_identif.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbx_identif
            // 
            this.gbx_identif.Controls.Add(this.btn_valid);
            this.gbx_identif.Controls.Add(this.tbx_mdp);
            this.gbx_identif.Controls.Add(this.tbx_login);
            this.gbx_identif.Controls.Add(this.lbl_mdp);
            this.gbx_identif.Controls.Add(this.lbl_login);
            this.gbx_identif.Location = new System.Drawing.Point(14, 14);
            this.gbx_identif.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbx_identif.Name = "gbx_identif";
            this.gbx_identif.Padding = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.gbx_identif.Size = new System.Drawing.Size(469, 146);
            this.gbx_identif.TabIndex = 0;
            this.gbx_identif.TabStop = false;
            this.gbx_identif.Text = "Identifiez vous : ";
            // 
            // btn_valid
            // 
            this.btn_valid.Location = new System.Drawing.Point(374, 98);
            this.btn_valid.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.btn_valid.Name = "btn_valid";
            this.btn_valid.Size = new System.Drawing.Size(81, 36);
            this.btn_valid.TabIndex = 4;
            this.btn_valid.Text = "Valider ";
            this.btn_valid.UseVisualStyleBackColor = true;
            this.btn_valid.Click += new System.EventHandler(this.btn_valid_Click);
            // 
            // tbx_mdp
            // 
            this.tbx_mdp.Location = new System.Drawing.Point(43, 98);
            this.tbx_mdp.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbx_mdp.Name = "tbx_mdp";
            this.tbx_mdp.PasswordChar = '*';
            this.tbx_mdp.Size = new System.Drawing.Size(195, 20);
            this.tbx_mdp.TabIndex = 3;
            // 
            // tbx_login
            // 
            this.tbx_login.Location = new System.Drawing.Point(43, 55);
            this.tbx_login.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.tbx_login.Name = "tbx_login";
            this.tbx_login.Size = new System.Drawing.Size(125, 20);
            this.tbx_login.TabIndex = 2;
            // 
            // lbl_mdp
            // 
            this.lbl_mdp.AutoSize = true;
            this.lbl_mdp.Location = new System.Drawing.Point(41, 83);
            this.lbl_mdp.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_mdp.Name = "lbl_mdp";
            this.lbl_mdp.Size = new System.Drawing.Size(124, 15);
            this.lbl_mdp.TabIndex = 1;
            this.lbl_mdp.Text = "Saisir mot de passe : ";
            // 
            // lbl_login
            // 
            this.lbl_login.AutoSize = true;
            this.lbl_login.Location = new System.Drawing.Point(41, 40);
            this.lbl_login.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_login.Name = "lbl_login";
            this.lbl_login.Size = new System.Drawing.Size(74, 15);
            this.lbl_login.TabIndex = 0;
            this.lbl_login.Text = "Sasir login : ";
            // 
            // Form_identif
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(507, 172);
            this.Controls.Add(this.gbx_identif);
            this.Margin = new System.Windows.Forms.Padding(2, 2, 2, 2);
            this.Name = "Form_identif";
            this.Text = "Formulaire d\'identification ";
            this.gbx_identif.ResumeLayout(false);
            this.gbx_identif.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbx_identif;
        private System.Windows.Forms.TextBox tbx_mdp;
        private System.Windows.Forms.TextBox tbx_login;
        private System.Windows.Forms.Label lbl_mdp;
        private System.Windows.Forms.Label lbl_login;
        private System.Windows.Forms.Button btn_valid;
    }
}

