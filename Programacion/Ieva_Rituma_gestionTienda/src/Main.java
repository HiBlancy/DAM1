import models.Producto;
import models.Usuario;

import java.io.*;
import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.time.LocalDateTime;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;
import java.util.Scanner;

public class Main {

    //importar scanner una unica vez para poder usarlo en cualquier lado
    private static final Scanner sc = new Scanner(System.in);
    //añadir las arraylists de usuario y productos para poder llamarlos y hacer su uso desde
    //cualquier lado
    private static ArrayList<Usuario> usuarios = new ArrayList<Usuario>();
    private static ArrayList<Producto> productos = new ArrayList<Producto>();

    //almacena al usuario que inicia sesion
    private static Usuario usuarioActual;

    public static void main(String[] args) {
        //se cargaan los usuarios de la base de datos para poder ver quien puede iniciar sesion y todos sus datos
        cargarUsuarios();
        //iniciar sesion, se pide hasta que se deje
        while (!iniciarSesion()){
            System.out.println("Intentalo de nuevo");
        }

        //almacenar valor
        int opcion;
        do{
            //recoge el valor que se pide al metodo de menu
            opcion = menu();

            //switch general, para el usuario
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
                    modificarProducto();
                    break;
                case 6:
                    eliminarProducto();
                    break;
                    //si introduce cualquier valor que solo el gerente puede poner, se revisa si el rol es el optimo
                //no tiene el break porque ejecutan todos la misma verificacion del permiso, ya que todos
                //relizarian la misma accion, comprobar si el usuario tiene el rol de gerente
                case 7: case 8: case 9: case 10: case 11:
                    if (usuarioActual.getRol().equals("gerente")){
                        switch (opcion){
                            case 7:
                                mostrarAllUsuarios();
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
                        }
                    }
                    break;
                default:
                    System.out.println("Opcion no valida");
                    break;
            }
        }while (opcion != 0);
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

