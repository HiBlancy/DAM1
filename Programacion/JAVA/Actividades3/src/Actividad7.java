import java.util.Scanner;

public class Actividad7 {
    public static void main(String[] args) {
        int seleccionOperacion = pedirNum();

        opcionACaluclar(seleccionOperacion);
    }

    public static int pedirNum (){
        Scanner sc = new Scanner(System.in);
        System.out.println("Elige una opcion");
        System.out.println("1. Circunferencia");
        System.out.println("2. Área");
        System.out.println("3. Volumen");
        System.out.println("4. Todas");
        System.out.println("5. Salir");
        int seleccion = sc.nextInt();
        sc.nextLine();

        return seleccion;
    }

    public static void opcionACaluclar(int num){
        switch (num){
                case 1:
                    double radioCircunferencia = pideRadio();
                    System.out.println(circunferencia(radioCircunferencia));
                    break;
                case 2:
                    double radioArea = pideRadio();
                    System.out.println(area(radioArea));
                    break;
                case 3:
                    double radioVolumen = pideRadio();
                    System.out.println(volumen(radioVolumen));
                    break;
                case 4:
                    double radioTodo = pideRadio();
                    System.out.println(circunferencia(radioTodo));
                    System.out.println(area(radioTodo));
                    System.out.println(volumen(radioTodo));
                    break;
                case 5:
                    System.out.println("Saliendo del programa");
                    break;
                default:
                    System.out.println("Opcion no valida");
            }
    }
    public static double pideRadio() {
        Scanner sc = new Scanner(System.in);
        System.out.print("Introduce el radio: ");
        return sc.nextDouble();
    }

    public static double circunferencia(double radio) {
        return 2 * Math.PI * radio;
    }

    public static double area(double radio) {
        return Math.PI * Math.pow(radio, 2);
    }

    public static double volumen(double radio) {
        return (4.0 / 3.0) * Math.PI * Math.pow(radio, 3);
    }
}