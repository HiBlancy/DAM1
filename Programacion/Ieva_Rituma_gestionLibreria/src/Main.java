import interfaces.Prestable;
import models.Biblioteca;
import models.ItemsBiblioteca;
import models.Usuario;

import java.util.ArrayList;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        System.out.println("Bienvendio a la bilbioteca");
        ArrayList<Usuario> usuarios = new ArrayList<>();
        Biblioteca biblioteca = new Biblioteca();

        //hara bucle de esto hasta que diga opcion 9 para salir
        int opcion;
        do{
            opcion = menu();

            switch(opcion){
                case 1:
                    agregarUsuario(usuarios);
                    break;
                case 2:
                    agregarItem();
                    break;
                case 3:
                    verUsuarios(usuarios);
                    break;
                case 4:
                    verItems();
                    break;
                case 5:
                    prestarItem(usuarios);
                    break;
                case 6:
                    devolverItem(usuarios);
                    break;
                case 7:
                    modificarItem();
                    break;
                case 8:
                    eliminarItem();
                    break;
                case 9:
                    System.out.println("Hasta luego");
                    break;
                default:
                    System.out.println("Opcion no valida");
                    break;
            }

        }while (opcion != 9);
    }

    //sistema de menu para que salga al usuario lo que quiere realizar a continuacion
    public static int menu(){
        Scanner sc = new Scanner(System.in);
        System.out.println("Que desear realizar?");
        System.out.println("1. Añadir usuario");
        System.out.println("2. Añadir item");
        System.out.println("3. Ver usuarios");
        System.out.println("4. Ver items");
        System.out.println("5. Prestar item");
        System.out.println("6. Devolver item");
        System.out.println("7. Modificar item");
        System.out.println("8. Eliminar item");
        System.out.println("9. Salir");
        //recoge el valor por consola
        int op = sc.nextInt();
        sc.nextLine();
        //y lo devuelve
        return op;
    }

    private static void agregarUsuario(ArrayList<Usuario> usuarios){
        Scanner sc = new Scanner(System.in);
        //se pide el nombre y email del usuario para anadirlo a la arraylsit de usuarios
        System.out.println("Dime el nombre del usuario");
        String nombre = sc.nextLine();
        System.out.println("Dime el email del usuario");
        String email = sc.nextLine();

        usuarios.add(new Usuario(nombre, email));
    }

    private static void agregarItem(){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime que tipo de item es");
        System.out.println("1. Libro");
        System.out.println("2. Comic");
        System.out.println("3. Revista");
        int tipo = sc.nextInt();
        sc.nextLine();

        switch (tipo){
            case 1:
                //anadir libro
                break;
            case 2:
                //anadir comic
                break;
            case 3:
                //anadir revista
                break;
            default:
                System.out.println("Opcion no valida");
                break;
        }
    }

    private static void verUsuarios(ArrayList<Usuario> usuarios){
        //comprueba si se a registrado usuarios anteriormente
        if(usuarios.isEmpty()){
            System.out.println("No hay usuarios");
        }else {
            //si hay usuarios, los recorre todos y los muestra en pantalla
            for (Usuario usuario : usuarios) {
                System.out.println(usuario);
            }
        }
    }

    private static void verItems(){

    }

    private static void prestarItem(ArrayList<Usuario> usuarios){
        Scanner sc = new Scanner(System.in);
        //pedir email del usuario y el titulo que quiere tomar prestado el usuario
        System.out.println("Dime el email del usuario");
        String email = sc.nextLine();
        System.out.println("Dime el titulo del item que quieres tomar prestado");
        String titulo = sc.nextLine();

        //llama al metodo buscarPorCorreo de la clase Usuario para comprobar si ese correo existe
        Usuario usuario = Usuario.buscarPorCorreo(usuarios, email);
        if(usuario == null){
            System.out.println("El usuario no existe");
            return; //sale del if
        }

        //llamar al metodo de la clase biblioteca sin la necesidad de crear una instancia de ello
        //y por ello llamamos a la clase directamente y a su metodo
        //unos staticos pueden llamar a otros staticos
        ItemsBiblioteca item = Biblioteca.buscarItems(titulo);
        if(item == null){
            System.out.println("El item no existe");
            return;
        }

        //EXPLICAR
        if(item instanceof Prestable) {
            //Upcasting porque necesitamos 
            Prestable prestable = (Prestable) item;
        }
    }

    private static void devolverItem(ArrayList<Usuario> usuarios){
        Scanner sc = new Scanner(System.in);
        //pedir email del usuario y el titulo que quiere tomar prestado el usuario
        System.out.println("Dime el email del usuario");
        String email = sc.nextLine();
        System.out.println("Dime el titulo del item que quieres tomar prestado");
        String titulo = sc.nextLine();

        //llama al metodo buscarPorCorreo de la clase Usuario para comprobar si ese correo existe
        Usuario usuario = Usuario.buscarPorCorreo(usuarios, email);
        if(usuario == null){
            System.out.println("El usuario no existe");
            return; //sale del if
        }

        //llamar al metodo de la clase biblioteca sin la necesidad de crear una instancia de ello
        //y por ello llamamos a la clase directamente y a su metodo
        //unos staticos pueden llamar a otros staticos
        ItemsBiblioteca item = Biblioteca.buscarItems(titulo);
        if(item == null){
            System.out.println("El item no existe");
            return;
        }
    }

    private static void modificarItem(){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el titulo del item que quieres modificar");
        String titulo = sc.nextLine();


    }
    private static void eliminarItem(){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el titulo del item que quieres eliminar");
        String titulo = sc.nextLine();
    }
}