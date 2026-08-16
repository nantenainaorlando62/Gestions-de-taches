namespace Gestions_de_taches
{
    partial class FormHistorique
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
            tableauHistorique = new DataGridView();
            label2 = new Label();
            comboaction = new ComboBox();
            ((System.ComponentModel.ISupportInitialize)tableauHistorique).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            label1.Location = new Point(341, 9);
            label1.Name = "label1";
            label1.Size = new Size(452, 48);
            label1.TabIndex = 0;
            label1.Text = "HISTORIQUE DES TÂCHES";
            label1.Click += label1_Click;
            // 
            // tableauHistorique
            // 
            tableauHistorique.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableauHistorique.Location = new Point(105, 260);
            tableauHistorique.Name = "tableauHistorique";
            tableauHistorique.ReadOnly = true;
            tableauHistorique.RowHeadersWidth = 62;
            tableauHistorique.Size = new Size(1027, 384);
            tableauHistorique.TabIndex = 1;
            tableauHistorique.CellContentClick += tableauHistorique_CellContentClick;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(112, 133);
            label2.Name = "label2";
            label2.Size = new Size(72, 25);
            label2.TabIndex = 2;
            label2.Text = "Action :";
            // 
            // comboaction
            // 
            comboaction.FormattingEnabled = true;
            comboaction.Items.AddRange(new object[] { "Toutes", "Création", "Modification", "Suppression" });
            comboaction.Location = new Point(217, 133);
            comboaction.Name = "comboaction";
            comboaction.Size = new Size(915, 33);
            comboaction.TabIndex = 3;
            comboaction.SelectedIndexChanged += comboaction_SelectedIndexChanged;
            // 
            // FormHistorique
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1203, 638);
            Controls.Add(comboaction);
            Controls.Add(label2);
            Controls.Add(tableauHistorique);
            Controls.Add(label1);
            Name = "FormHistorique";
            Text = "FormHistorique";
            Load += FormHistorique_Load;
            ((System.ComponentModel.ISupportInitialize)tableauHistorique).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private DataGridView tableauHistorique;
        private Label label2;
        private ComboBox comboaction;
    }
}