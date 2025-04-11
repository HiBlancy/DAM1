import com.mysql.cj.x.protobuf.MysqlxPrepare;

import java.sql.*;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        sentenciasPreparadas();
    }

    private static void ejemploGeneral(){
        try {
            //la clase DriverManager es la encargada de cargar el driver especifico
            //de la base de datos y crear la conexion. Se puede crear de dos maneras
            //1. pasandole la url de la base de datos
            //2. url y las credenciales de acceso
            /*
            DriverManager.getConnection("URL");
            DriverManager.getConnection("URL" , "user", "password");*/
            String url = "jdbc:mysql://localhost:3306/damb_tema11_teoria";
            Connection con = DriverManager.getConnection(url, "root", "");

            //los objetos Statment permiten ejecutar sentencias de sql en la bbdd
            Statement st = con.createStatement();

            //executeQuery -> ejecuta la sentencia sql y devuelve un objeto de tipo
            //ResultSet con los datos proporcionado por la bbdd
            //este metodo se utiliza para las sentencias tipo SELECT
            ResultSet rs = st.executeQuery("SELECT * FROM alumnos");

            //executeUpdate -> ejecuta la sentencia sql y devuelve un num de filas afectadas
            //este metodo se utiliza para las sentencias tipo CREATE, INSERT, UPDATE, DELETE
            int ar = st.executeUpdate("INSERT INTO alumnos (nombre, telefono, email) " +
                    "values ('Marcos', 8888, 'm@m.com')");

            //execute -> ejecute la sentencia sql, lo utilizamos cuando no sabemos que tipo de sentencia es
            //devuelve valor booleano
            //true -> si es select
            //false -> si modifica la base o tabla
            boolean res = st.execute("SELECT * FROM alumnos");

            //cuando ya no necesitamos la conexion de bbdd, se cierra
            con.close();


        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void ejemploSelect(){
        try {
            String url = "jdbc:mysql://localhost:3306/damb_tema11_teoria";
            Connection con = DriverManager.getConnection(url, "root", "");
            Statement st = con.createStatement();

            ResultSet rs = st.executeQuery("SELECT * FROM alumnos");

            while (rs.next()){
                int id = rs.getInt(1);
                String nombre = rs.getString("nombre");
                String telefono = rs.getString("telefono");
                String email = rs.getString("email");

                System.out.println(id + " " + nombre + " " + telefono + " " + email);
            }

            con.close();
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void ejemploInsert(){
        try {
            String url = "jdbc:mysql://localhost:3306/damb_tema11_teoria";
            Connection con = DriverManager.getConnection(url, "root", "");
            Statement st = con.createStatement();

            int ar = st.executeUpdate("INSERT INTO alumnos (nombre, telefono, email) " +
                    "values ('Marcos', 8888, 'm@m.com')");

            System.out.println("Filas afectadas: " + ar);
            con.close();

        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void sentenciasPreparadas(){
        try {
            String url = "jdbc:mysql://localhost:3306/damb_tema11_teoria";
            Connection con = DriverManager.getConnection(url, "root", "BlancyIsHere9877");
            PreparedStatement ps = con.prepareStatement("UPDATE alumnos SET telefono = ? WHERE id = ?");

            ps.setInt(1, 6666);
            ps.setInt(2, 1);
            ps.executeUpdate();

            ps.setInt(1, 3333);
            ps.setInt(2, 2);
            ps.executeUpdate();

            //SQL INJECTION
            Scanner sc = new Scanner(System.in);
            String nombre = sc.nextLine();
            String sql = "SELECT * FROM alumnos WHERE nombre ? " + nombre;

            con.close();

        }catch (Exception e){
            e.printStackTrace();
        }
    }
}