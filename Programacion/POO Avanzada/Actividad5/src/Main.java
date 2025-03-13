import models.Electrodomestico;
import models.Lavadora;
import models.Television;

import java.util.ArrayList;

public class Main {
    public static void main(String[] args) {
        Electrodomestico ele1 = new Electrodomestico();
        System.out.println(ele1.getColor());

        Lavadora lavadora1 = new Lavadora(150, 30);
        System.out.println(lavadora1.getPrecioBase());

        //los cambia a los de defecto ya que no cumplen con las normas de color o consumo
        Television tele = new Television(2000, 20, 'X', "amarillo", 50, true);
        System.out.println(tele.getColor());
        System.out.println(tele.getConsumoEnergetico());

        ArrayList<Electrodomestico> electrodomestico = new ArrayList<>();

        electrodomestico.add(ele1);
        electrodomestico.add(tele);
        electrodomestico.add(lavadora1);
        electrodomestico.add(new Television());
        electrodomestico.add(new Television());
        electrodomestico.add(new Television());
        electrodomestico.add(new Lavadora());
        electrodomestico.add(new Lavadora());
        electrodomestico.add(new Electrodomestico());

        int conEle = 0;
        int conTele = 0;
        int conLava = 0;

        for(Electrodomestico e: electrodomestico){
            if(e instanceof Television){
                conTele++;
            } else if (e instanceof Lavadora) {
                conLava++;
            }
            conEle++;
        }
        System.out.println("Electrodomesticos " + conEle);
        System.out.println("Televisiones " + conTele);
        System.out.println("Lavadoras " + conLava);
    }
}