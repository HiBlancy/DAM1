package models;

public class Inmuebles {
    protected int identificador;
    protected double aream2;
    protected String direccion;
    protected double valorDeCompra;

    public Inmuebles() {
    }

    public Inmuebles(int identificador, double valorDeCompra, String direccion, int aream2) {
        this.identificador = identificador;
        this.valorDeCompra = valorDeCompra;
        this.direccion = direccion;
        this.aream2 = aream2;
    }

    public int getIdentificador() {
        return identificador;
    }

    public void setIdentificador(int identificador) {
        this.identificador = identificador;
    }

    public double getAream2() {
        return aream2;
    }

    public void setAream2(double aream2) {
        this.aream2 = aream2;
    }

    public String getDireccion() {
        return direccion;
    }

    public void setDireccion(String direccion) {
        this.direccion = direccion;
    }

    public double getValorDeCompra() {
        return valorDeCompra;
    }

    public void setValorDeCompra(double valorDeCompra) {
        this.valorDeCompra = valorDeCompra;
    }
}
