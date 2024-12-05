import java.util.Scanner;

public class Actividad2 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime tu edad");
        int edad = sc.nextInt();

        System.out.println(esMayorEdad(edad));
    }

    private static boolean esMayorEdad(int a){
        if (a >= 18){
            return true;
        }
        else {
            return false;
        }
    }
}