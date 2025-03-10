package models;

public class Lavadora extends Electrodomestico{
    private int carga;

    private static final int CARGA_DEFECTO = 5;

    public Lavadora() {
    }

    public Lavadora(String color, double precioBase, int carga) {
        super(color, precioBase);
        this.carga = carga;
    }

    public Lavadora(int precioBase, double peso, char consumoEnergetico, String color, int carga) {
        super(precioBase, peso, consumoEnergetico, color);
        this.carga = carga;
    }
}
