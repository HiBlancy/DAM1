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
    @Override
    public boolean prestar(Usuario usuario) {
        if (getCantidad() > 0) {
            setCantidad(getCantidad() - 1);
            usuario.getPrestados().add(this);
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
