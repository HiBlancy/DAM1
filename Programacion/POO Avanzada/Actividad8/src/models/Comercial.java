package models;

public class Comercial extends Empleados{
    private double comision;

    @Override
    public boolean Plus() {
        if(this.edad < 30 && this.comision < 200){
            this.salario += PLUS;
            return true;
        }
        return false;
    }

    public Comercial() {
    }

    public Comercial(String nombre, int edad, double salario, double comision) {
        super(nombre, edad, salario);
        this.comision = comision;
    }

    public double getComision() {
        return comision;
    }

    public void setComision(double comision) {
        this.comision = comision;
    }

    @Override
    public String toString() {
        return "Comercial{" +
                "comision=" + comision +
                ", nombre='" + nombre + '\'' +
                ", edad=" + edad +
                ", salario=" + salario +
                '}';
    }
}
