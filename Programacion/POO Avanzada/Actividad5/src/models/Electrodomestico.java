package models;

public class Electrodomestico {
    //atributos de la instancia
    protected double precioBase;
    protected String color;
    protected char consumoEnergetico;
    protected int peso;

    private static final String[] COLORES_PERMITIDOS = {"Blanco" , "negro" , "azul", "gris", "rojo"};

    //constantes con los valores por defecto
    private static final String COLOR_DEFECTO = "Blanco";
    private static final char CONSUMO_ENERGETICO_DEFECTO = 'F';
    private static final double PRECIOBASE_DEFECTO = 100;
    private static final int PESO_DEFECTO = 5;

    public Electrodomestico(int precioBase, int peso, char consumoEnergetico, String color) {
        this.precioBase = precioBase;
        this.peso = peso;
        this.consumoEnergetico = comprobarConsumo(consumoEnergetico);
        this.color = comprobarColor(color);
    }

    public Electrodomestico(double precioBase, int peso) {
        this.precioBase = precioBase;
        this.peso = peso;
        this.consumoEnergetico = CONSUMO_ENERGETICO_DEFECTO;
        this.color = COLOR_DEFECTO;
    }

    public Electrodomestico() {
        this.precioBase = PRECIOBASE_DEFECTO;
        this.peso = PESO_DEFECTO;
        this.consumoEnergetico = CONSUMO_ENERGETICO_DEFECTO;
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
        this.color = comprobarColor(color);
    }

    public char getConsumoEnergetico() {
        return consumoEnergetico;
    }

    //lamada a la funcion para coprobar su consumo
    public void setConsumoEnergetico(char consumoEnergetico) {
        this.consumoEnergetico = comprobarConsumo(consumoEnergetico);
    }

    public int getPeso() { return peso; }

    public void setPeso(int peso) { this.peso = peso;  }

    //comprobar que la letra que recibimos como parametro este entre los valores de A y F
    private char comprobarConsumo(char letra){
        if(letra >= 'a' && letra <= 'F'){
            return letra;
        }else {
            return CONSUMO_ENERGETICO_DEFECTO;
        }

    }
    private String comprobarColor(String color){
        boolean existe = false;

        for (String c: COLORES_PERMITIDOS){
            if(c.equalsIgnoreCase(color)){
                existe = true;
            }
        }

        if(existe){
            return color;
        }else {
            return COLOR_DEFECTO;
        }
    }
}
