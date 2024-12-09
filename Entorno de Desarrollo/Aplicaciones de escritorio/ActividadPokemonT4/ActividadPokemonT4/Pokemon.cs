using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ActividadPokemonT4
{
    internal class Pokemon
    {
        private String nombre;
        private int vida;

        public string Nombre { get => nombre; set => nombre = value; }
        public int Vida { get => vida; set => vida = value; }

        Pokemon()
        {

        }

        Pokemon(String nombre, int vida)
        {
            this.nombre = nombre;
            this.vida = vida;
        }
    }
}
