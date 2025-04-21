import models.Producto;
import models.Usuario;

import java.io.File;
import java.io.FileWriter;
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
                    addProducto(productos);
                    break;
                case 2:
                    mostrarAllProductos();
                    break;
                case 3:
                    sellProducto(productos);
                    break;
                case 4:
                    reponerProducto(productos);
                    break;
                case 5:
                    modificarProducto(productos);
                    break;
                case 6:
                    eliminarProducto();
                    break;
                case 7:
                    mostrarAllUsuarios();
                    break;
                case 8:
                    addUsuario(usuarios);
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

    //se pasa la arraylist por parametro para añadirlo aqui tambien
    private static void addProducto(ArrayList<Producto> productos){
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
            //dependiendo del orden que estan en la consulta
            //tambien anadir el .toLowerCase() para que todos los datos esten en minuscula
            //y a la hora de su busqueda sea mas facil y mostrarlos sea mas uniforme
            System.out.println("Nombre del producto");
            String nombre = sc.nextLine().toLowerCase();
            ps.setString(1, nombre);

            System.out.println("Descripción del producto");
            String descripcion = sc.nextLine().toLowerCase();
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

                //anadir el elemento a la arraylist
                productos.add(new Producto(nombre, descripcion, precio, cantidad));
            }else {
                System.out.println("No se ha podido crear el producto");
            }

            //cerrar la conexion y la consulta para evitar problemas
            conn.close();
            ps.close();

            //sacar mensaje por consola por si hay un error
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    //devuelve la base de datos en forma de arraylist para ver los datos
    private static ArrayList<Producto> mostrarAllProductos(){
        try {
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

    private static void sellProducto(ArrayList<Producto> productos){
        //pide el nombre y la cantidad de productos por consola, toLowerCase por si el usuario ingresa en mayuculas
        //ya que anteriormente se han introducido los datos en minuscula
        System.out.println("Dime el nombre del producto");
        String nombre = sc.nextLine().toLowerCase();

        System.out.println("Dime la cantidad que quieres del producto");
        int cantidadAVender = sc.nextInt();
        sc.nextLine();

        try {
            //realizar la conexion
            Connection conn = crearConexion();
            //consulta que se va a utilizar para ver el precio del producto y la cantidad que hay dependiendo del
            //nombre que se haya indicado al inicio
            PreparedStatement psComporbar = conn.prepareStatement("SELECT cantidad, precio FROM productos WHERE nombre = ?");

            //mira si hay datos acorde con lo indicado por consola y la base de datos
            psComporbar.setString(1, nombre);
            ResultSet rs = psComporbar.executeQuery();

            //entra aqui si hay datos
            if(rs.next()){
                //obtiene los valores del resultado de la consulta anterior
                int cantidadActual = rs.getInt("cantidad");
                double precio = rs.getDouble("precio");

                //verifica si hay cantidad suficinte para vender lo que se haya indicado por consola
                if (cantidadActual >= cantidadAVender){
                    //conseguir la cantidad al ver que hay suficiente
                    int nuevaCantidad = cantidadActual - cantidadAVender;

                    //consulta para actualizar la cantidad
                    PreparedStatement psVender = conn.prepareStatement("UPDATE productos SET cantidad = ? WHERE nombre = ?");
                    psVender.setInt(1, nuevaCantidad);
                    psVender.setString(2, nombre);

                    //almacena los valores cambiados
                    int ar = psVender.executeUpdate();

                    //comprueba y saca en consola el resultado
                    if(ar == 1){
                        System.out.println("Producto vendido");

                        //EXTRA: precio final de todoo lo venidido
                        double totalVenta = cantidadAVender * precio;
                        System.out.println("Total de la venta ha sido: " + totalVenta + "€");

                        //actualizar la cantidad en la arraylist
                        for (Producto p : productos){
                            if(p.getNombre().equals(nombre)){
                                p.setCantidad(nuevaCantidad);
                                break;
                            }
                        }
                    }else {
                        System.out.println("No existe producto con ese nombre");
                    }
                    //cerrar la consulta
                    psVender.close();
                }else{
                    System.out.println("No hay stock suficiente, stock: " + cantidadAVender);
                }
            }
            //cerrar la consulta, resoultSet y conexion
            rs.close();
            psComporbar.close();
            conn.close();
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void reponerProducto(ArrayList<Producto> productos){
        //pide el nombre y la cantidad de productos por consola, toLowerCase por si el usuario ingresa en mayuculas
        //ya que anteriormente se han introducido los datos en minuscula
        System.out.println("Dime el nombre del producto");
        String nombre = sc.nextLine().toLowerCase();

        System.out.println("Dime la cantidad que vas a reponer");
        int cantidadAReponer = sc.nextInt();
        sc.nextLine();

        try {
            //realizar la conexion
            Connection conn = crearConexion();
            //consulta que se va a utilizar para ver la cantidad que hay del producto
            PreparedStatement psComporbar = conn.prepareStatement("SELECT cantidad FROM productos WHERE nombre = ?");

            //mira si hay datos acorde con lo indicado por consola y la base de datos
            psComporbar.setString(1, nombre);
            ResultSet rs = psComporbar.executeQuery();

            //entra aqui si hay datos
            if(rs.next()){
                //obtiene los valores del resultado de la consulta anterior
                int cantidadActual = rs.getInt("cantidad");

                //la cantidad final al reponer sera la actual mas la indicada
                int cantidadFinal = cantidadActual + cantidadAReponer;

                //consulta para actualizar la cantidad del producto
                PreparedStatement psVender = conn.prepareStatement("UPDATE productos SET cantidad = ? WHERE nombre = ?");
                psVender.setInt(1, cantidadFinal);
                psVender.setString(2, nombre);

                //almacena los valores cambiados
                int ar = psVender.executeUpdate();

                //comprueba y saca en consola el resultado
                if(ar == 1){
                    System.out.println("Producto repuesto correctamente");

                    //actualizar la cantidad en la arraylist
                    for (Producto p : productos){
                        if(p.getNombre().equals(nombre)){
                            p.setCantidad(cantidadFinal);
                            break;
                        }
                    }
                }else {
                    System.out.println("No existe producto con ese nombre");
                }
                //cerrar la otra consulta
                psVender.close();
            }
            //cerrar la consulta, resoultset y conexion
            psComporbar.close();
            conn.close();
            rs.close();
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void modificarProducto(ArrayList<Producto> productos){
        //pide el nombre del producto que se quiere modificar y lo pasa a minusculas
        //para que coinicda con lo introducido anteriormente
        System.out.println("Dime el nombre del producto que quieres modificar");
        String nombre = sc.nextLine().toLowerCase();

        try {
            Connection conn = crearConexion();
            PreparedStatement ps = conn.prepareStatement("UPDATE productos SET descripcion = ?, precio = ?, " +
                    "cantidad = ? WHERE nombre = ? ");

            //pedir todos los datos
            System.out.println("Dime la descripcion del producto");
            String descripcion = sc.nextLine().toLowerCase();
            ps.setString(1, descripcion);

            System.out.println("Precio del producto");
            double precio = sc.nextDouble();
            sc.nextLine();
            ps.setDouble(2, precio);

            System.out.println("Cantidad del producto");
            int cantidad = sc.nextInt();
            sc.nextLine();
            ps.setInt(3, cantidad);

            ps.setString(4, nombre);

            int ar = ps.executeUpdate();

            if(ar == 1){
                System.out.println("Producto modificado");

                //como tambien hay una arraylist de estos elementos, pues actualizarlo
                for (Producto p : productos){
                    if (p.getNombre().equals(nombre)){
                        p.setDescripcion(descripcion);
                        p.setPrecio(precio);
                        p.setCantidad(cantidad);
                        break;
                    }
                }
            }else {
                System.out.println("No existe producto con ese nombre");
            }

            //cerrar las conexiones y la consulta
            conn.close();
            ps.close();

        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void eliminarProducto(){
        //pedir el producto por consola y convertir la respuesta en minusculas
        //ya que a la hora de anadirlo lo hemos hecho en minuscula, asi si cualqueira
        //le anade una mayuscula siga coincidiendo con lo ingresando ignorando esos casos
        System.out.println("Dime el producto");
        String nombre = sc.nextLine().toLowerCase();
        try {
            //establecer conexion
            Connection conn = crearConexion();
            //crear la consulta para eliminar el dato donde coincida el nombre que introduzca el usuario
            PreparedStatement ps = conn.prepareStatement("DELETE FROM productos WHERE nombre = ?");

            ps.setString(1, nombre);
            int ar = ps.executeUpdate();

            if (ar == 1){
                System.out.println("Se ha eliminado el producto");

                //eliminar el producto tambien de la arraylist
                for(int i = 0; i < productos.size(); i++){
                    if(productos.get(i).getNombre().equals(nombre)){
                        productos.remove(i);
                        break;
                    }
                }
            }else {
                System.out.println("No existe producto con ese nombre");
            }

            //cerrar la conexion y la consulta
            conn.close();
            ps.close();
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    //devuelve la base de datos en forma de arraylist para ver los datos
    private static ArrayList<Usuario> mostrarAllUsuarios(){
        try {
            Connection conn = crearConexion();
            PreparedStatement ps = conn.prepareStatement("SELECT * FROM usuarios");
            ResultSet rs = ps.executeQuery();

            while (rs.next()){
                String nombre = rs.getString("nombre");
                String email = rs.getString("email");
                String contrasenia = rs.getString("contrasenia");
                String rol = rs.getString("rol");
                usuarios.add(new Usuario(nombre, email, contrasenia, rol));
            }
            conn.close();
            return usuarios;

        }catch (Exception e){
            e.printStackTrace();
            return null;
        }
    }

    //se pasa la arraylist por parametro para añadirlo aqui tambien
    private static void addUsuario(ArrayList<Usuario> usuarios){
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
            //tambien anadir el .toLowerCase() para que todos los datos esten en minuscula
            //y a la hora de su busqueda sea mas facil y mostrarlos sea mas uniforme
            System.out.println("Nombre del usuario");
            String nombre = sc.nextLine().toLowerCase();
            ps.setString(1, nombre);

            System.out.println("Email del usuario");
            String email = sc.nextLine().toLowerCase();
            ps.setString(2, email);

            System.out.println("Contraseña del usuario");
            String contrasenia = sc.nextLine().toLowerCase();
            ps.setString(3, contrasenia);

            //el usuairo solo puede ser empleado o gerente y compruebo si lo que se ingresa correspone con lo posible
            String rol;
            while (true){
                System.out.println("Rol del usuario (empleado/gerente)");
                //pilla el dato
                rol = sc.nextLine();

                //compara ignorando las mayusculas y minusculas y
                if (rol.equalsIgnoreCase("empleado") || rol.equalsIgnoreCase("gerente")){
                    //sale del bucle
                    break;
                }else {
                    //si no coincide vuelve a pedirlo
                    System.out.println("Rol invalido");
                }
            }
            //y asigna el valor
            ps.setString(4, rol);

            //contar la cantidad de filas afectadas al usar la consulta
            int ar = ps.executeUpdate();

            //como se crea 1 producto, se agrega una fila
            if(ar == 1){
                System.out.println("Usuario creado");

                //anadir al usuario a la arraylist
                usuarios.add(new Usuario(nombre, email, contrasenia, rol));
            }else {
                System.out.println("No se ha podido crear el usuario");
            }

            //cerrar la conexion para evitar problemas
            conn.close();
            ps.close();

            //sacar mensaje por consola por si hay un error
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void eliminarUsuario(){
        //pedir el correo por consola y convertir la respuesta en minusculas
        //ya que a la hora de anadirlo lo hemos hecho en minuscula, asi si cualqueira
        //le anade una mayuscula siga coincidiendo con lo ingresando ignorando esos casos
        System.out.println("Dime el correo del usuario");
        String correo = sc.nextLine().toLowerCase();
        try {
            Connection conn = crearConexion();
            PreparedStatement ps = conn.prepareStatement("DELETE FROM usuarios WHERE correo = ?");

            ps.setString(1, correo);
            int ar = ps.executeUpdate();

            if (ar == 1){
                System.out.println("Se ha eliminado el usuario");

                //eliminar el usuario tambien de la arraylist
                for (int i = 0; i < usuarios.size(); i++){
                    if(usuarios.get(i).getEmail().equals(correo)){
                        usuarios.remove(i);
                        //sale del bucle, supone que solo hay 1 correo asi
                        break;
                    }
                }
            }else {
                System.out.println("No existe usuario con ese correo");
            }

            //cerrar la conexion y la consulta
            conn.close();
            ps.close();
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void exportarProductos(){
        FileWriter fw = null;

        //fechaaaaaaaaaaaaaaaaaaaaaa
        try {
            System.out.println("Dime la ruta donde guardar los datos");
            String ruta = sc.nextLine();

            File f = new File(ruta);
            fw = new FileWriter(f);

//            for(String l: lineas){
//                fw.write(l + "\n");
//            }

            fw.close();

        }catch (Exception e){
            e.printStackTrace();
            try {
                fw.close();
            }catch (Exception e2){
                e2.printStackTrace();
            }
        }
    }

    private static void importarDatos(){

    }
}