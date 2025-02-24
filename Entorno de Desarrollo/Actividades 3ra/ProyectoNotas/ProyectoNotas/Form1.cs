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

namespace ProyectoNotas
{
    public partial class Form1 : Form
    {
        private List<AlumnoModel> listaAlumnos = new List<AlumnoModel>();
        private int contadorId = 0;
        private String rutaEscritura;
        private String rutaLectura;

        public Form1()
        {
            InitializeComponent();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (validarDatos())
            {
                if(saberQuienEs() == -1)
                {
                    int id = contadorId;
                    String apellidos = txtbApellido.Text;
                    String nombre = txtNombre.Text;
                    float nota1 = (float)nud1.Value;
                    float nota2 = (float)nud2.Value;
                    float nota3 = (float)nud3.Value;

                    AlumnoModel miAlumno = new AlumnoModel(id, apellidos, nombre,
                        nota1, nota2, nota3);
                    listaAlumnos.Add(miAlumno);
                    txtNotaFinal.Text = "" + miAlumno.NotaMedia;
                    contadorId++;
                    cargarLista();
                    limpiar();

                    escribirAlumno(miAlumno);
                }
            }
            else
            {
                MessageBox.Show("Error");
            }
        }

        private void escribirAlumno(AlumnoModel miAlumno)
        {
            if (rutaEscritura == null)
            {
                MessageBox.Show("Tienes que guardar antes el archivo");
            }
            else 
            {
                StreamWriter salida = File.AppendText(rutaEscritura);
                salida.WriteLine(miAlumno.Nombre + ";" + miAlumno.Apellidos + ";" +
                    miAlumno.Nota1 + ";" + miAlumno.Nota2 + ";" + miAlumno.Nota3 + ";" +
                    miAlumno.NotaMedia);
                salida.Close();
            }
        }

        private void limpiar()
        {
            txtbApellido.Clear();
            txtNombre.Clear();
            nud1.Value = 0;
            nud2.Value = 0;
            nud3.Value = 0;
            txtNotaFinal.Clear();
            rbOrdenarApellido.Checked = false;
            rbAlumnosSuspendidos.Checked = false;
            rbAlumnosAprobados.Checked = false;
        }

        private bool validarDatos()
        {
            if(txtbApellido.Text == "" || txtNombre.Text == "")
            {
                return false;
            }
            return true;
        }

        private void cargarLista()
        {
            listaAlumnos.Clear();
            StreamReader entrada = File.OpenText(rutaLectura);
            String linea = entrada.ReadLine();

            while(linea != null)
            {
                String[] trocitos = linea.Split(';');
                AlumnoModel a = new AlumnoModel(contadorId, 
                    trocitos[1], 
                    trocitos[0], 
                    float.Parse(trocitos[2]), 
                    float.Parse(trocitos[3]), 
                    float.Parse(trocitos[4])
                    );
                listaAlumnos.Add(a);
                linea = entrada.ReadLine();
            }
            entrada.Close();
        }

        private void lbLista_SelectedIndexChanged(object sender, EventArgs e)
        {
            int seleccionado = saberQuienEs();

            foreach(AlumnoModel alumno in listaAlumnos)
            {
                if(alumno.Identificador == seleccionado)
                {
                    txtbApellido.Text = alumno.Apellidos;
                    txtNombre.Text = alumno.Nombre;
                    nud1.Value = (decimal)alumno.Nota1;
                    nud2.Value = (decimal)alumno.Nota2;
                    nud3.Value = (decimal)alumno.Nota3;
                    txtNotaFinal.Text = "" + alumno.NotaMedia;
                }
            }
        }

        private int saberQuienEs()
        {
            int seleccionado;
            if(lbLista.SelectedIndex != -1)
            {
                String[] trozitos = lbLista.SelectedItem.ToString().Split(' ');
                seleccionado = int.Parse(trozitos[0]);
            }
            else
            {
                seleccionado = -1;
            }

            return seleccionado;
        }

        private void btnMod_Click(object sender, EventArgs e)
        {
            if (validarDatos())
            {
                int seleccionado = saberQuienEs();

                foreach(AlumnoModel alumno in listaAlumnos)
                {
                    if(alumno.Identificador == seleccionado)
                    {
                        alumno.Apellidos = txtbApellido.Text;
                        alumno.Nombre = txtNombre.Text;
                        alumno.Nota1 = (float)nud1.Value;
                        alumno.Nota2 = (float)nud2.Value;
                        alumno.Nota3 = (float)nud3.Value;
                        alumno.NotaMedia = alumno.calcularNotaMedia();
                    }
                }
                limpiar();
            }
            else
            {
                MessageBox.Show("Error");
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            if (validarDatos())
            {
                int seleccionado = saberQuienEs();

                foreach (AlumnoModel alumno in listaAlumnos)
                {
                    if (alumno.Identificador == seleccionado)
                    {
                        listaAlumnos.Remove(alumno);
                        break;
                    }
                }
                limpiar();
            }
            else
            {
                MessageBox.Show("Error");
            }
        }

        private void rbOrdenarApellido_CheckedChanged(object sender, EventArgs e)
        {
            listaAlumnos.Sort();
        }

        private void rbAlumnosAprobados_CheckedChanged(object sender, EventArgs e)
        {
            List<AlumnoModel> aprobados = new List<AlumnoModel>();
            foreach(AlumnoModel alumno in listaAlumnos)
            {
                if(alumno.NotaMedia >= 5)
                {
                    aprobados.Add(alumno);
                }
            }
        }

        private void rbAlumnosSuspendidos_CheckedChanged(object sender, EventArgs e)
        {
            List<AlumnoModel> suspendidos = new List<AlumnoModel>();
            foreach (AlumnoModel alumno in listaAlumnos)
            {
                if(alumno.NotaMedia < 5)
                {
                    suspendidos.Add(alumno);
                }
            }
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if(sfdGuardar.ShowDialog() == DialogResult.OK) 
            {
                rutaEscritura = sfdGuardar.FileName;
                txtArchivo.Text = rutaEscritura;
            }
        }

        private void btnAbrir_Click(object sender, EventArgs e)
        {
            if(ofdAbrir.ShowDialog() == DialogResult.OK)
            {
                rutaLectura = ofdAbrir.FileName;
                txtArchivo.Text = rutaLectura;
                rellenarAlumnos();
            }
        }

        private void rellenarAlumnos()
        {
            lbLista.Items.Clear();
            foreach(AlumnoModel a in listaAlumnos)
            {
                lbLista
            }
        }
    }
}
