package Models;

import java.util.ArrayList;

public class Usuario {
    public String nombre;
    public String email;
    public ArrayList<Ticket> tickets = new ArrayList<>();

    public Usuario() {
    }

    public Usuario(String nombre, String email, ArrayList<Ticket> tickets) {
        this.nombre = nombre;
        this.email = email;
        this.tickets = tickets;
    }

    public Usuario(String nombre, String email) {
        this.nombre = nombre;
        this.email = email;
    }

    public String getNombre() {
        return nombre;
    }

    public void setNombre(String nombre) {
        this.nombre = nombre;
    }

    public ArrayList<Ticket> getTickets() {
        return tickets;
    }

    public void setTickets(ArrayList<Ticket> tickets) {
        this.tickets = tickets;
    }

    public String getEmail() {
        return email;
    }

    public void setEmail(String email) {
        this.email = email;
    }

    public void verDetallesUsuario(){
        System.out.println("Nombre: " + this.nombre);
        System.out.println("Email: " + this.email);
        if (tickets.isEmpty()) {
            System.out.println("No tiene tickets.");
        } else {
            for (Ticket ticket : tickets) {
                System.out.println("Evento: " + ticket.getEvento().getNombre() + " (ID: " + ticket.getIdentificador() + ")");
            }
        }
    }
}
