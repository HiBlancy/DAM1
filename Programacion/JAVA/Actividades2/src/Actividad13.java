import java.util.Scanner;

public class Actividad13 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        int num;

        do {
            System.out.print("Dame un num entero positivo");
            while (!sc.hasNextInt()) { //verificar si num es entero
                System.out.println("Error: Debes introducir un num entero.");
                sc.nextLine(); // Limpiar el buffer
                System.out.print("Dame un num entero positivo");
            }
            num = sc.nextInt();

            // Verificamos si el número es positivo
            if (num < 0) {
                System.out.println("Error el num debe ser positivo.");
            }

        } while (num < 0); //repetir hasta que el num sea positivo

        //calcular la suma de los 100 num siguientes
        int suma = 0;
        for (int i = num + 1; i <= num + 100; i++) {
            suma += i;
        }

        System.out.println("La suma de los 100 nums siguientes a " + num + " es: " + suma);
    }
}
