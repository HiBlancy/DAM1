package utils;

import models.Alumno;

import java.io.BufferedReader;
import java.io.File;
import java.io.FileReader;
import java.io.FileWriter;
import java.util.ArrayList;
import java.util.function.DoublePredicate;

public class AlumnosFicheroUtils {

    private static final File ARCHIVO_ALUMNOS = new File("resources/alumnos.txt");

    public static void escribirFichero(ArrayList<Alumno> alumnos) {
        FileWriter fw = null;
        try {
            fw = new FileWriter(ARCHIVO_ALUMNOS);

            for (Alumno a : alumnos) {
                fw.write(
                        a.getNombre() + "_"
                        + a.getApellido() + "_"
                        + a.getNota1() + "_"
                        + a.getNota2() + "_"
                        + a.getNota3() + "_"
                        + a.getnotaFinal() + "\n"
                );
            }
            fw.close();


        }catch (Exception e) {
            e.printStackTrace();
            try {
                fw.close();
            }catch (Exception e1) {
                e1.printStackTrace();
            }
        }
    }

    public static ArrayList<Alumno> leerFichero() {
        FileReader fr = null;
        BufferedReader br = null;
        ArrayList<Alumno> alumnos = new ArrayList<>();

        try {
            fr = new FileReader(ARCHIVO_ALUMNOS);
            br = new BufferedReader(fr);

            String linea;
            while ((linea = br.readLine()) != null) {
                String[] datos = linea.split("_");
                Alumno a = new Alumno(
                        datos[0],
                        datos[1],
                        Double.parseDouble(datos[2]),
                        Double.parseDouble(datos[3]),
                        Double.parseDouble(datos[4])
                );
                alumnos.add(a);
            }

            fr.close();
            br.close();

            return alumnos;

        }catch (Exception e) {
            e.printStackTrace();
            try {
                fr.close();
                br.close();
            }catch (Exception e1) {
                e1.printStackTrace();
            }
        }
        return null;
    }
}
