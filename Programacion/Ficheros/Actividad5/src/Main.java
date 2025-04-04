import java.io.BufferedReader;
import java.io.File;
import java.io.FileReader;

public class Main {
    public static void main(String[] args) {
        FileReader fr = null;
        BufferedReader br = null;

        try {
            File ruta = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/DOCS/numeros.txt");

            fr = new FileReader(ruta);
            br = new BufferedReader(fr);

            String linea = br.readLine();

            int numMax = Integer.parseInt(linea);
            int numMin = Integer.parseInt(linea);

            while ((linea = br.readLine()) != null) {
                int num = Integer.parseInt(linea.trim());
                if (num > numMax) {
                    numMax = num;
                }
                if (num < numMin) {
                    numMin = num;
                }
            }

            br.close();
            fr.close();

            System.out.println("max " + numMax);
            System.out.println("min " + numMin);


        } catch (Exception e) {
            e.printStackTrace();

            try {
                br.close();
                fr.close();
            } catch (Exception ex){
                ex.printStackTrace();
            }
        }
    }
}