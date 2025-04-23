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

        //gestion de conexion a la base de datos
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
                        //comando para mostrar los datos deseados en el datagrid
                        const string query = @"SELECT P.idProductos, p.Nombre, p.Tipo, p.Lugar, p.Tipo_piel, 
                                     p.Rutina, p.ComponentePrincipal, m.Nombre_Marca
                                     FROM Productos p
                                     LEFT JOIN Marcas m ON p.Marcas_idMarcas = m.idMarcas";

                        var adapter = new MySqlDataAdapter(query, conn);
                        //los obtiene y los pinta en la tabla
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

            //Configurar nombres de columnas más amigables
            dgv.Columns["idProductos"].HeaderText = "ID";
            dgv.Columns["Nombre"].HeaderText = "Nombre Producto";
            dgv.Columns["Tipo"].HeaderText = "Tipo";
            dgv.Columns["Lugar"].HeaderText = "Lugar";
            dgv.Columns["Tipo_piel"].HeaderText = "Tipo de Piel";
            dgv.Columns["Rutina"].HeaderText = "Rutina";
            dgv.Columns["ComponentePrincipal"].HeaderText = "Componente Principal";
            dgv.Columns["Nombre_Marca"].HeaderText = "Marca";
        }

        //ver los datos del producto
        public void SeleccionarProducto(DataGridView tablaProductos,
             TextBox Id, TextBox Nombre, TextBox Tipo, TextBox Lugar,
             TextBox TipoPiel, TextBox Rutina, TextBox ComponentePrincipal,
             TextBox txtMarca)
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
            //asegura que el usuario quiera eliminar el producto
            var confirmacion = MessageBox.Show($"¿Está seguro que desea eliminar el producto con ID {idProducto}?",
                                           "Confirmar eliminación",
                                           MessageBoxButtons.YesNo,
                                           MessageBoxIcon.Warning);

            if (confirmacion != DialogResult.Yes)
                return false;

            try
            {
                using (var conn = _conexion.establecerConexion())
                {
                    if (conn == null) return false;

                    using (var cmd = new MySqlCommand("DELETE FROM Productos WHERE idProductos = @idProductos", conn))
                    {
                        cmd.Parameters.AddWithValue("@idProductos", idProducto);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Producto eliminado correctamente",
                                          "Éxito",
                                          MessageBoxButtons.OK,
                                          MessageBoxIcon.Information);
                            return true;
                        }
                        return false;
                    }
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Error de MySQL ({ex.Number}): {ex.Message}",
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
        public bool ModificarProducto(int idProducto, string nombre, string tipo, string lugar,
                     string tipoPiel, string rutina, string componentePrincipal)
        {
            try
            {
                using (var conn = _conexion.establecerConexion())
                {
                    if (conn == null) return false;

                    string query = @"UPDATE Productos SET 
                          Nombre = @nombre, 
                          Tipo = @tipo, 
                          Lugar = @lugar, 
                          Tipo_piel = @tipoPiel, 
                          Rutina = @rutina, 
                          ComponentePrincipal = @componente
                          WHERE idProductos = @id";

                    using (var cmd = new MySqlCommand(query, conn))
                    {
                        // Parámetros del producto
                        cmd.Parameters.AddWithValue("@id", idProducto);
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
            catch (MySqlException ex)
            {
                MessageBox.Show($"Error MySQL ({ex.Number}): {ex.Message}",
                              "Error de base de datos",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                return false;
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