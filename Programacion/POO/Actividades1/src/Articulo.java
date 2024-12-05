public class Articulo {
    //Atributos
    private String nombre;
    private double precio;
    private double iva; //IVA es constante
    private int cuantosQuedan;

    //Constructores
    public Articulo() {}

    public Articulo (String nombre, double precio, double iva, int cuantosQuedan) {
        if (nombre.equals("") || precio < 0 || iva != 21 || cuantosQuedan <= 0)
        {
            System.out.println("Error al crear objeto. Valores incorrectos");
            this.nombre = "";
            this.precio = 0;
            this.iva = 21;
            this.cuantosQuedan = 0;
        }else{
            this.nombre = nombre;
            this.precio = precio;
            this.iva = iva;
            this.cuantosQuedan = cuantosQuedan;
        }
    }
    public String getNombre() {
        return this.nombre;
    }
    public void setNombre(String nombre) {
        if(nombre.equals(""))
        {
            this.nombre = nombre;
        }else{
            this.nombre = nombre;
        }
    }
    public double getPrecio() {
        return this.precio;
    }
    public void setPrecio(double precio) {
        if(precio <= 0){
            System.out.println("valor incorrecto");
            this.precio = 0;
        }else{
            this.precio = precio;
        }
    }
    public double getIva(){
        return this.iva;
    }
    public void setIva(int i){
        if(iva != 21)
        {
            System.out.println("valor incorrecto");
            this.iva = 21;
        }else{
            this.iva = iva;
        }
    }
    public int getCuantosQuedan() {
        return this.cuantosQuedan;
    }
    public void setCuantosQuedan(int cuantosQuedan) {
        if(cuantosQuedan <= 0)
        {
            System.out.println("valor incorrecto");
            this.cuantosQuedan = 0;
        }else{
            this.cuantosQuedan = cuantosQuedan;
        }
    }

    public void imprime() {
        System.out.println(
                "Nombre: " + nombre +
                " tiene precio de: " + precio +
                "€ quedan: " + cuantosQuedan +
                " PVP: " + getPVP());
    }

    public double getPVP(){
        return ((this.precio * this.iva) / 100) + this.precio;
    }

    public double getPvpDescuento(double descuento){
        double pvp = getPVP();
        double precioDescuento = (pvp * descuento) / 100;
        double pvpDescuento = pvp - precioDescuento;

        return pvpDescuento;
    }

    public boolean vender(int cantidad){
        if (cantidad > this.cuantosQuedan){
            return false;
        }else{
            this.cuantosQuedan -= cantidad;
            return true;
        }
    }

    public boolean almacenar (int canitad){
        //asumimos que lo maximo es 200
        if(cuantosQuedan + canitad > 200){
            return false;
        }else{
            cuantosQuedan += canitad;
            return true;
        }
    }
}


