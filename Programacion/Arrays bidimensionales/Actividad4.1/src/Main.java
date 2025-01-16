import java.sql.SQLOutput;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        String[][] nombre = {
                {"KitKat", "Chicles de fresa", "Lacasitos", "Palotes"},
                {"Kinder Bueno", "Bolsa variada Haribo", "Chetoos", "Twix"},
                {"Kinder Choco", "M&M'S", "Papa Delta", "Chicles de menta"},
                {"Chicles Sandia", "Crunch", "Milkybar", "KitKat Blanco"} };

        double[][] precio = {
                {1.1, 0.8, 1.5, 0.9},
                {1.8, 1, 1.2, 1},
                {1.8, 1.3, 1.2, 0.8},
                {1.5, 1.1, 1.1, 1.1}
        };

        //Rellenar la array con valorea, también se puede hacer manualmente
        int [][] cantidad = crearMatrizCantidad();

        double totalGanancias = 0;

        int opcion;
        do{
            opcion = menu();

            switch (opcion){
                case 1:
                    totalGanancias += pedirGolosinas(nombre, precio, cantidad);
                    break;
                case 2:
                    mostrarGolosinas(nombre, precio);
                    break;
                case 3:
                    rellenarGolosinas(cantidad);
                    break;
                case 4:
                    System.out.printf("Total ganancias: " + totalGanancias);
                    System.out.printf("Hasta luego");
                    break;
                default:
                    System.out.printf("Opcion incorrecta");
                    break;
            }
        }
        while(opcion != 4);
    }

    //Matriz que crea enteros, la rellena y la devuelve
    private static int[][] crearMatrizCantidad(){
        int[][] matriz = new int[4][4];

        for (int i = 0; i < matriz.length; i++){
            for (int j = 0; j < matriz[i].length; j++){
                matriz[i][j] = 5;
            }
        }

        return matriz;
    }

    public static int menu(){
        Scanner sc = new Scanner(System.in);
        System.out.printf("Que quieres hacer?");
        System.out.printf("1. Comprar golosinas");
        System.out.printf("2. Mostrar golosinas");
        System.out.printf("3. Rellenar golosinas");
        System.out.printf("4. Apagar máquina");
        int op = sc.nextInt();
        sc.nextLine();
        return op;
    }

    public static double pedirGolosinas (String[][] nombres, double[][] precios, int[][] cantidades){
        int[] pos = pedirCodigo();
        int fila = pos[0];
        int columna = pos [1];

        //Acceder a la posicion de la matriz
        if(cantidades[pos[0]][pos[1]] <= 0){
            System.out.printf("No quedan " + nombres[pos[0]][pos[1]]);
        }else{
            int cantidad = pedirCantidad();

            //Comprobar stock
            if(cantidades[fila][columna] < cantidad){
                System.out.printf("No quedan tantos" + nombres[pos[0]][pos[1]]);
            }else{
                cantidades[fila][columna] -= cantidad;
                return precios[fila][columna] * cantidad;
            }
        }
        return 0;
    }

    public static int[] pedirCodigo(){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el codigo de la golosina");
        int codigo = sc.nextInt();
        sc.nextLine();

        //Array para poder devolver los 2 valores de la posicion en la matriz
        //Asumimos que fila va a estar en la posicion 0 y columna va a estar en la posicion 1 del array
        int[] posicion = new int[2];
        posicion[0] = codigo / 10;
        posicion[1] = codigo % 10;

        return posicion;
    }

    private static int pedirCantidad(){
        Scanner sc = new Scanner(System.in);
        System.out.printf("Dime la cantidad");
        int cantidad = sc.nextInt();
        sc.nextLine();
        return cantidad;
    }

    public static void mostrarGolosinas(String[][] nombres, double [][] precios){
        System.out.printf("----GOLOSINAS----")
        for (int i = 0; i < nombres.length; i++){
            for (int j = 0; j < nombres[i].length; j++){
                System.out.printf("Nombre " + nombres[i][j]);
                System.out.printf("Precio " + precios[i][j]);
                System.out.printf(i +  "" + j);
                System.out.printf("-----------------");
            }
        }
    }

    public static boolean rellenarGolosinas(int[][] cantidades){
        if(!autorizar()){
            System.out.printf("Esta accion solo la puede realizar un tecnico");
        }else{
            int[] pos = pedirCodigo();
            int cantidad = pedirCantidad();

            cantidades[pos[0]][pos[1]] += cantidad;
        }
    }

    public static boolean autorizar(){
        Scanner sc = new Scanner(System.in);
        String contra = "Maquina2021";

        System.out.printf("Dime la contra");
        String intento = sc.nextLine();

        if(intento.equals(contra)){
            return true;
        }
        else{
            return false;
        }
    }
}