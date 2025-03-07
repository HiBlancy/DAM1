import models.Agenda;
import models.Contacto;

import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        Agenda agendaContactos = new Agenda();

        int op = 0;

        do{
            op = menu();

            switch (op){
                case 1:
                    aniadirContacto(agendaContactos);
                    break;
                case 2:
                    agendaContactos.listarContactos();
                    break;
                case 3:
                    buscaContacto(agendaContactos);
                    break;
                case 4:
                    eliminarContacto(agendaContactos);
                    break;
                case 5:
                    int huecos = agendaContactos.huecosLibres();
                    System.out.printf("Quedan " + huecos + " huecos libres ");
                    break;
                case 6:
                    System.out.printf("Adios");
                    break;
                default:
                    System.out.printf("Opcion incorrecta");
                    break;
            }

        }while(op != 8);
    }

    private static int menu(){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime que quieres realizar");
        System.out.println("1. Anadir contacto");
        System.out.println("2. Listar contacto");
        System.out.println("3. Buscar contactos");
        System.out.println("4. Elimianr contacto");
        System.out.println("5. Mostrar huecos libres");
        System.out.println("6. Salir");
        int op = sc.nextInt();
        sc.nextLine();
        return op;
    }

    public static void aniadirContacto(Agenda agenda){
        Scanner sc = new Scanner(System.in);
        Contacto c = new Contacto();

        System.out.println("Dime el nombre del contecto");
        c.setNombre(sc.nextLine());
        System.out.println("Dime el telefono del contecto");
        c.setTelefono(sc.nextInt());
        sc.nextLine();

        agenda.agregarContacto(c);
    }

    public static void buscaContacto(Agenda agenda){
        Scanner sc = new Scanner(System.in);
        System.out.printf("Dime el nombre que quieres buscar");
        String nombre = sc.nextLine();

        agenda.buscarContacto(nombre);
    }

    public static void eliminarContacto(Agenda ageda){
        Scanner sc = new Scanner(System.in);
        Contacto c = new Contacto();
        System.out.printf("Dime el nombre del contacto que queires eliminar");
        c.setNombre(sc.nextLine());
        System.out.printf("Dime el telefono del contacto que queires eliminar");
        c.setTelefono(sc.nextInt());
        sc.nextLine();

        ageda.exiteContacto(c);
    }
}