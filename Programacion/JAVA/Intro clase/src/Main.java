import java.util.Scanner; //se importa para poder ingresar valores por consola

public class Main {
    public static void main(String[] args) {
        //Por convenio las constantes se les nombra todo en mayusculas
        final int ANNO_DE_NACIMIENTO = 2000; //const = final en JAVA
        //ANNO_DE_NACIMIENTO = 1997;

        //Diferencias entre string y char en las comillas
        String nombre = "blancy";
        char caracter = 'a';

        //Uno se declara y el otro de declara y se inicializa
        int numero;
        numero = 45;
        int numero2 = 67;

        int suma = numero;
        suma = suma + numero2;

        int contador = 0;
        contador++;

        //Operador ternario ->  comparacion ? verdadero : falso;
        String tamano = numero > 100 ? "Es mas grande" : "Es mas peque";

        //mensaje en pantalla
        //println -> muestra el texto y hace un salto en linea, como un enter
        System.out.println("Hello World! " + tamano);
        //print -> sin es salto de linea
        System.out.print(contador);

        System.out.println();

        //entrada de datos por conola
        //es necesario crear un objeto tipo scanner
        Scanner sc = new Scanner(System.in);
        System.out.println("como te llamas?");
        String nombree = sc.nextLine();
        sc.nextLine();
        System.out.println("cual es tu num telf?");
        int telefono = sc.nextInt();
        sc.nextLine();
        System.out.println("donde vives?"); //a este valor no llega en necesario tener sc.nextLine(); para limpiar el buffer
        String direccion = sc.nextLine();

        System.out.print("tu nombre es: " + nombree + " tu tfl es: " + telefono + " tu direccion es: " + direccion);
    }
}
