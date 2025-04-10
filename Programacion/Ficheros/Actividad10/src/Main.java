import models.Alumno;
import utils.AlumnosFicheroUtils;

import java.util.ArrayList;
import java.util.Scanner;

public class Main {
    private static Scanner sc = new Scanner(System.in);
    public static void main(String[] args) {
        ArrayList<Alumno> alumnos;

        int opcion;
        do{
            opcion = menu();
            alumnos = AlumnosFicheroUtils.leerFichero();
            if(alumnos == null){
                System.out.println("Error al leer fichero");
                alumnos = new ArrayList<>();
            }

            switch(opcion){
                case 1:
                    agregarAlumno(alumnos);
                    break;
                    case 2:
                        consultarAlumno(alumnos);
                        break;
                        case 3:
                            modificarAlumno(alumnos);
                            break;
                            case 4:
                                eliminarAlumno(alumnos);
                                break;
                                case 5:
                                    mostrarInfoAlumnos(alumnos);
                                    break;
                                    case 6:
                                        mostrarAlumnosAprobados(alumnos);
                                        break;
                                        case 7:
                                            mostrarAlumnosSuspendidos(alumnos);
                                            break;
                                            case 8:
                                                System.out.println("Adios");
                                                break;
                                                default:
                                                    System.out.println("Opcion no valida");
                                                    break;
            }
        }while (opcion != 8);
    }

    private static int menu(){
        System.out.println("Seleccione una opcion");
        System.out.println("1. Agregar alumno");
        System.out.println("2. Consultar califacion alumno");
        System.out.println("3. Modificar califacion alumno");
        System.out.println("4. Eliminar alumno");
        System.out.println("5. Mostrar info de los alumnos");
        System.out.println("6. Mostrar alumnos aprobados");
        System.out.println("7. Mostrar numero total de suspensos");
        System.out.println("8. Salir");
        int opcion = sc.nextInt();
        sc.nextLine();
        return opcion;
    }

    private static void agregarAlumno(ArrayList<Alumno> alumnos){
        System.out.println("Dime el nombre del alumno");
        String nombre = sc.nextLine();
        System.out.println("Dime el apellido del alumno");
        String apellido = sc.nextLine();
        System.out.println("Dime nota de la 1ra evaluacion");
        double nota1 = sc.nextDouble();
        sc.nextLine();
        System.out.println("Dime nota de la 2ra evaluacion");
        double nota2 = sc.nextDouble();
        sc.nextLine();
        System.out.println("Dime nota de la 3ra evaluacion");
        double nota3 = sc.nextDouble();
        sc.nextLine();

        alumnos.add(new Alumno(nombre, apellido, nota1, nota2, nota3));
        AlumnosFicheroUtils.escribirFichero(alumnos);

    }

    private static int buscarAlumno(ArrayList<Alumno> alumnos){
        System.out.println("Dime el nombre del alumno");
        String nombre = sc.nextLine();
        System.out.println("Dime el apellido del alumno");
        String apellido = sc.nextLine();

        for (int i = 0; i < alumnos.size(); i++){
            if (nombre.equalsIgnoreCase(alumnos.get(i).getNombre()) &&
                    apellido.equalsIgnoreCase(alumnos.get(i).getApellido())){
                return i;
            }
        }
        return -1;
    }

    private static void modificarAlumno(ArrayList<Alumno> alumnos){
        int pos = buscarAlumno(alumnos);

        if (pos != -1){
            System.out.println("No existe el alumno");
        }else {
            System.out.println("Dime la nota de la 1ra evaluacion");
            alumnos.get(pos).setNota1(sc.nextDouble());
            System.out.println("Dime la nota de la 2ra evaluacion");
            alumnos.get(pos).setNota2(sc.nextDouble());
            System.out.println("Dime la nota de la 3ra evaluacion");
            alumnos.get(pos).setNota3(sc.nextDouble());

            AlumnosFicheroUtils.escribirFichero(alumnos);
        }
    }

    private static void consultarAlumno(ArrayList<Alumno> alumnos){
        int pos = buscarAlumno(alumnos);

        if (pos != -1){
            System.out.println("No existe el alumno");
        }else{
            System.out.println(alumnos.get(pos));
        }
    }

    private static void eliminarAlumno(ArrayList<Alumno> alumnos){
        int pos = buscarAlumno(alumnos);

        if (pos != -1){
            System.out.println("No existe el alumno");
        }else {
            alumnos.remove(pos);

            AlumnosFicheroUtils.escribirFichero(alumnos);
        }
    }

    private static void mostrarInfoAlumnos(ArrayList<Alumno> alumnos){
        for (Alumno a : alumnos){
            System.out.println(a);
        }
    }

    private static void mostrarAlumnosAprobados(ArrayList<Alumno> alumnos){
        for (Alumno a: alumnos){
            if (a.getnotaFinal() >= 5){
                System.out.println(a);
            }
        }
    }

    private static void mostrarAlumnosSuspendidos(ArrayList<Alumno> alumnos){
        int suspendidos = 0;
        for (Alumno a: alumnos){
            if (a.getnotaFinal() < 5){
                suspendidos++;
            }
        }
        System.out.println("Numero total de suspendidos: " + suspendidos);
    }
}