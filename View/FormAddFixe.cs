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
    public partial class FormAddFixe : Form
    {
        private Form1 parentForm;
        public FormAddFixe(Form1 parent)
        {
            InitializeComponent();
            parentForm = parent;
        }

        private void b_addPhone_Click(object sender, EventArgs e)
        {
            
            if (string.IsNullOrWhiteSpace(tb_nbPoste.Text)) return;


            try
            {
                if (!int.TryParse(tb_nbPoste.Text, out int nbPoste))
                {
                    MessageBox.Show("Format du numéro de poste invalide.", "Erreur formatage",  MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                string nom = tb_nom.Text;
                string prenom = tb_prenom.Text;
                string mail = tb_mail.Text;


                TelephoneFixe nouveauTel = new TelephoneFixe(nbPoste, nom, prenom, mail);


                parentForm.AjouterTelephone(nouveauTel);
                this.Close();
            }
            catch(InvalidFixeFormatException ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch(Exception ex)
            {
                MessageBox.Show(ex.Message, "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
