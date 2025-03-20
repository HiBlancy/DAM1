package models;

import java.util.Random;

public class Dado extends Sorteo{

    public Dado(){
        this.posiblidades = 7;
    }

    @Override
    public void lanzar() {
        Random r = new Random();
        int numAl = (int)(Math.random()*posiblidades);
        System.out.println("Ha salido el " + numAl);
    }
}
