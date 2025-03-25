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
    @Override
    public boolean prestar(Usuario usuario) {
        if (getCantidad() > 0) {
            usuario.getPrestados().add(this);
            setCantidad(getCantidad() - 1);
            return true;
        }
        return false;
    }

    @Override
    public boolean devolver(Usuario usuario) {
        if (usuario.getPrestados().contains(this)) {
            setCantidad(getCantidad() + 1);
            usuario.getPrestados().remove(this);
            return true;
        }
        return false;
    }

}
