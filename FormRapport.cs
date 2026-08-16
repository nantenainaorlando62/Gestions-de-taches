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
    public partial class FormRapport : Form
    {
        private void ChargerStatistiques()
        {
            try
            {
                Connexion connexion = new Connexion();

                using (MySqlConnection connection = connexion.GetConnection())
                {
                    connection.Open();

                    string requete = @"
                SELECT
                    COUNT(*) AS Total,
                    SUM(CASE WHEN statut = 'Terminée' THEN 1 ELSE 0 END) AS Terminees,
                    SUM(CASE WHEN statut = 'En cours' THEN 1 ELSE 0 END) AS EnCours,
                    SUM(CASE WHEN statut = 'En attente' THEN 1 ELSE 0 END) AS EnAttente
                FROM tache";

                    using (MySqlCommand commande = new MySqlCommand(requete, connection))
                    using (MySqlDataReader lecteur = commande.ExecuteReader())
                    {
                        if (lecteur.Read())
                        {
                            lbltotal.Text = "Total : " + lecteur["Total"].ToString();
                            lblterminees.Text = "Terminées : " + lecteur["Terminees"].ToString();
                            lblEncours.Text = "En cours : " + lecteur["EnCours"].ToString();
                            lblEnAttente.Text = "En attente : " + lecteur["EnAttente"].ToString();
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur lors du chargement des statistiques : " + ex.Message);
            }
        }
        private void ChargerRapport()
        {
            try
            {
                Connexion connexion = new Connexion();

                using (MySqlConnection connection = connexion.GetConnection())
                {
                    connection.Open();

                    string sql = @"
                SELECT
                    e.idemploye AS Matricule,
                    CONCAT(e.nom_employe, ' ', e.prenom_employe) AS Employé,

                      COUNT(t.id_tache) AS Total,

                    SUM(CASE
                        WHEN t.statut = 'Terminée' THEN 1
                        ELSE 0
                    END) AS Terminées,

                    SUM(CASE
                        WHEN t.statut = 'En cours' THEN 1
                        ELSE 0
                    END) AS EnCours,

                    SUM(CASE
                        WHEN t.statut = 'En attente' THEN 1
                        ELSE 0
                    END) AS EnAttente,

                    CASE
                        WHEN COUNT(t.id_tache) = 0 THEN 0
                        ELSE ROUND(
                            SUM(CASE
                                WHEN t.statut = 'Terminée' THEN 1
                                ELSE 0
                            END) * 100.0 / COUNT(t.id_tache),
                            2
                        )
                    END AS TauxRealisation

                FROM employe e

                LEFT JOIN tache t
                    ON e.idemploye = t.idemploye

                GROUP BY
                    e.idemploye,
                    e.nom_employe,
                    e.prenom_employe

                ORDER BY e.nom_employe";

                    MySqlCommand commande = new MySqlCommand(sql, connection);

                    MySqlDataAdapter adapter = new MySqlDataAdapter(commande);

                    DataTable table = new DataTable();

                    adapter.Fill(table);

                    tableauRapport.DataSource = table;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Erreur : " + ex.Message);
            }
        }
        public FormRapport()
        {
            InitializeComponent();
        }

        private void FormRapport_Load(object sender, EventArgs e)
        {
            ChargerRapport();
            ChargerStatistiques();
        }

        private void btnActualiser_Click(object sender, EventArgs e)
        {
            ChargerRapport();
            ChargerStatistiques();
            MessageBox.Show("Rapport actualisé.");
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }
    }
}
