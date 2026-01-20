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
            if (string.IsNullOrWhiteSpace(tb_numero.Text)) return;

            int numero = Convert.ToInt32(tb_numero.Text);
            string nom = tb_nom.Text;
            string prenom = tb_prenom.Text;
            string modele = tb_modele.Text;
            string etat = tb_etat.Text;
            string responsable = tb_respTechnique.Text;
            string mail = tb_mail.Text;
            string dateEmprunt = dtp_dateEmprunt.Text;


            TelephoneMobile nouveauTel = new TelephoneMobile(numero, nom, prenom, modele, responsable, dateEmprunt, etat, mail);


            parentForm.AjouterTelephone(nouveauTel);
            parentForm.Sauvegarder();
            parentForm.RafraichirGrilleTelephone();
            this.Close();
        }
    }
}
