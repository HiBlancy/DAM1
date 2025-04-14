import models.Producto;
import models.Usuario;

import java.util.ArrayList;
import java.util.Scanner;

public class Main {

    //importar scanner una unica vez para poder usarlo en cualquier lado
    private static Scanner sc = new Scanner(System.in);
    //añadir las arraylists de usuario y productos para poder llamarlos y hacer su uso desde
    //cualquier lado
    private static ArrayList<Usuario> usuarios = new ArrayList<Usuario>();
    private static ArrayList<Producto> productos = new ArrayList<Producto>();

    public static void main(String[] args) {
        System.out.println("Dime tu usuario");

        System.out.println("Ingresa tu contraseña");
        //comporbar que existe tal usuario y contraseña y
        //depende de si es usuario o gerente

        System.out.println("Añadir producto");
        System.out.println("Mostrar todos los productos");
        System.out.println("Vender producto");
        System.out.println("Reponer producto");
        System.out.println("Modificar producto");
        System.out.println("Eliminar producto");

        System.out.println("Mostrar todos los usuarios");
        System.out.println("Añadir usuario");
        System.out.println("Eliminar usuario");
        System.out.println("Exportar productos");
        System.out.println("Importar datos");

    }

    private static void usuarioOGerente(){

    }

    private static void addProducto(){
        //pedir datos para anadir un nuevo producto
        System.out.println("Nombre del producto");
        String nombre = sc.nextLine();
        System.out.println("Descripción del producto");
        String descripcion = sc.nextLine();
        System.out.println("Precio del producto");
        double precio = sc.nextDouble();
        sc.nextLine();
        System.out.println("Cantidad del producto");
        int cantidad = sc.nextInt();
        sc.nextLine();
    }

    private static void mostrarAllProductos(){

    }

    private static void sellProducto(){

    }

    private static void reponerProducto(){

    }

    private static void modificarPorducto(){

    }

    private static void eliminarProducto(){

    }

    private static void mostrarUsuarios(){

    }

    private static void addUsuario(){

    }

    private static void eliminarUsuario(){

    }

    private static void exportarProductos(){

    }

    private static void importarDatos(){

    }
}