package models.locales.oficinas;

import models.locales.Locales;

public class Oficinas extends Locales {
    private boolean esDeGobierno;

    private static final int M2_DEFECTO = 3000;

    public Oficinas() {
    }

    public Oficinas(int identificador, double valorDeCompra, String direccion, int aream2, String localizacion, boolean esDeGobierno) {
        super(identificador, valorDeCompra, direccion, M2_DEFECTO, localizacion);
        this.esDeGobierno = esDeGobierno;
    }

    public boolean isEsDeGobierno() {
        return esDeGobierno;
    }

    public void setEsDeGobierno(boolean esDeGobierno) {
        this.esDeGobierno = esDeGobierno;
    }
}
