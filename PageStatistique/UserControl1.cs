using appliPandora;
using System;
using System.Collections;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.Linq;
using System.Net;
using System.Reflection;
using System.Security.Policy;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Rebar;

namespace PageStatistique
{
    public partial class ucoPageStatistique : UserControl
    {
        public ucoPageStatistique()
        {
            InitializeComponent();
        }

        SQLiteConnection connec = Connexion.Connec;

        private void ucoPageStatistique_Load(object sender, EventArgs e)
        {
            try
            {

                // Liste de toutes les personnes dans la zone de liste 
                string req = "SELECT nom, prenom FROM Membre";
                using (SQLiteCommand cmd = new SQLiteCommand(req, connec))
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string nom = reader.GetString(0);
                        string prenom = reader.GetString(1);
                        cbo_membres.Items.Add(nom + " " + prenom);
                    }
                }
                cbo_membres.SelectedIndex = 0; // Sélectionner le premier membre par défaut
                // remplissage de la comboBox avec les membres de la base de données
                String req2 = "SELECT m.nomPlanete, m.numero\r\nFROM Mission m\r\nJOIN Composer c ON m.nomPlanete = c.nomPlanete AND m.numero = c.numeroMission\r\nGROUP BY m.nomPlanete, m.numero\r\nHAVING COUNT(c.matriculeMembre) >= 10; ";
                using (SQLiteCommand cmd2 = new SQLiteCommand(req2, connec))
                using (SQLiteDataReader reader2 = cmd2.ExecuteReader())
                {
                    while (reader2.Read())
                    {
                        string nomPlanete = reader2.GetString(0);
                        int numeroMission = reader2.GetInt32(1);
                        cbo_missiondeplusdedix.Items.Add(nomPlanete + " - Mission #" + numeroMission);
                    }
                }

                if (cbo_missiondeplusdedix.Items.Count > 0)
                {
                    cbo_missiondeplusdedix.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement : " + ex.Message);
            }
        }

        private void btn_valider_membres_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. On vérifie qu'un membre a bien été sélectionné dans la ListBox
                if (cbo_membres.SelectedItem == null)
                {
                    MessageBox.Show("Veuillez sélectionner un membre.");
                    return;
                }

                // On récupère la valeur textuelle sélectionnée (ex: "O'Neill Jack")
                string nom_prenom = cbo_membres.SelectedItem.ToString();

                // On vide la ListBox de résultats avant d'afficher les nouveaux coéquipiers
                lbx_coequipiers.Items.Clear();

                if (connec.State != ConnectionState.Open) connec.Open();
                string matriculeSelectionne = "";
                string reqMatricule = "SELECT matricule FROM Membre WHERE nom || ' ' || prenom = @nomPrenom LIMIT 1";

                using (SQLiteCommand cmdMat = new SQLiteCommand(reqMatricule, connec))
                {
                    cmdMat.Parameters.AddWithValue("@nomPrenom", nom_prenom);
                    object result = cmdMat.ExecuteScalar();
                    if (result != null)
                    {
                        matriculeSelectionne = result.ToString();
                    }
                }

                if (string.IsNullOrEmpty(matriculeSelectionne))
                {
                    MessageBox.Show("Impossible de retrouver le matricule de ce membre.");
                    return;
                }
                string req = @"SELECT DISTINCT m.nom as ""Nom"", m.prenom as ""Prénom"", m.matricule as ""Matricule"" 
                               FROM Membre m 
                               LEFT JOIN Militaire mi ON mi.matriculeMembre = m.matricule 
                               LEFT JOIN Civil ci ON ci.matriculeMembre = m.matricule 
                               INNER JOIN Composer co ON co.matriculeMembre = m.matricule 
                               WHERE EXISTS (
                                   SELECT 1 
                                   FROM Composer c2 
                                   WHERE c2.matriculeMembre = @matricule
                                     AND c2.nomPlanete = co.nomPlanete 
                                     AND c2.numeroMission = co.numeroMission
                               ) 
                               AND m.matricule <> @matricule";

