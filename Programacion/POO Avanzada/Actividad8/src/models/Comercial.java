package models;

public class Comercial extends Empleados{
    private double comision;

    @Override
    public double Plus() {
        if(this.edad < 30 && this.comision < 200){
            return salario + PLUS;
        }
        return salario;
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
}
