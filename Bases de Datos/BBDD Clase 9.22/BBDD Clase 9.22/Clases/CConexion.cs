using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BBDD_Clase_9._22.Clases
{
    internal class CConexion
    {
        MySqlConnection connex = new MySqlConnection();

        static string servidor = "localhost";
        static string bd = "veterinaria";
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
                connex.ConnectionString = cadenaConexion;
                connex.Open();
                MessageBox.Show("se conecta a la base de datos");
            }
            catch (Exception ex)
            {
                MessageBox.Show("NO se ha realizado la conexion a la BBDD" + ex.ToString());
            }
            return connex;
        }

        public void cerrarConexion()
        {
            connex.Close();
        }
    }
}
