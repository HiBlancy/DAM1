import java.util.Locale;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.printf("Dime el mensaje");
        String textoOrg = sc.nextLine();

        textoOrg = textoOrg.toUpperCase();

        char[] caracteres = textoOrg.toCharArray();
        String textoCod = "";

        //hay que poner char, castearlo, para que no devuelva el numero
        for(char c: caracteres){
            if(c == 'Z'){
                c = 'A';
            } else if(c == '9'){
                c = 0;
            }else{
                c = (char)(c + 1);
            }
            textoCod = textoCod + c;
        }
        System.out.printf("Mensaje codificado " + textoCod);

    }
}