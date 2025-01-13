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

        int [][] cantidad = {
                {5, 5, 5, 5},
                {5, 5, 5, 5},
                {5, 5, 5, 5}
        };

        int opcion = 0;
        do{
            opcion = menu();

            switch (opcion){
                case 1:
                    comprar(nombre, precio, cantidad);
                    break;
                case 2:
                    mostrar(nombre, cantidad);
                    break;
                case 3:
                    rellenar(nombre, cantidad);
                    break;
                case 4:
                    System.out.printf("Hasta luego");
                    break;
                default:
                    System.out.printf("Opcion incorrecta");
                    break;
            }
        }
        while(opcion != 4);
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

    public static void comprar(String nombre[][], double precio [][], int cantidad[][]){
        Scanner sc = new Scanner(System.in);
        System.out.println("Introduce la fila de la golosina (0-3)");
        int fila = sc.nextInt();
        System.out.println("Introduce la columna de la golosina (0-3)");
        int columna = sc.nextInt();

        if (fila >= 0 && fila < nombre.length && columna >= 0 && columna < nombre[0].length) {
            if (cantidad[fila][columna] > 0) {
                System.out.printf("Has comprado " + nombre[fila][columna] +" por " + precio[fila][columna] + "€");
                cantidad[fila][columna]--;
            } else {
                System.out.println("Lo siento, esa golosina esta agotada");
            }
        } else {
            System.out.println("Selección incorrecta");
        }
    }

    public static void mostrar(String nombre[][], int cantidad[][]){

    }

    public static void rellenar(String nombre[][], int cantidad[][]){
        Scanner sc = new Scanner(System.in);
        String contra = "Maquina2021";

        System.out.printf("Dime la contra");
        String intento = sc.nextLine();

        if(intento.equals(contra)){
            System.out.printf("Posicion de la golosiona a rellenar");
            int pos = sc.nextInt();
            sc.nextLine();
            System.out.printf("Cantidad a rellenar");
            int catidad = sc.nextInt();
            sc.nextLine();
        }
        else{
            System.out.printf("Contra incorrecta");
        }
    }
}