import models.Coche;
import models.Moto;
import models.Vehiculo;

public class Main {
    public static void main(String[] args) {
        Vehiculo vehiculo1 = new Vehiculo();
        vehiculo1.setMarca("Ford");
        vehiculo1.getMatricula();
        vehiculo1.arrancar();

        Coche coche1 =new Coche();
        coche1.setNumPuertas(2);
        coche1.setMatricula("fuwef");
        coche1.getMarca();
        coche1.arrancar();

        Moto moto1 = new Moto();
        moto1.setCilindrada(3);
        moto1.getMatricula();
    }
}