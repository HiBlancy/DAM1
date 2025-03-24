package models;

import interfaces.Entregable;

public class Serie implements Entregable {
    private String titulo;
    private int numTemporadas;
    private boolean entregado;
    private String genero;
    private String creador;

    private static final int NUM_TEMPORADAS_DEFECTO = 3;
    private static final boolean ENTREGADO_DEFECTO = false;

    //Si recibimos su valor, lo usamos para inicializar el atributo, si no lo recibimos
    //pero tenemos un valor por defencto, lo usamos para inicializar el atributo
    // si no lo recibimos y no tenemos su calor por defecto, no lo inicializamos y dejamos
    //que java le ponga el valor por defecto
    public Serie() {
        this.numTemporadas = NUM_TEMPORADAS_DEFECTO;
        this.entregado = ENTREGADO_DEFECTO;
    }

    public Serie(String creador, String titulo) {
        this.creador = creador;
        this.titulo = titulo;
        this.numTemporadas = NUM_TEMPORADAS_DEFECTO;
        this.entregado = ENTREGADO_DEFECTO;
    }

    public Serie(String titulo, int numTemporadas, boolean entregao, String genero, String creador) {
        this.titulo = titulo;
        this.numTemporadas = numTemporadas;
        this.entregado = entregao;
        this.genero = genero;
        this.creador = creador;
    }

    public String getTitulo() {
        return titulo;
    }

    public void setTitulo(String titulo) {
        this.titulo = titulo;
    }

    public int getNumTemporadas() {
        return numTemporadas;
    }

    public void setNumTemporadas(int numTemporadas) {
        this.numTemporadas = numTemporadas;
    }

    public String getGenero() {
        return genero;
    }

    public void setGenero(String genero) {
        this.genero = genero;
    }

    public String getCreador() {
        return creador;
    }

    public void setCreador(String creador) {
        this.creador = creador;
    }

    @Override
    public String toString() {
        return "Serie{" +
                "titulo='" + titulo + '\'' +
                ", numTemporadas=" + numTemporadas +
                ", entregao=" + entregado +
                ", genero='" + genero + '\'' +
                ", creador='" + creador + '\'' +
                '}';
    }

    @Override
    public void entregar() {
        this.entregado = true;
    }

    @Override
    public void devolver() {
        this.entregado = false;
    }

    @Override
    public Boolean isEntregado() {
        return this.entregado;
    }

    //comparar 2 obj ->
    // num de temporadas de dos objetos de serie.
    // this -> el objeto desde el cual llamo al metodo
    // a -> el objeto que pasamos como parametro
    @Override
    public int compareTo(Object a) {
        //castear el objeto de Objeto a un objeto serie, para acceder a su valor numTemporadas
        Serie s = (Serie) a;
        //ya hemos transofrmado de Objet a Serie, ahora comparamos la diferenta del num de temporadas
        int diferencia = this.numTemporadas - s.getNumTemporadas();
        //devolvemos la diferencia de temporadas
        return diferencia;
    }
}
