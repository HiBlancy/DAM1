import java.util.Scanner;
public class Actividad15 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        System.out.println("Introduce la nota del primer examen");
        double nota1 = sc.nextDouble();
        sc.nextLine();

        System.out.println("Que nota quieres sacar en el trimestre?");
        double notaDeseada = sc.nextDouble();
        sc.nextLine();

        double nota2 = ((notaDeseada * 100) - (nota1 * 40)) / 60;

        System.out.println("Para tener un " + notaDeseada + "necesitas sacar un " + nota2);
    }
}