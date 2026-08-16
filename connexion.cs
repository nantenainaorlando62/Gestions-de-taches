using MySql.Data.MySqlClient;

namespace Gestions_de_taches
{
    public class Connexion
    {
        private string chaineConnexion =
            "Server=127.0.0.1;Port=3306;Database=bd_tache;Uid=root;Pwd=;";

        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(chaineConnexion);
        }
    }
}
