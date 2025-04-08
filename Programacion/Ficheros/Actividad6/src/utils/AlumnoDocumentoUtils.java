package utils;

import models.Alumno;

import java.io.BufferedReader;
import java.io.File;
import java.io.FileReader;
import java.util.ArrayList;

public class AlumnoDocumentoUtils {
    private static final File RUTA_DOC_ALUMNOS = new File("C:/Users/IevaRituma/Desktop/DAM/Programacion/Ficheros/DOCS/alumnos_notas.txt");

    //metodo encargado de coger todoos los alumnos del documento de texto y devolver en un arraylist
    public static ArrayList<Alumno> getAllAlumnos(){
        ArrayList<Alumno> alumnos = new ArrayList<>();
        FileReader fr = null;
        BufferedReader br = null;

        try {
            fr = new FileReader(RUTA_DOC_ALUMNOS);
            br = new BufferedReader(fr);

            String linea = br.readLine();

            while ((linea = br.readLine()) != null) {
                //separamos los datos de la linea, para tenerlos de manera individual
                String[] datosAlumnos = linea.split(" ");

                String nombre = datosAlumnos[0];
                String apellido = datosAlumnos[1];

                double suma = 0;
                for (int i = 2; i < datosAlumnos.length; i++){
                    suma += Double.parseDouble(datosAlumnos[i]);
                }
                double media = suma / (datosAlumnos.length - 2);

                Alumno a = new Alumno(nombre, apellido, media);
                alumnos.add(a);
            }

            br.close();
            fr.close();

            return alumnos;

        } catch (Exception e) {
            e.printStackTrace();

            try {
                br.close();
                fr.close();
            } catch (Exception ex){
                ex.printStackTrace();
            }

            return null;
        }
    }
}
