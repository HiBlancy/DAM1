using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Ejercicio6_2
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void txtbNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void dtpFechaIncor_ValueChanged(object sender, EventArgs e)
        {
           
        }

        private void btnSeleccionarImagen_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Filter = "Imagenes|*.jpg;*.jpeg;*.png;*.bmp";

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                pbImagen.Image = Image.FromFile(openFileDialog.FileName);
            }
        }

        private void cbSalario_SelectedIndexChanged(object sender, EventArgs e)
        {
            switch (cbSalario.SelectedItem.ToString())
            {
                case "Empleado":
                    txtbSalario.Text = "1000";
                    break;
                case "Jefe de Departamento":
                    txtbSalario.Text = "1750";
                    break;
                case "Director":
                    txtbSalario.Text = "2500";
                    break;
            }
        }

        private void lblSalarioo_Click(object sender, EventArgs e)
        {

        }

        private void cbAdministracion_CheckedChanged(object sender, EventArgs e)
        {
            if (cbAdministracion.Checked)
            {
                MessageBox.Show("Cada persona a cargo en Administración supone un incremento del 5% del sueldo base.");
            }
        }

        private void cbMantenimiento_CheckedChanged(object sender, EventArgs e)
        {
            if (cbMantenimiento.Checked)
            {
                MessageBox.Show("Cada persona a cargo en Administración supone un incremento del 5% del sueldo base.");
            }
        }

        private void cbComerciales_CheckedChanged(object sender, EventArgs e)
        {
            if (cbComerciales.Checked)
            {
                MessageBox.Show("Cada persona a cargo en Administración supone un incremento del 5% del sueldo base.");
            }
        }

        private void cbProduccion_CheckedChanged(object sender, EventArgs e)
        {
            if (cbProduccion.Checked)
            {
                MessageBox.Show("Cada persona a cargo en Administración supone un incremento del 5% del sueldo base.");
            }
        }

        private void btnCalcularEdad_Click(object sender, EventArgs e)
        {
            DateTime fechaNacimiento = dtpFechaNaciminento.Value;
            int edad = DateTime.Now.Year - fechaNacimiento.Year;

            if (DateTime.Now.DayOfYear < fechaNacimiento.DayOfYear)
                edad--;

            MessageBox.Show("La edad del empleado es: " + edad + " años.");
        }

        private void CalcularAntiguedad_Click(object sender, EventArgs e)
        {
            DateTime fechaIncorporacion = dtpFechaIncor.Value;
            TimeSpan antiguedad = DateTime.Now - fechaIncorporacion;

            MessageBox.Show("La antigüedad del empleado es: " + antiguedad.Days + " días.");
        }

        private void btnCalcularPresentaciones_Click(object sender, EventArgs e)
        {
            DateTime fechaIncorporacion = dtpFechaIncor.Value;
            int mesesTrabajados = ((DateTime.Now.Year - fechaIncorporacion.Year) * 12) + DateTime.Now.Month - fechaIncorporacion.Month;

            if (mesesTrabajados < 3)
            {
                MessageBox.Show("No tiene derecho a prestaciones hasta haber cumplido 3 meses de antigüedad.");
                return;
            }

            decimal salario = decimal.Parse(txtbSalario.Text);
            decimal prestacion = (5 * salario / 30) * mesesTrabajados;

            MessageBox.Show("Las prestaciones del empleado son: " + prestacion.ToString("C"));
        }

        private void btnCalcularBonificacion_Click(object sender, EventArgs e)
        {
            decimal salarioFinal = ActualizarSalarioTotal();
            MessageBox.Show("El salario final del empleado, incluyendo incrementos, es: " + salarioFinal.ToString("C"),
                            "Salario Final",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Information);
        }

        private decimal ActualizarSalarioTotal()
        {
            decimal salarioBase;
            // Intentar convertir el texto a decimal. Si falla, asignar 0 a salarioBase
            if (!decimal.TryParse(txtbSalario.Text, out salarioBase))
            {
                MessageBox.Show("El valor del salario no es válido. Por favor, ingrese un valor numérico.", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return 0;
            }
            decimal incrementoTotal = 0;

            // Calcular el incremento por cada área en función del número en el NumericUpDown
            if (cbAdministracion.Checked)
            {
                incrementoTotal += salarioBase * 0.05m * nudAdministracion.Value;
            }

            if (cbMantenimiento.Checked)
            {
                incrementoTotal += salarioBase * 0.05m * nudMantenimiento.Value;
            }

            if (cbComerciales.Checked)
            {
                incrementoTotal += salarioBase * 0.05m * nudComerciales.Value;
            }

            if (cbProduccion.Checked)
            {
                incrementoTotal += salarioBase * 0.05m * nudProduccion.Value;
            }

            decimal salarioFinal = salarioBase + incrementoTotal;

            // Mostrar salario final en un TextBox (si tienes uno para el total)
            txtbSalario.Text = salarioFinal.ToString("C");

            // Calcular el salario final sumando el salario base y el incremento total
            return salarioFinal;
        }

        private void nudMantenimiento_ValueChanged(object sender, EventArgs e)
        {
            ActualizarSalarioTotal();
        }

        private void nudComerciales_ValueChanged(object sender, EventArgs e)
        {
            ActualizarSalarioTotal();
        }

        private void nudProduccion_ValueChanged(object sender, EventArgs e)
        {
            ActualizarSalarioTotal();
        }

        private void nudAdministracion_ValueChanged(object sender, EventArgs e)
        {
            ActualizarSalarioTotal();
        }
    }
}
