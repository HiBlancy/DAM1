package models.items;

import models.ItemsBiblioteca;

import java.time.LocalDate;

public class Revista extends ItemsBiblioteca {
    private String tipo;

    //constructor vacio
    public Revista() {
    }

    //constructor completo junto a los parametros del padre y propios
    public Revista(String titulo, String autor, LocalDate publicacion, int cantidad, String tipo) {
        super(titulo, autor, publicacion, cantidad);
        this.tipo = tipo;
    }

    //getters y setters
    public String getTipo() {
        return tipo;
    }

    public void setTipo(String tipo) {
        this.tipo = tipo;
    }

    @Override
    public String toString() {
        return "Revista: " +
                "tipo de revista: " + tipo +
                ", titulo: " + titulo +
                ", autor: " + autor +
                ", publicacion: " + publicacion +
                ", cantidad: " + cantidad;
    }
}
