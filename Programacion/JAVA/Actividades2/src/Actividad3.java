import java.util.Scanner;

public class Actividad3 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Tu primera nota");
        int nota1 = sc.nextInt();
        sc.nextLine();

        System.out.println("Tu segunda nota");
        int nota2 = sc.nextInt();
        sc.nextLine();

        int mediaNota = (nota1 + nota2) / 2;

        if (mediaNota >= 5) {
            System.out.println("Aprobado, tu nota es:" + mediaNota);
        }
        else{
            System.out.println("Cual ha sido el resultado de la recuperacion? apto / no apto");
            String resultado = sc.nextLine();
            if (resultado.equals("apto")) {
                mediaNota = 5;
                System.out.println("Aprobado, tu nota es: " + mediaNota);
            }
            else{
                System.out.println("Suspenso, tu nota es: " + mediaNota);
            }
        }
    }
}
