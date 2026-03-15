using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace PhoneManager.Models
{
    /// <summary>
    /// Représente une ligne SFR (fournisseur de services télécom) avec ses informations d'abonnement.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Cette classe encapsule les données relatives à une ligne SFR importée depuis un fichier Excel ou stockée en JSON.
    /// Elle inclut :
    /// <list type="bullet">
    /// <item><description>L'identifiant et les informations du souscripteur (nom, prénom, email)</description></item>
    /// <item><description>Les caractéristiques du terminal communiquant</description></item>
    /// <item><description>Le statut d'activation de la ligne</description></item>
    /// <item><description>Les codes de sécurité (PIN 1/2, PUK 1/2) pour l'accès SIM</description></item>
    /// <item><description>Le numéro IMEI (International Mobile Equipment Identity) du terminal</description></item>
    /// </list>
    /// </para>
    /// <para>
    /// Les instances sont :
    /// <list type="bullet">
    /// <item><description>Importées depuis des fichiers Excel via <see cref="DataManager.ImporterExcel(List{LigneSFR}, string)"/></description></item>
    /// <item><description>Sérialisées au format JSON et chiffrées lors de la sauvegarde</description></item>
    /// <item><description>Exportées vers Excel pour transmission ou archivage</description></item>
    /// </list>
    /// </para>
    /// </remarks>
    public class LigneSFR
    {
        /// <summary>
        /// Numéro de référence unique de la ligne SFR.
        /// </summary>
        /// <remarks>
        /// Identifiant unique attribué par SFR pour identifier la ligne.
        /// Typiquement un numéro de contrat ou de dossier.
        /// </remarks>
        public string Ligne { get; set; }

        /// <summary>
        /// Nom du titulaire de la ligne.
        /// </summary>
        /// <remarks>
        /// Nom complet ou nom de famille du souscripteur à qui est associée la ligne.
        /// </remarks>
        public string Nom { get; set; }

        /// <summary>
        /// Prénom du titulaire de la ligne.
        /// </summary>
        public string Prenom { get; set; }

        /// <summary>
        /// Modèle et marque du terminal communiquant associé à la ligne.
        /// </summary>
        /// <remarks>
        /// Exemple : "iPhone 14", "Samsung Galaxy S23", "Apple iPad", etc.
        /// Permet l'identification de l'équipement lié à l'abonnement.
        /// </remarks>
        public string Appareil { get; set; }

        /// <summary>
        /// Adresse email du titulaire de la ligne.
        /// </summary>
        /// <remarks>
        /// Email professionnel ou personnel associé au compte SFR.
        /// Utilisé pour les communications et les notifications.
        /// </remarks>
        public string Mail { get; set; }

        /// <summary>
        /// État d'activation de la ligne.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Valeurs typiques :
        /// <list type="bullet">
        /// <item><description>"Activée" : La ligne est active et fonctionnelle</description></item>
        /// <item><description>"Suspendue" : La ligne est temporairement suspendue</description></item>
        /// <item><description>"Résilié" : L'abonnement a été résilié</description></item>
        /// <item><description>"En attente" : Activation en cours</description></item>
        /// </list>
        /// </para>
        /// </remarks>
        public string Statut { get; set; }

        /// <summary>
        /// Numéro IMEI (International Mobile Equipment Identity) du terminal.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Identifiant unique de 15 chiffres qui identifie de manière univoque le terminal mobile.
        /// Permet :
        /// <list type="bullet">
        /// <item><description>L'identification physique du téléphone</description></item>
        /// <item><description>Le suivi de l'équipement en cas de perte ou vol</description></item>
        /// <item><description>La gestion des garanties et de la conformité</description></item>
        /// </list>
        /// </para>
        /// </remarks>
        public string Imei { get; set; }

        /// <summary>
        /// Code PIN 1 (Identification Number 1) de la carte SIM.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Code de 4 chiffres permettant de verrouiller/déverrouiller la carte SIM.
        /// Utilisé au démarrage du terminal pour authentifier la SIM.
        /// </para>
        /// <para>
        /// Après 3 tentatives échouées, le code PUK 1 est nécessaire pour débloquer la SIM.
        /// </para>
        /// </remarks>
        public string Pin1 { get; set; }

        /// <summary>
        /// Code PIN 2 (Identification Number 2) de la carte SIM.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Code de 4 chiffres pour certaines opérations secondaires de la SIM
        /// (modification de paramètres, gestion des services supplémentaires).
        /// </para>
        /// <para>
        /// Après 3 tentatives échouées, le code PUK 2 est nécessaire pour débloquer.
        /// </para>
        /// </remarks>
        public string Pin2 { get; set; }

        /// <summary>
        /// Code PUK 1 (Personal Unblocking Key 1) de la carte SIM.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Code de 8 chiffres permettant de débloquer la carte SIM si le PIN 1 a été saisi 
        /// 3 fois de manière incorrecte.
        /// </para>
        /// <para>
        /// Clé de déblocage critique à conserver en lieu sûr, car après 10 tentatives échouées 
        /// avec ce code, la SIM devient inutilisable.
        /// </para>
        /// </remarks>
        public string Puk1 { get; set; }

        /// <summary>
        /// Code PUK 2 (Personal Unblocking Key 2) de la carte SIM.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Code de 8 chiffres permettant de débloquer la carte SIM si le PIN 2 a été saisi 
        /// 3 fois de manière incorrecte.
        /// </para>
        /// <para>
        /// Utilisé pour débloquer les modifications de paramètres de la SIM.
        /// </para>
        /// </remarks>
        public string Puk2 { get; set; }

        /// <summary>
        /// Initialise une nouvelle instance vide de la classe <see cref="LigneSFR"/>.
        /// </summary>
        /// <remarks>
        /// Constructeur paramétré utilisé pour la désérialisation JSON ou la création 
        /// d'instances sans initialisation immédiate des propriétés.
        /// </remarks>
        public LigneSFR() { }

        /// <summary>
        /// Initialise une nouvelle instance de la classe <see cref="LigneSFR"/> avec toutes les informations requises.
        /// </summary>
        /// <param name="ligne">Numéro de référence unique de la ligne SFR.</param>
        /// <param name="nom">Nom du titulaire de la ligne.</param>
        /// <param name="prenom">Prénom du titulaire de la ligne.</param>
        /// <param name="appareil">Modèle et marque du terminal communiquant (ex: "iPhone 14").</param>
        /// <param name="mail">Adresse email du titulaire de la ligne.</param>
        /// <param name="statut">État d'activation de la ligne (ex: "Activée", "Suspendue").</param>
        /// <param name="imei">Numéro IMEI du terminal (15 chiffres).</param>
        /// <param name="pin1">Code PIN 1 de la carte SIM.</param>
        /// <param name="pin2">Code PIN 2 de la carte SIM.</param>
        /// <param name="puk1">Code PUK 1 de déblocage SIM (8 chiffres).</param>
        /// <param name="puk2">Code PUK 2 de déblocage SIM (8 chiffres).</param>
        /// <remarks>
        /// <para>
        /// Ce constructeur est utilisé lors de l'import depuis Excel via <see cref="DataManager.ImporterExcel(List{LigneSFR}, string)"/>
        /// pour créer une nouvelle instance avec toutes les données extraites du fichier source.
        /// </para>
        /// <para>
        /// Les codes de sécurité (PIN, PUK) doivent être conservés de manière confidentielle 
        /// et ne doivent jamais être exposés en clair dans les logs ou les interfaces.
        /// </para>
        /// </remarks>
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
