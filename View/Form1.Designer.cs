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
            tb_rechercheTelephone = new TextBox();
            groupBox3 = new GroupBox();
            b_delete = new Button();
            tabControl1 = new TabControl();
            tabPage1 = new TabPage();
            l_telephonesFixe = new Label();
            l_telephonesMobile = new Label();
            menuStrip1 = new MenuStrip();
            toolStripMenuItem1 = new ToolStripMenuItem();
            mi_addFixe = new ToolStripMenuItem();
            mi_addMobile = new ToolStripMenuItem();
            tabPage2 = new TabPage();
            l_lignes = new Label();
            groupBox5 = new GroupBox();
            tb_rechercheLigne = new TextBox();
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
            groupBox5.SuspendLayout();
            groupBox4.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgv_ligne).BeginInit();
            menuStrip3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox1.Controls.Add(dgv_telephone);
            groupBox1.Location = new Point(8, 30);
            groupBox1.Name = "groupBox1";
            groupBox1.Padding = new Padding(5, 1, 10, 10);
            groupBox1.Size = new Size(1044, 247);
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
            dgv_telephone.Dock = DockStyle.Fill;
            dgv_telephone.Location = new Point(5, 17);
            dgv_telephone.MinimumSize = new Size(1029, 222);
            dgv_telephone.Name = "dgv_telephone";
            dgv_telephone.RowHeadersVisible = false;
            dgv_telephone.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv_telephone.Size = new Size(1029, 222);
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
            groupBox2.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            groupBox2.Controls.Add(tb_rechercheTelephone);
            groupBox2.Location = new Point(8, 283);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(184, 58);
            groupBox2.TabIndex = 1;
            groupBox2.TabStop = false;
            groupBox2.Text = "Recherche";
            // 
            // tb_rechercheTelephone
            // 
            tb_rechercheTelephone.Location = new Point(23, 22);
            tb_rechercheTelephone.Name = "tb_rechercheTelephone";
            tb_rechercheTelephone.Size = new Size(143, 23);
            tb_rechercheTelephone.TabIndex = 2;
            tb_rechercheTelephone.TextChanged += tb_search_TextChanged;
            // 
            // groupBox3
            // 
            groupBox3.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            groupBox3.Controls.Add(b_delete);
            groupBox3.Location = new Point(226, 283);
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
            tabControl1.Margin = new Padding(3, 3, 10, 100);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1068, 392);
            tabControl1.TabIndex = 4;
            // 
            // tabPage1
            // 
            tabPage1.Controls.Add(l_telephonesFixe);
            tabPage1.Controls.Add(l_telephonesMobile);
            tabPage1.Controls.Add(menuStrip1);
            tabPage1.Controls.Add(groupBox1);
            tabPage1.Controls.Add(groupBox2);
            tabPage1.Controls.Add(groupBox3);
            tabPage1.Location = new Point(4, 24);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3, 3, 3, 0);
            tabPage1.Size = new Size(1060, 364);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Parc téléphonique";
            tabPage1.UseVisualStyleBackColor = true;
            // 
            // l_telephonesFixe
            // 
            l_telephonesFixe.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            l_telephonesFixe.AutoSize = true;
            l_telephonesFixe.Location = new Point(920, 326);
            l_telephonesFixe.Name = "l_telephonesFixe";
            l_telephonesFixe.Size = new Size(103, 15);
            l_telephonesFixe.TabIndex = 8;
            l_telephonesFixe.Text = "Téléphones fixe : 0";
            // 
            // l_telephonesMobile
            // 
            l_telephonesMobile.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            l_telephonesMobile.AutoSize = true;
            l_telephonesMobile.Location = new Point(920, 341);
            l_telephonesMobile.Name = "l_telephonesMobile";
            l_telephonesMobile.Size = new Size(122, 15);
            l_telephonesMobile.TabIndex = 7;
            l_telephonesMobile.Text = "Téléphones mobile : 0";
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { toolStripMenuItem1 });
            menuStrip1.Location = new Point(3, 3);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1054, 24);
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
            tabPage2.Controls.Add(l_lignes);
            tabPage2.Controls.Add(groupBox5);
            tabPage2.Controls.Add(groupBox4);
            tabPage2.Controls.Add(menuStrip3);
            tabPage2.Location = new Point(4, 24);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1060, 364);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Ligne";
            tabPage2.UseVisualStyleBackColor = true;
            // 
            // l_lignes
            // 
            l_lignes.Anchor = AnchorStyles.Bottom | AnchorStyles.Right;
            l_lignes.AutoSize = true;
            l_lignes.Location = new Point(935, 341);
            l_lignes.Name = "l_lignes";
            l_lignes.Size = new Size(96, 15);
            l_lignes.TabIndex = 8;
            l_lignes.Text = "Lignes mobile : 0";
            // 
            // groupBox5
            // 
            groupBox5.Anchor = AnchorStyles.Bottom | AnchorStyles.Left;
            groupBox5.Controls.Add(tb_rechercheLigne);
            groupBox5.Location = new Point(13, 298);
            groupBox5.Name = "groupBox5";
            groupBox5.Size = new Size(184, 58);
            groupBox5.TabIndex = 5;
            groupBox5.TabStop = false;
            groupBox5.Text = "Recherche";
            // 
            // tb_rechercheLigne
            // 
            tb_rechercheLigne.Location = new Point(23, 22);
            tb_rechercheLigne.Name = "tb_rechercheLigne";
            tb_rechercheLigne.Size = new Size(143, 23);
            tb_rechercheLigne.TabIndex = 2;
            tb_rechercheLigne.TextChanged += tb_rechercheLigne_TextChanged;
            // 
            // groupBox4
            // 
            groupBox4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox4.AutoSize = true;
            groupBox4.Controls.Add(dgv_ligne);
            groupBox4.Location = new Point(8, 30);
            groupBox4.Name = "groupBox4";
            groupBox4.Padding = new Padding(5, 1, 10, 10);
            groupBox4.Size = new Size(1044, 262);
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
            dgv_ligne.Dock = DockStyle.Fill;
            dgv_ligne.Location = new Point(5, 17);
            dgv_ligne.MinimumSize = new Size(1025, 222);
            dgv_ligne.Name = "dgv_ligne";
            dgv_ligne.RowHeadersVisible = false;
            dgv_ligne.Size = new Size(1029, 235);
            dgv_ligne.TabIndex = 0;
            // 
            // Ligne
            // 
            Ligne.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            Ligne.DataPropertyName = "Ligne";
            Ligne.HeaderText = "Ligne";
            Ligne.Name = "Ligne";
            Ligne.Width = 61;
            // 
            // dataGridViewTextBoxColumn1
            // 
            dataGridViewTextBoxColumn1.DataPropertyName = "Nom";
            dataGridViewTextBoxColumn1.HeaderText = "Nom";
            dataGridViewTextBoxColumn1.Name = "dataGridViewTextBoxColumn1";
            // 
            // dataGridViewTextBoxColumn2
            // 
            dataGridViewTextBoxColumn2.DataPropertyName = "Prenom";
            dataGridViewTextBoxColumn2.HeaderText = "Prénom";
            dataGridViewTextBoxColumn2.Name = "dataGridViewTextBoxColumn2";
            // 
            // Appareil
            // 
            Appareil.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            Appareil.DataPropertyName = "Appareil";
            Appareil.HeaderText = "Appareils";
            Appareil.Name = "Appareil";
            // 
            // dataGridViewTextBoxColumn3
            // 
            dataGridViewTextBoxColumn3.DataPropertyName = "Mail";
            dataGridViewTextBoxColumn3.HeaderText = "Mail";
            dataGridViewTextBoxColumn3.Name = "dataGridViewTextBoxColumn3";
            // 
            // Statut
            // 
            Statut.DataPropertyName = "Statut";
            Statut.HeaderText = "Statut";
            Statut.Name = "Statut";
            // 
            // IMEI
            // 
            IMEI.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            IMEI.DataPropertyName = "Imei";
            IMEI.HeaderText = "IMEI";
            IMEI.Name = "IMEI";
            IMEI.Width = 55;
            // 
            // PIN1
            // 
            PIN1.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            PIN1.DataPropertyName = "Pin1";
            PIN1.HeaderText = "PIN1";
            PIN1.Name = "PIN1";
            PIN1.Width = 57;
            // 
            // PIN2
            // 
            PIN2.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            PIN2.DataPropertyName = "Pin2";
            PIN2.HeaderText = "PIN2";
            PIN2.Name = "PIN2";
            PIN2.Width = 57;
            // 
            // PUK1
            // 
            PUK1.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            PUK1.DataPropertyName = "Puk1";
            PUK1.HeaderText = "PUK 1";
            PUK1.Name = "PUK1";
            PUK1.Width = 63;
            // 
            // PUK2
            // 
            PUK2.AutoSizeMode = DataGridViewAutoSizeColumnMode.AllCells;
            PUK2.DataPropertyName = "Puk2";
            PUK2.HeaderText = "PUK 2";
            PUK2.Name = "PUK2";
            PUK2.Width = 63;
            // 
            // menuStrip3
            // 
            menuStrip3.Items.AddRange(new ToolStripItem[] { mi_importer, mi_exporter });
            menuStrip3.Location = new Point(3, 3);
            menuStrip3.Name = "menuStrip3";
            menuStrip3.Size = new Size(1054, 24);
            menuStrip3.TabIndex = 4;
            menuStrip3.Text = "menuStrip3";
            // 
            // mi_importer
            // 
            mi_importer.Name = "mi_importer";
            mi_importer.Size = new Size(65, 20);
            mi_importer.Text = "Importer";
            mi_importer.Click += mi_importer_Click;
            // 
            // mi_exporter
            // 
            mi_exporter.Name = "mi_exporter";
            mi_exporter.Size = new Size(62, 20);
            mi_exporter.Text = "Exporter";
            mi_exporter.Click += mi_exporter_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            CancelButton = b_delete;
            ClientSize = new Size(1068, 392);
            Controls.Add(tabControl1);
            MinimumSize = new Size(1084, 431);
            Name = "Form1";
            Text = "Gestionnaire de Parc Téléphonique";
            FormClosing += Form1_FormClosing;
            Load += Form1_Load;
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
            groupBox5.ResumeLayout(false);
            groupBox5.PerformLayout();
            groupBox4.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)dgv_ligne).EndInit();
            menuStrip3.ResumeLayout(false);
            menuStrip3.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private GroupBox groupBox2;
        private TextBox tb_rechercheTelephone;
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
        private MenuStrip menuStrip3;
        private ToolStripMenuItem mi_importer;
        private ToolStripMenuItem mi_exporter;
        private GroupBox groupBox5;
        private TextBox tb_rechercheLigne;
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
        private Label l_telephonesMobile;
        private Label l_telephonesFixe;
        private Label l_lignes;
    }
}
