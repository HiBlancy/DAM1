import java.util.Scanner;

public class Actividad10 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        System.out.println("Dime un numero");
        int num1 = sc.nextInt();

        System.out.println("Dime otro numero");
        int num2 = sc.nextInt();

        String numMasGrande = num1 < num2 ? "2n num mas grande" : "1r num mas grande";

        System.out.println(numMasGrande);
    }
}
