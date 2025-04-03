import interfaces.Prestable;
import models.Biblioteca;
import models.ItemsBiblioteca;
import models.Usuario;
import models.items.Comic;
import models.items.Libro;
import models.items.Revista;

import java.awt.*;
import java.time.LocalDate;
import java.util.ArrayList;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        System.out.println("Bienvendio a la bilbioteca");
        ArrayList<Usuario> usuarios = new ArrayList<>();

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
                    eliminarItem(usuarios);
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

    public static void agregarUsuario(ArrayList<Usuario> usuarios){
        Scanner sc = new Scanner(System.in);
        //se pide el nombre y email del usuario para anadirlo a la arraylsit de usuarios
        System.out.println("Dime el nombre del usuario");
        String nombre = sc.nextLine();
        System.out.println("Dime el email del usuario");
        String email = sc.nextLine();

        usuarios.add(new Usuario(nombre, email));
    }

    public static void agregarItem(){
        Scanner sc = new Scanner(System.in);
        //que tipo de item es
        System.out.println("Dime que tipo de item es");
        System.out.println("1. Libro");
        System.out.println("2. Comic");
        System.out.println("3. Revista");
        int tipo = sc.nextInt();
        sc.nextLine();

        //pedir datos comunes de los 3 items que vienen heredados de la clase ItemsBiblioteca
        System.out.println("Titulo");
        String titulo = sc.nextLine();
        System.out.println("Autor");
        String autor = sc.nextLine();

        //pedir la fecha, numero por numero
        System.out.println("Fecha de publicacion");
        System.out.println("Dia");
        int dia = sc.nextInt();
        sc.nextLine();
        System.out.println("Mes (formato numero)");
        int mes = sc.nextInt();
        sc.nextLine();
        System.out.println("Año");
        int ano = sc.nextInt();
        sc.nextLine();
        //convertir los datos de la fecha para convertirlo como fecha
        LocalDate fechaPubli = LocalDate.of(ano, mes,dia);

        System.out.println("Cantidad de items disponibles");
        int cantidad = sc.nextInt();
        sc.nextLine();

        //tipo de item y sus datos especificos de la clase
        switch (tipo){
            case 1:
                //anadir libro
                System.out.println("Genero");
                String genero = sc.nextLine();

                //se crea un nuevo item, este es un libros con todos sus parametros
                Libro libro = new Libro(titulo, autor, fechaPubli, cantidad, genero);
                //llamada al metodoo estatico de la clase Biblioteca pasandole el libro creado
                Biblioteca.agregarItem(libro);
                break;
            case 2:
                //anadir comic
                System.out.println("Editorial");
                String editorial = sc.nextLine();
                System.out.println("Superhoroe principal");
                String superhoroe = sc.nextLine();

                //se crea un nuevo item, este es un comic con todos sus parametros
                Comic comic = new Comic(titulo, autor, fechaPubli, cantidad, editorial, superhoroe);
                //llamada al metodoo estatico de la clase Biblioteca pasandole el comic creado
                Biblioteca.agregarItem(comic);
                break;
            case 3:
                //anadir revista
                System.out.println("Tipo de revista");
                String tipoRevista = sc.nextLine();

                //se crea un nuevo item, este es una revista con todos sus parametros
                Revista revista = new Revista(titulo, autor, fechaPubli, cantidad, tipoRevista);
                //llamada al metodoo estatico de la clase Biblioteca pasandole la revista creado
                Biblioteca.agregarItem(revista);
                break;
            default:
                System.out.println("Opcion no valida");
                break;
        }
    }

    public static void verUsuarios(ArrayList<Usuario> usuarios){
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

    public static void verItems(){
        //comprueba si hay items en el biblioteca, llama directo la clase ya que es estatico
        if(Biblioteca.getItems().isEmpty()){
            System.out.println("No hay items");
        }else{
            Biblioteca.mostrarItems();
        }
    }

    public static void prestarItem(ArrayList<Usuario> usuarios){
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

        //verificar si el objeto item implementa la interfaz Prestable
        if(item instanceof Prestable) {
            //Upcasting porque necesitamos que el objeto pase a ser prestable y poder usar metodos prestar o devolver
            Prestable prestable = (Prestable) item;
            //el item prestable, se presta al usuario
            prestable.prestar(usuario);
            System.out.println("Item prestado");
        }else {
            System.out.println("No hay stock del item");
        }
    }

    public static void devolverItem(ArrayList<Usuario> usuarios){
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

        //verificar si el objeto item implementa la interfaz Prestable
        if(item instanceof Prestable) {
            //Upcasting porque necesitamos que el objeto pase a ser prestable y poder usar metodos prestar o devolver
            Prestable prestable = (Prestable) item;
            //el item prestable, es devuelto por el usuario
            prestable.devolver(usuario);
            System.out.println("Item devuelto");
        }else {
            System.out.println("No se pudo devolver el item");
        }
    }

    public static void modificarItem(){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el titulo del item que quieres modificar");
        String titulo = sc.nextLine();

        //busca en la biblioteca si existe un titulo con ese titulo
        ItemsBiblioteca item = Biblioteca.buscarItems(titulo);

        //si no hay item con ese nombre dice que no existe
        if(item == null){
            System.out.println("El item no existe");
            //salir
            return;
        }

        System.out.println("Dime los nuevos datos, dejar en planco para manterner el mismo valor");

        //cambia valores comunes, que son los que se heredan de ItemsBiblioteca

        //muestra el autor actual y si se rellena actualiza este autor, si se deja en blanco, se mantiene
        System.out.println("Autor: " + item.getAutor());
        String nuevoAutor = sc.nextLine();
        if (!nuevoAutor.isEmpty()) {
            //cambia el valor
            item.setAutor(nuevoAutor);
        }

        //muestra el titulo actual, si se rellena se cambia y si no, se mantiene
        System.out.println("Titulo: " + item.getTitulo());
        String nuevoTitulo = sc.nextLine();
        if (!nuevoTitulo.isEmpty()) {
            //cambia el valor
            item.setTitulo(nuevoTitulo);
        }

        //muestra la fecha de publicacion actual
        System.out.println("Fecha de publicacinón: " + item.getPublicacion());
        //pide por separado el ano, mes y dia, y lo almacena
        System.out.println("Año");
        int anoNuevo = sc.nextInt();
        sc.nextLine();
        System.out.println("Mes");
        int mesNuevo = sc.nextInt();
        sc.nextLine();
        System.out.println("Dia");
        int diaNuevo = sc.nextInt();
        sc.nextLine();
        //crea nuevo objeto LocalDate con los valores proporcionados y se los asigna al item
        item.setPublicacion(LocalDate.of(anoNuevo, mesNuevo, diaNuevo));

        //muestra la cantidad actual
        System.out.println("Cantidad: " + item.getCantidad());
        //pide la cantidad en string, ya que si es un int, no puede verificar el resultado con un .isEmpty
        String nuevaCantidad = sc.nextLine();
        if (!nuevaCantidad.isEmpty()){
            try {
                //hace un parse, cambia el valor String a un int
                int cantidad = Integer.parseInt(nuevaCantidad);
                //cambia el valor
                item.setCantidad(cantidad);
            } catch (NumberFormatException e) {
                //dara error si el usuario pone una cantidad no numerica o entera
                System.out.println("El cantidad no es valido");
            }
        }

        //cambiar valores concretos de los diferentes items
        //comprueba si el item a modificar es una instancia de la clase Libro
        if(item instanceof Libro){
            //se hace un upcasting del libro para poder utilizar los metodos especificos de Libro
            Libro libro = (Libro) item;
            //muestra el genero actual, se mantiene si se deja en blanco
            System.out.println("Género: " + libro.getGenero());
            String nuevoGenero = sc.nextLine();
            if (!nuevoGenero.isEmpty()) {
                //cambia el valor
                libro.setGenero(nuevoGenero);
            }
        } else if (item instanceof Comic) {
            //hace un upcasting del comic para poder utilizar los metodos especificos de Comic
            Comic comic = (Comic) item;
            //muestra la editorail actual, dejar en planco para mantener
            System.out.println("Editorial: " + comic.getEditorial());
            String nuevoEditorial = sc.nextLine();
            if (!nuevoEditorial.isEmpty()) {
                //cambiar valor
                comic.setEditorial(nuevoEditorial);
            }
            //muestra el super heroe principal actual
            System.out.println("SuperHereo Principal: " + comic.getSuperHeroePrincipal());
            String nuevoSuperHeroe = sc.nextLine();
            if (!nuevoSuperHeroe.isEmpty()) {
                //cambiar valor
                comic.setSuperHeroePrincipal(nuevoSuperHeroe);
            }
            //exactamente igual al resto
        } else if (item instanceof Revista) {
            Revista revista = (Revista) item;
            System.out.println("Tipo: " + revista.getTipo());
            String nuevoTipo = sc.nextLine();
            if (!nuevoTipo.isEmpty()) {
                revista.setTipo(nuevoTipo);
            }
        }

        System.out.println("Item modificado con exito");
    }

    public static void eliminarItem(ArrayList<Usuario> usuarios){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el titulo del item que quieres eliminar");
        String titulo = sc.nextLine();

        //busca en la biblioteca si existe un titulo con ese titulo
        ItemsBiblioteca item = Biblioteca.buscarItems(titulo);

        //si no hay item con ese nombre dice que no existe
        if(item == null){
            System.out.println("El item no existe");
            //salir
            return;
        }

        //elimina el titulo, o sea el item, de la biblioteca(lista)
        Biblioteca.getItems().remove(item);

        System.out.println("El item eliminado correctamente");

        //recorre todos los usuarios
        for (Usuario usuario : usuarios) {
            //getPrestados da la lista de los items que tiene prestado el usuario
            ArrayList<ItemsBiblioteca> prestados = usuario.getPrestados();
            //desde atras para adelante para no comprobar nulos
            for(int i = prestados.size() - 1; i >= 0 ; i--){
                //si el item que tiene el usuario coincide con el titulo
                if (prestados.get(i).getTitulo().equals(titulo)) {
                    //se lo quita
                    prestados.remove(i);
                }
            }
        }
    }
}