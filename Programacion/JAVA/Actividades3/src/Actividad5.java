import java.util.Scanner;

public class Actividad5 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dame el valor sin descuento");
        double precioSin = sc.nextDouble();
        sc.nextLine();

        System.out.println("Dame el valor con el descuento");
        double precioCon = sc.nextDouble();
        sc.nextLine();

        System.out.println(CalcularDescuento(precioSin, precioCon));
    }
    public static double CalcularDescuento (double num1, double num2){
        double descuento = num1 - num2;
        return (descuento / num1) * 100;
    }
}
