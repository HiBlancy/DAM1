public class Main {
    public static void main(String[] args) {
        //Array simple
        int [] arrayNumeros = new int[10];
        arrayNumeros[3] = 2;
        int[] arryConValores = {1,2,3,4};

        //Array bidimensional de 3*4 -> fila * columna
        int [][] matrizNumeros = new int[3][4];
        matrizNumeros[1][2] = 10;

        //al inicio va igual que la bidimensional normal, pero luego hay que especificar
        //la cantidad de filas que tiene la matriz.
        //Luego hay que inicializar con una longitud
        int[][] matrizIrregualr = new int [3][];
        matrizIrregualr[0] = new int[5];
        matrizIrregualr[0] = new int[3];
        matrizIrregualr[0] = new int[7];

        //Matriz que ya contiene claores, se debe especficar dentro de cada array lo que va a contener la matriz
        //se escriben dentro de llaves y separado por comas
        //si no estan inicializadas, puede ser creadas directamente como irregulares
        int[][] matrizConValres = {
                {1,2,3},
                {4,5,6},
                {7,8,9,0}
        };

        //RECORRER MATRIZ
        //1r bucle se encarga de recorrer las filas, para coger el numero de filas que tiene la matriz
        //accedemos a propiedad lenght directamente de la matriz
        for (int i = 0; i < matrizNumeros.length; i++){
            //2n bucle se encarga de recorrer las columna de una fila. Para coger el numero de columnas que tiene
            //la fila actual (la estamos recorriendo con el bulce principal) tenemos que acceder a la propiedad
            //lenght de la fila. Para eso tenemos que llamar a la matriz y acceder con el primer indice a la
            // fila de la interacion actual del bucle principal
            for(int j = 0; j < matrizNumeros[i].length; j++){
                //Para acceder a un elemento tengo que especificar los dos inices
                //i -> fila
                //j -> columna
                matrizNumeros[i][j] = 10;
            }

        }

        for (int i = 0; i < matrizNumeros.length; i++){
            for(int j = 0; j < matrizNumeros[i].length; j++){
                System.out.println(matrizNumeros[i][j]);
            }

        }
    }
}