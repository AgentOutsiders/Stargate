using appliPandora;
using Dapper;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;
using System;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Windows.Forms;

namespace PageJournal
{
    public partial class form_Journal : Form
    {
        // 1. DÉCLARATION DES DONNÉES
        private readonly int _numero;
        private readonly string _planete;
        private readonly BindingSource _bsJournal = new BindingSource();
        private readonly BindingSource _bsContacts = new BindingSource();
        private readonly BindingSource _bsDepenses = new BindingSource();
        private readonly BindingSource _bsCaptures = new BindingSource();

        public form_Journal()
        {
            InitializeComponent();
        }

        public form_Journal(int idMission, string nom_planete)
        {
            InitializeComponent();
            _numero = idMission;
            _planete = nom_planete;

            // Activation gratuite de QuestPDF pour les projets étudiants
            QuestPDF.Settings.License = LicenseType.Community;
        }

        // 2. INITIALISATION ET UI
        private void form_Journal_Load(object sender, EventArgs e)
        {
            ChargerDonneesModeDeconnecte();
            LierSourcesDeDonnees();
        }

        private void LierSourcesDeDonnees()
        {
            dgv_inf.DataSource = _bsContacts;
            dgv_dep.DataSource = _bsDepenses;
            dgv_bilan_captures.DataSource = _bsCaptures;

            // Protection lecture seule
            dgv_inf.ReadOnly = dgv_dep.ReadOnly = dgv_bilan_captures.ReadOnly = true;

            // MAGIE DU DATABINDING 
            lbl_recap_notes.DataBindings.Clear();
            lbl_recap_notes.DataBindings.Add("Text", _bsJournal, "Recap");
        }

        // 3. LOGIQUE D'ACCÈS AUX DONNÉES
        private void ChargerDonneesModeDeconnecte()
        {
            // --- 1. JOURNAL ---
            string sqlJournal = "SELECT dateJ, commentaires FROM JournalDeBord WHERE nomPlanete = @p AND numero = @n ORDER BY dateJ DESC;";
            using (var cmd = new SQLiteCommand(sqlJournal, Connexion.Connec))
            {
                cmd.Parameters.AddWithValue("@p", _planete);
                cmd.Parameters.AddWithValue("@n", _numero);

                DataTable dtJournal = new DataTable();
                new SQLiteDataAdapter(cmd).Fill(dtJournal);

                dtJournal.Columns.Add("Recap", typeof(string));
                if (dtJournal.Rows.Count > 0)
                {
                    foreach (DataRow row in dtJournal.Rows)
                    {
                        row["Recap"] = $"[{row["dateJ"]}] {row["commentaires"]}";
                    }
                }
                else
                {
                    DataRow emptyRow = dtJournal.NewRow();
                    emptyRow["Recap"] = "Aucun événement enregistré dans le journal pour cette mission.";
                    dtJournal.Rows.Add(emptyRow);
                }

                _bsJournal.DataSource = dtJournal;
            }

            // --- 2. CONTACTS ---
            // --- 2. CONTACTS ---
            string sqlContacts = @"
                SELECT 
                    C.dateC AS 'Date', 
                    C.sommeVersee AS 'Somme', 
                    C.appreciation AS 'Appréciation', 
                    I.nom AS 'Informateur' 
                FROM Contact C
                INNER JOIN Informateur I ON C.nomCodeInformateur = I.nomCode
                WHERE C.nomPlanete = @p AND C.numeroMission = @n;";
            RemplirTable(sqlContacts, "Contacts", _bsContacts); 
            // --- 3. DÉPENSES ---
            string sqlDepenses = @"
                SELECT 
                    D.id AS 'N°', 
                    D.dateD AS 'Date', 
                    D.motif AS 'Motif', 
                    D.montant AS 'Montant', 
                    T.libelle AS 'Type de dépense'
                FROM Depense D
                INNER JOIN TypeDepense T ON D.idTypeDepense = T.id
                WHERE D.nomPlanete = @p AND D.numeroMission = @n;";
            RemplirTable(sqlDepenses, "Depenses", _bsDepenses);

            // --- 4. CAPTURES ---
            string sqlCaptures = @"
                SELECT 
                    E.nom AS 'Espèce',
                    IFNULL(O.objectif, 0) AS 'Nombre prévu',
                    IFNULL(C.nombre, 0) AS 'Nombre capturé',
                    ROUND((CAST(IFNULL(C.nombre, 0) AS FLOAT) / NULLIF(O.objectif, 0)) * 100, 2) AS 'Pourcentage (%)'
                FROM Espece E
                LEFT JOIN ObjectifCapture O ON E.id = O.idEspeceEnnemi AND O.nomPlanete = @p AND O.numeroMission = @n
                LEFT JOIN Capturer C ON E.id = C.idEspeceEnnemi AND C.nomPlanete = @p AND C.numeroMission = @n
                WHERE O.objectif IS NOT NULL OR C.nombre IS NOT NULL;";
            RemplirTable(sqlCaptures, "Captures", _bsCaptures);

            // --- 5. TOTAUX ---
            CalculerEtAfficherTotaux();
        }

