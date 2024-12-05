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
        public Form1()
        {
            InitializeComponent();
        }

        private void btnTerminado_Click(object sender, EventArgs e)
        {
            String titulo = txtbPelicula.Text;
            int aforo = (int)nudAforo.Value;
            int ocupadas = (int)nudAforo.Value;
            float precio = 0f;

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
            limpiar();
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

