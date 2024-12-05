import java.util.InputMismatchException;
import java.util.Scanner;

public class Actividad10 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.print("Dame un numero");
        int num = sc.nextInt();
        sc.nextLine();
        imprimePositivo(num);
        imprimeNegativo(num);
    }

    public static void imprimePositivo(int p) {
        try{
            if (p >= 0) {
                System.out.println("El num: " + p + " es positivo");
            }else{
                throw new Exception("el num es negativo");
            }
        } catch (Exception e) {
            System.out.println(e.getMessage());
        }
    }
    public static void imprimeNegativo(int n) {
        try{
            if (n < 0) {
                System.out.println("El num: " + n + " es negativo");
            }else{
                throw new Exception("el num es positivo");
            }
        } catch (Exception e) {
            System.out.println(e.getMessage());
        }
    }
}