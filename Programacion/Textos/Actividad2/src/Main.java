import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.printf("Dame telefono");
        String telefono = sc.nextLine();

        String primeraParte = "(" + telefono.substring(0, 2) + ")-";
        String segundaParte = telefono.charAt(3) + "-";
        String terceraParte = telefono.substring(4);

        System.out.printf(primeraParte + segundaParte + terceraParte);
    }
}