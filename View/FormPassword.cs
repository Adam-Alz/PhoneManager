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
    public partial class FormPassword : Form
    {
        private static string chemin = "vault.bin";

        public FormPassword()
        {
            InitializeComponent();

            if (!File.Exists(chemin))
            {
                gb_account.Text = "Inscription";
                l_mdp.Text = "Veuillez créer votre mot de passe";
            }
            


        }

        private void button1_Click(object sender, EventArgs e)
        {
            string userPassword = tb_password.Text;

            if (string.IsNullOrWhiteSpace(userPassword))
            {
                MessageBox.Show("Veuillez entrer un mot de passe.");
                return;
            }


            try
            {
                if (!File.Exists(chemin))
                {
                    string hashedPassword = CryptoHelper.HashPassword(userPassword);
                    DataManager.SauvegarderPassword(chemin, hashedPassword);
                    MessageBox.Show("Compte créé avec succès ! Vous pouvez maintenant vous connecter.");

                    gb_account.Text = "Connexion";
                    l_mdp.Text = "Entrez votre mot de passe";

                    return;
                }
                else
                {
                    string filePassword = DataManager.ChargerHashedPassword(chemin);
                    bool isPasswordCorrect = CryptoHelper.checkPassword(filePassword, userPassword);

                    if (isPasswordCorrect)
                    {
                        MessageBox.Show("Mot de passe correct, Bienvenue !");
                        this.DialogResult = DialogResult.OK;
                        this.Close();
                    }
                    else
                    {
                        MessageBox.Show("Mot de passe incorrect !", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
            }
            catch (ArgumentNullException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (ArgumentException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (PathTooLongException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (DirectoryNotFoundException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (IOException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (UnauthorizedAccessException ex)
            {
                MessageBox.Show(ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Une erreur est survenue : " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
