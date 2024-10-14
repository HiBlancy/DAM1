import java.util.Scanner;

public class Actividad11 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Que edad tienes?");
        int edad = sc.nextInt();
        sc.nextLine();

        System.out.println("Que nivel de estudios tienes?");
        int nivelEstudios = sc.nextInt();
        sc.nextLine();

        System.out.println("Cuales son tus ingresos?");
        int ingresos = sc.nextInt();
        sc.nextLine();

        boolean resultado = edad >= 28 && nivelEstudios > 3|| edad < 30 && ingresos > 28000;
        System.out.println(resultado);
    }
}
