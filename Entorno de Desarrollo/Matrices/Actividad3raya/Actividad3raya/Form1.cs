using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Actividad3raya
{
    public partial class Form1 : Form
    {
        Button[,] cuadricula = new Button[3, 3];
        private bool turnoX = true;
        private int movimientos = 0; // Contador de movimientos
        public Form1()
        {
            InitializeComponent();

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


            // Verificar si el botón ya ha sido pulsado
            if (!string.IsNullOrEmpty(botonActual.Text))
            {
                MessageBox.Show("Este botón ya ha sido pulsado. Elige otro.");
                return;
            }

            // Alternar turnos entre "X" y "O"
            botonActual.Text = turnoX ? "X" : "O";
            movimientos++;
            turnoX = !turnoX;

            // Comprobar si hay ganador o empate
            if (VerificarGanador())
            {
                MessageBox.Show($"¡{botonActual.Text} ha ganado!");
                ReiniciarJuego();
            }
            else if (movimientos == 9)
            {
                MessageBox.Show("¡Empate!");
                ReiniciarJuego();
            }   
        }
        private bool VerificarGanador()
        {
            // Comprobación de filas, columnas y diagonales
            for (int i = 0; i < 3; i++)
            {
                // Comprobar filas
                if (!string.IsNullOrEmpty(cuadricula[i, 0].Text) &&
                    cuadricula[i, 0].Text == cuadricula[i, 1].Text &&
                    cuadricula[i, 1].Text == cuadricula[i, 2].Text)
                    return true;

                // Comprobar columnas
                if (!string.IsNullOrEmpty(cuadricula[0, i].Text) &&
                    cuadricula[0, i].Text == cuadricula[1, i].Text &&
                    cuadricula[1, i].Text == cuadricula[2, i].Text)
                    return true;
            }

            // Comprobar diagonales
            if (!string.IsNullOrEmpty(cuadricula[0, 0].Text) &&
                cuadricula[0, 0].Text == cuadricula[1, 1].Text &&
                cuadricula[1, 1].Text == cuadricula[2, 2].Text)
                return true;

            if (!string.IsNullOrEmpty(cuadricula[0, 2].Text) &&
                cuadricula[0, 2].Text == cuadricula[1, 1].Text &&
                cuadricula[1, 1].Text == cuadricula[2, 0].Text)
                return true;

            return false;
        }

        private void ReiniciarJuego()
        {
            // Limpiar la cuadrícula y reiniciar valores
            for (int i = 0; i < cuadricula.GetLength(0); i++)
            {
                for (int j = 0; j < cuadricula.GetLength(1); j++)
                {
                    cuadricula[i, j].Text = "";
                }
            }
            movimientos = 0;
            turnoX = true;
        }
    }
}