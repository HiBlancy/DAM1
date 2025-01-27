package Models;

public class Ticket {
    public int identificador;
    public Evento evento;


    public Ticket() {
    }

    public Ticket(Evento evento, int identificador) {
        this.evento = evento;
        this.identificador = identificador;
    }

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
}