        private void CalculerEtAfficherTotaux()
        {
            if (_bsContacts.DataSource is DataTable dtContacts)
            {
                object sumContacts = dtContacts.Compute("SUM(Somme)", "");
                double totalC = sumContacts != DBNull.Value ? Convert.ToDouble(sumContacts) : 0;
                if (lbl_somme_verses != null) lbl_somme_verses.Text = $"Total des sommes versées : {totalC} €";
            }

            if (_bsDepenses.DataSource is DataTable dtDepenses)
            {
                object sumDepenses = dtDepenses.Compute("SUM(Montant)", "");
                double totalD = sumDepenses != DBNull.Value ? Convert.ToDouble(sumDepenses) : 0;
                if (lbl_depenses_eff != null) lbl_depenses_eff.Text = $"Total des dépenses : {totalD} €";
            }
        }

        private void RemplirTable(string query, string tableName, BindingSource bs)
        {
            using (var cmd = new SQLiteCommand(query, Connexion.Connec))
            {
                cmd.Parameters.AddWithValue("@p", _planete);
                cmd.Parameters.AddWithValue("@n", _numero);
                var dt = new DataTable();
                new SQLiteDataAdapter(cmd).Fill(dt);
                bs.DataSource = dt;
            }
        }

        // 4. NAVIGATION ET ÉVÉNEMENTS
        private void btn_premier_Click(object sender, EventArgs e) { _bsJournal.MoveFirst(); }
        private void btn_avant_Click(object sender, EventArgs e) { _bsJournal.MovePrevious(); }
        private void btn_apres_Click(object sender, EventArgs e) { _bsJournal.MoveNext(); }
        private void btn_dernier_Click(object sender, EventArgs e) { _bsJournal.MoveLast(); }
        private void btn_retour_maj_mission_Click(object sender, EventArgs e) { this.Close(); }


        // -----------------------------------------------------------------------------------
        // 5. GÉNÉRATION DU PDF (Nettoyé, dynamique et mis en page correctement)
        // -----------------------------------------------------------------------------------
        private void btn_pdf_Click(object sender, EventArgs e)
        {
            // Demande à l'utilisateur où enregistrer le fichier
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Fichier PDF (*.pdf)|*.pdf",
                FileName = $"Rapport_Mission_{_planete}_{_numero}.pdf",
                Title = "Enregistrer le rapport de mission"
            };

            if (sfd.ShowDialog() != DialogResult.OK) return;

