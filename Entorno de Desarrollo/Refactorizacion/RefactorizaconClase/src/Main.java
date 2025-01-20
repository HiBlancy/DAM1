//comentarios, quien lo ha hecho y empresa...

//revisar siempre los imports para ver los que se usan y no
import java.util.Scanner;

public class Main {
    //Generar el scanner solo una vez, esta es estatica

    private static Scanner leer;
    private static int [] edades;
    static {
        leer = new Scanner(System.in);
        edades = new int[10];
    }


    public static void main(String[] args) {
        leer.nextLine();

        //declarar varias variables en lienas por separado para facilitar la lectura:
        int canitad = 0;
        int edad = 10;
        //se inicializar cuanto antes mejor, aunque su valor sea 0
        //generarlo lo mas especificas posible

        //inicia minuscula y cada palabra se separa con mayuscula
        String nombreConVariasPalabras;

        //Numeros contsatnte siempre en mayusuclas y separado por guion
        final int NUMERO_CONSTANTE = 20;

        double pI = 0;
        double pF = 0;
        double iva = 0.21;

        pF = pI + (pI * iva);

        //if con una linea funciona sin llaves, aunque es recomendable
        // todas las funciones de este estilo pueden no llevar llaves si tienen 1 linea
        if (pF == 100){

        }

        //Los textos largos en un System.out.println separarlos a lineas mas cortas par facilitiar su lectura
        // asegurar que tenga los espacios, para la facilidad de legiblidad
        if (edades[0] == edad &&
                pF != pI ||
                NUMERO_CONSTANTE == 20 &&
                        edad == 30) {}
    }

    public static void refactorizar(){
        //El objtivo de refactorizar es que el programa siga funcionando de la misma manera sin
        // afectar a su funcionamiento, siendo mas legible.

        //Evitar codigo duplicado, crear metodos e ir llamandolos cuando son necesarios, con esto
        // ahorras lineas
    }
}