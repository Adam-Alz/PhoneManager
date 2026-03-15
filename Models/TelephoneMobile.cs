using System.Text.Json.Serialization;
using PhoneManager.Exceptions;

namespace PhoneManager.Models
{
    /// <summary>
    /// Représente un téléphone mobile avec une carte SIM.
    /// </summary>
    /// <remarks>
    /// Hérite de <see cref="Telephone"/>.
    /// Identifié par un numéro de ligne (06 ou 07 + 8 chiffres = 10 chiffres total).
    /// </remarks>
    public class TelephoneMobile : Telephone
    {
        /// <summary>
        /// Numéro de la ligne mobile stocké sans le 0 initial (9 chiffres).
        /// </summary>
        /// <remarks>
        /// Exemples : 612345678 (pour 06 12 34 56 78) ou 712345678 (pour 07 12 34 56 78).
        /// Affiché formaté via <see cref="NumeroAffichage"/>.
        /// </remarks>
        public long Ligne { get; set; }

        /// <summary>
        /// Type d'appareil : toujours "Mobile".
        /// </summary>
        [JsonIgnore]
        public override string TypeAffichage => "Mobile";

        /// <summary>
        /// Numéro de la ligne formaté pour l'affichage (ex: "06 12 34 56 78").
        /// </summary>
        [JsonIgnore]
        public override string NumeroAffichage => Ligne.ToString("00 00 00 00 00");

        /// <summary>
        /// Constructeur paramétré sans argument pour la désérialisation JSON.
        /// </summary>
        public TelephoneMobile() { }

        /// <summary>
        /// Initialise un nouveau téléphone mobile avec validation du numéro et des données.
        /// </summary>
        /// <param name="ligne">Numéro de la ligne sans le 0 initial (9 chiffres : commençant par 6 ou 7).</param>
        /// <param name="nom">Nom du propriétaire.</param>
        /// <param name="prenom">Prénom du propriétaire.</param>
        /// <param name="modele">Modèle du smartphone (ex: "iPhone 14", "Samsung Galaxy S23").</param>
        /// <param name="responsable">Nom du responsable ayant validé l'affectation.</param>
        /// <param name="dateEmprunt">Date d'affectation (format : "dd-MM-yyyy").</param>
        /// <param name="etat">État physique de l'appareil (ex: "Neuf", "Bon", "Endommagé").</param>
        /// <param name="mail">Email professionnel du propriétaire.</param>
        /// <exception cref="ArgumentOutOfRangeException">Le numéro de ligne est négatif.</exception>
        /// <exception cref="InvalidMobileFormatException">Le numéro ne commence pas par 6 ou 7, ou n'a pas exactement 9 chiffres.</exception>
        /// <remarks>
        /// Validations appliquées :
        /// - Le numéro doit être positif
        /// - Doit commencer par 6 ou 7
        /// - Doit avoir exactement 9 chiffres
        /// </remarks>
        public TelephoneMobile(long ligne, string nom, string prenom, string modele, string responsable, string dateEmprunt, string etat, string mail)
            : base(nom, prenom)
        {
            if (ligne < 0) { throw new ArgumentOutOfRangeException(null, "Un numéro de ligne ne peut pas être négatif"); }
            if (!ligne.ToString().StartsWith("6") && !ligne.ToString().StartsWith("7")) { throw new InvalidMobileFormatException("Un numéro de mobile doit commencer par 06 ou 07."); }
            if (ligne.ToString().Length != 9) { throw new InvalidMobileFormatException("Un numéro de mobile doit comporter exactement 10 chiffres."); }
            Ligne = ligne;
            Modele = modele;
            Responsable = responsable;
            DateEmprunt = dateEmprunt;
            Etat = etat;
            Mail = mail;
        }
    }
}