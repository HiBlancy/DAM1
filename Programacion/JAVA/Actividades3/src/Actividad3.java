import java.util.Scanner;

public class Actividad3 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dame 5 precios y te doy su precio con iva");
        double precio1 = sc.nextDouble();
        sc.nextLine();
        double precio2 = sc.nextDouble();
        sc.nextLine();
        double precio3 = sc.nextDouble();
        sc.nextLine();
        double precio4 = sc.nextDouble();
        sc.nextLine();
        double precio5 = sc.nextDouble();
        sc.nextLine();

        System.out.println(precioIva(precio1));
        System.out.println(precioIva(precio2));
        System.out.println(precioIva(precio3));
        System.out.println(precioIva(precio4));
        System.out.println(precioIva(precio5));
    }
    private static double precioIva (double precio)
    {
        return precio * 0.21;
    }
}
