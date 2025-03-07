package models;

public class Moto extends Vehiculo{
    private int cilindrada;

    public Moto(){

    }

    public Moto(String matricula, String marca, int cilindrada) {
        super(matricula, marca);
        this.cilindrada = cilindrada;
    }

    public int getCilindrada() {
        return cilindrada;
    }

    public void setCilindrada(int cilindrada) {
        this.cilindrada = cilindrada;
    }
}
