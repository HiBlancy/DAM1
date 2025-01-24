public class Main {
    public static void main(String[] args) {
        int [] numeros = {9, 5, 2, 6, 8, 3, 1, 0};

        for (int i = 0; i < numeros.length; i++){
            //Como vamos a comparar con el siguente dato en el array, solo vamos a llegar hasta
            // el penultimo elemento para no pasarnos de la longitud del array
            for (int j = 1; j < numeros.length - 1; j++){
                if (numeros[j + 1] < numeros[j]){
                    //Si el sig num es menor que el actual, se intercambian los valores
                    int aux = numeros[j];
                    numeros[j] = numeros[j + 1];
                    numeros[j + 1] = aux;
                }
            }
        }
    }
}