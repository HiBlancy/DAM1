package Models;

public class Evento {
    public String nombre;
    public String direccion;
    public boolean asientosDisponibles;

    public Evento() {
    }

    public Evento(String nombre, boolean asientosDisponibles, String direccion) {
        this.nombre = nombre;
        this.asientosDisponibles = asientosDisponibles;
        this.direccion = direccion;
    }

    public String getNombre() {
        return nombre;
    }

    public void setNombre(String nombre) {
        this.nombre = nombre;
    }

    public boolean isAsientosDisponibles() {
        return asientosDisponibles;
    }

    public void setAsientosDisponibles(boolean asientosDisponibles) {
        this.asientosDisponibles = asientosDisponibles;
    }

    public String getDireccion() {
        return direccion;
    }

    public void setDireccion(String direccion) {
        this.direccion = direccion;
    }
}
