using ClosedXML.Excel;
using PhoneManager.Models;
using PhoneManager.View;
using System.Data;
using System.Text.Json;

namespace PhoneManager
{
    /// <summary>
    /// Fenêtre principale de gestion du parc téléphonique.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Responsabilités :
    /// <list type="bullet">
    /// <item><description>Affichage des téléphones (mobiles et fixes) dans un tableau</description></item>
    /// <item><description>Affichage des lignes SFR importées depuis Excel</description></item>
    /// <item><description>Gestion de l'ajout, suppression et édition de téléphones</description></item>
    /// <item><description>Import/export des données depuis/vers Excel</description></item>
    /// <item><description>Persistance en JSON chiffré via <see cref="DataManager"/></description></item>
    /// </list>
    /// </para>
    /// </remarks>
    public partial class Form1 : Form
    {
        private string sessionPassword;

        #region Champs & Propriétés

        private static string nomDossier = "data";

        /// <summary>
        /// Chemin du fichier JSON chiffré contenant les téléphones.
        /// </summary>
        private static string cheminData = Path.Combine(nomDossier, "phone.bin");

        /// <summary>
        /// Chemin du fichier JSON chiffré contenant les lignes SFR.
        /// </summary>
        private static string cheminSFR = Path.Combine(nomDossier, "sfr.bin");

        /// <summary>
        /// Liste principale de tous les téléphones (mobiles et fixes).
        /// </summary>
        private List<Telephone> lstTelephone = new List<Telephone>();

        /// <summary>
        /// Liste des lignes SFR importées depuis Excel.
        /// </summary>
        private List<LigneSFR> lstLigneSFR = new List<LigneSFR>();

        /// <summary>
        /// Liaison entre la liste et le DataGridView pour l'affichage des téléphones.
        /// </summary>
        private BindingSource bindingSource = new BindingSource();

        /// <summary>
        /// Flag pour bloquer la sauvegarde automatique lors du chargement initial.
        /// </summary>
        private bool chargementEnCours = false;

        /// <summary>
        /// Compteur de téléphones mobiles affichés.
        /// </summary>
        private int countMobile;

        /// <summary>
        /// Compteur de téléphones fixes affichés.
        /// </summary>
        private int countFixe;

        #endregion

        #region Constructeur

        /// <summary>
        /// Initialise la fenêtre, configure les tableaux et charge les données.
        /// </summary>
        /// <param name="password">Mot de passe pour chiffrer/déchiffrer les données.</param>
        public Form1(string password)
        {
            InitializeComponent();

            if (!Directory.Exists(nomDossier))
            {
                Directory.CreateDirectory(nomDossier);
            }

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
        /// Configure les DataGridViews sans génération automatique de colonnes.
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
        /// Ajoute un nouveau téléphone à la liste et sauvegarde.
        /// </summary>
        /// <param name="tel">Téléphone à ajouter (Mobile ou Fixe).</param>
        public void AjouterTelephone(Telephone tel)
        {
            lstTelephone.Add(tel);
            Sauvegarder(lstTelephone, cheminData);
            RafraichirGrilleTelephone();
        }

        /// <summary>
        /// Sauvegarde la liste des téléphones dans le fichier JSON chiffré.
        /// </summary>
        /// <param name="l">Liste des téléphones à sauvegarder.</param>
        /// <param name="chemin">Chemin du fichier de destination.</param>
        /// <remarks>
        /// Gère les erreurs courantes (accès refusé, fichier verrouillé, etc.).
        /// </remarks>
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

        /// <summary>
        /// Sauvegarde la liste des lignes SFR dans le fichier JSON chiffré.
        /// </summary>
        /// <param name="l">Liste des lignes SFR à sauvegarder.</param>
        /// <param name="chemin">Chemin du fichier de destination.</param>
        /// <remarks>
        /// Gère les erreurs courantes (accès refusé, fichier verrouillé, etc.).
        /// </remarks>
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
        /// Rafraîchit le tableau des téléphones avec filtre de recherche.
        /// </summary>
        /// <remarks>
        /// Utilise un verrou pour empêcher la sauvegarde automatique lors du chargement.
        /// Filtre sur : nom, prénom, numéro, type, email, modèle.
        /// </remarks>
        public void RafraichirGrilleTelephone()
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
                chargementEnCours = false;
                RafraichirCompteur();
            }
        }

        /// <summary>
        /// Rafraîchit le tableau des lignes SFR avec filtre de recherche.
        /// </summary>
        /// <remarks>
        /// Filtre sur : ligne, nom, prénom, appareil, IMEI.
        /// </remarks>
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

        /// <summary>
        /// Met à jour les compteurs de téléphones et de lignes affichés.
        /// </summary>
        private void RafraichirCompteur()
        {
            countMobile = 0;
            countFixe = 0;

            foreach (Telephone t in lstTelephone)
            {
                if (t.TypeAffichage == "Mobile") { countMobile++; }
                else if (t.TypeAffichage == "Fixe") { countFixe++; }
            }
            l_telephonesMobile.Text = "Téléphones mobile : " + countMobile;
            l_telephonesFixe.Text = "Téléphones fixe : " + countFixe;
            l_lignes.Text = "Lignes mobile : " + lstLigneSFR.Count.ToString();
        }

        #endregion

        #region Événements (Events)

        // --- Onglet Téléphone ---

        /// <summary>
        /// Ouvre la fenêtre d'ajout d'un téléphone fixe.
        /// </summary>
        private void mi_addFixe_Click(object sender, EventArgs e)
        {
            FormAddFixe formAjout = new FormAddFixe(this);
            formAjout.ShowDialog();
        }

        /// <summary>
        /// Ouvre la fenêtre d'ajout d'un téléphone mobile.
        /// </summary>
        private void mi_addMobile_Click(object sender, EventArgs e)
        {
            FormAddMobile formAjout = new FormAddMobile(this);
            formAjout.ShowDialog();
        }

        /// <summary>
        /// Supprime le téléphone sélectionné après confirmation.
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

        /// <summary>
        /// Déclenché quand le filtre de recherche change.
        /// </summary>
        private void tb_search_TextChanged(object sender, EventArgs e)
        {
            RafraichirGrilleTelephone();
        }

        /// <summary>
        /// Déclenché quand une cellule du tableau est modifiée.
        /// Sauvegarde automatiquement (sauf lors du chargement initial).
        /// </summary>
        private void dgv_telephone_CellValueChanged(object sender, DataGridViewCellEventArgs e)
        {
            if (chargementEnCours) return;
            Sauvegarder(lstTelephone, cheminData);
        }

        /// <summary>
        /// Sauvegarde les données avant fermeture de la fenêtre.
        /// </summary>
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            Sauvegarder(lstTelephone, cheminData);
            SauvegarderLignesSFR(lstLigneSFR, cheminSFR);
        }

        // --- Onglet Ligne ---

        /// <summary>
        /// Importe les lignes SFR depuis un fichier Excel.
        /// </summary>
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

        /// <summary>
        /// Exporte les lignes SFR vers un nouveau fichier Excel.
        /// </summary>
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

        /// <summary>
        /// Déclenché quand le filtre de recherche des lignes change.
        /// </summary>
        private void tb_rechercheLigne_TextChanged(object sender, EventArgs e)
        {
            RafraichirGrilleLigne();
        }

        #endregion

        private void Form1_Load(object sender, EventArgs e)
        {
        }
    }
}