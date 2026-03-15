using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace PhoneManager.Models
{
    /// <summary>
    /// Classe utilitaire statique pour gérer le chiffrement, le déchiffrement et le hachage des données.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Utilise l'algorithme AES (Advanced Encryption Standard) pour chiffrer les fichiers JSON 
    /// afin qu'ils ne soient pas lisibles directement. Les mots de passe sont hachés via SHA256 avec salt aléatoire.
    /// </para>
    /// <para>
    /// Fonctionnalités principales :
    /// <list type="bullet">
    /// <item><description><see cref="Encrypt(string, string)"/> : Chiffre du contenu avec une clé dérivée du mot de passe</description></item>
    /// <item><description><see cref="Decrypt(string, string)"/> : Déchiffre le contenu</description></item>
    /// <item><description><see cref="HashPassword(string, string)"/> : Hache le mot de passe avec SHA256 + salt</description></item>
    /// <item><description><see cref="CheckPassword(string, string)"/> : Vérifie un mot de passe contre son hash</description></item>
    /// </list>
    /// </para>
    /// </remarks>
    public static class CryptoHelper
    {
        /// <summary>
        /// Chiffre un texte en clair avec l'algorithme AES en utilisant une clé dérivée du mot de passe.
        /// </summary>
        /// <param name="password">Mot de passe servant de base à la génération de la clé de chiffrement.</param>
        /// <param name="texte">Texte à chiffrer (contenu JSON typiquement).</param>
        /// <returns>Chaîne hexadécimale contenant l'IV suivi du texte chiffré.</returns>
        /// <remarks>
        /// <para>
        /// L'algorithme fonctionne ainsi :
        /// <list type="number">
        /// <item><description>Génère une clé AES 256 bits à partir du mot de passe (SHA256)</description></item>
        /// <item><description>Génère un IV aléatoire de 16 octets</description></item>
        /// <item><description>Chiffre le texte via AES en mode CBC</description></item>
        /// <item><description>Concatène l'IV avec le contenu chiffré et encode en hexadécimal</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Le format retourné est : [IV en hex - 32 caractères] + [texte chiffré en hex].
        /// </para>
        /// </remarks>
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

        /// <summary>
        /// Déchiffre un texte au format hexadécimal produit par <see cref="Encrypt(string, string)"/>.
        /// </summary>
        /// <param name="password">Mot de passe utilisé lors du chiffrement.</param>
        /// <param name="texte">Chaîne hexadécimale contenant l'IV (premiers 32 caractères) et le texte chiffré.</param>
        /// <returns>Texte en clair déchiffré.</returns>
        /// <remarks>
        /// <para>
        /// Extrait l'IV des 32 premiers caractères hexadécimaux, puis déchiffre le reste.
        /// </para>
        /// <para>
        /// Si le mot de passe est incorrect ou le format invalide, lève une <see cref="CryptographicException"/>.
        /// </para>
        /// </remarks>
        /// <exception cref="FormatException">Le format hexadécimal du texte est invalide.</exception>
        /// <exception cref="CryptographicException">Le déchiffrement a échoué (mot de passe incorrect probable).</exception>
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
        /// Transforme un mot de passe en clair en sa représentation hachée et salée via SHA256.
        /// </summary>
        /// <param name="password">Mot de passe à hacher. Si null ou vide, retourne une chaîne vide.</param>
        /// <param name="saltHex">Salt en format hexadécimal. Si null ou vide, un salt aléatoire de 16 octets est généré.</param>
        /// <returns>
        /// Chaîne hexadécimale au format : [salt (32 caractères)] + [hash SHA256 (64 caractères)].
        /// Retourne une chaîne vide si le mot de passe est null ou vide, ou en cas d'erreur.
        /// </returns>
        /// <remarks>
        /// <para>
        /// Le processus fonctionne ainsi :
        /// <list type="number">
        /// <item><description>Génère ou récupère le salt (16 octets)</description></item>
        /// <item><description>Concatène le salt et le mot de passe (UTF-8)</description></item>
        /// <item><description>Hache la concaténation via SHA256</description></item>
        /// <item><description>Retourne salt + hash en format hexadécimal</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Le salt aléatoire garantit que deux mêmes mots de passe produisent des hashes différents,
        /// offrant une meilleure sécurité contre les attaques par dictionnaire.
        /// </para>
        /// <para>
        /// Le format retourné permet la vérification ultérieure via <see cref="CheckPassword(string, string)"/>.
        /// </para>
        /// </remarks>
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

        /// <summary>
        /// Vérifie qu'un mot de passe correspond à son hash stocké précédemment.
        /// </summary>
        /// <param name="filePassword">Hash stocké au format : [salt (32 caractères hex)] + [hash (64 caractères hex)].</param>
        /// <param name="userPassword">Mot de passe saisi par l'utilisateur à vérifier.</param>
        /// <returns>true si le mot de passe correspond au hash ; false sinon.</returns>
        /// <remarks>
        /// <para>
        /// Utilise le salt stocké dans le hash pour hacher le mot de passe utilisateur 
        /// et compare les résultats. Retourne false en cas d'exception (format invalide, etc.).
        /// </para>
        /// <para>
        /// Cette approche offre une sécurité renforcée grâce au salt unique par enregistrement.
        /// </para>
        /// </remarks>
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

        /// <summary>
        /// Génère une clé de chiffrement AES (256 bits) à partir d'un mot de passe via SHA256.
        /// </summary>
        /// <param name="password">Mot de passe en clair.</param>
        /// <returns>Tableau de 32 octets (256 bits) représentant la clé AES.</returns>
        /// <remarks>
        /// <para>
        /// Utilisé en interne pour dériver une clé de chiffrement déterministe depuis le mot de passe.
        /// Le même mot de passe produit toujours la même clé.
        /// </para>
        /// <para>
        /// Note : Cette approche sans salt est appropriée ici car l'IV fourni aléatoirement 
        /// offre la propriété de non-déterminisme requise pour la sécurité du chiffrement par bloc.
        /// </para>
        /// </remarks>
        public static byte[] GetKeyFromPassword(string password)
        {
            byte[] bytePassword = Encoding.UTF8.GetBytes(password);

            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashedPassword = sha256.ComputeHash(bytePassword);
                return hashedPassword;
            }
        }

        /// <summary>
        /// Génère un vecteur d'initialisation (IV) aléatoire pour AES.
        /// </summary>
        /// <returns>Tableau de 16 octets (128 bits) contenant des valeurs aléatoires cryptographiquement sécurisées.</returns>
        /// <remarks>
        /// <para>
        /// Chaque appel produit un nouvel IV unique, ce qui est essentiel pour la sécurité :
        /// <list type="bullet">
        /// <item><description>Chiffrer deux fois le même texte avec le même mot de passe produit des résultats différents</description></item>
        /// <item><description>Empêche les attaques par analyse de motifs</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// L'IV est stocké en début du résultat chiffré pour pouvoir le récupérer lors du déchiffrement.
        /// </para>
        /// </remarks>
        public static byte[] GenerateIV()
        {
            return RandomNumberGenerator.GetBytes(16);
        }
    }
}
