namespace Gestions_de_taches
{
    public partial class Formaccueil : Form
    {

        public Formaccueil()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            FormEmployes fenetre = new FormEmployes();
            fenetre.Show();
        }
        private void button2_Click(object sender, EventArgs e)
        {
            FormTaches fenetre = new FormTaches();
            fenetre.Show();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void quitter_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void historique_Click(object sender, EventArgs e)
        {
            FormHistorique historique = new FormHistorique();
            historique.Show();
        }
        private void btnCommentaires_Click(object sender, EventArgs e)
        {
            FormCommentaire commentaires = new FormCommentaire();
            commentaires.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            FormNotifications notifications = new FormNotifications();
            notifications.Show();
        }

        private void btnRapport_Click(object sender, EventArgs e)
        {
            FormRapport rapport = new FormRapport();
            rapport.Show();
        }
    }
}
