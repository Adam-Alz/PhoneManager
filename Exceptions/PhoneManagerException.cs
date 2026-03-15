using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneManager.Exceptions
{
    /// <summary>
    /// Exception personnalisée pour les erreurs de règles de gestion de l'application.
    /// </summary>
    /// <remarks>
    /// Cette exception est levée pour les violations de règles métier telles que :
    /// - Données manquantes ou invalides
    /// - Formats métier non conformes
    /// - Violations des contraintes applicatives
    /// </remarks>
    public class PhoneManagerException : Exception
    {
        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="PhoneManagerException"/> avec un message spécifié.
        /// </summary>
        /// <param name="message">Message d'erreur décrivant le problème rencontré.</param>
        public PhoneManagerException(string message) : base(message) { }
    }

    /// <summary>
    /// Exception levée lorsqu'un numéro de téléphone mobile ne respecte pas le format attendu.
    /// </summary>
    /// <remarks>
    /// Raisons courantes de levée :
    /// - Le numéro ne commence pas par 06 ou 07
    /// - Le nombre de chiffres n'est pas égal à 10
    /// - Le numéro est négatif
    /// </remarks>
    public class InvalidMobileFormatException : PhoneManagerException
    {
        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="InvalidMobileFormatException"/> avec un message spécifié.
        /// </summary>
        /// <param name="message">Message d'erreur décrivant le problème de format du mobile.</param>
        public InvalidMobileFormatException(string message) : base(message) { }
    }

    /// <summary>
    /// Exception levée lorsqu'un numéro de poste fixe ne respecte pas le format attendu.
    /// </summary>
    /// <remarks>
    /// Raisons courantes de levée :
    /// - Le numéro de poste n'a pas exactement 4 chiffres
    /// - La valeur est hors de la plage autorisée (0000 à 9999)
    /// </remarks>
    public class InvalidFixeFormatException : PhoneManagerException
    {
        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="InvalidFixeFormatException"/> avec un message spécifié.
        /// </summary>
        /// <param name="message">Message d'erreur décrivant le problème de format du fixe.</param>
        public InvalidFixeFormatException(string message) : base(message) { }
    }
}