package models.vivienda.casa.urbanos;

import models.vivienda.casa.Casa;

public class Urbanos extends Casa {
    public Urbanos() {
    }

    public Urbanos(int identificador, double valorDeCompra, String direccion, int aream2, int numDeHab, int numDeBanios, int numPisos) {
        super(identificador, valorDeCompra, direccion, aream2, numDeHab, numDeBanios, numPisos);
    }
}
