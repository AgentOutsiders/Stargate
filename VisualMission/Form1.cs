using appliPandora;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ucoNewContact;
using PageJournal;
using ucoNewDepence;
using ucoNewCapture;
using ucoNewEvent;

namespace VisualMission
{
    public partial class formMission : Form
    {
        private string _planeteRecus;
        private int _numeroMissionRecus;

        public formMission(string planeteRecus, int numeroMissionRecus)
        {
            InitializeComponent();
            _planeteRecus = planeteRecus;
            _numeroMissionRecus = numeroMissionRecus;
        }

        public formMission()
        {
            InitializeComponent();
        }

        private void btnNewContact_Click(object sender, EventArgs e)
        {
            if (MesDatas.DsGlobal == null || MesDatas.DsGlobal.Tables["BudgetInformateur"] == null)
            {
                MessageBox.Show("Erreur : Les données ne sont pas prêtes dans le DataSet !");
                return;
            }
            IsDigit ucoContact = new IsDigit(_planeteRecus, _numeroMissionRecus, MesDatas.DsGlobal);
            ucoContact.Tag = this;

            ucoContact.Dock = DockStyle.Fill;
            grpResultEdition.Controls.Clear();
            grpResultEdition.Controls.Add(ucoContact);
            ucoContact.BringToFront();
        }

        private void formMission_Load(object sender, EventArgs e) { }

        void ChargerImageErreur(string cheminErreur)
        {
            if (System.IO.File.Exists(cheminErreur))
            {
                pictureBox1.Image = Image.FromFile(cheminErreur);
            }
            else
            {
                pictureBox1.Image = null;
                lblPictureError.Visible = true;
            }
        }

