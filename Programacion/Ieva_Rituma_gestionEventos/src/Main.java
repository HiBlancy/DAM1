import Models.Evento;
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
                    venderTicket();
                    break;
                case 4:
                    verDetallesUsuario();
                    break;
                case 5:
                    verDetallesEvento();
                    break;
                case 6:
                    verPersonasSinEvento();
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
        System.out.println("1. Añadir usuario");
        System.out.println("2. Añadir evento");
        System.out.println("3. Vender ticket");
        System.out.println("4. Ver detalles de un usuario");
        System.out.println("5. Ver detalles de un evento");
        System.out.println("6. Ver personas que no van a ningún evento");
        System.out.println("7. Salir");
        int op = sc.nextInt();
        sc.nextLine();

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

    //anadir evento, con el nombre, direccion y una array de posiciciones para saber cuanto ocupa
    public static void anadirEvento(ArrayList<Evento> eventos){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el nombre del evento");
        String nombre = sc.nextLine();
        System.out.println("Dime la direccion del evento");
        String direccion = sc.nextLine();
        System.out.println("Dime la cantidad de asientos del evento");
        int asientos = sc.nextInt();
        sc.nextLine();


    }

    public static void venderTicket(){

    }

    public static void verDetallesUsuario () {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el correo del usuario");
        String email = sc.nextLine();

    }

    public static void verDetallesEvento(){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el nombre del evento");
        String nombre = sc.nextLine();
    }

    public static void verPersonasSinEvento(){

    }
}