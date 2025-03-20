package models;

public class Coches extends Vehiculo{
    private int numPuertas;

    public Coches() {
    }

    @Override
    public void arrancar() {
        System.out.println("Coche arrancado");
    }

    public Coches(String marca, String modelo, int numPuertas) {
        super(marca, modelo);
        this.numPuertas = numPuertas;
    }

    public int getNumPuertas() {
        return numPuertas;
    }

    public void setNumPuertas(int numPuertas) {
        this.numPuertas = numPuertas;
    }
}
