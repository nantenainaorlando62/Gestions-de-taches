namespace Gestions_de_taches
{
    partial class FormNotifications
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
            tableauNotifications = new DataGridView();
            btnMarquerLu = new Button();
            ((System.ComponentModel.ISupportInitialize)tableauNotifications).BeginInit();
            SuspendLayout();
            // 
            // tableauNotifications
            // 
            tableauNotifications.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            tableauNotifications.Location = new Point(70, 139);
            tableauNotifications.Name = "tableauNotifications";
            tableauNotifications.RowHeadersWidth = 62;
            tableauNotifications.Size = new Size(809, 225);
            tableauNotifications.TabIndex = 0;
            tableauNotifications.CellClick += tableauNotifications_CellClick;
            // 
            // btnMarquerLu
            // 
            btnMarquerLu.Location = new Point(96, 411);
            btnMarquerLu.Name = "btnMarquerLu";
            btnMarquerLu.Size = new Size(320, 59);
            btnMarquerLu.TabIndex = 1;
            btnMarquerLu.Text = "Marquer comme lu";
            btnMarquerLu.UseVisualStyleBackColor = true;
            btnMarquerLu.Click += btnMarquerLu_Click;
            // 
            // FormNotifications
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1013, 609);
            Controls.Add(btnMarquerLu);
            Controls.Add(tableauNotifications);
            Name = "FormNotifications";
            Text = "FormNotifications";
            Load += FormNotifications_Load;
            ((System.ComponentModel.ISupportInitialize)tableauNotifications).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private DataGridView tableauNotifications;
        private Button btnMarquerLu;
    }
}