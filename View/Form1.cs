using ClosedXML.Excel;
using PhoneManager.Models;
using PhoneManager.View;
using System.Text.Json;

namespace PhoneManager
{
    /// <summary>
    /// Fenêtre principale de l'application de gestion de parc téléphonique.
    /// Gère l'affichage, la persistance des données (JSON) et les imports/exports (Excel).
    /// </summary>
    public partial class Form1 : Form
    {
        #region Champs & Propriétés

        /// <summary>
        /// Liste principale contenant tous les téléphones (Fixes et Mobiles) du parc interne.
        /// </summary>
        private List<Telephone> lstTelephone = new List<Telephone>();

        /// <summary>
        /// Liste tampon pour stocker les données importées depuis les fichiers Excel SFR.
        /// </summary>
        private List<LigneSFR> lstLigneSFR = new List<LigneSFR>();

        /// <summary>
        /// Source de données intermédiaire permettant de lier la liste au DataGridView.
        /// </summary>
        private BindingSource bindingSource = new BindingSource();

        /// <summary>
        /// Verrou logique ("Flag") pour empêcher la sauvegarde automatique lors du chargement des données.
        /// </summary>
        private bool chargementEnCours = false;

        #endregion

        #region Constructeur

        /// <summary>
        /// Initialise la fenêtre, configure les tableaux et charge les données existantes.
        /// </summary>
        public Form1()
        {
            InitializeComponent();

            // Configuration initiale des tableaux
            Configurertableaux();

            // Chargement des données
            ChargerDonneesJSON();
            ChargerLignesSFR();

            // Premier affichage
            RafraichirGrilleTelephone();
            RafraichirGrilleLigne();

            // Abonnement aux événements (après le chargement initial pour éviter les conflits)
            dgv_telephone.CellValueChanged += dgv_telephone_CellValueChanged;
        }

        /// <summary>
        /// Configure les propriétés visuelles des DataGridViews (interdiction de créer des colonnes auto).
        /// </summary>
        private void Configurertableaux()
        {
            dgv_telephone.AutoGenerateColumns = false;
            dgv_telephone.DataSource = bindingSource;
            dgv_ligne.AutoGenerateColumns = false;
        }
        #endregion

        #region Gestion des Données (JSON)

        /// <summary>
        /// Ajoute un nouveau téléphone à la liste principale.
        /// </summary>
        /// <param name="tel">L'objet téléphone (Mobile ou Fixe) à ajouter.</param>
        public void AjouterTelephone(Telephone tel)
        {
            lstTelephone.Add(tel);
        }

        /// <summary>
        /// Sérialise la liste des téléphones au format JSON et l'écrit dans le fichier "data.json".
        /// Cette méthode est appelée après chaque modification critique (Ajout, Suppr, Edit).
        /// </summary>
        public void Sauvegarder()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(lstTelephone, options);
            string jsonCryptee = CryptoHelper.Encoder(jsonString);
            File.WriteAllText("data.json", jsonCryptee);
        }


