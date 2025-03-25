package models.items;

import interfaces.Prestable;
import models.ItemsBiblioteca;
import models.Usuario;

import java.time.LocalDate;

public class Comic extends ItemsBiblioteca implements Prestable {
    private String editorial;
    private String superHeroePrincipal;

    public Comic() {
    }

    public Comic(String titulo, String autor, LocalDate publicacion, int cantidad, String editorial, String superHeroePrincipal) {
        super(titulo, autor, publicacion, cantidad);
        this.editorial = editorial;
        this.superHeroePrincipal = superHeroePrincipal;
    }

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

    @Override
    public boolean prestar(Usuario usuario) {
        if (cantidad > 0) {
            cantidad--;
            usuario.getPrestados().add(this);
            return true;
        }
        return false;
    }

    @Override
    public boolean devolver(Usuario usuario) {
        if (usuario.getPrestados().contains(this)) {
            cantidad++;
            usuario.getPrestados().remove(this);
            return true;
        }
        return false;
    }
}
