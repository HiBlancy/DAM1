import java.util.Scanner;

public class Actividad7y13 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime dolares y te lo paso a euros");
        double dolares = sc.nextDouble();

        double resultado = dolares / 1.09;

        System.out.println("Tu conversion es: " + resultado);
    }
}
