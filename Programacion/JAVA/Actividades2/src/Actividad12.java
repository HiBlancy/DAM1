import java.util.Scanner;

public class Actividad12 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.print("Introduce un numero ¡");
        int num = sc.nextInt();
        sc.nextLine();

        int contador = 0;
        if (num == 0) {
            contador = 1;
        } else {
            while (num != 0) {
                num /= 10; //?
                contador++;
            }
        }
        System.out.println("El num: " + num + " tiene -> " + contador + " digitos");
    }
}