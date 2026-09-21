using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using appliPandora;

namespace ucoNewEvent
{
    public partial class NewEvent : UserControl
    {
        // Variables pour la base de données
        private string _nomPlaneteActuelle;
        private int _numeroMissionActuel;
        private DataSet _dsGlobal;

        public NewEvent()
        {
            InitializeComponent();
        }

        // Constructeur complet : prend les infos SQL + le bridage des dates
        public NewEvent(string nomPlanete, int numeroMission, DataSet dsGlobal, DateTime dateDebutMission, DateTime dateFinMission)
        {
            InitializeComponent();

            // 1. Sauvegarde des infos pour le DataSet
            _nomPlaneteActuelle = nomPlanete;
            _numeroMissionActuel = numeroMission;
            _dsGlobal = dsGlobal;

            // 2. Bridage du calendrier (l'utilisateur ne peut pas déborder de la mission)
            dateTimePicker1.Value = dateDebutMission;
            dateTimePicker1.MinDate = dateDebutMission;
            dateTimePicker1.MaxDate = dateFinMission;
        }

        // Action du bouton Annuler (on vide le texte et reset la date)
        private void btnAnnuler_Click(object sender, EventArgs e)
        {
            rtbEvent.Clear();
            dateTimePicker1.Value = dateTimePicker1.MinDate;
        }

        // Action du bouton Valider (Enregistrement en mode déconnecté)
        private void btnValider_Click(object sender, EventArgs e)
        {
            // 1. VÉRIFICATIONS
            if (string.IsNullOrWhiteSpace(rtbEvent.Text))
            {
                MessageBox.Show("Veuillez saisir un commentaire pour le journal de bord.", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_dsGlobal.Tables["JournalDeBord"] == null)
            {
                MessageBox.Show("La table 'JournalDeBord' est introuvable dans le DataSet global.", "Erreur Critique", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            // 2. EXTRACTION DE LA DATE FORMATÉE
            string dateFormatee = dateTimePicker1.Value.ToString("yyyy-MM-dd");

            // 3. VÉRIFICATION DE DUPLICATA (Optionnel mais conseillé)
            // Comme (nomPlanete, numero, dateJ) est la clé primaire, on ne peut pas avoir deux entrées le même jour pour la même mission.
            DataRow[] lignesExistantes = _dsGlobal.Tables["JournalDeBord"].Select($"nomPlanete = '{_nomPlaneteActuelle}' AND numero = {_numeroMissionActuel} AND dateJ = '{dateFormatee}'");
            if (lignesExistantes.Length > 0)
            {
                MessageBox.Show("Un commentaire existe déjà pour cette date dans le journal de bord de cette mission.", "Date dupliquée", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            // 4. INJECTION DANS LE DATASET (En RAM)
            DataRow nouvelleLigne = _dsGlobal.Tables["JournalDeBord"].NewRow();
            nouvelleLigne["nomPlanete"] = _nomPlaneteActuelle;
            nouvelleLigne["numero"] = _numeroMissionActuel; // Écrit exact comme sur ton schéma
            nouvelleLigne["dateJ"] = dateFormatee;          // Écrit exact comme sur ton schéma
            nouvelleLigne["commentaires"] = rtbEvent.Text;  // Écrit exact comme sur ton schéma

            _dsGlobal.Tables["JournalDeBord"].Rows.Add(nouvelleLigne);

            // 5. SYNCHRONISATION AVEC LA BASE SQLITE
            try
            {
                using (SQLiteDataAdapter daJournal = new SQLiteDataAdapter("SELECT * FROM JournalDeBord", Connexion.Connec))
                {
                    using (SQLiteCommandBuilder builder = new SQLiteCommandBuilder(daJournal))
                    {
                        daJournal.Update(_dsGlobal, "JournalDeBord");
                    }
                }

                MessageBox.Show("Le journal de bord a été mis à jour avec succès !", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 6. Nettoyage de l'écran après réussite
                btnAnnuler_Click(sender, e);
            }
            catch (Exception ex)
            {
                // En cas de crash SQL (clé dupliquée ou autre), on nettoie la RAM
                if (_dsGlobal.Tables["JournalDeBord"] != null)
                {
                    _dsGlobal.Tables["JournalDeBord"].RejectChanges();
                }
                MessageBox.Show("Erreur lors de l'enregistrement SQL : " + ex.Message, "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}