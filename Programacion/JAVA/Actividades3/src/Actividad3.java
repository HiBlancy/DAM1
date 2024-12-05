import java.util.Scanner;

public class Actividad3 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dame 5 precios y te doy su precio con iva");

        for (int i = 0; i <= 5; i++){
            double precio = sc.nextDouble();
            sc.nextLine();
            System.out.println(precioIva(precio));
        }
    }
    private static double precioIva (double precio)
    {
        return precio * 1.21;
    }
}
