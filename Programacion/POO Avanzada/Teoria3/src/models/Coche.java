package models;

public class Coche extends Vehiculo{
    private int numPuertas;

    public Coche() {
    }

    public Coche(String matricula, String marca, int numPuertas) {
        super(matricula, marca);
        this.numPuertas = numPuertas;
    }

    public int getNumPuertas() {
        return numPuertas;
    }

    public void setNumPuertas(int numPuertas) {
        this.numPuertas = numPuertas;
    }
}
