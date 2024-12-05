import java.util.Scanner;

public class Actividad8 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        System.out.println("Dime el precio");
        double baseImponible = sc.nextDouble();

        double total = baseImponible * 1.21;

        System.out.println("Total de factura es: " + total);

    }
}
