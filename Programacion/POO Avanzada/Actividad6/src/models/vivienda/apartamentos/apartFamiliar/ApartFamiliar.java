package models.vivienda.apartamentos.apartFamiliar;

import models.vivienda.apartamentos.Apartamento;

public class ApartFamiliar extends Apartamento {
    private static final double M2_DEFECTO = 2000;
    public ApartFamiliar() {
    }

    public ApartFamiliar(int identificador, double valorDeCompra, String direccion, double aream2, int numDeHab, int numDeBanios, double administracion) {
        super(identificador, valorDeCompra, direccion, (aream2 * M2_DEFECTO), numDeHab, numDeBanios, administracion);
    }
}
