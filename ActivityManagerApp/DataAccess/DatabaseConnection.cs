
using MySqlConnector;

namespace ActivityManagerApp.DataAccess
{
    /// <summary>
    /// Manages connections to the ActivitiesDB MySQL database.
    /// </summary>
    public class DatabaseConnection
    {
        private readonly string connectionString = "Server=localhost;Port=3306;Database=ActivitiesDB;User ID=root;Password=truongan442;";

        /// <summary>
        /// Creates a new connection to the MySQL database.
        /// </summary>
        /// <returns>
        /// A new MySqlConnection object configured with the database connection settings.
        /// </returns>
        public MySqlConnection GetConnection()
        {
            return new MySqlConnection(connectionString);
        }
    }
}