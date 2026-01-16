using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using static System.Net.Mime.MediaTypeNames;

namespace PhoneManager.Models
{
    [JsonDerivedType(typeof(TelephoneMobile), typeDiscriminator: "mobile")]
    [JsonDerivedType(typeof(TelephoneFixe), typeDiscriminator: "fixe")]
    public class Telephone
    {
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public  string Mail { get; set; }

        [JsonIgnore]
        public virtual string TypeAffichage { get; set; } = "Inconnu";

        [JsonIgnore]
        public virtual string NumeroAffichage { get; set; } = "Non défini";

        public virtual string Modele { get; set; } = "";
        public virtual string Etat { get; set; } = "";
        public virtual string Responsable { get; set; } = "";
        public virtual string DateEmprunt { get; set; } = "";

        public Telephone() { }
        public Telephone(string nom, string prenom)
        {
            Nom = nom;
            Prenom = prenom;
        }
    }
}