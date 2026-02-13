using System.Text.Json.Serialization;

namespace PhoneManager.Models
{
    /// <summary>
    /// Classe de base abstraite représentant un équipement téléphonique générique.
    /// Sert de parent pour les types spécifiques (Mobile, Fixe).
    /// </summary>
    [JsonDerivedType(typeof(TelephoneMobile), typeDiscriminator: "mobile")]
    [JsonDerivedType(typeof(TelephoneFixe), typeDiscriminator: "fixe")]
    public abstract class Telephone
    {
        /// <summary>
        /// Nom du collaborateur à qui le téléphone est affecté.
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
        /// Propriété virtuelle indiquant le type d'appareil (ex: "Mobile" ou "Fixe").
        /// Utilisée pour l'affichage dans le DataGridView.
        /// </summary>
        [JsonIgnore]
        public virtual string TypeAffichage { get; set; } = "Inconnu";

        /// <summary>
        /// Numéro de téléphone formaté pour l'affichage.
        /// </summary>
        [JsonIgnore]
        public virtual string NumeroAffichage { get; set; } = "Non défini";

        public virtual string Modele { get; set; } = "";
        public virtual string Etat { get; set; } = "";
        public virtual string Responsable { get; set; } = "";
        public virtual string DateEmprunt { get; set; } = DateTime.Now.ToString("dd-MM-yyyy");

        /// <summary>
        /// Constructeur par défaut requis pour la désérialisation JSON.
        /// </summary>
        public Telephone() { }

        /// <summary>
        /// Initialise un nouveau téléphone avec les informations du propriétaire.
        /// </summary>
        /// <param name="nom">Nom du collaborateur</param>
        /// <param name="prenom">Prénom du collaborateur</param>
        public Telephone(string nom, string prenom)
        {
            Nom = nom;
            Prenom = prenom;
        }
    }
}