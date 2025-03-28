import java.io.File;

public class Main {
    public static void main(String[] args) {
        File rutaDocumentos = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/Documentos");
        File rutaDOCS = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/DOCS");
        boolean modificadarDocs = rutaDocumentos.renameTo(rutaDOCS);
        System.out.println(modificadarDocs);

        File rutaFotografias = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/DOCS/Fotografias");
        File rutaFOTOS = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/DOCS/FOTOS");
        boolean modificadarFotos = rutaFotografias.renameTo(rutaFOTOS);
        System.out.println(modificadarFotos);

        File rutaLibros = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/DOCS/Libros");
        File rutaLECTURAS = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/DOCS/LECTURAS");
        boolean modificadarLibros = rutaLibros.renameTo(rutaLECTURAS);
        System.out.println(modificadarLibros);

        File rutaCambioFotos = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/DOCS/FOTOS");
        File[] contenidoFotos = rutaCambioFotos.listFiles();
        for (File f : contenidoFotos) {
            String nuevoNombre = f.getName().replaceAll(".jpg", "");
            File nuevoArchivo = new File(f.getParent(), nuevoNombre);

            if (f.renameTo(nuevoArchivo)) {
                System.out.println(nuevoArchivo.getName());
            }
        }

        File rutaCambioLectura = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/DOCS/LECTURAS");
        File[] contenidoLectura = rutaCambioLectura.listFiles();
        for(File h: contenidoLectura){
            String nuevoNombre = h.getName().replaceAll(".txt", "");
            File nuevoArchivo = new File(h.getParent(), nuevoNombre);

            if (h.renameTo(nuevoArchivo)) {
                System.out.println(nuevoArchivo.getName());
            }
        }
    }
}