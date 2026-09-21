using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using appliPandora;
using System.Data.SQLite;
using PageAlien;
using PagePlanet;
using PageStatistique;
using PageTableauBord;

namespace Volet1
{
    public partial class FormPrincipal : Form
    {
        public FormPrincipal()
        {
            InitializeComponent();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            SQLiteConnection connec = Connexion.Connec;

            // 1. Chargement des Missions (avec feuilleDeRoute)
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
            SQLiteDataAdapter daMissions = new SQLiteDataAdapter(queryMissions, connec);
            daMissions.Fill(MesDatas.DsGlobal, "ToutesLesMissions");

            // 2. Chargement des Membres
            string queryMembres = "SELECT * FROM Membre";
            SQLiteDataAdapter daMembres = new SQLiteDataAdapter(queryMembres, connec);
            daMembres.Fill(MesDatas.DsGlobal, "Membre");

            // 3. NOUVEAU : Chargement de la table de liaison Composer pour le Trombinoscope
            string queryComposer = "SELECT nomPlanete, numeroMission, matriculeMembre FROM Composer";
            SQLiteDataAdapter daComposer = new SQLiteDataAdapter(queryComposer, connec);
            daComposer.Fill(MesDatas.DsGlobal, "Composer");


            // [Le reste de ton code pour les planètes, aliens et informateurs ne change pas...]
            try
            {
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
                SQLiteDataAdapter daPlanetes = new SQLiteDataAdapter(queryPlanete, connec);
                daPlanetes.Fill(MesDatas.DsGlobal, "Planete");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur SQL lors du chargement des planètes : " + ex.Message);
            }

            SQLiteDataAdapter daEspeces = new SQLiteDataAdapter("SELECT * FROM Espece", connec);
            daEspeces.Fill(MesDatas.DsGlobal, "Espece");

            string queryAliens = @"
                SELECT Espece.nom, Espece.couleur, Allie.datePremierContact, Allie.degreBienveillance, Allie.instrumentMusique, Ennemi.typeArme, Ennemi.degreAgressivite
                FROM Espece
                LEFT JOIN Allie ON Espece.id = Allie.idEspece
                LEFT JOIN Ennemi ON Espece.id = Ennemi.idEspece";
            SQLiteDataAdapter da = new SQLiteDataAdapter(queryAliens, connec);
            da.Fill(MesDatas.DsGlobal, "TousLesAliens");

            string queryBudgetInformateur = @"
                SELECT m.nomPlanete, m.numero AS numeroMission, m.budget, i.nom AS codeInformateur, i.nomCode AS nomInformateur, c.dateC AS dateContact, c.sommeVersee
                FROM Mission m
                LEFT JOIN Contact c ON m.nomPlanete = c.nomPlanete AND m.numero = c.numeroMission
                LEFT JOIN Informateur i ON c.nomCodeInformateur = i.nomCode";
            SQLiteDataAdapter daBudgetInfo = new SQLiteDataAdapter(queryBudgetInformateur, connec);
            daBudgetInfo.Fill(MesDatas.DsGlobal, "BudgetInformateur");

            // Ajout d'une sécurité pour la table Contact (utilisée pour le calcul de ton solde)
            SQLiteDataAdapter daContactsBrute = new SQLiteDataAdapter("SELECT * FROM Contact", connec);
            daContactsBrute.Fill(MesDatas.DsGlobal, "Contact");

            //objectif mission
            string queryObjectifs = @"
                SELECT 
                    m.nomPlanete,
                    m.numero AS numeroMission,
                    m.objectifDatabaz AS quantiteDatabazAObtenir,
                    o.objectif AS nombreEspecesACapturer,
                    e.nom AS nomEspeceACapturer
                FROM Mission m
                LEFT JOIN ObjectifCapture o ON m.nomPlanete = o.nomPlanete AND m.numero = o.numeroMission
                LEFT JOIN Espece e ON o.idEspeceEnnemi = e.id";

            SQLiteDataAdapter daObjectifs = new SQLiteDataAdapter(queryObjectifs, connec);
            daObjectifs.Fill(MesDatas.DsGlobal, "ObjectifsMission");

            //ajout informateur
            SQLiteDataAdapter daTousLesInformateurs = new SQLiteDataAdapter("SELECT * FROM Informateur", connec);
            daTousLesInformateurs.Fill(MesDatas.DsGlobal, "Informateur");

            //depense mission
            // Chargement de la structure des dépenses brutes
            SQLiteDataAdapter daDepenses = new SQLiteDataAdapter("SELECT * FROM Depense", connec);
            daDepenses.Fill(MesDatas.DsGlobal, "Depense");

            // Chargement des types de dépenses (pour avoir les libellés de 3 et 4)
            SQLiteDataAdapter daTypeDepense = new SQLiteDataAdapter("SELECT * FROM TypeDepense", connec);
            daTypeDepense.Fill(MesDatas.DsGlobal, "TypeDepense");

            SQLiteDataAdapter daEspece = new SQLiteDataAdapter("SELECT * FROM Espece", connec);
            daEspece.Fill(MesDatas.DsGlobal, "Espece");

            SQLiteDataAdapter daCapturer = new SQLiteDataAdapter("SELECT * FROM Capturer", connec);
            daCapturer.Fill(MesDatas.DsGlobal, "Capturer");

            SQLiteDataAdapter daJournal = new SQLiteDataAdapter("SELECT * FROM JournalDeBord", connec);
            daJournal.Fill(MesDatas.DsGlobal, "JournalDeBord");
        }

        public void RetirerUCO()
        {
            foreach (Control c in panelUCO.Controls)
            {
                if (c is UserControl)
                {
                    panelUCO.Controls.Remove(c);
                }
            }
        }

        private void rdbPageAlien_CheckedChanged(object sender, EventArgs e)
        {
            if(rdbPageAlien.Checked)
            {
                RetirerUCO();
                ucoPageAlien pageAlien = new ucoPageAlien();
                pageAlien.Dock = DockStyle.Fill;
                panelUCO.Controls.Add(pageAlien);
            }
        }

        private void rdbTableauBord_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbTableauBord.Checked)
            {
                RetirerUCO();
                ucoPageTableauBord tableauBord = new ucoPageTableauBord();
                tableauBord.Dock = DockStyle.Fill;
                panelUCO.Controls.Add(tableauBord);
            }
        }

        private void rdbPagePlanete_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbPagePlanete.Checked)
            {
                RetirerUCO();
                ucoPagePlanet pagePlanete = new ucoPagePlanet();
                pagePlanete.Dock = DockStyle.Fill;
                panelUCO.Controls.Add(pagePlanete);
            }
        }

        private void rdbPageStatistique_CheckedChanged(object sender, EventArgs e)
        {
            if (rdbPageStatistique.Checked)
            {
                RetirerUCO();
                ucoPageStatistique pageStatistique = new ucoPageStatistique();
                pageStatistique.Dock = DockStyle.Fill;
                panelUCO.Controls.Add(pageStatistique);
            }
        }

        private void panelUCO_Paint(object sender, PaintEventArgs e)
        {

        }
    }
}
