package models.vivienda;

import models.Inmuebles;

public class Vivienda extends Inmuebles {
    protected int numDeHab;
    protected int numDeBanios;

    public Vivienda() {
    }

    public Vivienda(int identificador, double valorDeCompra, String direccion, double aream2, int numDeHab, int numDeBanios) {
        super(identificador, valorDeCompra, direccion, aream2);
        this.numDeHab = numDeHab;
        this.numDeBanios = numDeBanios;
    }

    public int getNumDeHab() {
        return numDeHab;
    }

    public void setNumDeHab(int numDeHab) {
        this.numDeHab = numDeHab;
    }

    public int getNumDeBanios() {
        return numDeBanios;
    }

    public void setNumDeBanios(int numDeBanios) {
        this.numDeBanios = numDeBanios;
    }
}
