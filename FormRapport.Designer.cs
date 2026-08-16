namespace Gestions_de_taches
{
    partial class FormRapport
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
            tableauRapport = new DataGridView();
            btnActualiser = new Button();
            label1 = new Label();
            lbltotal = new Label();
            lblterminees = new Label();
            lblEncours = new Label();
            lblEnAttente = new Label();
            ((System.ComponentModel.ISupportInitialize)tableauRapport).BeginInit();
            SuspendLayout();
            // 
            // tableauRapport
            // 
            tableauRapport.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableauRapport.Location = new Point(65, 106);
            tableauRapport.Name = "tableauRapport";
            tableauRapport.ReadOnly = true;
            tableauRapport.RowHeadersWidth = 62;
            tableauRapport.Size = new Size(1133, 344);
            tableauRapport.TabIndex = 0;
            // 
            // btnActualiser
            // 
            btnActualiser.Location = new Point(454, 615);
            btnActualiser.Name = "btnActualiser";
            btnActualiser.Size = new Size(274, 34);
            btnActualiser.TabIndex = 1;
            btnActualiser.Text = "Actualiser";
            btnActualiser.UseVisualStyleBackColor = true;
            btnActualiser.Click += btnActualiser_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.Location = new Point(294, 38);
            label1.Name = "label1";
            label1.Size = new Size(525, 48);
            label1.TabIndex = 2;
            label1.Text = "RAPPORT DE PRODUCTIVITES";
            label1.Click += label1_Click;
            // 
            // lbltotal
            // 
            lbltotal.AutoSize = true;
            lbltotal.Location = new Point(74, 491);
            lbltotal.Name = "lbltotal";
            lbltotal.Size = new Size(146, 25);
            lbltotal.TabIndex = 3;
            lbltotal.Text = "Total des tâches :";
            // 
            // lblterminees
            // 
            lblterminees.AutoSize = true;
            lblterminees.Location = new Point(424, 491);
            lblterminees.Name = "lblterminees";
            lblterminees.Size = new Size(99, 25);
            lblterminees.TabIndex = 4;
            lblterminees.Text = "Terminées :";
            // 
            // lblEncours
            // 
            lblEncours.AutoSize = true;
            lblEncours.Location = new Point(706, 491);
            lblEncours.Name = "lblEncours";
            lblEncours.Size = new Size(88, 25);
            lblEncours.TabIndex = 5;
            lblEncours.Text = "En cours :";
            // 
            // lblEnAttente
            // 
            lblEnAttente.AutoSize = true;
            lblEnAttente.Location = new Point(913, 492);
            lblEnAttente.Name = "lblEnAttente";
            lblEnAttente.Size = new Size(103, 25);
            lblEnAttente.TabIndex = 6;
            lblEnAttente.Text = "En Attente :";
            // 
            // FormRapport
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1210, 661);
            Controls.Add(lblEnAttente);
            Controls.Add(lblEncours);
            Controls.Add(lblterminees);
            Controls.Add(lbltotal);
            Controls.Add(label1);
            Controls.Add(btnActualiser);
            Controls.Add(tableauRapport);
            Name = "FormRapport";
            Text = "FormRapport";
            Load += FormRapport_Load;
            ((System.ComponentModel.ISupportInitialize)tableauRapport).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView tableauRapport;
        private Button btnActualiser;
        private Label label1;
        private Label lbltotal;
        private Label lblterminees;
        private Label lblEncours;
        private Label lblEnAttente;
    }
}