using appliPandora;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ucoNewCapture
{
    public partial class ucoCapture : UserControl
    {
        private string _nomPlaneteActuelle;
        private int _numeroMissionActuel;
        private DataSet _dsGlobal;

        public ucoCapture(string nomPlanete, int numeroMission, DataSet dsGlobal)
        {
            InitializeComponent();
            _nomPlaneteActuelle = nomPlanete;
            _numeroMissionActuel = numeroMission;
            _dsGlobal = dsGlobal;
        }

        private void ucoCapture_Load(object sender, EventArgs e)
        {
            ptbEspece.SizeMode = PictureBoxSizeMode.Zoom;
            ChargerEspeces();
            BriderDatesCalendrier();
            ChargerImage("error2.png");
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
                    dtpDate.MinDate = dateDepart;

                    if (ligneActuelle["dateRetour"] != DBNull.Value)
                    {
                        DateTime dateRetour = Convert.ToDateTime(ligneActuelle["dateRetour"]);
                        dtpDate.MaxDate = dateRetour;
                    }
                    else
                    {
                        dtpDate.MaxDate = DateTime.Today;
                    }
                    dtpDate.Value = dateDepart;
                }
            }
        }

        private void ChargerEspeces()
        {
            cboInformateur.Items.Clear();
            if (_dsGlobal != null && _dsGlobal.Tables["Espece"] != null)
            {
                foreach (DataRow ligne in _dsGlobal.Tables["Espece"].Rows)
                {
                    cboInformateur.Items.Add(ligne["nom"].ToString());
                }
            }
        }

        private void cboInformateur_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cboInformateur.SelectedIndex == -1)
            {
                ChargerImage("error2.png");
                return;
            }

            string nomEspeceChoisie = cboInformateur.SelectedItem.ToString();
            DataRow[] especeTrouvee = _dsGlobal.Tables["Espece"].Select($"nom = '{nomEspeceChoisie}'");

            if (especeTrouvee.Length > 0)
            {
                string couleur = especeTrouvee[0]["couleur"].ToString().Trim();

                if (string.IsNullOrEmpty(couleur))
                {
                    ChargerImage("error1.png");
                    return;
                }

                string nomImage = $"{couleur}.png";
                ChargerImage(nomImage);
            }
        }

        private void ChargerImage(string nomFichier)
        {
            string cheminDossier = Path.Combine(Application.StartupPath, "images");
            string cheminImage = Path.Combine(cheminDossier, nomFichier);
            string cheminErreur = Path.Combine(cheminDossier, "error1.png");

            if (File.Exists(cheminImage))
            {
                if (ptbEspece.Image != null) ptbEspece.Image.Dispose();
                ptbEspece.Image = Image.FromFile(cheminImage);
            }
            else
            {
                if (File.Exists(cheminErreur))
                {
                    if (ptbEspece.Image != null) ptbEspece.Image.Dispose();
                    ptbEspece.Image = Image.FromFile(cheminErreur);
                }
                else
                {
                    ptbEspece.Image = null;
                    ptbEspece.BackColor = Color.LightGray;
                }
            }
        }

        private void btnAnnuler_Click(object sender, System.EventArgs e)
        {
            txtSomme.Clear();
            cboInformateur.SelectedIndex = -1;
            dtpDate.Value = dtpDate.MinDate;
            ChargerImage("error2.png");
        }

        private void btnValider_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtSomme.Text))
            {
                MessageBox.Show("il faut metre le nombre d'espece capturé", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (cboInformateur.SelectedIndex == -1)
            {
                MessageBox.Show("Choisi une espece", "Erreur de saisie", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int quantiteSaisie = Convert.ToInt32(txtSomme.Text);

            if (_dsGlobal.Tables["Capturer"] == null || _dsGlobal.Tables["Espece"] == null)
            {
                MessageBox.Show("Les tables 'Capturer' ou 'Espece' sont introuvables dans la base de donne.", "Erreur basededoné", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            string dateFormatee = dtpDate.Value.ToString("yyyy-MM-dd");
            string nomEspece = cboInformateur.SelectedItem.ToString();

            DataRow[] especeTrouvee = _dsGlobal.Tables["Espece"].Select($"nom = '{nomEspece}'");
            if (especeTrouvee.Length == 0) return;

            int idEspece = Convert.ToInt32(especeTrouvee[0]["id"]);

            DataRow[] captureExistante = _dsGlobal.Tables["Capturer"].Select($"nomPlanete = '{_nomPlaneteActuelle}' AND numeroMission = {_numeroMissionActuel} AND idEspeceEnnemi = {idEspece}");

            if (captureExistante.Length > 0)
            {
                int ancienneQuantite = Convert.ToInt32(captureExistante[0]["nombre"]);
                captureExistante[0]["nombre"] = ancienneQuantite + quantiteSaisie;
            }
            else
            {
                DataRow nouvelleLigne = _dsGlobal.Tables["Capturer"].NewRow();
                nouvelleLigne["nomPlanete"] = _nomPlaneteActuelle;
                nouvelleLigne["numeroMission"] = _numeroMissionActuel;
                nouvelleLigne["idEspeceEnnemi"] = idEspece;
                nouvelleLigne["nombre"] = quantiteSaisie;

                _dsGlobal.Tables["Capturer"].Rows.Add(nouvelleLigne);
            }

            try
            {
                using (SQLiteDataAdapter daCapturer = new SQLiteDataAdapter("SELECT * FROM Capturer", Connexion.Connec))
                {
                    using (SQLiteCommandBuilder builder = new SQLiteCommandBuilder(daCapturer))
                    {
                        daCapturer.Update(_dsGlobal, "Capturer");
                    }
                }

                MessageBox.Show("capturé", "Succès", MessageBoxButtons.OK, MessageBoxIcon.Information);

                if (this.Tag is Form fenetreParente)
                {
                    var methodeRefresh = fenetreParente.GetType().GetMethod("AfficherObjectifs");
                    if (methodeRefresh != null)
                    {
                        methodeRefresh.Invoke(fenetreParente, null);
                    }
                }

                btnAnnuler_Click(sender, e);
            }
            catch (Exception ex)
            {
                if (_dsGlobal.Tables["Capturer"] != null)
                {
                    _dsGlobal.Tables["Capturer"].RejectChanges();
                }
                MessageBox.Show("Erreur d enregistrement " + ex.Message, "Erreur SQL", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void txtSomme_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtSomme.ShortcutsEnabled = false;
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar))
            {
                e.Handled = true;
            }
        }
    }
}