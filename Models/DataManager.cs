using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace PhoneManager.Models
{
    public static class DataManager
    {
        /// <summary>
        /// Sérialise la liste des téléphones au format JSON et l'écrit dans le fichier "data.json".
        /// Cette méthode est appelée après chaque modification critique (Ajout, Suppr, Edit).
        /// </summary>
        public static void Sauvegarder(List<Telephone> liste, string chemin)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(liste, options);
            string jsonCryptee = CryptoHelper.Encoder(jsonString);
            File.WriteAllText(chemin, jsonCryptee);
        }


        /// <summary>
        /// Sérialise la liste des lignes au format JSON et l'écrit dans le fichier "sfr.json".
        /// Cette méthode est appelée après chaque import et a la fermeture de l'application.
        /// </summary>
        public static void SauvegarderLignesSFR(List<LigneSFR> liste, string chemin)
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(liste, options);
            string jsonCryptee = CryptoHelper.Encoder(jsonString);
            File.WriteAllText(chemin, jsonCryptee);
        }


        /// <summary>
        /// Tente de lire et désérialiser le fichier "data.json" au démarrage.
        /// Crée une liste vide si le fichier n'existe pas.
        /// </summary>
        public static List<Telephone> ChargerDonneesJSON(string chemin)
        {
            if (File.Exists(chemin))
            {

                string jsonString = File.ReadAllText(chemin);
                string jsonDecryptee = CryptoHelper.Decoder(jsonString);

                // Si le décodage échoue (fichier vide ou corrompu), on renvoie une liste vide
                if (string.IsNullOrEmpty(jsonDecryptee))
                {
                    return new List<Telephone>();
                }

                // Utilisation de l'opérateur de coalescence (??) pour garantir une liste non nulle
                return JsonSerializer.Deserialize<List<Telephone>>(jsonDecryptee) ?? new List<Telephone>();
            }
            else
            {
               return new List<Telephone>();
            }
        }


        public static List<LigneSFR> ChargerLignesSFR(string chemin)
        {
            if (File.Exists(chemin))
            {
                string jsonString = File.ReadAllText(chemin);
                string jsonDecryptee = CryptoHelper.Decoder(jsonString);

                if (string.IsNullOrEmpty(jsonDecryptee))
                {
                    return new List<LigneSFR>();
                }

                return JsonSerializer.Deserialize<List<LigneSFR>>(jsonDecryptee) ?? new List<LigneSFR>();
            }
            else
            {
                return new List<LigneSFR>();
            }
        }
    }
}
