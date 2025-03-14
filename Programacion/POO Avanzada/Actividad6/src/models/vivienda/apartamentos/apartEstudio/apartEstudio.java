package models.vivienda.apartamentos.apartEstudio;

import models.vivienda.apartamentos.Apartamento;

public class apartEstudio extends Apartamento {
    private static final int NUM_HABI = 1;
    private static final double M2_DEFECTO = 1500;

    public apartEstudio() {
    }

    public apartEstudio(int identificador, double valorDeCompra, String direccion, double aream2, int numDeHab, int numDeBanios, double administracion, int numHabitaciones) {
        super(identificador, valorDeCompra, direccion, (aream2 * M2_DEFECTO), NUM_HABI, numDeBanios, administracion);
    }
}
