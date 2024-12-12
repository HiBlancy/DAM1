import java.util.Random;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        Random random = new Random();

<<<<<<< Programacion/Arrays/Actividades1/src/Main.java
//        //EJERCICIO 1
//        double[] numeros = new double[4];
//
//        for(int i = 0; i < numeros.length; i++){
//            System.out.println("Dime un numero");
//            numeros[i] = sc.nextDouble();
//            sc.nextLine();
//        }
//
//        double total = 0;
//        for (int i = 0; i < numeros.length; i++){
//            total += numeros[i];
//        }
//
//        System.out.println("La media de tus numeros es: " + total / numeros.length);
//
//        for (double num: numeros){
//            System.out.println(num);
//        }
//        System.out.println("Me has dado los siguentes valores" + numeros[0] + " " + numeros[1] + " " + numeros[2] + " " + numeros[3]);

<<<<<<< Programacion/Arrays/Actividades1/src/Main.java
//        //EJERCICIO 2
=======
        //EJERCICIO 2
>>>>>>> Programacion/Arrays/Actividades1/src/Main.java
//        int[] numeros2 = new int[10];
//
//        for(int i = 0; i < numeros2.length; i++){
//            System.out.println("Dime un numero");
//            numeros2[i] = sc.nextInt();
//            sc.nextLine();
//        }
//
//        for(int i = numeros2.length - 1; i >= 0; i--){
//            System.out.println(numeros2[i]);
//        }

        //EJERCICIO 3
//        int [] numero = new int[20];
//        int [] cuadrado = new int[20];
//        int [] cubo = new int[20];
//
//        // Hay dos maneras de hacer un random en JAVA
//        // 1. Crear la clase de random -> Random random = new Random();
//        // Y llamarlo en donde se necesita, en este caso asignarles numeros entre 1 y 100 a las array
//        // 2. Usar Math.random() * 100 -> Numero aleatorio entre 0 y 99
//
//        System.out.println("Número " + "Cuadrado " + "Cubo");
//
//        for(int i = 0; i < numero.length; i++){
//            numero[i] = random.nextInt(100);
//            cuadrado[i] = (int) Math.pow(numero[i], 2);
//            cubo[i] = (int) Math.pow(numero[i], 3);
//
//            System.out.println(numero[i] + " " + cuadrado[i] + " " + cubo[i]);
//        }

//        //EJERCICIO 4
//        int [] diasMes = {31, 29, 31, 30, 31, 30, 31 , 31, 30, 31, 30, 31};
//
//        System.out.println("Que mes quieres consultar? 1-> Enero ... 12 -> Diciembre");
//        int mes = sc.nextInt();
//        sc.nextLine();
//
//        if (mes >= 1 && mes <= 12){
//            System.out.println("El mes " + mes + " tiene " + diasMes[mes - 1] + " días");
//        } else {
//            System.out.println("Número de mes inválido. Por favor, ingrese un número entre 1 y 12");
//        }

//        //EJERCICIO 5
//        char[] letraDNI = {'T', 'R', 'W', 'A', 'G', 'M', 'Y', 'F', 'P', 'D', 'X', 'B', 'N', 'J', 'Z', 'S', 'Q', 'V', 'H', 'L', 'C', 'K', 'E'};
//        System.out.println("Dime tu DNI sin la letra");
//        int DNI = sc.nextInt();
//        sc.nextLine();
//
//        char letra = CalcularLetra(DNI, letraDNI);
//
//        System.out.println("Tu DNI completo es: " + DNI + letra);


//        //EJERCICIO 6
//        int [] numero = new int[20];
//        int [] numsPares = new int[20];
//        int [] numsImpares = new int[20];
//        int indexPares = 0, indexImpares = 0;
//
//        for(int i = 0; i < numero.length; i++) {
//            numero[i] = random.nextInt(101);
//            if(numero[i] % 2 == 0)
//            {
//                numsPares[indexPares++] = numero[i];
//            } else {
//                numsImpares[indexImpares++] = numero[i];
//            }
//        }
//        int index = 0;
//        for (int j = 0; j < indexPares; j++) {
//            numero[index++] = numsPares[j];
//        }
//        for (int k = 0; k < indexImpares; k++) {
//            numero[index++] = numsImpares[k];
//        }
//
//        System.out.println("Array ordenado (pares al principio, impares al final):");
//        for (int num : numero) {
//            System.out.print(num + " ");
//        }

        //EJERCICIO 7
