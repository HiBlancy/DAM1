using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Tema4_POOyArrays
{
    public class Sala
    {
        //Atributos
        private String pelicula;
        private int aforo;
        private int ocupadas;
        private float entrada;

        //Contructores
        public Sala()
        {

        }

        public Sala(String pelicula, int aforo)
        {
            this.pelicula = pelicula;
            this.aforo = aforo;
        }

        public Sala (string pelicula, int aforo, int ocupadas, float entrada)
        {
            this.pelicula = pelicula;
            this.aforo = aforo;
            this.ocupadas = ocupadas;
            this.entrada = entrada;
        }

        //getters y Setters
        public string Pelicula { get => pelicula; set => pelicula = value; }
        public int Aforo { get => aforo; set => aforo = value; }
        public int Ocupadas { get => ocupadas; set => ocupadas = value; }
        public float Entrada { get => entrada; set => entrada = value; }

        //Metodos propios
        public int butacasLibres()
        {
            return aforo - ocupadas;
        }
        public float porcentajeOcupacion()
        {
            return ocupadas * 100 / aforo;
        }
        public float ingresos()
        {
            return ocupadas * entrada;
        }
        public void vaciar()
        {
            ocupadas = 0;
        }

        public bool entraUno()
        {
            if (ocupadas < aforo)
            {
                ocupadas++;
                return true;
            }
            return false;
        }
    }
}
