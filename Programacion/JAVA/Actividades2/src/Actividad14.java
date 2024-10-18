import java.util.Scanner;

public class Actividad14 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el num de la piramide");
        int num = sc.nextInt();
        sc.nextLine();

        for (int i = 1; i <= num; i++) {
            // nums ascendentes
            for (int j = 1; j <= i; j++) {
                System.out.print(j);
            }
            // nums descendentes
            for (int j = i - 1; j >= 1; j--) {
                System.out.print(j);
            }
            System.out.println(); //salto de línea para la siguiente fila
        }
    }
}