                using (SQLiteCommand cmd = new SQLiteCommand(req, connec))
                {
                    cmd.Parameters.AddWithValue("@matricule", matriculeSelectionne);

                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        bool aDesCoequipiers = false;

                        while (reader.Read())
                        {
                            aDesCoequipiers = true;
                            // Index 0 = Nom (m.nom), Index 1 = Prénom (m.prenom), Index 2 = Matricule (m.matricule)
                            string nom = reader.IsDBNull(0) ? "" : reader.GetString(0);
                            string prenom = reader.IsDBNull(1) ? "" : reader.GetString(1);
                            string matricule = reader.IsDBNull(2) ? "" : reader.GetString(2);

                            // Ajout dans la ListBox de résultats
                            lbx_coequipiers.Items.Add(nom + " " + prenom + " [" + matricule + "]");
                            lbx_coequipiers.Visible = true;
                        }
                        btn_valider_membres.Enabled = false;
                        if (cbo_membres.SelectedIndex != -1)
                        {
                            btn_valider_membres.Enabled = true;
                        }

                        if (!aDesCoequipiers)
                        {
                            MessageBox.Show("Ce membre n'a aucun coéquipier sur ses missions passées.");
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void cbo_missiondeplusdedix_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                // On vide la zone d'affichage pour ne pas empiler les textes
                lbx_budget_et_depenses.Items.Clear();

                String selection = cbo_missiondeplusdedix.SelectedItem.ToString();

                // 1. CORRECTION SQL : On utilise "m.budget" et on calcule la somme des dépenses
                String req3 = @"
                    SELECT 
                        m.nomPlanete, 
                        m.numero, 
                        m.budget AS budgetInitial, 
                        IFNULL((SELECT SUM(montant) FROM Depense WHERE nomPlanete = m.nomPlanete AND numeroMission = m.numero), 0) AS depenses
                    FROM Mission m 
                    JOIN Composer c ON m.nomPlanete = c.nomPlanete AND m.numero = c.numeroMission 
                    GROUP BY m.nomPlanete, m.numero, m.budget 
                    HAVING COUNT(c.matriculeMembre) >= 10 
                    AND (m.nomPlanete || ' - Mission #' || m.numero) = @selection";

                using (SQLiteCommand cmd3 = new SQLiteCommand(req3, connec))
                {
                    cmd3.Parameters.AddWithValue("@selection", selection);

                    // 2. CORRECTION : On a supprimé cmd3.ExecuteNonQuery() qui faisait tout planter !
                    using (SQLiteDataReader reader3 = cmd3.ExecuteReader())
                    {
                        if (reader3.Read())
                        {
                            string nomPlanete = reader3.GetString(0);
                            int numeroMission = reader3.GetInt32(1);
                            double budgetInitial = reader3.GetDouble(2);
                            double depenses = reader3.GetDouble(3);
                            double budgetActuel = budgetInitial - depenses;

                            // Affichage de l'état financier
                            lbx_budget_et_depenses.Items.Add($"=== BILAN FINANCIER ===");
                            lbx_budget_et_depenses.Items.Add("Budget initial : " + budgetInitial.ToString("C"));
                            lbx_budget_et_depenses.Items.Add("Total des dépenses : " + depenses.ToString("C"));
                            lbx_budget_et_depenses.Items.Add("Budget actuel (restant) : " + budgetActuel.ToString("C"));
                            lbx_budget_et_depenses.Items.Add("");
                            lbx_budget_et_depenses.Items.Add($"=== LISTE DES DÉPENSES ===");

                            // 3. BONUS (Exigence du prof) : On affiche le détail de chaque dépense
                            string reqDepenses = "SELECT dateD, motif, montant FROM Depense WHERE nomPlanete = @p AND numeroMission = @n";
                            using (SQLiteCommand cmdDep = new SQLiteCommand(reqDepenses, connec))
                            {
                                cmdDep.Parameters.AddWithValue("@p", nomPlanete);
                                cmdDep.Parameters.AddWithValue("@n", numeroMission);
                                using (SQLiteDataReader readerDep = cmdDep.ExecuteReader())
                                {
                                    bool hasDepenses = false;
                                    while (readerDep.Read())
                                    {
                                        hasDepenses = true;
                                        lbx_budget_et_depenses.Items.Add($"{readerDep["dateD"]} | {readerDep["motif"]} -> {readerDep.GetDouble(2):C}");
                                    }

                                    if (!hasDepenses)
                                    {
                                        lbx_budget_et_depenses.Items.Add("Aucune dépense enregistrée pour cette mission.");
                                    }
                                }
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'affichage des budgets : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btn_afficher_planete_Click(object sender, EventArgs e)
        {
            try
            {
                SQLiteConnection connec2 = Connexion.Connec;
                String req4 = @"SELECT P.nom AS nomPlanete, COUNT(M.numero) AS nombre_de_missions 
                FROM Planete P 
                LEFT JOIN Mission M ON P.nom = M.nomPlanete
                GROUP BY P.nom;";

                SQLiteCommand cmd4 = new SQLiteCommand(req4, connec2);
                using (SQLiteDataReader reader4 = cmd4.ExecuteReader())
                {
                    while (reader4.Read())
                    {
                        string nomPlanete = reader4.GetString(0);
                        int nbMissions = reader4.GetInt32(1);
                        lbx_affichage_planete.Items.Add($"{nomPlanete} ({nbMissions} mission(s))");
                    }
                }

                lbx_affichage_planete.Visible = true;
                btn_afficher_planete.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'affichage des planètes : " + ex.Message);
            }
        }

        private void btn_dep_Click(object sender, EventArgs e)
        {
            try
            {
                SQLiteConnection connec = Connexion.Connec;
                String req4 = "SELECT \r\n    (M.nomPlanete || ' - Mission n°' || M.numero) AS [Nom de la mission],\r\n    (D.motif || ' : ' || D.montant || ' €') AS [Dépenses les plus importantes],\r\n    MB.nom AS [Nom du Chef],\r\n    MB.prenom AS [Prénom du Chef]\r\nFROM \r\n    Depense D\r\nINNER JOIN \r\n    Mission M ON D.nomPlanete = M.nomPlanete AND D.numeroMission = M.numero\r\nINNER JOIN \r\n    Membre MB ON M.matriculeChef = MB.matricule\r\nWHERE \r\n    D.montant = (\r\n        SELECT MAX(montant) \r\n        FROM Depense \r\n        WHERE nomPlanete = D.nomPlanete AND numeroMission = D.numeroMission\r\n    );";
                SQLiteCommand cmd2 = new SQLiteCommand(req4, connec);
                using (SQLiteDataReader reader4 = cmd2.ExecuteReader())
                {
                    while (reader4.Read())
                    {
                        string nomMission = reader4.GetString(0);
                        string depenseImportante = reader4.GetString(1);
                        string nomChef = reader4.GetString(2);
                        string prenomChef = reader4.GetString(3);
                        lbx_depenses.Items.Add($"{nomMission} : {depenseImportante} (Chef : {prenomChef} {nomChef})");
                    }
                }
                lbx_depenses.Visible = true;
                btn_dep.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'affichage des dépenses : " + ex.Message);
            }
        }

        private void btn_afficher_argent_Click(object sender, EventArgs e)
        {
            try
            {
                SQLiteConnection connec4 = Connexion.Connec;
                String req5 = @"SELECT 
                    C.nomPlanete AS [Planète],
                    C.numeroMission AS [N° Mission],
                    I.nomCode AS [Nom de code],
                    E.nom AS [Espèce dorigine],
                    SUM(C.sommeVersee) AS [Somme totale reçue]
                FROM 
                    Contact C
                INNER JOIN 
                    Informateur I ON C.nomCodeInformateur = I.nomCode
                INNER JOIN 
                    Espece E ON I.idEspeceEnnemi = E.id
                GROUP BY 
                    C.nomPlanete, C.numeroMission, I.nomCode
                HAVING 
                    [Somme totale reçue] = (
                        SELECT MIN(somme_mission_inf)
                        FROM (
                            SELECT SUM(sommeVersee) AS somme_mission_inf
                            FROM Contact
                            WHERE nomPlanete = C.nomPlanete AND numeroMission = C.numeroMission
                            GROUP BY nomCodeInformateur
                        )
                    );";
                SQLiteCommand cmd5 = new SQLiteCommand(req5, connec4);
                using (SQLiteDataReader reader5 = cmd5.ExecuteReader())
                {
                    while (reader5.Read())
                    {
                        string nomPlanete = reader5.GetString(0);
                        int numeroMission = reader5.GetInt32(1);
                        string nomCode = reader5.GetString(2);
                        string especeOrigine = reader5.GetString(3);
                        double sommeTotale = reader5.GetDouble(4);
                        lbx_argent_percu.Items.Add($"{nomPlanete} - Mission #{numeroMission} : {nomCode} ({especeOrigine}) a reçu {sommeTotale:C}");
                        lbx_argent_percu.Visible = true;
                    }
                }
                btn_afficher_argent.Enabled = false;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'affichage des contacts : " + ex.Message);
            }
        }
    }
}