using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Examen1
{
  public partial class EJERCICIO2 : Form
  {
    public EJERCICIO2()
    {
      InitializeComponent();
    }

    private void btnCalcular_Click(object sender, EventArgs e)
    {
      float precio = 0;

      if (cbDestino.SelectedIndex == -1)
      {
        MessageBox.Show("Selecciona un destino");
      }
      else {
        if (dtFecha.Value <= DateTime.Now)
        {
          MessageBox.Show("La fecha tiene que ser posterior a la de hoy");
        }
        else {
          if (!rbIda.Checked && !rbIdayVuelta.Checked)
          {
            MessageBox.Show("Tienes que seleccionar el tipo de viaje");
          }
          else {
            //CALCULAR EL PRECIO
            if (rbIda.Checked)
            {
              precio = 300;
            }
            else {
              precio = 550;
            }
            if (chTraslado.Checked) {
              precio += 75;
            }
            if (chCoche.Checked) {
              precio += 50 * (int)nudDias.Value;
            }
            if (chExcursion.Checked) {
              precio += 100;
            }
            if (chTodo.Checked) {
              precio += 20 * (int)nudDias.Value;
            }

            precio = (30*(int)nudDias.Value + precio)*(int)nudPersonas.Value;

            lbPrecio.Text = "" + precio;

            pbQR.Visible = true;
            btnGuardar.Visible = true;
          }
        }
      }
    }

    private void btnGuardar_Click(object sender, EventArgs e)
    {
      sfdGuardar.Filter = "Archivo de imagen (.jpg)|*.jpg|Archivo imagen (.png)|*.png";

      if (sfdGuardar.ShowDialog() == DialogResult.OK) {
        pbQR.Image.Save(sfdGuardar.FileName);
      }
    }

    private void btnReiniciar_Click(object sender, EventArgs e)
    {
      cbDestino.SelectedIndex = -1;
      nudPersonas.Value = 1;
      nudDias.Value = 1;
      dtFecha.Value = DateTime.Now;
      rbIda.Checked = false;
      rbIdayVuelta.Checked = false;
      chCoche.Checked = false;
      chTraslado.Checked = false;
      chExcursion.Checked = false;
      chTodo.Checked = false;
      pbQR.Visible = false;
      btnGuardar.Visible = false;
      lbPrecio.Text = "";
    }

        private void btnGuardarTodo_Click(object sender, EventArgs e)
        {
            if(cbDestino.SelectedIndex == -1)
            {
                MessageBox.Show("Debes seleccionar un destino");
                return;
            }

            int personas = (int)nudPersonas.Value;
            int dias = (int)nudDias.Value;
            DateTime fecha = dtFecha.Value;
            bool ida = rbIda.Checked;
            bool idaYVuelta = rbIdayVuelta.Checked;
            bool coche = chCoche.Checked;
            bool translado = chTraslado.Checked;
            bool excursion = chExcursion.Checked;
            bool todo = chTodo.Checked;
            String detino = cbDestino.Text;

            if(!ida && !idaYVuelta)
            {
                MessageBox.Show("debes seleccionar el tipo de viaje");
                return;
            }



            //AlumnoModel miAlumno = new AlumnoModel(nombre, anotaciones, notaFinal);

            //if (sfdGuardar.ShowDialog() == DialogResult.OK)
            //{
            //    rutaEscritura = sfdGuardar.FileName;

            //    if (rutaEscritura == null)
            //    {
            //        MessageBox.Show("mal");
            //    }
            //    else
            //    {
            //        //CrateText en vez del AppentText para borrar lo escrito y substiturlo
            //        StreamWriter salida = File.AppendText(rutaEscritura);
            //        salida.WriteLine(miAlumno.Nombre + ";" + miAlumno.Anotaciones + ";" + miAlumno.NotaFinal);
            //        salida.Close();
            //    }
            //}

            //limpiar();
        }
    }
}
