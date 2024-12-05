import javax.swing.plaf.synth.SynthScrollBarUI;
import java.util.Scanner;

public class Main {
    public static void main(String[] args) {
        //Declaracion e inicializarn de un array
        // tipo de dato que se quiere almacenar -> String, int...
        // [] -> se indica que es un array
        // identificador del array
        // = -> para asignar valor
        // new -> palabra reservada
        // tipo de dato que se va a almacenar
        // [] -> especificar la cantidad de elementos que se va a almacenar en el array

        String[] alumnos = new String[4];
        // dentro de este array tendremos 4 valores String
        // se inicializa, pero sus elementos no tienen valor

        int[] notas = {5, 3, 9, 7};
        // array de 4 elementos inicializados
        // longitud de array -> cantidad  de elementos introducidos.

        // cantidad de elementos que hay en el array
        int longitudNotas = notas.length;
        System.out.println(longitudNotas);

        // saca la direccion de memoria del array
        System.out.println(notas);
        // saca el elemento que se encuentra en la primera posicion
        System.out.println(notas[0]);

        // sacara null porque aun no esta asigando
        System.out.println(alumnos[0]);

        // asignar valores al array de alumnos y sacarlos en pantalla
        alumnos[0] = "Jose";
        alumnos[1] = "Alejandro";
        alumnos[2] = "Molina";
        alumnos[3] = "Snipi";
        System.out.println(alumnos[0]);
        System.out.println(alumnos[1]);
        System.out.println(alumnos[2]);
        System.out.println(alumnos[3]);

        // imprime todos los valores
        for(int i = 0; i < notas.length; i++){
            System.out.println(notas);
        }

        // recoga datos, hasta x cantidad, esta debe estar determinada de cuantos valores puede almacenar
        Scanner sc = new Scanner(System.in);
        for(int i = 0; i < alumnos.length; i++){
            System.out.println("Dime el nombre del alumno " + i);
            alumnos[i] = sc.nextLine();
        }

        // for-each
        // Crea un bucle que itera cada uno de los elementos del array y
        // en cada iteracion le asifna a la variable alumno el valor del array
        // de la iteracion (posicion) actual
        // cuando queremos acceder (mostrar) los elementos de una array
        // pero no podemos modificar los datos que contiene el array
        for (String alumno: alumnos){
            //coge la variable alumno, de la misma manera que un for normal
            System.out.println(alumno);
            alumno = "xxxx";
        }

        // Buscar dentro de un array
        // si no hay, explota
        int[] numerosBusqueda = {3,4,5,6,7,8,9};
        int numeroBuscado = 6;
        int posicion = -1;

        for (int i = 0; i < numerosBusqueda.length; i++){
            if(numerosBusqueda[i] == numeroBuscado){
                System.out.println("Encontrado");
                posicion = i;
            }
        }
        if (posicion == -1){
            System.out.println("No existe");
        } else {
            System.out.println(numerosBusqueda[posicion] + " esta en la posicion: " + posicion);
        }
    }
}