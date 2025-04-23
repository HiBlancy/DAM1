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
        //variable para controlar que tabla se esta mostrando
        private string tablaActual = ""; // Puede ser "Marcas" o "Productos"
        public Form1()
        {
            InitializeComponent();
            // Establece el titulo del formulario
            this.Text = "Productos Skincare";
            //asigna que al hacer doble click en el data grid haga una accion
            //(pintar datos sobre los campos correspondientes)
            this.dgvTodosProductos.CellDoubleClick += dgvTodosProductos_CellDoubleClick;
        }

        private void dgvTodosProductos_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                if (e.RowIndex < 0) return; // Ignorar clics en los encabezados

                //click a la tabla y que pinte los datos
                switch (tablaActual)
                {
                    case "Marcas":
                        CargarDatosMarcaSeleccionada();
                        break;
                    case "Productos":
                        CargarDatosProductoSeleccionado();
                        break;
                    default:
                        MessageBox.Show("No se ha cargado ninguna tabla.", "Advertencia",
                                      MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        break;
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error al seleccionar registro {ex.Message}");
            }
        }

        //carga los datos de una marca seleccionada en los controles
        private void CargarDatosMarcaSeleccionada()
        {
            using (var objetoMarca = new Marcas.CMarcas())
            {
                objetoMarca.SeleccionarMarca(
                    dgvTodosProductos,
                    txtID,
                    txtMarca,
                    txtFechaFundacion,
                    txtPaisFundacion
                );
            }
        }
        //carga los datos de un producto seleccionada en los controles
        private void CargarDatosProductoSeleccionado()
        {
            using (var objetoProducto = new Productos.CProductos())
            {
                objetoProducto.SeleccionarProducto(
                    dgvTodosProductos,
                    txtID,
                    txtNombre,
                    txtTipo,
                    txtLugar,
                    txtTipoPiel,
                    txtRutina,
                    txtComponentePrincipal,
                    txtMarca
                );
            }
        }

        //limpiar los campos a la hora de cambiar tablas o productos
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

        //elimina los datos de cierto producto o marca, llama a las funciones corresponientes
        //en las clases propias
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
                using (var productoManager = new Productos.CProductos())
                {
                    if (productoManager.EliminarProducto(id))
                    {
                        // Actualizar la vista
                        btnVerProductos_Click(null, null);
                        LimpiarControles();
                    }
                }
            }
        }

        //modificar algun dato de la tabla que se tenga seleccionada
        private void btnModificar_Click_1(object sender, EventArgs e)
        {
            //si no se tiene ningun elemento seleccionado, saca este mensaje en pantalla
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

            //dependiendo de que tabla es, llama a su correpondiente metodo en su propia clase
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
                using (var productoManager = new Productos.CProductos())
                {
                    resultado = productoManager.ModificarProducto(
                        id,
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
            }
        }

        //metodos para ver productos o marcas en el datagrid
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
                    btnVerMarcas_Click(sender, e); //llamar directamente a tu método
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
                    btnVerMarcas_Click(sender, e); //llamar directamente a tu método de carga
                }
            }
        }

        private void btnVISTA1_Click(object sender, EventArgs e)
        {
            Manager.DatabaseManager objetoManager = new Manager.DatabaseManager();
            objetoManager.ObtenerProductosCompletos();
            LimpiarControles();
        }
    }
}
