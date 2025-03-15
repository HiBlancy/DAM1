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
            Clases.CClientes objetoUsuarios = new Clases.CClientes();
            objetoUsuarios.MostrarClientes(dgvTotalClientes);
            // Establece el título del formulario
            this.Text = "VetManager - Gestión Veterinaria";
            this.dgvTotalClientes.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTotalClientes_CellDoubleClick);
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Clases.CConexion objetoConexion = new Clases.CConexion();
            objetoConexion.establecerConexion();
        }
        private void dgvTotalClientes_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Clases.CClientes objetoUsuarios = new Clases.CClientes();
            objetoUsuarios.SeleccionarClientes(dgvTotalClientes, txtID, txtNombre, txtApellido, txtDomicilio, txtTelefono);

        }

        private void LimpiarControles()
        {
            txtID.Text = string.Empty;
            txtNombre.Text = string.Empty;
            txtApellido.Text = string.Empty;
            txtDomicilio.Text = string.Empty;
            txtTelefono.Text = string.Empty;
        }
        private void btnGuardar_Click(object sender, EventArgs e)
        {
            Clases.CClientes objetoUsuarios = new Clases.CClientes();
            objetoUsuarios.GuardarClientes(txtID, txtNombre, txtApellido, txtDomicilio, txtTelefono);
            objetoUsuarios.MostrarClientes(dgvTotalClientes);
            LimpiarControles();
        }

        private void btnEliminar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Por favor, seleccione un cliente para eliminar.");
                return;
            }

            // Verifica que el ID sea un número válido
            if (!int.TryParse(txtID.Text, out int id))
            {
                MessageBox.Show("El ID del cliente no es válido.");
                return;
            }

            Clases.CClientes objetoUsuarios = new Clases.CClientes();
            objetoUsuarios.EliminarClientes(txtID);
            objetoUsuarios.MostrarClientes(dgvTotalClientes);
            LimpiarControles();
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Por favor, seleccione un cliente para modificar.");
                return;
            }

            Clases.CClientes objetoUsuarios = new Clases.CClientes();
            objetoUsuarios.ModificarClientes(txtID, txtNombre, txtApellido, txtDomicilio, txtTelefono);
            objetoUsuarios.MostrarClientes(dgvTotalClientes);
            LimpiarControles();
        }
    }
}
