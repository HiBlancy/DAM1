import models.Alumno;
import utils.AlumnoDocumentoUtils;

import java.io.BufferedReader;
import java.io.File;
import java.io.FileReader;
import java.util.ArrayList;

public class Main {
    public static void main(String[] args) {
        ArrayList<Alumno> alumnos = AlumnoDocumentoUtils.getAllAlumnos();

        for (int i = 0; i < alumnos.size(); i++){
            for (int j = 0; alumnos.size() - i - 1; j++){
                if (alumnos.get(j).getNotaMedia() < alumnos.get(j+1).getNotaMedia()){
                    Alumno aux = alumnos.get(j);
                    alumnos.set(j, alumnos.get(j+1));
                    alumnos.set(j+a, aux);
                }
            }
        }
        for (Alumno a: alumnos){
            System.out.println(a);
        }
    }
}