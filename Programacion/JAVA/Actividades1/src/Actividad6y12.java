import java.util.Scanner;

public class Actividad6y12 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime euros y te lo paso a dolares");
        double euros = sc.nextDouble();

        double resultado = euros * 1.09;

        System.out.println("Tu conversion es: " + resultado);
    }
}
