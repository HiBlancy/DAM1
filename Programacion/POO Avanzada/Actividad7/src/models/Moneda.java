package models;

import java.util.Random;

public class Moneda extends Sorteo{

    public Moneda(){
        this.posiblidades = 2;
    }

    @Override
    public void lanzar() {
        Random r = new Random();
        int numAl = (int)(Math.random()*posiblidades);
        if (numAl == 0){
            System.out.println("Ha salido cara");
        }else{
            System.out.println("Ha salido cruz");
        }
    }
}
