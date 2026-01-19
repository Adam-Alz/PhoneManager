using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneManager.Models
{
    public class LigneSFR
    {
        public string Ligne { get; set; }
        public string Nom { get; set; }
        public string Prenom { get; set; }
        public string Appareil {  get; set; }
        public string Mail {  get; set; }
        public string Statut { get; set; }
        public string Imei { get; set; }
        public string Pin1 { get; set; }
        public string Pin2 { get; set; }
        public string Puk1 { get; set; }
        public string Puk2 { get; set; }

        public LigneSFR() { }

        public LigneSFR(string ligne, string nom, string prenom, string appareil, string mail, string statut, string imei, string pin1, string pin2, string puk1, string puk2)
        {
            Ligne = ligne;
            Nom = nom;
            Prenom = prenom;
            Appareil = appareil;
            Mail = mail;
            Statut = statut;
            Imei = imei;
            Pin1 = pin1;
            Pin2 = pin2;
            Puk1 = puk1;
            Puk2 = puk2;
        }

    }
}
