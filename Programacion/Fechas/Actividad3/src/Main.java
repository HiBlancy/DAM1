import java.time.LocalDate;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime la fecha a modificar");
        LocalDate fecha = LocalDate.parse(sc.nextLine());
        System.out.println("Dime los dias a modificar");
        int dias = sc.nextInt();
        sc.nextLine();

        fecha = modificarFecha(fecha, dias);
        System.out.println(fecha);
    }

    public static LocalDate modificarFecha(LocalDate fecha, int dias){
        return fecha.plusDays(dias);
    }
}