//        int opcion;
//        String[] nombres = new String[10];
//        do{
//            opcion = menu();
//
//            switch (opcion){
//                case 1:
//                    agregar(nombres);
//                    break;
//                case 2:
//                    insertar(nombres);
//                    break;
//                case 3:
//                    eliminar(nombres);
//                    break;
//                case 4:
//                    mostrar(nombres);
//                    break;
//                case 5:
//                    System.out.println("Hasta luego");
//                    break;
//                default:
//                    System.out.println("Opcion incorrecta");
//                    break;
//            }
//        }while (opcion != 5);
//    }

        //EJERCICIO 8
        int opcion;
        Articulo[] articulos = new Articulo[100];
        int numArticulos = 0;
        do {
            opcion = mostrarMenu();

            switch (opcion) {
                case 1:
                    listado(articulos, numArticulos);
                    break;
                case 2:
                    alta(articulos, numArticulos);
                    break;
                case 3:
                    baja(articulos, numArticulos);
                    break;
                case 4:
                    modificacion(articulos, numArticulos);
                    break;
                case 5:
                    entradaMercancia(articulos, numArticulos);
                    break;
                case 6:
                    salidaMercancia(articulos, numArticulos);
                    break;
                case 7:
                    System.out.println("Hasta luego");
                    break;
                default:
                    System.out.println("Opcion incorrecta");
            }
        } while (opcion != 7);
    }

