package models.items;

import interfaces.Prestable;
import models.ItemsBiblioteca;
import models.Usuario;

import java.time.LocalDate;

//la clase comic, al igual que libro, tiene como padre a ItemsBiblioteca
// hereda todos los parametros del padre
// tambien contiene la interfaz de prestable, que debe tener sus metodos o da error

public class Comic extends ItemsBiblioteca implements Prestable {
    private String editorial;
    private String superHeroePrincipal;

    //constructro vacio
    public Comic() {
    }

    //constructor de las parametros + los del padre, que los hereda
    public Comic(String titulo, String autor, LocalDate publicacion, int cantidad, String editorial, String superHeroePrincipal) {
        super(titulo, autor, publicacion, cantidad);
        this.editorial = editorial;
        this.superHeroePrincipal = superHeroePrincipal;
    }

    //getters y setters
    public String getEditorial() {
        return editorial;
    }

    public void setEditorial(String editorial) {
        this.editorial = editorial;
    }

    public String getSuperHeroePrincipal() {
        return superHeroePrincipal;
    }

    public void setSuperHeroePrincipal(String superHeroePrincipal) {
        this.superHeroePrincipal = superHeroePrincipal;
    }

    //metodos que provienen de la interfaz Prestable
    //EXACTAMENTE IGUAL A LA DEL LIBRO
    @Override
    public boolean prestar(Usuario usuario) {
        //verifica si hay canitad disponible
        if (getCantidad() > 0) {
            //agrega ESE comic a la lista de prestados del usuario
            usuario.getPrestados().add(this);
            //reduce -1 en la cantidad de comics disponibles
            setCantidad(getCantidad() - 1);
            //devuelve verdadero porque el hecho de prestar ha sido exitoso
            return true;
        }
        //no hay comics a prestar, devuelve false
        return false;
    }

    @Override
    public boolean devolver(Usuario usuario) {
        //verifica si el usuario contiene el comic que quiere devolver y lo quita de la arraylist
        if (usuario.getPrestados().remove(this)) {
            //agrega 1 a la cantidad de ese comic en la biblioteca
            setCantidad(getCantidad() + 1);
            //true porque se ha podido devolver
            return true;
        }
        //usuario no contiene ese comic no lo puede devolver algo que no tiene
        return false;
    }

    @Override
    public String toString() {
        return "Comic: " +
                "SuperHeroe Principal: " + superHeroePrincipal +
                ", titulo: " + titulo +
                ", autor: " + autor +
                ", publicacion: " + publicacion +
                ", cantidad: " + cantidad +
                ", editorial: " + editorial;
    }
}
