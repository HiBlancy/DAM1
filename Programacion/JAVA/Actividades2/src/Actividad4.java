import java.util.Scanner;

public class Actividad4 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Ingrese 5 numeros y te digo si es capicua");

        for (int i = 0; i <= 5; i++) {
            System.out.println("Dame un numero");
            int num = sc.nextInt();
            sc.nextLine();
        }

    }
}
