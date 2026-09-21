namespace PageStatistique
{
    partial class ucoPageStatistique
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
            this.gbx_liste_membre = new System.Windows.Forms.GroupBox();
            this.lbx_coequipiers = new System.Windows.Forms.ListBox();
            this.btn_valider_membres = new System.Windows.Forms.Button();
            this.cbo_membres = new System.Windows.Forms.ComboBox();
            this.lbl_membr_deja_parti = new System.Windows.Forms.Label();
            this.gbx_depenses_et_budgets = new System.Windows.Forms.GroupBox();
            this.lbx_budget_et_depenses = new System.Windows.Forms.ListBox();
            this.cbo_missiondeplusdedix = new System.Windows.Forms.ComboBox();
            this.lbl_depenses = new System.Windows.Forms.Label();
            this.gbx_mission_planete = new System.Windows.Forms.GroupBox();
            this.lbx_affichage_planete = new System.Windows.Forms.ListBox();
            this.btn_afficher_planete = new System.Windows.Forms.Button();
            this.lbl_planete = new System.Windows.Forms.Label();
            this.gbx_liste_depense = new System.Windows.Forms.GroupBox();
            this.lbx_depenses = new System.Windows.Forms.ListBox();
            this.btn_dep = new System.Windows.Forms.Button();
            this.lbl_dep = new System.Windows.Forms.Label();
            this.gbx_argent_perçu = new System.Windows.Forms.GroupBox();
            this.lbx_argent_percu = new System.Windows.Forms.ListBox();
            this.btn_afficher_argent = new System.Windows.Forms.Button();
            this.lbl_argentMin = new System.Windows.Forms.Label();
            this.gbx_liste_membre.SuspendLayout();
            this.gbx_depenses_et_budgets.SuspendLayout();
            this.gbx_mission_planete.SuspendLayout();
            this.gbx_liste_depense.SuspendLayout();
            this.gbx_argent_perçu.SuspendLayout();
            this.SuspendLayout();
            // 
            // gbx_liste_membre
            // 
            this.gbx_liste_membre.Controls.Add(this.lbx_coequipiers);
            this.gbx_liste_membre.Controls.Add(this.btn_valider_membres);
            this.gbx_liste_membre.Controls.Add(this.cbo_membres);
            this.gbx_liste_membre.Controls.Add(this.lbl_membr_deja_parti);
            this.gbx_liste_membre.Location = new System.Drawing.Point(3, 4);
            this.gbx_liste_membre.Name = "gbx_liste_membre";
            this.gbx_liste_membre.Size = new System.Drawing.Size(493, 125);
            this.gbx_liste_membre.TabIndex = 0;
            this.gbx_liste_membre.TabStop = false;
            this.gbx_liste_membre.Text = "Informations sur les membres déjà partis ";
            // 
            // lbx_coequipiers
            // 
            this.lbx_coequipiers.FormattingEnabled = true;
            this.lbx_coequipiers.Location = new System.Drawing.Point(220, 39);
            this.lbx_coequipiers.Name = "lbx_coequipiers";
            this.lbx_coequipiers.Size = new System.Drawing.Size(219, 43);
            this.lbx_coequipiers.TabIndex = 3;
            this.lbx_coequipiers.Visible = false;
            // 
            // btn_valider_membres
            // 
            this.btn_valider_membres.Location = new System.Drawing.Point(6, 80);
            this.btn_valider_membres.Name = "btn_valider_membres";
            this.btn_valider_membres.Size = new System.Drawing.Size(143, 23);
            this.btn_valider_membres.TabIndex = 2;
            this.btn_valider_membres.Text = "Afficher les membres déjà parti ";
            this.btn_valider_membres.UseVisualStyleBackColor = true;
            this.btn_valider_membres.Click += new System.EventHandler(this.btn_valider_membres_Click);
            // 
            // cbo_membres
            // 
            this.cbo_membres.FormattingEnabled = true;
            this.cbo_membres.Location = new System.Drawing.Point(9, 32);
            this.cbo_membres.Name = "cbo_membres";
            this.cbo_membres.Size = new System.Drawing.Size(121, 21);
            this.cbo_membres.TabIndex = 1;
            // 
            // lbl_membr_deja_parti
            // 
            this.lbl_membr_deja_parti.AutoSize = true;
            this.lbl_membr_deja_parti.Location = new System.Drawing.Point(6, 16);
            this.lbl_membr_deja_parti.Name = "lbl_membr_deja_parti";
            this.lbl_membr_deja_parti.Size = new System.Drawing.Size(146, 13);
            this.lbl_membr_deja_parti.TabIndex = 0;
            this.lbl_membr_deja_parti.Text = "Liste des membres déjà parti :";
            // 
            // gbx_depenses_et_budgets
            // 
            this.gbx_depenses_et_budgets.Controls.Add(this.lbx_budget_et_depenses);
            this.gbx_depenses_et_budgets.Controls.Add(this.cbo_missiondeplusdedix);
            this.gbx_depenses_et_budgets.Controls.Add(this.lbl_depenses);
            this.gbx_depenses_et_budgets.Location = new System.Drawing.Point(3, 135);
            this.gbx_depenses_et_budgets.Name = "gbx_depenses_et_budgets";
            this.gbx_depenses_et_budgets.Size = new System.Drawing.Size(686, 123);
            this.gbx_depenses_et_budgets.TabIndex = 1;
            this.gbx_depenses_et_budgets.TabStop = false;
            this.gbx_depenses_et_budgets.Text = "Informations sur les dépenses et le budget ";
            // 
            // lbx_budget_et_depenses
            // 
            this.lbx_budget_et_depenses.FormattingEnabled = true;
            this.lbx_budget_et_depenses.Location = new System.Drawing.Point(246, 26);
            this.lbx_budget_et_depenses.Name = "lbx_budget_et_depenses";
            this.lbx_budget_et_depenses.Size = new System.Drawing.Size(419, 82);
            this.lbx_budget_et_depenses.TabIndex = 2;
            // 
            // cbo_missiondeplusdedix
            // 
            this.cbo_missiondeplusdedix.FormattingEnabled = true;
            this.cbo_missiondeplusdedix.Location = new System.Drawing.Point(6, 53);
            this.cbo_missiondeplusdedix.Name = "cbo_missiondeplusdedix";
            this.cbo_missiondeplusdedix.Size = new System.Drawing.Size(148, 21);
            this.cbo_missiondeplusdedix.TabIndex = 1;
            this.cbo_missiondeplusdedix.SelectedIndexChanged += new System.EventHandler(this.cbo_missiondeplusdedix_SelectedIndexChanged);
            // 
            // lbl_depenses
            // 
            this.lbl_depenses.AutoSize = true;
            this.lbl_depenses.Location = new System.Drawing.Point(6, 26);
            this.lbl_depenses.Name = "lbl_depenses";
            this.lbl_depenses.Size = new System.Drawing.Size(117, 13);
            this.lbl_depenses.TabIndex = 0;
            this.lbl_depenses.Text = "Dépenses et budgets : ";
            // 
            // gbx_mission_planete
            // 
            this.gbx_mission_planete.Controls.Add(this.lbx_affichage_planete);
            this.gbx_mission_planete.Controls.Add(this.btn_afficher_planete);
            this.gbx_mission_planete.Controls.Add(this.lbl_planete);
            this.gbx_mission_planete.Location = new System.Drawing.Point(3, 264);
            this.gbx_mission_planete.Name = "gbx_mission_planete";
            this.gbx_mission_planete.Size = new System.Drawing.Size(686, 118);
            this.gbx_mission_planete.TabIndex = 2;
            this.gbx_mission_planete.TabStop = false;
            this.gbx_mission_planete.Text = "Informations sur les planètes ayant déjà eu des missions ";
            // 
            // lbx_affichage_planete
            // 
            this.lbx_affichage_planete.FormattingEnabled = true;
            this.lbx_affichage_planete.Location = new System.Drawing.Point(254, 27);
            this.lbx_affichage_planete.Name = "lbx_affichage_planete";
            this.lbx_affichage_planete.Size = new System.Drawing.Size(411, 82);
            this.lbx_affichage_planete.TabIndex = 2;
            this.lbx_affichage_planete.Visible = false;
            // 
            // btn_afficher_planete
            // 
            this.btn_afficher_planete.Location = new System.Drawing.Point(14, 56);
            this.btn_afficher_planete.Name = "btn_afficher_planete";
            this.btn_afficher_planete.Size = new System.Drawing.Size(178, 25);
            this.btn_afficher_planete.TabIndex = 1;
            this.btn_afficher_planete.Text = "Afficher les planètes";
            this.btn_afficher_planete.UseVisualStyleBackColor = true;
            this.btn_afficher_planete.Click += new System.EventHandler(this.btn_afficher_planete_Click);
            // 
            // lbl_planete
            // 
            this.lbl_planete.AutoSize = true;
            this.lbl_planete.Location = new System.Drawing.Point(10, 27);
            this.lbl_planete.Name = "lbl_planete";
            this.lbl_planete.Size = new System.Drawing.Size(183, 13);
            this.lbl_planete.TabIndex = 0;
            this.lbl_planete.Text = "Planètes ayant déjà eu des missions :";
            // 
            // gbx_liste_depense
            // 
            this.gbx_liste_depense.Controls.Add(this.lbx_depenses);
            this.gbx_liste_depense.Controls.Add(this.btn_dep);
            this.gbx_liste_depense.Controls.Add(this.lbl_dep);
            this.gbx_liste_depense.Location = new System.Drawing.Point(3, 388);
            this.gbx_liste_depense.Name = "gbx_liste_depense";
            this.gbx_liste_depense.Size = new System.Drawing.Size(686, 142);
            this.gbx_liste_depense.TabIndex = 3;
            this.gbx_liste_depense.TabStop = false;
            this.gbx_liste_depense.Text = "Informations sur les dépenses lors des missions ";
            // 
            // lbx_depenses
            // 
            this.lbx_depenses.FormattingEnabled = true;
            this.lbx_depenses.Location = new System.Drawing.Point(272, 24);
            this.lbx_depenses.Name = "lbx_depenses";
            this.lbx_depenses.Size = new System.Drawing.Size(393, 95);
            this.lbx_depenses.TabIndex = 2;
            this.lbx_depenses.Visible = false;
            // 
            // btn_dep
            // 
            this.btn_dep.Location = new System.Drawing.Point(24, 51);
            this.btn_dep.Name = "btn_dep";
            this.btn_dep.Size = new System.Drawing.Size(184, 23);
            this.btn_dep.TabIndex = 1;
            this.btn_dep.Text = "Afficher les dépenses ";
            this.btn_dep.UseVisualStyleBackColor = true;
            this.btn_dep.Click += new System.EventHandler(this.btn_dep_Click);
            // 
            // lbl_dep
            // 
            this.lbl_dep.AutoSize = true;
            this.lbl_dep.Location = new System.Drawing.Point(21, 24);
            this.lbl_dep.Name = "lbl_dep";
            this.lbl_dep.Size = new System.Drawing.Size(150, 13);
            this.lbl_dep.TabIndex = 0;
            this.lbl_dep.Text = "Afficher la liste des dépenses :";
            // 
            // gbx_argent_perçu
            // 
            this.gbx_argent_perçu.Controls.Add(this.lbx_argent_percu);
            this.gbx_argent_perçu.Controls.Add(this.btn_afficher_argent);
            this.gbx_argent_perçu.Controls.Add(this.lbl_argentMin);
            this.gbx_argent_perçu.Location = new System.Drawing.Point(3, 545);
            this.gbx_argent_perçu.Name = "gbx_argent_perçu";
            this.gbx_argent_perçu.Size = new System.Drawing.Size(686, 148);
            this.gbx_argent_perçu.TabIndex = 3;
            this.gbx_argent_perçu.TabStop = false;
            this.gbx_argent_perçu.Text = "Informations sur l\'argent minimum perçu";
            // 
            // lbx_argent_percu
            // 
            this.lbx_argent_percu.FormattingEnabled = true;
            this.lbx_argent_percu.Location = new System.Drawing.Point(312, 23);
            this.lbx_argent_percu.Name = "lbx_argent_percu";
            this.lbx_argent_percu.Size = new System.Drawing.Size(277, 95);
            this.lbx_argent_percu.TabIndex = 2;
            this.lbx_argent_percu.Visible = false;
            // 
            // btn_afficher_argent
            // 
            this.btn_afficher_argent.Location = new System.Drawing.Point(24, 48);
            this.btn_afficher_argent.Name = "btn_afficher_argent";
            this.btn_afficher_argent.Size = new System.Drawing.Size(161, 23);
            this.btn_afficher_argent.TabIndex = 1;
            this.btn_afficher_argent.Text = "Afficher l\'argent perçu";
            this.btn_afficher_argent.UseVisualStyleBackColor = true;
            this.btn_afficher_argent.Click += new System.EventHandler(this.btn_afficher_argent_Click);
            // 
            // lbl_argentMin
            // 
            this.lbl_argentMin.AutoSize = true;
            this.lbl_argentMin.Location = new System.Drawing.Point(19, 21);
            this.lbl_argentMin.Name = "lbl_argentMin";
            this.lbl_argentMin.Size = new System.Drawing.Size(264, 13);
            this.lbl_argentMin.TabIndex = 0;
            this.lbl_argentMin.Text = "Afficher les informateurs avec le moins d\'argent perçu :";
            // 
            // ucoPageStatistique
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.Controls.Add(this.gbx_argent_perçu);
            this.Controls.Add(this.gbx_liste_depense);
            this.Controls.Add(this.gbx_mission_planete);
            this.Controls.Add(this.gbx_depenses_et_budgets);
            this.Controls.Add(this.gbx_liste_membre);
            this.Name = "ucoPageStatistique";
            this.Size = new System.Drawing.Size(1255, 696);
            this.Load += new System.EventHandler(this.ucoPageStatistique_Load);
            this.gbx_liste_membre.ResumeLayout(false);
            this.gbx_liste_membre.PerformLayout();
            this.gbx_depenses_et_budgets.ResumeLayout(false);
            this.gbx_depenses_et_budgets.PerformLayout();
            this.gbx_mission_planete.ResumeLayout(false);
            this.gbx_mission_planete.PerformLayout();
            this.gbx_liste_depense.ResumeLayout(false);
            this.gbx_liste_depense.PerformLayout();
            this.gbx_argent_perçu.ResumeLayout(false);
            this.gbx_argent_perçu.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox gbx_liste_membre;
        private System.Windows.Forms.Label lbl_membr_deja_parti;
        private System.Windows.Forms.ListBox lbx_coequipiers;
        private System.Windows.Forms.Button btn_valider_membres;
        private System.Windows.Forms.ComboBox cbo_membres;
        private System.Windows.Forms.GroupBox gbx_depenses_et_budgets;
        private System.Windows.Forms.Label lbl_depenses;
        private System.Windows.Forms.ListBox lbx_budget_et_depenses;
        private System.Windows.Forms.ComboBox cbo_missiondeplusdedix;
        private System.Windows.Forms.GroupBox gbx_mission_planete;
        private System.Windows.Forms.ListBox lbx_affichage_planete;
        private System.Windows.Forms.Button btn_afficher_planete;
        private System.Windows.Forms.Label lbl_planete;
        private System.Windows.Forms.GroupBox gbx_liste_depense;
        private System.Windows.Forms.Button btn_dep;
        private System.Windows.Forms.Label lbl_dep;
        private System.Windows.Forms.ListBox lbx_depenses;
        private System.Windows.Forms.GroupBox gbx_argent_perçu;
        private System.Windows.Forms.ListBox lbx_argent_percu;
        private System.Windows.Forms.Button btn_afficher_argent;
        private System.Windows.Forms.Label lbl_argentMin;
    }
}
