package model;

public class Pokemon {
    private String nombre;
    private String entrenador;
    private int poder;

    public Pokemon() {
    }

    public Pokemon(String nombre, String entrenador, int poder) {
        this.nombre = nombre;
        this.entrenador = entrenador;
        this.poder = poder;
    }

    public int getPoder() {
        return poder;
    }

    public void setPoder(int poder) {
        this.poder = poder;
    }

    public String getNombre() {
        return nombre;
    }

    public void setNombre(String nombre) {
        this.nombre = nombre;
    }

    public String getEntrenador() {
        return entrenador;
    }

    public void setEntrenador(String dueno) {
        this.entrenador = entrenador;
    }

    @Override
    public String toString(){
        return "Nombre: " + nombre + " entrenador: " + entrenador + " poder: " + poder;
    }
}
