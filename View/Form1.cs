using PhoneManager.Models;
using PhoneManager.View;
using System.Text.Json;
namespace PhoneManager
{
    public partial class Form1 : Form
    {
        List<Telephone> lstTelephone = new List<Telephone>();
        public Form1()
        {
            InitializeComponent();

            //lstTelephone.Add(new TelephoneMobile(0695595735, "Alizou", "Adam", "MR600", "Sebastien Vingalalon", "14/01/2026", "Neuf"));
            //lstTelephone.Add(new TelephoneFixe(7126, "Sebastien", "Vingalalon"));
            chargement();
            updateLb();
        }

       

        private void tb_search_TextChanged (object sender, EventArgs e)
        {
            updateLb();
        }


        public void addlstTelephone(Telephone tel)
        {
            lstTelephone.Add(tel);
        }


        public void mi_addFixe_Click(object sender, EventArgs e)
        {
            FormAddFixe formAjout = new FormAddFixe(this);
            formAjout.ShowDialog();
        }

        public void mi_addMobile_Click(object sender, EventArgs e)
        {
            FormAddMobile formAjout = new FormAddMobile(this);
            formAjout.ShowDialog();
        }



        public void updateLb()
        {
            dataGridView1.DataSource = null;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = lstTelephone;

            //lb_telephone.DataSource = null;
            //lb_telephone.DataSource = lstTelephone;
            //lb_telephone.DisplayMember = "ToString";
        }

        public void sauvegarde()
        {
            var options = new JsonSerializerOptions { WriteIndented = true };
            string jsonString = JsonSerializer.Serialize(lstTelephone, options);
            File.WriteAllText("data.json", jsonString);
        }

        private void chargement()
        {
            if (File.Exists("data.json"))
            {
                string jsonString = File.ReadAllText("data.json");

                lstTelephone = JsonSerializer.Deserialize<List<Telephone>>(jsonString);
            }
            else
            {
                lstTelephone = new List<Telephone>();
            }
        }

        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            sauvegarde();
        }
    }
}
