import java.util.Random;

public class Main {
    public static void main(String[] args) {
        Random rand = new Random();
        int [][] matrizNumeros = new int[5][8];

        for (int i = 0; i < matrizNumeros.length; i++){
            for(int j = 0; j < matrizNumeros[i].length; j++){
                matrizNumeros[i][j] = rand.nextInt(1, 50);
                System.out.print(matrizNumeros[i][j] + " ");
            }
            System.out.println();
        }
    }
}