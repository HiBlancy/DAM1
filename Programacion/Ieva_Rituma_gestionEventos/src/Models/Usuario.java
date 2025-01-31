package Models;

import java.util.ArrayList;

public class Usuario {
    private String nombre;
    private String email;
    private ArrayList<Ticket> tickets;

    //costructores
    public Usuario() {
        this.tickets = new ArrayList<>(); // Initialize tickets
    }

    // Constructor con nombre, correo y lista de tickets
    public Usuario(String nombre, String email, ArrayList<Ticket> tickets) {
        this.nombre = nombre;
        this.email = email;
        this.tickets = tickets != null ? tickets : new ArrayList<>(); // Evita null en caso de que la lista no sea proporcionada
    }

    public Usuario(String nombre, String email) {
        this.nombre = nombre;
        this.email = email;
        this.tickets = new ArrayList<>(); // Initialize tickets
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
        if (this.tickets.isEmpty()) {
            System.out.println("No tiene tickets");
        } else {
            System.out.println("Si tiene tickets");
        }
    }

    //Añadir tiket si el usuario compra una
    public void agregarTicket(Ticket ticket) {
        if (tickets == null) {
            tickets = new ArrayList<>();
        }
        tickets.add(ticket);
    }
}
