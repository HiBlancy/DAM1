using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace AplicaionesDeEscritorio3
{
    public partial class Form1 : Form
    {
        private int numIntentos = 0;
        private Random adivinadorEdad = new Random();
        public Form1() // void start
        {
            InitializeComponent();
            
            tryAgain();
        }

        private void btnCorrecto_Click(object sender, EventArgs e)
        {
            numIntentos++;
            MessageBox.Show("Numero de inentos: " + numIntentos);
            numIntentos = 0;

            tryAgain();
        }

        private void btnIncorrecto_Click(object sender, EventArgs e)
        {
            numIntentos++;
            tryAgain();
        }
        private void tryAgain ()
        {
            int intentoEdad = adivinadorEdad.Next(0, 100);
            lblEdad.Text = intentoEdad.ToString() + " años";
            //Convert.ToSring(intentoEdad)
        }
    }
}
