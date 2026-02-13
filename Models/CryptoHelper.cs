using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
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


        /// <summary>
        /// Transforme un mot de passe clair en chaine de charactère hexadecimal 
        /// </summary>
        /// <param name="password"></param>
        /// <param name="salt"></param>
        /// <returns></returns>
        public static string HashPassword(string password, string saltHex = null)
        {
            byte[] salt;

            if (string.IsNullOrEmpty(password)) return "";

            if (string.IsNullOrWhiteSpace(saltHex))
            {
                salt = RandomNumberGenerator.GetBytes(16);
            }
            else
            {
                salt = Convert.FromHexString(saltHex);
            }
                try
                {
                    byte[] inputBytes = Encoding.UTF8.GetBytes(password);

                    byte[] combinedBytes = new byte[salt.Length + inputBytes.Length];

                    Buffer.BlockCopy(salt, 0, combinedBytes, 0, salt.Length);
                    Buffer.BlockCopy(inputBytes, 0, combinedBytes, 16, inputBytes.Length);

                    using (SHA256 sha256 = SHA256.Create())
                    {
                        byte[] hashBytes = sha256.ComputeHash(combinedBytes);
                        byte[] finalBlock = new byte[salt.Length + hashBytes.Length];

                        Buffer.BlockCopy(salt, 0, finalBlock, 0, salt.Length);
                        Buffer.BlockCopy(hashBytes, 0, finalBlock, 16, hashBytes.Length);

                        return Convert.ToHexString(finalBlock);
                    }
                }
                catch
                {
                    return "";
                }
        }


        public static bool checkPassword(string filePassword, string userPassword)
        {
            try
            {
                string salt = filePassword.Substring(0, 32);
                string hash = filePassword.Substring(32);

                string HasheduserPassword = HashPassword(userPassword, salt);

                if (HasheduserPassword.Substring(32) == hash)
                {
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }
    }
}
