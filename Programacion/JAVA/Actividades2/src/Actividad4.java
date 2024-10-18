import java.util.Scanner;

public class Actividad4 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime num1");
        int num1 = sc.nextInt();
        sc.nextLine();
        System.out.println("Dime num2");
        int num2 = sc.nextInt();
        sc.nextLine();
        System.out.println("Dime num3");
        int num3 = sc.nextInt();
        sc.nextLine();
        System.out.println("Dime num4");
        int num4 = sc.nextInt();
        sc.nextLine();
        System.out.println("Dime num5");
        int num5 = sc.nextInt();
        sc.nextLine();
        if(num5 != 0){
            if (num1 == num5 && num2 == num4){
                System.out.println("Tu numero es capicua");
            }
            else{
                System.out.println("Tu numero no es capicua");
            }
        } else if (num4 != 0) {
            if (num1 == num4 && num2 == num3){
                System.out.println("Tu numero es capicua");
            }
            else{
                System.out.println("Tu numero no es capicua");
            }
        } else if (num3 != 0) {
            if (num1 == num3){
                System.out.println("Tu numero es capicua");
            }
            else{
             System.out.println("Tu numero no es capicua");
            }
        }else if (num2 != 0) {
            if (num1 == num2) {
                System.out.println("Tu numero es capicua");
            } else {
                System.out.println("Tu numero no es capicua");
            }
        }
    }
}
