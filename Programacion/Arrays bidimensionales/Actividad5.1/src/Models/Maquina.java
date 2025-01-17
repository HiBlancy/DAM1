package Models;

public class Maquina {
    private String nombre;
    private double precio;
    private int cantidad;

    public Maquina(){

    }

    public Maquina(String nombre, double precio, int cantidad) {
        this.nombre = nombre;
        this.cantidad = cantidad;
        this.precio = precio;
    }

    public String getNombre() {
        return nombre;
    }

    public void setNombre(String nombre) {
        this.nombre = nombre;
    }

    public double getPrecio() {
        return precio;
    }

    public void setPrecio(double precio) {
        this.precio = precio;
    }

    public int getCantidad() {
        return cantidad;
    }

    public void setCantidad(int cantidad) {
        this.cantidad = cantidad;
    }

    public void vender(int cantidad){
        this.cantidad -= cantidad;
    }

    public void rellenar(int cantidad){
        this.cantidad += cantidad;
    }

    public void mostrarDato(String codigo){
        System.out.printf("Nombre " + this.nombre);
        System.out.printf("Precio " + this.precio);
        System.out.printf("Codigo" + codigo);
        System.out.printf("-----------------");
    }
}
