package models;

public class Electrodomestico {
    private double precioBase;
    private String color;
    private char consumoEnergetico;
    private double peso;

    private static String COLOR_DEFECTO = "blanco";
    private static char CONSUMOENERGETICO_DEFECTO = 'F';
    private static double PRECIOBASE_DEFECTO = 100;
    private static double PESO_DEFECTO = 5;

    public Electrodomestico(int precioBase, double peso, char consumoEnergetico, String color) {
        this.precioBase = precioBase;
        this.peso = peso;
        this.consumoEnergetico = consumoEnergetico;
        this.color = color;
    }

    public Electrodomestico(String color, double precioBase) {
        this.color = comprobarColor();
        this.precioBase = precioBase;
        this.consumoEnergetico = CONSUMOENERGETICO_DEFECTO;
        this.color = comprobarConsumoEnergetico();
    }

    public Electrodomestico() {
        this.precioBase = PRECIOBASE_DEFECTO;
        this.peso = PESO_DEFECTO;
        this.consumoEnergetico = CONSUMOENERGETICO_DEFECTO;
        this.color = COLOR_DEFECTO;
    }

    public double getPrecioBase() {
        return precioBase;
    }

    public void setPrecioBase(double precioBase) {
        this.precioBase = precioBase;
    }

    public String getColor() {
        return color;
    }

    public void setColor(String color) {
        this.color = color;
    }

    public char getConsumoEnergetico() {
        return consumoEnergetico;
    }

    public void setConsumoEnergetico(char consumoEnergetico) {
        this.consumoEnergetico = consumoEnergetico;
    }

    private boolean comprobarConsumoEnergetico(char letra){
        if(letra == 'a' || letra == 'b' || letra == 'c'|| letra == 'e' || letra == 'f'){
            return true;
        }else {
            return false;
        }

    }
    public void comprobarColor(String color){

    }
}
