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

namespace CarteAlien
{
    public partial class ucoCarteAlien: UserControl
    {
        public ucoCarteAlien()
        {
            InitializeComponent();
        }

        public ucoCarteAlien(string nom, string couleur, string date, char degre, string instrument)
        {
            InitializeComponent();
            lblNom.Text = nom;
            lblCouleur.Text += couleur;
            lblContact_Arme.Text = "Date du premier contact : " + date;
            lblDegre.Text += "de bienveillance : " + degre;
            lblInstrument.Text = "Instrument : " + instrument;
            
            ChargerImage(couleur + ".png");
        }

        public ucoCarteAlien(string nom, string couleur, string arme, char degre)
        {
            InitializeComponent();
            lblNom.Text = nom;
            lblCouleur.Text += couleur;
            lblContact_Arme.Text = "Arme : " + arme;
            lblDegre.Text += "d'agressivité : " + degre;
            lblInstrument.Text = "";

            ChargerImage(couleur + ".png");
        }

        private void ChargerImage(string nomFichier)
        {
            string cheminDossier = Path.Combine(Application.StartupPath, "images");
            string cheminImage = Path.Combine(cheminDossier, nomFichier);
            string cheminErreur = Path.Combine(cheminDossier, "error1.png");

            if (File.Exists(cheminImage))
            {
                if (pboAlien.Image != null) pboAlien.Image.Dispose();
                pboAlien.Image = Image.FromFile(cheminImage);
            }
            else
            {
                if (File.Exists(cheminErreur))
                {
                    if (pboAlien.Image != null) pboAlien.Image.Dispose();
                    pboAlien.Image = Image.FromFile(cheminErreur);
                }
                else
                {
                    pboAlien.Image = null;
                    pboAlien.BackColor = Color.LightGray;
                }
            }
        }
    }
}
