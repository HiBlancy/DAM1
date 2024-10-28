import java.util.InputMismatchException;
import java.util.Scanner;

public class Actividad10 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        while (true) {
            try {
                System.out.print("Dame un numero");
                int num = sc.nextInt();

                if (num >= 0) {
                    imprimePositivo(num);
                } else {
                    imprimeNegativo(num);
                }

                break; //terminar el bucle si no hay errores
            } catch (InputMismatchException e) {
                System.out.println("Numero incorrecto, dame uno entero");
                sc.nextLine();
            } catch (Exception e) {
                System.out.println(e.getMessage());
            }
        }
    }

    public static void imprimePositivo(int p) throws Exception {
        if (p < 0) {
            throw new Exception("El num: " + p + " es negativo.");
        }
        System.out.println("Valor positivo: " + p);
    }

    public static void imprimeNegativo(int n) throws Exception {
        if (n >= 0) {
            throw new Exception("El num: " + n + " no es negativo.");
        }
        System.out.println("Valor negativo: " + n);
    }
}