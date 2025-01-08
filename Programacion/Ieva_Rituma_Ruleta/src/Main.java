import java.util.Random;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        double saldo;

        System.out.println("Bienvenido a la Ruleta Europea, indica tu saldo inicial");

        //presentacion al jugador y le pide la cantidad de dinero que va a apostar en los juegos
        while (true) {
            if (sc.hasNextDouble()) {
                // Verifica si la entrada es un numero, no letras o textos
                saldo = sc.nextDouble();
                sc.nextLine(); // limpia el buffer
                if (saldo > 0)
                {
                    // Verifica que el saldo sea mayor a 0
                    break; // sale del bucle si es valido
                } else {
                    System.out.println("El saldo debe ser un numero positivo");
                }
            } else {
                System.out.println("Entrada invalida. Ingresa tu saldo");
                sc.nextLine(); // limpia el buffer de entrada invalida
            }
        }

        //menu de opciones para seleccionar que es lo que se va a apostar
        int opcion;
        do {
            opcion = menu();

            switch (opcion) {
                case 1:
                    saldo = apuestaColor(saldo);
                    break;
                case 2:
                    saldo = parOImpar(saldo);
                    break;
                case 3:
                    saldo = faltaOPasa(saldo);
                    break;
                case 4:
                    System.out.println("Tu saldo final es: " + saldo + ", hasta luego");
                    break;
                default:
                    System.out.println("Opcion invalida, intenta de nuevo");
                    break;
            }

            //Mira si te has quedado sin dinero para apostar al terminar una ronda, y si es así
            // cierra el programa
            if (saldo <= 0) {
                System.out.println("no puedes jugar, te has quedado sin dinero");
                break;
            }

        } while (opcion != 4);
    }

    // Utilizar un menu para seleccionar que tipo de apuesta se va a realizar
    public static int menu() {
        Scanner sc = new Scanner(System.in);
        int op;

        while (true) {
            System.out.println("Hagan juego");
            System.out.println("1. Color (ROJO/NEGRO)");
            System.out.println("2. Par o impar");
            System.out.println("3. Falta o pasa");
            System.out.println("4. Salir");

            if (sc.hasNextInt()) { // Verifica si la entrada es un numero
                op = sc.nextInt();
                sc.nextLine(); // limpia el buffer
                if (op >= 1 && op <= 4) { // valida que el numero
                    return op;
                } else {
                    System.out.println("Opcion invalida. Elige un numero entre 1 y 4");
                }
            } else {
                System.out.println("Entrada invalida. Elige un numero entre 1 y 4");
                sc.nextLine(); // Limpia el buffer de entrada invalida
            }
        }
    }

    //Apostando a color
    public static double apuestaColor ( double saldo){
            Scanner sc = new Scanner(System.in);

            System.out.println("Tu saldo actual es: " + saldo + ". Cuanto vas a apostar?");
            double apuesta = leerNumeroValido(saldo);
            String color;

            //comprueba que la entrada por consola sea rojo o negro, si no, vuelve a preguntar
            // Es un bucle while siempre sera verdadera hasta que algo le haga salir, en este case
            // el break
            while (true) {
                System.out.println("Dime el color que vas a apostar: ROJO o NEGRO");
                color = sc.nextLine().toUpperCase(); //convierte el texto que haya entrado en mayusculas
                if (color.equals("ROJO") || color.equals("NEGRO")) {
                    //Si entra rojo o negro, que son respuestas correctas, sale del bucle while
                    break;
                } else {
                    System.out.println("Entrada invalida. Escribe ROJO o NEGRO");
                }
            }

            //Llama la funcion de girar ruleta y obtiene una posicion del array aleatoria que almacena
            //numero y color
            PosicionRuleta posicionGanadora = girarRuleta();

            //sacar por pantalla el numero y color almacenados en la posicion que ha salido
            System.out.println("La ruleta gira... El numero ganador es " + posicionGanadora.getNumero() + " es " + posicionGanadora.getColor());

            //Comprueba que el color sea el mismo que tu has dicho
            if (color.equals(posicionGanadora.getColor())) {
                System.out.println("Ganas");
            } else if (posicionGanadora.getNumero() == 0) {
                saldo -= apuesta / 2;
                System.out.println("Salio 0, se te devuelve la mitad");
            } else {
                saldo -= apuesta;
                System.out.println("Pierdes");
            }

            //Retrona el saldo al termimnar la apuesta
            return saldo;
        }

        //Apostando a par o impar
        public static double parOImpar ( double saldo){
            Scanner sc = new Scanner(System.in);

            System.out.println("Tu saldo actual es: " + saldo + ". Cuanto vas a apostar?");
            //almacena el valor de cuanto quiere apostar en una variable
            double apuesta = leerNumeroValido(saldo);
            String apuestaparOImpar;

            //mismo caso que en el de color, solo puede decir uno u otra respuesta, otras no son validas
            while (true) {
                System.out.println("Dime si vas a apostar: PAR o IMPAR");
                apuestaparOImpar = sc.nextLine().toUpperCase(); //convierte la entrada en mayusculas
                if (apuestaparOImpar.equals("PAR") || apuestaparOImpar.equals("IMPAR")) {
                    //Si entra PAR o IMPAR, que son respuestas correctas, sale del bucle while
                    break;
                } else {
                    System.out.println("Entrada invalida. Escribe PAR o IMPAR");
                }
            }

            //Llama la funcion de girar ruleta y obtiene una posicion del array aleatoria que almacena
            //numero y color
            PosicionRuleta posicionGanadora = girarRuleta();

            //Comprueba que el numero que sale es imapr o no, este comprueba que el numero que ha salido
            // al dividir entre 2 el residuo sea 0
            boolean esPar = (posicionGanadora.getNumero() != 0 && posicionGanadora.getNumero() % 2 == 0);

            System.out.println("La ruleta gira... El numero ganador es " + posicionGanadora.getNumero() + " " + (esPar ? "par" : "impar"));

            //Comprueba dependiendo de lo que le salga en el booleano si es par o no, devolviendo true o false
            // pero lo traduce a que es o no par el numero que ha salido y comprueba que tu apuesta sea
            // la misma al resultado, si son iguales, ya que es una u otra verdadera entra en ganar, si no, perder
            if ((apuestaparOImpar.equals("PAR") && esPar) || (apuestaparOImpar.equals("IMPAR") && !esPar)) {
                System.out.println("Ganas");
            } else if (posicionGanadora.getNumero() == 0) {
                saldo -= apuesta / 2;
                System.out.println("Salio 0, se te devuelve la mitad");
            } else {
                saldo -= apuesta;
                System.out.println("Pierdes");
            }

            return saldo;
        }

        //Apostar a si falta o pasa
        public static double faltaOPasa ( double saldo){
            Scanner sc = new Scanner(System.in);

            System.out.println("Tu saldo actual es: " + saldo + ". Cuanto vas a apostar?");
            double apuesta = leerNumeroValido(saldo);
            String apuestaFaltaOPasa;

            // exactamente lo mismo que para el color y par o impar.
            while (true) {
                System.out.println("Dime si vas a apostar FALTA (1-18) o PASA (19-36)");
                apuestaFaltaOPasa = sc.nextLine().toUpperCase(); //convierte la entrada en mayusculas

                if (apuestaFaltaOPasa.equals("FALTA") || apuestaFaltaOPasa.equals("PASA")) {
                    //Si entra FALTA o PASA, que son respuestas correctas, sale del bucle while
                    break;
                } else {
                    System.out.println("Entrada invalida. Escribe FALTA o PASA");
                }
            }

            PosicionRuleta posicionGanadora = girarRuleta();

            //Comprueba si el numero esta entre 1 y 18 para denterminar si es falta o pasa y lo almacena en
            // un booleano. Obtiene el numero que ha salido del random de posicionGanadora, este almacena
            //numeros y colores.
            boolean esFalta = posicionGanadora.getNumero() >= 1 && posicionGanadora.getNumero() <= 18;

            System.out.println("La ruleta gira... El numero ganador es " + posicionGanadora.getNumero() + " " + (esFalta ? "falta" : "pasa"));

            //Comprueba dependiendo de lo que le salga en el booleano en si coincide en lo que tu hayas apostado
            // inicialmente, si son iguales, ya que es una u otra verdadera entra en ganar, si no, perder
            // comprueba  si tu has apostado en falta, y ha salido en falta ... y comprueba que el numero que ha salido es 0
            if ((apuestaFaltaOPasa.equals("FALTA") && esFalta) || (apuestaFaltaOPasa.equals("PASA") && !esFalta)) {
                System.out.println("Ganas");
            } else if (posicionGanadora.getNumero() == 0) {
                saldo -= apuesta / 2;
                System.out.println("Salio 0, se te devuelve la mitad");
            } else {
                saldo -= apuesta;
                System.out.println("Pierdes");
            }

            return saldo;
        }

        public static PosicionRuleta girarRuleta () {
            Random rand = new Random(); //importar random para elegir elemento al azar

            //Array de objetos -> PosicionRuleta. Que contiene los numeros que aparecen en el orden de la ruleta y su
            // respectivo color
            PosicionRuleta[] ruleta = {
                    new PosicionRuleta(0, "VERDE"), new PosicionRuleta(32, "ROJO"), new PosicionRuleta(15, "NEGRO"),
                    new PosicionRuleta(19, "ROJO"), new PosicionRuleta(4, "NEGRO"), new PosicionRuleta(21, "ROJO"),
                    new PosicionRuleta(2, "NEGRO"), new PosicionRuleta(25, "ROJO"), new PosicionRuleta(17, "NEGRO"),
                    new PosicionRuleta(34, "ROJO"), new PosicionRuleta(6, "NEGRO"), new PosicionRuleta(27, "ROJO"),
                    new PosicionRuleta(13, "NEGRO"), new PosicionRuleta(36, "ROJO"), new PosicionRuleta(11, "NEGRO"),
                    new PosicionRuleta(30, "ROJO"), new PosicionRuleta(8, "NEGRO"), new PosicionRuleta(23, "ROJO"),
                    new PosicionRuleta(10, "NEGRO"), new PosicionRuleta(5, "ROJO"), new PosicionRuleta(24, "NEGRO"),
                    new PosicionRuleta(16, "ROJO"), new PosicionRuleta(33, "NEGRO"), new PosicionRuleta(1, "ROJO"),
                    new PosicionRuleta(20, "NEGRO"), new PosicionRuleta(14, "ROJO"), new PosicionRuleta(31, "NEGRO"),
                    new PosicionRuleta(9, "ROJO"), new PosicionRuleta(22, "NEGRO"), new PosicionRuleta(18, "ROJO"),
                    new PosicionRuleta(29, "NEGRO"), new PosicionRuleta(7, "ROJO"), new PosicionRuleta(28, "NEGRO"),
                    new PosicionRuleta(12, "ROJO"), new PosicionRuleta(35, "NEGRO"), new PosicionRuleta(3, "ROJO"),
                    new PosicionRuleta(26, "NEGRO")
            };

            //Hace un random de todos los objetos que hay en la array y selecciona solo uno
            //La posicion seleccionada del random es la que retorna
            return ruleta[rand.nextInt(ruleta.length)];
        }

        //limite superior es la cantidad que el jugador tiene
        public static double leerNumeroValido (double limiteSuperior){
            Scanner sc = new Scanner(System.in);
            double minimoAApostar = 0.1;
            double numero;
            //Pregunta la canitidad de saldo que se quiere apostar y comprueba que tiene la suficiente
            // comprueba que lo que tu entres por teclado sea el valor requerido, si no, salta error
            // y vuelve a pedir para que introduzcas valor correcto, o sea, numero
            while (true) {
                if (sc.hasNextDouble())
                { // Verifica si la entrada es un número válido
                    numero = sc.nextDouble();
                    sc.nextLine(); // Limpia el buffer
                    if (numero >= minimoAApostar && numero <= limiteSuperior)
                    { // lo minimo que uno puede apostar es 0.1
                        return numero; // Devuelve el numero si esta dentro del rango
                    } else {
                        System.out.println("El numero debe estar entre 0.1 y " + limiteSuperior);
                    }
                } else {
                    System.out.println("Entrada invalida. Ingresa la canitidad que quieras apostar");
                    sc.nextLine(); // Limpia el buffer de entrada inválida
                }
            }
        }
    }