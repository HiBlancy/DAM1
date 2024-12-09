using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Tema4_POOyArrays
{
    public partial class Form1 : Form
    {

        private Sala[] cine;
        public Form1()
        {
            InitializeComponent();
        }

        public Form1(Sala[] cine)
        {
            InitializeComponent();
            this.cine = cine;

            for (int i = 1; i <= cine.Length; i++)
            {
                cbSala.Items.Add("Sala " + i);
            }
        }

        private void btnTerminado_Click(object sender, EventArgs e)
        {
            String titulo = txtbPelicula.Text;
            int aforo = (int)nudAforo.Value;
            int ocupadas = (int)nudAforo.Value;
            float precio = 0f;
            int posicion;

            if (rb5.Checked)
            {
                precio = 5f;
            }
            else if (rb65.Checked)
            {
                precio = 6.5f;
            }
            else if (rb8.Checked) 
            { 
                precio = 8f;                                 
            }

            Sala uno = new Sala(titulo, aforo, ocupadas, precio);
            posicion = cbSala.SelectedIndex;

            if (posicion != -1)
            {
                cine[posicion] = uno;
                limpiar();
            }
            else
            {
                MessageBox.Show("Selecciona una sala primero");
            }

        }
        private void limpiar()
        {
            cbSala.SelectedIndex = -1;
            txtbPelicula.Clear();
            nudAforo.Value = 0;
            nudOcupadas.Value = 0;
            rb5.Checked = false;
            rb65.Checked = false;
            rb8.Checked = false;
        }
    }
}

