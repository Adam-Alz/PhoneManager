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
    public static class DataManager
    {
        /// <summary>
        /// Sérialise la liste des téléphones au format JSON et l'écrit dans le fichier "data.json".
        /// Cette méthode est appelée après chaque modification critique (Ajout, Suppr, Edit).
        /// </summary>
        public static void Sauvegarder(List<Telephone> liste, string chemin, string password)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(liste, options);
            string jsonCryptee = CryptoHelper.Encrypt(password, jsonString);

            File.WriteAllText(chemin, jsonCryptee);
        }


        /// <summary>
        /// Sérialise la liste des lignes au format JSON et l'écrit dans le fichier "sfr.json".
        /// Cette méthode est appelée après chaque import et a la fermeture de l'application.
        /// </summary>
        public static void SauvegarderLignesSFR(List<LigneSFR> liste, string chemin, string password)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(liste, options);
            string jsonCryptee = CryptoHelper.Encrypt(password, jsonString);
            File.WriteAllText(chemin, jsonCryptee);
        }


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
                throw new PathTooLongException("Le chemin d’accès spécifié, le nom de fichier ou les deux dépassent la longueur maximale définie par le système. Détail : " + ex.Message);
            }
            catch (DirectoryNotFoundException ex)
            {
                throw new DirectoryNotFoundException("Le chemin spécifié n’est pas valide (par exemple, il se trouve sur un lecteur non mappé). Détail : " + ex.Message);
            }
            catch (IOException ex)
            {
                throw new IOException("Une erreur d’E/S s’est produite lors de l’ouverture du fichier. Détail : " + ex.Message);
            }
            catch (UnauthorizedAccessException ex)
            {
                throw new UnauthorizedAccessException("Chemin spécifié un fichier en lecture seule. Détail : " + ex.Message);
            }
        }


        /// <summary>
        /// Tente de lire et désérialiser le fichier "data.json" au démarrage.
        /// Crée une liste vide si le fichier n'existe pas.
        /// </summary>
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
                // Fichier JSON cassé -> On repart à zéro
                return new List<Telephone>();
            }
            catch (FormatException)
            {
                // Décryptage impossible -> On repart à zéro
                return new List<Telephone>();
            }
            catch (UnauthorizedAccessException)
            {
                // Problème de droits -> On repart à zéro
                return new List<Telephone>();
            }
        }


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
        }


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
        /// Utilise un mapping dynamique pour trouver les colonnes par leur nom (En-tête).
        /// </summary>
        /// <param name="chemin">Chemin complet du fichier source sélectionné par l'utilisateur.</param>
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
        /// <param name="chemin">Chemin de destination choisi par l'utilisateur.</param>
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
