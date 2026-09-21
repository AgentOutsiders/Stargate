using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using appliPandora;

namespace ucoNewDepence
{
    public partial class NewDepence : UserControl
    {
        private string _nomPlaneteActuelle;
        private int _numeroMissionActuel;
        private DataSet _dsGlobal;
        private double _budgetRestant;


        public NewDepence(string nomPlanete, int numeroMission, DataSet dsGlobal)
        {
            InitializeComponent();
            _nomPlaneteActuelle = nomPlanete;
            _numeroMissionActuel = numeroMission;
            _dsGlobal = dsGlobal;
        }

        private void NewDepence_Load(object sender, EventArgs e)
        {
            ChargerTypesDepense();
            BriderDatesCalendrier();
            CalculerBudgetRestant();
        }

        private void CalculerBudgetRestant()
        {
            if (_dsGlobal == null || _dsGlobal.Tables["ToutesLesMissions"] == null) return;

            DataRow[] lignesMission = _dsGlobal.Tables["ToutesLesMissions"]
                .Select($"nomPlanete = '{_nomPlaneteActuelle}' AND numero = {_numeroMissionActuel}");

            if (lignesMission.Length > 0)
            {
                double budgetTotal = Convert.ToDouble(lignesMission[0]["budget"]);
                double totalDepenses = 0;
                double totalContacts = 0;

                if (_dsGlobal.Tables["Depense"] != null)
                {
                    object calcDepense = _dsGlobal.Tables["Depense"].Compute("SUM(montant)", $"nomPlanete = '{_nomPlaneteActuelle}' AND numeroMission = {_numeroMissionActuel}");
                    if (calcDepense != DBNull.Value) totalDepenses = Convert.ToDouble(calcDepense);
                }

                if (_dsGlobal.Tables["Contact"] != null)
                {
                    object calcContact = _dsGlobal.Tables["Contact"].Compute("SUM(sommeVersee)", $"nomPlanete = '{_nomPlaneteActuelle}' AND numeroMission = {_numeroMissionActuel}");
                    if (calcContact != DBNull.Value) totalContacts = Convert.ToDouble(calcContact);
                }

                _budgetRestant = budgetTotal - (totalDepenses + totalContacts);
            }
        }

        private void BriderDatesCalendrier()
        {
            if (_dsGlobal != null && _dsGlobal.Tables["ToutesLesMissions"] != null)
            {
                DataRow[] lignesMission = _dsGlobal.Tables["ToutesLesMissions"]
                    .Select($"nomPlanete = '{_nomPlaneteActuelle}' AND numero = {_numeroMissionActuel}");

                if (lignesMission.Length > 0)
                {
                    DataRow ligneActuelle = lignesMission[0];

                    DateTime dateDepart = Convert.ToDateTime(ligneActuelle["dateDepart"]);
                    dateTimePicker1.MinDate = dateDepart;

                    if (ligneActuelle["dateRetour"] != DBNull.Value)
                    {
                        DateTime dateRetour = Convert.ToDateTime(ligneActuelle["dateRetour"]);
                        dateTimePicker1.MaxDate = dateRetour;
                    }
                    else
                    {
                        dateTimePicker1.MaxDate = DateTime.Today;
                    }

                    dateTimePicker1.Value = dateDepart;
                }
            }
        }

