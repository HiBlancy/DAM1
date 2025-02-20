import java.time.LocalDate;
import java.time.format.DateTimeFormatter;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime la fecha de nacimiento de tu hijo");

        DateTimeFormatter foramto = DateTimeFormatter.ofPattern("d/M/y");
        LocalDate fechaNacimiento = LocalDate.parse(sc.nextLine(), foramto);
        fechaNacimiento = fechaNacimiento.plusWeeks(16);

        System.out.printf("se vuelve a incoroporar el: " + fechaNacimiento.format(foramto));
    }
}