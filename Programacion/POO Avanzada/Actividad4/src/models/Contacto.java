package models;

public class Contacto {
    private int identificador;
    private String nombre;
    private int telefono;

    private static int contadorContactos;

    public Contacto() {
        contadorContactos++;
        this.identificador = contadorContactos;
    }

    public Contacto(String nombre, int telefono) {
        contadorContactos++;
        this.identificador = contadorContactos;
        this.nombre = nombre;
        this.telefono = telefono;
    }

    public int getIdentificador() {
        return identificador;
    }

    public String getNombre() {
        return nombre;
    }

    public void setNombre(String nombre) {
        this.nombre = nombre;
    }

    public int getTelefono() {
        return telefono;
    }

    public void setTelefono(int telefono) {
        this.telefono = telefono;
    }

    @Override
    public String toString() {
        return "Contactos{" +
                "identificador=" + identificador +
                ", nombre='" + nombre + '\'' +
                ", telefono=" + telefono +
                '}';
    }
}
