package models;

import java.time.LocalDate;

public abstract class ItemsBiblioteca {
    protected String titulo;
    protected String autor;
    protected LocalDate publicacion;
    protected int cantidad;

    public ItemsBiblioteca() {
    }

    public ItemsBiblioteca(String titulo, String autor, LocalDate publicacion, int cantidad) {
        this.titulo = titulo;
        this.autor = autor;
        this.publicacion = publicacion;
        this.cantidad = cantidad;
    }

    public String getTitulo() {
        return titulo;
    }

    public void setTitulo(String titulo) {
        this.titulo = titulo;
    }

    public int getCantidad() {
        return cantidad;
    }

    public void setCantidad(int cantidad) {
        this.cantidad = cantidad;
    }

    public LocalDate getPublicacion() {
        return publicacion;
    }

    public void setPublicacion(LocalDate publicacion) {
        this.publicacion = publicacion;
    }

    public String getAutor() {
        return autor;
    }

    public void setAutor(String autor) {
        this.autor = autor;
    }
}
