namespace VisualMission
{
    partial class formMission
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(formMission));
            this.lblMissionDepart = new System.Windows.Forms.Label();
            this.lblMissionFin = new System.Windows.Forms.Label();
            this.lblBudget = new System.Windows.Forms.Label();
            this.lblSolde = new System.Windows.Forms.Label();
            this.pictureBox1 = new System.Windows.Forms.PictureBox();
            this.lblNomMission = new System.Windows.Forms.Label();
            this.grpModeEdition = new System.Windows.Forms.GroupBox();
            this.btnCapture = new System.Windows.Forms.Button();
            this.btnNewDepence = new System.Windows.Forms.Button();
            this.btnNewContact = new System.Windows.Forms.Button();
            this.grpResultEdition = new System.Windows.Forms.GroupBox();
            this.grpFeuilledeRoute = new System.Windows.Forms.GroupBox();
            this.rtbFeuilledeRoute = new System.Windows.Forms.RichTextBox();
            this.flpMembreEquipe = new System.Windows.Forms.FlowLayoutPanel();
            this.lblMembreEquipe = new System.Windows.Forms.Label();
            this.grpObjectif = new System.Windows.Forms.GroupBox();
            this.lblObjectifs = new System.Windows.Forms.Label();
            this.btnJournal = new System.Windows.Forms.Button();
            this.lblPictureError = new System.Windows.Forms.Label();
            this.btnEvent = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).BeginInit();
            this.grpModeEdition.SuspendLayout();
            this.grpFeuilledeRoute.SuspendLayout();
            this.grpObjectif.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblMissionDepart
            // 
            this.lblMissionDepart.AutoSize = true;
            this.lblMissionDepart.Location = new System.Drawing.Point(26, 187);
            this.lblMissionDepart.Name = "lblMissionDepart";
            this.lblMissionDepart.Size = new System.Drawing.Size(118, 13);
            this.lblMissionDepart.TabIndex = 0;
            this.lblMissionDepart.Text = "Date de départ: ../../....";
            this.lblMissionDepart.Click += new System.EventHandler(this.lblMissionDepart_Click);
            // 
            // lblMissionFin
            // 
            this.lblMissionFin.AutoSize = true;
            this.lblMissionFin.Location = new System.Drawing.Point(26, 223);
            this.lblMissionFin.Name = "lblMissionFin";
            this.lblMissionFin.Size = new System.Drawing.Size(154, 13);
            this.lblMissionFin.TabIndex = 1;
            this.lblMissionFin.Text = "Date de retour prévue:  ../../....";
            // 
            // lblBudget
            // 
            this.lblBudget.AutoSize = true;
            this.lblBudget.Location = new System.Drawing.Point(194, 187);
            this.lblBudget.Name = "lblBudget";
            this.lblBudget.Size = new System.Drawing.Size(68, 13);
            this.lblBudget.TabIndex = 2;
            this.lblBudget.Text = "Budget: .... €";
            this.lblBudget.Click += new System.EventHandler(this.lblBudget_Click);
            // 
            // lblSolde
            // 
            this.lblSolde.AutoSize = true;
            this.lblSolde.Location = new System.Drawing.Point(194, 223);
            this.lblSolde.Name = "lblSolde";
            this.lblSolde.Size = new System.Drawing.Size(142, 13);
            this.lblSolde.TabIndex = 3;
            this.lblSolde.Text = "Solde après dépenses:  .... €";
            // 
            // pictureBox1
            // 
            this.pictureBox1.Location = new System.Drawing.Point(33, 12);
            this.pictureBox1.Name = "pictureBox1";
            this.pictureBox1.Size = new System.Drawing.Size(150, 150);
            this.pictureBox1.TabIndex = 4;
            this.pictureBox1.TabStop = false;
            // 
            // lblNomMission
            // 
            this.lblNomMission.AutoSize = true;
            this.lblNomMission.Location = new System.Drawing.Point(194, 75);
            this.lblNomMission.Name = "lblNomMission";
            this.lblNomMission.Size = new System.Drawing.Size(101, 13);
            this.lblNomMission.TabIndex = 5;
            this.lblNomMission.Text = "Nom Mission + Num";
            // 
            // grpModeEdition
            // 
            this.grpModeEdition.Controls.Add(this.btnEvent);
            this.grpModeEdition.Controls.Add(this.btnCapture);
            this.grpModeEdition.Controls.Add(this.btnNewDepence);
            this.grpModeEdition.Controls.Add(this.btnNewContact);
            this.grpModeEdition.Location = new System.Drawing.Point(623, 25);
            this.grpModeEdition.Name = "grpModeEdition";
            this.grpModeEdition.Size = new System.Drawing.Size(350, 116);
            this.grpModeEdition.TabIndex = 6;
            this.grpModeEdition.TabStop = false;
            this.grpModeEdition.Text = "Mode édition";
            // 
            // btnCapture
            // 
            this.btnCapture.Location = new System.Drawing.Point(178, 19);
            this.btnCapture.Name = "btnCapture";
            this.btnCapture.Size = new System.Drawing.Size(75, 75);
            this.btnCapture.TabIndex = 3;
            this.btnCapture.Text = "Nouuvel capture";
            this.btnCapture.UseVisualStyleBackColor = true;
            this.btnCapture.Click += new System.EventHandler(this.btnCapture_Click);
            // 
            // btnNewDepence
            // 
            this.btnNewDepence.Location = new System.Drawing.Point(97, 19);
            this.btnNewDepence.Name = "btnNewDepence";
            this.btnNewDepence.Size = new System.Drawing.Size(75, 75);
            this.btnNewDepence.TabIndex = 1;
            this.btnNewDepence.Text = "Dépence";
            this.btnNewDepence.UseVisualStyleBackColor = true;
            this.btnNewDepence.Click += new System.EventHandler(this.btnNewDepence_Click);
            // 
            // btnNewContact
            // 
            this.btnNewContact.Location = new System.Drawing.Point(16, 19);
            this.btnNewContact.Name = "btnNewContact";
            this.btnNewContact.Size = new System.Drawing.Size(75, 75);
            this.btnNewContact.TabIndex = 0;
            this.btnNewContact.Text = "Nouveau contact";
            this.btnNewContact.UseVisualStyleBackColor = true;
            this.btnNewContact.Click += new System.EventHandler(this.btnNewContact_Click);
            // 
            // grpResultEdition
            // 
            this.grpResultEdition.Location = new System.Drawing.Point(623, 147);
            this.grpResultEdition.Name = "grpResultEdition";
            this.grpResultEdition.Size = new System.Drawing.Size(350, 517);
            this.grpResultEdition.TabIndex = 7;
            this.grpResultEdition.TabStop = false;
            this.grpResultEdition.Text = "Résultat édtion";
            // 
            // grpFeuilledeRoute
            // 
            this.grpFeuilledeRoute.Controls.Add(this.rtbFeuilledeRoute);
            this.grpFeuilledeRoute.Location = new System.Drawing.Point(33, 269);
            this.grpFeuilledeRoute.Name = "grpFeuilledeRoute";
            this.grpFeuilledeRoute.Size = new System.Drawing.Size(336, 125);
            this.grpFeuilledeRoute.TabIndex = 8;
            this.grpFeuilledeRoute.TabStop = false;
            this.grpFeuilledeRoute.Text = "Feuille de route";
            // 
            // rtbFeuilledeRoute
            // 
            this.rtbFeuilledeRoute.Location = new System.Drawing.Point(19, 27);
            this.rtbFeuilledeRoute.Name = "rtbFeuilledeRoute";
            this.rtbFeuilledeRoute.ReadOnly = true;
            this.rtbFeuilledeRoute.Size = new System.Drawing.Size(300, 85);
            this.rtbFeuilledeRoute.TabIndex = 0;
            this.rtbFeuilledeRoute.Text = resources.GetString("rtbFeuilledeRoute.Text");
            // 
            // flpMembreEquipe
            // 
            this.flpMembreEquipe.AutoScroll = true;
            this.flpMembreEquipe.Location = new System.Drawing.Point(33, 417);
            this.flpMembreEquipe.Name = "flpMembreEquipe";
            this.flpMembreEquipe.Size = new System.Drawing.Size(335, 117);
            this.flpMembreEquipe.TabIndex = 9;
            // 
            // lblMembreEquipe
            // 
            this.lblMembreEquipe.AutoSize = true;
            this.lblMembreEquipe.Location = new System.Drawing.Point(30, 401);
            this.lblMembreEquipe.Name = "lblMembreEquipe";
            this.lblMembreEquipe.Size = new System.Drawing.Size(105, 13);
            this.lblMembreEquipe.TabIndex = 10;
            this.lblMembreEquipe.Text = "Membre de l\'équipe :";
            // 
            // grpObjectif
            // 
            this.grpObjectif.Controls.Add(this.lblObjectifs);
            this.grpObjectif.Location = new System.Drawing.Point(29, 540);
            this.grpObjectif.Name = "grpObjectif";
            this.grpObjectif.Size = new System.Drawing.Size(338, 124);
            this.grpObjectif.TabIndex = 11;
            this.grpObjectif.TabStop = false;
            this.grpObjectif.Text = "Objectifs :";
            // 
            // lblObjectifs
            // 
            this.lblObjectifs.AutoSize = true;
            this.lblObjectifs.Location = new System.Drawing.Point(6, 25);
            this.lblObjectifs.Name = "lblObjectifs";
            this.lblObjectifs.Size = new System.Drawing.Size(35, 13);
            this.lblObjectifs.TabIndex = 0;
            this.lblObjectifs.Text = "label1";
            // 
            // btnJournal
            // 
            this.btnJournal.Location = new System.Drawing.Point(398, 617);
            this.btnJournal.Name = "btnJournal";
            this.btnJournal.Size = new System.Drawing.Size(186, 47);
            this.btnJournal.TabIndex = 12;
            this.btnJournal.Text = "Acceder au journal";
            this.btnJournal.UseVisualStyleBackColor = true;
            this.btnJournal.Click += new System.EventHandler(this.btnJournal_Click);
            // 
            // lblPictureError
            // 
            this.lblPictureError.AutoSize = true;
            this.lblPictureError.Location = new System.Drawing.Point(49, 76);
            this.lblPictureError.Name = "lblPictureError";
            this.lblPictureError.Size = new System.Drawing.Size(120, 13);
            this.lblPictureError.TabIndex = 13;
            this.lblPictureError.Text = "Pas d\'image dispognible";
            // 
            // btnEvent
            // 
            this.btnEvent.Location = new System.Drawing.Point(259, 20);
            this.btnEvent.Name = "btnEvent";
            this.btnEvent.Size = new System.Drawing.Size(75, 75);
            this.btnEvent.TabIndex = 4;
            this.btnEvent.Text = "Nouvel évènement";
            this.btnEvent.UseVisualStyleBackColor = true;
            this.btnEvent.Click += new System.EventHandler(this.btnEvent_Click);
            // 
            // formMission
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1176, 676);
            this.Controls.Add(this.lblPictureError);
            this.Controls.Add(this.btnJournal);
            this.Controls.Add(this.grpObjectif);
            this.Controls.Add(this.lblMembreEquipe);
            this.Controls.Add(this.flpMembreEquipe);
            this.Controls.Add(this.grpFeuilledeRoute);
            this.Controls.Add(this.grpResultEdition);
            this.Controls.Add(this.grpModeEdition);
            this.Controls.Add(this.lblNomMission);
            this.Controls.Add(this.pictureBox1);
            this.Controls.Add(this.lblSolde);
            this.Controls.Add(this.lblBudget);
            this.Controls.Add(this.lblMissionFin);
            this.Controls.Add(this.lblMissionDepart);
            this.Name = "formMission";
            this.Text = "Fiche Mission";
            this.Load += new System.EventHandler(this.formMission_Load_1);
            ((System.ComponentModel.ISupportInitialize)(this.pictureBox1)).EndInit();
            this.grpModeEdition.ResumeLayout(false);
            this.grpFeuilledeRoute.ResumeLayout(false);
            this.grpObjectif.ResumeLayout(false);
            this.grpObjectif.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblMissionDepart;
        private System.Windows.Forms.Label lblMissionFin;
        private System.Windows.Forms.Label lblBudget;
        private System.Windows.Forms.Label lblSolde;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Label lblNomMission;
        private System.Windows.Forms.GroupBox grpModeEdition;
        private System.Windows.Forms.Button btnNewDepence;
        private System.Windows.Forms.Button btnNewContact;
        private System.Windows.Forms.Button btnCapture;
        private System.Windows.Forms.GroupBox grpResultEdition;
        private System.Windows.Forms.GroupBox grpFeuilledeRoute;
        private System.Windows.Forms.RichTextBox rtbFeuilledeRoute;
        private System.Windows.Forms.FlowLayoutPanel flpMembreEquipe;
        private System.Windows.Forms.Label lblMembreEquipe;
        private System.Windows.Forms.GroupBox grpObjectif;
        private System.Windows.Forms.Label lblObjectifs;
        private System.Windows.Forms.Button btnJournal;
        private System.Windows.Forms.Label lblPictureError;
        private System.Windows.Forms.Button btnEvent;
    }
}

