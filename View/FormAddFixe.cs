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

namespace PhoneManager.View
{
    /// <summary>
    /// Fenêtre d'ajout d'un téléphone fixe.
    /// </summary>
    /// <remarks>
    /// Permet à l'utilisateur de saisir les informations d'un nouveau poste fixe
    /// (numéro de poste, nom, prénom, email) et de l'ajouter au parc.
    /// </remarks>
    public partial class FormAddFixe : Form
    {
        /// <summary>
        /// Référence vers la fenêtre principale pour ajouter le téléphone à la liste.
        /// </summary>
        private Form1 parentForm;

        /// <summary>
        /// Initialise la fenêtre d'ajout de téléphone fixe.
        /// </summary>
        /// <param name="parent">Fenêtre principale <see cref="Form1"/> parent.</param>
        public FormAddFixe(Form1 parent)
        {
            InitializeComponent();
            parentForm = parent;
        }

        /// <summary>
        /// Traite l'ajout d'un nouveau téléphone fixe.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Processus :
        /// <list type="number">
        /// <item><description>Valide que le numéro de poste n'est pas vide</description></item>
        /// <item><description>Convertit le texte en entier</description></item>
        /// <item><description>Crée un <see cref="TelephoneFixe"/> (avec validation du format)</description></item>
        /// <item><description>Ajoute le téléphone à la liste parent</description></item>
        /// <item><description>Ferme la fenêtre</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Gère les exceptions :
        /// <list type="bullet">
        /// <item><description><see cref="InvalidFixeFormatException"/> : numéro de poste hors plage 0000-9999</description></item>
        /// <item><description><see cref="Exception"/> : autres erreurs</description></item>
        /// </list>
        /// </para>
        /// </remarks>
        private void b_addPhone_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(tb_nbPoste.Text)) return;

            try
            {
                if (!int.TryParse(tb_nbPoste.Text, out int nbPoste))
                {
                    MessageBox.Show("Format du numéro de poste invalide.", "Erreur formatage", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string nom = tb_nom.Text;
                string prenom = tb_prenom.Text;
                string mail = tb_mail.Text;

                TelephoneFixe nouveauTel = new TelephoneFixe(nbPoste, nom, prenom, mail);

                parentForm.AjouterTelephone(nouveauTel);
                this.Close();
            }
            catch (InvalidFixeFormatException ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
