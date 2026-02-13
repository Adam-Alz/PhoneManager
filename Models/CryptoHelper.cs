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

        public static string Encrypt(string password, string texte)
        {
            byte[] key = GetKeyFromPassword(password);
            byte[] IV = GenerateIV();

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = IV;

                using (MemoryStream ms = new MemoryStream())
                {

                    ms.Write(IV, 0, IV.Length);


                    using (ICryptoTransform encryptor = aes.CreateEncryptor())
                    {
                        using (CryptoStream cs = new CryptoStream(ms, encryptor, CryptoStreamMode.Write))
                        using (StreamWriter sw = new StreamWriter(cs))
                        {
                            sw.Write(texte);
                        }
                    }


                    return Convert.ToHexString(ms.ToArray());
                }
            }
        }


        public static string Decrypt(string password, string texte)
        {
            byte[] cipher = Convert.FromHexString(texte.Substring(32));

            byte[] IV = Convert.FromHexString(texte.Substring(0, 32));

            byte[] key = GetKeyFromPassword(password);

            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = IV;

                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                {
                    using (MemoryStream ms = new MemoryStream(cipher))
                    using (CryptoStream cs = new CryptoStream(ms, decryptor, CryptoStreamMode.Read))
                    using (StreamReader sr = new StreamReader(cs))
                    {
                        return sr.ReadToEnd();
                    }
                }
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


        public static bool CheckPassword(string filePassword, string userPassword)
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




        public static byte[] GetKeyFromPassword(string password)
        {
            byte[] bytePassword = Encoding.UTF8.GetBytes(password);

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashedPassword = sha256.ComputeHash(bytePassword);
                return hashedPassword;
            }
        }

        public static byte[] GenerateIV()
        {
            return RandomNumberGenerator.GetBytes(16);
        }
    }
}
