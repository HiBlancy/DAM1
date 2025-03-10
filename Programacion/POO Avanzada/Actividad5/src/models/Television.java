package models;

public class Television extends Electrodomestico{
    private double resolucion;
    private boolean sintonizadorTDT;

    private static double CARGA_DEFECTO = 20;
    private static boolean SINTONIZADORTDT_DEFECTO = false;

    public Television(int precioBase, double peso, char consumoEnergetico, String color, double resolucion, boolean sintonizadorTDT) {
        super(precioBase, peso, consumoEnergetico, color);
        this.resolucion = CARGA_DEFECTO;
        this.sintonizadorTDT = SINTONIZADORTDT_DEFECTO;
    }

    public Television() {
    }

    public Television(String color, double precioBase, double resolucion, boolean sintonizadorTDT) {
        super(color, precioBase);
        this.resolucion = resolucion;
        this.sintonizadorTDT = sintonizadorTDT;
    }

    public double getResolucion() {
        return resolucion;
    }

    public void setResolucion(double resolucion) {
        this.resolucion = resolucion;
    }

    public boolean isSintonizadorTDT() {
        return sintonizadorTDT;
    }

    public void setSintonizadorTDT(boolean sintonizadorTDT) {
        this.sintonizadorTDT = sintonizadorTDT;
    }
}
