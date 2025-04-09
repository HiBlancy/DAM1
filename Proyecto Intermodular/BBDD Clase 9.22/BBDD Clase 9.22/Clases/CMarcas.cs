using BBDD_Clase_9._22.Productos;
using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BBDD_Clase_9._22.Marcas
{
    class CMarcas : IDisposable
    {
        private readonly CConexion _conexion;

        public CMarcas()
        {
            _conexion = new CConexion();
        }
        public void Dispose()
        {
            _conexion?.Dispose();
        }

        public void MostrarMarcas(DataGridView dgvTodosProductos)
        {
            try
            {
                using (var conn = _conexion.establecerConexion())
                {
                    if (conn != null && conn.State == ConnectionState.Open)
                    {
                        const string query = "SELECT idMarcas, Nombre_Marca, FechaFundacion, Pais FROM Marcas";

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

        public void SeleccionarMarca(DataGridView tablaClientes, TextBox Id, TextBox NombreMarca, TextBox FechaFundacion, TextBox Pais)
        {
            try
            {
                Id.Text = tablaClientes.CurrentRow.Cells[0].Value.ToString();
                NombreMarca.Text = tablaClientes.CurrentRow.Cells[1].Value.ToString();
                FechaFundacion.Text = tablaClientes.CurrentRow.Cells[2].Value.ToString();
                Pais.Text = tablaClientes.CurrentRow.Cells[3].Value.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo seleccionar, error:" + ex.ToString());
            }
        }

        private void ConfigurarDataGridView(DataGridView dgv)
        {
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.Columns["idMarcas"].HeaderText = "ID";
            dgv.Columns["Nombre_Marca"].HeaderText = "Nombre Marca";
            dgv.Columns["FechaFundacion"].HeaderText = "Año Fundación";
            dgv.Columns["Pais"].HeaderText = "País";
        }
        public bool EliminarMarca(int idMarca)
        {
            var confirmacion = MessageBox.Show($"¿Está seguro que desea eliminar la marca con ID {idMarca} y todos sus productos asociados?",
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

                    using (var cmd = new MySqlCommand("DELETE FROM Marcas WHERE idMarcas = @idMarca", conn))
                    {
                        cmd.Parameters.AddWithValue("@idMarca", idMarca);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Marca y productos asociados eliminados correctamente",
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
                MessageBox.Show($"Error al eliminar marca: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                return false;
            }
        }
        public bool ModificarMarca(int idMarca, string nombre, string fechaFundacion, string pais)
        {
            try
            {
                using (var conn = _conexion.establecerConexion())
                {
                    if (conn == null) return false;

                    using (var cmd = new MySqlCommand("UPDATE Marcas SET Nombre_Marca = @nombre, " +
                                                   "FechaFundacion = @fecha, Pais = @pais " +
                                                   "WHERE idMarcas = @id", conn))
                    {
                        cmd.Parameters.AddWithValue("@id", idMarca);
                        cmd.Parameters.AddWithValue("@nombre", nombre);
                        cmd.Parameters.AddWithValue("@fecha", fechaFundacion);
                        cmd.Parameters.AddWithValue("@pais", pais);

                        int rowsAffected = cmd.ExecuteNonQuery();

                        return rowsAffected > 0;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al modificar marca: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                return false;
            }
        }
    }
}