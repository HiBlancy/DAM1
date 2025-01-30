package Models;

import java.util.Arrays;

public class Evento {
    private String nombre;
    private String direccion;
    private boolean[][] asientosDisponibles;

    //constructor vacio
    public Evento() {
    }

    //constructor con parametros
    // tiene int de filas y columnas que representa el los asientos, es bool para que se pueda ver si es ocupado o libre
    // y int para la posicion del asiento
    public Evento(String nombre, String direccion, int filas, int columnas) {
        this.nombre = nombre;
        this.direccion = direccion;
        this.asientosDisponibles = new boolean[filas][columnas];
    }

    //getters y setters
    public String getNombre() {
        return nombre;
    }

    public void setNombre(String nombre) {
        this.nombre = nombre;
    }

    public void setAsientosDisponibles(int filas, int columnas) {
        this.asientosDisponibles = new boolean[filas][columnas];
    }

    public boolean[][] getAsientosDisponibles() {
        return asientosDisponibles;
    }

    public String getDireccion() {
        return direccion;
    }

    public void setDireccion(String direccion) {
        this.direccion = direccion;
    }

    //metodos

    // mostrar los asientos
    public void mostrarAsientos() {
        for (int i = 0; i < asientosDisponibles.length; i++) {
            for (int j = 0; j < asientosDisponibles[0].length; j++) {
                System.out.print(asientosDisponibles[i][j] ? "X " : "O "); // X = ocupado, O = libre
            }
            System.out.println();
        }
    }

    // reservar el asiento seleccionado
    public void reservarAsiento(int fila, int columna) {
        if (fila >= 0 && fila < asientosDisponibles.length && columna >= 0 && columna < asientosDisponibles[0].length) {
            asientosDisponibles[fila][columna] = true; // y marca el asiento como ocupado
        }
    }

    // comprueba si el asiento seleccionado esta libre o ocupado
    public boolean comprobarDisponibilidad(int fila, int columna) {
        if (fila >= 0 && fila < asientosDisponibles.length && columna >= 0 && columna < asientosDisponibles[0].length) {
            return !asientosDisponibles[fila][columna]; // true -> si el asiento esta libre
        }
        return false; // si la posicion esta ocupada
    }

    public int contarOcupados() {
        int ocupados = 0;
        for (boolean[] fila : asientosDisponibles) { //asientos ocupados
            for (boolean asiento : fila) {
                if (asiento) ocupados++;
            }
        }
        return ocupados;
    }

    @Override
    public String toString() {
        return "Evento{" +
                "Nombre: " + nombre + ' ' +
                ", Direccion= " + direccion + ' ' +
                ", Asientos ocupados=" + contarOcupados() +
                '}';
    }
}