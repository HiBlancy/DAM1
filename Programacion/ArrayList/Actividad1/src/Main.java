import java.util.ArrayList;

public class Main {
    public static void main(String[] args) {
        ArrayList <Integer> numeros = new ArrayList<>();

        ArrayList<Integer> numPares = new ArrayList<>();
        ArrayList<Integer> numImpares = new ArrayList<>();

        int numAl;
        do{
            numAl = (int)(Math.random() * 101);
            if(numAl % 2 == 0){
                numPares.add(numAl);
            }else {
                numImpares.add(numAl);
            }

        }while (numAl != 50);

        //Añade los pares e impares en una misma lista
        numeros.addAll(numPares);
        numeros.addAll(numImpares);

        System.out.println(numeros);

        //Solucion 2
        numeros.clear();

        do {
            numAl = (int)(Math.random() * 101);

            if(numAl % 2 == 0){
                numeros.add(0, numAl);
            }else {
                numeros.add(numAl);
            }

        }while (numAl != 50);

        System.out.println(numeros);
    }
}