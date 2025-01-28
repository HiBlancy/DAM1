package Models;

import java.util.ArrayList;

public class Usuario {
    public String nombre;
    public String email;
    public ArrayList<Ticket> tickets = new ArrayList<>();

    //costructor vacio
    public Usuario() {
    }

    //costructor con parametros
    public Usuario(String nombre, String email, ArrayList<Ticket> tickets) {
        this.nombre = nombre;
        this.email = email;
        this.tickets = tickets;
    }

    //constructor con solo 2 parametros, ya que no necesario acceder a los tickets a la hora de crear un usuario
    public Usuario(String nombre, String email) {
        this.nombre = nombre;
        this.email = email;
    }

    //getters y setters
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

    //ver detalles del usuario
    public void mostrarDetalles(){
        System.out.println("Nombre: " + this.nombre);
        System.out.println("Correo: " + this.email);
        if (tickets.isEmpty()) {
            System.out.println("No tiene tickets");
        } else {
            for (Ticket ticket : tickets) {
                System.out.println("Evento: " + ticket.getEvento().getNombre() + " (ID: " + ticket.getIdentificador() + ")");
            }
        }
    }
}
