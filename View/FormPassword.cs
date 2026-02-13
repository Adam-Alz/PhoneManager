using PhoneManager.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace PhoneManager.View
{
    public partial class FormPassword : Form
    {
        private static string chemin = "vault.bin";

        public string MotDePasseSaisi { get; private set; }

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

            if (userPassword.Length < 8)
            {
                MessageBox.Show("Votre mot de passe dois au moins contenir 8 charactères.", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            if (!Regex.IsMatch(userPassword, @"[^a-zA-Z0-9]"))
            {
                MessageBox.Show("Votre mot de passe dois au moins contenir un charactère spécial", "Erreur", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                    bool isPasswordCorrect = CryptoHelper.CheckPassword(filePassword, userPassword);

                    if (isPasswordCorrect)
                    {
                        this.MotDePasseSaisi = userPassword;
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
