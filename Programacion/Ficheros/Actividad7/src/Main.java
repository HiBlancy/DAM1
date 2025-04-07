import java.io.BufferedReader;
import java.io.File;
import java.io.FileReader;
import java.io.FileWriter;
import java.util.ArrayList;
import java.util.Collections;
import java.util.Scanner;

public class Main {
    static Scanner sc = new Scanner(System.in);

    public static void main(String[] args) {
        ArrayList<String> lineas = leerArchivo();

        if(lineas != null){
            Collections.sort(lineas);
        }
    }

    private static ArrayList<String> leerArchivo(){
        FileReader fr = null;
        BufferedReader br = null;
        ArrayList<String> lineas = new ArrayList<>();

        try{
            System.out.println("Dime la ruta del archivo a leer");
            String ruta = sc.next();
            File f = new File(ruta);
            fr = new FileReader(f);
            br = new BufferedReader(fr);

            String linea;
            while ((linea = br.readLine()) != null){
                lineas.add(linea);
            }

            fr.close();
            br.close();

            return lineas;

        }catch (Exception e){
            e.printStackTrace();
            try{
                fr.close();
                br.close();
            }catch (Exception ex){
                ex.printStackTrace();
            }
            return null;
        }
    }

    private static void escribirArchivo(ArrayList<String> lineas){
        FileWriter fw = null;

        try{
            System.out.println("Dima la ruta del archivo a escribir");
            String ruta = sc.nextLine();
            File f = new File(ruta);
            fw = new FileWriter(f);

            for(String l: lineas){
                fw.write(l + "\n");
            }

            fw.close();

        }catch (Exception e){
            e.printStackTrace();
            try{
                fw.close();
            }catch (Exception ex){
                ex.printStackTrace();
            }
        }
    }
}