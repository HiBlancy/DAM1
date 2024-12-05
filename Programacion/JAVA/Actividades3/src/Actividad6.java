public class Actividad6 {
    public static void main(String[] args) {
        for(int i = 0; i<= 10; i++){
            tablasMultiplicar(i);
        }
    }

    private static void tablasMultiplicar (int num){
        for (int i = 1; i <= 10; i++){
            System.out.println(i + " * " + num + " = " + i * num);
        }
    }
}
