using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace PhoneManager.Models
{
    public class TelephoneMobile : Telephone
    {
        public int Ligne { get; set; }
        public string Modele { get; set; }
        public string Generation { get; set; }
        public string Responsable { get; set; }
        public string DateEmprunt { get; set; }
        public string Etat { get; set; }

        public TelephoneMobile() { }

        public TelephoneMobile(int ligne, string nom, string prenom, string modele, string generation, string responsable, string dateEmprunt, string etat)
            : base(nom, prenom)
        {
            this.Ligne = ligne;
            this.Modele = modele;
            this.Generation = generation;
            this.Responsable = responsable;
            this.DateEmprunt = dateEmprunt;
            this.Etat = etat;
        }

        public override string ToString()
        {
            return $"Mobile - {Nom} {Prenom} ({Generation}), ({Modele}), (Date d'emprunt: {DateEmprunt}), ({Etat}), (Responsable Technique: {Responsable})";
        }
    }
}
