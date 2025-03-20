package models;

public class Repartidor extends Empleados{
    private String zona;

    @Override
    public double Plus() {
        if(this.zona == "Zona 3" && this.edad > 25){
            return salario + PLUS;
        }
        return salario;
    }

    public Repartidor() {
    }

    public Repartidor(String nombre, int edad, double salario, String zona) {
        super(nombre, edad, salario);
        this.zona = zona;
    }

    public String getZona() {
        return zona;
    }

    public void setZona(String zona) {
        this.zona = zona;
    }
}
