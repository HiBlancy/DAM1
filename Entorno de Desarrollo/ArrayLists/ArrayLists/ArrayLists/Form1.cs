using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace ArrayLists
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();

            //se diferencia de java poniendo List en vez de ArrayList
            //lo mimso 1ue en java, int -> integer
            List<string> listaVisual = new List<string>();

            listaVisual.Add("Nombre");

            List<string> listaBestia = new List<string>()
            {
                "Lista",
                "De",
                "Varios",
                "Strings"
            };


            List<UsuarioModel> listaUsuarios = new List<UsuarioModel>();
            listaUsuarios.Add(new UsuarioModel("correoDeUsuario", "contraDeUsuario"));
            listaUsuarios.Add(new UsuarioModel("correoDeUsuario2", "contraDeUsuario2"));

            //.count en vez de .size
            for (int i = 0; i < listaUsuarios.Count; i++)
            {
                MessageBox.Show("La contra es " + listaUsuarios[i].Contra);
            }

            //INSERTAR
            UsuarioModel miUsuario = new UsuarioModel("1", "2");
            listaUsuarios.Add(miUsuario);
            listaUsuarios.Insert(2, miUsuario); //inserta en la 2da posicion

            //BORRAR
            listaUsuarios.Remove(miUsuario);
            listaUsuarios.RemoveAt(2); //borra lo que hay en la 2 espacio sin importar lo que haya
            listaUsuarios.RemoveAt(listaUsuarios.Count - 1); //borra el ultimo elemento

            //ORDENAR
            listaUsuarios.Sort(compararUsuarios); //comparara los correos, ya que esta definido en la funcion
            listaUsuarios.Reverse(); //le da la vuelta
            //puedes ordenar y luego darle la vuelta para que el ultimo sea el primero
        }

        public int compararUsuarios(UsuarioModel u1, UsuarioModel u2)
        {
            //0 los dos iguales
            //primero es mayor -> numero negativo
            //segundo es el mayor -> numero positivo
            //depende de la diferencia que hay por ejemplo alfabeticamente da esos numeros
            // r -> t = 2 espacios
            return u1.Correo.CompareTo(u2.Correo);
        }
    }
}
