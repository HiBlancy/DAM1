package models.items;

import interfaces.Prestable;
import models.ItemsBiblioteca;
import models.Usuario;

import java.time.LocalDate;

//la clase libro tiene como padre a ItemsBiblioteca, lo que la hace ser una clase hija
// hereda todos los parametros y metodos(que esto no tiene) del padre
// tambien contiene la interfaz de prestable, que debe tener sus metodos por obligacion

public class Libro extends ItemsBiblioteca implements Prestable {
    private String genero;

    //constructor vacio
    public Libro() {
    }

    //constructor completo junto a los parametros del padre y propios
    public Libro(String titulo, String autor, LocalDate publicacion, int cantidad, String genero) {
        super(titulo, autor, publicacion, cantidad);
        this.genero = genero;
    }

    //getters y setter
    public String getGenero() {
        return genero;
    }

    public void setGenero(String genero) {
        this.genero = genero;
    }

    //metodos que provienen de la interfaz Prestable
    //EXACTAMENTE IGUAL A LA DEL COMIC
    @Override
    public boolean prestar(Usuario usuario) {
        //verifica si hay canitad disponible
        if (getCantidad() > 0) {
            //agrega ESE libro a la lista de prestados del usuario
            usuario.getPrestados().add(this);
            //reduce -1 en la cantidad de libros disponibles
            setCantidad(getCantidad() - 1);
            //devuelve verdadero porque el hecho de prestar ha sido exitoso
            return true;
        }
        //no hay libros a prestar, devuelve false
        return false;
    }

    @Override
    public boolean devolver(Usuario usuario) {
        //verifica si el usuario contiene el libro que quiere devolver y lo quita de la arraylist
        if (usuario.getPrestados().remove(this)) {
            //agrega 1 a la cantidad de ese libro en la biblioteca
            setCantidad(getCantidad() + 1);
            //true porque se ha podido devolver
            return true;
        }
        //usuario no contiene ese libro no lo puede devolver algo que no tiene
        return false;
    }


    @Override
    public String toString() {
        return "Libro{" +
                "cantidad=" + cantidad +
                ", genero='" + genero + '\'' +
                ", titulo='" + titulo + '\'' +
                ", autor='" + autor + '\'' +
                ", publicacion=" + publicacion +
                '}';
    }
}
