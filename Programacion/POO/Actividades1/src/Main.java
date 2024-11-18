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

        /*ACTIVIDAD RECTANGULO */

        Rectangulo rect1 = new Rectangulo(0, 0, 5, 5);
        Rectangulo rect2 = new Rectangulo(7, 9, 2, 3);

        rect1.imprimir();
        System.out.println("Perimetro: " + rect1.getPerimetro() + ", area: " + rect1.getArea());

        rect2.imprimir();
        System.out.println("Perimetro: " + rect2.getPerimetro() + ", area: " + rect2.getArea());

        rect1.setX1Y1(1, 1);
        rect1.setX2Y2(6, 6);
        rect1.imprimir();
        System.out.println("Perimetro: " + rect1.getPerimetro() + ", area: " + rect1.getArea());

        rect2.setAll(3, 4, 8, 10);
        rect2.imprimir();
        System.out.println("Perimetro: " + rect2.getPerimetro() + ", area: " + rect2.getArea());


        /*ACTIVIDAD ARTICULO
        Articulo art1 = new Articulo();
        Articulo art2 = new Articulo("Television", 500, 21, 130);

        art1.setNombre("Telefono");
        art1.setPrecio(200);
        art1.setIva(57);
        art1.setCuantosQuedan(120);

        art1.imprime();

        double precioConDescuento = art1.getPvpDescuento(50);
        System.out.println("PVP con descuento: " + precioConDescuento);

        boolean res = art1.vender(50);
        if(res){
            System.out.println("Venta exitosa");
        }else{
            System.out.println("Venta fallida");
        }

        art1.imprime();

        boolean res2 = art1.almacenar(20);
        if(res2){
            System.out.println("Se ha guardado");
        }else{
            System.out.println("Supera la capacidad de almacenamiento");
        }
         */

        /* ACTIVIDAD HORA

        Hora h1 = new Hora ();
        Hora h2 = new Hora(15, 30, 45);

        h1.SetHoraCompleta(8, 23, 43);

        String horaFormat = h1.getHoraCompleta();
        System.out.println(horaFormat);

        h2.imprimir();

         */

        /* ACTIVIDAD PIZZA

        Pizza p1 = new Pizza("mediana", "margarita");
        Pizza p2 = new Pizza("familiar", "4 quesos");

        p2.sirve();

        Pizza p3 = new Pizza("normla" , "barbacoa");

        p1.imprimir();
        p2.imprimir();
        p3.imprimir();

         */

        /* ACTIVIDAD ZONA */
    }
}