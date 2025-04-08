import models.Alumno;
import utils.AlumnoDocumentoUtils;
import utils.AlumnoUtils;

import java.util.ArrayList;

public class Main {
    public static void main(String[] args) {
        ArrayList<Alumno> alumnos = AlumnoDocumentoUtils.getAllAlumnos();

        if (alumnos != null) {
            AlumnoUtils.ordenarPorNotaMedia(alumnos);

            for (Alumno a: alumnos){
                System.out.println(a);
            }
        }else {
            System.out.println("No alumnos encontrados");
        }
    }
}