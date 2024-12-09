public class Main {
    public static void main(String[] args) {
        String [] alumnos = new String [10];
        alumnos[0] = "Marcos";
        alumnos[1] = "Vicotor";

        String insertarAlumno = "Juan";

        for (int i = 0; i < alumnos.length; i++){
            if(alumnos[i] == null){
                alumnos[i] = insertarAlumno;
                //inserto solo un dato y lo corto para que no llene todos los nulos a este dato
                break;
            }
        }

        for(String a: alumnos){
            System.out.println(a);
        }
    }
}