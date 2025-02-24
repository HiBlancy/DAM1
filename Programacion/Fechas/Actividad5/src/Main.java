import java.time.DayOfWeek;
import java.time.LocalDate;
import java.time.format.DateTimeFormatter;
import java.util.ArrayList;

public class Main {
    public static void main(String[] args) {
        ArrayList<LocalDate> diasLunes = new ArrayList<>();
        //cogemos el dia 1 de el mes actual
        LocalDate fecha = LocalDate.now();
        fecha = fecha.withDayOfMonth(1);

        //cogemos el dia 31 de diciembre del proximo año
        LocalDate fechaLimite = LocalDate.now();
        fechaLimite = fechaLimite.plusYears(1);
        fechaLimite = fechaLimite.withMonth(12);
        fechaLimite = fechaLimite.withDayOfMonth(31);

        while (fecha.isBefore(fechaLimite)){
            //Cambiamos el dia de la fehca a 1
            fecha = fecha.withDayOfMonth(1);
            //Comprobamos si es lunes
            if(fecha.getDayOfWeek().equals(DayOfWeek.MONDAY)){
                diasLunes.add(fecha);
            }
            //aumentamos el mes en 1
            fecha = fecha.plusMonths(1);
        }
        DateTimeFormatter formatoFecha = DateTimeFormatter.ofPattern("dd-MM-yyyy");
        for(LocalDate f: diasLunes){
            System.out.println(f.format(formatoFecha));
        }
    }
}