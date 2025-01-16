import java.sql.SQLOutput;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Maquina[][] maquina = {
                {
                    new Maquina("KitKat", 1.1, 5),
                    new Maquina("Chicles de fresa", 0.8, 5),
                    new Maquina("Lacasitos", 1.5, 5),
                    new Maquina("Palotes", 0.9, 5)
                },
                {
                    new Maquina("Kinder Bueno", 1.8, 5),
                    new Maquina("Bolsa variada Haribo", 1, 5),
                    new Maquina("Cheetos", 1.2, 5),
                    new Maquina("Twix", 1, 5)
                },
                {
                    new Maquina("Kinder Choco", 1.8, 5),
                    new Maquina("M&M'S", 1.3, 5),
                    new Maquina("Papa Delta", 1.2, 5),
                    new Maquina("Chicles de menta", 0.8, 5)
                },
                {
                    new Maquina("Chicles Sandia", 1.5, 5),
                    new Maquina("Crunch", 1.1, 5),
                    new Maquina("Milkybar", 1.1, 5),
                    new Maquina("KitKat Blanco", 1.1, 5)
                };
        };

        double totalGanancias = 0;

        int opcion;
        do{
            opcion = menu();

            switch (opcion){
                case 1:
                    totalGanancias += pedirGolosinas(maquina);
                    break;
                case 2:
                    mostrarGolosinas(maquina);
                    break;
                case 3:
                    rellenarGolosinas(maquina);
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

    public static double pedirGolosinas (Maquina[][] golosinas){
        int[] pos = pedirCodigo();
        int fila = pos[0];
        int columna = pos [1];

        if(golosinas.getCantidad[pos[0]][pos[1]] <= 0){
            System.out.printf("No quedan " + golosinas.getNombre[pos[0]][pos[1]]);
        }else{
            int cantidad = pedirCantidad();

            if(golosinas.getCantidad[fila][columna] < cantidad){
                System.out.printf("No quedan tantos" + golosinas.getNombre[pos[0]][pos[1]]);
            }else{
                golosinas.getCantidad[fila][columna] -= cantidad;
                return golosinas.getPrecio[fila][columna] * cantidad;
            }
        }
        return 0;
    }

    public static int[] pedirCodigo(){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el codigo de la golosina");
        int codigo = sc.nextInt();
        sc.nextLine();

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

    public static void mostrarGolosinas(Maquina[][] golosinas){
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

    public static boolean rellenarGolosinas(Maquina[][] golosinas){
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