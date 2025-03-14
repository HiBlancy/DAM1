package models.vivienda.casa.rurales;

import models.vivienda.casa.Casa;

public class Rurales extends Casa {
    private double distancia;
    private double altitudNivMar;

    private static final double M2_DEFECTO = 1500;

    public Rurales() {
    }

    public Rurales(int identificador, double valorDeCompra, String direccion, int aream2, int numDeHab, int numDeBanios, int numPisos, double distancia, double altitudNivMar) {
        super(identificador, valorDeCompra, direccion, (aream2 * M2_DEFECTO), numDeHab, numDeBanios, numPisos);
        this.distancia = distancia;
        this.altitudNivMar = altitudNivMar;
    }

    public double getDistancia() {
        return distancia;
    }

    public void setDistancia(double distancia) {
        this.distancia = distancia;
    }

    public double getAltitudNivMar() {
        return altitudNivMar;
    }

    public void setAltitudNivMar(double altitudNivMar) {
        this.altitudNivMar = altitudNivMar;
    }
}
