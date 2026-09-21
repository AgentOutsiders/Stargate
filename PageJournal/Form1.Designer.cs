namespace PageJournal
{
    partial class form_Journal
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
            this.gbx_evennements_journal = new System.Windows.Forms.GroupBox();
            this.lbl_recap_notes = new System.Windows.Forms.Label();
            this.btn_apres = new System.Windows.Forms.Button();
            this.btn_dernier = new System.Windows.Forms.Button();
            this.btn_avant = new System.Windows.Forms.Button();
            this.btn_premier = new System.Windows.Forms.Button();
            this.gbx_informateurs = new System.Windows.Forms.GroupBox();
            this.dgv_inf = new System.Windows.Forms.DataGridView();
            this.gbx_depenses = new System.Windows.Forms.GroupBox();
            this.dgv_dep = new System.Windows.Forms.DataGridView();
            this.btn_pdf = new System.Windows.Forms.Button();
            this.btn_retour_maj_mission = new System.Windows.Forms.Button();
            this.lbl_depenses_eff = new System.Windows.Forms.Label();
            this.lbl_somme_verses = new System.Windows.Forms.Label();
            this.gbx_bilan_capt = new System.Windows.Forms.GroupBox();
            this.dgv_bilan_captures = new System.Windows.Forms.DataGridView();
            this.gbx_evennements_journal.SuspendLayout();
            this.gbx_informateurs.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_inf)).BeginInit();
            this.gbx_depenses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dep)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_bilan_captures)).BeginInit();
            this.SuspendLayout();
            // 
            // gbx_evennements_journal
            // 
            this.gbx_evennements_journal.Controls.Add(this.lbl_recap_notes);
            this.gbx_evennements_journal.Controls.Add(this.btn_apres);
            this.gbx_evennements_journal.Controls.Add(this.btn_dernier);
            this.gbx_evennements_journal.Controls.Add(this.btn_avant);
            this.gbx_evennements_journal.Controls.Add(this.btn_premier);
            this.gbx_evennements_journal.Location = new System.Drawing.Point(8, 15);
            this.gbx_evennements_journal.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_evennements_journal.Name = "gbx_evennements_journal";
            this.gbx_evennements_journal.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_evennements_journal.Size = new System.Drawing.Size(509, 113);
            this.gbx_evennements_journal.TabIndex = 0;
            this.gbx_evennements_journal.TabStop = false;
            this.gbx_evennements_journal.Text = "Evénnement du journal ";
            // 
            // lbl_recap_notes
            // 
            this.lbl_recap_notes.AutoSize = true;
            this.lbl_recap_notes.Location = new System.Drawing.Point(20, 25);
            this.lbl_recap_notes.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_recap_notes.Name = "lbl_recap_notes";
            this.lbl_recap_notes.Size = new System.Drawing.Size(0, 13);
            this.lbl_recap_notes.TabIndex = 12;
            // 
            // btn_apres
            // 
            this.btn_apres.Location = new System.Drawing.Point(371, 76);
            this.btn_apres.Margin = new System.Windows.Forms.Padding(2);
            this.btn_apres.Name = "btn_apres";
            this.btn_apres.Size = new System.Drawing.Size(42, 33);
            this.btn_apres.TabIndex = 11;
            this.btn_apres.Text = "<";
            this.btn_apres.UseVisualStyleBackColor = true;
            this.btn_apres.Click += new System.EventHandler(this.btn_apres_Click);
            // 
            // btn_dernier
            // 
            this.btn_dernier.Location = new System.Drawing.Point(325, 76);
            this.btn_dernier.Margin = new System.Windows.Forms.Padding(2);
            this.btn_dernier.Name = "btn_dernier";
            this.btn_dernier.Size = new System.Drawing.Size(42, 33);
            this.btn_dernier.TabIndex = 10;
            this.btn_dernier.Text = "<<";
            this.btn_dernier.UseVisualStyleBackColor = true;
            this.btn_dernier.Click += new System.EventHandler(this.btn_dernier_Click);
            // 
            // btn_avant
            // 
            this.btn_avant.Location = new System.Drawing.Point(417, 76);
            this.btn_avant.Margin = new System.Windows.Forms.Padding(2);
            this.btn_avant.Name = "btn_avant";
            this.btn_avant.Size = new System.Drawing.Size(42, 33);
            this.btn_avant.TabIndex = 9;
            this.btn_avant.Text = ">";
            this.btn_avant.UseVisualStyleBackColor = true;
            this.btn_avant.Click += new System.EventHandler(this.btn_avant_Click);
            // 
            // btn_premier
            // 
            this.btn_premier.Location = new System.Drawing.Point(463, 76);
            this.btn_premier.Margin = new System.Windows.Forms.Padding(2);
            this.btn_premier.Name = "btn_premier";
            this.btn_premier.Size = new System.Drawing.Size(42, 33);
            this.btn_premier.TabIndex = 8;
            this.btn_premier.Text = ">>";
            this.btn_premier.UseVisualStyleBackColor = true;
            this.btn_premier.Click += new System.EventHandler(this.btn_premier_Click);
            // 
            // gbx_informateurs
            // 
            this.gbx_informateurs.Controls.Add(this.dgv_inf);
            this.gbx_informateurs.Location = new System.Drawing.Point(8, 140);
            this.gbx_informateurs.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_informateurs.Name = "gbx_informateurs";
            this.gbx_informateurs.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_informateurs.Size = new System.Drawing.Size(507, 122);
            this.gbx_informateurs.TabIndex = 1;
            this.gbx_informateurs.TabStop = false;
            this.gbx_informateurs.Text = "Contacts avec les informateurs ";
            // 
            // dgv_inf
            // 
            this.dgv_inf.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_inf.Location = new System.Drawing.Point(7, 16);
            this.dgv_inf.Margin = new System.Windows.Forms.Padding(2);
            this.dgv_inf.Name = "dgv_inf";
            this.dgv_inf.RowHeadersWidth = 62;
            this.dgv_inf.RowTemplate.Height = 28;
            this.dgv_inf.Size = new System.Drawing.Size(486, 86);
            this.dgv_inf.TabIndex = 0;
            // 
            // gbx_depenses
            // 
            this.gbx_depenses.Controls.Add(this.dgv_dep);
            this.gbx_depenses.Location = new System.Drawing.Point(7, 266);
            this.gbx_depenses.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_depenses.Name = "gbx_depenses";
            this.gbx_depenses.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_depenses.Size = new System.Drawing.Size(507, 175);
            this.gbx_depenses.TabIndex = 2;
            this.gbx_depenses.TabStop = false;
            this.gbx_depenses.Text = "Dépenses effectuées ";
            // 
            // dgv_dep
            // 
            this.dgv_dep.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_dep.Location = new System.Drawing.Point(11, 16);
            this.dgv_dep.Margin = new System.Windows.Forms.Padding(2);
            this.dgv_dep.Name = "dgv_dep";
            this.dgv_dep.RowHeadersWidth = 62;
            this.dgv_dep.RowTemplate.Height = 28;
            this.dgv_dep.Size = new System.Drawing.Size(483, 151);
            this.dgv_dep.TabIndex = 0;
            // 
            // btn_pdf
            // 
            this.btn_pdf.Location = new System.Drawing.Point(522, 496);
            this.btn_pdf.Margin = new System.Windows.Forms.Padding(2);
            this.btn_pdf.Name = "btn_pdf";
            this.btn_pdf.Size = new System.Drawing.Size(101, 49);
            this.btn_pdf.TabIndex = 3;
            this.btn_pdf.Text = "Editer un PDF";
            this.btn_pdf.UseVisualStyleBackColor = true;
            this.btn_pdf.Click += new System.EventHandler(this.btn_pdf_Click);
            // 
            // btn_retour_maj_mission
            // 
            this.btn_retour_maj_mission.Location = new System.Drawing.Point(634, 496);
            this.btn_retour_maj_mission.Margin = new System.Windows.Forms.Padding(2);
            this.btn_retour_maj_mission.Name = "btn_retour_maj_mission";
            this.btn_retour_maj_mission.Size = new System.Drawing.Size(101, 49);
            this.btn_retour_maj_mission.TabIndex = 4;
            this.btn_retour_maj_mission.Text = "Quitter";
            this.btn_retour_maj_mission.UseVisualStyleBackColor = true;
            this.btn_retour_maj_mission.Click += new System.EventHandler(this.btn_retour_maj_mission_Click);
            // 
            // lbl_depenses_eff
            // 
            this.lbl_depenses_eff.AutoSize = true;
            this.lbl_depenses_eff.Location = new System.Drawing.Point(523, 282);
            this.lbl_depenses_eff.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_depenses_eff.Name = "lbl_depenses_eff";
            this.lbl_depenses_eff.Size = new System.Drawing.Size(162, 13);
            this.lbl_depenses_eff.TabIndex = 5;
            this.lbl_depenses_eff.Text = "Total des dépenses effectuées : ";
            // 
            // lbl_somme_verses
            // 
            this.lbl_somme_verses.AutoSize = true;
            this.lbl_somme_verses.Location = new System.Drawing.Point(519, 157);
            this.lbl_somme_verses.Margin = new System.Windows.Forms.Padding(2, 0, 2, 0);
            this.lbl_somme_verses.Name = "lbl_somme_verses";
            this.lbl_somme_verses.Size = new System.Drawing.Size(96, 13);
            this.lbl_somme_verses.TabIndex = 6;
            this.lbl_somme_verses.Text = "Sommes versées : ";
            // 
            // gbx_bilan_capt
            // 
            this.gbx_bilan_capt.Location = new System.Drawing.Point(5, 445);
            this.gbx_bilan_capt.Margin = new System.Windows.Forms.Padding(2);
            this.gbx_bilan_capt.Name = "gbx_bilan_capt";
            this.gbx_bilan_capt.Padding = new System.Windows.Forms.Padding(2);
            this.gbx_bilan_capt.Size = new System.Drawing.Size(507, 107);
            this.gbx_bilan_capt.TabIndex = 7;
            this.gbx_bilan_capt.TabStop = false;
            this.gbx_bilan_capt.Text = "Bilan des captures ";
            // 
            // dgv_bilan_captures
            // 
            this.dgv_bilan_captures.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgv_bilan_captures.Location = new System.Drawing.Point(8, 459);
            this.dgv_bilan_captures.Margin = new System.Windows.Forms.Padding(2);
            this.dgv_bilan_captures.Name = "dgv_bilan_captures";
            this.dgv_bilan_captures.RowHeadersWidth = 62;
            this.dgv_bilan_captures.RowTemplate.Height = 28;
            this.dgv_bilan_captures.Size = new System.Drawing.Size(486, 86);
            this.dgv_bilan_captures.TabIndex = 0;
            // 
            // form_Journal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(743, 553);
            this.Controls.Add(this.dgv_bilan_captures);
            this.Controls.Add(this.gbx_bilan_capt);
            this.Controls.Add(this.lbl_somme_verses);
            this.Controls.Add(this.lbl_depenses_eff);
            this.Controls.Add(this.btn_retour_maj_mission);
            this.Controls.Add(this.btn_pdf);
            this.Controls.Add(this.gbx_depenses);
            this.Controls.Add(this.gbx_informateurs);
            this.Controls.Add(this.gbx_evennements_journal);
            this.Margin = new System.Windows.Forms.Padding(2);
            this.Name = "form_Journal";
            this.Text = "Journal ";
            this.Load += new System.EventHandler(this.form_Journal_Load);
            this.gbx_evennements_journal.ResumeLayout(false);
            this.gbx_evennements_journal.PerformLayout();
            this.gbx_informateurs.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_inf)).EndInit();
            this.gbx_depenses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgv_dep)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgv_bilan_captures)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.GroupBox gbx_evennements_journal;
        private System.Windows.Forms.GroupBox gbx_informateurs;
        private System.Windows.Forms.GroupBox gbx_depenses;
        private System.Windows.Forms.Button btn_pdf;
        private System.Windows.Forms.Button btn_retour_maj_mission;
        private System.Windows.Forms.Label lbl_depenses_eff;
        private System.Windows.Forms.Label lbl_somme_verses;
        private System.Windows.Forms.DataGridView dgv_inf;
        private System.Windows.Forms.DataGridView dgv_dep;
        private System.Windows.Forms.Button btn_premier;
        private System.Windows.Forms.Button btn_apres;
        private System.Windows.Forms.Button btn_dernier;
        private System.Windows.Forms.Button btn_avant;
        private System.Windows.Forms.Label lbl_recap_notes;
        private System.Windows.Forms.GroupBox gbx_bilan_capt;
        private System.Windows.Forms.DataGridView dgv_bilan_captures;
    }
}

