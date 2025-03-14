package models.vivienda.casa;

import models.vivienda.Vivienda;

public class Casa extends Vivienda {
    protected int numPisos;

    public Casa() {
    }

    public Casa(int identificador, double valorDeCompra, String direccion, int aream2, int numDeHab, int numDeBanios, int numPisos) {
        super(identificador, valorDeCompra, direccion, aream2, numDeHab, numDeBanios);
        this.numPisos = numPisos;
    }

    public int getNumPisos() {
        return numPisos;
    }

    public void setNumPisos(int numPisos) {
        this.numPisos = numPisos;
    }
}
