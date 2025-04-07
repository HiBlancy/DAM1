import models.ContadorPalabra;

import java.io.BufferedReader;
import java.io.File;
import java.io.FileReader;
import java.util.ArrayList;
import java.util.Arrays;

public class Main {
    public static void main(String[] args) {
        FileReader fr = null;
        BufferedReader br = null;

        try {
            File ruta = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/DOCS/lazarillo.txt");

            fr = new FileReader(ruta);
            br = new BufferedReader(fr);


            int numLin = 0;
            int numPalab = 0;
            int numChar = 0;
            ArrayList<ContadorPalabra> contPalabras = new ArrayList<>();

            String linea;
            while ((linea = br.readLine()) != null) {
                numLin++;
                numChar += linea.length();

                String[] palabras = linea.split(" ");
                numPalab += palabras.length;

                boolean encontrado = false;
                for (String p:palabras){
                    for(int i = 0; i < contPalabras.size(); i++){
                        if(p.equalsIgnoreCase(contPalabras.get(i).getValorPalabra())){
                            contPalabras.get(i).aumentar();
                            encontrado = true;
                            break;
                        }
                    }
                    if(!encontrado){
                        contPalabras.add(new ContadorPalabra(p, 1));
                    }
                }
            }

            System.out.println("Num lineas " + numLin);
            System.out.println("Num caracteres " + numChar);
            System.out.println("Num palabras " + numPalab);

            for(int i = 0; i < contPalabras.size(); i++){
                for (int j = 0; j < contPalabras.size() - i - 1; j++){
                    if(contPalabras.get(j).getCantidad() < contPalabras.get(j+1).getCantidad()){
                        ContadorPalabra aux = contPalabras.get(j);
                        contPalabras.set(j, contPalabras.get(j+1));
                        contPalabras.set(j+1, aux);
                    }
                }
            }

            System.out.println("apalabras que mas se repiten");
            for(int i = 0; i < 10; i++){
                System.out.println(contPalabras.get(i).getCantidad() + " " + contPalabras.get(i).getCantidad());
            }

            br.close();
            fr.close();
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