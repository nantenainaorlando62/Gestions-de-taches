namespace Gestions_de_taches
{
    partial class FormTaches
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
            label1 = new Label();
            label2 = new Label();
            label3 = new Label();
            textdescription = new TextBox();
            comboStatut = new ComboBox();
            btnAjouterTache = new Button();
            tableauTaches = new DataGridView();
            btnmodifiertaches = new Button();
            btnsupprimertaches = new Button();
            comboemploye = new ComboBox();
            label4 = new Label();
            texttitre = new TextBox();
            priorite = new NumericUpDown();
            label5 = new Label();
            label6 = new Label();
            datelimite = new DateTimePicker();
            label7 = new Label();
            ((System.ComponentModel.ISupportInitialize)tableauTaches).BeginInit();
            ((System.ComponentModel.ISupportInitialize)priorite).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(53, 73);
            label1.Name = "label1";
            label1.Size = new Size(90, 25);
            label1.TabIndex = 0;
            label1.Text = "Employé :";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(53, 124);
            label2.Name = "label2";
            label2.Size = new Size(111, 25);
            label2.TabIndex = 1;
            label2.Text = "Description :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(57, 170);
            label3.Name = "label3";
            label3.Size = new Size(67, 25);
            label3.TabIndex = 2;
            label3.Text = "Statut :";
            label3.Click += label3_Click;
            // 
            // textdescription
            // 
            textdescription.Location = new Point(176, 118);
            textdescription.Name = "textdescription";
            textdescription.Size = new Size(1058, 31);
            textdescription.TabIndex = 4;
            // 
            // comboStatut
            // 
            comboStatut.FormattingEnabled = true;
            comboStatut.Items.AddRange(new object[] { "En attente", "En cours", "Terminée" });
            comboStatut.Location = new Point(176, 167);
            comboStatut.Name = "comboStatut";
            comboStatut.Size = new Size(1056, 33);
            comboStatut.TabIndex = 5;
            comboStatut.Text = "Selectionner le statut";
            comboStatut.SelectedIndexChanged += comboStatut_SelectedIndexChanged;
            // 
            // btnAjouterTache
            // 
            btnAjouterTache.Location = new Point(53, 378);
            btnAjouterTache.Name = "btnAjouterTache";
            btnAjouterTache.Size = new Size(243, 50);
            btnAjouterTache.TabIndex = 6;
            btnAjouterTache.Text = "Ajouter une tâche";
            btnAjouterTache.UseVisualStyleBackColor = true;
            btnAjouterTache.Click += button1_Click;
            // 
            // tableauTaches
            // 
            tableauTaches.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableauTaches.Location = new Point(53, 461);
            tableauTaches.MultiSelect = false;
            tableauTaches.Name = "tableauTaches";
            tableauTaches.ReadOnly = true;
            tableauTaches.RowHeadersWidth = 62;
            tableauTaches.Size = new Size(1170, 291);
            tableauTaches.TabIndex = 7;
            tableauTaches.CellClick += tableauTaches_CellClick;
            tableauTaches.CellContentClick += tableauTaches_CellContentClick;
            // 
            // btnmodifiertaches
            // 
            btnmodifiertaches.Location = new Point(466, 378);
            btnmodifiertaches.Name = "btnmodifiertaches";
            btnmodifiertaches.Size = new Size(316, 50);
            btnmodifiertaches.TabIndex = 8;
            btnmodifiertaches.Text = "Modifier";
            btnmodifiertaches.UseVisualStyleBackColor = true;
            btnmodifiertaches.Click += btnmodifiertaches_Click;
            // 
            // btnsupprimertaches
            // 
            btnsupprimertaches.Location = new Point(1012, 378);
            btnsupprimertaches.Name = "btnsupprimertaches";
            btnsupprimertaches.Size = new Size(211, 50);
            btnsupprimertaches.TabIndex = 9;
            btnsupprimertaches.Text = "Supprimer";
            btnsupprimertaches.UseVisualStyleBackColor = true;
            btnsupprimertaches.Click += btnsupprimertaches_Click;
            // 
            // comboemploye
            // 
            comboemploye.FormattingEnabled = true;
            comboemploye.Location = new Point(176, 73);
            comboemploye.Name = "comboemploye";
            comboemploye.Size = new Size(1056, 33);
            comboemploye.TabIndex = 10;
            comboemploye.Text = "Selectionner un employé";
            comboemploye.SelectedIndexChanged += comboemploye_SelectedIndexChanged;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(57, 220);
            label4.Name = "label4";
            label4.Size = new Size(55, 25);
            label4.TabIndex = 11;
            label4.Text = "Titre :";
            // 
            // texttitre
            // 
            texttitre.Location = new Point(176, 214);
            texttitre.Name = "texttitre";
            texttitre.Size = new Size(1052, 31);
            texttitre.TabIndex = 13;
            // 
            // priorite
            // 
            priorite.Location = new Point(180, 262);
            priorite.Name = "priorite";
            priorite.Size = new Size(1052, 31);
            priorite.TabIndex = 14;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(57, 268);
            label5.Name = "label5";
            label5.Size = new Size(77, 25);
            label5.TabIndex = 15;
            label5.Text = "Priorité :";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(53, 321);
            label6.Name = "label6";
            label6.Size = new Size(110, 25);
            label6.TabIndex = 16;
            label6.Text = "Date Limite :";
            label6.Click += label6_Click;
            // 
            // datelimite
            // 
            datelimite.Location = new Point(180, 316);
            datelimite.Name = "datelimite";
            datelimite.Size = new Size(1054, 31);
            datelimite.TabIndex = 17;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label7.Location = new Point(466, 9);
            label7.Name = "label7";
            label7.Size = new Size(401, 48);
            label7.TabIndex = 18;
            label7.Text = "GESTION DES TÂCHES ";
            // 
            // FormTaches
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1246, 787);
            Controls.Add(label7);
            Controls.Add(datelimite);
            Controls.Add(label6);
            Controls.Add(label5);
            Controls.Add(priorite);
            Controls.Add(texttitre);
            Controls.Add(label4);
            Controls.Add(comboemploye);
            Controls.Add(btnsupprimertaches);
            Controls.Add(btnmodifiertaches);
            Controls.Add(tableauTaches);
            Controls.Add(btnAjouterTache);
            Controls.Add(comboStatut);
            Controls.Add(textdescription);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormTaches";
            Text = "Gestions des Taches";
            Load += FormTaches_Load;
            ((System.ComponentModel.ISupportInitialize)tableauTaches).EndInit();
            ((System.ComponentModel.ISupportInitialize)priorite).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private TextBox textdescription;
        private ComboBox comboStatut;
        private Button btnAjouterTache;
        private DataGridView tableauTaches;
        private Button btnmodifiertaches;
        private Button btnsupprimertaches;
        private ComboBox comboemploye;
        private Label label4;
        private TextBox texttitre;
        private Label label5;
        private Label label6;
        private DateTimePicker datelimite;
        public NumericUpDown priorite;
        private Label label7;
    }
}