using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBDD_Clase_9._22.Clases
{
    using MySql.Data.MySqlClient;
    using System;
    using System.Windows.Forms;

    public static class DatabaseConnection
    {
        private static readonly string connectionString = "Server=localhost;Database=skincare;Uid=root;Pwd=;";

        public static MySqlConnection GetConnection()
        {
            try
            {
                var connection = new MySqlConnection(connectionString);
                connection.Open();
                return connection;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al conectar a la base de datos: {ex.Message}");
                throw; // Re-lanza la excepción para manejo adicional
            }
        }
    }
}
