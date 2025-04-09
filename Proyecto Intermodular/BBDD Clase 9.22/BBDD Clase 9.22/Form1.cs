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
        private string tablaActual = ""; // Puede ser "Marcas" o "Productos"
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
            if (e.RowIndex < 0) return; // Evitar clics en los encabezados

            if (tablaActual == "Marcas")
            {
                Marcas.CMarcas objetoMarca = new Marcas.CMarcas();
                objetoMarca.SeleccionarMarca(
                    dgvTodosProductos,
                    txtID,
                    txtMarca,
                    txtFechaFundacion,
                    txtPaisFundacion
                );
            }
            else if (tablaActual == "Productos")
            {
                Productos.CProductos objetoProducto = new Productos.CProductos();
                objetoProducto.SeleccionarProducto(
                    dgvTodosProductos,
                    txtID,
                    txtNombre,
                    txtTipo,
                    txtLugar,
                    txtTipoPiel,
                    txtRutina,
                    txtComponentePrincipal,
                    txtMarca,
                    txtFechaFundacion,
                    txtPaisFundacion
                );
            }
            else
            {
                MessageBox.Show("No se ha cargado ninguna tabla.");
            }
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
            objetoUsuarios.MostrarProductos(dgvTodosProductos);
            LimpiarControles();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (dgvTodosProductos.CurrentRow == null)
            {
                MessageBox.Show("Por favor, seleccione un elemento de la lista",
                              "Advertencia",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtID.Text, out int id))
            {
                MessageBox.Show("ID no válido",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                return;
            }

            if (tablaActual == "Marcas")
            {
                using (var marcaManager = new Marcas.CMarcas())
                {
                    if (marcaManager.EliminarMarca(id))
                    {
                        // Actualizar la vista
                        btnVerMarcas_Click(null, null);
                        LimpiarControles();
                    }
                }
            }
            else if (tablaActual == "Productos")
            {
                EliminarProducto();
            }
        }

        private void EliminarProducto()
        {
            if (!int.TryParse(txtID.Text, out int idProducto))
            {
                MessageBox.Show("ID de producto no válido",
                              "Error",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Error);
                return;
            }

            var confirmacion = MessageBox.Show($"¿Está seguro que desea eliminar el producto con ID {idProducto}?",
                                             "Confirmar eliminación",
                                             MessageBoxButtons.YesNo,
                                             MessageBoxIcon.Question);

            if (confirmacion == DialogResult.Yes)
            {
                using (var productoManager = new Productos.CProductos())
                {
                    if (productoManager.EliminarProducto(idProducto))
                    {
                        MessageBox.Show("Producto eliminado correctamente",
                                      "Éxito",
                                      MessageBoxButtons.OK,
                                      MessageBoxIcon.Information);

                        // Actualizar la vista
                        btnVerProductos_Click(null, null);
                        LimpiarControles();
                    }
                }
            }
        }

        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtID.Text))
            {
                MessageBox.Show("Por favor, seleccione un elemento de la lista para modificar.");
                return;
            }

            if (!int.TryParse(txtID.Text, out int id))
            {
                MessageBox.Show("ID no válido");
                return;
            }

            bool resultado = false;

            if (tablaActual == "Marcas")
            {
                using (var marcaManager = new Marcas.CMarcas())
                {
                    resultado = marcaManager.ModificarMarca(
                        id,
                        txtMarca.Text,
                        txtFechaFundacion.Text,
                        txtPaisFundacion.Text
                    );
                }
            }
            else if (tablaActual == "Productos")
            {
                if (!int.TryParse(txtMarca.Text, out int idMarca))
                {
                    MessageBox.Show("ID de marca no válido");
                    return;
                }

                using (var productoManager = new Productos.CProductos())
                {
                    resultado = productoManager.ModificarProducto(
                        txtNombre.Text,
                        txtTipo.Text,
                        txtLugar.Text,
                        txtTipoPiel.Text,
                        txtRutina.Text,
                        txtComponentePrincipal.Text
                    );
                }
            }

            if (resultado)
            {
                MessageBox.Show("Registro actualizado correctamente",
                              "Éxito",
                              MessageBoxButtons.OK,
                              MessageBoxIcon.Information);

                // Actualizar la vista según lo que estaba mostrando
                if (tablaActual == "Marcas")
                    btnVerMarcas_Click(null, null);
                else
                    btnVerProductos_Click(null, null);

                LimpiarControles();
            }
        }

        private void btnVerProductos_Click(object sender, EventArgs e)
        {
            tablaActual = "Productos";

            Productos.CProductos objetoProducto = new Productos.CProductos();
            objetoProducto.MostrarProductos(dgvTodosProductos);
            LimpiarControles();
        }

        private void btnVerMarcas_Click(object sender, EventArgs e)
        {
            tablaActual = "Marcas";

            Marcas.CMarcas objetoProducto = new Marcas.CMarcas();
            objetoProducto.MostrarMarcas(dgvTodosProductos);
            LimpiarControles();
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
            using (var formAddProducto = new AddProducto())
            {
                // Mostrar el formulario como dialogo
                var result = formAddProducto.ShowDialog();

                // Si se guardó correctamente, actualizar la lista de marcas
                if (result == DialogResult.OK)
                {
                    // Aquí puedes actualizar tu DataGridView si es necesario
                    btnVerMarcas_Click(sender, e); // O llamar directamente a tu método de carga
                }
            }
        }
    }
}
