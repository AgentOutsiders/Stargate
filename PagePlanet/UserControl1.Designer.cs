namespace PagePlanet
{
    partial class ucoPagePlanet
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
            this.flpPlanet = new System.Windows.Forms.FlowLayoutPanel();
            this.chkNomPlanet = new System.Windows.Forms.CheckBox();
            this.chkGravit = new System.Windows.Forms.CheckBox();
            this.chkDatabaz = new System.Windows.Forms.CheckBox();
            this.chkTemp = new System.Windows.Forms.CheckBox();
            this.cmbNomPlanet = new System.Windows.Forms.ComboBox();
            this.cmbGravite = new System.Windows.Forms.ComboBox();
            this.cmbTemp = new System.Windows.Forms.ComboBox();
            this.cmdDatabaz = new System.Windows.Forms.ComboBox();
            this.chkMission = new System.Windows.Forms.CheckBox();
            this.cboMission = new System.Windows.Forms.ComboBox();
            this.cboEspece = new System.Windows.Forms.ComboBox();
            this.chkEspece = new System.Windows.Forms.CheckBox();
            this.chkAllie = new System.Windows.Forms.CheckBox();
            this.chkEnnemi = new System.Windows.Forms.CheckBox();
            this.pnlTrie = new System.Windows.Forms.Panel();
            this.cboAllie = new System.Windows.Forms.ComboBox();
            this.btnValidé = new System.Windows.Forms.Button();
            this.chkSansEspece = new System.Windows.Forms.CheckBox();
            this.pnlTrie.SuspendLayout();
            this.SuspendLayout();
            // 
            // flpPlanet
            // 
            this.flpPlanet.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flpPlanet.Location = new System.Drawing.Point(3, 286);
            this.flpPlanet.Name = "flpPlanet";
            this.flpPlanet.Size = new System.Drawing.Size(797, 436);
            this.flpPlanet.TabIndex = 0;
            // 
            // chkNomPlanet
            // 
            this.chkNomPlanet.AutoSize = true;
            this.chkNomPlanet.Location = new System.Drawing.Point(18, 35);
            this.chkNomPlanet.Name = "chkNomPlanet";
            this.chkNomPlanet.Size = new System.Drawing.Size(89, 17);
            this.chkNomPlanet.TabIndex = 1;
            this.chkNomPlanet.Text = "Nom planète:";
            this.chkNomPlanet.UseVisualStyleBackColor = true;
            this.chkNomPlanet.CheckedChanged += new System.EventHandler(this.chkNomPlanet_CheckedChanged);
            // 
            // chkGravit
            // 
            this.chkGravit.AutoSize = true;
            this.chkGravit.Location = new System.Drawing.Point(18, 73);
            this.chkGravit.Name = "chkGravit";
            this.chkGravit.Size = new System.Drawing.Size(63, 17);
            this.chkGravit.TabIndex = 2;
            this.chkGravit.Text = "Gravité:";
            this.chkGravit.UseVisualStyleBackColor = true;
            this.chkGravit.CheckedChanged += new System.EventHandler(this.chkGravit_CheckedChanged);
            // 
            // chkDatabaz
            // 
            this.chkDatabaz.AutoSize = true;
            this.chkDatabaz.Location = new System.Drawing.Point(276, 36);
            this.chkDatabaz.Name = "chkDatabaz";
            this.chkDatabaz.Size = new System.Drawing.Size(70, 17);
            this.chkDatabaz.TabIndex = 3;
            this.chkDatabaz.Text = "DataBaz:";
            this.chkDatabaz.UseVisualStyleBackColor = true;
            this.chkDatabaz.CheckedChanged += new System.EventHandler(this.chkDatabaz_CheckedChanged);
            // 
            // chkTemp
            // 
            this.chkTemp.AutoSize = true;
            this.chkTemp.Location = new System.Drawing.Point(18, 114);
            this.chkTemp.Name = "chkTemp";
            this.chkTemp.Size = new System.Drawing.Size(89, 17);
            this.chkTemp.TabIndex = 4;
            this.chkTemp.Text = "Température:";
            this.chkTemp.UseVisualStyleBackColor = true;
            this.chkTemp.CheckedChanged += new System.EventHandler(this.chkTemp_CheckedChanged);
            // 
            // cmbNomPlanet
            // 
            this.cmbNomPlanet.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbNomPlanet.FormattingEnabled = true;
            this.cmbNomPlanet.Location = new System.Drawing.Point(113, 33);
            this.cmbNomPlanet.Name = "cmbNomPlanet";
            this.cmbNomPlanet.Size = new System.Drawing.Size(121, 21);
            this.cmbNomPlanet.TabIndex = 5;
            // 
            // cmbGravite
            // 
            this.cmbGravite.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGravite.FormattingEnabled = true;
            this.cmbGravite.Location = new System.Drawing.Point(87, 71);
            this.cmbGravite.Name = "cmbGravite";
            this.cmbGravite.Size = new System.Drawing.Size(121, 21);
            this.cmbGravite.TabIndex = 6;
            // 
            // cmbTemp
            // 
            this.cmbTemp.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTemp.FormattingEnabled = true;
            this.cmbTemp.Location = new System.Drawing.Point(113, 112);
            this.cmbTemp.Name = "cmbTemp";
            this.cmbTemp.Size = new System.Drawing.Size(121, 21);
            this.cmbTemp.TabIndex = 7;
            // 
            // cmdDatabaz
            // 
            this.cmdDatabaz.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmdDatabaz.FormattingEnabled = true;
            this.cmdDatabaz.Location = new System.Drawing.Point(345, 33);
            this.cmdDatabaz.Name = "cmdDatabaz";
            this.cmdDatabaz.Size = new System.Drawing.Size(121, 21);
            this.cmdDatabaz.TabIndex = 8;
            // 
            // chkMission
            // 
            this.chkMission.AutoSize = true;
            this.chkMission.Location = new System.Drawing.Point(276, 61);
            this.chkMission.Name = "chkMission";
            this.chkMission.Size = new System.Drawing.Size(69, 17);
            this.chkMission.TabIndex = 9;
            this.chkMission.Text = "Missions:";
            this.chkMission.UseVisualStyleBackColor = true;
            this.chkMission.CheckedChanged += new System.EventHandler(this.chkMission_CheckedChanged);
            // 
            // cboMission
            // 
            this.cboMission.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboMission.FormattingEnabled = true;
            this.cboMission.Location = new System.Drawing.Point(351, 60);
            this.cboMission.Name = "cboMission";
            this.cboMission.Size = new System.Drawing.Size(121, 21);
            this.cboMission.TabIndex = 10;
            // 
            // cboEspece
            // 
            this.cboEspece.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboEspece.FormattingEnabled = true;
            this.cboEspece.Location = new System.Drawing.Point(351, 100);
            this.cboEspece.Name = "cboEspece";
            this.cboEspece.Size = new System.Drawing.Size(121, 21);
            this.cboEspece.TabIndex = 12;
            // 
            // chkEspece
            // 
            this.chkEspece.AutoSize = true;
            this.chkEspece.Location = new System.Drawing.Point(276, 101);
            this.chkEspece.Name = "chkEspece";
            this.chkEspece.Size = new System.Drawing.Size(65, 17);
            this.chkEspece.TabIndex = 11;
            this.chkEspece.Text = "Espèce:";
            this.chkEspece.UseVisualStyleBackColor = true;
            this.chkEspece.CheckedChanged += new System.EventHandler(this.chkEspece_CheckedChanged);
            // 
            // chkAllie
            // 
            this.chkAllie.AutoSize = true;
            this.chkAllie.Location = new System.Drawing.Point(360, 127);
            this.chkAllie.Name = "chkAllie";
            this.chkAllie.Size = new System.Drawing.Size(45, 17);
            this.chkAllie.TabIndex = 13;
            this.chkAllie.Text = "Allié";
            this.chkAllie.UseVisualStyleBackColor = true;
            this.chkAllie.CheckedChanged += new System.EventHandler(this.chkAllie_CheckedChanged);
            // 
            // chkEnnemi
            // 
            this.chkEnnemi.AutoSize = true;
            this.chkEnnemi.Location = new System.Drawing.Point(411, 127);
            this.chkEnnemi.Name = "chkEnnemi";
            this.chkEnnemi.Size = new System.Drawing.Size(61, 17);
            this.chkEnnemi.TabIndex = 15;
            this.chkEnnemi.Text = "Ennemi";
            this.chkEnnemi.UseVisualStyleBackColor = true;
            this.chkEnnemi.CheckedChanged += new System.EventHandler(this.chkEnnemi_CheckedChanged);
            // 
            // pnlTrie
            // 
            this.pnlTrie.Controls.Add(this.cboAllie);
            this.pnlTrie.Controls.Add(this.btnValidé);
            this.pnlTrie.Controls.Add(this.chkSansEspece);
            this.pnlTrie.Controls.Add(this.chkEnnemi);
            this.pnlTrie.Controls.Add(this.chkAllie);
            this.pnlTrie.Controls.Add(this.cboEspece);
            this.pnlTrie.Controls.Add(this.chkEspece);
            this.pnlTrie.Controls.Add(this.cboMission);
            this.pnlTrie.Controls.Add(this.chkMission);
            this.pnlTrie.Controls.Add(this.cmdDatabaz);
            this.pnlTrie.Controls.Add(this.cmbTemp);
            this.pnlTrie.Controls.Add(this.cmbGravite);
            this.pnlTrie.Controls.Add(this.cmbNomPlanet);
            this.pnlTrie.Controls.Add(this.chkTemp);
            this.pnlTrie.Controls.Add(this.chkDatabaz);
            this.pnlTrie.Controls.Add(this.chkGravit);
            this.pnlTrie.Controls.Add(this.chkNomPlanet);
            this.pnlTrie.Location = new System.Drawing.Point(82, 45);
            this.pnlTrie.Name = "pnlTrie";
            this.pnlTrie.Size = new System.Drawing.Size(606, 208);
            this.pnlTrie.TabIndex = 17;
            // 
            // cboAllie
            // 
            this.cboAllie.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboAllie.FormattingEnabled = true;
            this.cboAllie.Location = new System.Drawing.Point(478, 124);
            this.cboAllie.Name = "cboAllie";
            this.cboAllie.Size = new System.Drawing.Size(121, 21);
            this.cboAllie.TabIndex = 19;
            // 
            // btnValidé
            // 
            this.btnValidé.Location = new System.Drawing.Point(286, 175);
            this.btnValidé.Name = "btnValidé";
            this.btnValidé.Size = new System.Drawing.Size(75, 23);
            this.btnValidé.TabIndex = 18;
            this.btnValidé.Text = "Validé";
            this.btnValidé.UseVisualStyleBackColor = true;
            this.btnValidé.Click += new System.EventHandler(this.btnValidé_Click);
            // 
            // chkSansEspece
            // 
            this.chkSansEspece.AutoSize = true;
            this.chkSansEspece.Location = new System.Drawing.Point(490, 101);
            this.chkSansEspece.Name = "chkSansEspece";
            this.chkSansEspece.Size = new System.Drawing.Size(88, 17);
            this.chkSansEspece.TabIndex = 17;
            this.chkSansEspece.Text = "Sans espèce";
            this.chkSansEspece.UseVisualStyleBackColor = true;
            // 
            // ucoPagePlanet
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.pnlTrie);
            this.Controls.Add(this.flpPlanet);
            this.Name = "ucoPagePlanet";
            this.Size = new System.Drawing.Size(800, 450);
            this.Load += new System.EventHandler(this.UserControl1_Load);
            this.pnlTrie.ResumeLayout(false);
            this.pnlTrie.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.FlowLayoutPanel flpPlanet;
        private System.Windows.Forms.CheckBox chkNomPlanet;
        private System.Windows.Forms.CheckBox chkGravit;
        private System.Windows.Forms.CheckBox chkDatabaz;
        private System.Windows.Forms.CheckBox chkTemp;
        private System.Windows.Forms.ComboBox cmbNomPlanet;
        private System.Windows.Forms.ComboBox cmbGravite;
        private System.Windows.Forms.ComboBox cmbTemp;
        private System.Windows.Forms.ComboBox cmdDatabaz;
        private System.Windows.Forms.CheckBox chkMission;
        private System.Windows.Forms.ComboBox cboMission;
        private System.Windows.Forms.ComboBox cboEspece;
        private System.Windows.Forms.CheckBox chkEspece;
        private System.Windows.Forms.CheckBox chkAllie;
        private System.Windows.Forms.CheckBox chkEnnemi;
        private System.Windows.Forms.Panel pnlTrie;
        private System.Windows.Forms.CheckBox chkSansEspece;
        private System.Windows.Forms.Button btnValidé;
        private System.Windows.Forms.ComboBox cboAllie;
    }
}
