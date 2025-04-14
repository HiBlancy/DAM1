import models.Departamento;

import java.net.ConnectException;
import java.net.DatagramPacket;
import java.sql.Connection;
import java.sql.DriverManager;
import java.sql.PreparedStatement;
import java.sql.ResultSet;
import java.util.ArrayList;
import java.util.Scanner;

public class Main {
    private static Scanner sc = new Scanner(System.in);

    public static void main(String[] args) {
        //crearDepartamenteo("RRHH", 50, "edificio");
        //crearDepartamenteObjeto(new Departamento(60, "IT", "Madrid"));

        /*ArrayList<Departamento> deps = getAllDepartamentos();
        for (Departamento d : deps){
            System.out.println(d);
        }*/

        /*Departamento d = getDepartamentoByNum(10);
        if (d != null){
            System.out.println(d);
        }*/

        //Departamento dep = new Departamento(10, "Programm" , "Barcelona");
        //actualizarDepartamente(dep);

        //eliminarDepartamento(10);

        /*int ar = eliminarDept(20);
        if (ar != 1){
            System.out.println("No se ha podido eliminar");
        }else {
            System.out.println("dept eliminado");
        }*/
    }


    private static Connection crearConexion(){
        try {
            String url = "jdbc:mysql://localhost:3306/actividad1";
            return DriverManager.getConnection(url, "root", "BlancyIsHere9877");

        }catch (Exception e){
            e.printStackTrace();
            return null;
        }
    }

    private static void crearDepartamenteo(String nombre, int numero, String localidad){
        try {
            Connection conn = crearConexion();
            PreparedStatement ps = conn.prepareStatement("INSERT INTO DEPT VALUES (?, ?, ?)");

            ps.setInt(1, numero);
            ps.setString(2, nombre);
            ps.setString(3, localidad);
            int ar = ps.executeUpdate();

            if(ar == 1){
                System.out.println("Departamente creado");
            }else {
                System.out.println("No se ha podido crear el departamento");
            }

            conn.close();
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void crearDepartamenteObjeto(Departamento departamento){
        try{
            Connection conn = crearConexion();
            PreparedStatement ps = conn.prepareStatement("INSERT INTO DEPT VALUES (?, ?, ?)");

            ps.setInt(1, departamento.getNumero());
            ps.setString(2, departamento.getNombre());
            ps.setString(3, departamento.getLocalidad());

            int ar = ps. executeUpdate();

            if(ar == 1){
                System.out.println("Departamente creado");
            }else {
                System.out.println("No se ha podido crear el departamento");
            }
            conn.close();

        }catch (Exception ex){
            ex.printStackTrace();;
        }
    }

    private static ArrayList<Departamento> getAllDepartamentos(){
        try {
            ArrayList<Departamento> departamentos = new ArrayList<>();
            Connection conn = crearConexion();
            PreparedStatement ps = conn.prepareStatement("SELECT * FROM DEPT");
            ResultSet rs = ps.executeQuery();

            while (rs.next()){
                int num = rs.getInt("DEPTNO");
                String nombre = rs.getString("DNAME");
                String localidad = rs.getString("LOC");
                departamentos.add(new Departamento(num, nombre, localidad));
            }

            conn.close();
            return departamentos;
        }catch (Exception e){
            e.printStackTrace();
            return null;
        }
    }

    private static Departamento getDepartamentoByNum(int num){
        try {
            Connection conn = crearConexion();
            PreparedStatement ps = conn.prepareStatement("SELECT * FROM DEPT WHERE DEPTNP = ?");

            ps.setInt(1, num);

            ResultSet rs = ps.executeQuery();

            if (!rs.next()){
                System.out.println("No existe dep con ese numero");
                return null;
            }else {
                String nombre = rs.getString("DNAME");
                String localidad = rs.getString("LOC");
                return new Departamento(num, nombre, localidad);
            }
            conn.close();

        }catch (Exception e){
            e.printStackTrace();
            return null;
        }
    }

    private static void actualizarDepartamente (Departamento dep){
        try {
            Connection conn = crearConexion();
            PreparedStatement ps = conn.prepareStatement("UPDATE DEPT SET DNAME = ?, LOC = ? WHERE DEPTNO = ?");

            ps.setString(1, dep.getNombre());
            ps.setString(2, dep.getLocalidad());
            ps.setInt(3, dep.getNumero());

            int ar = ps.executeUpdate();

            if (ar == 1){
                System.out.println("Filas afectadas " + ar);
            }else {
                System.out.println("No existe departamente con ese numero");
            }

            conn.close();
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void eliminarDepartamento(int num){
        try {
            Connection conn = crearConexion();
            PreparedStatement ps = conn.prepareStatement("DELETE FROM DEPT WHERE DEPTNO = ?");

            ps.setInt(1, num);
            int ar = ps.executeUpdate();

            if (ar == 1){
                System.out.println("Se ha eliminado el departamenteo");
            }else {
                System.out.println("No existe dept con ese numero");
            }

            conn.close();
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static int eliminarDept(int num){
        try {
            Connection conn = crearConexion();
            PreparedStatement ps = conn.prepareStatement("DELETE FROM DEPT WHERE DEPTNO = ?");

            ps.setInt(1, num);
            conn.close();

            return ps.executeUpdate();
        }catch (Exception e){
            e.printStackTrace();
            return -1;
        }
    }
}