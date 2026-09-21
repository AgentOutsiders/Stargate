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
using PagePlanet;

namespace Volet2_create_mission
{
    public partial class Form_create_mission : Form
    {
        public Form_create_mission()
        {
            InitializeComponent();
        }

        private void Form_create_mission_Load(object sender, EventArgs e)
        {
            dtm_date_depart.Value = DateTime.Today;
            dtm_date_retour.Value = dtm_date_depart.Value.AddDays(14);
            try
            {
                SQLiteConnection connec = Connexion.Connec;

                // 1. Chargement des planètes
                string req = "SELECT nom FROM Planete";
                SQLiteCommand cmd = new SQLiteCommand(req, connec);
                SQLiteDataReader reader = cmd.ExecuteReader();
                cbo_planetes.Items.Clear();
                while (reader.Read())
                {
                    cbo_planetes.Items.Add(reader["nom"].ToString());
                }
                if (cbo_planetes.Items.Count > 0) cbo_planetes.SelectedIndex = 0;

                cbo_chef.Items.Clear();
                cbo_autre_membre.Items.Clear();

                // 2. Chargement des militaires (Avec le matricule pour la BDD)
                string reqMilitaires = "SELECT m.matricule, m.nom, m.prenom, mi.grade FROM Membre m INNER JOIN Militaire mi ON mi.matriculeMembre = m.matricule GROUP BY m.matricule, m.nom, m.prenom, mi.grade;";
                SQLiteCommand cmdMilitaire = new SQLiteCommand(reqMilitaires, connec);
                SQLiteDataReader readerMilitaire = cmdMilitaire.ExecuteReader();
                while (readerMilitaire.Read())
                {
                    string nom_complet = $"{readerMilitaire["matricule"]} - {readerMilitaire["nom"]} {readerMilitaire["prenom"]} ({readerMilitaire["grade"]})";
                    cbo_chef.Items.Add(nom_complet);
                    cbo_autre_membre.Items.Add(nom_complet);
                }
                readerMilitaire.Close();

                // 3. Chargement des civils
                string reqCivils = "SELECT m.matricule, m.nom, m.prenom, ci.specialite FROM Membre m INNER JOIN Civil ci ON ci.matriculeMembre = m.matricule GROUP BY m.matricule, m.nom, m.prenom, ci.specialite;";
                SQLiteCommand cmdCivil = new SQLiteCommand(reqCivils, connec);
                SQLiteDataReader readerCivil = cmdCivil.ExecuteReader();
                while (readerCivil.Read())
                {
                    string nom_complet = $"{readerCivil["matricule"]} - {readerCivil["nom"]} {readerCivil["prenom"]} ({readerCivil["specialite"]})";
                    cbo_autre_membre.Items.Add(nom_complet);
                }
                readerCivil.Close();

                if (cbo_chef.Items.Count > 0) cbo_chef.SelectedIndex = 0;
                if (cbo_autre_membre.Items.Count > 0) cbo_autre_membre.SelectedIndex = 0;

                if (string.IsNullOrEmpty(tbx_obj_databaz.Text))
                {
                    tbx_obj_databaz.Text = "0";
                    tbx_budget.Text = "0";
                }

                // 4. CORRECTION CRITIQUE : Chargement STRICTEMENT des ennemis (avec leur ID)
                cbo_ennemies.Items.Clear();
                string reqEnnemis = "SELECT e.id, e.nom, e.couleur FROM Espece e INNER JOIN Ennemi en ON e.id = en.idEspece";
                SQLiteCommand cmdEnnemis = new SQLiteCommand(reqEnnemis, connec);
                SQLiteDataReader readerEnnemis = cmdEnnemis.ExecuteReader();
                while (readerEnnemis.Read())
                {
                    cbo_ennemies.Items.Add($"{readerEnnemis["id"]} - {readerEnnemis["nom"]} ({readerEnnemis["couleur"]})");
                }
                if (cbo_ennemies.Items.Count > 0) cbo_ennemies.SelectedIndex = 0;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des données : " + ex.Message);
            }
        }

        private void btn_valider_planete_Click(object sender, EventArgs e)
        {
            string nom_planete = cbo_planetes.SelectedItem.ToString();
            lbl_recap_planete.Text = "Planète sélectionnée : " + nom_planete;
            lbl_recap_planete.Visible = true;
        }

