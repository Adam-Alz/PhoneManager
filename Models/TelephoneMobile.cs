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

        // On garde uniquement les overrides de logique spéciale
        public override string TypeAffichage => "Mobile";
        public override string NumeroAffichage => Ligne.ToString("00 00 00 00 00");

        public TelephoneMobile() { }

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

        //public override string ToString()
        //{
        //    return $"Mobile - {Nom} {Prenom} ({Generation}), ({Modele}), (Date d'emprunt: {DateEmprunt}), ({Etat}), (Responsable Technique: {Responsable})";
        //}
    }
}
