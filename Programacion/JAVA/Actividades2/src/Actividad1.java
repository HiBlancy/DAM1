import java.util.Scanner;

public class Actividad1 {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime un dia de la semana");
        String diaDeSemana = sc.nextLine(); //al ser nextLine no hace falta limpiar el buffer

        switch (diaDeSemana) {
            case "lunes":
                System.out.println("Ese dia toca: Entorno de desarrollo");
                break;
            case "martes":
                System.out.println("Ese dia toca: Lenguaje de marcas");
                break;
            case "miercoles":
                System.out.println("Ese dia toca: Bases de datos");
                break;
            case "jueves":
                System.out.println("Ese dia toca: Programacion");
                break;
            case "viernes":
                System.out.println("Ese dia toca: Ingles");
                break;
            default:
                System.out.println("Ese dia no toca clase / Opcion invalida");
                break;
        }
    }
}