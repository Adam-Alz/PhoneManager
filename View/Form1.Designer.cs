namespace PhoneManager
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            groupBox1 = new GroupBox();
            dataGridView1 = new DataGridView();
            Type = new DataGridViewTextBoxColumn();
            Nom = new DataGridViewTextBoxColumn();
            Prenom = new DataGridViewTextBoxColumn();
            Numero = new DataGridViewTextBoxColumn();
            Modele = new DataGridViewTextBoxColumn();
            etat = new DataGridViewTextBoxColumn();
            responsableTechnique = new DataGridViewTextBoxColumn();
            DateEmprunt = new DataGridViewTextBoxColumn();
            mail = new DataGridViewTextBoxColumn();
            lb_telephone = new ListBox();
            groupBox2 = new GroupBox();
            tb_search = new TextBox();
            groupBox3 = new GroupBox();
            b_delete = new Button();
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            mi_addFixe = new ToolStripMenuItem();
            mi_addMobile = new ToolStripMenuItem();
            mi_ligneSFR = new ToolStripMenuItem();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dataGridView1);
            groupBox1.Location = new Point(12, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1019, 244);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Information";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { Type, Nom, Prenom, Numero, Modele, etat, responsableTechnique, DateEmprunt, mail });
            dataGridView1.Location = new Point(6, 21);
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(1007, 217);
            dataGridView1.TabIndex = 4;
            // 
            // Type
            // 
            Type.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Type.DataPropertyName = "TypeAffichage";
            Type.FillWeight = 228.426437F;
            Type.HeaderText = "Type";
            Type.Name = "Type";
            Type.Width = 50;
            // 
            // Nom
            // 
            Nom.DataPropertyName = "Nom";
            Nom.FillWeight = 83.94669F;
            Nom.HeaderText = "Nom";
            Nom.Name = "Nom";
            // 
            // Prenom
            // 
            Prenom.DataPropertyName = "Prenom";
            Prenom.FillWeight = 83.94669F;
            Prenom.HeaderText = "Prénom";
            Prenom.Name = "Prenom";
            // 
            // Numero
            // 
            Numero.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            Numero.DataPropertyName = "NumeroAffichage";
            Numero.FillWeight = 83.94669F;
            Numero.HeaderText = "Numéro";
            Numero.Name = "Numero";
            // 
            // Modele
            // 
            Modele.DataPropertyName = "Modele";
            Modele.FillWeight = 83.94669F;
            Modele.HeaderText = "Modèle";
            Modele.Name = "Modele";
            // 
            // etat
            // 
            etat.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            etat.DataPropertyName = "Etat";
            etat.FillWeight = 83.94669F;
            etat.HeaderText = "État";
            etat.Name = "etat";
            etat.Width = 70;
            // 
            // responsableTechnique
            // 
            responsableTechnique.DataPropertyName = "Responsable";
            responsableTechnique.FillWeight = 83.94669F;
            responsableTechnique.HeaderText = "Responsable Technique";
            responsableTechnique.Name = "responsableTechnique";
            // 
            // DateEmprunt
            // 
            DateEmprunt.AutoSizeMode = DataGridViewAutoSizeColumnMode.None;
            DateEmprunt.DataPropertyName = "DateEmprunt";
            DateEmprunt.FillWeight = 83.94669F;
            DateEmprunt.HeaderText = "Date d'emprunt";
            DateEmprunt.Name = "DateEmprunt";
            // 
            // mail
            // 
            mail.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            mail.DataPropertyName = "Mail";
            mail.FillWeight = 83.94669F;
            mail.HeaderText = "Mail";
            mail.Name = "mail";
            mail.Width = 55;
            // 
            // lb_telephone
            // 
            lb_telephone.FormattingEnabled = true;
            lb_telephone.ItemHeight = 15;
            lb_telephone.Location = new Point(35, 363);
            lb_telephone.Name = "lb_telephone";
            lb_telephone.Size = new Size(764, 139);
            lb_telephone.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(tb_search);
            groupBox2.Location = new Point(11, 277);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(184, 58);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Recherche";
            // 
            // tb_search
            // 
            tb_search.Location = new Point(23, 22);
            tb_search.Name = "tb_search";
            tb_search.Size = new Size(143, 23);
            tb_search.TabIndex = 2;
            tb_search.TextChanged += tb_search_TextChanged;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(b_delete);
            groupBox3.Location = new Point(215, 277);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(111, 58);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Action";
            // 
            // b_delete
            // 
            b_delete.Location = new Point(7, 22);
            b_delete.Name = "b_delete";
            b_delete.Size = new Size(98, 23);
            b_delete.TabIndex = 4;
            b_delete.Text = "Supprimer";
            b_delete.UseVisualStyleBackColor = true;
            b_delete.Click += b_delete_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1, mi_ligneSFR });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1043, 24);
            menuStrip1.TabIndex = 3;
            menuStrip1.Text = "menuStrip1";
            // 
            // toolStripMenuItem1
            // 
            toolStripMenuItem1.DropDownItems.AddRange(new ToolStripItem[] { mi_addFixe, mi_addMobile });
            toolStripMenuItem1.Name = "toolStripMenuItem1";
            toolStripMenuItem1.Size = new Size(58, 20);
            toolStripMenuItem1.Text = "Ajouter";
            // 
            // mi_addFixe
            // 
            mi_addFixe.Name = "mi_addFixe";
            mi_addFixe.Size = new Size(180, 22);
            mi_addFixe.Text = "Fixe";
            mi_addFixe.Click += mi_addFixe_Click;
            // 
            // mi_addMobile
            // 
            mi_addMobile.Name = "mi_addMobile";
            mi_addMobile.Size = new Size(180, 22);
            mi_addMobile.Text = "Mobile";
            mi_addMobile.Click += mi_addMobile_Click;
            // 
            // mi_ligneSFR
            // 
            mi_ligneSFR.Name = "mi_ligneSFR";
            mi_ligneSFR.Size = new Size(70, 20);
            mi_ligneSFR.Text = "Ligne SFR";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1043, 347);
            Controls.Add(lb_telephone);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "Form1";
            Text = "Gestionnaire de Parc Téléphonique v1.0";
            FormClosing += Form1_FormClosing;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private GroupBox groupBox1;
        private ListBox lb_telephone;
        private GroupBox groupBox2;
        private TextBox tb_search;
        private GroupBox groupBox3;
        private Button b_delete;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem mi_addFixe;
        private ToolStripMenuItem mi_addMobile;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn Type;
        private DataGridViewTextBoxColumn Nom;
        private DataGridViewTextBoxColumn Prenom;
        private DataGridViewTextBoxColumn Numero;
        private DataGridViewTextBoxColumn Modele;
        private DataGridViewTextBoxColumn etat;
        private DataGridViewTextBoxColumn responsableTechnique;
        private DataGridViewTextBoxColumn DateEmprunt;
        private DataGridViewTextBoxColumn mail;
        private ToolStripMenuItem mi_ligneSFR;
    }
}
