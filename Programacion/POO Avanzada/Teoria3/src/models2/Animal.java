package models2;

public class Animal {
    protected String nombre;
    protected int edad;

    public Animal() {
    }

    public Animal(String nombre, int edad) {
        this.edad = edad;
        this.nombre = nombre;
    }

    public String getNombre() {
        return nombre;
    }

    public void setNombre(String nombre) {
        this.nombre = nombre;
    }

    public int getEdad() {
        return edad;
    }

    public void setEdad(int edad) {
        this.edad = edad;
    }

    public void hablar(){
        System.out.println("El animal esta hablando");
    }
}
