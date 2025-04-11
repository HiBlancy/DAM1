import java.sql.*;

public class Main {
    public static void main(String[] args) {
        Select();
        Insert();
    }

    private static void Select(){
        try {
            String url = "jdbc:mysql://localhost:3306/actividad1";
            Connection con = DriverManager.getConnection(url, "root", "BlancyIsHere9877");
            Statement st = con.createStatement();

            ResultSet rs = st.executeQuery("SELECT DEPTNO, DNAME  FROM DEPT");

            while (rs.next()){
                int id = rs.getInt(1);
                int numero = rs.getInt("DEPTNO");
                String nombre = rs.getString("DNAME");

                System.out.println(id + " " + nombre);
            }

            con.close();
        }catch (Exception e){
            e.printStackTrace();
        }
    }

    private static void Insert(){
        try {
            String url = "jdbc:mysql://localhost:3306/actividad1";
            Connection con = DriverManager.getConnection(url, "root", "BlancyIsHere9877");
            PreparedStatement ps = con.prepareStatement("UPDATE DEPT SET DNAME = ? WHERE DEPTNO = ?");

            ps.setString(1, "Nuevos");
            ps.setInt(2, 10);
            int ar = ps.executeUpdate();

            System.out.println("Filas afectadas: " + ar);

            con.close();

        }catch (Exception e){
            e.printStackTrace();
        }
    }
}