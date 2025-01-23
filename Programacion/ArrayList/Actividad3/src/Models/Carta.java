package Models;

public class Carta {
    public int numero;
    public String palo;
    public String nombre;

    public Carta() {
    }

    public Carta(int numero, String nombre, String palo) {
        this.numero = numero;
        this.nombre = nombre;
        this.palo = palo;
    }

    public int getNumero() {
        return numero;
    }

    public void setNumero(int numero) {
        this.numero = numero;
    }

    public String getNombre() {
        return nombre;
    }

    public void setNombre(String nombre) {
        this.nombre = nombre;
    }

    public String getPalo() {
        return palo;
    }

    public void setPalo(String palo) {
        this.palo = palo;
    }
}
