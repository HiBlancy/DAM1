package models2;

public class Gato extends Animal{
    private String color;

    public Gato() {
    }

    public Gato(String nombre, int edad, String color) {
        super(nombre, edad);
        this.color = color;
    }

    public Gato(String color) {
        this.color = color;
    }

    public Gato(String nombre, int edad) {
        super(nombre, edad);
    }

    public String getColor() {
        return color;
    }

    public void setColor(String color) {
        this.color = color;
    }
}
