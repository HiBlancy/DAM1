using MySql.Data.MySqlClient;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace BBDD_Clase_9._22
{
    public partial class AddProducto: Form
    {
        private readonly Productos.CConexion _conexion = new Productos.CConexion();

        public AddProducto()
        {
            InitializeComponent();
            this.Text = "Añadir Nuevo Producto";
            this.StartPosition = FormStartPosition.CenterParent;
            CargarMarcas(); // Cargar las marcas al iniciar el formulario
        }

        private void CargarMarcas()
        {
            try
            {
                using (var conn = _conexion.establecerConexion())
                {
                    if (conn != null && conn.State == ConnectionState.Open)
                    {
                        string query = "SELECT idMarcas, Nombre_Marca FROM Marcas ORDER BY Nombre_Marca";
                        var adapter = new MySqlDataAdapter(query, conn);
                        var dt = new DataTable();
                        adapter.Fill(dt);

                        cbMarca.DataSource = dt;
                        cbMarca.DisplayMember = "Nombre_Marca";
                        cbMarca.ValueMember = "idMarcas";
                        cbMarca.SelectedIndex = -1; // Sin selección inicial
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al cargar marcas: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar campos obligatorios
            if (cbMarca.SelectedIndex == -1)
            {
                MessageBox.Show("Debe seleccionar una marca",
                              "Validación",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                cbMarca.Focus();
                return;
            }

            using (var conexion = new Productos.CConexion())
            {
                try
                {
                    // Obtener valores del formulario
                    int idMarca = Convert.ToInt32(cbMarca.SelectedValue);
                    string nombre = txtNombreProducto.Text.Trim();
                    string tipo = txtTipoProducto.Text.Trim();
                    string lugar = txtLugar.Text.Trim();
                    string tipoPiel = txtTipoPiel.Text.Trim();
                    string rutina = txtRutina.Text.Trim();
                    string componente = txtCompPrincipal.Text.Trim();

                    // Insertar en la base de datos y obtener el ID generado
                    int idGenerado = InsertarProducto(conexion, idMarca, nombre, tipo, lugar, tipoPiel, rutina, componente);

                    // Mostrar mensaje de éxito con el ID
                    MessageBox.Show($"Producto añadido exitosamente!\n\n" +
                                  $"ID: {idGenerado}\n" +
                                  $"Nombre: {nombre}\n" +
                                  $"Tipo: {tipo}\n" +
                                  $"Marca: {cbMarca.Text}",
                                  "Éxito",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Information);

                    this.DialogResult = DialogResult.OK;
                    this.Close();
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
                    MessageBox.Show($"Error al guardar: {ex.Message}",
                                  "Error",
                                  MessageBoxButtons.OK,
                                  MessageBoxIcon.Error);
                }
            }

        }

        private int InsertarProducto(Productos.CConexion conexion, int idMarca, string nombre, string tipo, string lugar,
                                    string tipoPiel, string rutina, string componente)
        {

            var conn = conexion.establecerConexion();
            if (conn == null) throw new Exception("No se pudo establecer la conexión");

            string query = @"INSERT INTO Productos 
                           (Nombre, Tipo, Lugar, Tipo_piel, Rutina, ComponentePrincipal, Marcas_idMarcas) 
                           VALUES (@nombre, @tipo, @lugar, @tipoPiel, @rutina, @componente, @idMarca);
                           SELECT LAST_INSERT_ID();";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@tipo", tipo);
                cmd.Parameters.AddWithValue("@lugar", lugar);
                cmd.Parameters.AddWithValue("@tipoPiel", string.IsNullOrEmpty(tipoPiel) ? DBNull.Value : (object)tipoPiel);
                cmd.Parameters.AddWithValue("@rutina", string.IsNullOrEmpty(rutina) ? DBNull.Value : (object)rutina);
                cmd.Parameters.AddWithValue("@componente", string.IsNullOrEmpty(componente) ? DBNull.Value : (object)componente);
                cmd.Parameters.AddWithValue("@idMarca", idMarca);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
