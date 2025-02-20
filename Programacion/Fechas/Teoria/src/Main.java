import java.time.LocalDate;
import java.time.LocalDateTime;
import java.time.LocalTime;
import java.time.Period;
import java.time.format.DateTimeFormatter;
import java.time.temporal.ChronoUnit;

public class Main {
    public static void main(String[] args) {
        //LOCALDATE
        //Metodo now -> devuelve el valor de la fehca actual del dispositivo
        LocalDate fechaActual = LocalDate.now();

        //fomrato americano para introducir fechas especificas
        LocalDate fecha1 = LocalDate.of(2025, 02,20);
        //para pasar texto a fecha, utiliza formato americano y necesita ese 0 para el mes
        LocalDate fecha2 = LocalDate.parse("2025-11-17");

        //comapre to funciona igual que en textos, mira el primer valor, en este caso
        //los meses, sería -9
        int comparacion = fecha1.compareTo(fecha2);

        //compara si la fecha desdela cual llamamos al metodo es anterior a la
        //fecha pasada como parametro
        boolean anterior = fecha1.isBefore(fecha2);

        //comprueba si la fecha desde la cual se llama al metodo es posterior a la
        // fecha pasada como parametro
        boolean posterior = fecha1.isAfter(fecha2);

        System.out.printf("año: " + fecha1.getYear());
        System.out.printf("mes: " + fecha1.getMonth());
        System.out.printf("dia del mes: " + fecha1.getDayOfMonth());
        System.out.printf("dia del año: " + fecha1.getDayOfYear());
        System.out.printf("dia de la semana: " + fecha1.getDayOfWeek());

        //son inmutables, para cambiar la fecha:
        //también esta el addDays, addMonths, addYears, plusWeeks. Para restar simplemente
        //poner valor negativo entre el parentesis
        fecha1 = fecha1.plusDays(20);
        //también se puede usar esto para restar
        fecha1 = fecha1.minusDays(20);

        //cambia la fecha por el dia que tu le dices
        // withMonth, withYear
        fecha1 = fecha1.withDayOfMonth(14);

        //LOCALDATETIME
        //fecha con hora, minutos, segundos y nanosegundo
        LocalDateTime fechaHora = LocalDateTime.now();
        //estableces una
        LocalDateTime fechaHora1 = LocalDateTime.of(2025, 2, 20,10, 4, 50);

        //tiene las mismas funciones que el de localdate como por ejemplo
        fechaHora1 = fechaHora1.withYear(2026);
        //pero tiene sus anadidos por las horas -> withHours, withMinuts, withSeconds
        fechaHora1 = fechaHora1.withHour(20);

        //LOCALTIME
        //saca horas, minutos, segundos y nanosegundos
        LocalTime horaActual = LocalTime.now();
        LocalTime hora1 = LocalTime.of(10, 31, 46);
        LocalTime hora2 = LocalTime.parse("10:26:23");

        hora1 = hora1.withHour(3);

        //PERIOD
        LocalDate fecha11 = LocalDate.now();
        LocalDate fecha22 = LocalDate.parse("2005-06-17");
        //da al diferencia entre dos fechas, en su formato completo
        Period diferencia = Period.between(fecha22, fecha11);
        System.out.println("Dias: " + diferencia.getDays());
        System.out.println("Meses: " + diferencia.getMonths());
        System.out.println("Años: " + diferencia.getYears());

        //ChronoUnit
        //devuelve la diferencia de fechas con un valor total -> dias totales
        System.out.println(ChronoUnit.DAYS.between(fecha22,fecha11));
        System.out.println(ChronoUnit.YEARS.between(fecha22, fecha11));
        //si queremos la diferencia de horas tenemos que usar objetos LocalDateTime o LocalTime
        System.out.println(ChronoUnit.YEARS.between(fechaHora, fechaHora1));

        //FORMATTER
        DateTimeFormatter foramto = DateTimeFormatter.ofPattern("d/M/y");
        //si no se pasa el formato dara piña ya que debe ser legible para java, o sea formato americano
        LocalDate fecha3 = LocalDate.parse("19/5/2020", foramto);
        System.out.println(fecha3.format(foramto));

        //carateres formato:
        //y, u -> año en 4 o 2 digitos
        //d -> dia del año (numerico)
        //M -> mes del año (numerico)
        //D -> dia del año
        //L -> mes de año (texto)
        //H -> hora
        //m -> minutos
        //s -> segundos
        //a -> periodo del dia (am, pm)

        //1 caracter -> formato corto - d 2
        //2 caracteres -> formato largo - dd 02
    }
}