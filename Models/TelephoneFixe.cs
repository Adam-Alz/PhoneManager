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

        public TelephoneFixe() { }

        public TelephoneFixe(int idPoste, string nom, string prenom)
            : base(nom, prenom)
        {
            this.IdPoste = idPoste;
        }

        public override string ToString()
        {
            return $"Fixe - {Nom} {Prenom} (Poste: {IdPoste})";
        }
    }
}