        //esto sale solo si el usuario es gerente, por lo que se comprueba si el usuarioActual que esta en la sesion
        //tiene el rol que requiere para manejar estas opciones
        if (usuarioActual.getRol().equals("gerente")){
            System.out.println("7. Mostrar usuarios");
            System.out.println("8. Añadir usuario");
            System.out.println("9. Eliminar usuario");
            System.out.println("10. Exportar productos");
            System.out.println("11. Importar datos");
        }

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
            String url = "jdbc:mysql://localhost:3306/gestionTienda";
            //introducir los datos
            return DriverManager.getConnection(url, "root", "BlancyIsHere9877"); //CONTRASEÑA AQUI

        }catch (Exception e){
            e.printStackTrace();
            return null;
        }
    }

    private static boolean iniciarSesion(){
        //tener unas credenciales por defecto para que se pueda entrar en la opcion de gerente
        final String GERENTE_EMIAL = "admin";
        final String GERENTE_CONTRA = "admin";
        final String GERENTE_NOMBRE = "adminPrincipal";

        //inicio de sesion, se pide emil y contra
        System.out.println("---INICIO DE SESIÓN---");
        System.out.println("EMAIL:");
        String email = sc.nextLine().toLowerCase();

        System.out.println("CONTRASEÑA:");
        String password = sc.nextLine().toLowerCase();

        //comprobar si los datos introducidos corresponenden con el gerente por defecto
        if(email.equalsIgnoreCase(GERENTE_EMIAL) && password.equalsIgnoreCase(GERENTE_CONTRA)){
            //los almacena
            usuarioActual = new Usuario(GERENTE_NOMBRE, GERENTE_EMIAL, GERENTE_CONTRA, "gerente");
            System.out.println("GERENTE");
            return true;
        }

        //comprobar si los datos introducidos coinicden con datos existentes, esto lo pilla desde la importacion
        //inicial de los datos de los usuarios de la base de datos
        for (Usuario u: usuarios) {
            if (u.getEmail().equalsIgnoreCase(email) && u.getContrasena().equalsIgnoreCase(password)) {
                //el usuario actual sera el que se ha introducido por consola y se ha comprobado que existe
                usuarioActual = u;
                System.out.println(u.getRol().toUpperCase());
                return true;
            }
        }
        System.out.println("Usuario incorrecto");
        return false;
    }

    private static void cargarUsuarios(){
        try{
            //crear la conexion con la base de datos y pillar todos los datos necesarios para los usuarios
            Connection con = crearConexion();
            PreparedStatement ps = con.prepareStatement("SELECT nombre, email, contrasenia, rol FROM usuarios");
            ResultSet rs = ps.executeQuery();
            //recorrer todos los usuarios existentes y almacenarlos en la arraylist existente
            while (rs.next()){
                String nombre = rs.getString("nombre");
                String email = rs.getString("email");
                String contrasenia = rs.getString("contrasenia");
                String rol = rs.getString("rol");
                usuarios.add(new Usuario(nombre, email, contrasenia, rol));
            }

            //cerrar todas las conexiones para evitar perdidas de memoria
            rs.close();
            ps.close();
            con.close();
        }catch (Exception e){
            e.printStackTrace();
        }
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

            //cerrar la conexion y la consulta para evitar que consuma memoria y genere algun problema
            ps.close();
            conn.close();

            //sacar mensaje por consola por si hay un error
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void mostrarAllProductos(){
        try {
            //se reliza la conexion y la consulta
            Connection conn = crearConexion();
            PreparedStatement ps = conn.prepareStatement("SELECT * FROM productos");
            ResultSet rs = ps.executeQuery();

            //se recorre todos los productos y los muestra por consola
            while (rs.next()){
                String nombre = rs.getString("nombre");
                String descripcion = rs.getString("descripcion");
                double precio = rs.getDouble("precio");
                int cantidad = rs.getInt("cantidad");
                System.out.println(nombre + " " + descripcion + " " + precio + " " + cantidad);
            }
            //cerrar la conexion, preparedStatment y el resultset para evitar consumir memoria de mas
            //y que esto genere algun error
            rs.close();
            ps.close();
            conn.close();

        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void sellProducto(){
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

    private static void reponerProducto(){
        //ESTE ES PRACITCAMENTE IGUAL QUE AL DE VENDER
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
            rs.close();
            psComporbar.close();
            conn.close();
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void modificarProducto(){
        //pide el nombre del producto que se quiere modificar y lo pasa a minusculas
        //para que coinicda con lo introducido anteriormente
        System.out.println("Dime el nombre del producto que quieres modificar");
        String nombre = sc.nextLine().toLowerCase();

        try {
            //se reliza la conexion y la consulta de Update para modificar los datos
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
                        //anade un elemeto de estos y sale
                        break;
                    }
                }
            }else {
                System.out.println("No existe producto con ese nombre");
            }

            //cerrar las conexiones y la consulta para evitar problemas de memoria
            ps.close();
            conn.close();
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
                        //borra todos los elementos con ese nombre
                        //si se le anade un break pues solo eliminaria al primero que encuentre
                    }
                }
            }else {
                System.out.println("No existe producto con ese nombre");
            }

            //cerrar la conexion y la consulta
            ps.close();
            conn.close();
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    //devuelve la base de datos en forma de arraylist para ver los datos
    private static void mostrarAllUsuarios(){
        try {
            //se realiza la conexion y se crea la consulta para obtener los datos
            Connection conn = crearConexion();
            PreparedStatement ps = conn.prepareStatement("SELECT * FROM usuarios");
            ResultSet rs = ps.executeQuery();

            //recorre todos los usuarios y los muestra por consola
            while (rs.next()){
                String nombre = rs.getString("nombre");
                String email = rs.getString("email");
                String contrasenia = rs.getString("contrasenia");
                String rol = rs.getString("rol");
                System.out.println(nombre + " " + email + " " + contrasenia + " " + rol);
            }
            //cerrar todoo para evtiar problemas en la memoria
            rs.close();
            ps.close();
            conn.close();

        }catch (Exception e){
            e.printStackTrace();
        }
    }

    //se pasa la arraylist por parametro para añadirlo aqui tambien
    private static void addUsuario(){
        //crear un try catch para contectarse a la base de datos, si no es posible conectarse salta el mensaje
        //en la consola
        try {
            //llamar al metodo de crear la conexion
            Connection conn = crearConexion();
            //crear la consulta sql
            PreparedStatement ps = conn.prepareStatement("INSERT INTO usuarios (nombre, email, " +
                    "contrasenia, rol) VALUES (?, ?, ?, ?)");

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
            ps.close();
            conn.close();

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
            PreparedStatement ps = conn.prepareStatement("DELETE FROM usuarios WHERE email = ?");

            ps.setString(1, correo);
            int ar = ps.executeUpdate();

            if (ar == 1){
                System.out.println("Se ha eliminado el usuario");

                //eliminar el usuario tambien de la arraylist
                for (int i = 0; i < usuarios.size(); i++){
                    if(usuarios.get(i).getEmail().equals(correo)){
                        usuarios.remove(i);
                        //elimina a todos los usuarios con ese correo
                        //si se quiere eliminar solo a 1 y al primero que se encontrase, se deberia anadir break
                    }
                }
            }else {
                System.out.println("No existe usuario con ese correo");
            }

            //cerrar la conexion y la consulta
            ps.close();
            conn.close();
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void exportarProductos(){
        //inicializar los recursos
        FileWriter fw = null;
        BufferedWriter bw = null;

        //comprueba si la lista esta vacia, para no guardar nada vacio
        if (productos.isEmpty()){
            System.out.println("No hay productos para guardar");
            return;
        }

        //pedir la ruta donde se quiere guardar el archivo
        System.out.println("Dime la ruta donde guardar los datos");
        String ruta = sc.nextLine();

        //se guardara en el formato de producto + fecha y hora actual en el formato indicado + .txt
        DateTimeFormatter formatoFecha = DateTimeFormatter.ofPattern("dd.MM.yyyy_HH.mm");
        String fechaHoraActual = LocalDateTime.now().format(formatoFecha);
        String nombreArchivo = "producto_" + fechaHoraActual + ".txt";
        File archivo = new File(ruta, nombreArchivo);

        try {
            //crear los recursos
            fw = new FileWriter(archivo);
            bw = new BufferedWriter(fw);

            //escribir todos los productos de la array en el archivo separado por punto y coma, en una linea un producto
            for (Producto p : productos){
                String linea = p.getNombre() + ";" +
                        p.getPrecio() + ";" +
                        p.getCantidad();
                bw.write(linea);
                bw.newLine();
            }

            //cerrar los recursos para no generear perdida de memoria
            bw.close();
            fw.close();

        }catch (Exception e){
            e.printStackTrace();
            try {
                fw.close();
                bw.close();
            }catch (Exception e2){
                e2.printStackTrace();
            }
        }
    }

    private static void importarDatos(){
        //inicializar los recursos
        BufferedReader br = null;
        FileReader fr = null;

        //pedir la ruta del archivo que se quiere importar
        System.out.println("Dime la ruta del archivo que quieres importar");
        String rutaArchivo = sc.nextLine();

        //el archivo sera lo que se encuentre en esa ruta
        File archivo = new File(rutaArchivo);

        //mira si el archivo indicado se puede utilizar
        if (!archivo.isFile()){
            System.out.println("No existe el archivo o no es valido");
            return;
        }

        try {
            fr = new FileReader(archivo);
            br = new BufferedReader(fr);
            Connection conn = crearConexion();

            String linea;
            //recorre el archivo hasta llegar al final
            while ((linea = br.readLine()) != null){
                //las filas, los datos estan separados por un ; separar por ese elemento en una array de trozos
                //y a cada trozo asignarle cierto nombre para poder usarlo a posterior
                String[] trozos = linea.split(";");
                String nombre = trozos[0].trim();
                String descripcion = trozos[1].trim();
                double precio = Double.parseDouble(trozos[2].trim());
                int cantidad = Integer.parseInt(trozos[3].trim());

                //verificar si el producto existe en la arraylist
                try {
                    //se crea la consulta necesaria para comprobar
                    PreparedStatement psCheck = conn.prepareStatement("SELECT * FROM productos WHERE nombre = ?");
                    psCheck.setString(1, nombre);
                    ResultSet rs = psCheck.executeQuery();

                    //si no existe un producto con ese nombre, insertarlo
                    if (!rs.next()){
                        try {
                            //consulta necesaria para insertar los datos
                            PreparedStatement psInsert = conn.prepareStatement("INSERT INTO productos (nombre, descripcion, " +
                                    "precio, cantidad) VALUES (?, ?, ?, ?)");
                            psInsert.setString(1, nombre);
                            psInsert.setString(2, descripcion);
                            psInsert.setDouble(3, precio);
                            psInsert.setInt(4, cantidad);
                            psInsert.executeUpdate();
                            psInsert.close();
                        }catch (Exception e){
                            e.printStackTrace();
                        }
                    }
                    //se anade a la arraylist si no esta, no realizo comprobacion ya que tengo tanto la arraylist
                    //como la base de datos sincronizados
                    productos.add(new Producto(nombre, descripcion, precio, cantidad));

                    //cerrar la conexion y el preparedstatment para evitar problemas
                    rs.close();
                    psCheck.close();

                }catch (Exception e){
                    e.printStackTrace();
                }

            }
            //cerrarlo todoo para evitar perdidas de memoria
            conn.close();
            br.close();
            fr.close();

        }catch (Exception e){
            e.printStackTrace();

            try {
                br.close();
                fr.close();
            }catch (Exception e2){
                e2.printStackTrace();
            }
        }
    }
}