import java.util.InputMismatchException;
import java.util.Scanner;

public class Actividad9 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        try {
            System.out.print("Introduce el valor de A");
            int A = sc.nextInt();
            sc.nextLine();

            System.out.print("Introduce el valor de B");
            int B = sc.nextInt();
            sc.nextLine();

            int resultado = A / B;
            System.out.println("Resultado: " + resultado);

        } catch (InputMismatchException e) {
            System.out.println("Uno o ambos valores introducidos no son enteros");
        } catch (ArithmeticException e) {
            System.out.println("No se puede dividir entre cero");
        }
    }
}
