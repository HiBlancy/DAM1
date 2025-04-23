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
    internal class CConexion : IDisposable
    {
        //readonly que almacena la conexion
        private readonly MySqlConnection _conexion;

        //Configura y crea la conexion
        public CConexion()
        {
            //constructor de cadenas de conexion para MySQL
            var builder = new MySqlConnectionStringBuilder
            {
                Server = "localhost",
                Port = 3306,
                Database = "skincare",
                UserID = "root",
                Password = "BlancyIsHere9877"
            };

            //conexion MySQL con la cadena generada
            _conexion = new MySqlConnection(builder.ConnectionString);
        }

        //abrir y obtener la conexion
        public MySqlConnection establecerConexion()
        {
            //Si la conexion no esta abierta, la abre
            if (_conexion.State != ConnectionState.Open)
            {
                _conexion.Open();  // Abre la conexion
            }

            // Devuelve la conexion abierta
            return _conexion;
        }

        // Implementacion de IDisposable para liberar recursos
        public void Dispose()
        {
            // Si la conexion existe y esta abierta, la cierra
            if (_conexion?.State == ConnectionState.Open)
                _conexion.Close();

            // Libera los recursos de la conexin
            _conexion?.Dispose();
        }
    }
}