package models;

import java.time.LocalDate;

//las clases abstractas no se pueden instanciar directamente, o sea, no se pueden crear objetos de ella directamente
//se una como plantilla para otras clases

public abstract class ItemsBiblioteca {
    protected String titulo;
    protected String autor;
    protected LocalDate publicacion;
    protected int cantidad;

    //deben ser protected si de esta se quieren heredar
    //protected permite a las subclases acceder a sus atributos, pero que este oculto para el resto

    //constructores, tanto vacio como con parametros
    public ItemsBiblioteca() {
    }

    public ItemsBiblioteca(String titulo, String autor, LocalDate publicacion, int cantidad) {
        this.titulo = titulo;
        this.autor = autor;
        this.publicacion = publicacion;
        this.cantidad = cantidad;
    }

    //getters y setters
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

    @Override
    public String toString() {
        return "ItemsBiblioteca{" +
                "titulo='" + titulo + '\'' +
                ", autor='" + autor + '\'' +
                ", publicacion=" + publicacion +
                ", cantidad=" + cantidad +
                '}';
    }
}
