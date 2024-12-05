import java.util.Scanner;

public class Actividad4 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dame un numero");
        int num1 = sc.nextInt();
        sc.nextLine();

        System.out.println("dame otro numero");
        int num2 = sc.nextInt();
        sc.nextLine();

        System.out.println("dame ultimo numero");
        int num3 = sc.nextInt();
        sc.nextLine();

        System.out.println(ComparaNums(num1, ComparaNums(num2, num3)));
    }
    public static int ComparaNums(int num1, int num2){
        if (num1 > num2) {
            return num1;
        } else {
            return num2;
        }
    }
}
