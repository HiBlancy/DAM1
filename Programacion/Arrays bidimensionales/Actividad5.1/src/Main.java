import Models.Maquina;
import Models.Posicion;

import java.util.Scanner;

public class Main {
    public static void main(String[] args) {

        Maquina[][] maquina = crearMatrizGolosionas();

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

    private static Maquina[][] crearMatrizGolosionas(){
        Maquina[][] golosinas = new Maquina[4][4];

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

        for(int i = 0; i < golosinas.length; i++){
            for(int j = 0; j < golosinas[i].length; j++){
                golosinas[i][j] = new Maquina(nombre[i][j], precio[i][j], 5);
            }
        }

        return golosinas;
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
        Posicion pos = pedirCodigo();

        if(golosinas[pos.getFila()][pos.getColumna()].getCantidad() <= 0){
            System.out.printf("No quedan " + golosinas[pos.getFila()][pos.getColumna()].getNombre());
        }else{
            int cantidad = pedirCantidad();

            if(golosinas[pos.getFila()][pos.getColumna()].getCantidad() < cantidad){
                System.out.printf("No quedan tantos" + golosinas[pos.getFila()][pos.getColumna()].getNombre());
            }else{
                golosinas[pos.getFila()][pos.getColumna()].vender(cantidad);
                return golosinas[pos.getFila()][pos.getColumna()].getPrecio() * cantidad;
            }
        }
        return 0;
    }

    private static Posicion pedirCodigo(){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el codigo de la golosina");
        int codigo = sc.nextInt();
        sc.nextLine();

        Posicion pos = new Posicion();
        pos.setFila(codigo / 10);
        pos.setColumna(codigo % 10);

        return pos;
    }

    private static int pedirCantidad(){
        Scanner sc = new Scanner(System.in);
        System.out.printf("Dime la cantidad");
        int cantidad = sc.nextInt();
        sc.nextLine();
        return cantidad;
    }

    public static void mostrarGolosinas(Maquina[][] golosinas){
        System.out.printf("----GOLOSINAS----");
        for (int i = 0; i < golosinas.length; i++){
            for (int j = 0; j < golosinas[i].length; j++){
                golosinas[i][j].mostrarDato(i + "" + j);
            }
        }
    }

    public static int rellenarGolosinas(Maquina[][] golosinas){
        if(!autorizar()){
            System.out.printf("Esta accion solo la puede realizar un tecnico");
        }else{
            Posicion pos = pedirCodigo();
            int cantidad = pedirCantidad();

            golosinas[pos.getFila()][pos.getColumna()].rellenar(cantidad);
            return cantidad;
        }
        return 0;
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