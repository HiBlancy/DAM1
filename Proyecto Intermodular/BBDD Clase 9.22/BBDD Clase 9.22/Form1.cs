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
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            // Establece el título del formulario
            this.Text = "Productos Skincare";
            this.dgvTodosProductos.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTodosProductos_CellDoubleClick);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Productos.CConexion objetoConexion = new Productos.CConexion();
            objetoConexion.establecerConexion();
        }
        private void dgvTodosProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //al selecionar un producto debe aparecer tanto info de marca como producto
            Marcas.CMarcas objetoMarca = new Marcas.CMarcas();
            objetoMarca.SeleccionarMarca(dgvTodosProductos, txtID, txtMarca, txtFechaFundacion, txtPaisFundacion);

            Productos.CProductos objetoProducto = new Productos.CProductos();
            objetoProducto.SeleccionarProducto(dgvTodosProductos, txtID, txtNombre, txtTipo, txtLugar, txtTipoPiel, txtRutina, txtComponentePrincipal);
        }

        private void LimpiarControles()
        {
            txtID.Text = string.Empty;
            txtMarca.Text = string.Empty;
            txtFechaFundacion.Text = string.Empty;
            txtPaisFundacion.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtTipo.Text = string.Empty;
            txtLugar.Text = string.Empty;
            txtTipoPiel.Text = string.Empty;
            txtRutina.Text = string.Empty;
            txtComponentePrincipal.Text = string.Empty;

        }
        //el hecho de guardar ira separada para cada funcion de añadir
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Productos.CProductos objetoUsuarios = new Productos.CProductos();
            objetoUsuarios.GuardarClientes(txtID, txtNombre, txtFechaFundacion, txtPaisFundacion, txtTelefono);
            objetoUsuarios.MostrarProductos(dgvTodosProductos);
            LimpiarControles();
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Por favor, seleccione un producto para eliminar.");
                return;
            }

            // Verifica que el ID sea un número válido
            if (!int.TryParse(txtID.Text, out int id))
            {
                MessageBox.Show("El ID del producto no es válido.");
                return;
            }

            Productos.CProductos objetoUsuarios = new Productos.CProductos();
            objetoUsuarios.EliminarClientes(txtID);
            objetoUsuarios.MostrarProductos(dgvTodosProductos);
            LimpiarControles();
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Por favor, seleccione un producto para modificar.");
                return;
            }

            Productos.CProductos objetoUsuarios = new Productos.CProductos();
            objetoUsuarios.ModificarClientes(txtID, txtNombre, txtFechaFundacion, txtPaisFundacion, txtTelefono);
            objetoUsuarios.MostrarProductos(dgvTodosProductos);
            LimpiarControles();
        }

        private void btnVerProductos_Click(object sender, EventArgs e)
        {
            Productos.CProductos objetoProducto = new Productos.CProductos();
            objetoProducto.MostrarProductos(dgvTodosProductos);
        }

        private void btnVerMarcas_Click(object sender, EventArgs e)
        {
            Marcas.CMarcas objetoProducto = new Marcas.CMarcas();
            objetoProducto.MostrarMarcas(dgvTodosProductos);
        }

        private void btnAnadirMarca_Click(object sender, EventArgs e)
        {
            using (var formAddMarca = new AddMarca())
            {
                // Mostrar el formulario como dialogo
                var result = formAddMarca.ShowDialog();

                // Si se guardó correctamente, actualizar la lista de marcas
                if (result == DialogResult.OK)
                {
                    // Aquí puedes actualizar tu DataGridView si es necesario
                    btnVerMarcas_Click(sender, e); // O llamar directamente a tu método de carga
                }
            }
        }
        
        private void btnAnadirProducto_Click(object sender, EventArgs e)
        {

        }
    }
}
