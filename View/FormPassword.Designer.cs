namespace PhoneManager.View
{
    partial class FormPassword
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            l_greetings = new Label();
            gb_account = new GroupBox();
            b_check = new Button();
            l_mdp = new Label();
            tb_password = new TextBox();
            gb_account.SuspendLayout();
            SuspendLayout();
            // 
            // l_greetings
            // 
            l_greetings.AutoSize = true;
            l_greetings.Font = new Font("Segoe UI", 15F);
            l_greetings.Location = new Point(174, 19);
            l_greetings.Name = "l_greetings";
            l_greetings.Size = new Size(106, 28);
            l_greetings.TabIndex = 0;
            l_greetings.Text = "Bienvenue ";
            // 
            // gb_account
            // 
            gb_account.Controls.Add(b_check);
            gb_account.Controls.Add(l_mdp);
            gb_account.Controls.Add(tb_password);
            gb_account.Controls.Add(l_greetings);
            gb_account.Location = new Point(12, 12);
            gb_account.Name = "gb_account";
            gb_account.Size = new Size(469, 154);
            gb_account.TabIndex = 1;
            gb_account.TabStop = false;
            gb_account.Text = "Connexion";
            // 
            // b_check
            // 
            b_check.Location = new Point(149, 103);
            b_check.Name = "b_check";
            b_check.Size = new Size(153, 23);
            b_check.TabIndex = 3;
            b_check.Text = "continuer";
            b_check.UseVisualStyleBackColor = true;
            b_check.Click += button1_Click;
            // 
            // l_mdp
            // 
            l_mdp.AutoSize = true;
            l_mdp.Location = new Point(149, 47);
            l_mdp.Name = "l_mdp";
            l_mdp.Size = new Size(142, 15);
            l_mdp.TabIndex = 2;
            l_mdp.Text = "Entrez votre mot de passe";
            // 
            // tb_password
            // 
            tb_password.Location = new Point(140, 74);
            tb_password.Name = "tb_password";
            tb_password.Size = new Size(178, 23);
            tb_password.TabIndex = 1;
            // 
            // FormPassword
            // 
            AcceptButton = b_check;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(493, 178);
            Controls.Add(gb_account);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "FormPassword";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Authentification";
            gb_account.ResumeLayout(false);
            gb_account.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Label l_greetings;
        private GroupBox gb_account;
        private Label l_mdp;
        private TextBox tb_password;
        private Button b_check;
    }
}