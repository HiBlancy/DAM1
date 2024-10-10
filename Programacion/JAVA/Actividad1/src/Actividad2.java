import java.util.Scanner;
public class Actividad2 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);

        System.out.println("Dime un numero");
        int num1 = sc.nextInt();
        System.out.println("Dime otro numero");
        int num2 = sc.nextInt();

        String numMasGrande = num1 > num2 ? "1r numero es mas grande" : "2n num es mas grande";

        System.out.println(numMasGrande);
    }
}