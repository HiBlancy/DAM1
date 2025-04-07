package models;

public class ContadorPalabra {
    String valorPalabra;
    int cantidad;

    public ContadorPalabra() {
    }

    public ContadorPalabra(String valorPalabra, int cantidad) {
        this.valorPalabra = valorPalabra;
        this.cantidad = cantidad;
    }

    public String getValorPalabra() {
        return valorPalabra;
    }

    public void setValorPalabra(String valorPalabra) {
        this.valorPalabra = valorPalabra;
    }

    public int getCantidad() {
        return cantidad;
    }

    public void setCantidad(int cantidad) {
        this.cantidad = cantidad;
    }

    @Override
    public String toString() {
        return "ContadorPalabra{" +
                "valorPalabra='" + valorPalabra + '\'' +
                ", cantidad=" + cantidad +
                '}';
    }

    public void aumentar(){
        this.cantidad++;
    }
}
