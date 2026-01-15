using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneManager.Models
{
    public class TelephoneFixe : Telephone
    {
        public int IdPoste { get; set; }

        public override string TypeAffichage => "Fixe";
        public override string NumeroAffichage => IdPoste.ToString();

        public TelephoneFixe() { }

        public TelephoneFixe(int idPoste, string nom, string prenom, string mail)
            : base(nom, prenom)
        {
            IdPoste = idPoste;
        }

        public override string ToString()
        {
            return $"Fixe - {Nom} {Prenom} (Poste: {IdPoste})";
        }
    }
}
