using PhoneManager.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using PhoneManager.Exceptions;
using System.Xml;

namespace PhoneManager.View
{
    /// <summary>
    /// Fenêtre d'ajout d'un téléphone mobile.
    /// </summary>
    /// <remarks>
    /// Permet à l'utilisateur de saisir les informations d'un nouveau mobile
    /// (numéro de ligne, modèle, état, date d'affectation, etc.) et de l'ajouter au parc.
    /// </remarks>
    public partial class FormAddMobile : Form
    {
        /// <summary>
        /// Référence vers la fenêtre principale pour ajouter le téléphone à la liste.
        /// </summary>
        private Form1 parentForm;

        /// <summary>
        /// Initialise la fenêtre d'ajout de téléphone mobile.
        /// </summary>
        /// <param name="parent">Fenêtre principale <see cref="Form1"/> parent.</param>
        public FormAddMobile(Form1 parent)
        {
            InitializeComponent();
            parentForm = parent;
        }

        /// <summary>
        /// Traite l'ajout d'un nouveau téléphone mobile.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Processus :
        /// <list type="number">
        /// <item><description>Valide que le numéro de ligne n'est pas vide</description></item>
        /// <item><description>Supprime les espaces du numéro saisi</description></item>
        /// <item><description>Convertit le texte en entier long</description></item>
        /// <item><description>Récupère les autres champs (nom, prénom, modèle, état, etc.)</description></item>
        /// <item><description>Crée un <see cref="TelephoneMobile"/> (avec validation du format)</description></item>
        /// <item><description>Ajoute le téléphone à la liste parent</description></item>
        /// <item><description>Ferme la fenêtre</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Gère les exceptions :
        /// <list type="bullet">
        /// <item><description><see cref="ArgumentOutOfRangeException"/> : numéro négatif</description></item>
        /// <item><description><see cref="InvalidMobileFormatException"/> : numéro ne commence pas par 6 ou 7, ou n'a pas 9 chiffres</description></item>
        /// <item><description><see cref="Exception"/> : autres erreurs</description></item>
        /// </list>
        /// </para>
        /// </remarks>
        private void b_addPhone_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tb_numero.Text)) return;

                tb_numero.Text = tb_numero.Text.Replace(" ", string.Empty);

                if (!long.TryParse(tb_numero.Text, out long numero))
                {
                    // Si on rentre ici, c'est que ce n'est pas un nombre valide (lettres, ou trop gigantesque)
                    MessageBox.Show("La saisie n'est pas valide. Vérifiez qu'il s'agit bien de chiffres et que le numéro n'est pas trop long.");
                    return;
                }

                string nom = tb_nom.Text;
                string prenom = tb_prenom.Text;
                string modele = tb_modele.Text;
                string etat = tb_etat.Text;
                string responsable = tb_respTechnique.Text;
                string mail = tb_mail.Text;
                string dateEmprunt = dtp_dateEmprunt.Text;

                TelephoneMobile nouveauTel = new TelephoneMobile(numero, nom, prenom, modele, responsable, dateEmprunt, etat, mail);

                parentForm.AjouterTelephone(nouveauTel);
                this.Close();
            }
            catch (ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (InvalidMobileFormatException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
        }
    }
}
