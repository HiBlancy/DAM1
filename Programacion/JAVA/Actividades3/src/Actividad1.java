import java.util.Scanner;

public class Actividad1 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dame dos numeros y te los multiplico");
        double num1 = sc.nextDouble();
        sc.nextLine();
        double num2 = sc.nextDouble();

        System.out.println(multiplicacion(num1, num2));
    }
    private static double multiplicacion(double a, double b){
        return a * b;
    }

}