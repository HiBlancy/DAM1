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

namespace ExamenPrototipo
{
    public partial class Form1: Form
    {
        private String rutaEscritura;
        private String rutaLectura;
        private List<TallerModel> talleres = new List<TallerModel>();

        public Form1()
        {
            InitializeComponent();
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            if (txtNombreTaller.Text != null)
            {
                MessageBox.Show("tiene que tener nombre ñiñiñiñi");
                return;
            } else if (nudHoras.Value <= 0)
            {
                MessageBox.Show("tiene que durar al menos una hora ñiñiñiñi");
                return;
            }
            else
            {
                String nombre = txtNombreTaller.Text;
                int numHoras = (int)nudHoras.Value;
                bool curricular = cbCurricular.Checked;

                TallerModel taller = new TallerModel(nombre, numHoras, curricular);

                if (saveFileDialog1.ShowDialog() == DialogResult.OK)
                {
                    rutaEscritura = saveFileDialog1.FileName;
                    if (rutaEscritura == null)
                    {
                        MessageBox.Show("Algo ha salido mal");
                    }
                    else
                    {
                        StreamWriter salida = File.AppendText(rutaEscritura);
                        salida.WriteLine(taller.NombreTaller + ";" + taller.NumHoras + ";" + taller.TemarioCurricular);
                        salida.Close();

                        talleres.Add(taller);
                        cargarLista();
                    }
                    limpiar();
                }
            }    
        }

        private void cargarLista()
        {
            lbVisualizarTaller.Items.Clear();
            foreach(TallerModel t in talleres)
            {
                lbVisualizarTaller.Items.Add(t.NombreTaller + " tiene un total de " + t.NumHoras + " horas, y es curricular? " + t.TemarioCurricular);
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                rutaLectura = openFileDialog1.FileName;
                if(rutaLectura == null)
                {
                    MessageBox.Show("Algo ha salido mal");
                }
                else
                {
                    StreamReader entrada = File.OpenText(rutaLectura);
                    String linea = entrada.ReadLine();
                    while(linea != null)
                    {
                        String[] trocitos = linea.Split(';');
                        String nombre = trocitos[0];
                        int numHoras = int.Parse(trocitos[1]);
                        bool curricular = bool.Parse(trocitos[2]);

                        TallerModel taller = new TallerModel(nombre, numHoras, curricular);

                        talleres.Add(taller);

                        linea = entrada.ReadLine();
                    }
                    entrada.Close();
                    cargarLista();
                }
            }
        }

        private void limpiar()
        {
            txtNombreTaller.Clear();
            nudHoras.Value = 0;
            cbCurricular.Checked = false;
        }
    }
}
