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

        public void b_delete_Click(object sender, EventArgs e)
        {
            if (dataGridView1.SelectedRows.Count > 0)
            {
                Telephone tel = (Telephone)dataGridView1.SelectedRows[0].DataBoundItem;

                DialogResult result = MessageBox.Show($"Voulez-vous vraiment supprimer le téléphone de {tel.Nom}, {tel.Prenom} ?",
                    "Confirmation", 
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result == DialogResult.Yes)
                {
                    lstTelephone.Remove(tel);
                    updateLb();
                    sauvegarde();
                }
            }
            else
            {
                MessageBox.Show("Veuillez sélectionner une ligne à supprimer");
            }
        }



        public void updateLb()
        {
            dataGridView1.DataSource = null;
            dataGridView1.AutoGenerateColumns = false;
            dataGridView1.DataSource = lstTelephone;

            // Si la barre de recherche est vide, on affiche tout
            if (string.IsNullOrWhiteSpace(tb_search.Text))
            {
                dataGridView1.DataSource = lstTelephone;
            }
            else
            {
                string recherche = tb_search.Text.ToLower(); 


                var listeFiltree = lstTelephone.Where(t =>
                    (t.Nom ?? "").ToLower().Contains(recherche) ||
                    (t.Prenom ?? "").ToLower().Contains(recherche) ||
                    (t.NumeroAffichage ?? "").Contains(recherche) ||
                    (t.TypeAffichage ?? "").ToLower().Contains(recherche) ||
                    (t.Mail ?? "").ToLower().Contains(recherche) ||
                    (t.DateEmprunt ?? "").ToLower().Contains(recherche) ||
                    (t.Etat ?? "").ToLower().Contains(recherche) ||
                    (t.Modele ?? "").ToLower().Contains(recherche)
                ).ToList();


                dataGridView1.DataSource = null;
                dataGridView1.DataSource = listeFiltree;
            }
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
