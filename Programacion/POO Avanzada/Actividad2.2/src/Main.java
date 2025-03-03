import models.Fecha;

public class Main {
    public static void main(String[] args) {
        Fecha fecha = new Fecha(23,2025,5);
        for(int i = 0; i < 10; i++){
            fecha.diaSiguiente();
            System.out.println(fecha.getDia() + "/" + fecha.getMes() + "/" + fecha.getAnio());
        }
    }
}