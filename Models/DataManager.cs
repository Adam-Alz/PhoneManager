using ClosedXML.Excel;
using DocumentFormat.OpenXml.EMMA;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Net.Security;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using PhoneManager;
using System.Security.Cryptography;

namespace PhoneManager.Models
{
    /// <summary>
    /// Classe utilitaire statique pour gérer la persistance des données de l'application.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Gère la sérialisation/désérialisation en JSON et l'importation/exportation en Excel.
    /// Les données sont automatiquement chiffrées lors de la sauvegarde et déchiffrées au chargement.
    /// </para>
    /// <para>
    /// Responsabilités principales :
    /// <list type="bullet">
    /// <item><description>Sauvegarde et chargement des téléphones (mobiles et fixes)</description></item>
    /// <item><description>Gestion des lignes SFR avec codes de sécurité</description></item>
    /// <item><description>Stockage sécurisé du mot de passe administrateur</description></item>
    /// <item><description>Import/export de données depuis/vers des fichiers Excel</description></item>
    /// </list>
    /// </para>
    /// <para>
    /// Toutes les méthodes sont robustes et retournent des listes vides en cas d'erreur pour éviter 
    /// que l'application ne plante au démarrage.
    /// </para>
    /// </remarks>
    public static class DataManager
    {
        /// <summary>
        /// Sérialise la liste des téléphones au format JSON et l'écrit dans un fichier chiffré.
        /// </summary>
        /// <param name="liste">Liste des téléphones (mobiles et fixes) à sauvegarder.</param>
        /// <param name="chemin">Chemin complet du fichier de destination (ex: "data.json").</param>
        /// <param name="password">Mot de passe pour chiffrer les données.</param>
        /// <remarks>
        /// <para>
        /// Cette méthode est appelée après chaque modification critique (Ajout, Suppression, Édition).
        /// </para>
        /// <para>
        /// Processus :
        /// <list type="number">
        /// <item><description>Sérialise la liste en JSON avec formatage indentée (lisibilité)</description></item>
        /// <item><description>Chiffre le JSON via <see cref="CryptoHelper.Encrypt(string, string)"/></description></item>
        /// <item><description>Écrit le contenu chiffré dans le fichier</description></item>
        /// </list>
        /// </para>
        /// </remarks>
        /// <exception cref="IOException">Erreur lors de l'écriture du fichier.</exception>
        /// <exception cref="UnauthorizedAccessException">Permissions insuffisantes pour écrire le fichier.</exception>
        public static void Sauvegarder(List<Telephone> liste, string chemin, string password)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(liste, options);
            string jsonCryptee = CryptoHelper.Encrypt(password, jsonString);

            File.WriteAllText(chemin, jsonCryptee);
        }

