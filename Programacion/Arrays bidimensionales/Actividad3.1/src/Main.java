import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        double numeros [][] = new double[3][3];

        double sumaValores = 0;

        for (int i = 0; i < 3; i++) {
            System.out.println("Valores de la " + (i + 1) + " fila");
            for (int j = 0; j < 3; j++) {
                System.out.print("Valores de la " + (j + 1) + " columna");
                numeros[i][j] = sc.nextDouble();
                sumaValores = sumaValores + numeros[i][j];
                sc.nextLine();
            }
        }

        //Calcule la media de todos los valores
        double mediaNum = sumaValores / 9;

        double min = numeros[0][0];
        double max = numeros[0][0];

        double sumaDiDes = 0;
        double sumaDiAsc = 0;

        //Calcule el valor mínimo y el máximo de todos los valores
        for (int i = 0; i < 3; i++) {
            for (int j = 0; j < 3; j++) {
                double nums = numeros[i][j];

                if (nums < min) {
                    min = nums;
                }
                if (nums > max) {
                    max = nums;
                }
            }

            sumaDiDes = numeros[0][0] + numeros[1][1] + numeros[2][2];
            sumaDiAsc = numeros[0][2] + numeros[1][1] + numeros[2][0];
        }

        System.out.println("La media de todos los valores es: " + mediaNum);
        System.out.println("Num minimo: " + min);
        System.out.println("Num maximo: " + max);
        System.out.println("Suma valores diagonal descendente: " + sumaDiDes);
        System.out.println("Suma valores diagonal ascendente: " + sumaDiAsc);

        /*
• Sumar los valores que están por encima de la diagonal descendente.
 • Sumar los valores que están por debajo de la diagonal descendente.
*/
    }
}