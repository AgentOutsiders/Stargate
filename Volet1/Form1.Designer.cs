namespace Volet1
{
    partial class FormPrincipal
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
            this.rdbPageStatistique = new System.Windows.Forms.RadioButton();
            this.rdbTableauBord = new System.Windows.Forms.RadioButton();
            this.rdbPageAlien = new System.Windows.Forms.RadioButton();
            this.rdbPagePlanete = new System.Windows.Forms.RadioButton();
            this.panelUCO = new System.Windows.Forms.Panel();
            this.tableLayoutPanel1 = new System.Windows.Forms.TableLayoutPanel();
            this.tableLayoutPanel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // rdbPageStatistique
            // 
            this.rdbPageStatistique.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdbPageStatistique.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rdbPageStatistique.FlatAppearance.BorderSize = 3;
            this.rdbPageStatistique.FlatAppearance.CheckedBackColor = System.Drawing.Color.Gray;
            this.rdbPageStatistique.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdbPageStatistique.Location = new System.Drawing.Point(603, 3);
            this.rdbPageStatistique.Name = "rdbPageStatistique";
            this.rdbPageStatistique.Size = new System.Drawing.Size(194, 42);
            this.rdbPageStatistique.TabIndex = 3;
            this.rdbPageStatistique.TabStop = true;
            this.rdbPageStatistique.Text = "Statistique";
            this.rdbPageStatistique.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdbPageStatistique.UseVisualStyleBackColor = true;
            this.rdbPageStatistique.CheckedChanged += new System.EventHandler(this.rdbPageStatistique_CheckedChanged);
            // 
            // rdbTableauBord
            // 
            this.rdbTableauBord.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdbTableauBord.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rdbTableauBord.FlatAppearance.BorderSize = 3;
            this.rdbTableauBord.FlatAppearance.CheckedBackColor = System.Drawing.Color.Gray;
            this.rdbTableauBord.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdbTableauBord.Location = new System.Drawing.Point(3, 3);
            this.rdbTableauBord.Name = "rdbTableauBord";
            this.rdbTableauBord.Size = new System.Drawing.Size(194, 42);
            this.rdbTableauBord.TabIndex = 0;
            this.rdbTableauBord.TabStop = true;
            this.rdbTableauBord.Text = "Tableau de bord";
            this.rdbTableauBord.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdbTableauBord.UseVisualStyleBackColor = true;
            this.rdbTableauBord.CheckedChanged += new System.EventHandler(this.rdbTableauBord_CheckedChanged);
            // 
            // rdbPageAlien
            // 
            this.rdbPageAlien.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdbPageAlien.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rdbPageAlien.FlatAppearance.BorderSize = 3;
            this.rdbPageAlien.FlatAppearance.CheckedBackColor = System.Drawing.Color.Gray;
            this.rdbPageAlien.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdbPageAlien.Location = new System.Drawing.Point(203, 3);
            this.rdbPageAlien.Name = "rdbPageAlien";
            this.rdbPageAlien.Size = new System.Drawing.Size(194, 42);
            this.rdbPageAlien.TabIndex = 1;
            this.rdbPageAlien.TabStop = true;
            this.rdbPageAlien.Text = "Liste des aliens";
            this.rdbPageAlien.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdbPageAlien.UseVisualStyleBackColor = true;
            this.rdbPageAlien.CheckedChanged += new System.EventHandler(this.rdbPageAlien_CheckedChanged);
            // 
            // rdbPagePlanete
            // 
            this.rdbPagePlanete.Appearance = System.Windows.Forms.Appearance.Button;
            this.rdbPagePlanete.Dock = System.Windows.Forms.DockStyle.Fill;
            this.rdbPagePlanete.FlatAppearance.BorderSize = 3;
            this.rdbPagePlanete.FlatAppearance.CheckedBackColor = System.Drawing.Color.Gray;
            this.rdbPagePlanete.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.rdbPagePlanete.Location = new System.Drawing.Point(403, 3);
            this.rdbPagePlanete.Name = "rdbPagePlanete";
            this.rdbPagePlanete.Size = new System.Drawing.Size(194, 42);
            this.rdbPagePlanete.TabIndex = 2;
            this.rdbPagePlanete.TabStop = true;
            this.rdbPagePlanete.Text = "Liste des planetes";
            this.rdbPagePlanete.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.rdbPagePlanete.UseVisualStyleBackColor = true;
            this.rdbPagePlanete.CheckedChanged += new System.EventHandler(this.rdbPagePlanete_CheckedChanged);
            // 
            // panelUCO
            // 
            this.panelUCO.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom) 
            | System.Windows.Forms.AnchorStyles.Left) 
            | System.Windows.Forms.AnchorStyles.Right)));
            this.panelUCO.Location = new System.Drawing.Point(0, 48);
            this.panelUCO.Name = "panelUCO";
            this.panelUCO.Size = new System.Drawing.Size(800, 404);
            this.panelUCO.TabIndex = 4;
            this.panelUCO.Paint += new System.Windows.Forms.PaintEventHandler(this.panelUCO_Paint);
            // 
            // tableLayoutPanel1
            // 
            this.tableLayoutPanel1.ColumnCount = 4;
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tableLayoutPanel1.Controls.Add(this.rdbPageStatistique, 3, 0);
            this.tableLayoutPanel1.Controls.Add(this.rdbTableauBord, 0, 0);
            this.tableLayoutPanel1.Controls.Add(this.rdbPagePlanete, 2, 0);
            this.tableLayoutPanel1.Controls.Add(this.rdbPageAlien, 1, 0);
            this.tableLayoutPanel1.Dock = System.Windows.Forms.DockStyle.Top;
            this.tableLayoutPanel1.Location = new System.Drawing.Point(0, 0);
            this.tableLayoutPanel1.Name = "tableLayoutPanel1";
            this.tableLayoutPanel1.RowCount = 1;
            this.tableLayoutPanel1.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 100F));
            this.tableLayoutPanel1.Size = new System.Drawing.Size(800, 48);
            this.tableLayoutPanel1.TabIndex = 4;
            // 
            // FormPrincipal
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.tableLayoutPanel1);
            this.Controls.Add(this.panelUCO);
            this.Name = "FormPrincipal";
            this.Text = "FormPrincipal";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.tableLayoutPanel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion
        private System.Windows.Forms.RadioButton rdbPageAlien;
        private System.Windows.Forms.RadioButton rdbTableauBord;
        private System.Windows.Forms.RadioButton rdbPageStatistique;
        private System.Windows.Forms.RadioButton rdbPagePlanete;
        private System.Windows.Forms.Panel panelUCO;
        private System.Windows.Forms.TableLayoutPanel tableLayoutPanel1;
    }
}

