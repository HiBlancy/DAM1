import java.util.Scanner;

public class Actividad9 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        System.out.println("Dime un numero y te lo doy positivo simepre");
        int num1 = sc.nextInt();

        int valorAbsoluto = num1 >= 0 ? num1: num1 * -1;

        System.out.println("Numero final: "+ valorAbsoluto);
    }
}