        /// <summary>
        /// Sérialise la liste des lignes au format JSON et l'écrit dans le fichier "sfr.json".
        /// Cette méthode est appelée après chaque import et a la fermeture de l'application.
        /// </summary>
        public void SauvegarderLignesSFR()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(lstLigneSFR, options);
            string jsonCryptee = CryptoHelper.Encoder(jsonString);
            File.WriteAllText("sfr.json", jsonCryptee);
        }


        /// <summary>
        /// Tente de lire et désérialiser le fichier "data.json" au démarrage.
        /// Crée une liste vide si le fichier n'existe pas.
        /// </summary>
        private void ChargerDonneesJSON()
        {
            if (File.Exists("data.json"))
            {

                string jsonString = File.ReadAllText("data.json");
                string jsonDecryptee = CryptoHelper.Decoder(jsonString);

                // Si le décodage échoue (fichier vide ou corrompu), on renvoie une liste vide
                if (string.IsNullOrEmpty(jsonDecryptee))
                {
                    lstTelephone = new List<Telephone>();
                    return;
                }

                // Utilisation de l'opérateur de coalescence (??) pour garantir une liste non nulle
                lstTelephone = JsonSerializer.Deserialize<List<Telephone>>(jsonDecryptee) ?? new List<Telephone>();
            }
            else
            {
                lstTelephone = new List<Telephone>();
            }
        }


        private void ChargerLignesSFR()
        {
            if (File.Exists("sfr.json"))
            {
                string jsonString = File.ReadAllText("sfr.json");
                string jsonDecryptee = CryptoHelper.Decoder(jsonString);

                if (string.IsNullOrEmpty(jsonDecryptee))
                {
                    lstLigneSFR = new List<LigneSFR>();
                    return;
                }

                lstLigneSFR = JsonSerializer.Deserialize<List<LigneSFR >> (jsonDecryptee) ?? new List<LigneSFR>();
            }
            else
            {
                lstLigneSFR = new List<LigneSFR>();
            }
        }

        #endregion

        #region Logique Excel (Import / Export)

        /// <summary>
        /// Importe les données des lignes SFR depuis un fichier Excel (.xlsx).
        /// Utilise un mapping dynamique pour trouver les colonnes par leur nom (En-tête).
        /// </summary>
        /// <param name="chemin">Chemin complet du fichier source sélectionné par l'utilisateur.</param>
        private void ImporterExcel(string chemin)
        {
            try
            {
                using (var workbook = new XLWorkbook(chemin))
                {
                    var worksheet = workbook.Worksheet(1);

                    // 1. On vide la liste mémoire avant l'import
                    lstLigneSFR.Clear();

                    // 2. Cartographie des colonnes (Nom -> Index)
                    Dictionary<string, int> mapColonnes = new Dictionary<string, int>();
                    var headerRow = worksheet.Row(1);
                    foreach (var cell in headerRow.CellsUsed())
                    {
                        string titre = cell.GetValue<string>().Trim();
                        mapColonnes[titre] = cell.Address.ColumnNumber;
                    }

                    // Fonction locale pour récupérer une valeur de cellule de manière sécurisée
                    string GetVal(IXLRow row, string nomColonne)
                    {
                        if (mapColonnes.ContainsKey(nomColonne))
                        {
                            return row.Cell(mapColonnes[nomColonne]).GetValue<string>();
                        }
                        return ""; // Retourne vide si la colonne n'est pas trouvée
                    }

                    // 3. Parcours des données
                    var range = worksheet.RangeUsed();
                    int nombreLigne = range.RowCount();

                    for (int i = 2; i <= nombreLigne; i++)
                    {
                        var row = worksheet.Row(i);

                        string ligneVal = GetVal(row, "Référence");
                        string nom = GetVal(row, "Nom");
                        string prenom = GetVal(row, "Prénom");
                        string appareil = GetVal(row, "Terminal communiquant");
                        string mail = GetVal(row, "E-mail");
                        string statut = GetVal(row, "Statut Ligne");
                        string imei = GetVal(row, "IMEI communiquant");
                        string pin1 = GetVal(row, "PIN 1");
                        string pin2 = GetVal(row, "PIN 2");
                        string puk1 = GetVal(row, "PUK 1");
                        string puk2 = GetVal(row, "PUK 2");

                        LigneSFR nouvelleLigne = new LigneSFR(ligneVal, nom, prenom, appareil, mail, statut, imei, pin1, pin2, puk1, puk2);
                        lstLigneSFR.Add(nouvelleLigne);
                    }
                }

                RafraichirGrilleLigne();
                SauvegarderLignesSFR();
                MessageBox.Show("Importation terminée avec succès.");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors de l'importation : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        /// <summary>
        /// Exporte la liste actuelle des lignes SFR vers un nouveau fichier Excel.
        /// </summary>
        /// <param name="chemin">Chemin de destination choisi par l'utilisateur.</param>
        private void ExporterExcel(string chemin)
        {
            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Export Lignes");

                    // Écriture des En-têtes
                    string[] headers = { "Ligne", "Nom", "Prénom", "Appareil", "Mail", "Statut", "IMEI", "PIN1", "PIN2", "PUK1", "PUK2" };
                    for (int i = 0; i < headers.Length; i++)
                    {
                        worksheet.Cell(1, i + 1).Value = headers[i];
                    }

                    // Écriture des Données
                    int ligneExcel = 2;
                    foreach (LigneSFR l in lstLigneSFR)
                    {
                        worksheet.Cell(ligneExcel, 1).Value = l.Ligne;
                        worksheet.Cell(ligneExcel, 2).Value = l.Nom;
                        worksheet.Cell(ligneExcel, 3).Value = l.Prenom;
                        worksheet.Cell(ligneExcel, 4).Value = l.Appareil;
                        worksheet.Cell(ligneExcel, 5).Value = l.Mail;
                        worksheet.Cell(ligneExcel, 6).Value = l.Statut;
                        worksheet.Cell(ligneExcel, 7).Value = l.Imei;
                        worksheet.Cell(ligneExcel, 8).Value = l.Pin1;
                        worksheet.Cell(ligneExcel, 9).Value = l.Pin2;
                        worksheet.Cell(ligneExcel, 10).Value = l.Puk1;
                        worksheet.Cell(ligneExcel, 11).Value = l.Puk2;
                        ligneExcel++;
                    }

                    workbook.SaveAs(chemin);
                }
                MessageBox.Show("Exportation terminée avec succès.");
            }
            catch (IOException)
            {
                MessageBox.Show("Le fichier est déjà ouvert dans Excel. Veuillez le fermer.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Une erreur est survenue : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        #endregion

        #region Méthodes d'Affichage (UI)

        /// <summary>
        /// Met à jour le tableau des téléphones (Onglet 1).
        /// Applique le filtre de recherche si du texte est présent.
        /// </summary>
        public void RafraichirGrilleTelephone()
        {
            // Active le verrou pour empêcher le déclenchement intempestif de CellValueChanged
            chargementEnCours = true;
            try
            {
                if (string.IsNullOrWhiteSpace(tb_rechercheTelephone.Text))
                {
                    bindingSource.DataSource = null;
                    bindingSource.DataSource = lstTelephone;
                }
                else
                {
                    string recherche = tb_rechercheTelephone.Text.ToLower();
                    // Filtre LINQ multi-critères
                    var listeFiltree = lstTelephone.Where(t =>
                        (t.Nom ?? "").ToLower().Contains(recherche) ||
                        (t.Prenom ?? "").ToLower().Contains(recherche) ||
                        (t.NumeroAffichage ?? "").Contains(recherche) ||
                        (t.TypeAffichage ?? "").ToLower().Contains(recherche) ||
                        (t.Mail ?? "").ToLower().Contains(recherche) ||
                        (t.Modele ?? "").ToLower().Contains(recherche)
                    ).ToList();

                    bindingSource.DataSource = null;
                    bindingSource.DataSource = listeFiltree;
                }
                dgv_telephone.Refresh();
            }
            finally
            {
                // Libère le verrou impérativement, même en cas d'erreur
                chargementEnCours = false;
            }
        }

        /// <summary>
        /// Met à jour le tableau des lignes SFR (Onglet 2).
        /// </summary>
        private void RafraichirGrilleLigne()
        {
            chargementEnCours = true;
            try
            {
                if (string.IsNullOrWhiteSpace(tb_rechercheLigne.Text))
                {
                    dgv_ligne.DataSource = null;
                    dgv_ligne.DataSource = lstLigneSFR;
                }
                else
                {
                    string recherche = tb_rechercheLigne.Text.ToLower();
                    var listeFiltree = lstLigneSFR.Where(t =>
                        (t.Ligne ?? "").ToLower().Contains(recherche) ||
                        (t.Nom ?? "").ToLower().Contains(recherche) ||
                        (t.Prenom ?? "").ToLower().Contains(recherche) ||
                        (t.Appareil ?? "").ToLower().Contains(recherche) ||
                        (t.Imei ?? "").ToLower().Contains(recherche)
                    ).ToList();

                    dgv_ligne.DataSource = null;
                    dgv_ligne.DataSource = listeFiltree;
                }
                dgv_ligne.Refresh();
            }
            finally
            {
                chargementEnCours = false;
            }
        }
        #endregion

        #region Événements (Events)

        // --- Onglet Téléphone ---

        /// <summary>
        /// Ouvre la fenêtre d'ajout pour un téléphone FIXE.
        /// </summary>
        private void mi_addFixe_Click(object sender, EventArgs e)
        {
            FormAddFixe formAjout = new FormAddFixe(this);
            formAjout.ShowDialog();
        }

        /// <summary>
        /// Ouvre la fenêtre d'ajout pour un téléphone MOBILE.
        /// </summary>
        private void mi_addMobile_Click(object sender, EventArgs e)
        {
            FormAddMobile formAjout = new FormAddMobile(this);
            formAjout.ShowDialog();
        }

        /// <summary>
        /// Supprime l'élément actuellement sélectionné dans le tableau après confirmation.
        /// </summary>
        private void b_delete_Click(object sender, EventArgs e)
        {
            if (dgv_telephone.SelectedRows.Count > 0)
            {
                Telephone tel = (Telephone)dgv_telephone.SelectedRows[0].DataBoundItem;

                if (MessageBox.Show($"Supprimer {tel.Nom} {tel.Prenom} ?", "Confirmer", MessageBoxButtons.YesNo, MessageBoxIcon.Warning) == DialogResult.Yes)
                {
                    lstTelephone.Remove(tel);
                    RafraichirGrilleTelephone();
                    Sauvegarder();
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une ligne.");
            }
        }

        private void tb_search_TextChanged(object sender, EventArgs e)
        {
            RafraichirGrilleTelephone();
        }

        /// <summary>
        /// Déclenché quand une cellule est modifiée par l'utilisateur.
        /// Sauvegarde automatiquement les changements, sauf si un chargement est en cours.
        /// </summary>
        private void dgv_telephone_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (chargementEnCours) return;
            Sauvegarder();
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Sauvegarder();
            SauvegarderLignesSFR();
        }

        // --- Onglet Ligne ---

        private void mi_importer_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Fichiers Excel|*.xlsx;.xls";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    ImporterExcel(ofd.FileName);
                }
            }
        }

        private void mi_exporter_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Workbook|*.xlsx";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    ExporterExcel(sfd.FileName);
                }
            }
        }

        private void tb_rechercheLigne_TextChanged(object sender, EventArgs e)
        {
            RafraichirGrilleLigne();
        }
        #endregion
    }
}