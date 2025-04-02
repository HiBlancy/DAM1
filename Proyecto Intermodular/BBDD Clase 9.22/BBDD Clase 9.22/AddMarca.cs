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

            try
            {
                // Obtener los valores del formulario
                string nombre = txtNombreMarca.Text.Trim();
                string anoFundacion = txtAnoFundacion.Text.Trim();
                string lugarFundacion = txtPaisFundacion.Text.Trim();

                // Insertar en la base de datos
                bool resultado = InsertarMarca(nombre, anoFundacion, lugarFundacion);

                if (resultado)
                {
                    MessageBox.Show("Marca añadida exitosamente!", "Éxito",
                                  MessageBoxButtons.OK, MessageBoxIcon.Information);
                    this.DialogResult = DialogResult.OK;
                    this.Close();
                }
            }
            catch (MySqlException ex)
            {
                MessageBox.Show($"Error de MySQL ({ex.Number}): {ex.Message}",
                              "Error de base de datos",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al guardar la marca: {ex.Message}",
                              "Error",
                              MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool InsertarMarca(string nombre, string anoFundacion, string lugarFundacion)
        {
            using (var conn = new CConexion().establecerConexion())
            {
                conn.Open();
                string query = @"INSERT INTO Marcas 
                            (Nombre_Marca, FechaFundacion, Pais) 
                            VALUES (@nombre, @fecha, @lugar)";

                using (MySqlCommand cmd = new MySqlCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@nombre", nombre);
                    cmd.Parameters.AddWithValue("@fecha", anoFundacion);
                    cmd.Parameters.AddWithValue("@lugar", lugarFundacion);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    return rowsAffected > 0;
                }
            }
        }
    }
}
