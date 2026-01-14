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
            lb_telephone = new ListBox();
            groupBox2 = new GroupBox();
            tb_search = new TextBox();
            groupBox3 = new GroupBox();
            b_update = new Button();
            b_add = new Button();
            b_delete = new Button();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            groupBox3.SuspendLayout();
            SuspendLayout();
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(lb_telephone);
            groupBox1.Location = new Point(12, 12);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(776, 177);
            groupBox1.TabIndex = 0;
            groupBox1.TabStop = false;
            groupBox1.Text = "Information";
            // 
            // lb_telephone
            // 
            lb_telephone.FormattingEnabled = true;
            lb_telephone.ItemHeight = 15;
            lb_telephone.Location = new Point(6, 22);
            lb_telephone.Name = "lb_telephone";
            lb_telephone.Size = new Size(764, 139);
            lb_telephone.TabIndex = 0;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(tb_search);
            groupBox2.Location = new Point(12, 210);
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
            groupBox3.Controls.Add(b_update);
            groupBox3.Controls.Add(b_add);
            groupBox3.Controls.Add(b_delete);
            groupBox3.Location = new Point(218, 210);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(251, 58);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Action";
            // 
            // b_update
            // 
            b_update.Location = new Point(168, 21);
            b_update.Name = "b_update";
            b_update.Size = new Size(75, 23);
            b_update.TabIndex = 5;
            b_update.Text = "Mise à jour";
            b_update.UseVisualStyleBackColor = true;
            // 
            // b_add
            // 
            b_add.Location = new Point(6, 22);
            b_add.Name = "b_add";
            b_add.Size = new Size(75, 23);
            b_add.TabIndex = 3;
            b_add.Text = "Ajouter";
            b_add.UseVisualStyleBackColor = true;
            b_add.Click += this.b_add_Click;
            // 
            // b_delete
            // 
            b_delete.Location = new Point(87, 21);
            b_delete.Name = "b_delete";
            b_delete.Size = new Size(75, 23);
            b_delete.TabIndex = 4;
            b_delete.Text = "Supprimer";
            b_delete.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 296);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Name = "Form1";
            Text = "Form1";
            groupBox1.ResumeLayout(false);
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            groupBox3.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private GroupBox groupBox1;
        private ListBox lb_telephone;
        private GroupBox groupBox2;
        private TextBox tb_search;
        private GroupBox groupBox3;
        private Button b_update;
        private Button b_add;
        private Button b_delete;
    }
}
