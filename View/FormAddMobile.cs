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
    public partial class FormAddMobile : Form
    {
        private Form1 parentForm;
        public FormAddMobile(Form1 parent)
        {
            InitializeComponent();
            parentForm = parent;
        }

        private void b_addPhone_Click(object sender, EventArgs e)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(tb_numero.Text)) return;

                tb_numero.Text = tb_numero.Text.Replace(" ", string.Empty);

                if(!long.TryParse(tb_numero.Text, out long numero))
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
            catch(ArgumentOutOfRangeException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch(InvalidMobileFormatException ex)
            {
                MessageBox.Show(ex.Message);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message);
            }

        }
    }
}
