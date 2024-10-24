import java.util.Scanner;

public class Actividad6 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dame un num y te doy su tabla");
        int num = sc.nextInt();
        sc.nextLine();

        System.out.println("Tabla de: " + num);
        for (int i = 1; i <= 10; i++){
            System.out.println(i + " * " + num + " = " + i * num);
        }
    }
}