            try
            {
                // On utilise la vraie connexion de l'application
                using (var connection = new SQLiteConnection(Connexion.Connec.ConnectionString))
                {
                    // Paramètres dynamiques de la mission actuelle
                    var prm = new { p = _planete, n = _numero };

                    // 1. Récupération des données avec Dapper
                    var mission = connection.QueryFirstOrDefault<MissionData>(@"
                        SELECT M.*, Mem.nom AS NomChef, Mem.prenom AS PrenomChef 
                        FROM Mission M LEFT JOIN Membre Mem ON M.matriculeChef = Mem.matricule 
                        WHERE M.nomPlanete = @p AND M.numero = @n", prm);

                    var journal = connection.Query<JournalData>(
                        "SELECT dateJ, commentaires FROM JournalDeBord WHERE nomPlanete = @p AND numero = @n ORDER BY dateJ ASC", prm).ToList();

                    var membres = connection.Query<MembreData>(@"
                        SELECT M.nom, M.prenom 
                        FROM Membre M JOIN Composer C ON M.matricule = C.matriculeMembre 
                        WHERE C.nomPlanete = @p AND C.numeroMission = @n AND M.matricule <> @chef",
                        new { p = _planete, n = _numero, chef = mission?.MatriculeChef }).ToList();

                    var depenses = connection.Query<DepenseData>(
                        "SELECT dateD AS Date, motif AS Description, montant AS Montant FROM Depense WHERE nomPlanete = @p AND numeroMission = @n ORDER BY dateD ASC", prm).ToList();

                    var contacts = connection.Query<ContactData>(@"
                        SELECT C.dateC AS Date, I.nom AS Nom, C.sommeVersee AS Somme 
                        FROM Contact C
                        INNER JOIN Informateur I ON C.nomCodeInformateur = I.nomCode
                        WHERE C.nomPlanete = @p AND C.numeroMission = @n 
                        ORDER BY C.dateC ASC", prm).ToList();

                    var totalObjectifs = connection.ExecuteScalar<int?>("SELECT SUM(objectif) FROM ObjectifCapture WHERE nomPlanete = @p AND numeroMission = @n", prm) ?? 0;
                    var totalCaptures = connection.ExecuteScalar<int?>("SELECT SUM(nombre) FROM Capturer WHERE nomPlanete = @p AND numeroMission = @n", prm) ?? 0;

                    Document.Create(container =>
                    {
                        container.Page(page =>
                        {
                            page.Margin(40); // Marge propre sur toute la page

                            // En-tête
                            page.Header()
                                .BorderBottom(1).BorderColor(Colors.Grey.Medium).PaddingBottom(10)
                                .Text($"Rapport de Mission : {_planete} N°{_numero}")
                                .FontSize(24).Bold().AlignCenter().FontColor(Colors.Blue.Darken2);

                            page.Content().PaddingVertical(10).Column(column =>
                            {
                                // Section 1 : Informations
                                column.Item().Text("1. Informations de Mission").FontSize(16).SemiBold();
                                column.Item().PaddingBottom(15).Table(t => {
                                    t.ColumnsDefinition(c => { c.ConstantColumn(120); c.RelativeColumn(); });
                                    t.Cell().Text("Planète :"); t.Cell().Text(mission?.NomPlanete ?? _planete);
                                    t.Cell().Text("Chef de mission :"); t.Cell().Text($"{mission?.NomChef} {mission?.PrenomChef}");
                                    t.Cell().Text("Nb membres :"); t.Cell().Text((membres.Count + 1).ToString());
                                    t.Cell().Text("Dates :"); t.Cell().Text($"Du {mission?.DateDepart} au {mission?.DateRetour}");
                                    t.Cell().Text("Budget :"); t.Cell().Text($"{mission?.Budget} €");
                                });

                                // Section 2 : Journal
                                column.Item().BorderTop(1).BorderColor(Colors.Grey.Lighten2).PaddingTop(10).Text("2. Journal de bord").FontSize(16).SemiBold();
                                column.Item().PaddingBottom(15).Table(t => {
                                    t.ColumnsDefinition(c => { c.ConstantColumn(80); c.RelativeColumn(); });
                                    foreach (var j in journal)
                                    {
                                        t.Cell().Text(j.DateJ).SemiBold();
                                        t.Cell().Text(j.Commentaires);
                                    }
                                });

                                // Section 3 : Membres
                                column.Item().BorderTop(1).BorderColor(Colors.Grey.Lighten2).PaddingTop(10).Text("3. Équipage (hors Chef)").FontSize(16).SemiBold();
                                column.Item().PaddingBottom(15).Column(c => {
                                    foreach (var m in membres) { c.Item().Text($"• {m.Nom} {m.Prenom}"); }
                                });

                                // Section 4 : Dépenses
                                column.Item().BorderTop(1).BorderColor(Colors.Grey.Lighten2).PaddingTop(10).Text("4. Dépenses").FontSize(16).SemiBold();
                                column.Item().PaddingBottom(15).Table(t => {
                                    t.ColumnsDefinition(c => { c.ConstantColumn(80); c.RelativeColumn(); c.ConstantColumn(80); });
                                    foreach (var d in depenses)
                                    {
                                        t.Cell().Text(d.Date);
                                        t.Cell().Text(d.Description);
                                        t.Cell().AlignRight().Text($"{d.Montant} €");
                                    }
                                });

                                // Section 5 : Contacts
                                column.Item().BorderTop(1).BorderColor(Colors.Grey.Lighten2).PaddingTop(10).Text("5. Contacts Informateurs").FontSize(16).SemiBold();
                                column.Item().PaddingBottom(15).Table(t => {
                                    t.ColumnsDefinition(c => { c.ConstantColumn(80); c.RelativeColumn(); c.ConstantColumn(80); });
                                    foreach (var c in contacts)
                                    {
                                        t.Cell().Text(c.Date);
                                        t.Cell().Text(c.Nom);
                                        t.Cell().AlignRight().Text($"{c.Somme} €");
                                    }
                                });

                                // Section 6 : Résumé
                                column.Item().BorderTop(1).BorderColor(Colors.Grey.Medium).PaddingTop(10).Text("6. Bilan des Captures").FontSize(16).SemiBold();
                                column.Item().Text($"Objectif total de captures : {totalObjectifs} alien(s) | Captures réellement effectuées : {totalCaptures} alien(s)");
                            });
                        });
                    }).GeneratePdf(sfd.FileName); // Sauvegarde là où l'utilisateur l'a demandé
                }

                MessageBox.Show("Le rapport PDF a été généré avec succès !", "Opération réussie", MessageBoxButtons.OK, MessageBoxIcon.Information);
                // Ouvre le fichier automatiquement
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo() { FileName = sfd.FileName, UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de la création du PDF : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // -----------------------------------------------------------------------------------
        // CLASSES DE STRUCTURE POUR DAPPER (Bien rangées tout en bas !)
        // -----------------------------------------------------------------------------------
        public class MissionData
        {
            public string NomPlanete { get; set; }
            public int Numero { get; set; }
            public decimal Budget { get; set; }
            public string MatriculeChef { get; set; }
            public string DateDepart { get; set; }
            public string DateRetour { get; set; }
            public string NomChef { get; set; }
            public string PrenomChef { get; set; }
        }
        public class JournalData { public string DateJ { get; set; } public string Commentaires { get; set; } }
        public class MembreData { public string Nom { get; set; } public string Prenom { get; set; } }
        public class DepenseData { public string Date { get; set; } public string Description { get; set; } public decimal Montant { get; set; } }
        public class ContactData { public string Date { get; set; } public string Nom { get; set; } public decimal Somme { get; set; } }
    }
}