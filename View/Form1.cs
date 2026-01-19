using ClosedXML.Excel;
using DocumentFormat.OpenXml.Presentation;
using Microsoft.Win32.SafeHandles;
using PhoneManager.Models;
using PhoneManager.View;
using System.Net.Mail;
using System.Text.Json;
namespace PhoneManager
{
    public partial class Form1 : Form
    {
        private List<Telephone> lstTelephone = new List<Telephone>();
        private List<LigneSFR> lstLigneSFR = new List<LigneSFR>();
        private BindingSource bindingSource = new BindingSource();

        private bool chargementEnCours = false;

        public Form1()
        {
            InitializeComponent();

            //lstTelephone.Add(new TelephoneMobile(0695595735, "Alizou", "Adam", "MR600", "Sebastien Vingalalon", "14/01/2026", "Neuf"));
            //lstTelephone.Add(new TelephoneFixe(7126, "Sebastien", "Vingalalon"));

            dgv_telephone.AutoGenerateColumns = false;
            dgv_telephone.DataSource = bindingSource;

            dgv_ligne.AutoGenerateColumns = false;

            chargement();
            updateLb();

            dgv_telephone.CellValueChanged += dgv_telephone_CellValueChanged;
        }

        private void tb_search_TextChanged(object sender, EventArgs e)
        {
            updateLb();
        }


        public void addlstTelephone(Telephone tel)
        {
            lstTelephone.Add(tel);
        }

        private void mi_addFixe_Click(object sender, EventArgs e)
        {
            FormAddFixe formAjout = new FormAddFixe(this);
            formAjout.ShowDialog();
        }

        private void mi_addMobile_Click(object sender, EventArgs e)
        {
            FormAddMobile formAjout = new FormAddMobile(this);
            formAjout.ShowDialog();
        }

        public void b_delete_Click(object sender, EventArgs e)
        {
            if (dgv_telephone.SelectedRows.Count > 0)
            {
                Telephone tel = (Telephone)dgv_telephone.SelectedRows[0].DataBoundItem;

                DialogResult result = MessageBox.Show($"Voulez-vous vraiment supprimer le téléphone de {tel.Nom}, {tel.Prenom} ?",
                    "Confirmation",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    lstTelephone.Remove(tel);
                    updateLb();
                    sauvegarde();
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une ligne à supprimer");
            }
        }



        public void updateLb()
        {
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


                    var listeFiltree = lstTelephone.Where(t =>
                        (t.Nom ?? "").ToLower().Contains(recherche) ||
                        (t.Prenom ?? "").ToLower().Contains(recherche) ||
                        (t.NumeroAffichage ?? "").Contains(recherche) ||
                        (t.TypeAffichage ?? "").ToLower().Contains(recherche) ||
                        (t.Mail ?? "").ToLower().Contains(recherche) ||
                        (t.DateEmprunt ?? "").ToLower().Contains(recherche) ||
                        (t.Etat ?? "").ToLower().Contains(recherche) ||
                        (t.Modele ?? "").ToLower().Contains(recherche)
                    ).ToList();


                    bindingSource.DataSource = null;
                    bindingSource.DataSource = listeFiltree;
                }
                dgv_telephone.Refresh();
            }
            finally
            {
                chargementEnCours = false;
            }
        }

        private void updateDgv_Ligne()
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
                        (t.Mail ?? "").ToLower().Contains(recherche) ||
                        (t.Statut ?? "").ToLower().Contains(recherche) ||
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

