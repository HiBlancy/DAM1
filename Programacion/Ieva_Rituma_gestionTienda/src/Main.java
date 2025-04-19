import models.Producto;
import models.Usuario;

import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.util.ArrayList;
import java.util.Scanner;

public class Main {

    //importar scanner una unica vez para poder usarlo en cualquier lado
    private static final Scanner sc = new Scanner(System.in);
    //añadir las arraylists de usuario y productos para poder llamarlos y hacer su uso desde
    //cualquier lado
    private static ArrayList<Usuario> usuarios = new ArrayList<Usuario>();
    private static ArrayList<Producto> productos = new ArrayList<Producto>();

    public static void main(String[] args) {
        iniciarSesion();

        int opcion;
        do{
            opcion = menu();

            switch(opcion){
                case 0:
                    System.out.println("Hasta luego");
                    break;
                case 1:
                    addProducto();
                    break;
                case 2:
                    mostrarAllProductos();
                    break;
                case 3:
                    sellProducto();
                    break;
                case 4:
                    reponerProducto();
                    break;
                case 5:
                    modificarPorducto();
                    break;
                case 6:
                    eliminarProducto();
                    break;
                case 7:
                    mostrarUsuarios();
                    break;
                case 8:
                    addUsuario();
                    break;
                case 9:
                    eliminarUsuario();
                    break;
                case 10:
                    exportarProductos();
                    break;
                case 11:
                    importarDatos();
                    break;
                default:
                    System.out.println("Opcion no valida");
                    break;
            }
        }while (opcion != 0);

        //SWITCH

    }

    //sistema de menu para que salga al usuario lo que quiere realizar a continuacion
    private static int menu(){
        System.out.println("--MENU PRINCIPAL--");
        System.out.println("1. Añadir producto");
        System.out.println("2. Mostrar productos");
        System.out.println("3. Vender producto");
        System.out.println("4. Reponer producto");
        System.out.println("5. Modificar producto");
        System.out.println("6. Eliminar producto");

        System.out.println("7. Mostrar usuarios");
        System.out.println("8. Añadir usuario");
        System.out.println("9. Eliminar usuario");
        System.out.println("10. Exportar productos");
        System.out.println("11. Importar datos");
        System.out.println("0. Salir");
        //recoge el valor por consola
        int op = sc.nextInt();
        sc.nextLine();
        //lo devuelve
        return op;
    }

    //crear un metodo para llamar a la conexion de la bases de datos
    private static Connection crearConexion(){
        try {
            //llamar a la base de datos creada
            String url = "jdbc:mysql://localhost:3306/bbdd_gestion_tienda";
            //introducir los datos
            return DriverManager.getConnection(url, "root", "");

        }catch (Exception e){
            e.printStackTrace();
            return null;
        }
    }

    private static void iniciarSesion(){
        //inicio de sesion, se pide emil y contra
        System.out.println("---INICIO DE SESIÓN---");
        System.out.println("EMAIL:");
        String email = sc.nextLine();

        System.out.println("CONTRASEÑA:");
        String password = sc.nextLine();

        //comporbar que existe tal usuario y contraseña y
        //depende de si es usuario o gerente
    }

