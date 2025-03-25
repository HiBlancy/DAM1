package models.items;

import models.ItemsBiblioteca;

import java.time.LocalDate;

public class Revista extends ItemsBiblioteca {
    private String tipo;

    public Revista() {
    }

    public Revista(String titulo, String autor, LocalDate publicacion, int cantidad, String tipo) {
        super(titulo, autor, publicacion, cantidad);
        this.tipo = tipo;
    }

    public String getTipo() {
        return tipo;
    }

    public void setTipo(String tipo) {
        this.tipo = tipo;
    }
}
