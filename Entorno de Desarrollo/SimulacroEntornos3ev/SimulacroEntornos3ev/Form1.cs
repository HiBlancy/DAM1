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
using MySql.Data.MySqlClient; //añadir esto manualmente
//despues de importar en referencias un dll de mysql

namespace SimulacroEntornos3ev
{
    public partial class Form1: Form
    {
        private String rutaEscribir;
        private String rutaLeer;
        private List<Personaje> listaPersonajes = new List<Personaje>();
        private MySqlConnection conexion;

        public Form1()
        {
            InitializeComponent();
            MySqlConnectionStringBuilder builder = new MySqlConnectionStringBuilder;
            builder.Server = "localhost";
            builder.Port = 3306;
            builder.UserID = "root";
            builder.Password = "BlancyIsHere9877";
            builder.Database = "personajes";

            conexion = new MySqlConnection(builder.ToString());
        }

        private void btnGuardar_Click(object sender, EventArgs e)
        {
            String nombre = txtNombre.Text;
            int vidas = (int)nudVidas.Value;
            int nivel = (int)nudNivel.Value;

            Personaje p = new Personaje(nombre, vidas, nivel);

            if(saveFileDialog1.ShowDialog() == DialogResult.OK)
            {
                rutaEscribir = saveFileDialog1.FileName;

                StreamWriter salida = File.AppendText(rutaEscribir);

                salida.WriteLine(p.Nombre + ";" + p.Vidas + ";" + p.Nivel); //guarda todos los valores separados por ;
                salida.Close();

                listaPersonajes.Add(p);
                cargarLista();
            }
        }

        private void btnCargar_Click(object sender, EventArgs e)
        {
            if(openFileDialog1.ShowDialog() == DialogResult.OK)
            {
                rutaLeer = openFileDialog1.FileName;

                listaPersonajes.Clear(); //limpiar la lista

                StreamReader entrada = File.OpenText(rutaLeer);
                String linea = entrada.ReadLine(); //lee la 1ra linea del txt

                while(linea != null)
                {
                    String[] trocitos = linea.Split(';'); //comillas simples para el caracter por el cual se separan

                    String nombre = trocitos[0];
                    int vidas = int.Parse(trocitos[1]);
                    int nivel = int.Parse(trocitos[2]);

                    Personaje p = new Personaje(nombre, vidas, nivel);

                    listaPersonajes.Add(p); //rellena 

                    linea = entrada.ReadLine();
                }
                entrada.Close();
                cargarLista();
            }
        }

        private void cargarLista()
        {
            listBox1.Items.Clear();
            foreach(Personaje p in listaPersonajes)
            {
                listBox1.Items.Add(p.Nombre + " " + p.Vidas + " " + p.Nivel);
            }
        }
    }
}