        public void sauvegarde()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(lstTelephone, options);
            File.WriteAllText("data.json", jsonString);
        }

        private void chargement()
        {
            if (File.Exists("data.json"))
            {
                string jsonString = File.ReadAllText("data.json");

                lstTelephone = JsonSerializer.Deserialize<List<Telephone>>(jsonString);
            }
            else
            {
                lstTelephone = new List<Telephone>();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            sauvegarde();
        }

        private void dgv_telephone_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (chargementEnCours == true) { return; }
            sauvegarde();
        }



        // Page Ligne

        private void mi_importer_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                openFileDialog.Filter = "Fichiers Excel|*.xlsx;.xls";
                openFileDialog.Title = "Sélectionner le fichier";

                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    string cheminFichier = openFileDialog.FileName;

                    MessageBox.Show("Fichier choisi : " + cheminFichier);

                    ChargerDonnesExcel(cheminFichier);
                }
            }
        }

        private void ChargerDonnesExcel(string chemin)
        {
            using (var workbook = new XLWorkbook(chemin))
            {
                var worksheet = workbook.Worksheet(1);

                lstLigneSFR.Clear();

                Dictionary<string, int> mapColonnes = new Dictionary<string, int>();

                var headerRow = worksheet.Row(1);
                foreach (var cell in headerRow.CellsUsed())
                {
                    string titre = cell.GetValue<string>().Trim();
                    mapColonnes[titre] = cell.Address.ColumnNumber;
                }

                string GetVal(IXLRow row, string nomColonne)
                {
                    if (mapColonnes.ContainsKey(nomColonne))
                    {
                        int numCol = mapColonnes[nomColonne];
                        return row.Cell(numCol).GetValue<string>();
                    }
                    return "";
                }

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
                    string PIN1 = GetVal(row, "PIN 1");
                    string PIN2 = GetVal(row, "PIN 2");
                    string PUK1 = GetVal(row, "PUK 1");
                    string PUK2 = GetVal(row, "PUK 2");

                    LigneSFR nouvelleLigne = new LigneSFR(ligneVal, nom, prenom, appareil, mail, statut, imei, PIN1, PIN2, PUK1, PUK2);
                    lstLigneSFR.Add(nouvelleLigne);

                }
            }

            updateDgv_Ligne();

            MessageBox.Show("Importation terminée.");
        }

        private void tb_rechercheLigne_TextChanged(object sender, EventArgs e)
        {
            updateDgv_Ligne();
        }

        private void exportFile(string chemin)
        {

            try
            {
                using (var workbook = new XLWorkbook())
                {
                    var worksheet = workbook.Worksheets.Add("Mon export");
                    worksheet.Cell(1, 1).Value = "Ligne";
                    worksheet.Cell(1, 2).Value = "Nom";
                    worksheet.Cell(1, 3).Value = "Prénom";
                    worksheet.Cell(1, 4).Value = "Appareil";
                    worksheet.Cell(1, 5).Value = "Mail";
                    worksheet.Cell(1, 6).Value = "Statut";
                    worksheet.Cell(1, 7).Value = "IMEI";
                    worksheet.Cell(1, 8).Value = "PIN1";
                    worksheet.Cell(1, 9).Value = "PIN2";
                    worksheet.Cell(1, 10).Value = "PUK1";
                    worksheet.Cell(1, 11).Value = "PUK2";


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
            catch(IOException)
            {
                MessageBox.Show("Erreur : Le fichier est déjà ouvert dans Excel. \n Veuillez fermer et réessayer.", "Attention", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Une erreur est survenue : " + ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void mi_exporter_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "Excel Workbook|*.xlsx";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    string chemin = sfd.FileName;

                    MessageBox.Show("Fichier choisi : " + chemin);

                    exportFile(chemin);
                }
            }
        }

        // EXPORTATION,
        // FONCTION RECHERCHE LIGNE,
        // COMMENTER,
        // DIFFICULTé ?,
        // RENDRE LE CODE PROPRE,
        // MGR,
        // NE PAS LAISSER DATA.JSON ESSAYER ENREGISTRER INFO DANS UN FICHIER ILLISIBLE POUR L'EXPORTATION
        // ARRANGER LA RECUPERATION LORS DE L IMPORTATION, TROUVER UNE AUTRE METHODE POUR QUE SA MARCHE PEUX IMPORTE LES COLONNES PLUTOT LES NOM DES COLONNES.
        // THROW / CATCH
        // UNIT TEST
        // GERER TOUTES LES EXCEPTIONS POSSIBLE



    }
}
