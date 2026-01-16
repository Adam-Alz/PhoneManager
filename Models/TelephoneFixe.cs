using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Nodes;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PhoneManager.Models
{
    public class TelephoneFixe : Telephone
    {
        public int IdPoste { get; set; }

        [JsonIgnore]
        public override string TypeAffichage => "Fixe";

        [JsonIgnore]
        public override string NumeroAffichage => IdPoste.ToString();

        public TelephoneFixe() { }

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
