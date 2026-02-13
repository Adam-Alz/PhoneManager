using ClosedXML.Excel;
using PhoneManager.Models;
using PhoneManager.View;
using System.Data;
using System.Text.Json;

namespace PhoneManager
{
    /// <summary>
    /// Fenêtre principale de l'application de gestion de parc téléphonique.
    /// Gère l'affichage, la persistance des données (JSON) et les imports/exports (Excel).
    /// </summary>
    public partial class Form1 : Form
    {

        private string sessionPassword;
        #region Champs & Propriétés

        /// <summary>
        /// Variable de chemin vers le fichier de sauvegarde des données pour les téléphones
        /// </summary>
        private static string cheminData = "phone.bin";

        /// <summary>
        /// Variable de chemin vers le fichier de sauvegarde des données pour les lignes téléphoniques
        /// </summary>
        private static string cheminSFR = "sfr.bin";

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

        private int countMobile;
        private int countFixe;

        #endregion

        #region Constructeur

        /// <summary>
        /// Initialise la fenêtre, configure les tableaux et charge les données existantes.
        /// </summary>
        public Form1(string password)
        {
            InitializeComponent();
            sessionPassword = password;

            // Configuration initiale des tableaux
            Configurertableaux();

            // Chargement des données
            lstTelephone = DataManager.ChargerDonneesJSON(cheminData, sessionPassword);
            lstLigneSFR = DataManager.ChargerLignesSFR(cheminSFR, sessionPassword);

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
            Sauvegarder(lstTelephone, cheminData);
            RafraichirGrilleTelephone();
        }


        private void Sauvegarder(List<Telephone> l, string chemin)
        {
            try
            {
                DataManager.Sauvegarder(l, chemin, sessionPassword);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("Accès refusé. Vérifiez que le fichier n'est pas en 'Lecture seule' et que vous avez les droits d'écriture dans ce dossier.\n\nDétail : " + ex.Message, "Problème de droits", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DirectoryNotFoundException ex)
            {
                MessageBox.Show("Le dossier de sauvegarde est introuvable. \n\nDétail : " + ex.Message, "Dossier introuvable", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Impossible d'écrire dans le fichier. Il est probablement ouvert dans une autre application.\n\nDétail : " + ex.Message, "Fichier verrouillé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }


        private void SauvegarderLignesSFR(List<LigneSFR> l, string chemin)
        {
            try
            {
                DataManager.SauvegarderLignesSFR(l, chemin, sessionPassword);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("Accès refusé. Vérifiez que le fichier n'est pas en 'Lecture seule' et que vous avez les droits d'écriture dans ce dossier.\n\nDétail : " + ex.Message, "Problème de droits", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DirectoryNotFoundException ex)
            {
                MessageBox.Show("Le dossier de sauvegarde est introuvable. \n\nDétail : " + ex.Message, "Dossier introuvable", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Impossible d'écrire dans le fichier. Il est probablement ouvert dans une autre application.\n\nDétail : " + ex.Message, "Fichier verrouillé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                RafraichirCompteur();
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
                RafraichirCompteur();
            }
        }

        private void RafraichirCompteur()
        {
            countMobile = 0;
            countFixe = 0;

            foreach (Telephone t in lstTelephone) { if (t.TypeAffichage == "Mobile") { countMobile++; } else if (t.TypeAffichage == "Fixe") { countFixe++; } }
            l_telephonesMobile.Text = "Téléphones mobile : " + countMobile;
            l_telephonesFixe.Text = "Téléphones fixe : " + countFixe;
            l_lignes.Text = "Lignes mobile : " + lstLigneSFR.Count.ToString();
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
                    Sauvegarder(lstTelephone, cheminData);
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
            Sauvegarder(lstTelephone, cheminData);
        }   

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Sauvegarder(lstTelephone, cheminData);
            SauvegarderLignesSFR(lstLigneSFR, cheminSFR);
        }

        // --- Onglet Ligne ---

        private void mi_importer_Click(object sender, EventArgs e)
        {
            try
            {
                using (OpenFileDialog ofd = new OpenFileDialog())
                {
                    ofd.Filter = "Fichiers Excel|*.xlsx;.xls";
                    if (ofd.ShowDialog() == DialogResult.OK)
                    {
                        DataManager.ImporterExcel(lstLigneSFR, ofd.FileName);
                        DataManager.SauvegarderLignesSFR(lstLigneSFR, cheminSFR, sessionPassword);
                        MessageBox.Show("Importation terminée avec succès.");
                        RafraichirGrilleLigne();
                    }
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("Vous n'avez pas la permission d'ouvrir ce fichier.\n\nDétail : " + ex.Message, "Accès interdit", MessageBoxButtons.OK, MessageBoxIcon.Stop);
            }
            catch (FileNotFoundException ex)
            {
                MessageBox.Show("Le fichier sélectionné semble avoir disparu ou été déplacé.\n\nDétail : " + ex.Message, "Fichier introuvable", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Le fichier Excel est déjà ouvert (probablement dans Excel). Veuillez le fermer avant de l'importer.\n\nDétail : " + ex.Message, "Fichier déjà ouvert", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void mi_exporter_Click(object sender, EventArgs e)
        {
            try
            {
                using (SaveFileDialog sfd = new SaveFileDialog())
                {
                    sfd.Filter = "Excel Workbook|*.xlsx";
                    if (sfd.ShowDialog() == DialogResult.OK)
                    {
                        DataManager.ExporterExcel(lstLigneSFR, sfd.FileName);
                        MessageBox.Show("Exportation terminée avec succès.");
                    }
                }
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show("Impossible d'enregistrer à cet endroit. Essayez un autre dossier (comme 'Mes Documents').\n\nDétail : " + ex.Message, "Accès refusé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (DirectoryNotFoundException ex)
            {
                MessageBox.Show("Le dossier de destination n'existe pas.\n\nDétail : " + ex.Message, "Chemin invalide", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show("Impossible d'écraser le fichier car il est déjà ouvert dans Excel. Fermez-le et réessayez.\n\nDétail : " + ex.Message, "Fichier verrouillé", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void tb_rechercheLigne_TextChanged(object sender, EventArgs e)
        {
            RafraichirGrilleLigne();
        }
        #endregion


    }
}