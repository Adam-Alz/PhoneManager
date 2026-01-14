using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PhoneManager.Models
{
    [JsonDerivedType(typeof(TelephoneMobile), typeDiscriminator: "mobile")]
    [JsonDerivedType(typeof(TelephoneFixe), typeDiscriminator: "fixe")]

    public class Telephone
    {
        public string Nom { get; set; }
        public string Prenom { get; set; }

        public Telephone() { } // Constructeur vide requis pour la sérialisation

        public Telephone(string nom, string prenom)
        {
            this.Nom = nom;
            this.Prenom = prenom;
        }
    }
}
