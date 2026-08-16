using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using MySql.Data.MySqlClient;

namespace Gestions_de_taches
{
    public partial class FormEmployes : Form
    {
        private string matriculeSelectionne = "";
        public FormEmployes()
        {
            InitializeComponent();
        }
        private void ChargerEmployes()
        {
            try
            {
                Connexion connexion = new Connexion();

                using (MySqlConnection connection = connexion.GetConnection())
                {
                    connection.Open();

                    string sql = "SELECT idemploye AS Matricule, nom_employe AS Nom, prenom_employe AS Prenom, mail_employe AS Email FROM employe";
                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(commande);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    tableauemployes.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        private void btnAjouter_Click(object sender, EventArgs e)
        {
            string matricule = txtMatricule.Text;
            string nom = txtNom.Text;
            string prenom = txtPrenom.Text;
            string mail = textemail.Text;

            if (matricule == "" || nom == "" || prenom == "" || mail == "")
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            try
            {
                Connexion connexion = new Connexion();

                using (MySqlConnection connection = connexion.GetConnection())
                {
                    connection.Open();

                    string sql = @"INSERT INTO employe
                           (idemploye, nom_employe, prenom_employe, mail_employe)
                           VALUES (@id, @nom, @prenom, @mail)";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    commande.Parameters.AddWithValue("@id", matricule);
                    commande.Parameters.AddWithValue("@nom", nom);
                    commande.Parameters.AddWithValue("@prenom", prenom);
                    commande.Parameters.AddWithValue("@mail", mail);

                    commande.ExecuteNonQuery();
                }

                MessageBox.Show("Employé ajouté avec succès !");

                ChargerEmployes();

                txtMatricule.Clear();
                txtNom.Clear();
                txtPrenom.Clear();
                textemail.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        private void tableauemployes_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FormEmployes_Load(object sender, EventArgs e)
        {
            ChargerEmployes();
        }

        private void btnsupprimer_Click(object sender, EventArgs e)
        {
            if (matriculeSelectionne == "")
            {
                MessageBox.Show("Veuillez sélectionner un employé.");
                return;
            }

            try
            {
                Connexion connexion = new Connexion();

                using (MySqlConnection connection = connexion.GetConnection())
                {
                    connection.Open();

                    string sql = "DELETE FROM employe WHERE idemploye = @id";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    commande.Parameters.AddWithValue("@id", matriculeSelectionne);

                    int resultat = commande.ExecuteNonQuery();

                    if (resultat > 0)
                    {
                        MessageBox.Show("Employé supprimé avec succès !");

                        ChargerEmployes();

                        matriculeSelectionne = "";

                        txtMatricule.Clear();
                        txtNom.Clear();
                        txtPrenom.Clear();
                        textemail.Clear();
                    }
                    else
                    {
                        MessageBox.Show("Employé introuvable.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void tableauemployes_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                matriculeSelectionne = tableauemployes.Rows[e.RowIndex].Cells[0].Value?.ToString();

                txtMatricule.Text = matriculeSelectionne;
                txtNom.Text = tableauemployes.Rows[e.RowIndex].Cells[1].Value?.ToString();
                txtPrenom.Text = tableauemployes.Rows[e.RowIndex].Cells[2].Value?.ToString();
                textemail.Text = tableauemployes.Rows[e.RowIndex].Cells[3].Value?.ToString();
            }
        }

        private void btnmodifier_Click_1(object sender, EventArgs e)
        {
            if (matriculeSelectionne == "")
            {
                MessageBox.Show("Veuillez d'abord sélectionner un employé.");
                return;
            }

            try
            {
                Connexion connexion = new Connexion();

                using (MySqlConnection connection = connexion.GetConnection())
                {
                    connection.Open();

                    string sql = @"UPDATE employe
                           SET nom_employe = @nom,
                               prenom_employe = @prenom,
                               mail_employe = @mail
                           WHERE idemploye = @id";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    commande.Parameters.AddWithValue("@id", matriculeSelectionne);
                    commande.Parameters.AddWithValue("@nom", txtNom.Text);
                    commande.Parameters.AddWithValue("@prenom", txtPrenom.Text);
                    commande.Parameters.AddWithValue("@mail", textemail.Text);

                    int resultat = commande.ExecuteNonQuery();

                    if (resultat > 0)
                    {
                        MessageBox.Show("Modification réussie !");

                        ChargerEmployes();
                    }
                    else
                    {
                        MessageBox.Show("Aucun employé trouvé avec cet ID.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
    }
}
