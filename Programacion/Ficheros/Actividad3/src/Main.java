import java.io.File;

public class Main {
    public static void main(String[] args) {
        File carpetaCarpetaMisCosas = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/Documentos/MisCosas");
        boolean creadoMisCosas = carpetaCarpetaMisCosas.mkdir();
        System.out.println(creadoMisCosas);

        File carpetaCarpetaAlfabeto = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/Documentos/Alfabeto");
        boolean creado = carpetaCarpetaAlfabeto.mkdir();
        System.out.println(creado);

        File rutaOrigenFotos = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/pruebaText.txt.txt");
        File rutaDestinoFotos = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/cambiadoText.txt.txt");


        File rutaOrigenlibros = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/pruebaText.txt.txt");
        File rutaDestinoLibros = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/cambiadoText.txt.txt");



        //.renameTo -> cambio de ruta o cambio de nombre
        boolean modificado = rutaOrigen.renameTo(rutaDestino);
        System.out.println(modificado);

        /*Implementa un programa que cree, dentro de  ‘Documentos’, dos nuevas
        carpetas: ‘Mis Cosas’ y ‘Alfabeto’. Mueve las carpetas  ‘Fotografias’ y
        ‘Libros’ dentro de ‘Mis Cosas’. Luego crea dentro de ‘Alfabeto’ una
        carpeta por cada letra del alfabeto (en mayúsculas): ‘A’, ‘B’, ‘C’... ‘Z’.
        Te serán de
ayuda los códigos numéricos ASCII: https://elcodigoascii.com.ar */
    }
}