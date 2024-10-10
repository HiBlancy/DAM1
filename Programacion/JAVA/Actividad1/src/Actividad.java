import java.util.Scanner;
public class Actividad {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime dolares y te lo paso a euros");
        float dolares = sc.nextFloat();

        float eurosADolares = 1.09f;
        float resultado = dolares / eurosADolares;

        System.out.println("Tu conversion es: " + resultado);
    }
}