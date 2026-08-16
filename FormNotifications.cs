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
    public partial class FormNotifications : Form
    {
        private int idNotificationSelectionnee = 0;
        private void ChargerNotifications()
        {
            try
            {
                Connexion connexion = new Connexion();

                using (MySqlConnection connection = connexion.GetConnection())
                {
                    connection.Open();

                    string sql = @"SELECT
                           n.id_notif AS ID,
                           n.message AS Message,
                           n.date_notif AS Date,
                           n.lu AS Lu,
                           CONCAT(e.nom_employe, ' ', e.prenom_employe) AS Employe
                           FROM notification n
                           INNER JOIN employe e
                           ON n.idemploye = e.idemploye
                           ORDER BY n.id_notif DESC";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(commande);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    tableauNotifications.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        public FormNotifications()
        {
            InitializeComponent();
        }

        private void FormNotifications_Load(object sender, EventArgs e)
        {
            ChargerNotifications();
        }

        private void tableauNotifications_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 &&
                !tableauNotifications.Rows[e.RowIndex].IsNewRow)
            {
                object valeur = tableauNotifications.Rows[e.RowIndex].Cells[0].Value;

                if (valeur != null && valeur != DBNull.Value)
                {
                    idNotificationSelectionnee = Convert.ToInt32(valeur);
                }
            }
        }

        private void btnMarquerLu_Click(object sender, EventArgs e)
        {
            if (idNotificationSelectionnee == 0)
            {
                MessageBox.Show("Veuillez sélectionner une notification.");
                return;
            }

            try
            {
                Connexion connexion = new Connexion();

                using (MySqlConnection connection = connexion.GetConnection())
                {
                    connection.Open();

                    string sql = @"UPDATE notification
                           SET lu = 'Oui'
                           WHERE id_notif = @id";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    commande.Parameters.AddWithValue(
                        "@id",
                        idNotificationSelectionnee
                    );

                    int resultat = commande.ExecuteNonQuery();

                    if (resultat > 0)
                    {
                        MessageBox.Show("Notification marquée comme lue.");

                        idNotificationSelectionnee = 0;

                        ChargerNotifications();
                    }
                    else
                    {
                        MessageBox.Show("Notification introuvable.");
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
