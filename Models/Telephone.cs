using System.Text.Json.Serialization;

namespace PhoneManager.Models
{
    /// <summary>
    /// Classe de base abstraite pour tous les équipements téléphoniques.
    /// </summary>
    /// <remarks>
    /// Classe parent commune pour les mobiles et les fixes.
    /// Les propriétés communes (nom, prénom, email) sont définies ici.
    /// Les classes dérivées spécialisent le comportement via override.
    /// </remarks>
    [JsonDerivedType(typeof(TelephoneMobile), typeDiscriminator: "mobile")]
    [JsonDerivedType(typeof(TelephoneFixe), typeDiscriminator: "fixe")]
    public abstract class Telephone
    {
        /// <summary>
        /// Nom du collaborateur propriétaire du téléphone.
        /// </summary>
        public string Nom { get; set; }

        /// <summary>
        /// Prénom du collaborateur.
        /// </summary>
        public string Prenom { get; set; }

        /// <summary>
        /// Adresse email professionnelle du collaborateur.
        /// </summary>
        public string Mail { get; set; }

        /// <summary>
        /// Type d'appareil pour l'affichage ("Mobile" ou "Fixe").
        /// </summary>
        /// <remarks>
        /// Propriété virtuelle surcharge par les classes dérivées.
        /// Ignorée lors de la sérialisation JSON (<see cref="JsonIgnoreAttribute"/>).
        /// </remarks>
        [JsonIgnore]
        public virtual string TypeAffichage { get; set; } = "Inconnu";

        /// <summary>
        /// Numéro de téléphone formaté pour l'affichage.
        /// </summary>
        /// <remarks>
        /// Propriété calculée et ignorée en sérialisation JSON.
        /// Format : dépend de la classe dérivée (ex: "06 12 34 56 78" pour mobile, "7126" pour fixe).
        /// </remarks>
        [JsonIgnore]
        public virtual string NumeroAffichage { get; set; } = "Non défini";

        /// <summary>
        /// Modèle de l'appareil (ex: "iPhone 14", "Cisco 8851").
        /// </summary>
        public virtual string Modele { get; set; } = "";

        /// <summary>
        /// État physique de l'équipement (ex: "Neuf", "Bon", "Endommagé").
        /// </summary>
        public virtual string Etat { get; set; } = "";

        /// <summary>
        /// Nom du responsable ayant validé l'affectation.
        /// </summary>
        public virtual string Responsable { get; set; } = "";

        /// <summary>
        /// Date d'affectation de l'équipement au collaborateur (format : "dd-MM-yyyy").
        /// </summary>
        public virtual string DateEmprunt { get; set; } = DateTime.Now.ToString("dd-MM-yyyy");

        /// <summary>
        /// Constructeur paramétré sans argument pour la désérialisation JSON.
        /// </summary>
        public Telephone() { }

        /// <summary>
        /// Initialise un nouveau téléphone avec le propriétaire.
        /// </summary>
        /// <param name="nom">Nom du collaborateur.</param>
        /// <param name="prenom">Prénom du collaborateur.</param>
        public Telephone(string nom, string prenom)
        {
            Nom = nom;
            Prenom = prenom;
        }
    }
}