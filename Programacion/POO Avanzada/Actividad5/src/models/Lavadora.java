package models;

public class Lavadora extends Electrodomestico{
    private int carga;

    private static final int CARGA_DEFECTO = 5;

    public Lavadora() {
        //super();
        this.carga = CARGA_DEFECTO;
    }

    public Lavadora(double precioBase, int peso) {
        super(precioBase, peso);
        this.carga = CARGA_DEFECTO;
    }

    public Lavadora(int precioBase, int peso, char consumoEnergetico, String color, int carga) {
        super(precioBase, peso, consumoEnergetico, color);
        this.carga = carga;
    }

    public int getCarga() {
        return carga;
    }

    public void setCarga(int carga) {
        this.carga = carga;
    }
}
