using System;
using System.Data;
using System.Data.SQLite;
using System.Windows.Forms;
using BCrypt.Net;
using appliPandora;
using Volet2_create_mission;

namespace login
{
    public partial class Form_identif : Form
    {
        public Form_identif()
        {
            InitializeComponent();
        }

        private void btn_valid_Click(object sender, EventArgs e)
        {
            // OUVERTURE DE LA CONNEXION (indispensable pour que votre code ne plante pas)
            if (Connexion.Connec.State == System.Data.ConnectionState.Closed)
            {
                Connexion.Connec.Open();
            }

            // --- DEBUT DE VOTRE CODE INCHANGÉ ---
            try
            {
                //Récupération du mot de passe en fonction du login
                string sql = $"SELECT mdp FROM Admin WHERE login = '{tbx_login.Text}'";
                SQLiteCommand cmd = new SQLiteCommand(sql, Connexion.Connec);
                object resultat = cmd.ExecuteScalar();
                //Test si la requête a renvoyé un résultat non null
                if (resultat != DBNull.Value && resultat != null)
                {
                    string mdpStocke = resultat.ToString();
                    //Vérification du mot de passe
                    bool valide = BCrypt.Net.BCrypt.Verify(tbx_mdp.Text, mdpStocke);
                    //Résultat de l'authentification
                    if (valide)
                    {
                        //MessageBox.Show("Accès autorisé", "Authentification");
                        Form_create_mission formMission = new Form_create_mission();
                        formMission.Show();
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Accès refusé", "Authentification");
                    }
                }
                else
                {
                    MessageBox.Show("Login non trouvé", "Authentification");
                }
            }
            // --- FIN DE VOTRE CODE INCHANGÉ ---
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
            finally
            {
                // FERMETURE DE LA CONNEXION (pour éviter de verrouiller le fichier SQLite)
                if (Connexion.Connec.State == System.Data.ConnectionState.Open)
                {
                    Connexion.Connec.Close();
                }
            }
        }
    }
}