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
        int año = fechaActual.getYear();

        LocalDate fechaPrimavera = LocalDate.of(año, 3, 20);
        LocalDate fechaVerano = LocalDate.of(año, 6, 21);
        LocalDate fechaOtoño = LocalDate.of(año, 9, 23);
        LocalDate fechaInvierno = LocalDate.of(año, 12, 21);

        long dias = 0;
        switch (estacion){
            case "primavera":
                dias = ChronoUnit.DAYS.between(fechaActual,fechaPrimavera);
                break;
            case "verano":
                dias = ChronoUnit.DAYS.between(fechaActual,fechaVerano);
                break;
            case "otoño":
                dias = ChronoUnit.DAYS.between(fechaActual,fechaOtoño);
                break;
            case "invierno":
                dias = ChronoUnit.DAYS.between(fechaActual,fechaInvierno);
                break;
            default:
                System.out.println("Estacion incorrecta");
                break;
        }
        System.out.printf("Quedan " + dias + " dias para que empiece " + estacion);
    }
}