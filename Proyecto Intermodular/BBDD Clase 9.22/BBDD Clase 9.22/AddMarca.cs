using BBDD_Clase_9._22.Productos;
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
    public partial class AddMarca : Form
    {
        public AddMarca()
        {
            InitializeComponent();
            //nombre de la ventana
            this.Text = "Añadir Nueva Marca";
            this.StartPosition = FormStartPosition.CenterParent;
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            // Validar campos obligatorios
            if (string.IsNullOrWhiteSpace(txtNombreMarca.Text))
            {
                MessageBox.Show("El nombre de la marca es obligatorio", "Validación",
                              MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtNombreMarca.Focus();
                return;
            }

            using (var conexion = new Productos.CConexion())
            {
                try
                {
                    // Obtener los valores del formulario
                    string nombre = txtNombreMarca.Text.Trim();
                    string anoFundacion = txtAnoFundacion.Text.Trim();
                    string lugarFundacion = txtPaisFundacion.Text.Trim();

                    // Insertar en la base de datos y obtener el ID generado
                    int idGenerado = InsertarMarca(conexion, nombre, anoFundacion, lugarFundacion);

                    // Mostrar mensaje de éxito con el ID
                    MessageBox.Show($"Marca añadida exitosamente!\n\n" +
                                $"ID: {idGenerado}\n" +
                                $"Nombre: {nombre}\n" +
                                $"Año: {anoFundacion}\n" +
                                $"País: {lugarFundacion}",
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

        //insertar los datos puestos en la base de datos
        private int InsertarMarca(Productos.CConexion conexion, string nombre, string anoFundacion, string lugarFundacion)
        {
            var conn = conexion.establecerConexion();
            if (conn == null) throw new Exception("No se pudo establecer la conexión");

            string query = @"
                INSERT INTO Marcas (Nombre_Marca, FechaFundacion, Pais) 
                VALUES (@nombre, @fecha, @lugar);
                SELECT LAST_INSERT_ID();";

            using (MySqlCommand cmd = new MySqlCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@nombre", nombre);
                cmd.Parameters.AddWithValue("@fecha", anoFundacion);
                cmd.Parameters.AddWithValue("@lugar", lugarFundacion);

                return Convert.ToInt32(cmd.ExecuteScalar());
            }
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}