        private void ChargerTypesDepense()
        {
            cboTypeDepense.Items.Clear();

            if (_dsGlobal != null && _dsGlobal.Tables["TypeDepense"] != null)
            {

                var typesPermis = _dsGlobal.Tables["TypeDepense"].AsEnumerable()
                    .Where(r => Convert.ToInt32(r["id"]) == 3 || Convert.ToInt32(r["id"]) == 4);

                foreach (var type in typesPermis)
                {
                    // Affichage
                    cboTypeDepense.Items.Add($"{type["libelle"]}");
                }
            }
        }

        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            txtMontantDepense.Clear();
            rtbMotifDepense.Clear();
            cboTypeDepense.SelectedIndex = -1;
            dateTimePicker1.Value = dateTimePicker1.MinDate;
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMontantDepense.Text))
            {
                MessageBox.Show("Veuillez saisir un montant", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (string.IsNullOrWhiteSpace(rtbMotifDepense.Text))
            {
                MessageBox.Show("Veuillez saisir un motif pour cette dépense", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboTypeDepense.SelectedIndex == -1)
            {
                MessageBox.Show("Veuillez sélectionner un type de dépense", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!double.TryParse(txtMontantDepense.Text.Replace('.', ','), out double montantSaisi) || montantSaisi <= 0)
            {
                MessageBox.Show("Le montant saisi doit être un nombre valide supérieur à 0", "Erreur de format", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (montantSaisi > _budgetRestant)
            {
                MessageBox.Show(
                    $"Montant refusé ! Cette dépense dépasse le budget restant disponible pour la mission.\n\n" +
                    $"Budget encore disponible : {_budgetRestant:F2} €",
                    "Dépassement de Budget", MessageBoxButtons.OK, MessageBoxIcon.Error
                );
                return;
            }

            string dateFormatee = dateTimePicker1.Value.ToString("yyyy-MM-dd");
            int idTypeChoisi = 0;

            if (cboTypeDepense.SelectedItem is DataRowView)
            {
                idTypeChoisi = Convert.ToInt32(cboTypeDepense.SelectedValue);
            }
            else
            {
                string texteChoisi = cboTypeDepense.SelectedItem.ToString();

                var ligneType = _dsGlobal.Tables["TypeDepense"].AsEnumerable().FirstOrDefault(r => r["libelle"].ToString() == texteChoisi);
                string textePourExtraction = ligneType != null ? $"{ligneType["id"]} - {texteChoisi}" : texteChoisi;

                string[] morceaux = textePourExtraction.Split('-');

                if (morceaux.Length > 0 && int.TryParse(morceaux[0].Trim(), out int resultatId))
                {
                    idTypeChoisi = resultatId;
                }
                else
                {

                    MessageBox.Show($"Impossible de lire le numéro du type de dépense.\nTexte lu par le programme : '{texteChoisi}'", "Erreur de lecture", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }
            }
            if (_dsGlobal.Tables["Depense"] == null)
            {
                MessageBox.Show("La table 'Depense' est introuvable dans le DataSet global", "Erreur Critique", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            int nouvelId = 1;
            if (_dsGlobal.Tables["Depense"].Rows.Count > 0)
            {
                nouvelId = _dsGlobal.Tables["Depense"].AsEnumerable().Max(r => Convert.ToInt32(r["id"])) + 1;
            }

            DataRow nouvelleLigne = _dsGlobal.Tables["Depense"].NewRow();
            nouvelleLigne["nomPlanete"] = _nomPlaneteActuelle;
            nouvelleLigne["numeroMission"] = _numeroMissionActuel;
            nouvelleLigne["id"] = nouvelId;
            nouvelleLigne["dateD"] = dateFormatee;
            nouvelleLigne["montant"] = montantSaisi;
            nouvelleLigne["motif"] = rtbMotifDepense.Text;
            nouvelleLigne["idTypeDepense"] = idTypeChoisi;

            _dsGlobal.Tables["Depense"].Rows.Add(nouvelleLigne);

            try
            {
                using (SQLiteDataAdapter daDepense = new SQLiteDataAdapter("SELECT * FROM Depense", Connexion.Connec))
                {
                    using (SQLiteCommandBuilder builder = new SQLiteCommandBuilder(daDepense))
                    {
                        daDepense.Update(_dsGlobal, "Depense");
                    }
                }

                _budgetRestant -= montantSaisi;

                MessageBox.Show("Dépense enregistrée avec succès", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (this.Tag is Form fenetreParente)
                {
                    var methodeRefresh = fenetreParente.GetType().GetMethod("CalculerEtAfficherBudget");
                    if (methodeRefresh != null)
                    {
                        methodeRefresh.Invoke(fenetreParente, null);
                    }
                }

                btnAnnuler_Click(sender, e);
            }
            catch (Exception ex)
            {
                if (_dsGlobal.Tables["Depense"] != null)
                {
                    _dsGlobal.Tables["Depense"].RejectChanges();
                }
                MessageBox.Show("Erreur lors de l'enregistrement dans la base : " + ex.Message, "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtMontantDepense_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtMontantDepense.ShortcutsEnabled = false;
            if (char.IsControl(e.KeyChar) || char.IsDigit(e.KeyChar)) return;
            if (e.KeyChar == ',' && !txtMontantDepense.Text.Contains(",")) return;
            e.Handled = true;
        }
    }
}