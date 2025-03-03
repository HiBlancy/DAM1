using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FicherosEjemplo
{
    //ponner siempre public, y si es es internal cambiarlo
    public class AlumnoModel
    {
        private String nombre;
        private String anotaciones;
        private double notaFinal;

        public AlumnoModel(string nombre, string anotaciones, double notaFinal)
        {
            this.nombre = nombre;
            this.anotaciones = anotaciones;
            this.notaFinal = notaFinal;
        }

        public string Nombre { get => nombre; set => nombre = value; }
        public string Anotaciones { get => anotaciones; set => anotaciones = value; }
        public double NotaFinal { get => notaFinal; set => notaFinal = value; }
    }
}
