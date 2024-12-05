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

        /*ACTIVIDAD RECTANGULO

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

         */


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

        /* ACTIVIDAD ZONA
        Zona principal = new Zona(1000);
        Zona compraVenta = new Zona (200);
        Zona vip = new Zona(25);

        int opcion;

        do{
            opcion = menu();

            switch (opcion){
                case 1:
                    mostratEntradas(principal, compraVenta, vip);
                    break;
                case 2:
                    venderEntradas(principal, compraVenta, vip);
                    break;
                case 3:
                    System.out.println("Hasta luego");
                    break;
                default:
                    System.out.println("Opcion invalida");
            }
        } while(opcion !=3);
    }
    public static int menu(){
        Scanner sc = new Scanner(System.in);
        System.out.println("---------MENU---------");
        System.out.println("1. - Mostrar entradas disponibles");
        System.out.println("2. - Comprar entradas");
        System.out.println("3. - Salir");
        int opcion = sc.nextInt();
        sc.nextLine();

        return opcion;
    }

    public static void mostratEntradas(Zona principal, Zona compraVenta, Zona vip){
        System.out.println("--------ENTRADAS DISPOIBLES---------");
        System.out.println("Zona principal: " + principal.getEntradasDisponibles());
        System.out.println("Zona compra venta: " + compraVenta.getEntradasDisponibles());
        System.out.println("Zona vip: " + vip.getEntradasDisponibles());

    }

    public static void venderEntradas(Zona principal, Zona compraVenta, Zona vip){
        Scanner sc = new Scanner(System.in);
        System.out.println("--------COMPRAR ENTRADAS---------");
        System.out.println("1. - Zona principal");
        System.out.println("2. - Zona compra venta");
        System.out.println("3. - Zona vip");
        int tipoEntrada = sc.nextInt();
        sc.nextLine();

        System.out.println("Cuantas entradas quieres comprar?");
        int cantidad = sc.nextInt();
        sc.nextLine();

        switch (tipoEntrada){
            case 1:
                principal.vender(cantidad);
                break;
            case 2:
                compraVenta.vender(cantidad);
                break;
            case 3:
                vip.vender(cantidad);
                break;
            default:
                System.out.println("No existe esa zona");
                break;
        }
    }
    */

        /* ACTIVIDAD CUENTA BANCARIA
        Scanner sc = new Scanner(System.in);
        CuentaBancaria cb = crearCuenta();

        int opcion;

        do{
            opcion = menu();

            switch (opcion){
                case 1:
                    cb.mostrarDatos();
                    break;
                case 2:
                    System.out.println("----IBAN----");
                    System.out.println("Iban:" + cb.getIban());
                    break;
                case 3:
                    System.out.println("----Titular----");
                    System.out.println("Titular:" + cb.getTitular());
                    break;
                case 4:
                    System.out.println("----Saldo----");
                    System.out.println("Saldo:" + cb.getSaldo());
                    break;
                case 5:
                    System.out.println("Dime la cantidad a ingresar");
                    int dinero = sc.nextInt();
                    sc.nextLine();
                    cb.ingreso(dinero);
                    break;
                case 6:
                    System.out.println("Dime la cantidad a retirar");
                    dinero = sc.nextInt();
                    sc.nextLine();
                    cb.retirada(dinero);
                    break;
                case 7:
                    System.out.println("Hasta luego");
                    break;
                default:
                    System.out.println("Opcion incorrecto");
            }
        }while(opcion != 7);

    }
    public static CuentaBancaria crearCuenta(){
        Scanner sc = new Scanner(System.in);
        System.out.println("Dime el IBAN");
        String iban = sc.nextLine();
        System.out.println("Dime tu titular");
        String titular = sc.nextLine();

        CuentaBancaria cb = new CuentaBancaria(iban, titular);

        return cb;
    }
    public static int menu(){
        Scanner sc = new Scanner(System.in);
        System.out.println("-------MENU-------");
        System.out.println("1. - Mostrar datos de la cuenta");
        System.out.println("2. - Mostrar IBAN");
        System.out.println("3. - Mostrar titular");
        System.out.println("4. - Mostrar saldo");
        System.out.println("5. - Ingreso");
        System.out.println("6. - Retirada");
        System.out.println("7. - Salir");
        int op = sc.nextInt();
        sc.nextLine();

        return op;

         */

        Equipo equipo1 = new Equipo("Alumnos FC", false, "Juan", "Carlos");
        Equipo equipo2 = new Equipo("Profesores United", true, "Miguel", "David");
        Equipo equipo3 = new Equipo("Futuro Legends", false, "Sofía", "Ana");
        Equipo equipo4 = new Equipo("Masters of Football", true, "Pedro", "Luis");

        // Mostrar información inicial
        System.out.println("=== Equipos iniciales ===");
        equipo1.mostrarInfo();
        equipo2.mostrarInfo();
        equipo3.mostrarInfo();
        equipo4.mostrarInfo();

        // Equipo1 gana contra Equipo2
        System.out.println("\n--- Equipo1 gana contra Equipo2 ---");
        equipo1.ganarContra(equipo2);

        // Equipo3 pierde contra Equipo4
        System.out.println("\n--- Equipo3 pierde contra Equipo4 ---");
        equipo3.perderContra(equipo4);

        // Cambiar goleador
        System.out.println("\n--- Cambiando goleador de Equipo3 ---");
        equipo3.nuevoGoleador("Lucía");

        // Ver posiciones
        System.out.println("\n=== Ver posiciones ===");
        System.out.println("Posición de " + equipo1.getNombre() + ": " + equipo1.verPosicion());
        System.out.println("Posición de " + equipo2.getNombre() + ": " + equipo2.verPosicion());
        System.out.println("Posición de " + equipo3.getNombre() + ": " + equipo3.verPosicion());
        System.out.println("Posición de " + equipo4.getNombre() + ": " + equipo4.verPosicion());

        // Mostrar información final
        System.out.println("\n=== Equipos finales ===");
        equipo1.mostrarInfo();
        equipo2.mostrarInfo();
        equipo3.mostrarInfo();
        equipo4.mostrarInfo();
    }
}
