using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Reflection.Emit;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace CartePlanet
{
    public partial class ucoCartePlanet: UserControl
    {
        int m_ancienneLocY = 0;
        public ucoCartePlanet()
        {
            InitializeComponent();
        }
        public ucoCartePlanet(string nom, string gravite, string temperature, string aDataBase, string races, string missions, string pourcentages, string types)
        {
            InitializeComponent();
            RemplirInfos(nom, gravite, temperature, aDataBase, races, missions, pourcentages, types);
        }
        private void RemplirInfos(string nom, string gravite, string temperature, string aDataBase, string races, string missions, string pourcentages, string types)
        {
            lblImage.Visible = false;

            //nom de la planet et non d'une personne
            if (!string.IsNullOrEmpty(nom))
            {
                lblNom.Text = $"Nom de la Planete : {nom} ";
                pboImage.SizeMode = PictureBoxSizeMode.StretchImage;


                string cheminImage = @"img\" + nom + ".jpg";
                string cheminErreur = @"img\Error.png";

                if (System.IO.File.Exists(cheminImage))
                {
                    try
                    {
                        pboImage.Image = Image.FromFile(cheminImage);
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
            }

                //gavité je rapelle que celui de la terre est 9,807 m/s² et non 1 je compte laiser le m/s

                if ( gravite != "")
            {
                lblGravite.Text = $"Gravité : {gravite} m/s²";
            }
            else
            {
                lblGravite.Text = "Gravité inconu";
            }

            //temperature
            if (temperature != "")
            {
                lblTemp.Text = $"Température : {temperature} °";
            }
            else
            {
                lblTemp.Text = "Température inconu";
            }
            //databaz présent ou pas
            if (aDataBase != "")
            {
                lblDatabaz.Text = aDataBase == "1" ? "DataBaz : Présent ᗜˬᗜ " : "DataBaz : pas là ᗜ_ᗜ";
            }
            else
            {
                lblDatabaz.Text = "Précense de Databaz inconu";
            }

            // alien race
            flpRace.Controls.Clear();
            if (races != "")
            {
                List<string> listeRaces = races.Split(',').ToList();
                List<string> listePourcentages = pourcentages.Split(',').ToList();

                List<string> listeTypes = types.Split(',').ToList();

                for (int i = 0; i < listeRaces.Count; i++)
                {
                    string pct = i < listePourcentages.Count ? listePourcentages[i] : "?";
                    string type = i < listeTypes.Count ? listeTypes[i].Trim() : "inconnu";

                    System.Windows.Forms.Label lbl = new System.Windows.Forms.Label
                    {
                        Text = $"{listeRaces[i].Trim()} : {pct.Trim()} %",
                        AutoSize = true,
                        BorderStyle = BorderStyle.FixedSingle,
                        Padding = new Padding(4),
                        Margin = new Padding(3),
                        ForeColor = type == "allie" ? Color.Green :
                                    type == "ennemi" ? Color.Red : Color.Black
                    };
                    flpRace.Controls.Add(lbl);
                }
            }
            else
            {
                System.Windows.Forms.Label lbl = new System.Windows.Forms.Label
                {
                    Text = "Aucune espece trouvé",
                    AutoSize = true,
                    BorderStyle = BorderStyle.FixedSingle,
                    Padding = new Padding(4),
                    Margin = new Padding(3),
                };
                flpRace.Controls.Add(lbl);
            }
            //pour les mission
            flpMission.Controls.Clear();
            if (missions != "")
            {
                List<int> listeMissions = new List<int>();
                if (!string.IsNullOrEmpty(missions))
                {
                    listeMissions = missions.Split(',')
                        .Select(x => Convert.ToInt32(x.Trim()))
                        .ToList();
                }
                foreach (int mission in listeMissions)
                {
                    System.Windows.Forms.Label lbl = new System.Windows.Forms.Label
                    {
                        Text = mission.ToString(),
                        AutoSize = true,
                        BorderStyle = BorderStyle.FixedSingle,
                        Padding = new Padding(4),
                        Margin = new Padding(3),
                    };
                    flpMission.Controls.Add(lbl);
                }
            }
            else
            {
                System.Windows.Forms.Label lbl = new System.Windows.Forms.Label
                {
                    Text = "Aucune mission trouvé",
                    AutoSize = true,
                    BorderStyle = BorderStyle.FixedSingle,
                    Padding = new Padding(4),
                    Margin = new Padding(3),
                };
                flpMission.Controls.Add(lbl);
            }
        }
        void ChargerImageErreur(string cheminErreur)
        {

            
            if (System.IO.File.Exists(cheminErreur))
            {
                pboImage.Image = Image.FromFile(cheminErreur);
            }
            else
            {
                pboImage.Image = null;
                lblImage.Visible = true;
            }
        }


        private void CartePlanet_Load(object sender, EventArgs e)
        {
        }

        private void pboImage_Click(object sender, EventArgs e)
        {

        }
    }
}
