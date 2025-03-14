package models.locales.comerciales;

import models.locales.Locales;

public class Comerciales extends Locales {
    private String centroComercial;

    private static final int M2_DEFECTO = 3500;

    public Comerciales() {
    }

    public Comerciales(int identificador, double valorDeCompra, String direccion, int aream2, String localizacion, String centroComercial) {
        super(identificador, valorDeCompra, direccion, M2_DEFECTO, localizacion);
        this.centroComercial = centroComercial;
    }

    public String getCentroComercial() {
        return centroComercial;
    }

    public void setCentroComercial(String centroComercial) {
        this.centroComercial = centroComercial;
    }
}
