import Models.Evento;
import Models.Ticket;
import Models.Usuario;

import javax.crypto.AEADBadTagException;
import java.util.ArrayList;
import java.util.Scanner;

public class Main {

    public static void main(String[] args) {

        //las arraysLists de usuarios y eventos
        ArrayList<Usuario> usuarios = new ArrayList<>();
        ArrayList<Evento> eventos = new ArrayList<>();

        //switch de opciones para acceder a las diferentes opciones a hacer
        int op;
        do{
            op = menu();

            switch (op)
            {
                case 1:
                    anadirUsuario(usuarios);
                    break;
                case 2:
                    anadirEvento(eventos);
                    break;
                case 3:
                    venderTicket(usuarios, eventos);
                    break;
                case 4:
                    verDetallesUsuario(usuarios);
                    break;
                case 5:
                    verDetallesEvento(eventos);
                    break;
                case 6:
                    verPersonasSinEvento(usuarios);
                    break;
                case 7:
                    System.out.println("Hasta luego");
                    break;
                default:
                    System.out.println("Opcion incorrecta");
                    break;
            }

        }while(op != 7);

    }

    //crear el menu y devolver la opcion seleccionada
    public static int menu(){
        Scanner sc = new Scanner(System.in);
        System.out.println("------MENU------");
        System.out.println("1. Añadir usuario");
        System.out.println("2. Añadir evento");
        System.out.println("3. Vender ticket");
        System.out.println("4. Ver detalles de un usuario");
        System.out.println("5. Ver detalles de un evento");
        System.out.println("6. Ver personas que no van a ningún evento");
        System.out.println("7. Salir");
        int op = sc.nextInt();
        sc.nextLine(); //limpiar el buffer

        return op;
    }

    //anade un nuevo usuario, pide su nombre y correo, no es necesario saber sus tickets ahora
    public static void anadirUsuario(ArrayList<Usuario> usuarios){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el nombre el usuario");
        String nombre = sc.nextLine();
        System.out.println("Dime el correo del usuario");
        String correo = sc.nextLine();

        usuarios.add(new Usuario(nombre, correo));
    }

    //anadir evento, con el nombre, direccion y las columnas y filas que tendra el evento, estas estan almacenadas
    // en una array bidimensional, se crea a base de lo que se indica en las filas y columnas
    public static void anadirEvento(ArrayList<Evento> eventos){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el nombre del evento");
        String nombre = sc.nextLine();
        System.out.println("Dime la direccion del evento");
        String direccion = sc.nextLine();
        System.out.print("Dime el numero de filas que hay en el evento");
        int filas = sc.nextInt();
        System.out.print("Dime el numero de columnas que hay en el evento");
        int columnas = sc.nextInt();

        eventos.add(new Evento(nombre, direccion, filas, columnas));
    }

    // necesita saber quien quiere ticket y de que evento, por lo que recibe por parametro
    // a ambas arrayLists
    public static void venderTicket(ArrayList<Usuario> usuarios, ArrayList<Evento> eventos){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el correo del usuario");
        String correo = sc.nextLine();
        System.out.println("Dime el nombre del evento");
        String nombreEvento = sc.nextLine();

        Usuario usuario = null;
        Evento evento = null;

        // bucle for each para encontrar el usuario dado el correo
        for (Usuario u : usuarios) {
            if (u.getEmail().equals(correo)) {
                usuario = u;
                break;
            }
        }

        // bucle for each para encontrar el evento dado su nombre
        for (Evento e : eventos) {
            if (e.getNombre().equals(nombreEvento)) {
                evento = e;
                break;
            }
        }

        //Comporobar si el usuario o el evento mencionado es o no nulo
        if(usuario == null && evento == null){
            System.out.println("o existe tal usuario o evento");
            return;
        }

        //muestra los asientos libres en froma de cuadricula, llama a la funcion que se encuentra
        //en la clase evento
        System.out.println("Asientos disponibles (O = libre, X = ocupado)");
        evento.mostrarAsientos();

        System.out.println("Dime en que fila quieres reservar");
        int fila = sc.nextInt();
        sc.nextLine();
        System.out.println("Dime en que columna quieres reservar");
        int columna = sc.nextInt();
        sc.nextLine();

        //utilizo el -1 para que la primera posicion en vez de ser 0, sea 1
        if(evento.comprobarDisponibilidad(fila - 1, columna - 1))
        {
            evento.reservarAsiento(fila - 1,columna - 1);
            Ticket ticket = new Ticket(evento);
            usuario.agregarTicket(ticket);
            System.out.println("Ticket vendido correctamente. ID: " + ticket.getIdentificador());
        }else {
            System.out.println("Error, asiento ocupado");
        }
    }

    public static void verDetallesUsuario(ArrayList<Usuario> usuarios) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el correo del usuario");
        String email = sc.nextLine();

        // Bucle for each, recorre toda la array list y muestra los detalles de cada usuario
        for (Usuario u : usuarios) {
            if (u.getEmail() != null && u.getEmail().equals(email)) {
                u.mostrarDetalles(); // Llama al metodo de la clase de usuario
                return;
            }
        }
        System.out.println("No existe ese usuario");
    }

    public static void verDetallesEvento(ArrayList<Evento> eventos){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el nombre del evento");
        String nombre = sc.nextLine();

        // bucle for each, recorre toda la array list y muestra los detalles de cada evento
        for (Evento e : eventos) {
            if (e.getNombre().equals(nombre)) {
                System.out.println(e); // llama al to string para sacar la info en pantalla
                e.mostrarAsientos(); //muestra la cuadricula de los asientos libres y ocupados
                return;
            }
        }
        System.out.println("No existe ese evento");
    }

    public static void verPersonasSinEvento(ArrayList<Usuario> usuarios){
        System.out.println("Personas que no tienen ticket");
        // for each, recorre todos los usuarios y mira si tienen o no ticket
        for (Usuario u : usuarios) {
            if (u.getTickets().isEmpty()) {
                System.out.println("Nombre: " + u.getNombre() + ", Email: " + u.getEmail());
            }
        }
    }
}