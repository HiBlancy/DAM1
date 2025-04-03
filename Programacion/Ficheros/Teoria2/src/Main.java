import java.io.BufferedReader;
import java.io.File;
import java.io.FileReader;
import java.io.FileWriter;

public class Main {
    public static void main(String[] args) {
        //leerFichero();
        //escribirFichero();
        ejemplo();
    }

    private static void leerFichero(){
        FileReader fr = null;
        BufferedReader br = null;
        try{
            //indicamos la ruta del archivo
            File archivo = new File("resources/prueba.txt");
            //abrimos y leemos el archivo, lo leemeos caractr a caracter
            fr = new FileReader(archivo);
            //me permite leer el archivo linea a linea
            br = new BufferedReader(fr);

            /*String linea = br.readLine();
            System.out.println(linea);

            linea = br.readLine();
            System.out.println(linea);*/

            String linea;
            while ((linea = br.readLine()) != null){
                System.out.println(linea);
            }

            br.close();
            fr.close();

        }catch (Exception e){
            e.printStackTrace();

            try {
                br.close();
                fr.close();
            } catch (Exception ex){
                ex.printStackTrace();
            }
        }
    }

    private static void escribirFichero(){
        FileWriter fw = null;
        try {
            File archivo = new File("resources/prueba.txt");
            //Por defecto al crear un FileWriter, sobreescribimos el archivo
            fw = new FileWriter(archivo, true);
            //si no queremos sobreescribir el archivo, en el condtructor el valor de append
            //lo tenemo que pasar a true
            FileWriter fw2 = new FileWriter(archivo, true);


            fw.write("Adios ");
            // \n es un salto de lineas
            fw.write("\n");
            fw.write("Hola mundo \n");

            fw.write("65");
            fw.write("\n");
            //Tabla ascii
            fw.write(65);

            int edad = 18;
            fw.write(edad + "");

            fw.close();

        }catch (Exception e){
            e.printStackTrace();

            try {
                fw.close();
            }catch (Exception ex){
                ex.printStackTrace();
            }
        }
    }

    private static void ejemplo(){
        FileWriter fw = null;
        FileReader fr = null;
        BufferedReader br = null;
        try {
            //escribir
            File archivo = new File("resources/prueba2.txt");
            fw = new FileWriter(archivo);

            int valor = 1;
            for (int i = 0; i < 20; i++){
                fw.write(valor + "\n");
                valor *= 2;
            }
            fw.close();
            fr.close();
            br.close();

            //leer archivo
            fr = new FileReader(archivo);
            br = new BufferedReader(fr);

            int suma = 0;
            String linea;
            while ((linea = br.readLine()) != null){
                suma += Integer.parseInt(linea);
            }
            System.out.println("SUMA: " + suma);

        }catch (Exception e){
            e.printStackTrace();
            try {
                fw.close();
                fr.close();
                br.close();
            } catch (Exception ex) {
                ex.printStackTrace();
            }
        }
    }
}