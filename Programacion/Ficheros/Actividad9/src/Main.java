import java.io.BufferedReader;
import java.io.File;
import java.io.FileReader;
import java.io.FileWriter;

public class Main {
    public static void main(String[] args) {
        File carpetaDiccionario = new File("C:/Users/ievar/Desktop/DAM/Programacion/Ficheros/Documentos/Diccionario");
        carpetaDiccionario.mkdir();

        FileReader fr = null;
        BufferedReader br = null;
        FileWriter fw = null;

        try {
            File archivoDiccionario = new File("C:/Users/ievar/Desktop/DAM/Programacion/Ficheros/Documentos/diccionario.txt");
            fr = new FileReader(archivoDiccionario);
            br = new BufferedReader(fr);

            String linea;
            // leemos el documento diccionario.txt linea a linea (palabra  apalabra)
            while ((linea = br.readLine()) != null) {
                //por cada palabra cogemos su primera letra para saber en que archivo queremos escribir
                //montamos la ruta gracias a esa primer aletra y escribimos dentro de ese archivo la palabra que
                //estamos leyendo en el diccionario.txt
                char primeraLetra = linea.charAt(0);
                File archivoLetra = new File("C:/Users/ievar/Desktop/DAM/Programacion/Ficheros/Documentos/Diccionario", primeraLetra + ".txt");
                //en el contructor el filewriter el valor booleano de append indica si al abrir el archivo vamso a sobreescribir
                //su contenido o no
                // true -> no sobreescribimos (concatenamos)
                // false -> sobreescribimos el contenido del documento
                fw = new FileWriter(archivoLetra, true);
                fw.write(linea + "\n");
                fw.close();
            }


        }catch (Exception e) {
            e.printStackTrace();
            try {
                fw.close();
                fr.close();
                br.close();
            }catch (Exception e1) {
                e1.printStackTrace();
            }
        }
    }
}