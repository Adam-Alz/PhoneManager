namespace PhoneManager.View
{
    partial class FormAddMobile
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
            groupBox1 = new GroupBox();
            dtp_dateEmprunt = new DateTimePicker();
            label7 = new Label();
            tb_mail = new TextBox();
            label6 = new Label();
            tb_respTechnique = new TextBox();
            a = new Label();
            tb_etat = new TextBox();
            label5 = new Label();
            tb_modele = new TextBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            tb_numero = new TextBox();
            label1 = new Label();
            tb_nom = new TextBox();
            tb_prenom = new TextBox();
            b_addPhone = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dtp_dateEmprunt);
            groupBox1.Controls.Add(label7);
            groupBox1.Controls.Add(tb_mail);
            groupBox1.Controls.Add(label6);
            groupBox1.Controls.Add(tb_respTechnique);
            groupBox1.Controls.Add(a);
            groupBox1.Controls.Add(tb_etat);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(tb_modele);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(tb_numero);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(tb_nom);
            groupBox1.Controls.Add(tb_prenom);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(211, 442);
            groupBox1.TabIndex = 6;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ajout";
            // 
            // dtp_dateEmprunt
            // 
            dtp_dateEmprunt.Format = DateTimePickerFormat.Short;
            dtp_dateEmprunt.Location = new Point(10, 413);
            dtp_dateEmprunt.Name = "dtp_dateEmprunt";
            dtp_dateEmprunt.Size = new Size(186, 23);
            dtp_dateEmprunt.TabIndex = 17;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(10, 395);
            label7.Name = "label7";
            label7.Size = new Size(90, 15);
            label7.TabIndex = 16;
            label7.Text = "Date d'emprunt";
            // 
            // tb_mail
            // 
            tb_mail.Location = new Point(10, 360);
            tb_mail.Name = "tb_mail";
            tb_mail.Size = new Size(186, 23);
            tb_mail.TabIndex = 15;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(10, 342);
            label6.Name = "label6";
            label6.Size = new Size(30, 15);
            label6.TabIndex = 14;
            label6.Text = "Mail";
            // 
            // tb_respTechnique
            // 
            tb_respTechnique.Location = new Point(10, 305);
            tb_respTechnique.Name = "tb_respTechnique";
            tb_respTechnique.Size = new Size(124, 23);
            tb_respTechnique.TabIndex = 13;
            // 
            // a
            // 
            a.AutoSize = true;
            a.Location = new Point(10, 287);
            a.Name = "a";
            a.Size = new Size(124, 15);
            a.TabIndex = 12;
            a.Text = "Reponsable technique";
            // 
            // tb_etat
            // 
            tb_etat.Location = new Point(10, 256);
            tb_etat.Name = "tb_etat";
            tb_etat.Size = new Size(100, 23);
            tb_etat.TabIndex = 11;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(10, 238);
            label5.Name = "label5";
            label5.Size = new Size(27, 15);
            label5.TabIndex = 10;
            label5.Text = "État";
            // 
            // tb_modele
            // 
            tb_modele.Location = new Point(10, 205);
            tb_modele.Name = "tb_modele";
            tb_modele.Size = new Size(100, 23);
            tb_modele.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(10, 187);
            label4.Name = "label4";
            label4.Size = new Size(47, 15);
            label4.TabIndex = 8;
            label4.Text = "Modèle";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(6, 76);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 7;
            label3.Text = "Prénom";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(6, 24);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 6;
            label2.Text = "Nom";
            // 
            // tb_numero
            // 
            tb_numero.Location = new Point(6, 150);
            tb_numero.Name = "tb_numero";
            tb_numero.Size = new Size(100, 23);
            tb_numero.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(6, 132);
            label1.Name = "label1";
            label1.Size = new Size(51, 15);
            label1.TabIndex = 5;
            label1.Text = "Numéro";
            // 
            // tb_nom
            // 
            tb_nom.Location = new Point(6, 42);
            tb_nom.Name = "tb_nom";
            tb_nom.Size = new Size(100, 23);
            tb_nom.TabIndex = 1;
            // 
            // tb_prenom
            // 
            tb_prenom.Location = new Point(6, 94);
            tb_prenom.Name = "tb_prenom";
            tb_prenom.Size = new Size(100, 23);
            tb_prenom.TabIndex = 2;
            // 
            // b_addPhone
            // 
            b_addPhone.Location = new Point(67, 460);
            b_addPhone.Name = "b_addPhone";
            b_addPhone.Size = new Size(95, 23);
            b_addPhone.TabIndex = 7;
            b_addPhone.Text = "Ajouter";
            b_addPhone.UseVisualStyleBackColor = true;
            b_addPhone.Click += b_addPhone_Click;
            // 
            // FormAddMobile
            // 
            AcceptButton = b_addPhone;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(235, 498);
            Controls.Add(b_addPhone);
            Controls.Add(groupBox1);
            Name = "FormAddMobile";
            Text = "FormAddMobile";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private TextBox tb_numero;
        private TextBox tb_nom;
        private TextBox tb_prenom;
        private DateTimePicker dtp_dateEmprunt;
        private Label label7;
        private TextBox tb_mail;
        private Label label6;
        private TextBox tb_respTechnique;
        private Label a;
        private TextBox tb_etat;
        private Label label5;
        private TextBox tb_modele;
        private Button b_addPhone;
    }
}