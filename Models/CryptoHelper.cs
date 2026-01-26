using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneManager.Models
{
    /// <summary>
    /// Classe utilitaire statique pour gérer l'encodage et le décodage des données.
    /// Permet d'obfusquer les fichiers JSON pour qu'ils ne soient pas lisibles directement.
    /// </summary>
    public static class CryptoHelper
    {
        /// <summary>
        /// Transforme un texte clair en chaîne Base64 illisible.
        /// </summary>
        public static string Encoder(string texte)
        {
            if (string.IsNullOrEmpty(texte)) { return ""; }
            byte[] bytesTab = System.Text.Encoding.UTF8.GetBytes(texte);
            string r = Convert.ToBase64String(bytesTab);
            return r;
        }

        /// <summary>
        /// Retransforme une chaîne Base64 en texte clair original.
        /// </summary>
        public static string Decoder(string texte)
        {
            if (string.IsNullOrEmpty(texte)) return ""; 
            try
            {
                byte[] t = Convert.FromBase64String(texte);
                string r = System.Text.Encoding.UTF8.GetString(t);
                return r;
            }
            catch
            {
                return "";
            }
        }
    }
}
