import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        double[][] notas = new double[4][5];

        for (int i = 0; i < notas.length; i++) {
            System.out.println("Notas del alumno " + (i + 1));
            for (int j = 0; j < notas[j].length; j++) {
                System.out.print("Asignatura " + (j + 1));
                notas[i][j] = sc.nextDouble();
                sc.nextLine();
            }
        }

        for (int i = 0; i < notas[i].length; i++) {
            double suma = 0;
            double min = notas[i][0];
            double max = notas[i][0];

            for (int j = 0; j < notas[j].length; j++) {
                double nota = notas[i][j];
                suma += nota;

                if (nota < min) {
                    min = nota;
                }
                if (nota > max) {
                    max = nota;
                }
            }

            double media = suma / notas[i].length;

            System.out.println("Alumno " + (i + 1) + ":");
            System.out.println("Nota minima: " + min);
            System.out.println("Nota maxima: " + max);
            System.out.println("Nota media: " + media);
        }
    }
}