package utils;

import models.Alumno;

import java.util.ArrayList;

public class AlumnoUtils {

    public static void ordenarPorNotaMedia(ArrayList<Alumno> alumnos) {
        for (int i = 0; i < alumnos.size(); i++){
            for (int j = 0; j < alumnos.size() - i - 1; j++){
                if (alumnos.get(j).getNotaMedia() < alumnos.get(j+1).getNotaMedia()){
                    Alumno aux = alumnos.get(j);
                    alumnos.set(j, alumnos.get(j+1));
                    alumnos.set(j+1, aux);
                }
            }
        }

    }
}
