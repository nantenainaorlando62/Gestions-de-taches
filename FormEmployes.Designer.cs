namespace Gestions_de_taches
{
    partial class FormEmployes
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
            label2 = new Label();
            label1 = new Label();
            label3 = new Label();
            label5 = new Label();
            txtMatricule = new TextBox();
            txtNom = new TextBox();
            txtPrenom = new TextBox();
            btnAjouter = new Button();
            tableauemployes = new DataGridView();
            btnmodifier = new Button();
            btnsupprimer = new Button();
            label4 = new Label();
            textemail = new TextBox();
            ((System.ComponentModel.ISupportInitialize)tableauemployes).BeginInit();
            SuspendLayout();
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label2.Location = new Point(214, 9);
            label2.Name = "label2";
            label2.Size = new Size(374, 48);
            label2.TabIndex = 1;
            label2.Text = "LISTE DES EMPLOYÉS";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(38, 84);
            label1.Name = "label1";
            label1.Size = new Size(113, 25);
            label1.TabIndex = 3;
            label1.Text = "ID Employé :";
            label1.Click += label1_Click;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(38, 133);
            label3.Name = "label3";
            label3.Size = new Size(61, 25);
            label3.TabIndex = 4;
            label3.Text = "Nom :";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(38, 185);
            label5.Name = "label5";
            label5.Size = new Size(83, 25);
            label5.TabIndex = 6;
            label5.Text = "Prénom :";
            // 
            // txtMatricule
            // 
            txtMatricule.Location = new Point(157, 81);
            txtMatricule.Name = "txtMatricule";
            txtMatricule.Size = new Size(551, 31);
            txtMatricule.TabIndex = 7;
            // 
            // txtNom
            // 
            txtNom.Location = new Point(157, 127);
            txtNom.Name = "txtNom";
            txtNom.Size = new Size(551, 31);
            txtNom.TabIndex = 8;
            // 
            // txtPrenom
            // 
            txtPrenom.Location = new Point(157, 179);
            txtPrenom.Name = "txtPrenom";
            txtPrenom.Size = new Size(551, 31);
            txtPrenom.TabIndex = 9;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(143, 314);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(112, 34);
            btnAjouter.TabIndex = 10;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // tableauemployes
            // 
            tableauemployes.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableauemployes.Location = new Point(48, 372);
            tableauemployes.Name = "tableauemployes";
            tableauemployes.ReadOnly = true;
            tableauemployes.RowHeadersWidth = 62;
            tableauemployes.Size = new Size(646, 225);
            tableauemployes.TabIndex = 11;
            tableauemployes.CellClick += tableauemployes_CellClick;
            tableauemployes.CellContentClick += tableauemployes_CellContentClick;
            // 
            // btnmodifier
            // 
            btnmodifier.Location = new Point(328, 314);
            btnmodifier.Name = "btnmodifier";
            btnmodifier.Size = new Size(112, 34);
            btnmodifier.TabIndex = 12;
            btnmodifier.Text = "Modifier";
            btnmodifier.UseVisualStyleBackColor = true;
            btnmodifier.Click += btnmodifier_Click_1;
            // 
            // btnsupprimer
            // 
            btnsupprimer.Location = new Point(514, 314);
            btnsupprimer.Name = "btnsupprimer";
            btnsupprimer.Size = new Size(112, 34);
            btnsupprimer.TabIndex = 13;
            btnsupprimer.Text = "Supprimer";
            btnsupprimer.UseVisualStyleBackColor = true;
            btnsupprimer.Click += btnsupprimer_Click;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(36, 238);
            label4.Name = "label4";
            label4.Size = new Size(63, 25);
            label4.TabIndex = 14;
            label4.Text = "Email :";
            label4.Click += label4_Click;
            // 
            // textemail
            // 
            textemail.Location = new Point(157, 235);
            textemail.Name = "textemail";
            textemail.Size = new Size(551, 31);
            textemail.TabIndex = 15;
            // 
            // FormEmployes
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.Control;
            ClientSize = new Size(835, 697);
            Controls.Add(textemail);
            Controls.Add(label4);
            Controls.Add(btnsupprimer);
            Controls.Add(btnmodifier);
            Controls.Add(tableauemployes);
            Controls.Add(btnAjouter);
            Controls.Add(txtPrenom);
            Controls.Add(txtNom);
            Controls.Add(txtMatricule);
            Controls.Add(label5);
            Controls.Add(label3);
            Controls.Add(label1);
            Controls.Add(label2);
            Name = "FormEmployes";
            Text = "Gestion des employés";
            Load += FormEmployes_Load;
            ((System.ComponentModel.ISupportInitialize)tableauemployes).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label2;
        private Label label1;
        private Label label3;
        private Label label5;
        private TextBox txtMatricule;
        private TextBox txtNom;
        private TextBox txtPrenom;
        private Button btnAjouter;
        private DataGridView tableauemployes;
        private Button btnmodifier;
        private Button btnsupprimer;
        private Label label4;
        private TextBox textemail;
    }
}