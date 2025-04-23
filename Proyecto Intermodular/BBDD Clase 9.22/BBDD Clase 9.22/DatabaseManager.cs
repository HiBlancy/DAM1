using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BBDD_Clase_9._22.Manager
{
    public class DatabaseManager : IDisposable
    {
        private readonly MySqlConnection _connection;

        public DatabaseManager(string connectionString)
        {
            _connection = new MySqlConnection(connectionString);
            _connection.Open();
        }

        // ************ VISTAS ************
        public DataTable ObtenerProductosCompletos()
        {
            var query = "SELECT * FROM Vista_Productos_Completos";
            return ExecuteQuery(query);
        }

        public DataTable ObtenerResumenMarcas()
        {
            var query = "SELECT * FROM Vista_Resumen_Marcas";
            return ExecuteQuery(query);
        }

        // ************ PROCEDIMIENTOS ALMACENADOS ************
        public void ActualizarPreciosPorTipo(string tipo, decimal incremento)
        {
            using (var cmd = new MySqlCommand("sp_ActualizarPreciosPorTipo", _connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("tipo_producto", tipo);
                cmd.Parameters.AddWithValue("incremento", incremento);
                cmd.ExecuteNonQuery();
            }
        }

        public DataTable ObtenerProductosRecomendados(string tipoPiel, string rutina)
        {
            using (var cmd = new MySqlCommand("sp_ObtenerProductosPorPielYRutina", _connection))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("tipo_piel", tipoPiel);
                cmd.Parameters.AddWithValue("rutina", rutina);

                var dt = new DataTable();
                new MySqlDataAdapter(cmd).Fill(dt);
                return dt;
            }
        }

        // ************ MÉTODOS AUXILIARES ************
        private DataTable ExecuteQuery(string query)
        {
            var dt = new DataTable();
            new MySqlDataAdapter(query, _connection).Fill(dt);
            return dt;
        }

        public void Dispose()
        {
            _connection?.Close();
            _connection?.Dispose();
        }
    }
}
