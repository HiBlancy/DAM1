import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        double[][] notas = new double[4][5];

        for (int i = 0; i < 4; i++) {
            System.out.println("Introduce las notas para el " + "Alumno " + (i + 1) + ":");
            for (int j = 0; j < 5; j++) {
                System.out.print("  Asignatura " + (j + 1) + ": ");
                notas[i][j] = sc.nextDouble();
            }
        }

        // Procesar las notas para cada alumno
        for (int i = 0; i < 4; i++) {
            double suma = 0;
            double min = notas[i][0]; // Inicializamos con el primer elemento de la fila
            double max = notas[i][0]; // Inicializamos con el primer elemento de la fila

            for (int j = 0; j < 5; j++) {
                double nota = notas[i][j];
                suma += nota;

                if (nota < min) {
                    min = nota;
                }
                if (nota > max) {
                    max = nota;
                }
            }

            double media = suma / 5;

            // Mostrar resultados para cada alumno
            System.out.println("Alumno " + (i + 1) + ":");
            System.out.println("  Nota mínima: " + min);
            System.out.println("  Nota máxima: " + max);
            System.out.println("  Nota media: " + media);
        }
    }
}