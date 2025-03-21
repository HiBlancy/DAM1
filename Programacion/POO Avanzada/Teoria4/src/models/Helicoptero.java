package models;

import interfaces.VehiculoAereo;

public class Helicoptero implements VehiculoAereo {
    @Override
    public void despegar() {
        System.out.println("Helicoptero despegado");
    }

    @Override
    public void aterrizar() {
        System.out.println("Helicoptero aterrizado");
    }
}
