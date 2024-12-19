import models.Persona;

import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        Persona[] alumnos = new Persona[24];
        Scanner sc = new Scanner(System.in);

        for (int i = 0; i < alumnos.length; i++) {
            alumnos[i] = new Persona("Alumno " + (i + 1));
        }

        System.out.println("---VOTACIONES---");

        for (int i = 0; i < alumnos.length; i++) {
            System.out.println(alumnos[i].getNombre() + ", elige a quién quieres votar?");
            String nombre = sc.nextLine();

            if (nombre.equals(alumnos[i].getNombre())) {
                System.out.println("No te puedes votar a ti mismo");
                i--;
            } else if (nombre.isEmpty()) {
                System.out.println("Voto en blanco");
            }else{
                for (int j = 0; j < alumnos.length; j++){
                    if(alumnos[j].getNombre().equals(nombre)){
                        alumnos[j].setVotos(alumnos[j].getVotos() + 1);
                    }
                }
            }
        }

        int delegado = 0;
        for (int i = 0; i < alumnos.length; i++) {
            if (alumnos[i].getVotos() > alumnos[delegado].getVotos()) {
                delegado = i;
            }
        }

        System.out.println("Delegado es: " + alumnos[delegado].getNombre() + " total de votos " + alumnos[delegado].getVotos());

    }
}