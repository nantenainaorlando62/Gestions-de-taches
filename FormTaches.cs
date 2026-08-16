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
    public partial class FormTaches : Form
    {
        private int idTacheSelectionnee = 0;
        public FormTaches()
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

                    string sql = "SELECT idemploye, nom_employe, prenom_employe FROM employe";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(commande);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    comboemploye.DataSource = table;
                    comboemploye.DisplayMember = "nom_employe";
                    comboemploye.ValueMember = "idemploye";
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

                    string sql = @"SELECT id_tache,
                                  idemploye,
                                  titre,
                                  description,
                                  priorite,
                                  statut,
                                  dateCreation,
                                  dateLimite
                           FROM tache";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(commande);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    tableauTaches.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        private void FormTaches_Load(object sender, EventArgs e)
        {
            ChargerTaches();
            ChargerEmployes();
        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (comboemploye.SelectedValue == null ||
                texttitre.Text == "" ||
                textdescription.Text == "" ||
                comboStatut.Text == "")
            {
                MessageBox.Show("Veuillez remplir tous les champs.");
                return;
            }

            try
            {
                int idEmploye = Convert.ToInt32(comboemploye.SelectedValue);
                MessageBox.Show("ID employé sélectionné : " + idEmploye);
                string titre = texttitre.Text;
                string description = textdescription.Text;
                int prioriteTache = (int)priorite.Value;
                string statut = comboStatut.Text;
                DateTime dateLimiteTache = datelimite.Value;

                Connexion connexion = new Connexion();

                using (MySqlConnection connection = connexion.GetConnection())
                {
                    connection.Open();

                    string sql = @"INSERT INTO tache
                           (idemploye, titre, description, priorite, statut, dateCreation, dateLimite)
                           VALUES
                           (@employe, @titre, @description, @priorite, @statut, @dateCreation, @dateLimite)";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    commande.Parameters.AddWithValue("@employe", idEmploye);
                    commande.Parameters.AddWithValue("@titre", titre);
                    commande.Parameters.AddWithValue("@description", description);
                    commande.Parameters.AddWithValue("@priorite", prioriteTache);
                    commande.Parameters.AddWithValue("@statut", statut);
                    commande.Parameters.AddWithValue("@dateCreation", DateTime.Now);
                    commande.Parameters.AddWithValue("@dateLimite", dateLimiteTache);

                    commande.ExecuteNonQuery();

                    long nouvelIdTache = commande.LastInsertedId;






                    string sqlNotification = @"INSERT INTO notification
                           (message, date_notif, lu, idemploye)
                           VALUES
                           (@message, @date, @lu, @employe)";
                    MySqlCommand commandeNotification =
                        new MySqlCommand(sqlNotification, connection);

                    commandeNotification.Parameters.AddWithValue(
                        "@message",
                        "Une nouvelle tâche vous a été attribuée : " + titre
                    );

                    commandeNotification.Parameters.AddWithValue(
                        "@date",
                        DateTime.Now.Date
                    );

                    commandeNotification.Parameters.AddWithValue(
                        "@lu",
                        "Non"
                    );

                    commandeNotification.Parameters.AddWithValue(
                        "@employe",
                        idEmploye
                    );

                    commandeNotification.ExecuteNonQuery();


                    string sqlHistorique = @"INSERT INTO historique
                         (action, date_historique, id_tache)
                         VALUES
                         (@action, @date, @idTache)";

                    MySqlCommand commandeHistorique =
                        new MySqlCommand(sqlHistorique, connection);

                    commandeHistorique.Parameters.AddWithValue("@action", "Création");
                    commandeHistorique.Parameters.AddWithValue("@date", DateTime.Now.Date);
                    commandeHistorique.Parameters.AddWithValue("@idTache", nouvelIdTache);
                    commandeHistorique.ExecuteNonQuery();
                }

                MessageBox.Show("Tâche ajoutée avec succès !");

                ChargerTaches();

                texttitre.Clear();
                textdescription.Clear();
                comboStatut.SelectedIndex = -1;
                comboemploye.SelectedIndex = -1;
                priorite.Value = 1;
                datelimite.Value = DateTime.Now;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }







        private void btnsupprimertaches_Click(object sender, EventArgs e)
        {
            if (idTacheSelectionnee == 0)
            {
                MessageBox.Show("Veuillez sélectionner une tâche.");
                return;
            }

            DialogResult confirmation = MessageBox.Show(
                "Voulez-vous vraiment supprimer cette tâche ?",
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




                    // 1. Enregistrer l'historique AVANT la suppression
                    string sqlHistorique = @"INSERT INTO historique
                                     (action, date_historique, id_tache)
                                     VALUES
                                     (@action, @date, @idTache)";

                    MySqlCommand commandeHistorique =
                        new MySqlCommand(sqlHistorique, connection);

                    commandeHistorique.Parameters.AddWithValue("@action", "Suppression");
                    commandeHistorique.Parameters.AddWithValue("@date", DateTime.Now.Date);
                    commandeHistorique.Parameters.AddWithValue("@idTache", idTacheSelectionnee);

                    commandeHistorique.ExecuteNonQuery();


                    // 2. Supprimer la tâche
                    string sql = "DELETE FROM tache WHERE id_tache = @id";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    commande.Parameters.AddWithValue("@id", idTacheSelectionnee);

                    int resultat = commande.ExecuteNonQuery();

                    if (resultat > 0)
                    {
                        MessageBox.Show("Tâche supprimée avec succès !");

                        idTacheSelectionnee = 0;

                        ChargerTaches();
                    }
                    else
                    {
                        MessageBox.Show("Aucune tâche supprimée.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }


        private void btnmodifiertaches_Click(object sender, EventArgs e)
        {
            if (idTacheSelectionnee == 0)
            {
                MessageBox.Show("Veuillez sélectionner une tâche.");
                return;
            }

            try
            {
                int idEmploye = Convert.ToInt32(comboemploye.SelectedValue);
                string titre = texttitre.Text;
                string description = textdescription.Text;
                int prioriteTache = (int)priorite.Value;
                string statut = comboStatut.Text;
                DateTime dateLimiteTache = datelimite.Value;

                Connexion connexion = new Connexion();

                using (MySqlConnection connection = connexion.GetConnection())
                {
                    connection.Open();

                    string sql = @"UPDATE tache
                           SET idemploye = @employe,
                               titre = @titre,
                               description = @description,
                               priorite = @priorite,
                               statut = @statut,
                               dateLimite = @dateLimite
                           WHERE id_tache = @id";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    commande.Parameters.AddWithValue("@id", idTacheSelectionnee);
                    commande.Parameters.AddWithValue("@employe", idEmploye);
                    commande.Parameters.AddWithValue("@titre", titre);
                    commande.Parameters.AddWithValue("@description", description);
                    commande.Parameters.AddWithValue("@priorite", prioriteTache);
                    commande.Parameters.AddWithValue("@statut", statut);
                    commande.Parameters.AddWithValue("@dateLimite", dateLimiteTache);



                    string sqlNotification = @"INSERT INTO notification
                           (message, date_notif, lu, idemploye)
                           VALUES
                           (@message, @date, @lu, @employe)";

                    MySqlCommand commandeNotification =
                        new MySqlCommand(sqlNotification, connection);

                    commandeNotification.Parameters.AddWithValue(
                        "@message",
                        "La tâche '" + titre + "' a été modifiée."
                    );

                    commandeNotification.Parameters.AddWithValue(
                        "@date",
                        DateTime.Now.Date
                    );

                    commandeNotification.Parameters.AddWithValue(
                        "@lu",
                        "Non"
                    );

                    commandeNotification.Parameters.AddWithValue(
                        "@employe",
                        idEmploye
                    );

                    commandeNotification.ExecuteNonQuery();



                    int resultat = commande.ExecuteNonQuery();

                    if (resultat > 0)
                    {
                        string sqlHistorique = @"INSERT INTO historique
                             (action, date_historique, id_tache)
                             VALUES
                             (@action, @date, @idTache)";

                        MySqlCommand commandeHistorique =
                            new MySqlCommand(sqlHistorique, connection);

                        commandeHistorique.Parameters.AddWithValue("@action", "Modification");
                        commandeHistorique.Parameters.AddWithValue("@date", DateTime.Now.Date);
                        commandeHistorique.Parameters.AddWithValue("@idTache", idTacheSelectionnee);

                        commandeHistorique.ExecuteNonQuery();

                        MessageBox.Show("Tâche modifiée avec succès !");

                        idTacheSelectionnee = 0;

                        ChargerTaches();
                    }
                    else
                    {
                        MessageBox.Show("Aucune modification effectuée.");
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }

        private void tableauTaches_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void tableauTaches_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && !tableauTaches.Rows[e.RowIndex].IsNewRow)
            {
                idTacheSelectionnee = Convert.ToInt32(
                    tableauTaches.Rows[e.RowIndex].Cells[0].Value
                );

                texttitre.Text = tableauTaches.Rows[e.RowIndex].Cells[2].Value?.ToString();
                textdescription.Text = tableauTaches.Rows[e.RowIndex].Cells[3].Value?.ToString();

                priorite.Value = Convert.ToDecimal(
                    tableauTaches.Rows[e.RowIndex].Cells[4].Value
                );

                comboStatut.Text = tableauTaches.Rows[e.RowIndex].Cells[5].Value?.ToString();

                datelimite.Value = Convert.ToDateTime(
                    tableauTaches.Rows[e.RowIndex].Cells[7].Value
                );
            }
        }

        private void comboemploye_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void comboStatut_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
