import java.util.Scanner;

public class Actividad15 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime num y te lo do al reves");
        String numero = sc.nextLine(); //num como cadena de texto

        //invertir el num usando un bucle
        String numeroAlReves = "";
        for (int i = numero.length() - 1; i >= 0; i--) {
            numeroAlReves += numero.charAt(i); //concatenar los caracteres al revés
        }

        System.out.println("El número al revés es: " + numeroAlReves);


    }
}
