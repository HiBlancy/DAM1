import java.util.Scanner;
public class Actividad14 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        int precio = 25;

        System.out.println("Dime la base imponible");
        Double baseImponible = sc.nextDouble();
        sc.nextLine();

        System.out.println("Introduzca el tipo de IVA (general o reducido)");
        String tipoIVA = sc.nextLine();

        System.out.println("Introduzca el código promocional (mitad o nopro)");
        String tipoDescuento = sc.nextLine();

        Double precioIVA = tipoIVA.equals("general") ? baseImponible * 0.21 : baseImponible * 0.1;

        System.out.println("La base imponible: " + baseImponible);
        System.out.println("IVA: " + precioIVA);

        double precioConIVA = baseImponible + precioIVA;
        System.out.println("precio con IVA " + precioConIVA);

        Double valorPromocion = tipoDescuento.equals("mitad") ? precioConIVA * 0.5 : 0;
        double resultado = precioConIVA - valorPromocion;
        System.out.println("Valor promocion: " + valorPromocion);
        System.out.println("Precio final: " + resultado);
    }
}