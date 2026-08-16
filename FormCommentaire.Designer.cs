namespace Gestions_de_taches
{
    partial class FormCommentaire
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
            comboTache = new ComboBox();
            comboEmploye = new ComboBox();
            textCommentaire = new TextBox();
            btnAjouter = new Button();
            tableauCommentaires = new DataGridView();
            btnSupprimer = new Button();
            ((System.ComponentModel.ISupportInitialize)tableauCommentaires).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(110, 114);
            label1.Name = "label1";
            label1.Size = new Size(72, 25);
            label1.TabIndex = 0;
            label1.Text = "Tâches :";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(110, 170);
            label2.Name = "label2";
            label2.Size = new Size(90, 25);
            label2.TabIndex = 1;
            label2.Text = "Employé :";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(110, 210);
            label3.Name = "label3";
            label3.Size = new Size(128, 25);
            label3.TabIndex = 2;
            label3.Text = "Commentaire :";
            // 
            // comboTache
            // 
            comboTache.FormattingEnabled = true;
            comboTache.Location = new Point(247, 106);
            comboTache.Name = "comboTache";
            comboTache.Size = new Size(658, 33);
            comboTache.TabIndex = 3;
            // 
            // comboEmploye
            // 
            comboEmploye.FormattingEnabled = true;
            comboEmploye.Location = new Point(247, 162);
            comboEmploye.Name = "comboEmploye";
            comboEmploye.Size = new Size(658, 33);
            comboEmploye.TabIndex = 4;
            // 
            // textCommentaire
            // 
            textCommentaire.Location = new Point(115, 250);
            textCommentaire.Multiline = true;
            textCommentaire.Name = "textCommentaire";
            textCommentaire.Size = new Size(790, 125);
            textCommentaire.TabIndex = 5;
            textCommentaire.TextChanged += textCommentaire_TextChanged;
            // 
            // btnAjouter
            // 
            btnAjouter.Location = new Point(192, 397);
            btnAjouter.Name = "btnAjouter";
            btnAjouter.Size = new Size(214, 45);
            btnAjouter.TabIndex = 6;
            btnAjouter.Text = "Ajouter";
            btnAjouter.UseVisualStyleBackColor = true;
            btnAjouter.Click += btnAjouter_Click;
            // 
            // tableauCommentaires
            // 
            tableauCommentaires.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableauCommentaires.Location = new Point(115, 469);
            tableauCommentaires.Name = "tableauCommentaires";
            tableauCommentaires.ReadOnly = true;
            tableauCommentaires.RowHeadersWidth = 62;
            tableauCommentaires.Size = new Size(790, 174);
            tableauCommentaires.TabIndex = 7;
            tableauCommentaires.CellClick += tableauCommentaires_CellClick;
            tableauCommentaires.CellContentClick += tableauCommentaires_CellContentClick;
            // 
            // btnSupprimer
            // 
            btnSupprimer.ForeColor = SystemColors.ControlText;
            btnSupprimer.Location = new Point(542, 397);
            btnSupprimer.Name = "btnSupprimer";
            btnSupprimer.Size = new Size(246, 44);
            btnSupprimer.TabIndex = 8;
            btnSupprimer.Text = "Supprimer";
            btnSupprimer.UseVisualStyleBackColor = true;
            btnSupprimer.Click += btnSupprimer_Click;
            // 
            // FormCommentaire
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1016, 653);
            Controls.Add(btnSupprimer);
            Controls.Add(tableauCommentaires);
            Controls.Add(btnAjouter);
            Controls.Add(textCommentaire);
            Controls.Add(comboEmploye);
            Controls.Add(comboTache);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(label1);
            Name = "FormCommentaire";
            Text = "FormCommentaire";
            Load += FormCommentaire_Load;
            ((System.ComponentModel.ISupportInitialize)tableauCommentaires).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private Label label3;
        private ComboBox comboTache;
        private ComboBox comboEmploye;
        private TextBox textCommentaire;
        private Button btnAjouter;
        private DataGridView tableauCommentaires;
        private Button btnSupprimer;
    }
}