//    //CLASE PARA EJERCICIO 5
//    public static char CalcularLetra(int numDNI, char[] DNI){
//        int resultadoDNI = numDNI % 23;
//        return DNI[resultadoDNI];
//    }
//
//    //CLASES PARA EJERCICIO 7
//    private static int menu(){
//        Scanner sc = new Scanner(System.in);
//        System.out.println("----MENU----");
//        System.out.println("1.- Añadir");
//        System.out.println("2.- Insertar");
//        System.out.println("3.- Eliminar");
//        System.out.println("4.- Mostrar");
//        System.out.println("5.- Salir");
//
//        int opcion = sc.nextInt();
//        sc.nextLine();
//
//        return opcion;
//    }
//
//    private static void agregar(String[] nombres){
//        Scanner sc = new Scanner(System.in);
//        System.out.println("Dime el nombre que quieres agregar");
//        String nom = sc.nextLine();
//
//        for(int i = 0; i < nombres.length; i++){
//            if(nombres[i] == null){
//                nombres[i] = nom;
//                break;
//            }
//        }
//    }
//
//    private static void mostrar(String[] nombres){
//        for (String n: nombres){
//            System.out.println(n);
//        }
//    }
//
//    private static void eliminar(String[] nombres){
//        Scanner sc = new Scanner(System.in);
//        System.out.println("Dime la posicion del elemento que quieres eliminar");
//        int pos = sc.nextInt();
//        sc.nextLine();
//
//        // El - 1 es para que no llegue a la ultima posicion
//        for (int i = pos; i < nombres.length - 1; i++){
//            nombres[i] = nombres[i + 1];
//            nombres[i + 1] = null;
//        }
//    }
//
//    private static void insertar(String[] nombres){
//        Scanner sc = new Scanner(System.in);
//        System.out.println("Dime que nombre quieres introducir");
//        String nom = sc.nextLine();
//        System.out.println("En que posicion quieres insertar el dato");
//        int pos = sc.nextInt();
//        sc.nextLine();
//
//        for(int i = nombres.length - 1; i > pos; i--){
//            nombres[i] = nombres[i - 1];
//            nombres[i - 1] = null;
//        }
//
//        nombres[pos] = nom;
//
//    }

        //CLASES PARA EJERCICIO 8
        private static int mostrarMenu () {
            Scanner sc = new Scanner(System.in);
            System.out.println("-----MENU-----");
            System.out.println("1. Listado");
            System.out.println("2. Alta");
            System.out.println("3. Baja");
            System.out.println("4. Modificacion");
            System.out.println("5. Entrada de mercancia");
            System.out.println("6. Salida de mercancia");
            System.out.println("7. Salir");

            int opcion = sc.nextInt();
            sc.nextLine();

            return opcion;
        }

        private static void listado (Articulo[] articulos, int numArticulos) {
            if (numArticulos == 0) {
                System.out.println("Alamcen vacio");
            } else {
                System.out.println("En el almacen hay: ");
                for (Articulo articulo : articulos) {
                    System.out.println(articulo);
                }
            }
        }

        private static void alta (Articulo[] articulos, int numArticulos) {
        Scanner sc = new Scanner(System.in);
            if (numArticulos >= 100) {
                System.out.println("Almacen lleno");
                return;
            }

            System.out.print("Codigo del articulo: ");
            String codigo = sc.nextLine();

            for (int i = 0; i < numArticulos; i++) {
                if (articulos[i].getCodigo().equals(codigo)) {
                    System.out.println("Error: Ya existe un articulo con ese codigo");
                    return;
                }
            }

            System.out.print("Descripcion: ");
            String descripcion = sc.nextLine();
            System.out.print("Precio de compra: ");
            double precioCompra = sc.nextDouble();
            System.out.print("Precio de venta: ");
            double precioVenta = sc.nextDouble();
            System.out.print("Stock inicial: ");
            int stock = sc.nextInt();
            sc.nextLine();

            for (Articulo articulo : articulos) {
                new Articulo(codigo, descripcion, precioCompra, precioVenta, stock);
                break;
            }
            System.out.println("Articulo añadido correctamente");
        }

        private static void baja (Articulo[] articulos, int numArticulos) {
            Scanner sc = new Scanner(System.in);
            System.out.print("Dime el codigo del articulo que quieres eliminar");
            int codigo = sc.nextInt();
            sc.nextLine();

            for (int i = codigo; i < articulos.length - 1; i++) {
                articulos[i] = articulos[i + i];
                articulos[i + 1] = null;

            }
            System.out.println("Error: No se encontró ningun articulo con ese codigo");
        }

        private static void modificacion (Articulo[] articulos, int numArticulos) {
            Scanner sc = new Scanner(System.in);
            System.out.print("Introduzca el código del articulo a modificar: ");
            String codigo = sc.nextLine();

            for (int i = 0; i < numArticulos; i++) {
                if (articulos[i].getCodigo().equals(codigo)) {
                    System.out.print("Nueva descripcion (actual: " + articulos[i].getDescripcion() + "): ");
                    articulos[i].setDescripcion(sc.nextLine());
                    System.out.print("Nuevo precio de compra (actual: " + articulos[i].getPrecioCompra() + "): ");
                    articulos[i].setPrecioCompra(sc.nextDouble());
                    System.out.print("Nuevo precio de venta (actual: " + articulos[i].getPrecioVenta() + "): ");
                    articulos[i].setPrecioVenta(sc.nextDouble());
                    System.out.print("Nuevo stock (actual: " + articulos[i].getStock() + "): ");
                    articulos[i].setStock(sc.nextInt());
                    sc.nextLine();

                    System.out.println("Articulo modificado correctamente");
                    return;
                }
            }
            System.out.println("Error: No se encontró ningun artículo con ese codigo");
        }

        private static void entradaMercancia (Articulo[] articulos, int numArticulos) {
            Scanner sc = new Scanner(System.in);
            System.out.print("Introduzca el código del articulo: ");
            String codigo = sc.nextLine();

            for (int i = 0; i < numArticulos; i++) {
                if (articulos[i].getCodigo().equals(codigo)) {
                    System.out.print("Cantidad a añadir: ");
                    int cantidad = sc.nextInt();
                    sc.nextLine();

                    articulos[i].incrementarStock(cantidad);
                    System.out.println("Stock actualizado correctamente.");
                    return;
                }
            }
            System.out.println("Error: No se encontró ningun articulo con ese codigo");
        }

        private static void salidaMercancia (Articulo[] articulos, int numArticulos) {
            Scanner sc = new Scanner(System.in);
            System.out.print("Introduzca el codigo del articulo: ");
            String codigo = sc.nextLine();

            for (int i = 0; i < numArticulos; i++) {
                if (articulos[i].getCodigo().equals(codigo)) {
                    System.out.print("Cantidad a retirar: ");
                    int cantidad = sc.nextInt();
                    sc.nextLine();

                    if (articulos[i].decrementarStock(cantidad)) {
                        System.out.println("Stock actualizado correctamente");
                    } else {
                        System.out.println("Error: No hay suficiente stock para retirar esa cantidad");
                    }
                }
            }
        }
    }
