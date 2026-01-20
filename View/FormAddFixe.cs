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

            int nbPoste = Convert.ToInt16(tb_nbPoste.Text);
            string nom = tb_nom.Text;
            string prenom = tb_prenom.Text;
            string mail = tb_mail.Text;

            
            TelephoneFixe nouveauTel = new TelephoneFixe(nbPoste, nom, prenom, mail);


            parentForm.AjouterTelephone(nouveauTel);
            parentForm.Sauvegarder();
            parentForm.RafraichirGrilleTelephone();
            this.Close();
        }
    }
}
