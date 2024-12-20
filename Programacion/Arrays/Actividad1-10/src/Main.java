import model.Pokemon;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Pokemon[] pokemons = new Pokemon[10];

        int opcion;

        do {
            opcion = menu();

            switch (opcion){
                case 1:
                    agregar(pokemons);
                    break;
                case 2:
                    mostrarPorEntenador(pokemons);
                    break;
                case 3:
                    modificar(pokemons);
                    break;
                case 4:
                    eliminar(pokemons);
                    break;
                case 5:
                    System.out.println("Hasta luego");
                    break;
                default:
                    System.out.println("Opcion incorrecta");
                    break;
            }
        }while(opcion != 5);
    }

    private static int menu(){
        Scanner sc = new Scanner(System.in);

        System.out.println("Pokemons");
        System.out.println("1. Insertar");
        System.out.println("2. Mostrat pokemons de un entrenador");
        System.out.println("3. Modificar pokemon");
        System.out.println("4. Eliminar pokemon");
        System.out.println("5. Salir");

        int op = sc.nextInt();
        sc.nextLine();

        return op;
    }

    private static void agregar(Pokemon[] pokemons){
        Scanner sc = new Scanner(System.in);
        if(pokemons[pokemons.length-1] == null){
            System.out.println("No hay estapcio para mas pokemons");
        }else{
            System.out.println("Dime el nombre del pokemon");
            String nombre = sc.nextLine();

            boolean existe = false;

            for(Pokemon p: pokemons){
                if(p != null && p.getNombre().equals(nombre)){ //importante lo de comprobar si no es nullo
                    existe = true;
                }
            }

            if (existe) {
                System.out.println("Ya existe ese pokemon");
            }else{
                System.out.println("Dime el nombre del entrenador");
                String entrenador = sc.nextLine();
                System.out.println("Dime el nombre poder del pokemon");
                int poder = sc.nextInt();
                sc.nextLine();
                for(int i = 0; i < pokemons.length; i++){
                    if(pokemons[i] == null){
                        pokemons[i] = new Pokemon(nombre, entrenador, poder);
                        break;
                    }
                }
            }
        }
    }

    private static void mostrarPorEntenador(Pokemon[] pokemons){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el nombre del entrenador");
        String entrenador = sc.nextLine();

        for(Pokemon p: pokemons){
            if(p != null && p.getEntrenador().equals(entrenador)){
                System.out.println(p);
            }
        }
    }

    private static int buscarPorNombre(Pokemon[] pokemons){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el nombre del pokemon");
        String nombre = sc.nextLine();
        int posicion = -1;

        for(int i = 0; i < pokemons.length; i++){
            if(pokemons[i] != null && pokemons[i].getNombre().equals(nombre)){
                posicion = i;
                break;
            }
        }
        return posicion;
    }

    private static void modificar(Pokemon[] pokemons){
        Scanner sc = new Scanner(System.in);
        int posicion = buscarPorNombre(pokemons);
        if(posicion == -1){
            System.out.println("No existe ese pokemon");
        }else{
            System.out.println("Dime el nombre del nuevo entrenador");
            pokemons[posicion].setEntrenador(sc.nextLine());
            System.out.println("Dime el poder del pokemon");
            pokemons[posicion].setPoder(sc.nextInt());
            sc.nextLine();
        }
    }

    private static void eliminar(Pokemon[] pokemons){
        int posicion = buscarPorNombre(pokemons);

        if(posicion == -1){
            System.out.println("No existe ese pokemon");
        } else {
            for(int i = posicion; i < pokemons.length; i++){
                pokemons[i] = pokemons[i+1];
                pokemons[i+1] = null;
            }
        }
    }
}