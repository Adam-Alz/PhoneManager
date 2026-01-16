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
            dgv_telephone = new DataGridView();
            Type = new DataGridViewTextBoxColumn();
            Nom = new DataGridViewTextBoxColumn();
            Prenom = new DataGridViewTextBoxColumn();
            Numero = new DataGridViewTextBoxColumn();
            Modele = new DataGridViewTextBoxColumn();
            etat = new DataGridViewTextBoxColumn();
            responsableTechnique = new DataGridViewTextBoxColumn();
            DateEmprunt = new DataGridViewTextBoxColumn();
            mail = new DataGridViewTextBoxColumn();
            groupBox2 = new GroupBox();
            tb_search = new TextBox();
            groupBox3 = new GroupBox();
            b_delete = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            mi_addFixe = new ToolStripMenuItem();
            mi_addMobile = new ToolStripMenuItem();
            tabPage2 = new TabPage();
            groupBox4 = new GroupBox();
            dgv_ligne = new DataGridView();
            Ligne = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn1 = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn2 = new DataGridViewTextBoxColumn();
            Appareil = new DataGridViewTextBoxColumn();
            dataGridViewTextBoxColumn3 = new DataGridViewTextBoxColumn();
            Statut = new DataGridViewTextBoxColumn();
            IMEI = new DataGridViewTextBoxColumn();
            PIN1 = new DataGridViewTextBoxColumn();
            PIN2 = new DataGridViewTextBoxColumn();
            PUK1 = new DataGridViewTextBoxColumn();
            PUK2 = new DataGridViewTextBoxColumn();
            menuStrip3 = new MenuStrip();
            mi_importer = new ToolStripMenuItem();
            mi_exporter = new ToolStripMenuItem();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_telephone).BeginInit();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            tabControl1.SuspendLayout();
            tabPage1.SuspendLayout();
            menuStrip1.SuspendLayout();
            tabPage2.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_ligne).BeginInit();
            menuStrip3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(dgv_telephone);
            groupBox1.Location = new Point(8, 30);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1035, 244);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Information";
            // 
            // dgv_telephone
            // 
            dgv_telephone.AllowUserToAddRows = false;
            dgv_telephone.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_telephone.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_telephone.Columns.AddRange(new DataGridViewColumn[] { Type, Nom, Prenom, Numero, Modele, etat, responsableTechnique, DateEmprunt, mail });
            dgv_telephone.Location = new Point(6, 21);
            dgv_telephone.Name = "dgv_telephone";
            dgv_telephone.RowHeadersVisible = false;
            dgv_telephone.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_telephone.Size = new Size(1007, 217);
            dgv_telephone.TabIndex = 4;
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
            // groupBox2
            // 
            groupBox2.Controls.Add(tb_search);
            groupBox2.Location = new Point(8, 280);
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
            groupBox3.Location = new Point(226, 280);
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
            // tabControl1
            // 
            tabControl1.Controls.Add(tabPage1);
            tabControl1.Controls.Add(tabPage2);
            tabControl1.Dock = DockStyle.Fill;
            tabControl1.Location = new Point(0, 0);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1043, 376);
            tabControl1.TabIndex = 4;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(menuStrip1);
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Controls.Add(groupBox2);
            tabPage1.Controls.Add(groupBox3);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1035, 348);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Parc téléphonique";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1 });
            menuStrip1.Location = new Point(3, 3);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1029, 24);
            menuStrip1.TabIndex = 4;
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
            mi_addFixe.Size = new Size(111, 22);
            mi_addFixe.Text = "Fixe";
            mi_addFixe.Click += mi_addFixe_Click;
            // 
            // mi_addMobile
            // 
            mi_addMobile.Name = "mi_addMobile";
            mi_addMobile.Size = new Size(111, 22);
            mi_addMobile.Text = "Mobile";
            mi_addMobile.Click += mi_addMobile_Click;
            // 
            // tabPage2
            // 
            tabPage2.Controls.Add(groupBox4);
            tabPage2.Controls.Add(menuStrip3);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1035, 348);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Ligne";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // groupBox4
            // 
            groupBox4.Controls.Add(dgv_ligne);
            groupBox4.Location = new Point(8, 30);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(1031, 304);
            groupBox4.TabIndex = 2;
            groupBox4.TabStop = false;
            groupBox4.Text = "Affichage";
            // 
            // dgv_ligne
            // 
            dgv_ligne.AllowUserToAddRows = false;
            dgv_ligne.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgv_ligne.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgv_ligne.Columns.AddRange(new DataGridViewColumn[] { Ligne, dataGridViewTextBoxColumn1, dataGridViewTextBoxColumn2, Appareil, dataGridViewTextBoxColumn3, Statut, IMEI, PIN1, PIN2, PUK1, PUK2 });
            dgv_ligne.Location = new Point(6, 22);
            dgv_ligne.Name = "dgv_ligne";
            dgv_ligne.RowHeadersVisible = false;
            dgv_ligne.Size = new Size(1009, 276);
            dgv_ligne.TabIndex = 0;
            // 
            // Ligne
            // 
            Ligne.HeaderText = "Ligne";
            Ligne.Name = "Ligne";
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.HeaderText = "Nom";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.HeaderText = "Prénom";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // Appareil
            // 
            Appareil.HeaderText = "Appareils";
            Appareil.Name = "Appareil";
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.HeaderText = "Mail";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // Statut
            // 
            Statut.HeaderText = "Statut";
            Statut.Name = "Statut";
            // 
            // IMEI
            // 
            IMEI.HeaderText = "IMEI";
            IMEI.Name = "IMEI";
            // 
            // PIN1
            // 
            PIN1.HeaderText = "PIN1";
            PIN1.Name = "PIN1";
            // 
            // PIN2
            // 
            PIN2.HeaderText = "PIN2";
            PIN2.Name = "PIN2";
            // 
            // PUK1
            // 
            PUK1.HeaderText = "PUK 1";
            PUK1.Name = "PUK1";
            // 
            // PUK2
            // 
            PUK2.HeaderText = "PUK 2";
            PUK2.Name = "PUK2";
            // 
            // menuStrip3
            // 
            menuStrip3.Items.AddRange(new ToolStripItem[] { mi_importer, mi_exporter });
            menuStrip3.Location = new Point(3, 3);
            menuStrip3.Name = "menuStrip3";
            menuStrip3.Size = new Size(1029, 24);
            menuStrip3.TabIndex = 4;
            menuStrip3.Text = "menuStrip3";
            // 
            // mi_importer
            // 
            mi_importer.Name = "mi_importer";
            mi_importer.Size = new Size(65, 20);
            mi_importer.Text = "Importer";
            // 
            // mi_exporter
            // 
            mi_exporter.Name = "mi_exporter";
            mi_exporter.Size = new Size(62, 20);
            mi_exporter.Text = "Exporter";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = b_delete;
            ClientSize = new Size(1043, 376);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Gestionnaire de Parc Téléphonique v1.0";
            FormClosing += Form1_FormClosing;
            groupBox1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_telephone).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            tabControl1.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_ligne).EndInit();
            menuStrip3.ResumeLayout(false);
            menuStrip3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox tb_search;
        private GroupBox groupBox3;
        private Button b_delete;
        private DataGridView dgv_telephone;
        private DataGridViewTextBoxColumn Type;
        private DataGridViewTextBoxColumn Nom;
        private DataGridViewTextBoxColumn Prenom;
        private DataGridViewTextBoxColumn Numero;
        private DataGridViewTextBoxColumn Modele;
        private DataGridViewTextBoxColumn etat;
        private DataGridViewTextBoxColumn responsableTechnique;
        private DataGridViewTextBoxColumn DateEmprunt;
        private DataGridViewTextBoxColumn mail;
        private TabControl tabControl1;
        private TabPage tabPage1;
        private TabPage tabPage2;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem toolStripMenuItem1;
        private ToolStripMenuItem mi_addFixe;
        private ToolStripMenuItem mi_addMobile;
        private GroupBox groupBox4;
        private DataGridView dgv_ligne;
        private DataGridViewTextBoxColumn Ligne;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn1;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn2;
        private DataGridViewTextBoxColumn Appareil;
        private DataGridViewTextBoxColumn dataGridViewTextBoxColumn3;
        private DataGridViewTextBoxColumn Statut;
        private DataGridViewTextBoxColumn IMEI;
        private DataGridViewTextBoxColumn PIN1;
        private DataGridViewTextBoxColumn PIN2;
        private DataGridViewTextBoxColumn PUK1;
        private DataGridViewTextBoxColumn PUK2;
        private MenuStrip menuStrip3;
        private ToolStripMenuItem mi_importer;
        private ToolStripMenuItem mi_exporter;
    }
}
