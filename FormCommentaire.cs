using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Gestions_de_taches
{
    public partial class FormCommentaire : Form
    {
        private int idCommentaireSelectionne = 0;
        private void ChargerCommentaires()
        {
            try
            {
                Connexion connexion = new Connexion();

                using (MySqlConnection connection = connexion.GetConnection())
                {
                    connection.Open();

                    string sql = @"SELECT
                           c.id_comment AS N°commentaire,
                           c.texte AS Commentaire,
                           c.date AS Date,
                           CONCAT(e.nom_employe, ' ', e.prenom_employe) AS Employe,
                           t.titre AS Tache
                           FROM commentaire c
                           INNER JOIN employe e ON c.employe = e.idemploye
                           INNER JOIN tache t ON c.id_tache = t.id_tache
                           ORDER BY c.id_comment DESC";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(commande);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    tableauCommentaires.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        private void ChargerEmployes()
        {
            try
            {
                Connexion connexion = new Connexion();

                using (MySqlConnection connection = connexion.GetConnection())
                {
                    connection.Open();

                    string sql = @"SELECT idemploye,
                                  nom_employe,
                                  prenom_employe
                           FROM employe
                           ORDER BY nom_employe";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(commande);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    comboEmploye.DataSource = table;
                    comboEmploye.DisplayMember = "nom_employe";
                    comboEmploye.ValueMember = "idemploye";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        private void ChargerTaches()
        {
            try
            {
                Connexion connexion = new Connexion();

                using (MySqlConnection connection = connexion.GetConnection())
                {
                    connection.Open();

                    string sql = @"SELECT id_tache, titre
                           FROM tache
                           ORDER BY id_tache DESC";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(commande);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    comboTache.DataSource = table;
                    comboTache.DisplayMember = "titre";
                    comboTache.ValueMember = "id_tache";
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        public FormCommentaire()
        {
            InitializeComponent();
        }

        private void FormCommentaire_Load(object sender, EventArgs e)
        {
            ChargerTaches();
            ChargerEmployes();
            ChargerCommentaires();
        }
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            if (comboTache.SelectedValue == null ||
                comboEmploye.SelectedValue == null ||
                textCommentaire.Text.Trim() == "")
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            try
            {
                int idTache = Convert.ToInt32(comboTache.SelectedValue);
                int idEmploye = Convert.ToInt32(comboEmploye.SelectedValue);
                string commentaire = textCommentaire.Text.Trim();

                Connexion connexion = new Connexion();

                using (MySqlConnection connection = connexion.GetConnection())
                {
                    connection.Open();

                    string sql = @"INSERT INTO commentaire
                           (texte, `date`, employe, id_tache)
                           VALUES
                           (@texte, @date, @employe, @idTache)";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    commande.Parameters.AddWithValue("@texte", commentaire);
                    commande.Parameters.AddWithValue("@date", DateTime.Now.Date);
                    commande.Parameters.AddWithValue("@employe", idEmploye);
                    commande.Parameters.AddWithValue("@idTache", idTache);

                    commande.ExecuteNonQuery();
                }

                MessageBox.Show("Commentaire ajouté avec succès !");

                textCommentaire.Clear();

                ChargerCommentaires();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void btnSupprimer_Click(object sender, EventArgs e)
        {
            if (idCommentaireSelectionne == 0)
            {
                MessageBox.Show("Veuillez sélectionner un commentaire.");
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Voulez-vous vraiment supprimer ce commentaire ?",
                "Confirmation",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (confirmation == DialogResult.No)
            {
                return;
            }

            try
            {
                Connexion connexion = new Connexion();

                using (MySqlConnection connection = connexion.GetConnection())
                {
                    connection.Open();

                    string sql = "DELETE FROM commentaire WHERE id_comment = @id";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    commande.Parameters.AddWithValue(
                        "@id",
                        idCommentaireSelectionne
                    );

                    int resultat = commande.ExecuteNonQuery();

                    if (resultat > 0)
                    {
                        MessageBox.Show("Commentaire supprimé avec succès !");

                        idCommentaireSelectionne = 0;

                        ChargerCommentaires();
                    }
                    else
                    {
                        MessageBox.Show("Commentaire introuvable.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void tableauCommentaires_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 &&
                !tableauCommentaires.Rows[e.RowIndex].IsNewRow)
            {
                object valeur = tableauCommentaires.Rows[e.RowIndex].Cells[0].Value;

                if (valeur != null && valeur != DBNull.Value)
                {
                    idCommentaireSelectionne = Convert.ToInt32(valeur);
                }
            }
        }

        private void textCommentaire_TextChanged(object sender, EventArgs e)
        {

        }

        private void tableauCommentaires_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}
