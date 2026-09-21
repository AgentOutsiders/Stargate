using appliPandora;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ucoNewContact
{
    public partial class IsDigit : UserControl
    {
        private string _nomPlaneteActuelle;
        private int _numeroMissionActuel;
        private double _budgetRestant;
        private DataSet _dsGlobal;


        public IsDigit(string nomPlanete, int numeroMission, DataSet dsGlobal)
        {
            _nomPlaneteActuelle = nomPlanete;
            _numeroMissionActuel = numeroMission;
            _dsGlobal = dsGlobal;

            InitializeComponent();

            ConfigurerLimitesDatesEtBudget();
            RemplirListeInformateurs();
        }

        public IsDigit() { }

        private void ConfigurerLimitesDatesEtBudget()
        {
            if (_dsGlobal == null || _dsGlobal.Tables["ToutesLesMissions"] == null)
            {
                MessageBox.Show("Erreur : Les données des missions sont introuvables.");
                return;
            }

            DataRow[] lignes = _dsGlobal.Tables["ToutesLesMissions"]
                .Select($"nomPlanete = '{_nomPlaneteActuelle}' AND numero = {_numeroMissionActuel}");

            if (lignes.Length > 0)
            {
                DataRow ligneMission = lignes[0];

                DateTime dateDepart = Convert.ToDateTime(ligneMission["dateDepart"]);
                DateTime dateRetour = ligneMission["dateRetour"] != DBNull.Value
                    ? Convert.ToDateTime(ligneMission["dateRetour"])
                    : DateTime.MaxValue;

                dtpDatePiker.MinDate = dateDepart;
                dtpDatePiker.MaxDate = dateRetour;
                dtpDatePiker.Value = dateDepart;

                double budgetTotal = Convert.ToDouble(ligneMission["budget"]);
                double sommeDejaVersee = 0;

                if (_dsGlobal.Tables["Contact"] != null)
                {
                    object calcul = _dsGlobal.Tables["Contact"].Compute(
                        "SUM(sommeVersee)",
                        $"nomPlanete = '{_nomPlaneteActuelle}' AND numeroMission = {_numeroMissionActuel}"
                    );

                    if (calcul != DBNull.Value)
                    {
                        sommeDejaVersee = Convert.ToDouble(calcul);
                    }
                }

                _budgetRestant = budgetTotal - sommeDejaVersee;
            }
        }

        private void RemplirListeInformateurs()
        {
            if (_dsGlobal != null && _dsGlobal.Tables["Informateur"] != null)
            {
                // 1. On attache directement la table Informateur à la ComboBox
                cboInformateur.DataSource = _dsGlobal.Tables["Informateur"];

                // 2. Ce que l'utilisateur VOIT à l'écran (le nom complet)
                cboInformateur.DisplayMember = "nom";

                // 3. Ce que le programme CACHE pour la base de données (les initiales)
                cboInformateur.ValueMember = "nomCode";

                // 4. On s'assure que rien n'est sélectionné par défaut
                cboInformateur.SelectedIndex = -1;
            }
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            // 1. SÉCURITÉ : Vérifications des saisies graphiques
            if (string.IsNullOrWhiteSpace(txtSomme.Text))
            {
                MessageBox.Show("Veuillez saisir une somme.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (cboInformateur.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un informateur.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            double sommeSaisie = Convert.ToDouble(txtSomme.Text);

            if (sommeSaisie > _budgetRestant)
            {
                MessageBox.Show(
                    $"Montant refusé ! Cette somme dépasse le budget restant disponible.\n\n" +
                    $"Budget encore disponible : {_budgetRestant:F2} €",
                    "Dépassement de Budget", MessageBoxButtons.OK, MessageBoxIcon.Error
                );
                return;
            }

            // 2. AJOUT EN RAM (Dans le DataSet global)
            string dateFormatee = dtpDatePiker.Value.ToString("yyyy-MM-dd");

            // A. On met à jour la table brute 'Contact'
            if (_dsGlobal.Tables["Contact"] != null)
            {
                DataRow newContactRow = _dsGlobal.Tables["Contact"].NewRow();
                newContactRow["nomPlanete"] = _nomPlaneteActuelle;
                newContactRow["numeroMission"] = _numeroMissionActuel;
                newContactRow["dateC"] = dateFormatee;
                newContactRow["sommeVersee"] = sommeSaisie;
                newContactRow["appreciation"] = rtbApreciation.Text;
                newContactRow["nomCodeInformateur"] = cboInformateur.SelectedValue;
                _dsGlobal.Tables["Contact"].Rows.Add(newContactRow);
            }

            // B. On met à jour la table 'BudgetInformateur' (Pour l'affichage direct sur l'autre écran)
            if (_dsGlobal.Tables["BudgetInformateur"] != null)
            {
                DataRow newBudgetRow = _dsGlobal.Tables["BudgetInformateur"].NewRow();
                newBudgetRow["nomPlanete"] = _nomPlaneteActuelle;
                newBudgetRow["numeroMission"] = _numeroMissionActuel;
                newBudgetRow["dateContact"] = dateFormatee;
                newBudgetRow["sommeVersee"] = sommeSaisie;
                newBudgetRow["codeInformateur"] = cboInformateur.SelectedValue;
                newBudgetRow["nomInformateur"] = cboInformateur.Text;

                _dsGlobal.Tables["BudgetInformateur"].Rows.Add(newBudgetRow);
            }

            // -------------------------------------------------------------------------
            // 3. LA MAGIE DU MODE DÉCONNECTÉ : SYNCHRONISATION AVEC STARGATE.DB
            // -------------------------------------------------------------------------
            try
            {
                // On crée un adaptateur ciblant la vraie table Contact dans la base
                using (SQLiteDataAdapter daContact = new SQLiteDataAdapter("SELECT * FROM Contact", Connexion.Connec))
                {
                    // Le CommandBuilder va lire ton DataSet et générer le INSERT automatiquement !
                    using (SQLiteCommandBuilder builder = new SQLiteCommandBuilder(daContact))
                    {
                        // On envoie les modifications (l'ajout de ligne) vers la base de données
                        daContact.Update(_dsGlobal, "Contact");
                    }
                }

                // Soustraction de la somme locale pour le reste de la session de saisie
                _budgetRestant -= sommeSaisie;

                MessageBox.Show("bro c'est validé", "Enregistrement Réussi", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // Reset les champs de l'UserControl pour la saisie suivante
                clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement dans la base : " + ex.Message, "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtSomme.ShortcutsEnabled = false;
            if (char.IsDigit(e.KeyChar) || char.IsDigit(e.KeyChar)) return;
            if (e.KeyChar == ',' && !txtSomme.Text.Contains(",")) return;
            e.Handled = true;
        }

        private void btnAnnul_Click(object sender, EventArgs e) { clear(); }

        private void clear()
        {
            dtpDatePiker.Value = dtpDatePiker.MinDate;
            txtSomme.Clear();
            rtbApreciation.Clear();
            cboInformateur.SelectedIndex = -1;
            cboInformateur.Text = string.Empty;
        }

        private void txtSomme_TextChanged(object sender, EventArgs e)
        {

        }
    }
}