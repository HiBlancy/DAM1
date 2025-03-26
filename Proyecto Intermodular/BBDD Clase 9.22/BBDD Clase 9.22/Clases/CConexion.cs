using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BBDD_Clase_9._22.Productos
{
    internal class CConexion
    {
        MySqlConnection connex = new MySqlConnection();

        static string servidor = "localhost";
        static string bd = "skincare";
        static string usuario = "root";
        static string password = "BlancyIsHere9877";
        static string puerto = "3306";

        string cadenaConexion = "server = " + servidor + "; port = " + 
            puerto + "; user id = " + usuario + "; password = " + password +
            "; database = " + bd + ";";

        public MySqlConnection establecerConexion()
        {
            try
            {
                if (connex.State != ConnectionState.Open)
                {
                    connex.ConnectionString = cadenaConexion;
                    connex.Open();
                }
                return connex;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al conectar a la base de datos: " + ex.Message);
                return null;
            }
        }

        public void cerrarConexion()
        {
            connex.Close();
        }
    }
}