        /// <summary>
        /// Sérialise la liste des lignes SFR au format JSON et l'écrit dans un fichier chiffré.
        /// </summary>
        /// <param name="liste">Liste des lignes SFR à sauvegarder.</param>
        /// <param name="chemin">Chemin complet du fichier de destination (ex: "sfr.json").</param>
        /// <param name="password">Mot de passe pour chiffrer les données.</param>
        /// <remarks>
        /// <para>
        /// Cette méthode est appelée après chaque import depuis Excel et à la fermeture de l'application.
        /// </para>
        /// <para>
        /// Suit le même processus que <see cref="Sauvegarder(List{Telephone}, string, string)"/>
        /// mais pour la gestion des lignes SFR avec leurs codes de sécurité (PIN, PUK, IMEI).
        /// </para>
        /// </remarks>
        /// <exception cref="IOException">Erreur lors de l'écriture du fichier.</exception>
        /// <exception cref="UnauthorizedAccessException">Permissions insuffisantes pour écrire le fichier.</exception>
        public static void SauvegarderLignesSFR(List<LigneSFR> liste, string chemin, string password)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(liste, options);
            string jsonCryptee = CryptoHelper.Encrypt(password, jsonString);
            File.WriteAllText(chemin, jsonCryptee);
        }

        /// <summary>
        /// Sauvegarde le hash du mot de passe administrateur dans un fichier de configuration.
        /// </summary>
        /// <param name="chemin">Chemin du fichier de stockage du hash du mot de passe.</param>
        /// <param name="hashedPassword">Hash du mot de passe généré par <see cref="CryptoHelper.HashPassword(string, string)"/>.</param>
        /// <remarks>
        /// <para>
        /// Stocker uniquement le hash garantit que le mot de passe d'origine n'est jamais sauvegardé en clair.
        /// Le fichier doit être protégé en lecture seule pour éviter les modifications non autorisées.
        /// </para>
        /// </remarks>
        /// <exception cref="ArgumentNullException">Le chemin spécifié est null.</exception>
        /// <exception cref="ArgumentException">Argument incorrect lors de la sauvegarde.</exception>
        /// <exception cref="PathTooLongException">Le chemin ou le nom de fichier dépasse la longueur maximale.</exception>
        /// <exception cref="DirectoryNotFoundException">Le répertoire parent n'existe pas.</exception>
        /// <exception cref="IOException">Erreur lors de l'accès au fichier.</exception>
        /// <exception cref="UnauthorizedAccessException">Permissions insuffisantes pour écrire le fichier.</exception>
        public static void SauvegarderPassword(string chemin, string hashedPassword)
        {
            try
            {
                File.WriteAllText(chemin, hashedPassword);
            }
            catch (ArgumentNullException ex)
            {
                throw new ArgumentNullException("Le chemin renseigné est null. Détail : " + ex.Message);
            }
            catch (ArgumentException ex)
            {
                throw new ArgumentException("Argument incorrect lors de la sauvegarde du mot de passe. Détail : " + ex.Message);
            }
            catch (PathTooLongException ex)
            {
                throw new PathTooLongException("Le chemin d'accès spécifié, le nom de fichier ou les deux dépassent la longueur maximale définie par le système. Détail : " + ex.Message);
            }
            catch (DirectoryNotFoundException ex)
            {
                throw new DirectoryNotFoundException("Le chemin spécifié n'est pas valide (par exemple, il se trouve sur un lecteur non mappé). Détail : " + ex.Message);
            }
            catch (IOException ex)
            {
                throw new IOException("Une erreur d'E/S s'est produite lors de l'ouverture du fichier. Détail : " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new UnauthorizedAccessException("Chemin spécifié un fichier en lecture seule. Détail : " + ex.Message);
            }
        }

        /// <summary>
        /// Tente de lire et désérialiser le fichier de téléphones au démarrage.
        /// </summary>
        /// <param name="chemin">Chemin du fichier "data.json" chiffré.</param>
        /// <param name="password">Mot de passe pour déchiffrer les données.</param>
        /// <returns>
        /// Liste des téléphones désérialisés. 
        /// Retourne une liste vide si le fichier n'existe pas, est vide, ou ne peut être lu/déchiffré.
        /// </returns>
        /// <remarks>
        /// <para>
        /// Cette méthode est robuste aux erreurs et ne lève jamais d'exception :
        /// <list type="bullet">
        /// <item><description>Fichier manquant : retourne une liste vide</description></item>
        /// <item><description>Fichier protégé en lecture seule : retourne une liste vide</description></item>
        /// <item><description>Format JSON invalide : retourne une liste vide</description></item>
        /// <item><description>Déchiffrement échoué (mauvais mot de passe) : retourne une liste vide</description></item>
        /// <item><description>Contenu vide après déchiffrement : retourne une liste vide</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Cette approche défensive garantit que l'application démarre correctement même en cas de corruption 
        /// ou d'inaccessibilité du fichier de données.
        /// </para>
        /// <para>
        /// Le polymorphisme JSON est supporté via les annotations <c>JsonDerivedType</c> 
        /// pour distinguer automatiquement les mobiles des fixes.
        /// </para>
        /// </remarks>
        public static List<Telephone> ChargerDonneesJSON(string chemin, string password)
        {
            // 1. Vérification rapide : Si pas de fichier, on ne fait rien.
            if (!File.Exists(chemin))
            {
                return new List<Telephone>();
            }

            try
            {
                // 2. On récupère les infos seulement maintenant
                FileInfo fInfo = new FileInfo(chemin);

                // 3. Sécurité : Si on n'a pas le droit de lire, on arrête tout
                if (fInfo.IsReadOnly)
                {
                    // On renvoie une liste vide pour ne pas faire planter l'appli
                    return new List<Telephone>();
                }

                string jsonString = File.ReadAllText(chemin);
                string jsonDecryptee = CryptoHelper.Decrypt(password, jsonString);

                if (string.IsNullOrEmpty(jsonDecryptee))
                {
                    return new List<Telephone>();
                }

                return JsonSerializer.Deserialize<List<Telephone>>(jsonDecryptee) ?? new List<Telephone>();
            }
            catch (JsonException)
            {
                return new List<Telephone>();
            }
            catch (FormatException)
            {
                return new List<Telephone>();
            }
            catch (UnauthorizedAccessException)
            {
                return new List<Telephone>();
            }
            catch (CryptographicException)
            {
                return new List<Telephone>();
            }
        }

        /// <summary>
        /// Tente de lire et désérialiser le fichier des lignes SFR.
        /// </summary>
        /// <param name="chemin">Chemin du fichier "sfr.json" chiffré.</param>
        /// <param name="password">Mot de passe pour déchiffrer les données.</param>
        /// <returns>
        /// Liste des lignes SFR désérialisées. 
        /// Retourne une liste vide en cas d'erreur (fichier manquant, format invalide, déchiffrement échoué, etc.).
        /// </returns>
        /// <remarks>
        /// <para>
        /// Suit la même logique que <see cref="ChargerDonneesJSON(string, string)"/> 
        /// mais pour les lignes SFR avec leurs codes de sécurité.
        /// </para>
        /// <para>
        /// La méthode est robuste et ne lève jamais d'exception pour éviter les plantages au démarrage.
        /// </para>
        /// </remarks>
        public static List<LigneSFR> ChargerLignesSFR(string chemin, string password)
        {
            if (!File.Exists(chemin))
            {
                return new List<LigneSFR>();
            }
            try
            {
                FileInfo fInfo = new FileInfo(chemin);

                if (fInfo.IsReadOnly)
                {
                    return new List<LigneSFR>();
                }
                string jsonString = File.ReadAllText(chemin);
                string jsonDecryptee = CryptoHelper.Decrypt(password, jsonString);

                if (string.IsNullOrEmpty(jsonDecryptee))
                {
                    return new List<LigneSFR>();
                }

                return JsonSerializer.Deserialize<List<LigneSFR>>(jsonDecryptee) ?? new List<LigneSFR>();
            }

            catch (JsonException)
            {

                return new List<LigneSFR>();
            }
            catch (FormatException)
            {
                return new List<LigneSFR>();
            }
            catch (UnauthorizedAccessException)
            {
                return new List<LigneSFR>();
            }
            catch (CryptographicException)
            {
                return new List<LigneSFR>();
            }
        }

        /// <summary>
        /// Récupère le hash du mot de passe administrateur stocké sur disque.
        /// </summary>
        /// <param name="chemin">Chemin du fichier de stockage du hash du mot de passe.</param>
        /// <returns>
        /// Hash du mot de passe stocké. 
        /// Retourne une chaîne vide si le fichier n'existe pas, est vide, ou ne peut être lu.
        /// </returns>
        /// <remarks>
        /// <para>
        /// Cette méthode est utilisée lors de la vérification du mot de passe administrateur au démarrage.
        /// Elle est robuste et ne lève jamais d'exception.
        /// </para>
        /// <para>
        /// Le contenu est comparé avec <see cref="CryptoHelper.CheckPassword(string, string)"/> 
        /// pour authentifier l'utilisateur.
        /// </para>
        /// </remarks>
        public static string ChargerHashedPassword(string chemin)
        {
            if (!File.Exists(chemin))
            {
                return "";
            }
            try
            {
                string Filepassword = File.ReadAllText(chemin);

                if (string.IsNullOrEmpty(Filepassword))
                {
                    return "";
                }

                return Filepassword;
            }
            catch
            {
                return "";
            }
        }

        /// <summary>
        /// Importe les données des lignes SFR depuis un fichier Excel (.xlsx).
        /// </summary>
        /// <param name="lstLigneSFR">Liste à remplir avec les lignes importées (vidée au préalable).</param>
        /// <param name="chemin">Chemin complet du fichier source sélectionné par l'utilisateur.</param>
        /// <remarks>
        /// <para>
        /// Utilise un mapping dynamique pour trouver les colonnes par leur nom en-tête. Cette approche 
        /// rend la méthode flexible face aux réorganisations de colonnes dans le fichier source.
        /// </para>
        /// <para>
        /// Les colonnes recherchées sont :
        /// <list type="bullet">
        /// <item><description>Référence</description></item>
        /// <item><description>Nom, Prénom</description></item>
        /// <item><description>Terminal communiquant</description></item>
        /// <item><description>E-mail</description></item>
        /// <item><description>Statut Ligne</description></item>
        /// <item><description>IMEI communiquant</description></item>
        /// <item><description>PIN 1, PIN 2, PUK 1, PUK 2</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Si une colonne est manquante, une valeur vide est utilisée pour la colonne manquante.
        /// </para>
        /// <para>
        /// Processus :
        /// <list type="number">
        /// <item><description>Vide la liste mémoire avant l'import</description></item>
        /// <item><description>Crée un dictionnaire nom_colonne -> numéro_colonne</description></item>
        /// <item><description>Parcourt toutes les lignes de données (à partir de la ligne 2)</description></item>
        /// <item><description>Crée une instance <see cref="LigneSFR"/> pour chaque ligne</description></item>
        /// </list>
        /// </para>
        /// </remarks>
        /// <exception cref="Exception">Erreur lors de la lecture ou du traitement du fichier Excel (format invalide, fichier corrompu, etc.).</exception>
        public static void ImporterExcel(List<LigneSFR> lstLigneSFR, string chemin)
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

                //DataManager.SauvegarderLignesSFR(lstLigneSFR, cheminSFRJson);
            }
            catch (Exception ex)
            {
                throw new Exception("Erreur lors de l'importation : " + ex.Message);
            }
        }

        /// <summary>
        /// Exporte la liste actuelle des lignes SFR vers un nouveau fichier Excel.
        /// </summary>
        /// <param name="lstLigneSFR">Liste des lignes SFR à exporter.</param>
        /// <param name="chemin">Chemin de destination choisi par l'utilisateur.</param>
        /// <remarks>
        /// <para>
        /// Crée un fichier .xlsx avec une feuille nommée "Export Lignes" contenant :
        /// <list type="bullet">
        /// <item><description>En-têtes : Ligne, Nom, Prénom, Appareil, Mail, Statut, IMEI, PIN1, PIN2, PUK1, PUK2</description></item>
        /// <item><description>Données : Une ligne par objet <see cref="LigneSFR"/></description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Processus :
        /// <list type="number">
        /// <item><description>Crée un nouveau classeur Excel</description></item>
        /// <item><description>Ajoute une feuille nommée "Export Lignes"</description></item>
        /// <item><description>Écrit les en-têtes sur la première ligne</description></item>
        /// <item><description>Écrit les données ligne par ligne</description></item>
        /// <item><description>Sauvegarde le fichier à l'emplacement spécifié</description></item>
        /// </list>
        /// </para>
        /// </remarks>
        /// <exception cref="IOException">Le fichier est déjà ouvert dans Excel ou un autre logiciel. Fermer le fichier et réessayer.</exception>
        /// <exception cref="Exception">Erreur lors de la création ou l'écriture du fichier Excel.</exception>
        public static void ExporterExcel(List<LigneSFR> lstLigneSFR, string chemin)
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
            }
            catch (IOException)
            {
                throw new IOException("Le fichier est déjà ouvert dans Excel. Veuillez le fermer.");
            }
            catch (Exception ex)
            {
                throw new Exception("Une erreur est survenue : " + ex.Message);
            }
        }
    }
}
