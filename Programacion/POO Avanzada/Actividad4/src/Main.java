import models.Contactos;

import java.util.Scanner;

public class Main {
    public static void main(String[] args) {

        Scanner sc = new Scanner(System.in);
        System.out.printf("Dime la longitud de la array");
        int longitud = sc.nextInt();
        sc.nextLine();

        Contactos[] contactos = new Contactos[longitud];

        int op = 0;

        do{
            op = menu();

            switch (op){
                case 1:
                    aniadirContacto(contactos[longitud]);
                    break;
                case 2:
                    existeContacto();
                    break;
                case 3:
                    listarContactos(contactos[longitud]);
                    break;
                case 4:
                    buscaContacto();
                    break;
                case 5:
                    eliminarContacto();
                    break;
                case 6:
                    agendaLlena();
                    break;
                case 7:
                    huecosLibres();
                    break;
                case 8:
                    System.out.printf("Adios");
                    break;
                default:
                    System.out.printf("Opcion incorrecta");
                    break;
            }

        }while(op != 8);


        /*Nos piden realizar una agenda telefónica de contactos. Un contacto está definido  por un
        identificador (se debe poner automáticamente según el numero de contactos que  tengamos),
        un nombre y un teléfono.
Una agenda de contactos está formada por un conjunto de contactos.
• aniadirContacto(Contacto c): Añade un contacto a la agenda, sino se pueden  meter más a la agenda
se indicara por pantalla. No se pueden meter contactos  que existan, es decir, no podemos duplicar
nombres, aunque tengan distinto  teléfono.
• existeContacto(Conctacto c): indica si el contacto pasado existe o no.
• listarContactos(): Lista
toda la agenda
• buscaContacto(String nombre): busca un contacto por su nombre y muestra  su teléfono.
• eliminarContacto(Contacto c): elimina el contacto de la agenda, indica si se ha  eliminado o no por
pantalla
• agendaLlena(): indica si la agenda está llena.
• huecosLibres(): indica cuantos contactos más podemos meter.
*/
    }

    public static int menu(){
        Scanner sc = new Scanner(System.in);
        System.out.printf("Dime que quieres realizar");
        System.out.printf("1. Anadir contacto");
        System.out.printf("2. Existe contacto");
        System.out.printf("3. Listar contactos");
        System.out.printf("4. Buscar contacto");
        System.out.printf("5. Eliminar contacto");
        System.out.printf("6. Mirar si la agenda esta llena");
        System.out.printf("7. Huecos libres en la agenda");
        System.out.printf("8. Salir");
        int op = sc.nextInt();
        sc.nextLine();
        return op;
    }

    public static void aniadirContacto(Contactos c){
        Scanner sc = new Scanner(System.in);
        //comporbar si se pueden meter antes y ya se mete

        System.out.printf("Dime el nombre del contecto");
        String nombre = sc.nextLine();
        System.out.printf("Dime el telefono del contecto");
        int telef = sc.nextInt();
        sc.nextLine();

        Contactos contactos = new Contactos(nombre, telef);

        return contactos;
    }

    public static void existeContacto(){

    }

    public static void listarContactos(Contactos c){

        for(Contactos c: contacto){
            System.out.printf(c);
        }
    }

    public static void buscaContacto(){

    }

    public static void eliminarContacto(){

    }

    public static void agendaLlena(){

    }

    public static void huecosLibres(){

    }
}