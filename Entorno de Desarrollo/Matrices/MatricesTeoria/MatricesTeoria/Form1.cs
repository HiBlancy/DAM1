using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace MatricesTeoria
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            /*

            //Matrices de 1 dimension, se inicializa igual que en java
            int[] arrayEnteros = new int[3];
            int[] arrayEnterosBtuto =
            {
                1, 2, 3, 60
            };

            for (int i = 0; i < arrayEnteros.Length; i++)
            {
                MessageBox.Show("" + arrayEnteros[i]);
            }

            //Matrices de mas dimensiones irregulares
            //filas * columnas -> esta va a temer 3 filas
            int[][] arrayIrregualr = new int[3][];
            arrayIrregualr[0] = new int[20];
            arrayIrregualr[1] = new int[10];
            arrayIrregualr[2] = new int[5];
            for (int i = 0; i < arrayIrregualr.Length; i++)
            {
                for (int j = 0; j < arrayIrregualr[i].Length; j++)
                {
                    MessageBox.Show("" + arrayIrregualr[i][j]);
                }
            }

            //Matrices de mas dimensiones regulares
            //a diferencia de java, en vez de dos cajitas, las dimensiones se definene
            //dentro de la caja separada con un coma, seria una bidimensional de 3*3
            int[,] arrayRegular = new int[3,3];
            int[,,] array3d = new int[3,3,5]; //arrays 3dimensionales

            //tambien cambia un poco el tema de recorrerlas
            for(int i = 0;i < arrayRegular.GetLength(0); i++)
            {
                for(int j = 0;j < arrayRegular.GetLength(1); j++)
                {
                    MessageBox.Show("" + arrayRegular[i,j]);
                }
            }

            */

            Button[,] cuadricula = new Button[4, 4];

            for (int i = 0; i < cuadricula.GetLength(0); i++)
            {
                for (int j = 0; j < cuadricula.GetLength(1); j++)
                {
                    cuadricula[i, j] = new Button();

                    //tamanio
                    cuadricula[i, j].Width = 100;
                    cuadricula[i, j].Height = 100;

                    //posicion
                    cuadricula[i, j].Top = i * 100;
                    cuadricula[i, j].Left = j * 100;

                    //texto
                    cuadricula[i, j].Text = "" + i + " - " + j;
                    cuadricula[i, j].Tag = "" + i + " - " + j;

                    //accion
                    cuadricula[i, j].Click += new EventHandler(this.botonPulsado);

                    //dibujar 
                    this.Controls.Add(cuadricula[i, j]);
                }
            }
        }
        private void botonPulsado(Object sender, EventArgs e)
        {
            Button botonActual = (Button)sender;
            MessageBox.Show("" + botonActual.Text);
        }
    }
}
