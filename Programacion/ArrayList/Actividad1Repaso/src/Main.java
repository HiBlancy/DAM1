import java.util.ArrayList;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        ArrayList <Integer> nums = new ArrayList<>();
        int suma = 0;
        int numero = 0;

        System.out.println("Dime numeors (-99 para finalizar)");

        while (true){
            numero = sc.nextInt();
            sc.nextLine();

            if (numero == -99){
                break;
            }
            nums.add(numero);
            suma += numero;
        }

        double media = suma / nums.size();

        int mayoresQueMedia = 0;
        for (int num : nums) {
            if (num > media) {
                mayoresQueMedia++;
            }
        }

        System.out.println("Se han leido " + nums.size() + " cantidad de numeros");
        System.out.println("La suma es de " + suma);
        System.out.println("La media es de " + media);
        System.out.println("Mayor que la media " + mayoresQueMedia);
    }
}