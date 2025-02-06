import java.util.Scanner;

public class Main {

    public static void main(String[] args) {
        char[][] tablero = new char[8][8];
        inicializarTablero(tablero);

        Scanner sc = new Scanner(System.in);

        System.out.println("Selecciona una pieza: (P) Peón, (T) Torre, (C) Caballo, (Q) Reina");
        char pieza = sc.next().toUpperCase().charAt(0);

        System.out.println("Introduce la posición inicial (fila y columna, por ejemplo 3 4):");
        int fila = sc.nextInt();
        int columna = sc.nextInt();

        // Colocar la pieza en el tablero
        tablero[fila][columna] = pieza;

        // Marcar movimientos posibles
        marcarMovimientos(tablero, pieza, fila, columna);

        // Mostrar el tablero
        mostrarTablero(tablero);
    }

    // Inicializa el tablero con valores vacíos
    public static void inicializarTablero(char[][] tablero) {
        for (int i = 0; i < tablero.length; i++) {
            for (int j = 0; j < tablero[i].length; j++) {
                tablero[i][j] = '0'; // Casilla vacía
            }
        }
    }

    // Muestra el tablero
    public static void mostrarTablero(char[][] tablero) {
        for (int i = 0; i < tablero.length; i++) {
            for (int j = 0; j < tablero[i].length; j++) {
                System.out.print(tablero[i][j] + " ");
            }
            System.out.println();
        }
    }

    // Marca las posiciones navegables según la pieza y su posición inicial
    public static void marcarMovimientos(char[][] tablero, char pieza, int fila, int columna) {
        switch (pieza) {
            case 'P': // Peón
                if (fila > 0) {
                    tablero[fila - 1][columna] = 'X'; // Una casilla hacia adelante
                }
                break;

            case 'T': // Torre
                for (int i = 0; i < tablero.length; i++) {
                    if (i != fila) tablero[i][columna] = 'X'; // Vertical
                    if (i != columna) tablero[fila][i] = 'X'; // Horizontal
                }
                break;
            case 'C': // Caballo
                int[][] movimientosCaballo = {
                        {-2, -1}, {-2, 1}, {-1, -2}, {-1, 2},
                        {1, -2}, {1, 2}, {2, -1}, {2, 1}
                };
                for (int[] movimiento : movimientosCaballo) {
                    int nuevaFila = fila + movimiento[0];
                    int nuevaColumna = columna + movimiento[1];
                    if (dentroDelTablero(tablero, nuevaFila, nuevaColumna)) {
                        tablero[nuevaFila][nuevaColumna] = 'X';
                    }
                }
                break;


            case 'Q': // Reina
                // Movimientos como Torre
                for (int i = 0; i < tablero.length; i++) {
                    if (i != fila) tablero[i][columna] = 'X'; // Vertical
                    if (i != columna) tablero[fila][i] = 'X'; // Horizontal
                }
                // Movimientos como Alfil
                for (int i = 1; i < tablero.length; i++) {
                    if (dentroDelTablero(tablero, fila + i, columna + i)) tablero[fila + i][columna + i] = 'X';
                    if (dentroDelTablero(tablero, fila - i, columna - i)) tablero[fila - i][columna - i] = 'X';
                    if (dentroDelTablero(tablero, fila + i, columna - i)) tablero[fila + i][columna - i] = 'X';
                    if (dentroDelTablero(tablero, fila - i, columna + i)) tablero[fila - i][columna + i] = 'X';
                }
                break;

            default:
                System.out.println("Pieza no reconocida.");
        }
    }

    // Verifica si una posición está dentro del tablero
    public static boolean dentroDelTablero(char[][] tablero, int fila, int columna) {
        return fila >= 0 && fila < tablero.length && columna >= 0 && columna < tablero[0].length;
    }
}
