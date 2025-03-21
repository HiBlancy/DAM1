package models;

import interfaces.PuedeCantar;

public class Gallo implements PuedeCantar {
    @Override
    public void cantar() {
        System.out.println("ki ki ri ki");
    }
}
