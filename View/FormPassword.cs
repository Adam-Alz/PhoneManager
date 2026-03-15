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
    /// <summary>
    /// Fenêtre d'authentification et d'inscription pour l'application.
    /// </summary>
    /// <remarks>
    /// <para>
    /// Gère deux cas :
    /// <list type="bullet">
    /// <item><description>Inscription : création du mot de passe administrateur (première utilisation)</description></item>
    /// <item><description>Connexion : vérification du mot de passe (utilisation ultérieure)</description></item>
    /// </list>
    /// </para>
    /// <para>
    /// Le mot de passe doit respecter les critères de sécurité :
    /// <list type="bullet">
    /// <item><description>Minimum 8 caractères</description></item>
    /// <item><description>Au moins un caractère spécial</description></item>
    /// </list>
    /// </para>
    /// </remarks>
    public partial class FormPassword : Form
    {
        private static string nomDossier = "data";

        /// <summary>
        /// Chemin du fichier stockant le hash du mot de passe administrateur.
        /// </summary>
        private static string chemin = Path.Combine(nomDossier, "vault.bin");

        /// <summary>
        /// Mot de passe saisi et validé par l'utilisateur.
        /// </summary>
        /// <remarks>
        /// Défini uniquement si l'authentification est réussie.
        /// Utilisé pour chiffrer/déchiffrer les données de l'application.
        /// </remarks>
        public string MotDePasseSaisi { get; private set; }

        /// <summary>
        /// Initialise la fenêtre d'authentification.
        /// </summary>
        /// <remarks>
        /// Vérifie si le fichier de mot de passe existe :
        /// <list type="bullet">
        /// <item><description>S'il n'existe pas : affiche l'écran d'inscription</description></item>
        /// <item><description>S'il existe : affiche l'écran de connexion</description></item>
        /// </list>
        /// </remarks>
        public FormPassword()
        {
            InitializeComponent();

            if (!Directory.Exists(nomDossier))
            {
                Directory.CreateDirectory(nomDossier);
            }

            if (!File.Exists(chemin))
            {
                gb_account.Text = "Inscription";
                l_mdp.Text = "Veuillez créer votre mot de passe";
            }
        }

        /// <summary>
        /// Traite l'inscription ou la connexion selon le contexte.
        /// </summary>
        /// <remarks>
        /// <para>
        /// Validations appliquées :
        /// <list type="number">
        /// <item><description>Le mot de passe ne doit pas être vide</description></item>
        /// <item><description>Minimum 8 caractères</description></item>
        /// <item><description>Au moins un caractère spécial</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// Processus :
        /// <list type="bullet">
        /// <item><description>Si le fichier n'existe pas : crée un compte (inscription)</description></item>
        /// <item><description>Si le fichier existe : vérifie le mot de passe (connexion)</description></item>
        /// </list>
        /// </para>
        /// <para>
        /// En cas de succès, définit <see cref="MotDePasseSaisi"/> et ferme la fenêtre.
        /// </para>
        /// </remarks>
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
