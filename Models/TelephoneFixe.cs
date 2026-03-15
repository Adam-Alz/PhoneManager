using System.Text.Json.Serialization;
using PhoneManager.Exceptions;

namespace PhoneManager.Models
{
    /// <summary>
    /// Représente un téléphone fixe de bureau.
    /// </summary>
    /// <remarks>
    /// Hérite de <see cref="Telephone"/>.
    /// Identifié par un numéro de poste interne (4 chiffres : 0000 à 9999).
    /// </remarks>
    public class TelephoneFixe : Telephone
    {
        /// <summary>
        /// Numéro interne du poste (0000 à 9999).
        /// </summary>
        public int IdPoste { get; set; }

        /// <summary>
        /// Type d'appareil : toujours "Fixe".
        /// </summary>
        [JsonIgnore]
        public override string TypeAffichage => "Fixe";

        /// <summary>
        /// Numéro du poste formaté sur 4 chiffres (ex: "0126", "7126").
        /// </summary>
        [JsonIgnore]
        public override string NumeroAffichage => IdPoste.ToString("0000");

        /// <summary>
        /// Constructeur paramétré sans argument pour la désérialisation JSON.
        /// </summary>
        public TelephoneFixe() { }

        /// <summary>
        /// Initialise un nouveau téléphone fixe avec validation du numéro de poste.
        /// </summary>
        /// <param name="idPoste">Numéro du poste (0000 à 9999).</param>
        /// <param name="nom">Nom de l'utilisateur.</param>
        /// <param name="prenom">Prénom de l'utilisateur.</param>
        /// <param name="mail">Email professionnel de l'utilisateur.</param>
        /// <exception cref="InvalidFixeFormatException">Le numéro de poste n'est pas dans la plage 0000-9999.</exception>
        /// <remarks>
        /// Valide que le numéro de poste respecte le format attendu avant de créer l'instance.
        /// </remarks>
        public TelephoneFixe(int idPoste, string nom, string prenom, string mail)
            : base(nom, prenom)
        {
            if (idPoste < 0000 || idPoste > 9999) { throw new InvalidFixeFormatException("Un numéro de poste dois obligatoirement avoir 4 chiffres."); }
            IdPoste = idPoste;
            Mail = mail;
        }

        /// <summary>
        /// Représentation textuelle du téléphone fixe.
        /// </summary>
        /// <returns>Chaîne au format "Fixe - [Nom] [Prénom] (Poste: [numéro])".</returns>
        public override string ToString()
        {
            return $"Fixe - {Nom} {Prenom} (Poste: {IdPoste})";
        }
    }
}