import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        char[][] laberinto = {
                {'X', 'X', 'X', 'X', 'X', 'X', 'X'},
                {'X', 'I', 'O', 'X', 'O', 'O', 'F'},
                {'X', 'O', 'O', 'X', 'O', 'O', 'X'},
                {'X', 'O', 'O', 'O', 'O', 'O', 'X'},
                {'X', 'X', 'X', 'X', 'X', 'X', 'X'}
        };

        int jugadorFila = 1;
        int jugadorColumna = 1;

        Scanner scanner = new Scanner(System.in);
        boolean juegoTerminado = false;

        System.out.println("Bienvenido al juego del laberinto");

        do {
            mostrarLaberinto(laberinto, jugadorFila, jugadorColumna);
            System.out.println("Introduce tu movimiento (arriba, abajo, izquierda, derecha):");
            String movimiento = scanner.nextLine().toLowerCase();

            int[] nuevaPosicion = moverJugador(laberinto, jugadorFila, jugadorColumna, movimiento);
            jugadorFila = nuevaPosicion[0];
            jugadorColumna = nuevaPosicion[1];

            // Comprueba si el jugador ha llegado al final
            if (laberinto[jugadorFila][jugadorColumna] == 'F') {
                juegoTerminado = true;
                System.out.println("¡Felicidades! Has llegado al final del laberinto.");
            }

        } while (!juegoTerminado);
    }

    private static void mostrarLaberinto(char[][] laberinto, int jugadorFila, int jugadorColumna) {
        for (int i = 0; i < laberinto.length; i++) {
            for (int j = 0; j < laberinto[i].length; j++) {
                if (i == jugadorFila && j == jugadorColumna) {
                    System.out.print("I ");
                } else {
                    System.out.print(laberinto[i][j] + " ");
                }
            }
            System.out.println();
        }
    }

    private static int[] moverJugador(char[][] laberinto, int jugadorFila, int jugadorColumna, String movimiento) {
        int nuevaFila = jugadorFila;
        int nuevaColumna = jugadorColumna;

        switch (movimiento) {
            case "arriba":
                nuevaFila -= 1;
                break;
            case "abajo":
                nuevaFila += 1;
                break;
            case "izquierda":
                nuevaColumna -= 1;
                break;
            case "derecha":
                nuevaColumna += 1;
                break;
            default:
                System.out.println("Movimiento no válido. Intenta de nuevo.");
                return new int[]{jugadorFila, jugadorColumna};
        }

        // Validar si el movimiento es posible
        if (nuevaFila < 0 || nuevaFila >= laberinto.length || nuevaColumna < 0 || nuevaColumna >= laberinto[0].length) {
            System.out.println("No puedes moverte fuera del laberinto.");
            return new int[]{jugadorFila, jugadorColumna};
        }

        if (laberinto[nuevaFila][nuevaColumna] == 'X') {
            System.out.println("No puedes moverte a una pared.");
            return new int[]{jugadorFila, jugadorColumna};
        }

        return new int[]{nuevaFila, nuevaColumna};
    }
}