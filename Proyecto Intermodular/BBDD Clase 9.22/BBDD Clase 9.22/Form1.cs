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
            this.dgvTotalClientes.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTotalClientes_CellDoubleClick);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Productos.CConexion objetoConexion = new Productos.CConexion();
            objetoConexion.establecerConexion();
        }
        private void dgvTotalClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Productos.CProductos objetoProducto = new Productos.CProductos();
            objetoProducto.SeleccionarMarca(dgvTotalClientes, txtID, txtNombre, txtFechaFundacion, txtPaisFundacion, txtTelefono);

        }

        private void LimpiarControles()
        {
            txtID.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtFechaFundacion.Text = string.Empty;
            txtPaisFundacion.Text = string.Empty;
            txtTelefono.Text = string.Empty;
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Productos.CProductos objetoUsuarios = new Productos.CProductos();
            objetoUsuarios.GuardarClientes(txtID, txtNombre, txtFechaFundacion, txtPaisFundacion, txtTelefono);
            objetoUsuarios.MostrarProductos(dgvTotalClientes);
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
            objetoUsuarios.MostrarProductos(dgvTotalClientes);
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
            objetoUsuarios.MostrarProductos(dgvTotalClientes);
            LimpiarControles();
        }

        private void btnVerProductos_Click(object sender, EventArgs e)
        {
            Productos.CProductos objetoProducto = new Productos.CProductos();
            objetoProducto.MostrarProductos(dgvTotalClientes);
        }

        private void btnVerMarcas_Click(object sender, EventArgs e)
        {
            Marcas.CMarcas objetoProducto = new Marcas.CMarcas();
            objetoProducto.MostrarMarcas(dgvTotalClientes);
        }

        private void btnAnadirMarca_Click(object sender, EventArgs e)
        {

        }
    }
}
