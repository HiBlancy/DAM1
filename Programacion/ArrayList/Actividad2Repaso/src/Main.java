import Models.Equipo;

import java.util.ArrayList;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        ArrayList<Equipo> eq = new ArrayList<>();
        int op = 0;

        do{
            op = menu();

            switch (op){
                case 1:
                    ingresarJugador(eq);
                    break;
                case 2:
                    consultarJugadores(eq);
                    break;
                case 3:
                    System.out.printf("adios");
                    break;
                default:
                    System.out.printf("intenta de nuevo");
                    break;
            }

        }while(op != 3);
    }

    public static int menu(){
        Scanner sc = new Scanner(System.in);
        int op = 0;
        System.out.println("----MENU----");
        System.out.printf("1. Ingresar");
        System.out.printf("2. Consultar");
        System.out.printf("3. Salir");
        return op;
    }

    public static void ingresarJugador(ArrayList<Equipo> eq){
        Scanner sc = new Scanner(System.in);
        System.out.printf("Dime el nombre del jugador");
        String nom = sc.nextLine();
        System.out.printf("Dime el apellido del jugador");
        String ap = sc.nextLine();
        System.out.printf("Dime la edad del jugador");
        int ed = sc.nextInt();
        sc.nextLine();
        System.out.printf("Dime el telefono del jugador");
        int tel = sc.nextInt();
        sc.nextLine();

        eq.add(new Equipo(nom, ap, ed, tel));
    }

    public static void consultarJugadores(ArrayList<Equipo> eq){
        if (eq.isEmpty()) {
            System.out.println("No hay jugadores registrados");
        } else {
            System.out.println("Lista de jugadores");
            for (Equipo jugador : eq) {
                System.out.println(jugador);
            }
        }
    }
}