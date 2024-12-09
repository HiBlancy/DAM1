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
    public partial class Form2 : Form
    {
        private Sala[] cine;
        public Form2()
        {
            InitializeComponent();
        }

        public Form2(Sala[] cine)
        {
            InitializeComponent();
            this.cine = cine;

            for (int i = 1; i <= cine.Length; i++)
            {
                cbEligeSala.Items.Add("Sala " + i);
            }
        }

        private void cbEligeSala_SelectedIndexChanged(object sender, EventArgs e)
        {
            actualizar();
        }

        private void actualizar()
        {
            float total = 0;

            lblButacasLibres.Text = "" + cine[cbEligeSala.SelectedIndex].butacasLibres();
            lblPorentajeOcupacion.Text = "" + cine[cbEligeSala.SelectedIndex].porcentajeOcupacion();
            lblIngresosSala.Text = "" + cine[cbEligeSala.SelectedIndex].ingresos();

            foreach (Sala salaDeCine in cine)
            {
                if (salaDeCine != null)
                {
                    total += salaDeCine.ingresos();
                }
            }

            lblIngresosTotales.Text = "" + total;
        }

        private void btnVender_Click(object sender, EventArgs e)
        {
            if (cine[cbEligeSala.SelectedIndex].entraUno())
            {
                actualizar();
            }
            else
            {
                MessageBox.Show("La sala esta llena");
            }
        }

        private void btnVaciar_Click(object sender, EventArgs e)
        {
            cine[cbEligeSala.SelectedIndex].vaciar();
            actualizar();
        }
    }
}
