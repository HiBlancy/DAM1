import java.io.File;

public class Main {
    public static void main(String[] args) {
        File rutaDocumentos = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/Documentos");
        File rutaDOCS = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/DOCS");
        boolean modificadarDocs = rutaDocumentos.renameTo(rutaDOCS);
        System.out.println(modificadarDocs);

        File rutaDFotografias = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/DOCS/Fotografias");
        File rutaFOTOS = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/DOCS/FOTOS");
        boolean modificadarFotos = rutaDocumentos.renameTo(rutaDOCS);
        System.out.println(modificadarFotos);




        /*Renombrando  directorios  y  ficheros. Implementa  un  programa  que  haga lo  siguiente:
• Cambiar  el  nombre  de  la  carpeta  ‘Documentos’  a  ‘DOCS’,  el  de  la  carpeta
‘Fotografias’ a ‘FOTOS’ y el de la carpeta ‘Libros’ a ‘LECTURAS’.
• Cambiar  el  nombre  de  todos los  archivos  de las  carpetas  FOTOS  y  LECTURAS
 quitándole  la extensión.  Por  ejemplo,  ‘astronauta.jpg’  pasará  a  llamarse  ‘astronauta’.*/
    }
}