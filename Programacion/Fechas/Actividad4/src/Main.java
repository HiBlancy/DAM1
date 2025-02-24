import java.time.LocalDate;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Que estacion de año esperas");
        System.out.println("Primavera, verano, otoño o invierno");
        String estacion = sc.nextLine().toLowerCase();

        LocalDate fechaActual = LocalDate.now();
        LocalDate fechaEstacion = LocalDate.now();

        long dias = 0;
        switch (estacion){
            case "primavera":
                fechaEstacion = LocalDate.parse("2025-03-20");
                break;
            case "verano":
                fechaEstacion = LocalDate.parse("2025-06-21");
                break;
            case "otoño":
                fechaEstacion = LocalDate.parse("2025-09-22");
                break;
            case "invierno":
                fechaEstacion = LocalDate.parse("2025-12-22");
                break;
            default:
                System.out.println("Estacion incorrecta");
                break;
        }

        if(fechaActual.isAfter(fechaEstacion)){
            fechaEstacion = fechaEstacion.plusYears(1);
        }

        System.out.printf("Quedan " + ChronoUnit.DAYS.between(fechaActual, fechaEstacion));
    }
}