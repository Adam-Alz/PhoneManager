using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneManager.Exceptions
{
    /// <summary>
    /// Exception personnalisée pour les erreurs de règles de gestion de l'application.
    /// Exemple : Donnée manquante, format métier invalide, doublon interdit...
    /// </summary>
    public class PhoneManagerException : Exception
    {
        public PhoneManagerException(string message) : base(message) { }
    }

    public class InvalidMobileFormatException : PhoneManagerException
    {
        public InvalidMobileFormatException(string message) : base(message) {  }
    }

    public class InvalidFixeFormatException : PhoneManagerException
    {
        public InvalidFixeFormatException(string message) : base(message) { }
    }
}
