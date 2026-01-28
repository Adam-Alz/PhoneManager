using System.Text.Json.Serialization;
using PhoneManager.Exceptions;

namespace PhoneManager.Models
{
    /// <summary>
    /// Représente un téléphone fixe de bureau.
    /// Hérite de la classe <see cref="Telephone"/>.
    /// </summary>
    public class TelephoneFixe : Telephone
    {
        /// <summary>
        /// Numéro interne du poste (ex: 7126).
        /// </summary>
        public int IdPoste { get; set; }

        [JsonIgnore]
        public override string TypeAffichage => "Fixe";

        [JsonIgnore]
        public override string NumeroAffichage => IdPoste.ToString("0000");

        public TelephoneFixe() { }

        /// <summary>
        /// Initialise un nouveau téléphone fixe.
        /// </summary>
        /// <param name="idPoste">Numéro court du poste</param>
        /// <param name="nom">Nom de l'utilisateur</param>
        /// <param name="prenom">Prénom de l'utilisateur</param>
        /// <param name="mail">Email de l'utilisateur</param>
        public TelephoneFixe(int idPoste, string nom, string prenom, string mail)
            : base(nom, prenom)
        {
            if (idPoste < 0000 || idPoste > 9999) { throw new InvalidFixeFormatException("Un numéro de poste dois obligatoirement avoir 4 chiffres."); }
            IdPoste = idPoste;
            Mail = mail;
        }

        public override string ToString()
        {
            return $"Fixe - {Nom} {Prenom} (Poste: {IdPoste})";
        }
    }
}