using PhoneManager.Models;
using System.Text.Json;
namespace PhoneManager
{
    public partial class Form1 : Form
    {
        List<Telephone> lstTelephone = new List<Telephone>();
        public Form1()
        {
            InitializeComponent();

            lstTelephone.Add(new TelephoneMobile(0695595735, "Alizou", "Adam", "MR600", "Redmi 9C NFC", "Sebastien Vingalalon", "14/01/2026", "Neuf"));
            lstTelephone.Add(new TelephoneFixe(7126, "Sebastien", "Vingalalon"));
            updateLb();
        }

       

        private void tb_search_TextChanged (object sender, EventArgs e)
        {

        }

        private void b_add_Click(object sender, EventArgs e)
        {

    
            //sauvegarde()
        }




        private void updateLb()
        {
            lb_telephone.DataSource = null;
            lb_telephone.DataSource = lstTelephone;
            lb_telephone.DisplayMember = "ToString";
        }

        private void sauvegarde()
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
    }
}
