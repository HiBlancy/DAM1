package models.vivienda.apartamentos;

import models.vivienda.Vivienda;

public class Apartamento extends Vivienda {
    protected double administracion;

    public Apartamento() {
    }

    public Apartamento(int identificador, double valorDeCompra, String direccion, double aream2, int numDeHab, int numDeBanios, double administracion) {
        super(identificador, valorDeCompra, direccion, aream2, numDeHab, numDeBanios);
        this.administracion = administracion;
    }

    public double getAdministracion() {
        return administracion;
    }

    public void setAdministracion(double administracion) {
        this.administracion = administracion;
    }
}