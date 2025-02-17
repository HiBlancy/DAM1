import java.util.Locale;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        String textoOrg = sc.nextLine();
        String textoCod = menajeCodif(textoOrg);

        System.out.printf("Mensaje codificado " + textoCod);

    }

    public static String menajeCodif(String textoOrg){
        String textoMayus = textoOrg.toUpperCase();
        char[] caracteres = textoMayus.toCharArray();
        char nuevoChar;

        for (Character c: caracteres){
            if(c == 'Z'){
                nuevoChar = 'A';
            } else if (c == '9'){
                nuevoChar = '0';
            }else {
                nuevoChar = (char) (c + 1);
            }
        }
        return c;
    }
}