package models;

public class Persona {
    private String nombre;
    private int votos;


    public Persona(){

    }

    public Persona(String nombre) {
        this.nombre = nombre;
        this.votos = 0;
    }

    public String getNombre(){
        return nombre;
    }

    public void setNombre(String nombre){
        this.nombre = nombre;
    }

    public int getVotos(){
        return votos;
    }

    public void setVotos(int votos){
        this.votos = votos;
    }

    public void incrementarVoto() {
        this.votos++;
    }
}
