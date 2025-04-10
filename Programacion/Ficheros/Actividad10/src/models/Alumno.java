package models;

public class Alumno {
    private String nombre;
    private String apellido;
    private double nota1;
    private double nota2;
    private double nota3;
    private double notaFinal;

    public Alumno() {
    }

    public Alumno(String nombre, String apellido, double nota1, double nota2, double nota3) {
        this.nombre = nombre;
        this.apellido = apellido;
        this.nota1 = nota1;
        this.nota2 = nota2;
        this.nota3 = nota3;
        calcularNotaFinal();
    }

    private void calcularNotaFinal(){
        this.notaFinal = (this.nota1 + this.nota2 + this.nota3) / 3;
    }

    public String getNombre() {
        return nombre;
    }

    public void setNombre(String nombre) {
        this.nombre = nombre;
    }

    public String getApellido() {
        return apellido;
    }

    public void setApellido(String apellido) {
        this.apellido = apellido;
    }

    public double getNota1() {
        return nota1;
    }

    public void setNota1(double nota1) {
        this.nota1 = nota1;
        calcularNotaFinal();
    }

    public double getNota3() {
        return nota3;
    }

    public void setNota3(double nota3) {
        this.nota3 = nota3;
        calcularNotaFinal();
    }

    public double getnotaFinal() {
        return notaFinal;
    }

    public void setnotaFinal(double notaFinal) {
        this.notaFinal = notaFinal;
    }

    public double getNota2() {
        return nota2;
    }

    public void setNota2(double nota2) {
        this.nota2 = nota2;
        calcularNotaFinal();
    }

    @Override
    public String toString() {
        return "Alumno{" +
                "nombre='" + nombre + '\'' +
                ", apellido='" + apellido + '\'' +
                ", nota1=" + nota1 +
                ", nota2=" + nota2 +
                ", nota3=" + nota3 +
                ", notaFinal=" + notaFinal +
                '}';
    }
}
