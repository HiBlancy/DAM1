//importar esto para ver rutas de archivos
import java.io.File;
import java.util.Date;

public class Main {
    public static void main(String[] args) {
        //RUTAS
        // direccion de un elemento dentro del so, hace falta instanciar la clase y poner
        //Rutas absolutas -> se empiezan a especificar desde la raiz del sistema
        // windows -> desde la unidad a la que quieremos acceder, contrabarras
        //  F:\documentos\fotos
        // unix -> desde la raiz del sistema
        //  /documentos/fotos
        //Rutas relativas -> se empiezan a nombrar desde un elemento relativo
        //como el archivo actual o el directorio de trabajo -> ES MEJOR USAR ESTAS
        //  src/main.java

        //Clase file -> representa una ruta en el sistema
        File ruta = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/pruebaText.txt.txt");
        File rutaCarpeta = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros");

        //METODOS FILE
        //.getParent -> enseña la ruta de la carpeta donde esta el elemento al que hacemos referencia
        System.out.println(ruta.getParent());
        //.getName -> ensena el nombre del archivo al cual referenciamos
        System.out.println(ruta.getName());
        //.getAbsolutePath -> muestra la ruta absoluta del elemento
        System.out.println(ruta.getAbsolutePath());

        //COMPROBACION ESTADO
        //.exist -> devuelve booleano, ya que se pueden apuntar rutas absolutas, estas estar mal escritas pero ignorar
        //los otros metodos, pero este le indica directamente si existe
        System.out.println(ruta.exists());
        //.isFile / .isDirectory -> booleano, dice si es un archivo o una carpeta a lo que hacemos referencia
        System.out.println(ruta.isFile());
        System.out.println(ruta.isDirectory());

        //PROPIEDADES FICHEROS
        //.lenth -> devuelve el tamaño en bytes del archivo
        System.out.println(ruta.length());
        //.lastModified -> devulve un numero entero de cuando fue la ultima modificacion del archivo
        // este num son los milisegundos desde 1 de junio de 1970 hasta la fecha de su modificacion
        //hace falta transformarlo
        long milisegundos = ruta.lastModified();
        Date fechaMod = new Date(milisegundos);
        System.out.println(fechaMod);

        //GESTION FICHEROS
        //se da el directorio y su nombre de la carpeta que se quiere crear
        File carpetaCarpeta = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/CarpetaCreada");
        //.mkdir -> devuelve booleano, y crea la carpeta en la ruta. True si se ha creado, false si no y si ya existe
        boolean creado = carpetaCarpeta.mkdir();
        System.out.println(creado);
        //.delete -> devuelve booleano, borra el elemento
        boolean eliminado = carpetaCarpeta.delete();
        System.out.println(eliminado);

        //Mover o cambiar nombre del elemento
        File rutaOrigen = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/pruebaText.txt.txt");
        File rutaDestino = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/cambiadoText.txt.txt");
        //.renameTo -> cambio de ruta o cambio de nombre
        boolean modificado = rutaOrigen.renameTo(rutaDestino);
        System.out.println(modificado);

        File moverOrigen = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/cambiadoText.txt.txt");
        File moverDestino = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/CarpetaCreada/cambiadoText.txt.txt");

        boolean mover = moverOrigen.renameTo(moverDestino);
        System.out.println(mover);

        //listFiles
        File rutaDir = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros");
        File[] contenido = rutaDir.listFiles();
        for(File f: contenido){
            System.out.println(f.getName());

            if(f.isFile()){
                f.delete();
            }
        }
    }
}