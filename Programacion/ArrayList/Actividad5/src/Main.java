import Models.Contacto;

import javax.swing.text.html.StyleSheet;
import java.util.ArrayList;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {

        ArrayList<Contacto> contacto = new ArrayList<>();

        int op;
        do {
            op = menu();

            switch (op){
                case 1:
                    agregarContacto(contacto);
                    break;
                case 2:
                    modificarContacto(contacto);
                    break;
                case 3:
                    eliminarContacto(contacto);
                    break;
                case 4:
                    consultarContacto(contacto);
                    break;
                case 5:
                    listarTodosContacto(contacto);
                    break;
                case 6:
                    ordenarContactosPorNombre(contacto);
                    break;
                case 7:
                    System.out.println("Hasta luego");
                    break;
                default:
                    System.out.println("Opcion incorrecta");
                    break;
            }
        }while (op != 7);
    }

    public static int menu(){
        Scanner sc = new Scanner(System.in);
        System.out.println("1. Agregar Contacto");
        System.out.println("2. Modificar Contacto");
        System.out.println("3. Eliminar Contacto");
        System.out.println("4. Consultar un Contacto");
        System.out.println("5. Listar todos los contactos");
        System.out.println("6. Ordenar Contactos por Nombre");
        System.out.println("7. Salir");
        int op = sc.nextInt();
        sc.nextLine();

        return op;
    }

    public static void agregarContacto(ArrayList<Contacto> contacto){
        Scanner sc = new Scanner(System.in);

        //dar valor a sus atributos
        System.out.println("Dime el nombre");
        String nombre = sc.nextLine();
        System.out.println("Dime los apellidos");
        String apellido = sc.nextLine();
        System.out.println("Dime el telefono");
        int telefono = sc.nextInt();
        sc.nextLine();

        //se crea el construcotr y se le pasa todos los valores
        Contacto nuevoContacto = new Contacto(nombre, apellido, telefono);
        contacto.add(nuevoContacto);
    }

    public static int busarContacto(ArrayList<Contacto> contactos){
        for (int i = 0; i < contactos.size(); i++){
            if (contactos.get(i).getNombre().equals(nombre)){
                //si coincide el nombre con uno de la lista, devuelve su posicion
                return i;
            }
        }
        //no existe el contacto. -1 indice no valido de un arraylist
        return -1;
    }

    public static void modificarContacto(ArrayList<Contacto> contactos){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el nombre del contacto que quieres modificar");
        String nombre = sc.nextLine();

        for (Contacto contacto: contactos){
            if(contacto.getNombre().equals(nombre)){
                System.out.println(contacto);
                System.out.println("Selecciona lo que quieres cambiar");
                System.out.println("1. Cambiar el nombre");
                System.out.println("2. Cambiar el apellido");
                System.out.println("3. Cambiar el telefono");
                int op = sc.nextInt();
                sc.nextLine();

                switch (op){
                    case 1:
                        System.out.println("Dime el nuevo nombre");
                        contacto.setNombre(sc.nextLine());
                        break;
                    case 2:
                        System.out.println("Dime el nuevo apellido");
                        contacto.setApellidos(sc.nextLine());
                        break;
                    case 3:
                        System.out.println("Dime el nuevo telefono");
                        contacto.setTelefono(sc.nextInt());
                        sc.nextLine();
                        break;
                    default:
                        System.out.println("Opcion incorrecta");
                        break;
                }
                System.out.println("Contacto modificado");
            }

        }
        System.out.println("No hay contacto con ese nombre");
    }

    public static void eliminarContacto(ArrayList<Contacto> contactos){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el nombre del contacto que quieres eliminar");
        String nombre = sc.nextLine();

        for (int i = 0; i < contactos.size(); i++) {
            if (contactos.get(i).getNombre().equals(nombre)) {
                contactos.remove(i);
                System.out.println("Contacto eliminado");
                return;
            }
        }

        System.out.println("No hay contacto con ese nombre");
    }

    public static void consultarContacto(ArrayList<Contacto> contactos){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el nombre del usuario");
        String nombre = sc.nextLine();

        for(Contacto contacto: contactos){
            if(contacto.equals(nombre)){
                System.out.println(contacto);
                return;
            }
        }
        System.out.println("No hay contacto con ese nombre");
    }

    public static void listarTodosContacto(ArrayList<Contacto> contactos){
        for(Contacto contacto: contactos){
            System.out.println(contacto);
        }
    }

    public static void ordenarContactosPorNombre(ArrayList<Contacto> contactos){
        for (int i = 0; i < contactos.size() - 1; i++) {
            for (int j = 0; j < contactos.size() - i - 1; j++) {
                if (contactos.get(j).getNombre()
                        .compareTo(contactos.get(j).getNombre()) < 0) {
                    Contacto aux = contactos.get(j);
                    contactos.set(j, contactos.get(j + 1));
                    contactos.set(j + 1, aux);
                }
            }
        }
        System.out.println("Contactos ordenados por nombre");
    }
}
