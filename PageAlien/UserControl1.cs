using appliPandora;
using CarteAlien;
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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace PageAlien
{
    public partial class ucoPageAlien : UserControl
    {
        public ucoPageAlien()
        {
            InitializeComponent();
            ucoPageAlien_Resize(null, null);
        }

        private void ucoPageAlien_Load(object sender, EventArgs e)
        {
            // Configuration du FlowLayoutPanel pour le défilement automatique
            flpAlien.AutoScroll = true;
            flpAlien.WrapContents = true;
            flpAlien.FlowDirection = FlowDirection.LeftToRight;

            try
            {
                // Nettoyage avant affichage
                flpAlien.Controls.Clear();

                // 4. Parcours de tous les aliens de la base
                RemplirFlowLayout();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement de la totalité des aliens : " + ex.Message);
            }
        }

        private void RemplirFlowLayout()
        {
            // 1. On vide le panel avant de le re-remplir
            flpAlien.Controls.Clear();

            // 2. Sécurité : on vérifie que les données ont bien été chargées dans le DataSet
            if (MesDatas.DsGlobal.Tables["TousLesAliens"] == null)
                return;

            // 3. Récupération de l'état des CheckBoxes
            bool afficherAllies = chkAllie.Checked;
            bool afficherEnnemis = chkEnemi.Checked;

            // 4. Parcours des aliens stockés en mémoire
            foreach (DataRow ligneAlien in MesDatas.DsGlobal.Tables["TousLesAliens"].Rows)
            {
                string nom = ligneAlien["nom"].ToString();
                string couleur = ligneAlien["couleur"].ToString();

                ucoCarteAlien carte = null;

                // On détermine le type de l'alien
                bool estAllie = ligneAlien["datePremierContact"] != DBNull.Value && !string.IsNullOrEmpty(ligneAlien["datePremierContact"].ToString());
                bool estEnnemi = ligneAlien["typeArme"] != DBNull.Value && !string.IsNullOrEmpty(ligneAlien["typeArme"].ToString());

                // Création de la carte si les conditions sont remplies
                if (estAllie && afficherAllies)
                {
                    string date = ligneAlien["datePremierContact"].ToString();
                    char bienveillance = ligneAlien["degreBienveillance"].ToString()[0];
                    string instrument = ligneAlien["instrumentMusique"].ToString();

                    carte = new ucoCarteAlien(nom, couleur, date, bienveillance, instrument);

                    carte = new ucoCarteAlien(nom, couleur, date, bienveillance, instrument);
                    carte.Cursor = Cursors.Hand; // curseur main pour indiquer que c'est clicable

                    // capture les variables pour le clic
                    string nomCapture = nom;
                    string couleurCapture = couleur;
                    string dateCapture = date;
                    char bienveillanceCapture = bienveillance;
                    string instrumentCapture = instrument;


                    // clic ouvre une copie en ferêtre bloquée
                    carte.Click += (s, e) =>
                    {//(nom, couleur, date, bienveillance, instrument)
                        ucoCarteAlien copie = new ucoCarteAlien(nom, couleur, date, bienveillance, instrument);
                        Form fenetre = new Form();
                        fenetre.Text = nomCapture;
                        fenetre.FormBorderStyle = FormBorderStyle.FixedSingle;
                        fenetre.MaximizeBox = false;
                        fenetre.StartPosition = FormStartPosition.CenterScreen;
                        fenetre.AutoSize = true;
                        fenetre.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                        fenetre.Controls.Add(copie);

                        //ca bloque la taille ça tres utille
                        fenetre.Shown += (fs, fe) =>
                        {
                            fenetre.MaximumSize = fenetre.Size;
                            fenetre.MinimumSize = fenetre.Size;
                        };

                        fenetre.Show();
                    };

                    flpAlien.Controls.Add(carte);
                }
                else if (estEnnemi && afficherEnnemis)
                {
                    string arme = ligneAlien["typeArme"].ToString();
                    char agressivite = ligneAlien["degreAgressivite"].ToString()[0];

                    carte = new ucoCarteAlien(nom, couleur, arme, agressivite);
                }

                // Si une carte a été créée (car l'alien correspondait aux filtres cochés), on l'ajoute
                if (carte != null)
                {
                    flpAlien.Controls.Add(carte);
                }
            }
        }

        private void ucoPageAlien_Resize(object sender, EventArgs e)
        {
            chkTaille(chkAllie);
            chkTaille(chkEnemi);
        }

        private void chkTaille(System.Windows.Forms.CheckBox checkBox)
        {
            float newSize = this.Width / 75;

            checkBox.Font = new Font(checkBox.Font.FontFamily, newSize, checkBox.Font.Style);
        }

        private void chkEnemi_CheckedChanged(object sender, EventArgs e)
        {
            RemplirFlowLayout();
        }

        private void chkAllie_CheckedChanged(object sender, EventArgs e)
        {
            RemplirFlowLayout();
        }
    }
}