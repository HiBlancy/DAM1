import java.util.Scanner;

public class Actividad2y4 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        System.out.println("Como te llamas?");
        String nombre = sc.nextLine();

        System.out.println("cual es tu telefono?");
        int telefono = sc.nextInt();
        sc.nextLine(); //limpiar el buffer

        System.out.println("donde vives?");
        String direccion = sc.nextLine();

        System.out.println("tu nombre es: " + nombre + " tu telefono es "+ telefono+ " y vives en " + direccion);
    }
}