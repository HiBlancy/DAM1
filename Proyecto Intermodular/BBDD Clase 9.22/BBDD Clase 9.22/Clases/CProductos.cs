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
    class CProductos : IDisposable
    {
        private readonly CConexion _conexion;

        public CProductos()
        {
            _conexion = new CConexion();
        }
        public void Dispose()
        {
            _conexion?.Dispose();
        }

        public void MostrarProductos(DataGridView dgvTodosProductos)
        {
            try
            {
                using (var conn = _conexion.establecerConexion())
                {
                    if (conn != null && conn.State == ConnectionState.Open)
                    {
                        const string query = @"SELECT p.idProductos, p.Nombre, p.Tipo, p.Lugar, p.Tipo_piel, 
                                     p.Rutina, p.ComponentePrincipal, p.Marcas_idMarcas,
                                     m.Nombre_Marca, m.FechaFundacion, m.Pais
                                     FROM Productos p
                                     LEFT JOIN Marcas m ON p.Marcas_idMarcas = m.idMarcas";

                        var adapter = new MySqlDataAdapter(query, conn);
                        var dt = new DataTable();
                        adapter.Fill(dt);

                        if (dgvTodosProductos.InvokeRequired)
                        {
                            dgvTodosProductos.Invoke((MethodInvoker)delegate
                            {
                                dgvTodosProductos.DataSource = dt;
                                ConfigurarDataGridView(dgvTodosProductos);
                            });
                        }
                        else
                        {
                            dgvTodosProductos.DataSource = dt;
                            ConfigurarDataGridView(dgvTodosProductos);
                        }
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Error de MySQL ({ex.Number}): {ex.Message}",
                              "Error de base de datos",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error general: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        private void ConfigurarDataGridView(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            // Opcional: Configurar nombres de columnas más amigables
            dgv.Columns["idProductos"].HeaderText = "ID";
            dgv.Columns["Nombre"].HeaderText = "Nombre Producto";
            dgv.Columns["Tipo"].HeaderText = "Tipo";
            dgv.Columns["Lugar"].HeaderText = "Lugar";
            dgv.Columns["Tipo_piel"].HeaderText = "Tipo de Piel";
            dgv.Columns["Rutina"].HeaderText = "Rutina";
            dgv.Columns["ComponentePrincipal"].HeaderText = "Componente Principal";
            dgv.Columns["Marcas_idMarcas"].HeaderText = "ID Marca";
            dgv.Columns["Nombre_Marca"].HeaderText = "Marca";
            dgv.Columns["FechaFundacion"].HeaderText = "Año Fundación";
            dgv.Columns["Pais"].HeaderText = "País";
        }


        public void SeleccionarProducto(DataGridView tablaProductos,
             TextBox Id, TextBox Nombre, TextBox Tipo, TextBox Lugar,
             TextBox TipoPiel, TextBox Rutina, TextBox ComponentePrincipal,
             TextBox txtMarca, TextBox txtFechaFundacion, TextBox txtPaisFundacion)
        {
            try
            {
                if (tablaProductos.CurrentRow == null) return;

                // Datos del producto
                Id.Text = GetCellValue(tablaProductos, "idProductos");
                Nombre.Text = GetCellValue(tablaProductos, "Nombre");
                Tipo.Text = GetCellValue(tablaProductos, "Tipo");
                Lugar.Text = GetCellValue(tablaProductos, "Lugar");
                TipoPiel.Text = GetCellValue(tablaProductos, "Tipo_piel");
                Rutina.Text = GetCellValue(tablaProductos, "Rutina");
                ComponentePrincipal.Text = GetCellValue(tablaProductos, "ComponentePrincipal");

                // Datos de la marca (pueden ser nulos)
                txtMarca.Text = GetCellValue(tablaProductos, "Nombre_Marca");
                txtFechaFundacion.Text = GetCellValue(tablaProductos, "FechaFundacion");
                txtPaisFundacion.Text = GetCellValue(tablaProductos, "Pais");
            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo seleccionar, error: " + ex.Message);
            }
        }

        private string GetCellValue(DataGridView dgv, string columnName)
        {
            if (!dgv.Columns.Contains(columnName)) return string.Empty;

            var value = dgv.CurrentRow.Cells[columnName].Value;
            return value?.ToString() ?? string.Empty;
        }
        public bool EliminarProducto(int idProducto)
        {
            using (var conn = _conexion.establecerConexion())
            {
                if (conn == null) return false;

                try
                {
                    string query = "DELETE FROM Productos WHERE idProductos = @id";

                    using (MySqlCommand cmd = new MySqlCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idProducto);
                        int rowsAffected = cmd.ExecuteNonQuery();
                        return rowsAffected > 0;
                    }
                }
                catch (MySqlException ex)
                {
                    MessageBox.Show($"Error al eliminar producto (MySQL {ex.Number}): {ex.Message}",
                                  "Error de base de datos",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                    return false;
                }
                catch (Exception ex)
                {
                    MessageBox.Show($"Error al eliminar producto: {ex.Message}",
                                  "Error",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                    return false;
                }
            }
        }
        public bool ModificarProducto(string nombre, string tipo, string lugar,
                            string tipoPiel, string rutina, string componentePrincipal)
        {
            try
            {
                using (var conn = _conexion.establecerConexion())
                {
                    if (conn == null) return false;

                    using (var cmd = new MySqlCommand("UPDATE Productos SET " +
                                                   "Nombre = @nombre, Tipo = @tipo, " +
                                                   "Lugar = @lugar, Tipo_piel = @tipoPiel, " +
                                                   "Rutina = @rutina, ComponentePrincipal = @componente", conn))
                    {
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@tipo", tipo);
                        cmd.Parameters.AddWithValue("@lugar", lugar);
                        cmd.Parameters.AddWithValue("@tipoPiel", tipoPiel);
                        cmd.Parameters.AddWithValue("@rutina", rutina);
                        cmd.Parameters.AddWithValue("@componente", componentePrincipal);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar producto: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                return false;
            }
        }
    }
}