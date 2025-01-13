import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        double numeros [][] = new double[3][3];

        double sumaValores = 0;

        for (int i = 0; i < numeros.length; i++) {
            System.out.println("Valores de la " + (i + 1) + " fila");
            for (int j = 0; j < numeros[i].length; j++) {
                System.out.print("Valores de la " + (j + 1) + " columna");
                numeros[i][j] = sc.nextDouble();
                sumaValores = sumaValores + numeros[i][j];
                sc.nextLine();
            }
        }

        //Calcule la media de todos los valores
        // solo en las matrices legurales se puede obtener su cantidad de numeros de esta manera
        double mediaNum = sumaValores / numeros.length * numeros[0].length;

        double min = numeros[0][0];
        double max = numeros[0][0];

        double sumaDiDes = 0;
        double sumaDiAsc = 0;

        double sumaDiSup = 0;
        double sumaDiInf = 0;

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
        }

        //suma valores descentente
        for(int i = 0; i < numeros.length; i++){
            sumaDiDes += numeros[i][i];
        }

        //suma valores ascendentes
        for(int i = numeros.length - 1, j = 0; i >= 0; i--, j++){
                sumaDiAsc += numeros[i][j];
        }

        //Sumar los valores que están por encima de la diagonal descendente.
        for(int i = 0; i < numeros.length; i++){
            for(int j = 0; j < numeros[i].length; j++){
                //si el num de la columna es mayor que el num de la fila
                if(j > i){
                    sumaDiSup += numeros[i][j];
                }
            }
        }

        //Sumar los valores que están por debajo de la diagonal descendente.
        for(int i = 0; i < numeros.length; i++){
            for(int j = 0; j < numeros[i].length; j++){
                //si el num de la columna es menor que el num de la fila
                if(j < i){
                    sumaDiInf += numeros[i][j];
                }
            }
        }

        System.out.println("La media de todos los valores es: " + mediaNum);
        System.out.println("Num minimo: " + min);
        System.out.println("Num maximo: " + max);
        System.out.println("Suma valores diagonal descendente: " + sumaDiDes);
        System.out.println("Suma valores diagonal ascendente: " + sumaDiAsc);
        System.out.println("Suma valores diagonal superior descendiente: " + sumaDiSup);
        System.out.println("Suma valores diagonal inferior descendiente: " + sumaDiInf);
    }
}