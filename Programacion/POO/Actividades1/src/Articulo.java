public class Articulo {
    //Atributos
    private String nombre;
    private double precio;
    private final int iva = 21; //IVA es constante
    private int cuantosQuedan;

    //Constructores
    public Articulo() {}

    public Articulo (String nombre, double precio, int cuantosQuedan) {
        this.nombre = nombre;
        this.precio = precio;
        this.cuantosQuedan = cuantosQuedan;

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
    public int getCuantosQuedan() {
        return cuantosQuedan;
    }
    public void setCuantosQuedan(int cuantosQuedan) {
        this.cuantosQuedan = cuantosQuedan;
    }

    public void imprime() {
        System.out.println("Nombre: " + nombre + " tiene precio de: " + precio + "€ quedan: " + cuantosQuedan);
    }

    public double getPVP(){
         return precio * (1 + iva / 100.0);
    }
}


