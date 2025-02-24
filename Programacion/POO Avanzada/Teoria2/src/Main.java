import matematicas.Mates;
import models.Persona;

public class Main {
    public static void main(String[] args) {
        int respuesta = Mates.sumar(2,3);

        Persona p1 = new Persona("Marcos", "Perez");
        Persona p2 = new Persona("Carlos", "Garcia");

        System.out.println(p1.getNombre() + " " + Persona.apellido);
        System.out.println(p2.getNombre()+ " " + Persona.apellido);
        System.out.println(Persona.contadorPerosnas);

        int al = (int)(Math.random() * 100);

        p1.setNombre("Alberto");
        Persona.Saludar();
        p1.Saludar2();
    }
}