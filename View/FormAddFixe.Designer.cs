namespace PhoneManager.View
{
    partial class FormAddFixe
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
            tb_nbPoste = new TextBox();
            tb_nom = new TextBox();
            tb_prenom = new TextBox();
            tb_mail = new TextBox();
            groupBox1 = new GroupBox();
            label4 = new Label();
            label3 = new Label();
            label2 = new Label();
            label1 = new Label();
            b_addPhone = new Button();
            groupBox1.SuspendLayout();
            SuspendLayout();
            // 
            // tb_nbPoste
            // 
            tb_nbPoste.Location = new Point(19, 56);
            tb_nbPoste.Name = "tb_nbPoste";
            tb_nbPoste.Size = new Size(100, 23);
            tb_nbPoste.TabIndex = 0;
            // 
            // tb_nom
            // 
            tb_nom.Location = new Point(18, 103);
            tb_nom.Name = "tb_nom";
            tb_nom.Size = new Size(100, 23);
            tb_nom.TabIndex = 1;
            // 
            // tb_prenom
            // 
            tb_prenom.Location = new Point(18, 155);
            tb_prenom.Name = "tb_prenom";
            tb_prenom.Size = new Size(100, 23);
            tb_prenom.TabIndex = 2;
            // 
            // tb_mail
            // 
            tb_mail.Location = new Point(19, 203);
            tb_mail.Name = "tb_mail";
            tb_mail.Size = new Size(186, 23);
            tb_mail.TabIndex = 4;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(tb_mail);
            groupBox1.Controls.Add(tb_nbPoste);
            groupBox1.Controls.Add(tb_nom);
            groupBox1.Controls.Add(tb_prenom);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(211, 247);
            groupBox1.TabIndex = 5;
            groupBox1.TabStop = false;
            groupBox1.Text = "Ajout";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(19, 185);
            label4.Name = "label4";
            label4.Size = new Size(30, 15);
            label4.TabIndex = 8;
            label4.Text = "Mail";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(18, 137);
            label3.Name = "label3";
            label3.Size = new Size(49, 15);
            label3.TabIndex = 7;
            label3.Text = "Prénom";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(18, 85);
            label2.Name = "label2";
            label2.Size = new Size(34, 15);
            label2.TabIndex = 6;
            label2.Text = "Nom";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(19, 38);
            label1.Name = "label1";
            label1.Size = new Size(99, 15);
            label1.TabIndex = 5;
            label1.Text = "Numéro de Poste";
            // 
            // b_addPhone
            // 
            b_addPhone.Location = new Point(56, 265);
            b_addPhone.Name = "b_addPhone";
            b_addPhone.Size = new Size(95, 23);
            b_addPhone.TabIndex = 6;
            b_addPhone.Text = "Ajouter";
            b_addPhone.UseVisualStyleBackColor = true;
            b_addPhone.Click += b_addPhone_Click;
            // 
            // FormAddFixe
            // 
            AcceptButton = b_addPhone;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(235, 298);
            Controls.Add(b_addPhone);
            Controls.Add(groupBox1);
            Name = "FormAddFixe";
            Text = "Ajout téléphone fixe";
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TextBox tb_nbPoste;
        private TextBox tb_nom;
        private TextBox tb_prenom;
        private TextBox tb_mail;
        private GroupBox groupBox1;
        private Label label4;
        private Label label3;
        private Label label2;
        private Label label1;
        private Button b_addPhone;
    }
}