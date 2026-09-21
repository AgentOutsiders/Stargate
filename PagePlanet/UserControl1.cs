using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using appliPandora;
using CartePlanet;
using System.Data.SQLite;


namespace PagePlanet
{
    public partial class ucoPagePlanet: UserControl
    {
        public ucoPagePlanet()
        {
            InitializeComponent();
        }

        private void UserControl1_Load(object sender, EventArgs e)
        {
            flpPlanet.AutoScroll = true;
            flpPlanet.WrapContents = true;
            flpPlanet.FlowDirection = FlowDirection.LeftToRight;

            try
            {
                // Nettoyage avant affichage
                flpPlanet.Controls.Clear();

                // Parcours de toutes les planètes de la base
                RemplirFlowLayout();

                DataView dvPlanetes = new DataView(MesDatas.DsGlobal.Tables["Planete"]);
                dvPlanetes.Sort = "Planète ASC"; // On utilise le nouveau nom

                cmbNomPlanet.DataSource = dvPlanetes;
                cmbNomPlanet.DisplayMember = "Planète"; // On affiche le nouveau nom
                cmbNomPlanet.ValueMember = "Planète"; // On récupère le nouveau nom

                // 2. Filtre Espèce (Ici on garde "nom" car c'est la table Espece)
                DataView dvEspeces = new DataView(MesDatas.DsGlobal.Tables["Espece"]);
                dvEspeces.Sort = "nom ASC";
                cboEspece.DataSource = dvEspeces;
                cboEspece.DisplayMember = "nom";
                cboEspece.ValueMember = "nom";

                // 3. Filtre Allié / Ennemi (On garde "nom" ici aussi)
                DataView dvAllies = new DataView(MesDatas.DsGlobal.Tables["Espece"]);
                dvAllies.Sort = "nom ASC";
                cboAllie.DataSource = dvAllies;
                cboAllie.DisplayMember = "nom";
                cboAllie.ValueMember = "nom";

                // Gravit
                cmbGravite.Items.Clear();
                cmbGravite.Items.Add("Croissant");
                cmbGravite.Items.Add("Décroissant");
                cmbGravite.SelectedIndex = 0;

                // Temp
                cmbTemp.Items.Clear();
                cmbTemp.Items.Add("Croissant");
                cmbTemp.Items.Add("Décroissant");
                cmbTemp.SelectedIndex = 0;

                // DataBaz
                cmdDatabaz.Items.Clear();
                cmdDatabaz.Items.Add("Présent");
                cmdDatabaz.Items.Add("Absent");
                cmdDatabaz.SelectedIndex = 0;

                // Mission
                cboMission.Items.Clear();
                cboMission.Items.Add("Plus -> Moins");
                cboMission.Items.Add("Moins -> Plus");
                cboMission.SelectedIndex = 0;

                //ferme tout
                cmbNomPlanet.Enabled = false;
                cmbGravite.Enabled = false;
                cmbTemp.Enabled = false;
                cmdDatabaz.Enabled = false;
                cboMission.Enabled = false;
                cboEspece.Enabled = false;
                cboAllie.Enabled = false;
                chkSansEspece.Enabled = false;
                btnValidé.Enabled = false;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement de la totalité des planetes : " + ex.Message);
            }
        }
        private void VerifierBtnValider()
        {
            btnValidé.Enabled = chkNomPlanet.Checked || chkGravit.Checked || chkTemp.Checked || chkDatabaz.Checked || chkMission.Checked || chkEspece.Checked || chkAllie.Checked || chkEnnemi.Checked;
        }
        private void RemplirFlowLayout()
        {
            if (MesDatas.DsGlobal.Tables["Planete"].Rows.Count > 0)
            {
                foreach (DataRow lignePlanet in MesDatas.DsGlobal.Tables["Planete"].Rows)
                {
                    string nomPlanet = lignePlanet["Planète"].ToString();
                    string tempPlanet = lignePlanet["Temp"].ToString();
                    string gravityPlanet = lignePlanet["Gravité"].ToString();
                    string databazPlanet = lignePlanet["DataBaz"].ToString();
                    string especePlanet = lignePlanet["IDs Espèces"].ToString();
                    string missionsBrut = lignePlanet["N° Missions"].ToString();
                    string pourcentagesBrut = lignePlanet["Pourcentages"].ToString();
                    string typesBrut = lignePlanet["Types"].ToString();

                    ucoCartePlanet carteBDD = new ucoCartePlanet(nomPlanet, gravityPlanet, tempPlanet, databazPlanet, especePlanet, missionsBrut, pourcentagesBrut, typesBrut);
                    carteBDD.Cursor = Cursors.Hand; // curseur main pour indiquer que c'est clicable

                    // capture les variables pour le clic
                    string nomCapture = nomPlanet;
                    string tempCapture = tempPlanet;
                    string gravCapture = gravityPlanet;
                    string databazCapture = databazPlanet;
                    string espaceCapture = especePlanet;
                    string missionsCapture = missionsBrut;

                    // clic ouvre une copie en ferêtre bloquée
                    carteBDD.Click += (s, e) =>
                    {
                        ucoCartePlanet copie = new ucoCartePlanet(nomPlanet, gravityPlanet, tempPlanet, databazPlanet, especePlanet, missionsBrut, pourcentagesBrut, typesBrut);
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

                    flpPlanet.Controls.Add(carteBDD);
                }
            }
            else
            {
                MessageBox.Show("Le DataSet est vide. Aucun Planet trouvé.");
            }
        }

        private void btnValidé_Click(object sender, EventArgs e)
        {
            //toutes les lignes du DataSet
            IEnumerable<DataRow> lignes = MesDatas.DsGlobal.Tables["Planete"].AsEnumerable();

            //FILTRE

            //nom de planète
            if (chkNomPlanet.Checked)
            {
                string nomChoisi = cmbNomPlanet.SelectedValue.ToString();
                lignes = lignes.Where(r => r["Planète"].ToString() == nomChoisi);
            }

            //DataBaz
            if (chkDatabaz.Checked)
            {
                string choix = cmdDatabaz.SelectedItem.ToString();
                lignes = lignes.Where(r => choix == "Présent" ? r["DataBaz"].ToString() == "1" : r["DataBaz"].ToString() != "1");
            }

            //espèce
            if (chkEspece.Checked)
            {
                if (chkSansEspece.Checked)
                {
                    // Planet sans aucune espece
                    lignes = lignes.Where(r => string.IsNullOrEmpty(r["IDs Espèces"].ToString()));
                }
                else
                {
                    // Planet avec espece choisi
                    string especeChoisie = cboEspece.SelectedValue.ToString();
                    lignes = lignes.Where(r => r["IDs Espèces"].ToString()
                        .Split(',')
                        .Select(x => x.Trim())
                        .Contains(especeChoisie));
                }
            }

            // allie ennemi
            if (chkAllie.Checked || chkEnnemi.Checked)
            {
                lignes = lignes.Where(r =>
                {
                    string types = r["Types"].ToString();
                    bool aAllie = types.Split(',').Any(t => t.Trim() == "allie");
                    bool aEnnemi = types.Split(',').Any(t => t.Trim() == "ennemi");

                    if (chkAllie.Checked && chkEnnemi.Checked) return aAllie || aEnnemi;
                    if (chkAllie.Checked) return aAllie;
                    if (chkEnnemi.Checked) return aEnnemi;
                    return true;
                });

                //filtre par race précise 
                if (chkAllie.Checked || chkEnnemi.Checked)
                {
                    string raceChoisie = cboAllie.SelectedValue.ToString();
                    lignes = lignes.Where(r => r["IDs Espèces"].ToString()
                        .Split(',')
                        .Select(x => x.Trim())
                        .Contains(raceChoisie));
                }
            }

            //TRIS 

            IOrderedEnumerable<DataRow> lignesTri = null;
            //tri gravit
            if (chkGravit.Checked)
            {//r=> permet d'écrire une fonction courte directement là où on en a besoin, sans avoir à la déclarer ailleurs c'est mieux que faire plien de if

                bool croissant = cmbGravite.SelectedItem.ToString() == "Croissant";

                if (lignesTri == null)
                {
                    if (croissant)
                    {
                        lignesTri = lignes.OrderBy(r =>
                        {
                            string gravite = r["Gravité"].ToString();
                            if (gravite == "") return 0;
                            return Convert.ToDouble(gravite);
                        });
                    }
                    else
                    {
                        lignesTri = lignes.OrderByDescending(r =>
                        {
                            string gravite = r["Gravité"].ToString();
                            if (gravite == "") return 0;
                            return Convert.ToDouble(gravite);
                        });
                    }
                }
                else
                {
                    if (croissant)
                    {
                        lignesTri = lignesTri.ThenBy(r =>
                        {
                            string gravite = r["Gravité"].ToString();
                            if (gravite == "") return 0;
                            return Convert.ToDouble(gravite);
                        });
                    }
                    else
                    {
                        lignesTri = lignesTri.ThenByDescending(r =>
                        {
                            string gravite = r["Gravité"].ToString();
                            if (gravite == "") return 0;
                            return Convert.ToDouble(gravite);
                        });
                    }
                }
            }

            // Tri température
            if (chkTemp.Checked)
            {
                bool croissant = cmbTemp.SelectedItem.ToString() == "Croissant";

                if (lignesTri == null)
                {
                    if (croissant)
                    {
                        lignesTri = lignes.OrderBy(r =>
                        {
                            string temp = r["Temp"].ToString();
                            if (temp == "") return 0;
                            return Convert.ToDouble(temp);
                        });
                    }
                    else
                    {
                        lignesTri = lignes.OrderByDescending(r =>
                        {
                            string temp = r["Temp"].ToString();
                            if (temp == "") return 0;
                            return Convert.ToDouble(temp);
                        });
                    }
                }
                else
                {
                    if (croissant)
                    {
                        lignesTri = lignesTri.ThenBy(r =>
                        {
                            string temp = r["Temp"].ToString();
                            if (temp == "") return 0;
                            return Convert.ToDouble(temp);
                        });
                    }
                    else
                    {
                        lignesTri = lignesTri.ThenByDescending(r =>
                        {
                            string temp = r["Temp"].ToString();
                            if (temp == "") return 0;
                            return Convert.ToDouble(temp);
                        });
                    }
                }
            }

            // Tri missions
            if (chkMission.Checked)
            {
                bool plusMoins = cboMission.SelectedItem.ToString() == "Plus → Moins";

                if (lignesTri == null)
                {
                    if (plusMoins)
                    { 
                        lignesTri = lignes.OrderByDescending(r =>
                        {
                            string missions = r["N° Missions"].ToString();
                            if (string.IsNullOrEmpty(missions)) return 0;
                            return missions.Split(',').Length;
                        });
                    }
                    else
                    {
                        lignesTri = lignes.OrderBy(r =>
                        {
                            string missions = r["N° Missions"].ToString();
                            if (string.IsNullOrEmpty(missions)) return 0;
                            return missions.Split(',').Length;
                        });
                    }
                }
                else
                {
                    if (plusMoins)
                    {
                        lignesTri = lignesTri.ThenByDescending(r =>
                        {
                            string missions = r["N° Missions"].ToString();
                            if (string.IsNullOrEmpty(missions)) return 0;
                            return missions.Split(',').Length;
                        });
                    }
                    else
                    {
                        lignesTri = lignesTri.ThenBy(r =>
                        {
                            string missions = r["N° Missions"].ToString();
                            if (string.IsNullOrEmpty(missions)) return 0;
                            return missions.Split(',').Length;
                        });
                    }
                }
            }

            // garde l'ordre actuel
            IEnumerable<DataRow> lignesFinales = lignesTri ?? lignes;

            //afichage
            flpPlanet.Controls.Clear();

            foreach (DataRow lignePlanet in lignesFinales)
            {
                string nomPlanet = lignePlanet["Planète"].ToString();
                string tempPlanet = lignePlanet["Temp"].ToString();
                string gravityPlanet = lignePlanet["Gravité"].ToString();
                string databazPlanet = lignePlanet["DataBaz"].ToString();
                string especePlanet = lignePlanet["IDs Espèces"].ToString();
                string missionsBrut = lignePlanet["N° Missions"].ToString();
                string pourcentagesBrut = lignePlanet["Pourcentages"].ToString();
                string typesBrut = lignePlanet["Types"].ToString();

                ucoCartePlanet carteBDD = new ucoCartePlanet(nomPlanet, gravityPlanet, tempPlanet, databazPlanet, especePlanet, missionsBrut, pourcentagesBrut, typesBrut);
                carteBDD.Cursor = Cursors.Hand;

                string nomCapture = nomPlanet;
                string tempCapture = tempPlanet;
                string gravCapture = gravityPlanet;
                string databazCapture = databazPlanet;
                string espaceCapture = especePlanet;
                string missionsCapture = missionsBrut;
                string pourcentagesCapture = pourcentagesBrut;
                string typesCapture = typesBrut;

                carteBDD.Click += (s, ev) =>
                {
                    ucoCartePlanet copie = new ucoCartePlanet(nomCapture, gravCapture, tempCapture, databazCapture, espaceCapture, missionsCapture, pourcentagesCapture, typesCapture);
                    Form fenetre = new Form();
                    fenetre.Text = nomCapture;
                    fenetre.FormBorderStyle = FormBorderStyle.FixedSingle;
                    fenetre.MaximizeBox = false;
                    fenetre.StartPosition = FormStartPosition.CenterScreen;
                    fenetre.AutoSize = true;
                    fenetre.AutoSizeMode = AutoSizeMode.GrowAndShrink;
                    fenetre.Controls.Add(copie);
                    fenetre.Shown += (fs, fe) =>
                    {
                        fenetre.MaximumSize = fenetre.Size;
                        fenetre.MinimumSize = fenetre.Size;
                    };
                    fenetre.Show();
                };

                flpPlanet.Controls.Add(carteBDD);
            }

        }

        private void chkNomPlanet_CheckedChanged(object sender, EventArgs e)
        {
            cmbNomPlanet.Enabled = chkNomPlanet.Checked;
            VerifierBtnValider();
        }

        private void chkGravit_CheckedChanged(object sender, EventArgs e)
        {
            cmbGravite.Enabled = chkGravit.Checked;
            VerifierBtnValider();
        }

        private void chkTemp_CheckedChanged(object sender, EventArgs e)
        {
            cmbTemp.Enabled = chkTemp.Checked;
            VerifierBtnValider();
        }

        private void chkDatabaz_CheckedChanged(object sender, EventArgs e)
        {
            cmdDatabaz.Enabled = chkDatabaz.Checked;
            VerifierBtnValider();
        }

        private void chkMission_CheckedChanged(object sender, EventArgs e)
        {
            cboMission.Enabled = chkMission.Checked;
            VerifierBtnValider();
        }

        private void chkEspece_CheckedChanged(object sender, EventArgs e)
        {
            cboEspece.Enabled = chkEspece.Checked;
            chkSansEspece.Enabled = chkEspece.Checked;
            VerifierBtnValider();
        }

        private void chkAllie_CheckedChanged(object sender, EventArgs e)
        {
            cboAllie.Enabled = chkAllie.Checked || chkEnnemi.Checked;
            VerifierBtnValider();
        }

        private void chkEnnemi_CheckedChanged(object sender, EventArgs e)
        {
            cboAllie.Enabled = chkAllie.Checked || chkEnnemi.Checked;
            VerifierBtnValider();
        }

        public void RechargerPlanetes()
        {
            flpPlanet.Controls.Clear();
            RemplirFlowLayout();
        }
    }
}