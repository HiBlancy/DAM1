package models.vivienda.casa.urbanos.cerrado;

import models.vivienda.casa.urbanos.Urbanos;

public class Cerrado extends Urbanos{
    private double administracion;
    private boolean areasComunes;

    private static final int M2_DEFECTO = 2500;

    public Cerrado() {
    }

    public Cerrado(int identificador, double valorDeCompra, String direccion, int aream2, int numDeHab, int numDeBanios, int numPisos, double administracion, boolean areasComunes) {
        super(identificador, valorDeCompra, direccion, M2_DEFECTO, numDeHab, numDeBanios, numPisos);
        this.administracion = administracion;
        this.areasComunes = areasComunes;
    }

    public double getAdministracion() {
        return administracion;
    }

    public void setAdministracion(double administracion) {
        this.administracion = administracion;
    }

    public boolean isAreasComunes() {
        return areasComunes;
    }

    public void setAreasComunes(boolean areasComunes) {
        this.areasComunes = areasComunes;
    }
}
