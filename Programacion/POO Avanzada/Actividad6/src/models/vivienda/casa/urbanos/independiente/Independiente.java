package models.vivienda.casa.urbanos.independiente;

import models.vivienda.casa.urbanos.Urbanos;

public class Independiente extends Urbanos {

    private static final int M2_DEFECTO = 3000;

    public Independiente() {
    }

    public Independiente(int identificador, double valorDeCompra, String direccion, int aream2, int numDeHab, int numDeBanios, int numPisos) {
        super(identificador, valorDeCompra, direccion, aream2, numDeHab, numDeBanios, numPisos);
    }
}
