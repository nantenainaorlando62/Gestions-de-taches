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
    public partial class FormHistorique : Form
    {
        public FormHistorique()
        {
            InitializeComponent();
        }
        private void ChargerHistorique()
        {
            try
            {
                Connexion connexion = new Connexion();

                using (MySqlConnection connection = connexion.GetConnection())
                {
                    connection.Open();

                    string sql = @"SELECT 
                           h.id_historique AS ID,
                           h.action AS Action,
                           h.date_historique AS Date,
                           h.id_tache AS 'ID Tâche',
                           t.titre AS 'Titre de la tâche',
                           CONCAT(e.nom_employe, ' ', e.prenom_employe) AS Employe
                           FROM historique h
                           LEFT JOIN tache t ON h.id_tache = t.id_tache
                           LEFT JOIN employe e ON t.idemploye = e.idemploye";

                    if (comboaction.Text != "Toutes")
                    {
                        sql += " WHERE h.action = @action";
                    }

                    sql += " ORDER BY h.id_historique DESC";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    if (comboaction.Text != "Toutes")
                    {
                        commande.Parameters.AddWithValue("@action", comboaction.Text);
                    }

                    MySqlDataAdapter adapter = new MySqlDataAdapter(commande);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    tableauHistorique.DataSource = table;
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

        private void tableauHistorique_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void FormHistorique_Load(object sender, EventArgs e)
        {
            ChargerHistorique();
            comboaction.SelectedIndex = 0;
        }

        private void comboaction_SelectedIndexChanged(object sender, EventArgs e)
        {
            ChargerHistorique();
        }
    }
}
