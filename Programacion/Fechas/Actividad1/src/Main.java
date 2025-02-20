import java.time.LocalDate;
import java.time.format.DateTimeFormatter;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime tu fecha de nacimiento");
        DateTimeFormatter foramto = DateTimeFormatter.ofPattern("d/M/y");
        LocalDate fechaNacimiento = LocalDate.parse(sc.nextLine(), foramto);

        System.out.printf("dia de la semana: " + fechaNacimiento.getDayOfWeek());
    }
}