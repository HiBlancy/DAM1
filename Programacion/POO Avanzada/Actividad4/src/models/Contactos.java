package models;

public class Contactos {
    private int identificador;
    private String nombre;
    private int telefono;

    private static final int LONGITUD_DEFECTO = 10;


    public Contactos(String nombre, int telefono) {
        this.nombre = nombre;
        this.telefono = telefono;
        this.identificador = generarIdentificador();
    }

    private void generarIdentificador(){

    }
}
