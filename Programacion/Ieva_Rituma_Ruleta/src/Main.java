import java.util.Scanner;

public class Main {
    public static void main(String[] args){
        Scanner sc = new Scanner(System.in);

        String[] colores = new String[37]; // 0 a 36
        for (int i = 1; i <= 36; i++) {
            if (i == 1 || i == 3 || i == 5 || i == 7 || i == 9 || i == 12 || i == 14 || i == 16 || i == 18 ||
                    i == 19 || i == 21 || i == 23 || i == 25 || i == 27 || i == 30 || i == 32 || i == 34 || i == 36) {
                colores[i] = "ROJO";
            } else {
                colores[i] = "NEGRO";
            }
        }
        colores[0] = "VERDE";
    }

    /*Utilizar un menu para seleccionar que tipo de apuesta se va a realizar
    * todo: hacer que se apueste tambien dinero en la misma funcion?*/
    public static int menu(){
        Scanner sc = new Scanner(System.in);

        System.out.println("Inicio del juego, a que apuestas");
        System.out.println("1. Color (ROJO/NEGRO)");
        System.out.println("2. Par o impar");
        System.out.println("3. Numero (0-36)");

        int op = sc.nextInt();
        sc.nextLine();

        return op;
    }
}