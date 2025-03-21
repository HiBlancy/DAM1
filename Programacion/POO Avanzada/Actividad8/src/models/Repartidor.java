package models;

public class Repartidor extends Empleados{
    private String zona;

    @Override
    public boolean Plus() {
        if(this.zona.equals("zona 3") && this.edad < 25){
            this.salario += PLUS;
            return true;
        }
        return false;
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

    @Override
    public String toString() {
        return "Repartidor{" +
                "zona='" + zona + '\'' +
                ", nombre='" + nombre + '\'' +
                ", edad=" + edad +
                ", salario=" + salario +
                '}';
    }
}
