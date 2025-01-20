import java.util.ArrayList;
import java.util.Random;

import static java.lang.Math.random;

public class Main {
    public static void main(String[] args) {
        Random random = new Random();

        int[] numeros = new int[100];
        for(int i = 0; i < numeros.length; i++){
            numeros[i] = random.math(0,100);
        }
    }
}