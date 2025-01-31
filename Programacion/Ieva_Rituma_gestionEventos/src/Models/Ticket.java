package Models;

import java.util.ArrayList;

public class Ticket {
    private int identificador;
    private Evento evento;
    private static ArrayList<Integer> identificadoresUsados  = new ArrayList<>();


    //construcotres
    public Ticket() {
        this.identificador = generarIdentificador();
    }

    //constructor con parametros
    public Ticket(Evento evento) {
        this.evento = evento;
        this.identificador = generarIdentificador(); // Generar un identificador único
    }

    public Ticket(Evento evento, int identificador) {
        this.evento = evento;
        this.identificador = identificador;
    }

    //getters y setters
    public int getIdentificador() {
        return identificador;
    }

    public void setIdentificador(int identificador) {
        this.identificador = identificador;
    }

    public Evento getEvento() {
        return evento;
    }

    public void setEvento(Evento evento) {
        this.evento = evento;
    }

    //metodos
    //genera un identificador random
    private int generarIdentificador() {
        int nuevoId;
        do {
            nuevoId = (int) (Math.random() * 100000); // Generar un número aleatorio entre 0 y 99999
        } while (identificadoresUsados .contains(nuevoId)); // Repetir si ya existe en la lista

        identificadoresUsados .add(nuevoId); // Agregar el nuevo identificador a la lista
        return nuevoId;
    }
}
