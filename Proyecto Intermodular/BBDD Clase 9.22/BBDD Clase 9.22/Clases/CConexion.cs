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
        private readonly string _cadenaConexion;
        private MySqlConnection _conexion;

        public CConexion() 
        {
            var builder = new MySqlConnectionStringBuilder
            {
                Server = "localhost",
                Port = 3306,
                Database = "skincare",
                UserID = "root",
                Password = "BlancyIsHere9877",
                //???
                Pooling = true,
                MinimumPoolSize = 1,
                MaximumPoolSize = 10,
                ConnectionTimeout = 30
            };
            _cadenaConexion = builder.ConnectionString;        
        }

        public MySqlConnection establecerConexion()
        {
            try
            {
                if (_conexion == null)
                {
                    _conexion = new MySqlConnection(_cadenaConexion);
                }

                if (_conexion.State != ConnectionState.Open)
                {
                    _conexion.Open();
                }

                return _conexion;
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Error MySQL ({ex.Number}): {ex.Message}",
                                "Error de conexión",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Error);
                return null;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error general: {ex.Message}",
                              "Error de conexión",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                return null;
            }
        }

        public void cerrarConexion()
        {
            try
            {
                if (_conexion != null && _conexion.State == ConnectionState.Open)
                {
                    _conexion.Close();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cerrar conexión: {ex.Message}",
                              "Advertencia",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
            }
        }

        public void Dispose()
        {
            Dispose(true);
            GC.SuppressFinalize(this);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                cerrarConexion();
                _conexion?.Dispose();
                _conexion = null;
            }
        }

        ~CConexion()
        {
            Dispose(false);
        }
    }
}
