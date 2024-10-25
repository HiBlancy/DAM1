import java.util.Scanner;

public class Actividad10 {
    public static void main(String[] args) {
        boolean preguntarNums = true;
        Scanner sc = new Scanner(System.in);

        do{
            System.out.println("Dame valores");
        } while (preguntarNums);
    }

    private static void  imprimePositivo(int p){

    }

    private static void imprimeNegativo(int n){

    }
}

/*• void imprimePositivo(int p): Imprime el valor p. Lanza una ‘Exception’ si p < 0
• void imprimeNegativo(int n): Imprime el valor n. Lanza una ‘Exception’ si p >= 0
• La función main para realizar pruebas. Puedes llamar a ambas funciones
varias veces con distintos valores, hacer un bucle para pedir valores por
 teclado y pasarlos a las funciones, etc. Maneja las posibles excepciones.
*/
