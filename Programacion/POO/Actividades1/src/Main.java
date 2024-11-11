import org.w3c.dom.css.Rect;

import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
       /* ACTIVIDAD PUNTO
       Punto p1 = new Punto(5, 0);
       Punto p2 = new Punto(10, 10);
       Punto p3 = new Punto(-3, 7);

       p1.imprime();
       p2.imprime();
       p3.imprime();

       p1.setXY(8, 4);
       p1.imprime();

       p2.desplaza(1, 6);
       p2.imprime();

       p1.distancia(p2);

       p1.setX(8);
       System.out.println("Punto 1 X: " + p1.getX() + " Y: " + p1.getY());
       */

       /*ACTIVIDAD PERSONA

        Scanner sc = new Scanner(System.in);

        System.out.println("Dime tu DNI");
        String dni = sc.nextLine();
        System.out.println("Dime tu nombre");
        String nombre = sc.nextLine();
        System.out.println("Dime tu apellido");
        String apellido = sc.nextLine();
        System.out.println("Dime tu edad");
        int edad = sc.nextInt();
        sc.nextLine();

        Persona persona = new Persona(dni, nombre, apellido, edad);

        persona.imprime();

        persona.esMayorEdad(persona.getEdad());
        persona.esJubilado(persona.getEdad());

        System.out.println("Dime tu DNI");
        String dni2 = sc.nextLine();
        System.out.println("Dime tu nombre");
        String nombre2 = sc.nextLine();
        System.out.println("Dime tu apellido");
        String apellido2 = sc.nextLine();
        System.out.println("Dime tu edad");
        int edad2 = sc.nextInt();
        sc.nextLine();

        Persona persona2 = new Persona(dni2, nombre2, apellido2, edad2);

        persona2.imprime();

        persona2.esMayorEdad(persona2.getEdad());
        persona2.esJubilado(persona2.getEdad());

        persona.diferenciaEdad(persona2);

        */

        /*ACTIVIDAD RECTANGULO*/

        Rectangulo rect1 = new Rectangulo(0, 0, 5, 5);
        Rectangulo rect2 = new Rectangulo(7, 9, 2, 3);

        rect1.imprime();
        rect2.imprime();

        /*ACTIVIDAD ARTICULO*/
        Articulo art1 = new Articulo("Pijama", 10, 50);
        art1.imprime();

        double precioPVP = art1.getPVP();
        System.out.println(precioPVP + "precio con IVA");



    }
}