package models.locales;

import models.Inmuebles;

public class Locales extends Inmuebles {
    protected String localizacion;

    public Locales() {
    }

    public Locales(int identificador, double valorDeCompra, String direccion, double aream2, String localizacion) {
        super(identificador, valorDeCompra, direccion, aream2);
        this.localizacion = localizacion;
    }

    public String getLocalizacion() {
        return localizacion;
    }

    public void setLocalizacion(String localizacion) {
        this.localizacion = localizacion;
    }
}
