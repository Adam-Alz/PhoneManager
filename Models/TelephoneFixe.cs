using System.Text.Json.Serialization;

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
        public override string NumeroAffichage => IdPoste.ToString();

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
            IdPoste = idPoste;
            Mail = mail;
        }

        public override string ToString()
        {
            return $"Fixe - {Nom} {Prenom} (Poste: {IdPoste})";
        }
    }
}