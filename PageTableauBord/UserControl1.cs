using System;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using appliPandora;      // Pour accéder à MesDatas
using CarteMission;      // Pour accéder à ucoCarteMission
using login;

namespace PageTableauBord
{
    public partial class ucoPageTableauBord : UserControl
    {
        public ucoPageTableauBord()
        {
            InitializeComponent();
        }

        private void ucoPageTableauBord_Load(object sender, EventArgs e)
        {
            // Configuration du FlowLayoutPanel pour le défilement automatique
            flpMission.AutoScroll = true;
            flpMission.WrapContents = true;
            flpMission.FlowDirection = FlowDirection.LeftToRight;

            try
            {
                RemplirFlowLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des missions : " + ex.Message);
            }
        }

        private void RemplirFlowLayout()
        {
            // 1. On vide le panel avant de le remplir
            flpMission.Controls.Clear();

            // 2. Sécurité : on vérifie que les données ont bien été chargées dans le DataSet global
            // Note : Assure-toi d'avoir rempli cette table "ToutesLesMissions" quelque part dans ton code
            // (exactement comme tu l'as fait pour "TousLesAliens").
            if (MesDatas.DsGlobal.Tables["ToutesLesMissions"] == null)
            {
                MessageBox.Show("Aucune donnée de mission trouvée en mémoire.");
                return;
            }

            // 3. Parcours des missions stockées en mémoire
            foreach (DataRow ligneMission in MesDatas.DsGlobal.Tables["ToutesLesMissions"].Rows)
            {
                // Récupération des données (j'adapte les noms des colonnes selon ta base SQLite Stargate)
                int num = Convert.ToInt32(ligneMission["numero"]);
                string planet = ligneMission["nomPlanete"].ToString();

                // On vérifie si la valeur est nulle dans la base (DBNull)
                string budget = ligneMission["budget"] != DBNull.Value ? ligneMission["budget"].ToString() + " €" : "Inconnu";
                string dateDeb = ligneMission["dateDepart"] != DBNull.Value ? ligneMission["dateDepart"].ToString() : "N/A";
                string dateFin = ligneMission["dateRetour"] != DBNull.Value ? ligneMission["dateRetour"].ToString() : "N/A";

                // Idéalement, ta requête SQL devrait faire un JOIN avec la table Membre pour avoir Nom/Prénom
                string chef = ligneMission["nomChef"].ToString();
                // 4. Création de la carte Mission
                // Utilisation de ton constructeur : ucoCarteMission(int num, string planet, string budget, string dateDeb, string dateFin, string chef)
                ucoCarteMission carte = new ucoCarteMission(num, planet, budget, dateDeb, dateFin, chef);
                // 6. Ajout de la carte au FlowLayoutPanel
                flpMission.Controls.Add(carte);
            }
        }

        private void btnAjouterMission_Click(object sender, EventArgs e)
        {
            Form_identif form_Identif = new Form_identif();
            form_Identif.ShowDialog();
        }
    }
}