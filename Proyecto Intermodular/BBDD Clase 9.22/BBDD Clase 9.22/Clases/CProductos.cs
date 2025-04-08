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
                        const string query = "select * from productos";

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

           
        }

        public void GuardarClientes(TextBox Id, TextBox Nombre, TextBox Apellidos, TextBox Domicilio, TextBox Telefono)
        {
            try
            {
                CConexion objetoConexion = new CConexion();

                //CAMBAIR
                String query = "insert into dueño (idDueño,nombre,apellidos,domicilio,telefono)" + "values('" + Id.Text + "','" + Nombre.Text + "','" + Apellidos.Text + "','" + Domicilio.Text + "', '" + Telefono.Text + "');";

                MySqlCommand myComannd = new MySqlCommand(query, objetoConexion.establecerConexion());
                MySqlDataReader reader = myComannd.ExecuteReader();
                MessageBox.Show("Se guardaron los registros correctamente");
                while (reader.Read())
                {

                }
                objetoConexion.cerrarConexion();

            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo realizar la conexion, error:" + ex.ToString());
            }
        }

        //public void SeleccionarMarca(DataGridView tablaClientes, TextBox Id, TextBox NombreMarca, TextBox FechaFundacion, TextBox Pais)
        public void SeleccionarProducto(DataGridView tablaClientes,
            TextBox Id, TextBox Nombre, TextBox Tipo, TextBox Lugar, TextBox TipoPiel, TextBox Rutina, TextBox ComponentePrincipal)
        {
            try
            {
                Id.Text = tablaClientes.CurrentRow.Cells[0].Value.ToString();
                Nombre.Text = tablaClientes.CurrentRow.Cells[1].Value.ToString();
                Tipo.Text = tablaClientes.CurrentRow.Cells[2].Value.ToString();
                Lugar.Text = tablaClientes.CurrentRow.Cells[3].Value.ToString();
                TipoPiel.Text = tablaClientes.CurrentRow.Cells[4].Value.ToString();
                Rutina.Text = tablaClientes.CurrentRow.Cells[5].Value.ToString();
                ComponentePrincipal.Text = tablaClientes.CurrentRow.Cells[6].Value.ToString();

            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo seleccionar, error:" + ex.ToString());
            }
        }

        public void ModificarClientes(TextBox Id, TextBox Nombre, TextBox Apellidos, TextBox Domicilio, TextBox Telefono)
        {
            try
            {
                CConexion objetoConexion = new CConexion();

                //CAMBIAR
                String query = "update dueño set nombre='" + Nombre.Text + "',apellidos='" + Apellidos.Text + "',domicilio='" + Domicilio.Text + "',telefono='" + Telefono.Text + "' where idDueño ='" + Id.Text + "';";

                MySqlCommand myComannd = new MySqlCommand(query, objetoConexion.establecerConexion());
                MySqlDataReader reader = myComannd.ExecuteReader();
                MessageBox.Show("Se actualizaron los registros correcgamente");
                while (reader.Read())
                {

                }
                objetoConexion.cerrarConexion();


            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo actualizar, error:" + ex.ToString());
            }
        }

        public void EliminarClientes(TextBox Id)
        {
            try
            {
                CConexion objetoConexion = new CConexion();

                //CAMBIAR
                String query = "delete from dueño where idDueño= '" + Id.Text + "';";

                MySqlCommand myComannd = new MySqlCommand(query, objetoConexion.establecerConexion());
                MySqlDataReader reader = myComannd.ExecuteReader();
                MessageBox.Show("Se eliminarón los registros correcgamente");
                while (reader.Read())
                {

                }
                objetoConexion.cerrarConexion();

            }
            catch (Exception ex)
            {
                MessageBox.Show("No se pudo eliminarón los datos, error:" + ex.ToString());
            }
        }
    }
}