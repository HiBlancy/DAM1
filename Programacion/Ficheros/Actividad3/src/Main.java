import java.io.File;

public class Main {
    public static void main(String[] args) {
        File carpetaCarpetaMisCosas = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/Documentos/MisCosas");
        boolean creadoMisCosas = carpetaCarpetaMisCosas.mkdir();
        System.out.println(creadoMisCosas);

        File carpetaCarpetaAlfabeto = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/Documentos/Alfabeto");
        boolean creado = carpetaCarpetaAlfabeto.mkdir();
        System.out.println(creado);

        File rutaOrigenFotos = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/Documentos/Fotografias");
        File rutaDestinoFotos = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/Documentos/MisCosas/Fotografias");
        boolean modificadoFotos = rutaOrigenFotos.renameTo(rutaDestinoFotos);
        System.out.println(modificadoFotos);

        File rutaOrigenlibros = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/Documentos/Libros");
        File rutaDestinoLibros = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/Documentos/MisCosas/Libros");
        boolean modificadoLibros = rutaOrigenlibros.renameTo(rutaDestinoLibros);
        System.out.println(modificadoLibros);

        for(int i = 65; i < 91; i++){
            char letra = (char) i;
            File rutaAlfabeto = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/Documentos/Alfabeto/" + letra);
            boolean creadoA = rutaAlfabeto.mkdir();
            System.out.println(creadoA);
        }
    }
}