        // Astuce : On redirige ce bouton fantôme vers la vraie méthode pour ne pas casser le Designer
        private void btn_valider_mission_Click(object sender, EventArgs e)
        {
            btn_tout_valid_Click(sender, e);
        }

        private void btn_tout_valid_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Vérifications de base
                if (cbo_planetes.SelectedItem == null || cbo_chef.SelectedItem == null || string.IsNullOrWhiteSpace(tbx_obj_databaz.Text) || string.IsNullOrWhiteSpace(tbx_budget.Text) || string.IsNullOrWhiteSpace(tbx_feuille_de_route.Text))
                {
                    MessageBox.Show("Veuillez remplir tous les champs obligatoires.", "Champs manquants", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                string matriculeChef = cbo_chef.SelectedItem.ToString().Split('-')[0].Trim();
                string dateDepartStr = dtm_date_depart.Value.ToString("yyyy-MM-dd");
                string dateRetourStr = dtm_date_retour.Value.ToString("yyyy-MM-dd");

                // --------------------------------------------------------
                // VÉRIFICATION 1 : LE CHEF EST-IL DANS LA LISTE EN BAS ?
                // --------------------------------------------------------
                foreach (var item in lbx_memb_ajout.Items)
                {
                    string matriculeMembre = item.ToString().Split('-')[0].Trim();
                    if (matriculeMembre == matriculeChef)
                    {
                        MessageBox.Show("Erreur : Le chef de mission est déjà présent dans la liste de l'équipage en bas !\n\nVeuillez le supprimer de la liste.", "Doublon détecté", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        return;
                    }
                }

                // --------------------------------------------------------
                // VÉRIFICATION 2 : LE CHEF EST-IL DÉJÀ PRIS SUR UNE AUTRE MISSION ?
                // --------------------------------------------------------
                if (!EstMembreDisponible(matriculeChef, dateDepartStr, dateRetourStr))
                {
                    MessageBox.Show($"Impossible de valider : Le chef sélectionné ({matriculeChef}) est déjà affecté à une autre mission durant cette même période !", "Membre indisponible", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // --------------------------------------------------------
                // VÉRIFICATION 3 : L'ÉQUIPAGE EST-IL DÉJÀ PRIS SUR UNE AUTRE MISSION ?
                // --------------------------------------------------------
                foreach (var item in lbx_memb_ajout.Items)
                {
                    string matriculeMembre = item.ToString().Split('-')[0].Trim();
                    if (!EstMembreDisponible(matriculeMembre, dateDepartStr, dateRetourStr))
                    {
                        MessageBox.Show($"Impossible de valider : Le membre de l'équipage '{matriculeMembre}' est déjà affecté à une autre mission durant cette même période !", "Membre indisponible", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        return;
                    }
                }

                string planete = cbo_planetes.SelectedItem.ToString();
                int numero_mission = 1;

                // 2. Calcul du numéro de mission auto-incrémenté
                string sqlMax = "SELECT MAX(numero) FROM Mission WHERE nomPlanete = @p";
                // ... LA SUITE DE TON CODE RESTE EXACTEMENT PAREILLE (using cmdMax, puis la Transaction, etc.)
                // ... (GARDE LE RESTE DE TON CODE INTACT JUSQU'À LA FIN DE LA MÉTHODE)
                using (SQLiteCommand cmdMax = new SQLiteCommand(sqlMax, Connexion.Connec))
                {
                    cmdMax.Parameters.AddWithValue("@p", planete);
                    object result = cmdMax.ExecuteScalar();
                    if (result != DBNull.Value && result != null)
                    {
                        numero_mission = Convert.ToInt32(result) + 1;
                    }
                }

                int totalMembres = lbx_memb_ajout.Items.Count + 1; // +1 pour le chef

                // ----------------------------------------------------------------------
                // 3. LA TRANSACTION MAGIQUE : SAUVEGARDE DE TOUTE LA MISSION EN UNE FOIS
                // ----------------------------------------------------------------------
                using (SQLiteTransaction transaction = Connexion.Connec.BeginTransaction())
                {
                    // A. Insertion de la Mission
                    string reqMission = @"INSERT INTO Mission (nomPlanete, numero, nbMembreRequis, dateDepart, dateRetour, matriculeChef, feuilleDeRoute, objectifDatabaz, budget) 
                                          VALUES (@p, @n, @nb, @dd, @dr, @chef, @fdr, @obj, @bud)";
                    using (SQLiteCommand cmdMission = new SQLiteCommand(reqMission, Connexion.Connec, transaction))
                    {
                        cmdMission.Parameters.AddWithValue("@p", planete);
                        cmdMission.Parameters.AddWithValue("@n", numero_mission);
                        cmdMission.Parameters.AddWithValue("@nb", totalMembres);
                        cmdMission.Parameters.AddWithValue("@dd", dtm_date_depart.Value.ToString("yyyy-MM-dd"));
                        cmdMission.Parameters.AddWithValue("@dr", dtm_date_retour.Value.ToString("yyyy-MM-dd"));
                        cmdMission.Parameters.AddWithValue("@chef", matriculeChef);
                        cmdMission.Parameters.AddWithValue("@fdr", tbx_feuille_de_route.Text);
                        cmdMission.Parameters.AddWithValue("@obj", int.Parse(tbx_obj_databaz.Text));
                        cmdMission.Parameters.AddWithValue("@bud", decimal.Parse(tbx_budget.Text));
                        cmdMission.ExecuteNonQuery();
                    }

                    // B. Insertion de l'équipage (Composer) - On commence par le chef
                    string reqComposer = "INSERT INTO Composer (nomPlanete, numeroMission, matriculeMembre) VALUES (@p, @n, @mat)";
                    using (SQLiteCommand cmdChef = new SQLiteCommand(reqComposer, Connexion.Connec, transaction))
                    {
                        cmdChef.Parameters.AddWithValue("@p", planete);
                        cmdChef.Parameters.AddWithValue("@n", numero_mission);
                        cmdChef.Parameters.AddWithValue("@mat", matriculeChef);
                        cmdChef.ExecuteNonQuery();
                    }

                    // On ajoute le reste de l'équipage
                    foreach (var item in lbx_memb_ajout.Items)
                    {
                        string matriculeMembre = item.ToString().Split('-')[0].Trim();
                        using (SQLiteCommand cmdMembre = new SQLiteCommand(reqComposer, Connexion.Connec, transaction))
                        {
                            cmdMembre.Parameters.AddWithValue("@p", planete);
                            cmdMembre.Parameters.AddWithValue("@n", numero_mission);
                            cmdMembre.Parameters.AddWithValue("@mat", matriculeMembre);
                            cmdMembre.ExecuteNonQuery();
                        }
                    }

                    // C. Insertion des captures (ObjectifCapture)
                    string reqCapture = "INSERT INTO ObjectifCapture (nomPlanete, numeroMission, idEspeceEnnemi, objectif) VALUES (@p, @n, @idEsp, @obj)";
                    foreach (var item in lbx_captures.Items)
                    {
                        // Ex: "4 - hainihC (Bleu) : 10" -> On extrait le 4 et le 10
                        string idEspece = item.ToString().Split('-')[0].Trim();
                        string nombre = item.ToString().Split(':')[1].Trim();

                        using (SQLiteCommand cmdCap = new SQLiteCommand(reqCapture, Connexion.Connec, transaction))
                        {
                            cmdCap.Parameters.AddWithValue("@p", planete);
                            cmdCap.Parameters.AddWithValue("@n", numero_mission);
                            cmdCap.Parameters.AddWithValue("@idEsp", int.Parse(idEspece));
                            cmdCap.Parameters.AddWithValue("@obj", int.Parse(nombre));
                            cmdCap.ExecuteNonQuery();
                        }
                    }

                    // D. Validation finale : Tout est parfait, on écrit dans Stargate.db !
                    transaction.Commit();
                }

                MessageBox.Show($"Mission '{planete}' N°{numero_mission} créée avec succès avec son équipage ({totalMembres} pers.) et ses objectifs !", "Mission validée", MessageBoxButtons.OK, MessageBoxIcon.Information);

                // 4. MISE À JOUR DE LA PAGE DES PLANÈTES (En arrière-plan)
                RafraichirAffichageApresAjout();

                // 5. On vide le formulaire pour être prêt pour la prochaine
                btn_tout_annuler_Click(null, null);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'enregistrement de la mission : " + ex.Message, "Erreur de base de données", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void RafraichirAffichageApresAjout()
        {
            try
            {
                // 1. Recharger la table PLANÈTE en RAM
                if (appliPandora.MesDatas.DsGlobal != null && appliPandora.MesDatas.DsGlobal.Tables.Contains("Planete"))
                {
                    appliPandora.MesDatas.DsGlobal.Tables["Planete"].Clear();
                    string queryPlanete = @"
                        SELECT 
                            p.nom AS 'Planète',
                            p.temperature AS 'Temp',
                            p.gravite AS 'Gravité',
                            p.dataBazON AS 'DataBaz',
                            (SELECT GROUP_CONCAT(e.nom) FROM Habiter h JOIN Espece e ON h.idEspece = e.id WHERE h.nomPlanete = p.nom) AS 'IDs Espèces',
                            (SELECT GROUP_CONCAT(h.pourcentage) FROM Habiter h WHERE h.nomPlanete = p.nom) AS 'Pourcentages',
                            (SELECT GROUP_CONCAT(m.numero) FROM Mission m WHERE m.nomPlanete = p.nom) AS 'N° Missions',
                            (SELECT GROUP_CONCAT(CASE WHEN a.idEspece IS NOT NULL THEN 'allie' WHEN en.idEspece IS NOT NULL THEN 'ennemi' ELSE 'inconnu' END) FROM Habiter h LEFT JOIN Allie a ON h.idEspece = a.idEspece LEFT JOIN Ennemi en ON h.idEspece = en.idEspece WHERE h.nomPlanete = p.nom) AS 'Types'
                        FROM Planete p";

                    using (SQLiteDataAdapter daPlanetes = new SQLiteDataAdapter(queryPlanete, appliPandora.Connexion.Connec))
                    {
                        daPlanetes.Fill(appliPandora.MesDatas.DsGlobal, "Planete");
                    }
                }

                // 2. Recharger la table TABLEAU DE BORD en RAM
                if (appliPandora.MesDatas.DsGlobal != null && appliPandora.MesDatas.DsGlobal.Tables.Contains("ToutesLesMissions"))
                {
                    appliPandora.MesDatas.DsGlobal.Tables["ToutesLesMissions"].Clear();
                    string queryMissions = @"
                        SELECT 
                            m.numero,
                            m.nomPlanete, 
                            m.budget, 
                            m.dateDepart, 
                            m.dateRetour, 
                            m.feuilleDeRoute, 
                            (mb.prenom || ' ' || mb.nom) AS nomChef
                        FROM Mission m
                        INNER JOIN Membre mb ON m.matriculeChef = mb.matricule";

                    using (SQLiteDataAdapter daMissions = new SQLiteDataAdapter(queryMissions, appliPandora.Connexion.Connec))
                    {
                        daMissions.Fill(appliPandora.MesDatas.DsGlobal, "ToutesLesMissions");
                    }
                }

                // 3. Forcer la mise à jour visuelle du fond
                Form formPrincipal = Application.OpenForms["FormPrincipal"];
                if (formPrincipal != null)
                {
                    Control[] trouves = formPrincipal.Controls.Find("panelUCO", true);
                    if (trouves.Length > 0 && trouves[0] is Panel panelUco)
                    {
                        foreach (Control c in panelUco.Controls)
                        {
                            if (c is PagePlanet.ucoPagePlanet pagePlanet)
                            {
                                pagePlanet.RechargerPlanetes();
                            }
                            else if (c.GetType().Name == "ucoPageTableauBord")
                            {
                                // Astuce WinForms pour forcer le DataGridView à se redessiner
                                c.Hide();
                                c.Show();
                                c.Refresh();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Mission enregistrée avec succès, mais l'actualisation visuelle a rencontré une erreur : " + ex.Message, "Problème d'affichage", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btn_ajouter_membre_Click(object sender, EventArgs e)
        {
            if (cbo_autre_membre.SelectedItem != null)
            {
                string membre = cbo_autre_membre.SelectedItem.ToString();
                lbx_memb_ajout.Items.Add(membre);
                cbo_autre_membre.Items.Remove(membre);
            }
        }

        private void btn_supprimer_memb_Click(object sender, EventArgs e)
        {
            if (lbx_memb_ajout.SelectedItem != null)
            {
                string membre = lbx_memb_ajout.SelectedItem.ToString();
                cbo_autre_membre.Items.Add(membre);
                lbx_memb_ajout.Items.Remove(membre);
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un membre à supprimer.");
            }
        }

        private void btn_valid_memb_Click(object sender, EventArgs e)
        {
            if (cbo_chef.SelectedItem == null)
            {
                MessageBox.Show("Veuillez sélectionner un chef de mission.");
                return;
            }
            if (lbx_memb_ajout.Items.Count == 0)
            {
                MessageBox.Show("Veuillez ajouter au moins un membre à la mission.");
                return;
            }
            string chef = cbo_chef.SelectedItem.ToString();
            List<string> membres = new List<string>();
            foreach (var item in lbx_memb_ajout.Items)
            {
                membres.Add(item.ToString());
            }
            MessageBox.Show("Chef de mission : " + chef + "\nMembres de la mission : " + string.Join(", ", membres));

            if (lbx_memb_ajout.Items.Count >= 60)
            {
                MessageBox.Show("Le nombre maximum de membres par mission est de 60.");
            }
        }

        private void btn_vali_chef_Click(object sender, EventArgs e)
        {
            if (cbo_chef.SelectedItem != null)
            {
                string chef = cbo_chef.SelectedItem.ToString();
                cbo_autre_membre.Items.Remove(chef);
                MessageBox.Show("Chef de mission validé !");
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner un chef de mission.");
            }
        }

        private void btn_ajout_ennemi_Click(object sender, EventArgs e)
        {
            if (cbo_ennemies.SelectedItem != null)
            {
                string ennemi = cbo_ennemies.SelectedItem.ToString();
                string nombreEnnemi = tbx_nb_captures.Text;
                if (string.IsNullOrEmpty(nombreEnnemi) || !int.TryParse(nombreEnnemi, out int nbEnnemi) || nbEnnemi < 0)
                {
                    MessageBox.Show("Veuillez entrer un nombre d'espèces valide.");
                    return;
                }
                lbx_captures.Items.Add(ennemi + " : " + nombreEnnemi);
                cbo_ennemies.Items.Remove(ennemi);
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une espèce à ajouter.");
            }
        }

        private void btn_supprimer_capture_Click(object sender, EventArgs e)
        {
            if (lbx_captures.SelectedItem != null)
            {
                // On récupère "ID - Nom (Couleur)" situé avant les deux-points ":"
                string ennemi = lbx_captures.SelectedItem.ToString().Split(':')[0].Trim();
                cbo_ennemies.Items.Add(ennemi);
                lbx_captures.Items.Remove(lbx_captures.SelectedItem);
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une espèce à supprimer.");
            }
        }

        // MÉTHODE QUI VÉRIFIE SI UN MEMBRE EST DÉJÀ EN MISSION SUR CES DATES
        private bool EstMembreDisponible(string matricule, string dateDepartNouvelle, string dateRetourNouvelle)
        {
            string req = @"
                SELECT COUNT(*) 
                FROM Composer c
                INNER JOIN Mission m ON c.nomPlanete = m.nomPlanete AND c.numeroMission = m.numero
                WHERE c.matriculeMembre = @mat
                AND (
                    (m.dateDepart <= @dr AND m.dateRetour >= @dd)
                )";

            using (SQLiteCommand cmd = new SQLiteCommand(req, Connexion.Connec))
            {
                cmd.Parameters.AddWithValue("@mat", matricule);
                cmd.Parameters.AddWithValue("@dd", dateDepartNouvelle);
                cmd.Parameters.AddWithValue("@dr", dateRetourNouvelle);

                int nombreMissionsEnMemeTemps = Convert.ToInt32(cmd.ExecuteScalar());

                // S'il y a 0 mission en même temps, il est disponible (true). Sinon, il est pris (false).
                return nombreMissionsEnMemeTemps == 0;
            }
        }

        private void btn_tout_annuler_Click(object sender, EventArgs e)
        {
            tbx_obj_databaz.Text = "0";
            tbx_budget.Text = "0";
            tbx_feuille_de_route.Text = "";
            dtm_date_retour.Value = DateTime.Now.AddDays(14);
            dtm_date_depart.Value = DateTime.Now;
            lbx_captures.Items.Clear();
            lbx_memb_ajout.Items.Clear();

            // Relance le Load pour remettre les listes déroulantes (aliens, équipage) à zéro
            Form_create_mission_Load(null, null);
        }

        private void tbx_feuille_de_route_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar != (char)Keys.Back && !char.IsLetterOrDigit(e.KeyChar) && !char.IsPunctuation(e.KeyChar) && !char.IsWhiteSpace(e.KeyChar))
            {
                MessageBox.Show("La feuille de route ne peut contenir que des lettres, des chiffres, de la ponctuation et des espaces.");
                e.Handled = true;
            }
            if (tbx_feuille_de_route.Text.Length >= 255 && e.KeyChar != (char)Keys.Back)
            {
                MessageBox.Show("La feuille de route ne peut pas dépasser 255 caractères.");
                e.Handled = true;
            }
        }

        private void dtm_date_depart_ValueChanged(object sender, EventArgs e)
        {
            if (dtm_date_depart.Value > dtm_date_retour.Value)
            {
                MessageBox.Show("La date de départ ne peut pas être postérieure à la date de retour.");
                dtm_date_depart.Value = dtm_date_retour.Value;
            }
            if (dtm_date_depart.Value < DateTime.Today)
            {
                MessageBox.Show("La date de départ ne peut pas être antérieure à aujourd'hui.");
                dtm_date_depart.Value = DateTime.Today;
            }
        }

        private void dtm_date_retour_ValueChanged(object sender, EventArgs e)
        {
            if (dtm_date_retour.Value < dtm_date_depart.Value)
            {
                MessageBox.Show("La date de retour ne peut pas être antérieure à la date de départ.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtm_date_retour.Value = dtm_date_depart.Value;
            }

            DateTime dateMaximum = DateTime.Today.AddYears(50);
            if (dtm_date_retour.Value > dateMaximum)
            {
                MessageBox.Show($"La date de retour ne peut pas dépasser 50 ans à partir d'aujourd'hui. (Max : {dateMaximum.ToShortDateString()})", "Date limite", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                dtm_date_retour.Value = dateMaximum;
            }
        }

        private void tbx_obj_databaz_TextChanged(object sender, EventArgs e)
        {
            // 1. On bloque tout ce qui n'est pas un chiffre (lettres, symboles, etc.)
            if (System.Text.RegularExpressions.Regex.IsMatch(tbx_obj_databaz.Text, "[^0-9]"))
            {
                // On remplace les caractères interdits par du vide
                tbx_obj_databaz.Text = System.Text.RegularExpressions.Regex.Replace(tbx_obj_databaz.Text, "[^0-9]", "");
                // On remet le curseur de la souris tout à la fin pour ne pas gêner la saisie
                tbx_obj_databaz.SelectionStart = tbx_obj_databaz.Text.Length;
            }

            // 2. On garde ta vérification anti-négatif
            if (int.TryParse(tbx_obj_databaz.Text, out int objDatabaz))
            {
                if (objDatabaz < 0)
                {
                    MessageBox.Show("L'objectif de Databaz ne peut pas être négatif.", "Valeur invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbx_obj_databaz.Text = "0";
                }
            }
        }

        private void tbx_budget_TextChanged(object sender, EventArgs e)
        {
            // 1. On bloque tout ce qui n'est pas un chiffre
            if (System.Text.RegularExpressions.Regex.IsMatch(tbx_budget.Text, "[^0-9]"))
            {
                tbx_budget.Text = System.Text.RegularExpressions.Regex.Replace(tbx_budget.Text, "[^0-9]", "");
                tbx_budget.SelectionStart = tbx_budget.Text.Length;
            }

            // 2. On garde ta vérification anti-négatif
            if (int.TryParse(tbx_budget.Text, out int budget))
            {
                if (budget < 0)
                {
                    MessageBox.Show("Le budget ne peut pas être négatif.", "Valeur invalide", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    tbx_budget.Text = "0";
                }
            }
        }

        // On garde ces méthodes VIDES pour que le Designer Visual Studio ne plante pas, 
        // vu que tu as supprimé tbx_nb_membres de ton interface graphique !
        private void tbx_nb_membres_KeyPress(object sender, KeyPressEventArgs e) { }
        private void tbx_nb_membres_TextChanged(object sender, EventArgs e) { }
    }
}