import java.util.Arrays;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.printf("Dame una cadena de texto");
        String texto = (sc.nextLine());

        String[] palabras = texto.split(" ");
        System.out.println("La frase tiene " + palabras.length + palabras);

        int espacios = 1;
        char[] caracteres = texto.toCharArray();
        for(char c: caracteres){
            if (c == ' '){
                espacios++;
            }
        }
        System.out.println("La frase tiene " + espacios + palabras);
    }
}