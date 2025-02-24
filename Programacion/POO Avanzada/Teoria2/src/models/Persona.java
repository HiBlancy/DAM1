package models;

public class Persona {
    private String nombre;
    public static String apellido;
    public static int contadorPerosnas;

    public Persona(){

    }
    public Persona(String nombre, String ape){
        this.nombre = nombre;
        apellido = ape;
        contadorPerosnas++;
    }

    public String getNombre() {
        return nombre;
    }

    public void setNombre(String nombre) {
        this.nombre = nombre;
    }

    public static void Saludar(){
        System.out.printf("Hola mundo " + apellido);
    }
    public void Saludar2(){
        System.out.println("Hello World soy " + this.nombre + " " + apellido);
    }
}
