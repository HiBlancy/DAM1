public class Main {
    public static void main(String[] args) {
        String[] alumnos = {"Dani", "Carlos", "Adrian", "Miguel", "Alberto"};
        int posicionEliminar = 1;

        //Recorremos todoo el array desde la psocion que queremos eliminar
        // hasta el penultimo elemento del array
        for (int i = posicionEliminar; i < alumnos.length - 1; i++)
        {
            // A la posicion de la iteracion actual, le asigamos el valor
            // del elemento de la siguiente poscion
            alumnos[i] = alumnos[i+1];
            // Cada vez que desplazamos un valor, le asignamos su valor
            // por defecto ara no crear duplicados
        }
    }
}