package models;

import interfaces.Prestable;

import java.time.LocalDate;

public class Libro extends ItemsBiblioteca implements Prestable {
    private String genero;

    public Libro() {
    }

    public Libro(String titulo, String autor, LocalDate publicacion, int cantidad, String genero) {
        super(titulo, autor, publicacion, cantidad);
        this.genero = genero;
    }

    public String getGenero() {
        return genero;
    }

    public void setGenero(String genero) {
        this.genero = genero;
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
