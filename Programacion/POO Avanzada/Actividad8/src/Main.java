import models.Repartidor;

public class Main {
    public static void main(String[] args) {
        Repartidor r = new Repartidor("Marcos", 22, 2000, "zona 3");
        System.out.println(r);
        boolean aumento = r.Plus();

        if(aumento){
            System.out.println("Se le ha aumentado el sueldo " + r);
        }else {
            System.out.println("No se le ha aumentado el sueldo");
        }

    }
}