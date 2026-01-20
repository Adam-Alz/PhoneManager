using System.Text.Json.Serialization;

namespace PhoneManager.Models
{
    /// <summary>
    /// Représente un téléphone mobile avec une carte SIM associée.
    /// Hérite de la classe <see cref="Telephone"/>.
    /// </summary>
    public class TelephoneMobile : Telephone
    {
        /// <summary>
        /// Numéro de la ligne mobile (ex: 0612345678).
        /// Stocké en entier, mais affiché avec formatage via NumeroAffichage.
        /// </summary>
        public int Ligne { get; set; }

        [JsonIgnore]
        public override string TypeAffichage => "Mobile";

        [JsonIgnore]
        public override string NumeroAffichage => Ligne.ToString("00 00 00 00 00");

        public TelephoneMobile() { }

        /// <summary>
        /// Constructeur complet pour un téléphone mobile.
        /// </summary>
        /// <param name="ligne">Numéro de la ligne (sans le 0 initial si int)</param>
        /// <param name="nom">Nom du propriétaire</param>
        /// <param name="prenom">Prénom du propriétaire</param>
        /// <param name="modele">Modèle du smartphone</param>
        /// <param name="responsable">Responsable technique ayant validé le prêt</param>
        /// <param name="dateEmprunt">Date de début du prêt</param>
        /// <param name="etat">État physique de l'appareil</param>
        /// <param name="mail">Email du propriétaire</param>
        public TelephoneMobile(int ligne, string nom, string prenom, string modele, string responsable, string dateEmprunt, string etat, string mail)
            : base(nom, prenom)
        {
            Ligne = ligne;
            Modele = modele;
            Responsable = responsable;
            DateEmprunt = dateEmprunt;
            Etat = etat;
            Mail = mail;
        }
    }
}