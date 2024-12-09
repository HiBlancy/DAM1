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


        //EJERCICIO 6
        int [] numero = new int[20];
        int [] numsPares = new int[20];
        int [] numsImpares = new int[20];
        int indexPares = 0, indexImpares = 0;

        for(int i = 0; i < numero.length; i++) {
            numero[i] = random.nextInt(101);
            if(numero[i] % 2 == 0)
            {
                numsPares[indexPares++] = numero[i];
            } else {
                numsImpares[indexImpares++] = numero[i];
            }
        }
        int index = 0;
        for (int j = 0; j < indexPares; j++) {
            numero[index++] = numsPares[j];
        }
        for (int k = 0; k < indexImpares; k++) {
            numero[index++] = numsImpares[k];
        }

        System.out.println("Array ordenado (pares al principio, impares al final):");
        for (int num : numero) {
            System.out.print(num + " ");
        }

        //EJERCICIO 7

        String [] nombres = new String[];
    }

    //CLASE PARA EJERCICIO 5
    public static char CalcularLetra(int numDNI, char[] DNI){
        int resultadoDNI = numDNI % 23;
        return DNI[resultadoDNI];
    }
}