    private static void addProducto(){
        //crear un try catch para contectarse a la base de datos, si no es posible conectarse salta el mensaje
        //en la consola
        try {
            //llamar al metodo de crear la conexion
            Connection conn = crearConexion();
            //crear la consulta sql
            PreparedStatement ps = conn.prepareStatement("INSERT INTO productos (nombre, descripcion, " +
                    "precio, cantidad) VALUES (?, ?, ?, ?)");

            //pedir todos los datos y asignarlo por orden de las interrogantes el valor correspondiente

            //pedir datos para anadir un nuevo usuario y asignarlo al primer interrogante
            System.out.println("Nombre del producto");
            String nombre = sc.nextLine();
            ps.setString(1, nombre);

            System.out.println("Descripción del producto");
            String descripcion = sc.nextLine();
            ps.setString(2, descripcion);

            System.out.println("Precio del producto");
            double precio = sc.nextDouble();
            sc.nextLine();
            ps.setDouble(3, precio);

            System.out.println("Cantidad del producto");
            int cantidad = sc.nextInt();
            sc.nextLine();
            ps.setInt(4, cantidad);

            //contar la cantidad de filas afectadas al usar la consulta
            int ar = ps.executeUpdate();

            //como se crea 1 usuario, se agrega una fila
            if(ar == 1){
                System.out.println("Producto creado");
            }else {
                System.out.println("No se ha podido crear el producto");
            }

            //cerrar la conexion para evitar problemas
            conn.close();

            //sacar mensaje por consola por si hay un error
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static ArrayList<Producto> mostrarAllProductos(){
        try {
            ArrayList<Producto> productos = new ArrayList<>();
            Connection conn = crearConexion();
            PreparedStatement ps = conn.prepareStatement("SELECT * FROM productos");
            ResultSet rs = ps.executeQuery();

            while (rs.next()){
                String nombre = rs.getString("nombre");
                String descripcion = rs.getString("descripcion");
                double precio = rs.getDouble("precio");
                int cantidad = rs.getInt("cantidad");
                productos.add(new Producto(nombre, descripcion, precio, cantidad));
            }
            conn.close();
            return productos;

        }catch (Exception e){
            e.printStackTrace();
            return null;
        }
    }

    private static void sellProducto(){

    }

    private static void reponerProducto(){

    }

    private static void modificarPorducto(){

    }

    private static void eliminarProducto(){
        //COMPOBAR SI EXISTE PRODUCTO CON ESTE nombre
        System.out.println("Dime el producto");
        String nombre = sc.nextLine();
        try {
            Connection conn = crearConexion();
            PreparedStatement ps = conn.prepareStatement("DELETE FROM productos WHERE nombre = ?");

            ps.setString(1, nombre);
            int ar = ps.executeUpdate();

            if (ar == 1){
                System.out.println("Se ha eliminado el producto");
            }else {
                System.out.println("No existe producto con ese numero");
            }

            conn.close();
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void mostrarUsuarios(){

    }

    private static void addUsuario(){
//crear un try catch para contectarse a la base de datos, si no es posible conectarse salta el mensaje
        //en la consola
        try {
            //llamar al metodo de crear la conexion
            Connection conn = crearConexion();
            //crear la consulta sql
            PreparedStatement ps = conn.prepareStatement("INSERT INTO productos (nombre, descripcion, " +
                    "precio, cantidad) VALUES (?, ?, ?, ?)");

            //pedir todos los datos y asignarlo por orden de las interrogantes el valor correspondiente

            //pedir datos para anadir un nuevo producto y asignarlo al primer interrogante
            System.out.println("Nombre del usuario");
            String nombre = sc.nextLine();
            ps.setString(1, nombre);

            System.out.println("Email del usuario");
            String email = sc.nextLine();
            ps.setString(2, email);

            System.out.println("Contraseña del usuario");
            String contrasenia = sc.nextLine();
            ps.setString(3, contrasenia);

            //USUARIO SOLO PUEDE SER EMPLEADO O GERENTE
            System.out.println("Rol del usuario");
            String rol = sc.nextLine();
            ps.setString(4, rol);

            //contar la cantidad de filas afectadas al usar la consulta
            int ar = ps.executeUpdate();

            //como se crea 1 producto, se agrega una fila
            if(ar == 1){
                System.out.println("Usuario creado");
            }else {
                System.out.println("No se ha podido crear el usuario");
            }

            //cerrar la conexion para evitar problemas
            conn.close();

            //sacar mensaje por consola por si hay un error
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void eliminarUsuario(){
        //COMPORBAR SI EXITSE USUARIO CON TAL CORREO
        System.out.println("Dime el correo del usuario");
        String correo = sc.nextLine();
        try {
            Connection conn = crearConexion();
            PreparedStatement ps = conn.prepareStatement("DELETE FROM usuarios WHERE correo = ?");

            ps.setString(1, correo);
            int ar = ps.executeUpdate();

            if (ar == 1){
                System.out.println("Se ha eliminado el usuario");
            }else {
                System.out.println("No existe usuario con ese correo");
            }

            conn.close();
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void exportarProductos(){

    }

    private static void importarDatos(){

    }
}