namespace Gestions_de_taches
{
    partial class Formaccueil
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
            acc = new Label();
            button1 = new Button();
            button2 = new Button();
            button5 = new Button();
            historique = new Button();
            btnCommentaires = new Button();
            button3 = new Button();
            btnRapport = new Button();
            SuspendLayout();
            // 
            // acc
            // 
            acc.AutoSize = true;
            acc.Font = new Font("Segoe UI", 18F, FontStyle.Bold, GraphicsUnit.Point, 0);
            acc.Location = new Point(146, 9);
            acc.Name = "acc";
            acc.Size = new Size(656, 48);
            acc.TabIndex = 0;
            acc.Text = "GESTION DES TÂCHES DES EMPLOYÉS";
            acc.Click += label1_Click;
            // 
            // button1
            // 
            button1.Location = new Point(161, 94);
            button1.Name = "button1";
            button1.Size = new Size(246, 50);
            button1.TabIndex = 1;
            button1.Text = "Gestion des employés";
            button1.UseVisualStyleBackColor = true;
            button1.Click += button1_Click;
            // 
            // button2
            // 
            button2.Location = new Point(521, 103);
            button2.Name = "button2";
            button2.Size = new Size(281, 50);
            button2.TabIndex = 2;
            button2.Text = "Gestion des tâches";
            button2.UseVisualStyleBackColor = true;
            button2.Click += button2_Click;
            // 
            // button5
            // 
            button5.Location = new Point(338, 420);
            button5.Name = "button5";
            button5.Size = new Size(230, 50);
            button5.TabIndex = 5;
            button5.Text = "Quitter";
            button5.UseVisualStyleBackColor = true;
            button5.Click += button5_Click;
            // 
            // historique
            // 
            historique.Location = new Point(161, 204);
            historique.Name = "historique";
            historique.Size = new Size(246, 50);
            historique.TabIndex = 3;
            historique.Text = "Historique des tâches";
            historique.UseVisualStyleBackColor = true;
            historique.Click += historique_Click;
            // 
            // btnCommentaires
            // 
            btnCommentaires.Location = new Point(521, 204);
            btnCommentaires.Name = "btnCommentaires";
            btnCommentaires.Size = new Size(281, 50);
            btnCommentaires.TabIndex = 6;
            btnCommentaires.Text = "Commentaires";
            btnCommentaires.UseVisualStyleBackColor = true;
            btnCommentaires.Click += btnCommentaires_Click;
            // 
            // button3
            // 
            button3.Location = new Point(161, 319);
            button3.Name = "button3";
            button3.Size = new Size(246, 47);
            button3.TabIndex = 7;
            button3.Text = "Notifications";
            button3.UseVisualStyleBackColor = true;
            button3.Click += button3_Click;
            // 
            // btnRapport
            // 
            btnRapport.Location = new Point(521, 313);
            btnRapport.Name = "btnRapport";
            btnRapport.Size = new Size(281, 53);
            btnRapport.TabIndex = 8;
            btnRapport.Text = "Rapport de productivité";
            btnRapport.UseVisualStyleBackColor = true;
            btnRapport.Click += btnRapport_Click;
            // 
            // Formaccueil
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(978, 544);
            Controls.Add(btnRapport);
            Controls.Add(button3);
            Controls.Add(btnCommentaires);
            Controls.Add(button5);
            Controls.Add(historique);
            Controls.Add(button2);
            Controls.Add(button1);
            Controls.Add(acc);
            Name = "Formaccueil";
            Text = "Gestions de taches";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label acc;
        private Button button1;
        private Button button2;
        private Button button5;
        private Button historique;
        private Button btnCommentaires;
        private Button button3;
        private Button btnRapport;
    }
}
