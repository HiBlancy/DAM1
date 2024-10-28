import java.util.InputMismatchException;
import java.util.Scanner;

public class Actividad8 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        try {
            System.out.print("Dame un valor entero");
            int A = sc.nextInt();
            sc.nextLine();
            System.out.println("Valor introducido: " + A);
        } catch (InputMismatchException e) {
            System.out.println("Valor incorrecto.");
        }
    }
}