        private void formMission_Load_1(object sender, EventArgs e)
        {
            lblPictureError.Visible = false;
            pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;

            string cheminImage = @"img\" + _planeteRecus + ".jpg";
            string cheminErreur = @"img\Error.png";

            if (System.IO.File.Exists(cheminImage))
            {
                try
                {
                    pictureBox1.Image = Image.FromFile(cheminImage);
                }
                catch (Exception)
                {
                    ChargerImageErreur(cheminErreur);
                }
            }
            else
            {
                ChargerImageErreur(cheminErreur);
            }

            if (MesDatas.DsGlobal == null || MesDatas.DsGlobal.Tables["ToutesLesMissions"] == null)
            {
                MessageBox.Show("Erreur : Impossible de charger les détails de la mission (Données introuvables).",
                                "Erreur de chargement", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow[] lignesMission = MesDatas.DsGlobal.Tables["ToutesLesMissions"]
                .Select($"nomPlanete = '{_planeteRecus}' AND numero = {_numeroMissionRecus}");

            if (lignesMission.Length > 0)
            {
                DataRow ligneActuelle = lignesMission[0];

                DateTime dateDepart = Convert.ToDateTime(ligneActuelle["dateDepart"]);
                string dateFinStr = "En cours";
                if (ligneActuelle["dateRetour"] != DBNull.Value)
                {
                    dateFinStr = Convert.ToDateTime(ligneActuelle["dateRetour"]).ToShortDateString();
                }

                lblNomMission.Text = $"Mission {_numeroMissionRecus} — {ligneActuelle["nomPlanete"]}";
                lblMissionDepart.Text = dateDepart.ToShortDateString();
                lblMissionFin.Text = dateFinStr;

                if (ligneActuelle["feuilleDeRoute"] != DBNull.Value)
                {
                    rtbFeuilledeRoute.Text = ligneActuelle["feuilleDeRoute"].ToString();
                }
                else
                {
                    rtbFeuilledeRoute.Text = "Aucune feuille de route n'a été rédigée pour cette mission.";
                }

                CalculerEtAfficherBudget();
                RemplirTrombinoscope();
                AfficherObjectifs();
            }
            else
            {
                MessageBox.Show("Aucune donnée correspondante n'a été trouvée pour cette mission.",
                                "Mission introuvable", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        public void CalculerEtAfficherBudget()
        {
            DataRow[] lignesMission = MesDatas.DsGlobal.Tables["ToutesLesMissions"]
                .Select($"nomPlanete = '{_planeteRecus}' AND numero = {_numeroMissionRecus}");

            if (lignesMission.Length > 0)
            {
                DataRow ligneActuelle = lignesMission[0];
                double budgetTotal = Convert.ToDouble(ligneActuelle["budget"]);

                double totalDepenses = 0;
                double totalContacts = 0;

                // 1. Somme des dépenses matérielles (Table Depense)
                if (MesDatas.DsGlobal.Tables["Depense"] != null)
                {
                    object calcDepense = MesDatas.DsGlobal.Tables["Depense"].Compute("SUM(montant)", $"nomPlanete = '{_planeteRecus}' AND numeroMission = {_numeroMissionRecus}");
                    if (calcDepense != DBNull.Value) totalDepenses = Convert.ToDouble(calcDepense);
                }

                // 2. Somme de l'argent versé aux informateurs (Table Contact)
                if (MesDatas.DsGlobal.Tables["Contact"] != null)
                {
                    object calcContact = MesDatas.DsGlobal.Tables["Contact"].Compute("SUM(sommeVersee)", $"nomPlanete = '{_planeteRecus}' AND numeroMission = {_numeroMissionRecus}");
                    if (calcContact != DBNull.Value) totalContacts = Convert.ToDouble(calcContact);
                }

                // Le vrai solde : Budget - (Dépenses matérielles + Paiements informateurs)
                double soldeRestant = budgetTotal - (totalDepenses + totalContacts);

                lblBudget.Text = $"{budgetTotal:F2} €";
                lblSolde.Text = $"{soldeRestant:F2} €";
            }
        }

        private void AfficherObjectifs()
        {
            if (MesDatas.DsGlobal.Tables["ObjectifsMission"] != null)
            {
                DataRow[] objectifs = MesDatas.DsGlobal.Tables["ObjectifsMission"]
                    .Select($"nomPlanete = '{_planeteRecus}' AND numeroMission = {_numeroMissionRecus}");

                StringBuilder sbCapture = new StringBuilder();
                int quantiteDatabaz = 0;
                sbCapture.AppendLine("Capture :");
                bool aDesCaptures = false;

                foreach (DataRow obj in objectifs)
                {
                    if (obj["quantiteDatabazAObtenir"] != DBNull.Value)
                    {
                        quantiteDatabaz = Convert.ToInt32(obj["quantiteDatabazAObtenir"]);
                    }

                    if (obj["nomEspeceACapturer"] != DBNull.Value && obj["nombreEspecesACapturer"] != DBNull.Value)
                    {
                        string nomEspece = obj["nomEspeceACapturer"].ToString();
                        int nombreACapturer = Convert.ToInt32(obj["nombreEspecesACapturer"]);
                        sbCapture.AppendLine($"{nomEspece} -> {nombreACapturer} à capturer");
                        aDesCaptures = true;
                    }
                }

                if (!aDesCaptures) sbCapture.AppendLine("Aucune espèce à capturer");
                sbCapture.AppendLine();
                sbCapture.AppendLine($"Databaz : {quantiteDatabaz} données requises");

                lblObjectifs.Text = sbCapture.ToString();
            }
        }

        private void RemplirTrombinoscope()
        {
            flpMembreEquipe.Controls.Clear();
            DataTable tableComposer = MesDatas.DsGlobal.Tables["Composer"];
            DataTable tableMembre = MesDatas.DsGlobal.Tables["Membre"];

            DataRow[] compositions = tableComposer.Select($"nomPlanete = '{_planeteRecus}' AND numeroMission = {_numeroMissionRecus}");

            foreach (DataRow compo in compositions)
            {
                string matricule = compo["matriculeMembre"].ToString();
                DataRow[] membresTrouves = tableMembre.Select($"matricule = '{matricule}'");

                if (membresTrouves.Length > 0)
                {
                    DataRow membre = membresTrouves[0];
                    string nom = membre["nom"].ToString();
                    string prenom = membre["prenom"].ToString();

                    Panel pnlTrombi = new Panel { Size = new Size(110, 130), BorderStyle = BorderStyle.FixedSingle, Margin = new Padding(8) };
                    PictureBox pbPhoto = new PictureBox { Size = new Size(100, 100), Location = new Point(4, 4), SizeMode = PictureBoxSizeMode.Zoom };

                    string dossierPhotos = Path.Combine(Application.StartupPath, "Images", "Membres");
                    string cheminPhoto = Path.Combine(dossierPhotos, $"{nom}_{prenom}.png");

                    if (File.Exists(cheminPhoto)) pbPhoto.Image = Image.FromFile(cheminPhoto);
                    else pbPhoto.BackColor = Color.LightGray;

                    Label lblNom = new Label { Text = $"{prenom} {nom}", Size = new Size(100, 20), Location = new Point(4, 106), TextAlign = ContentAlignment.MiddleCenter, Font = new Font("Segoe UI", 8F, FontStyle.Bold) };

                    pnlTrombi.Controls.Add(pbPhoto);
                    pnlTrombi.Controls.Add(lblNom);
                    flpMembreEquipe.Controls.Add(pnlTrombi);
                }
            }
        }

        private void lblBudget_Click(object sender, EventArgs e) { }
        private void lblMissionDepart_Click(object sender, EventArgs e) { }

        private void btnJournal_Click(object sender, EventArgs e)
        {
            form_Journal pageJournal = new form_Journal(_numeroMissionRecus, _planeteRecus);
            pageJournal.ShowDialog();
        }

        private void btnNewDepence_Click(object sender, EventArgs e)
        {
            if (MesDatas.DsGlobal == null || MesDatas.DsGlobal.Tables["Depense"] == null)
            {
                MessageBox.Show("les données des dépenses ne sont pas pretes dans le dataSet !");
                return;
            }

            ucoNewDepence.NewDepence ucoDepense = new ucoNewDepence.NewDepence(_planeteRecus, _numeroMissionRecus, MesDatas.DsGlobal);

            ucoDepense.Tag = this;
            ucoDepense.Dock = DockStyle.Fill;
            grpResultEdition.Controls.Clear();
            grpResultEdition.Controls.Add(ucoDepense);
            ucoDepense.BringToFront();
        }

        private void btnCapture_Click(object sender, EventArgs e)
        {
            grpResultEdition.Controls.Clear();
            ucoNewCapture.ucoCapture monUcoCapture = new ucoNewCapture.ucoCapture(_planeteRecus, _numeroMissionRecus, MesDatas.DsGlobal);
            monUcoCapture.Dock = DockStyle.Fill;
            monUcoCapture.Tag = this;
            grpResultEdition.Controls.Add(monUcoCapture);
        }


        private void btnEvent_Click(object sender, EventArgs e)
        {

            if (MesDatas.DsGlobal == null || MesDatas.DsGlobal.Tables["JournalDeBord"] == null)
            {
                MessageBox.Show("Les données du journal de bord ne sont pas prêtes dans le DataSet !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            DataRow[] lignesMission = MesDatas.DsGlobal.Tables["ToutesLesMissions"]
                .Select($"nomPlanete = '{_planeteRecus}' AND numero = {_numeroMissionRecus}");

            if (lignesMission.Length > 0)
            {
                DataRow ligneActuelle = lignesMission[0];

                DateTime dateDebut = Convert.ToDateTime(ligneActuelle["dateDepart"]);
                DateTime dateFin = DateTime.Today;

                if (ligneActuelle["dateRetour"] != DBNull.Value)
                {
                    dateFin = Convert.ToDateTime(ligneActuelle["dateRetour"]);
                }


                ucoNewEvent.NewEvent ucoJournalEvent = new ucoNewEvent.NewEvent(_planeteRecus, _numeroMissionRecus, MesDatas.DsGlobal, dateDebut, dateFin);

                ucoJournalEvent.Tag = this;
                ucoJournalEvent.Dock = DockStyle.Fill;

                grpResultEdition.Controls.Clear();
                grpResultEdition.Controls.Add(ucoJournalEvent);
                ucoJournalEvent.BringToFront();
            }
            else
            {
                MessageBox.Show("Impossible de charger les dates limites pour cette mission.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}